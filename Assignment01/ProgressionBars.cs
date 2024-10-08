using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using CPI311.GameEngine;


namespace CPI311.GameEngine
{
    public class ProgressBars : Sprite
    {
        public ProgressBars(Texture2D texture, Color color, int Length) : base(texture)
        {
            PValue = 1;
            FillColor = color;
            Scale = new Vector2(Length, 1);
        }



        private float pValue;

        public float PValue
        {
            get { return pValue; }
            set
            {
                if (value > 1) value = 1;
                if (value < 0) value = 0;
                pValue = value;

            }
        }
        public Color FillColor { get; private set; }

        public void Draw()
        {
            base.Draw(Globals.SpriteBatch); // let the sprite do its work
            Globals.SpriteBatch.Draw(Texture, Position, new Rectangle(0, 0, (int)(Texture.Width * PValue), Texture.Height), FillColor, Rotation, Origin, Scale, Effects, Layer);
            
        }
    }

}
