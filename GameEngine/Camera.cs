using System;
using Microsoft.Xna.Framework;

namespace CPI311.GameEngine
{
    public class Camera : Component
    {
        // *** Properties
        public float FieldOfView { get; set; }
        public float AspectRatio { get; set; }
        public float NearPlane   { get; set; }
        public float FarPlane    { get; set; }

        public Transform Transform { get; set; }

        private float MinFieldOfView = MathHelper.ToRadians(10);  // Minimum FOV
        private float MaxFieldOfView = MathHelper.ToRadians(90);  // Maximum FOV


        public Matrix Projection
        {
            get { return Matrix.CreatePerspectiveFieldOfView(FieldOfView, AspectRatio, NearPlane, FarPlane); }
        }

        public Matrix View
        {
            get
                {
                return Matrix.CreateLookAt(Transform.LocalPosition, Transform.LocalPosition +
                                             Transform.Forward, Transform.Up);
                }
        }

        public Camera()
        {

            Transform = null;
            FieldOfView = MathHelper.PiOver2;
            AspectRatio = 1.33f;
            NearPlane = 0.1f; 
            FarPlane = 1000f;

        }

        public void UpdateFieldOfView(float delta)
        {
            FieldOfView -= delta;
            FieldOfView = MathHelper.Clamp(FieldOfView, MinFieldOfView, MaxFieldOfView);
        }
    }
}
