using Assignment01;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CPI311.GameEngine;
using Microsoft.Xna.Framework.Content;

namespace Assignment01
{

    public class GameManager
    {
        private Coin _coin;
        private Explorer explorer;
        private Hero hero;
        private ProgressBars timeRemainingBar;
        private ProgressBars distanceBar;

      
        public void Init(ContentManager Content)
        {
            _coin = new(new(300, 300));
            explorer = new();
            hero = new Hero();

            Texture2D temp = Content.Load<Texture2D>("Square");

            timeRemainingBar = new(temp, Color.MediumVioletRed, 5);

            distanceBar = new(temp, Color.DarkSeaGreen, 5); 

            timeRemainingBar.Position = new Vector2(200, 50);

            distanceBar.Position = new Vector2(500, 50);

            distanceBar.PValue = 0;

        

        }

        public void Update()
        {
            InputManager2D.Update();
            _coin.Update();
            explorer.Update();
            hero.Update();

            // decrease timer bar
            timeRemainingBar.PValue -= Time.ElapsedGameTime * 0.05f;

            if (InputManager2D.isMoving) distanceBar.PValue = explorer.explorerDistance * 0.005f;
            
            // reset timer
            if (timeRemainingBar.PValue <= 0) timeRemainingBar.PValue = 1;
        }

        public void Draw()
        {
            _coin.Draw();
            explorer.Draw();
            hero.Draw();
            timeRemainingBar.Draw();
            distanceBar.Draw();
        }
    }
}