using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace CPI311.GameEngine
{
    public class Asteroid : GameObject
    {
        public bool isActive;

        public Asteroid(ContentManager Content, Camera camera, GraphicsDevice graphicsDevice, Light light) : base()
        {
            //  Add Rigidbody
            Rigidbody rigidbody = new Rigidbody();
            rigidbody.Transform = Transform;
            rigidbody.Mass = 1;
            Add<Rigidbody>(rigidbody);
            //  Add Renderer
            Texture2D texture = Content.Load<Texture2D>("asteroid1");
            Renderer renderer = new Renderer(Content.Load<Model>("asteroid4"),
            Transform, camera, Content, graphicsDevice, light, 1, null, 20f, texture);
            Add<Renderer>(renderer);
            //  Add collider
            SphereCollider sphereCollider = new SphereCollider();
            sphereCollider.Radius = renderer.ObjectModel.Meshes[0].BoundingSphere.Radius;
            sphereCollider.Transform = Transform;
            Add<Collider>(sphereCollider);
            // Additional Property (for Asteroid, isActive = true)
            isActive = false;
        }

        public override void Update()
        {
            if (!isActive) return;

            if (Transform.Position.X > GameConstants.PlayfieldSizeX)
                    Transform.Position -= Vector3.UnitX * 2 * GameConstants.PlayfieldSizeX;

            if (Transform.Position.X < -GameConstants.PlayfieldSizeX)
                    Transform.Position += Vector3.UnitX * 2 * GameConstants.PlayfieldSizeX;

            if (Transform.Position.Z > GameConstants.PlayfieldSizeY)
                    Transform.Position -= Vector3.UnitZ * 2 * GameConstants.PlayfieldSizeY;

            if (Transform.Position.Z < -GameConstants.PlayfieldSizeY)
                    Transform.Position += Vector3.UnitZ * 2 * GameConstants.PlayfieldSizeY;

            base.Update();
        }

        public override void Draw()
        {
            if (isActive) base.Draw();
        }
    }
}