using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI311.GameEngine;
using System.Collections.Generic;
using System;

namespace Lab11
{
    public class Lab11 : Game
    {
        // Inner Class
        public class Scene
        {
            public delegate void CallMethod();
            public CallMethod Update;
            public CallMethod Draw;
            public Scene(CallMethod update, CallMethod draw)
            { Update = update; Draw = draw; }
        }

        // *****************************

        Dictionary<String, Scene> scenes;
        Scene currentScene;


        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;


        Texture2D texture;
        Color background = Color.White;
        Button exitButton, fullScreenButton;
        SpriteFont font;
        List<GUIElement> guiElements;
        
        bool toggleFullScreen = false;
        bool inPlay = false;

        // Checkbox
        CheckBox sceneSwither = new CheckBox();

        public Lab11()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            // Managers
            Time.Initialize();
            InputManager.Initialize();
            ScreenManager.Initialize(_graphics);

            scenes = new Dictionary<string, Scene>(); // Empty Diectionary
            guiElements = new List<GUIElement>();     // Empty List
            base.Initialize();  
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            texture = Content.Load<Texture2D>("Square");
            font    = Content.Load<SpriteFont>("Font");

            //exitButton.Texture = texture;
            //exitButton.Text = "Exit";
            //exitButton.Bounds = new Rectangle(50, 50, 100, 20);

            //exitButton.Action += SwitchScenes;
            //guiElements.Add(exitButton);

            scenes.Add("Menu", new Scene(MainMenuUpdate, MainMenuDraw));
            scenes.Add("Play", new Scene(PlayUpdate, PlayDraw));
            currentScene = scenes["Menu"];

            sceneSwither = new CheckBox();
            sceneSwither.Box = texture;
            sceneSwither.Text = "Switch Scene";
            sceneSwither.Bounds = new Rectangle(50, 150, 150, 20);
            sceneSwither.Action += SwitchScenes;
            guiElements.Add(sceneSwither);

            fullScreenButton = new Button();
            fullScreenButton.Texture = texture;
            fullScreenButton.Text = "FullScreen Mode";
            fullScreenButton.Bounds = new Rectangle(50, 100, 150, 20);
            fullScreenButton.Action += FullScreen;
            guiElements.Add(fullScreenButton);
        }

        protected override void Update(GameTime gameTime)
        {
            Time.Update(gameTime);
            InputManager.Update();

            currentScene.Update();
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(background);

            // TODO: Add your drawing code hern
            currentScene.Draw();
            base.Draw(gameTime);
        }

        void SwitchScenes(GUIElement element)
        {
            background = (background == Color.White ? Color.Beige : Color.White);
            currentScene = scenes["Play"];
            inPlay = !inPlay;
            
        }
        void FullScreen(GUIElement element)
        {
            toggleFullScreen = !toggleFullScreen;
            //background = (background == Color.White ? Color.Beige : Color.White);
            ScreenManager.Setup(toggleFullScreen, 1920, 1080);
        }

        // *** Private Methods ***
        void MainMenuUpdate()
        {
            foreach (GUIElement element in guiElements)
                element.Update();
        }
        void MainMenuDraw()
        {
            _spriteBatch.Begin();
            foreach (GUIElement element in guiElements)
                element.Draw(_spriteBatch, font);
            _spriteBatch.End();
        }
        void PlayUpdate()
        {
            if (InputManager.IsKeyReleased(Keys.Escape))
                currentScene = scenes["Menu"];

            foreach(GUIElement element in guiElements)
                element.Update();
              
        }
        void PlayDraw()
        {
            _spriteBatch.Begin();
            if (inPlay) _spriteBatch.DrawString(font, "Play Mode! Press \"Esc\" to go back",
            Vector2.Zero, Color.Black);
            foreach (GUIElement element in guiElements)
                element.Draw(_spriteBatch, font);
            _spriteBatch.End();
        }
    }
}
