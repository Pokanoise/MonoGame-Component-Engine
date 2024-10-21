using CPI311.GameEngine;
using Microsoft.Xna.Framework;
using System;

namespace Assignment02
{
    public class Orbit
    {
        public float xSpread;
        public float zSpread;
        public float yOffset;
        public float rotationSpeed;

        // Constants for min and max speeds
        private const float MinRotationSpeed = 0.1f; 
        private const float MaxRotationSpeed = 10.0f;


        public Vector3 centerPoint;
        public bool rotateClockwise;

        private float timer = 0;
        private Vector3 position;

        // Constructor
        public Orbit(Vector3 centerPoint, float xSpread, float zSpread, float yOffset, float rotationSpeed, bool rotateClockwise)
        {
            this.centerPoint = centerPoint;
            this.xSpread = xSpread;
            this.zSpread = zSpread;
            this.yOffset = yOffset;
            this.rotationSpeed = rotationSpeed;
            this.rotateClockwise = rotateClockwise;

        }

        // Update method to handle the orbiting logic
        public void Update(GameTime gameTime, int speedMultiplier)
        {

          
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds * rotationSpeed;
            Rotate();

            // Adjust rotation speed based on multiplier
            if (speedMultiplier > 0)
                rotationSpeed *= 1.02f; // Speed up
            if (speedMultiplier < 0)
                rotationSpeed *= 0.98f; // Slow down

            // Clamp the rotation speed to the defined limits
            rotationSpeed = MathHelper.Clamp(rotationSpeed, MinRotationSpeed, MaxRotationSpeed);

        }

        // Rotation logic around the center point
        private void Rotate()
        {
            if (!rotateClockwise)
            {
                // Rotate Counterclockwise
                float x = (float)Math.Cos(timer) * xSpread;
                float z = (float)Math.Sin(timer) * zSpread;
                position = new Vector3(x, yOffset, z) + centerPoint;
            }
            else
            {
                // Rotate Clockwise
                float x = -(float)Math.Cos(timer) * xSpread;
                float z = (float)Math.Sin(timer) * zSpread;
                position = new Vector3(x, yOffset, z) + centerPoint;
            }
        }

        // Get the position of the orbiting object
        public Vector3 GetPosition()
        {
            return position;
        }
    }
}
