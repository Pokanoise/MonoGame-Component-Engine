using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using CPI311.GameEngine;


namespace Assignment01
{
    public class Explorer
    {
        private Vector2 _position = new(400, 300);
        private float _speed = 200f;
        private AnimationManager _anims = new();
        public float explorerDistance;

        public bool explorerMoving = false;

        public Explorer()
        {
            var explorerTexture = Globals.Content.Load<Texture2D>("explorer");

            _anims.AddAnimation(new Vector2(0, 1),      new(explorerTexture, 8, 5, 0.1f, 2));
            _anims.AddAnimation(new Vector2(-1, 0),     new(explorerTexture, 8, 5, 0.1f, 3));
            _anims.AddAnimation(new Vector2(1, 0),      new(explorerTexture, 8, 5, 0.1f, 4));
            _anims.AddAnimation(new Vector2(0, -1),     new(explorerTexture, 8, 5, 0.1f, 1));
            _anims.AddAnimation(new Vector2(-1, 1),     new(explorerTexture, 8, 5, 0.1f, 1));
            _anims.AddAnimation(new Vector2(-1, -1),    new(explorerTexture, 8, 5, 0.1f, 1));
            _anims.AddAnimation(new Vector2(1, 1),      new(explorerTexture, 8, 5, 0.1f, 2));
            _anims.AddAnimation(new Vector2(1, -1),     new(explorerTexture, 8, 5, 0.1f, 3));
        }
        public void Update()
        {
            if (InputManager2D.isMoving)
            {
                _position += Vector2.Normalize(InputManager2D.Direction) * _speed * Globals.TotalSeconds;
                explorerDistance+= 0.25f;
                explorerMoving = true;
            }

            _anims.Update(InputManager2D.Direction);
            explorerMoving = false;
        }

        public void Draw()
        {
            _anims.Draw(_position);
        }
    }
}
