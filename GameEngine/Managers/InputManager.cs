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

        public static bool IsKeyReleased(Keys key)
        {
            return currentKeyboardState.IsKeyUp(key) &&
                   previousKeyboardState.IsKeyDown(key);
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

        public static bool IsMousePressed(int input)
        {
            if (input == 0)
            {
                return currentMouseState.LeftButton == ButtonState.Pressed &&
                   previousMouseState.LeftButton == ButtonState.Released;
            }

            if (input == 2)
            {
                return currentMouseState.MiddleButton == ButtonState.Pressed &&
                   previousMouseState.MiddleButton == ButtonState.Released;
            }

            else if (input == 1)
            {
                return currentMouseState.RightButton == ButtonState.Pressed &&
                   previousMouseState.RightButton == ButtonState.Released;
            }

            return false;
           
        }

        public static bool IsMouseDown(int input)
        {
            if (input == 0)
            {
                return currentMouseState.LeftButton == ButtonState.Pressed &&
                   previousMouseState.LeftButton == ButtonState.Pressed;
            }

            if (input == 2)
            {
                return currentMouseState.MiddleButton == ButtonState.Pressed &&
                   previousMouseState.MiddleButton == ButtonState.Pressed;
            }

            else if (input == 1)
            {
                return currentMouseState.RightButton == ButtonState.Pressed &&
                   previousMouseState.RightButton == ButtonState.Pressed;
            }

            return false;

        }

        public static bool IsMouseReleased(int input)
        {

            switch (input)
            {
                case 0:
                    return previousMouseState.LeftButton == ButtonState.Pressed &&
                           CurrentMouseState.LeftButton  == ButtonState.Released;
                case 1:
                    return previousMouseState.RightButton == ButtonState.Pressed &&
                           CurrentMouseState.RightButton  == ButtonState.Released;
                case 2:
                    return previousMouseState.MiddleButton == ButtonState.Pressed &&
                           CurrentMouseState.MiddleButton  == ButtonState.Released;
            }

            return false;
        }
    }
}
