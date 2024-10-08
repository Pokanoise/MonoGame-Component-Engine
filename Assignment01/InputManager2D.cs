using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using System;


namespace CPI311.GameEngine
{
    public static class InputManager2D
    {
        private static Vector2 direction;

        public static Vector2 Direction => direction;

        public static bool isMoving => direction != Vector2.Zero;

        public static void Update()
        {

            direction = Vector2.Zero;

            var keyboardState = Keyboard.GetState();

            if (keyboardState.GetPressedKeyCount() > 0)
            {
                if (keyboardState.IsKeyDown(Keys.W)) direction.Y--;
                if (keyboardState.IsKeyDown(Keys.S)) direction.Y++;
                if (keyboardState.IsKeyDown(Keys.A)) direction.X--;
                if (keyboardState.IsKeyDown(Keys.D)) direction.X++;

            }
        }
    }
}
