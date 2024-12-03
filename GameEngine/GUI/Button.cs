using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Audio;

namespace CPI311.GameEngine
{
    public class Button : GUIElement
    {
        public SoundEffect ClickSound { get; set; }
        public bool isActive { get; set; }
        public override void Update()
        {
            if (isActive)
            {
                if (InputManager.IsMouseReleased(0) && Bounds.Contains(InputManager.GetMousePosition()))
                {
                    ClickSound?.Play();
                    OnAction();

                }
            }
        }
        public override void Draw(SpriteBatch spriteBatch, SpriteFont font)
        {
            spriteBatch.Draw(Texture, Bounds, Color.White);

            Vector2 textSize = font.MeasureString(Text);

            Vector2 textPosition = new Vector2(
                Bounds.X + (Bounds.Width - textSize.X) / 2,
                Bounds.Y + (Bounds.Height - textSize.Y) / 2);

            spriteBatch.DrawString(font, Text, textPosition, Color.Black);
        }
    }
}

