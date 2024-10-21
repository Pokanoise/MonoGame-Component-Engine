using Microsoft.Xna.Framework;
using CPI311.GameEngine;
using Microsoft.Xna.Framework.Input;

namespace Assignment02
{
    public class Observer
    {
        private Transform transform;
        private Camera camera;

        // Player movement variables
        public float walkSpeed = 6f;
        public float runSpeed = 12f;
        public float jumpPower = 7f;
        public float gravity = 10f;
        public float lookSpeed = 2f;
        public float lookXLimit = 45f;
        public float defaultHeight = 2f;
        public float crouchHeight = 1f;
        public float crouchSpeed = 3f;

        private Vector3 moveDirection = Vector3.Zero;
        private float rotationX = 0f;
        private bool isGrounded = true;
        private bool canMove = true;

        public Observer(Transform transform, Camera camera)
        {
            this.transform = transform;
            this.camera = camera;
        }

        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Calculate movement direction based on camera forward and right vectors
            Vector3 forward = camera.Transform.Forward;
            Vector3 right = camera.Transform.Right;

            // Determine movement input
            float curSpeedX = 0f;
            float curSpeedY = 0f;

            if (canMove)
            {
                bool isRunning = InputManager.IsKeyDown(Keys.LeftShift);
                curSpeedX = (isRunning ? runSpeed : walkSpeed) * (InputManager.IsKeyDown(Keys.W) ? 1 : InputManager.IsKeyDown(Keys.S) ? -1 : 0);
                curSpeedY = (isRunning ? runSpeed : walkSpeed) * (InputManager.IsKeyDown(Keys.D) ? 1 : InputManager.IsKeyDown(Keys.A) ? -1 : 0);
            }

            // Set up movement direction
            moveDirection = (forward * curSpeedX) + (right * curSpeedY);

            // Handle jumping
            if (InputManager.IsKeyPressed(Keys.Space) && canMove && isGrounded)
            {
                moveDirection.Y = jumpPower;
                isGrounded = false; // Set grounded state to false
            }

            // Apply gravity
            if (!isGrounded)
            {
                moveDirection.Y -= gravity * deltaTime;
            }

            // Simulate player movement
            transform.LocalPosition += moveDirection * deltaTime;

            // Simulate grounded check (basic check, replace with collision detection later)
            if (transform.LocalPosition.Y <= 0)
            {
                isGrounded = true;
                transform.LocalPosition = new Vector3(transform.LocalPosition.X, 0, transform.LocalPosition.Z); // Stay on the ground
            }

            // Crouching
            if (InputManager.IsKeyDown(Keys.R) && canMove)
            {
                transform.LocalScale = new Vector3(1, crouchHeight / defaultHeight, 1); // Adjust height (assuming you have a scale property)
                walkSpeed = crouchSpeed;
                runSpeed = crouchSpeed;
            }
            else
            {
                transform.LocalScale = new Vector3(1, 1, 1); // Reset scale
                walkSpeed = 6f;
                runSpeed = 12f;
            }

            // Mouse look controls
            float deltaX = InputManager.CurrentMouseState.X - InputManager.PreviousMouseState.X;
            float deltaY = InputManager.CurrentMouseState.Y - InputManager.PreviousMouseState.Y;


            // Look around
            if (canMove)
            {
                rotationX += -deltaY * lookSpeed; // Look up/down
                rotationX = MathHelper.Clamp(rotationX, -lookXLimit, lookXLimit);
                camera.Transform.LocalRotation = Quaternion.CreateFromAxisAngle(Vector3.Right, rotationX); // Set camera pitch

                // Yaw (look left/right)
                transform.Rotate(Vector3.Up, deltaX * lookSpeed);
            }

            // Save the current mouse state for the next frame
            InputManager.Update();
        }
    }
}
