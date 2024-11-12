using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI311.GameEngine;
using System.Collections.Generic;
using System;
using System.Threading;

namespace Assignment03
{
    public class Assignment03 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        bool haveThreadRunning = true;
        int lastSecondCollisions = 0;
        int numberCollisions;
        Light light;

        // BoxCollider
        BoxCollider boxCollider;

        int numberOfSpheres = 0;
        float mass;

        // List of GameObjects
        List<GameObject> gameObjects;

        Model model;
        Camera camera;

        Transform modelTransform;
        Transform cameraTransform;

        SpriteFont font;

        Random random;

        Texture2D texture;

        int toggleState = 1;
        int toggleColor = 1;

        public Assignment03()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.GraphicsProfile = GraphicsProfile.HiDef;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            InputManager.Initialize();
            Time.Initialize();

            random = new Random();
            gameObjects = new List<GameObject>();
            boxCollider = new BoxCollider();
            boxCollider.Size = 100;

            // Multi threading initialization
            ThreadPool.QueueUserWorkItem(new WaitCallback(CollisionReset));

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            model = Content.Load<Model>("Sphere");
            texture = Content.Load<Texture2D>("Square");

            font = Content.Load<SpriteFont>("Font");


            cameraTransform = new Transform();
            cameraTransform.LocalPosition = Vector3.Backward * 150;
            camera = new Camera();
            camera.Transform = cameraTransform;

            //*** Lab7 Light ********************
            Transform lightTransform = new Transform();
            lightTransform.LocalPosition = Vector3.Backward * 10 + Vector3.Right * 5;
            light = new Light();
            light.Transform = lightTransform;
            //***********************************

            // Model transform should be set to gameobject transform
            modelTransform = new Transform();
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            // ******************
            InputManager.Update();
            Time.Update(gameTime);
            //********************

            // Update all game objects
            foreach (GameObject gameObject in gameObjects)
                gameObject.Update();

            // Key Controls
            if (InputManager.IsKeyPressed(Keys.Up)) AddGameObject();
            if (InputManager.IsKeyPressed(Keys.Down)) RemoveSphere();
            if (InputManager.IsKeyPressed(Keys.Right)) IncreaseSpeed();
            if (InputManager.IsKeyPressed(Keys.Left)) DecreaseSpeed();

            if (InputManager.IsKeyPressed(Keys.LeftShift)) toggleState++;
            if (InputManager.IsKeyPressed(Keys.Space)) toggleColor++;

            Vector3 normal; // Collision normal vector

            // Check collisions with the box
            foreach (GameObject gameObject in gameObjects)
            {
                Rigidbody rigidbody = gameObject.Get<Rigidbody>();
                Collider collider = gameObject.Get<Collider>();

                if (collider != null && rigidbody != null)
                {
                    if (boxCollider.Collides(collider, out normal))
                    {
                        numberCollisions++;
                        // Reverse velocity along the collision normal if collision detected
                        if (Vector3.Dot(normal, rigidbody.Velocity) < 0)
                            rigidbody.Impulse += Vector3.Dot(normal, rigidbody.Velocity) * -2 * normal;
                    }

                    // Check for collisions between spheres (game objects)
                    foreach (GameObject other in gameObjects)
                    {
                        if (other != gameObject)
                        {
                            Rigidbody otherRigidbody = other.Get<Rigidbody>();
                            Collider otherCollider = other.Get<Collider>();

                            if (otherCollider != null && otherRigidbody != null)
                            {
                                if (collider.Collides(otherCollider, out normal))
                                {
                                    numberCollisions++;

                                    // Calculate relative velocity and impulse along the collision normal
                                    Vector3 relativeVelocity = rigidbody.Velocity - otherRigidbody.Velocity;
                                    float velocityAlongNormal = Vector3.Dot(relativeVelocity, normal);

                                    // Skip if objects are moving apart
                                    if (velocityAlongNormal > 0) continue;

                                    // Calculate impulse scalar using the masses of both objects
                                    float impulseMagnitude = -(1 + 1) * velocityAlongNormal / (rigidbody.Mass + otherRigidbody.Mass);

                                    // Apply impulses to each rigidbody
                                    Vector3 impulse = impulseMagnitude * normal;
                                    rigidbody.Impulse += impulse / 2;
                                    otherRigidbody.Impulse -= impulse / 2;
                                }
                            }
                        }
                    }
                }

            base.Update(gameTime);
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // Create a string to display the diagnostics
            string diagnosticsText = $"Collisions in last second: {lastSecondCollisions}\n" +
                                     $"Number of GameObjects: {gameObjects.Count}\n" +
                                     $"Current FPS: {Math.Round(1 / Time.ElapsedGameTime)}\n" +
                                     $"Animation Speed: {speedMultiplier}";

            // TODO: Add your drawing code here
            foreach (GameObject gameObject in gameObjects)
                gameObject.Draw();

            _spriteBatch.Begin();
            if (toggleState % 2 == 0)
            {
                SpriteFont font = Content.Load<SpriteFont>("Font");  // Load font from content
                _spriteBatch.DrawString(font, diagnosticsText, new Vector2(10, 20), Color.Black);
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        private void CollisionReset(Object obj)
        {
            while (haveThreadRunning)
            {
                lastSecondCollisions = numberCollisions;
                numberCollisions = 0;
                System.Threading.Thread.Sleep(1000);
            }
        }

        void AddGameObject()
        {
            // Create a new GameObject
            GameObject gameObject = new GameObject();

            // Create and add Rigidbody component
            Rigidbody rigidbody = new Rigidbody();
            gameObject.Add<Rigidbody>(rigidbody);

            // Create and add SphereCollider component
            SphereCollider sphereCollider = new SphereCollider();
            gameObject.Add<Collider>(sphereCollider);

            // Create and add Renderer component
            Renderer renderer = new Renderer(model, gameObject.Transform, camera, Content, GraphicsDevice, light, 1, "SimpleShading", 20f, texture);
            gameObject.Add<Renderer>(renderer);

            // Set random position and other properties
            gameObject.Transform.LocalPosition = new Vector3(random.Next(-40, 40), random.Next(-40, 40), random.Next(-40, 40));
            Vector3 direction = new Vector3(
              (float)random.NextDouble(), (float)random.NextDouble(),
              (float)random.NextDouble());

            gameObject.Rigidbody.Velocity = direction * ((float)random.NextDouble() * 15 + 5);
            gameObject.Rigidbody.Mass = (float)random.NextDouble() * 7;
            gameObject.Transform.LocalScale = new Vector3(5.0f, 5.0f, 5.0f);

            // Add the new game object to the list
            gameObjects.Add(gameObject);
            numberOfSpheres++;
        }

        void RemoveSphere()
        {
            // Remove sphere from the list
            if (gameObjects.Count > 0)
            {
                gameObjects.RemoveAt(gameObjects.Count - 1); // Remove the last sphere
                numberOfSpheres--;
            }
        }

        float speedMultiplier = 1.25f; // Increase by 25%

        void IncreaseSpeed()
        {
            foreach (GameObject gameObject in gameObjects)
            {
                if (gameObject.Rigidbody != null)
                {
                    // Increase the velocity of each game object's Rigidbody by the speed multiplier
                    gameObject.Rigidbody.Velocity *= speedMultiplier;
                }
            }
        }

        void DecreaseSpeed()
        {
            foreach (GameObject gameObject in gameObjects)
            {
                if (gameObject.Rigidbody != null)
                {
                    // Decrease the velocity of each game object's Rigidbody by the speed multiplier
                    gameObject.Rigidbody.Velocity /= speedMultiplier;
                }
            }
        }
    }
}
