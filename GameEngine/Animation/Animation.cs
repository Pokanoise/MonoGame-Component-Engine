using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CPI311.GameEngine
{
    /// <summary>
    /// A single sprite-sheet animation. The sheet is sliced into a grid of
    /// frames and one row of the grid plays back over time, so a single
    /// texture can hold several animations (walk, run, idle) on separate rows.
    /// </summary>
    public class Animation
    {
        private readonly Texture2D _texture;
        private readonly List<Rectangle> _sourceRectangles = new();
        private readonly float _frameTime;
        private float _frameTimeLeft;
        private int _frame;

        public bool IsPlaying { get; private set; } = true;
        public int FrameCount => _sourceRectangles.Count;
        public int CurrentFrame => _frame;

        /// <param name="texture">The sprite sheet.</param>
        /// <param name="framesX">Number of frames across the sheet.</param>
        /// <param name="framesY">Number of rows in the sheet.</param>
        /// <param name="frameTime">Seconds each frame stays on screen.</param>
        /// <param name="row">Which row of the sheet this animation uses (1-based).</param>
        public Animation(Texture2D texture, int framesX, int framesY, float frameTime, int row = 1)
        {
            _texture = texture;
            _frameTime = frameTime;
            _frameTimeLeft = frameTime;

            int frameWidth = texture.Width / framesX;
            int frameHeight = texture.Height / framesY;

            for (int i = 0; i < framesX; i++)
            {
                _sourceRectangles.Add(new Rectangle(
                    i * frameWidth,
                    (row - 1) * frameHeight,
                    frameWidth,
                    frameHeight));
            }
        }

        public void Start() => IsPlaying = true;

        public void Stop() => IsPlaying = false;

        public void Reset()
        {
            _frame = 0;
            _frameTimeLeft = _frameTime;
        }

        public void Update()
        {
            if (!IsPlaying) return;

            _frameTimeLeft -= (float)Time.ElapsedGameTime.TotalSeconds;

            // While, not if, so a long frame (lag spike) skips ahead
            // instead of slowing the animation down.
            while (_frameTimeLeft <= 0)
            {
                _frameTimeLeft += _frameTime;
                _frame = (_frame + 1) % FrameCount;
            }
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 position)
        {
            spriteBatch.Draw(
                _texture,
                position,
                _sourceRectangles[_frame],
                Color.White,
                0f,
                Vector2.Zero,
                Vector2.One,
                SpriteEffects.None,
                1f);
        }
    }
}
