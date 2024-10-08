using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;


namespace CPI311.GameEngine
{
    public class AnimationManager
    {
        private readonly Dictionary<object, Animation> _anims = new();
        private object _lastKey;

        public void AddAnimation(object key, Animation animation)
        {
            _anims.Add(key, animation);
            _lastKey ??= key;
        }

        public void Update(object key)
        {
            if (_anims.TryGetValue(key, out Animation value))
            {
                value.startAnimation();
                _anims[key].Update();
                _lastKey = key;
            }
            else
            {
                _anims[_lastKey].stopAnimation();
                _anims[_lastKey].Reset();
            }
        }

        public void Draw(Vector2 position)
        {
            _anims[_lastKey].Draw(position);
        }
    }
}
