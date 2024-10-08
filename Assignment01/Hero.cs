using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace CPI311.GameEngine;

public class Hero
{
    private Vector2 _position = new(400, 300);
    private float _speed = 200f;
    private AnimationManager _anims = new();

    public Hero()
    {
        var heroTexture = Globals.Content.Load<Texture2D>("hero");
        _anims.AddAnimation(new Vector2(0, 1), new(heroTexture, 8, 8, 0.1f, 1));
        _anims.AddAnimation(new Vector2(-1, 0), new(heroTexture, 8, 8, 0.1f, 2));
        _anims.AddAnimation(new Vector2(1, 0), new(heroTexture, 8, 8, 0.1f, 3));
        _anims.AddAnimation(new Vector2(0, -1), new(heroTexture, 8, 8, 0.1f, 4));
        _anims.AddAnimation(new Vector2(-1, 1), new(heroTexture, 8, 8, 0.1f, 5));
        _anims.AddAnimation(new Vector2(-1, -1), new(heroTexture, 8, 8, 0.1f, 6));
        _anims.AddAnimation(new Vector2(1, 1), new(heroTexture, 8, 8, 0.1f, 7));
        _anims.AddAnimation(new Vector2(1, -1), new(heroTexture, 8, 8, 0.1f, 8));
    }

    public void Update()
    {
        if (InputManager2D.isMoving)
        {
            _position += Vector2.Normalize(InputManager2D.Direction) * _speed * Globals.TotalSeconds;
        }

        _anims.Update(InputManager2D.Direction);
    }

    public void Draw()
    {
        _anims.Draw(_position);
    }
}