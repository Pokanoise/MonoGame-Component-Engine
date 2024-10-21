using CPI311.GameEngine;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Assignment02
{
    public class SolarSystem : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // Models for celestial bodies
        Model Sun, Mercury, Earth, Moon;

        Model observerModel;
        
        // Camera Properties
        Camera camera, worldCamera;
        int cameraMode = 0;

        Model groundPlane;

        // Transform and Orbit components for celestial bodies
        Orbit mercuryOrbit, earthOrbit, moonOrbit;
        Transform cameraTransform, worldCameraTransform, observerTransform;

        Observer observer;

        Effect effect;
        Texture3D observerTexture;
        Texture2D  sunTexture, earthTexture, moonTexture, mercuryTexture, planeTexture;

        // *** Planet Constants ***
        const float SunRadius = 5f;
        const float MercuryRadius = 2f;
        const float EarthRadius = 3f;
        const float LunaRadius = 1f;

        // Define rotation speeds in radians per second
        const float SunRotationSpeed = 0.05f;
        const float EarthRotationSpeed = MathHelper.Pi / 10; // 1 rotation every 10 seconds
        const float LunaRotationSpeed = MathHelper.Pi / 5; // 1 rotation every 5 seconds (2 rotations for 1 revolution)

        float mercuryRotationAngle = 0.027f;
        float earthRotationAngle = 23.5f;
        float moonRotationAngle = 1.53f;

        float sunRotationAngle = 7.25f;

        float mercuryRotationSpeed = MathHelper.ToRadians(10f); // Speed in radians per second
        float earthRotationSpeed = MathHelper.ToRadians(5f);
        float moonRotationSpeed = MathHelper.ToRadians(15f);

        int speedMultipler = 0;

        // Light
        private Light _sunLight;
        private Light _ambientLight;

        public SolarSystem()
        {
            _graphics = new GraphicsDeviceManager(this);
            _graphics.GraphicsProfile = GraphicsProfile.HiDef;

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            InputManager.Initialize();
            Time.Initialize();

            // Center the mouse cursor at the start of the game
            Mouse.SetPosition(GraphicsDevice.Viewport.Width / 2, GraphicsDevice.Viewport.Height / 2);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Load Models
            Sun     = Content.Load<Model>("Sphere");
            Mercury = Content.Load<Model>("Sphere");
            Earth   = Content.Load<Model>("Sphere");
            Moon    = Content.Load<Model>("Sphere");

            observerModel = Content.Load<Model>("astronout");

            // Load Textrues
            earthTexture   = Content.Load<Texture2D>("earthTexture2k");
            sunTexture     = Content.Load<Texture2D>("sunTexture2k");
            moonTexture    = Content.Load<Texture2D>("moonTexture2k");
            mercuryTexture = Content.Load<Texture2D>("mercuryTexture2k");

            // Load ground plane
            groundPlane  = Content.Load<Model>("Plane");
            planeTexture = Content.Load<Texture2D>("milkywayTexture2D");

            // Camera properties
            cameraTransform = new Transform();
            camera = new Camera();
            camera.Transform = cameraTransform;

            worldCameraTransform = new Transform();
            worldCamera = new Camera();
            worldCamera.Transform = worldCameraTransform;
            worldCameraTransform.localPosition = new Vector3(0, 30, 0);

            // Orienet the camera downward
            worldCamera.Transform.LocalRotation = Quaternion.CreateFromAxisAngle(Vector3.Right, MathHelper.ToRadians(-90));

            // Observer Properties
            observerTransform = new Transform();
            observer = new Observer(cameraTransform, camera);
            observerTransform.localPosition = new Vector3(0, -20, 50);

            cameraTransform.LocalPosition = observerTransform.LocalPosition;

            // Load shader effect
            effect = Content.Load<Effect>("SimpleShader");

            // Initialize the orbits
            Vector3 centerPoint = new Vector3 (0, 0, 0); // Sun's position at the center
            mercuryOrbit = new Orbit(centerPoint, 15f, 15f, 0f, 1f, false);  // Mercury orbits around the Sun
            earthOrbit = new Orbit(centerPoint, 30f, 30f, 0f, 0.5f, false);  // Earth orbits around the Sun

            // Moon orbits around Earth, not the Sun, so its centerPoint will be Earth's position (updated each frame)
            moonOrbit = new Orbit(Vector3.Zero, 5f, 5f, 0f, 2f, false);

            // Load light
            _sunLight = new Light
            {
                Ambient = Color.White * 0.2f, // Dim ambient light
                Diffuse = Color.Yellow,        // Bright diffuse light (sun color)
                Specular = Color.White         // White specular highlights
            };

            _ambientLight = new Light
            {
                Ambient = Color.White * 0.5f,  // Moderate ambient light
                Diffuse = Color.White,          // White diffuse light
                Specular = Color.White          // White specular highlights
            };

            // Set the current light to _sunLight
            Light.Current = _sunLight;


        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // *** Update our Managers
            InputManager.Update();
            Time.Update(gameTime);
            //****************************

            // Update the orbits
            mercuryOrbit.Update(gameTime, speedMultipler);
            earthOrbit.Update(gameTime, speedMultipler);

            // Update the Moon's orbit around the Earth
            moonOrbit.centerPoint = earthOrbit.GetPosition();
            moonOrbit.Update(gameTime, speedMultipler);

            float rotationSpeed = Time.ElapsedGameTime * 0.5f;

            // *** Update rotation angles

            // Sun rotates in place, but its position remains at the origin
            sunRotationAngle += SunRotationSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;

            mercuryRotationAngle += mercuryRotationSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds * (1 + speedMultipler); ;
            earthRotationAngle += earthRotationSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds * (1 + speedMultipler); ;

            // Update Moon's rotation angle
            moonRotationAngle += (earthRotationSpeed * 2) * (float)gameTime.ElapsedGameTime.TotalSeconds * (1 + speedMultipler); // Double the Earth's rotation speed for Luna

            // Zoom Functionality
            int scrollDelta = InputManager.ScrollWheelDelta;
            const float zoomSpeed = 0.001f;


            switch (cameraMode)
            {
                case 0:  // First-person camera
                    if (InputManager.IsKeyDown(Keys.W))
                        cameraTransform.LocalPosition += cameraTransform.Forward * 20 * Time.ElapsedGameTime;
                    if (InputManager.IsKeyDown(Keys.S))
                        cameraTransform.LocalPosition += cameraTransform.Backward * 20 * Time.ElapsedGameTime;
                    if (InputManager.IsKeyDown(Keys.A))
                        cameraTransform.LocalPosition += cameraTransform.Left * 20 * Time.ElapsedGameTime;
                    if (InputManager.IsKeyDown(Keys.D))
                        cameraTransform.LocalPosition += cameraTransform.Right * 20 * Time.ElapsedGameTime;

                    camera.UpdateFieldOfView(scrollDelta * zoomSpeed);

                    break;

                case 1:  // Third-person (world) camera
                    if (InputManager.IsKeyDown(Keys.W))
                        worldCameraTransform.LocalPosition += worldCameraTransform.Forward * 20 * Time.ElapsedGameTime;
                    if (InputManager.IsKeyDown(Keys.S))
                        worldCameraTransform.LocalPosition += worldCameraTransform.Backward * 20 * Time.ElapsedGameTime;
                    if (InputManager.IsKeyDown(Keys.A))
                        worldCameraTransform.LocalPosition += worldCameraTransform.Left * 20 * Time.ElapsedGameTime;
                    if (InputManager.IsKeyDown(Keys.D))
                        worldCameraTransform.LocalPosition += worldCameraTransform.Right * 20 * Time.ElapsedGameTime;

                    worldCamera.UpdateFieldOfView(scrollDelta * zoomSpeed);

                    break;
            }

            // Switch Camera Mode with Tab key
            if (InputManager.IsKeyPressed(Keys.Tab))
            {
                cameraMode++;
                cameraMode %= 2;  // either 0 (first-person) or 1 (third-person)
            }


            if (InputManager.IsKeyPressed(Keys.Add)) speedMultipler++;
            if (InputManager.IsKeyPressed(Keys.Subtract)) speedMultipler--;

            base.Update(gameTime);

            // Mouse sensitivity controls how fast the camera turns based on mouse movement
            const float mouseSensitivity = 0.005f;

            // Calculate mouse movement delta
            float deltaX = InputManager.CurrentMouseState.X - InputManager.PreviousMouseState.X;
            float deltaY = InputManager.CurrentMouseState.Y - InputManager.PreviousMouseState.Y;

            // Only apply horizontal (yaw) rotation based on mouse X movement
            if (cameraMode == 0) // First-person camera
            {
                // Rotate the camera around the Y-axis (yaw) based on mouse X movement
                cameraTransform.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.Up, -deltaX * mouseSensitivity);
            }

            // Handle movement forward/backward based on mouse button input (e.g., left mouse button)
            if (InputManager.CurrentMouseState.LeftButton == ButtonState.Pressed)
            {
                Vector3 forwardMovement = cameraTransform.Forward * 20 * Time.ElapsedGameTime;

                // Only move the camera along the XZ plane (ignore Y-axis movement)
                cameraTransform.LocalPosition += new Vector3(forwardMovement.X, 0, forwardMovement.Z);
            }

           
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Beige);

            // Use the active camera for rendering (first-person or third-person)
            Camera activeCamera = (cameraMode == 0) ? camera : worldCamera;
            
            // Draw celestial bodies with appropriate scaling and rotation
            DrawModel(Sun, Vector3.Zero, SunRadius, sunRotationAngle, Vector3.Up, activeCamera, sunTexture);
            DrawModel(Mercury, mercuryOrbit.GetPosition(), MercuryRadius, mercuryRotationAngle, Vector3.Zero, activeCamera, mercuryTexture);
            DrawModel(Earth, earthOrbit.GetPosition(), EarthRadius, earthRotationAngle, Vector3.Zero, activeCamera, earthTexture);
            DrawModel(Moon, moonOrbit.GetPosition(), EarthRadius / 3f, moonRotationAngle, Vector3.Zero, activeCamera, moonTexture);  

            // When in 3rd person, render the observer
            if (cameraMode == 1)
            {
                // Rotate Model
                Quaternion observerRotation = Quaternion.CreateFromAxisAngle(Vector3.Left, MathHelper.PiOver2);
                Vector3 observerRotationAxis = Vector3.Right;

                DrawModel(observerModel, cameraTransform.localPosition + new Vector3(0, 20, 0), 1f, -90f, observerRotationAxis, activeCamera, default);
            }

            // Rotate Plane
            Quaternion groundPlaneRotation = Quaternion.CreateFromAxisAngle(Vector3.Left, MathHelper.PiOver2);

            Vector3 groundRotationAxis = Vector3.Left; // Z-axis

            // Define the rotation angle (in radians)
            float groundRotationAngleZ = MathHelper.ToRadians(90); // Example: 45-degree rotation on the Z-axis

            // Draw the ground plane with rotation along the Z-axis
            DrawModel(groundPlane, new Vector3(0, -40, 0), 20f, groundRotationAngleZ, groundRotationAxis, activeCamera, planeTexture);

            base.Draw(gameTime);
        }


        void DrawModel(Model model, Vector3 position, float scale, float rotationAngle, Vector3 rotationAxis, Camera activeCamera, Texture2D texture)
        {
            Matrix scaleMatrix = Matrix.CreateScale(scale);
            Matrix rotationMatrix = Matrix.CreateFromAxisAngle(rotationAxis, rotationAngle);
            Matrix translationMatrix = Matrix.CreateTranslation(position);
            Matrix worldMatrix = scaleMatrix * rotationMatrix * translationMatrix;

            foreach (ModelMesh mesh in model.Meshes)
            {
                foreach (BasicEffect meshEffect in mesh.Effects)
                {
                    meshEffect.EnableDefaultLighting();

                    // Set ambient, diffuse, and specular colors from the current light
                    meshEffect.DiffuseColor = Light.Current.Diffuse.ToVector3(); 
                    meshEffect.AmbientLightColor = Light.Current.Ambient.ToVector3(); 
                    meshEffect.SpecularColor = Light.Current.Specular.ToVector3(); 
                    meshEffect.SpecularPower = 32;

                    meshEffect.World = worldMatrix;
                    meshEffect.View = activeCamera.View;
                    meshEffect.Projection = activeCamera.Projection;

                    meshEffect.TextureEnabled = true;
                    meshEffect.Texture = texture; // Assign the texture to the mesh
                }
                mesh.Draw();
            }
        }


    }
}
