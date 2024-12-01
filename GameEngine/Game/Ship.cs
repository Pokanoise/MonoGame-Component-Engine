using CPI311.GameEngine;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;

namespace CPI311.GameEngine
{
    public class Ship : GameObject
    {
        bool isActive=true;

        public Ship(ContentManager Content, Camera camera, GraphicsDevice graphicsDevice, Light light) : base()
        {
            // *** Add Rigidbody
            Rigidbody rigidbody = new Rigidbody();
            rigidbody.Transform = Transform;
            rigidbody.Mass = 1;
            Add<Rigidbody>(rigidbody);
            // *** Add Renderer
            Texture2D texture = Content.Load<Texture2D>("pea_proj");
            Renderer renderer = new Renderer(Content.Load<Model>("p1_wedge"),
            Transform, camera, Content, graphicsDevice, light, 1, null, 20f, texture);
            Add<Renderer>(renderer);
            // *** Add collider
            SphereCollider sphereCollider = new SphereCollider();
            sphereCollider.Radius = renderer.ObjectModel.Meshes[0].BoundingSphere.Radius;
            sphereCollider.Transform = Transform;
            Add<Collider>(sphereCollider);
            //*** Additional Property (for Asteroid, isActive = true)
            isActive = false;
        }


        public override void Update()
        {
          //  if (!isActive) return;

            // Key Controls
            if (InputManager.IsKeyDown(Keys.W))
                Transform.LocalPosition += Transform.Forward * Time.ElapsedGameTime * GameConstants.ShipSpeed ;
            if (InputManager.IsKeyDown(Keys.S))
                Transform.LocalPosition += Transform.Backward * Time.ElapsedGameTime * GameConstants.ShipSpeed ;
            if (InputManager.IsKeyDown(Keys.A))
                Transform.LocalPosition += Transform.Left * Time.ElapsedGameTime * GameConstants.ShipSpeed ;
            if (InputManager.IsKeyDown(Keys.D))
                Transform.LocalPosition += Transform.Right * Time.ElapsedGameTime * GameConstants.ShipSpeed ;
            base.Update();
        }
    }
}
