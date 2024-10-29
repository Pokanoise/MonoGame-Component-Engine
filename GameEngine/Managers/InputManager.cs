using Microsoft.Xna.Framework.Input;
using System.Numerics;

namespace CPI311.GameEngine
{
    public static class InputManager
    {
        private static KeyboardState previousKeyboardState;
        private static KeyboardState currentKeyboardState;
        private static MouseState previousMouseState;
        private static MouseState currentMouseState;

        public static void Initialize()
        {
            previousKeyboardState = currentKeyboardState = Keyboard.GetState();
            previousMouseState = currentMouseState = Mouse.GetState();
        }

        public static void Update()
        {
            previousKeyboardState = currentKeyboardState;
            currentKeyboardState = Keyboard.GetState();
            previousMouseState = currentMouseState;
            currentMouseState = Mouse.GetState();
        }

        public static bool IsKeyDown(Keys key)
        {
            return currentKeyboardState.IsKeyDown(key);
        }

        public static bool IsKeyPressed(Keys key)
        {
            return currentKeyboardState.IsKeyDown(key) &&
                   previousKeyboardState.IsKeyUp(key);
        }

        // Properties to access mouse states
        public static MouseState CurrentMouseState => currentMouseState;
        public static MouseState PreviousMouseState => previousMouseState;
        public static int ScrollWheelDelta => currentMouseState.ScrollWheelValue - previousMouseState.ScrollWheelValue;

        // *** Lab08 ***
        public static Vector2 GetMousePosition()
        {
            return new Vector2(CurrentMouseState.X, CurrentMouseState.Y);
        }
    }
}
