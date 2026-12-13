using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CPI311.GameEngine
{
    /// <summary>
    /// Holds a set of animations keyed by state (usually an enum like
    /// Idle / Walk / Run) and plays whichever one the game asks for.
    /// Switching states stops and resets the previous animation so it
    /// restarts cleanly next time it plays.
    /// </summary>
    public class AnimationManager<TKey> where TKey : notnull
    {
        private readonly Dictionary<TKey, Animation> _animations = new();
        private TKey _currentKey;
        private bool _hasCurrent;

        public void AddAnimation(TKey key, Animation animation)
        {
            _animations.Add(key, animation);

            if (!_hasCurrent)
            {
                _currentKey = key;
                _hasCurrent = true;
            }
        }

        /// <summary>
        /// Plays the animation for <paramref name="key"/>. Call every frame
        /// with the character's current state.
        /// </summary>
        public void Update(TKey key)
        {
            if (!_animations.TryGetValue(key, out Animation next))
            {
                // Unknown state: freeze and reset whatever was playing.
                if (_hasCurrent)
                {
                    _animations[_currentKey].Stop();
                    _animations[_currentKey].Reset();
                }
                return;
            }

            if (!_hasCurrent || !EqualityComparer<TKey>.Default.Equals(_currentKey, key))
            {
                if (_hasCurrent)
                {
                    _animations[_currentKey].Stop();
                    _animations[_currentKey].Reset();
                }

                _currentKey = key;
                _hasCurrent = true;
                next.Start();
            }

            next.Update();
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 position)
        {
            if (_hasCurrent)
                _animations[_currentKey].Draw(spriteBatch, position);
        }
    }
}
