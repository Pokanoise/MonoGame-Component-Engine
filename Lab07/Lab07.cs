using CPI311.GameEngine;
using CPI311.GameEngine.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Lab07
{
    public class Lab07 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // *** Lab07 ***

        bool haveThreadRunning = true;
        int lastSecondCollisions = 0;

        int numberOfSpheres = 0;

        // *************************

        BoxCollider boxCollider;
        SphereCollider sphere1, sphere2;

        List<Transform> transforms;
        List<Rigidbody> rigidbodies;
        List<Collider> colliders;

        Model model;
        Camera camera;

        Transform modelTransform;
        Transform cameraTransform;


        Random random;

        private int numberOfCollisions;


        public Lab07()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // *** Lab07 ***
            ThreadPool.QueueUserWorkItem(new WaitCallback(CollisionReset));

            // TODO: Add your initialization logic here
            InputManager.Initialize();
            Time.Initialize();

            random = new Random();
            transforms = new List<Transform>();
            rigidbodies = new List<Rigidbody>();
            colliders = new List<Collider>();
            boxCollider = new BoxCollider();
            boxCollider.Size = 10;

            //renderers = new List<Renderer>();

            for (int i = 0; i < 5; i++)
            {
                AddSphere(i);
            }

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            model = Content.Load<Model>("Sphere");
            modelTransform = new Transform();

            // Camera Properties
            cameraTransform = new Transform();
            camera = new Camera();
            camera.Transform = cameraTransform;

            // Set the camera position far enough to see the box (Size = 10)
            cameraTransform.LocalPosition = new Vector3(0, 10, 30); // Positioned 15 units up and 20 units away from the box

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // *** Update our Managers
            InputManager.Update();
            Time.Update(gameTime);

            // *** Lab07 ***
            if (InputManager.IsKeyPressed(Keys.Space))
            {
                numberOfSpheres++;
                AddSphere(numberOfSpheres);
            }


            // Camera Forward, Backward, Looking Left and Right
            if (InputManager.IsKeyDown(Keys.W))
                cameraTransform.LocalPosition += cameraTransform.Forward * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.S))
                cameraTransform.LocalPosition += cameraTransform.Backward * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.A))
                cameraTransform.Rotate(Vector3.Up, Time.ElapsedGameTime);
            if (InputManager.IsKeyDown(Keys.D))
                cameraTransform.Rotate(Vector3.Down, Time.ElapsedGameTime);


            // Camera Up, Down, Right, Left
            if (InputManager.IsKeyDown(Keys.Up))
                cameraTransform.LocalPosition += cameraTransform.Up * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.Down))
                cameraTransform.LocalPosition += cameraTransform.Down * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.Right))
                cameraTransform.LocalPosition += cameraTransform.Right * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.Left))
                cameraTransform.LocalPosition += cameraTransform.Left * Time.ElapsedGameTime;

            // TODO: Add your update logic here
            float rotationSpeed = Time.ElapsedGameTime * 0.5f;

            // Camera Rotation
            // Rotate up and down (yaw) using Home and End (Y-axis rotation)
            if (InputManager.IsKeyDown(Keys.Home))  // Rotate up (clockwise on X-axis)
                cameraTransform.Rotate(Vector3.Right, rotationSpeed);
            if (InputManager.IsKeyDown(Keys.End))  // Rotate down (counterclockwise on X-axis)
                cameraTransform.Rotate(Vector3.Right, -rotationSpeed);

            // Rotate left and right (pitch) using Insert and Delete (Y-axis rotation)
            if (InputManager.IsKeyDown(Keys.Insert))  // Rotate left (counterclockwise on Y-axis)
                cameraTransform.Rotate(Vector3.Up, rotationSpeed);
            if (InputManager.IsKeyDown(Keys.PageUp))  // Rotate right (clockwise on Y-axis)
                cameraTransform.Rotate(Vector3.Up, -rotationSpeed);

            // Rotate around Z-axis (roll) with Page Up and Page Down
            if (InputManager.IsKeyDown(Keys.PageDown))  // Rotate clockwise on Z-axis
                cameraTransform.Rotate(Vector3.Forward, rotationSpeed);
            if (InputManager.IsKeyDown(Keys.Delete))  // Rotate counterclockwise on Z-axis
                cameraTransform.Rotate(Vector3.Forward, -rotationSpeed);

            // TODO: Add your update logic here
            foreach (Rigidbody rigidbody in rigidbodies) rigidbody.Update();

            Vector3 normal; // it is updated if a collision happens

            for (int i = 0; i < transforms.Count; i++)
            {
                if (boxCollider.Collides(colliders[i], out normal))
                {
                    numberOfCollisions++;

                    if (Vector3.Dot(normal, rigidbodies[i].Velocity) < 0)
                        rigidbodies[i].Impulse +=
                        Vector3.Dot(normal, rigidbodies[i].Velocity) * -2 * normal;
                }

                for (int j = i + 1; j < transforms.Count; j++)
                {
                    if (colliders[i].Collides(colliders[j], out normal))
                        numberOfCollisions++;
                    Vector3 velocityNormal = Vector3.Dot(normal,
                    rigidbodies[i].Velocity - rigidbodies[j].Velocity) * -2
                    * normal * rigidbodies[i].Mass * rigidbodies[j].Mass;
                    rigidbodies[i].Impulse += velocityNormal / 2;
                    rigidbodies[j].Impulse += -velocityNormal / 2;
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            foreach (Transform transform in transforms)
                model.Draw(transform.World, camera.View, camera.Projection);

            _spriteBatch.Begin();

            //_spriteBatch.DrawString(spriteFont, "Collisions : " + numberOfCollisions, new Vector2(10, 20), Color.Bisque)

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        // *** Lab07 ***
        private void CollisionReset(Object obj)
        {
            while (haveThreadRunning)
            {
                lastSecondCollisions = numberOfCollisions;
                numberOfCollisions = 0;
                System.Threading.Thread.Sleep(1000);
            }
        }

        private void AddSphere(int i)
        {
         

            Transform transform = new Transform();
            transform.localPosition += new Vector3(random.Next(0, 8), random.Next(0, 8), random.Next(0, 8)); //avoid overlapping each sphere
            Rigidbody rigidbody = new Rigidbody();
            rigidbody.Transform = transform;
            rigidbody.Mass = 1;
            Vector3 direction = new Vector3(
            (float)random.NextDouble(), (float)random.NextDouble(),
            (float)random.NextDouble());
            direction.Normalize();
            rigidbody.Velocity =
            direction * ((float)random.NextDouble() * 5 + 5);
            SphereCollider sphereCollider = new SphereCollider();
            sphereCollider.Radius = 1.0f * transform.LocalScale.Y;
            sphereCollider.Transform = transform;
            transforms.Add(transform);
            colliders.Add(sphereCollider);
            rigidbodies.Add(rigidbody);

            // *** Lab07-E ***
            //Texture2D texture = Content.Load<Texture2D>("Square");
            //Renderer renderer = new Renderer(model, Transform, camera, Content, GraphicsDevice, light, 1, null, 20f, texture )
            //renderers.Add
        }
    }
}
