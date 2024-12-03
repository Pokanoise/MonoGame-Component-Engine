using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace CPI311.GameEngine
{
    public class Slider : GUIElement
    {
        private Texture2D knobTexture;
        private Texture2D barTexture;
        private Rectangle knobBounds;

        public float Value { get; private set; }  // The value controlled by the slider, ranging from 0 to 1

        private Action<float> onValueChanged;  // Callback for when the slider value changes

        // Constructor accepts knob and bar textures, bounds for the slider, and an optional callback
        public Slider(Texture2D knobTexture, Texture2D barTexture, Rectangle bounds, Action<float> onValueChanged, float initialValue = 0.5f)
        {
            this.knobTexture = knobTexture;
            this.barTexture = barTexture;
            this.Bounds = bounds;
            this.onValueChanged = onValueChanged;
            this.Value = MathHelper.Clamp(initialValue, 0f, 1f);  // Ensure value is between 0 and 1
            UpdateKnobPosition();
        }

        // Update the position of the knob based on the current value
        private void UpdateKnobPosition()
        {
            knobBounds = new Rectangle(
                (int)(Bounds.X + (Bounds.Width * Value) - knobTexture.Width / 2),
                Bounds.Y + (Bounds.Height - knobTexture.Height) / 2,
                knobTexture.Width,
                knobTexture.Height
            );
        }

        public override void Update()
        {
            // Check if the mouse is dragging within the slider's bounds
            if (Bounds.Contains(InputManager.GetMousePosition()) && InputManager.IsMouseDown(0))
            {
                // Calculate the new value based on the mouse position
                float mouseX = InputManager.GetMousePosition().X;
                Value = MathHelper.Clamp((mouseX - Bounds.X) / (float)Bounds.Width, 0f, 1f);
                UpdateKnobPosition();

                // Invoke the callback to update the target variable
                onValueChanged?.Invoke(Value);
            }
        }

        public override void Draw(SpriteBatch spriteBatch, SpriteFont font)
        {
            spriteBatch.Draw(barTexture, Bounds, Color.White);
            spriteBatch.Draw(knobTexture, knobBounds, Color.White);
        }
    }

}
