using CPI311.GameEngine;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Assignment05
{
    public class Player : GameObject
    {
        public TerrainRenderer Terrain { get; set; }
        public Player(TerrainRenderer terrain, ContentManager Content, Camera camera,
        GraphicsDevice graphicsDevice, Light light) : base()
        {
            Terrain = terrain;

            Rigidbody rigidbody = new Rigidbody();
            rigidbody.Transform = Transform;
            rigidbody.Mass = 1;
            Add<Rigidbody>(rigidbody);

            SphereCollider sphereCollider = new SphereCollider();
            sphereCollider.Radius = 1.0f;
            sphereCollider.Transform = Transform;
            Add<SphereCollider>(sphereCollider);

            Texture2D texture = Content.Load<Texture2D>("Square");
            Renderer renderer = new Renderer(Content.Load<Model>("Sphere"), Transform, camera, Content, 
                                             graphicsDevice, light, 1, "SimpleShading", 20f, texture);
            Add<Renderer>(renderer);
        }

        public override void Update()
        {
            Vector3 direction = Vector3.Zero;

            // Determine movement direction
            if (InputManager.IsKeyDown(Keys.W)) // move forward
                direction += this.Transform.Forward;
            if (InputManager.IsKeyDown(Keys.S)) // move backward
                direction += this.Transform.Backward;
            if (InputManager.IsKeyDown(Keys.D)) // move right
                direction += this.Transform.Right;
            if (InputManager.IsKeyDown(Keys.A)) // move left
                direction += this.Transform.Left;

            // Normalize the direction vector (to avoid faster diagonal movement)
            if (direction != Vector3.Zero)
                direction.Normalize();

            // Calculate potential new position
            Vector3 potentialPosition = this.Transform.LocalPosition + direction * Time.ElapsedGameTime * 10f;

            // Check if the new position collides with a wall (height > threshold)
            float heightAtNewPosition = Terrain.GetAltitude(potentialPosition);
            float wallThreshold = 1.0f; // Define the threshold for walls
            if (heightAtNewPosition <= wallThreshold)
            {
                // Apply movement only if it's not a wall
                this.Transform.LocalPosition = new Vector3(
                    potentialPosition.X,
                    heightAtNewPosition,
                    potentialPosition.Z);
            }

            // Always update Y position based on terrain
            this.Transform.LocalPosition = new Vector3(
                this.Transform.LocalPosition.X,
                Terrain.GetAltitude(this.Transform.LocalPosition),
                this.Transform.LocalPosition.Z) + Vector3.Up;

            base.Update();
        }

    }
}
