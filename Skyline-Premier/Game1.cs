using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI311.GameEngine;
using System.Collections.Generic;
using System;
using SharpDX.Direct3D9;

namespace Skyline_Premier
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public class Scene
        {
            public delegate void CallMethod();
            public CallMethod Update;
            public CallMethod Draw;
            public Scene(CallMethod update, CallMethod draw)
            { Update = update; Draw = draw; }
        }

        Dictionary<String, Scene> scenes;
        Scene currentScene;

        Button exitButton, fullScreenButton, playButton, infoButton;
        SpriteFont font;
        List<GUIElement> guiElements;

        bool toggleFullScreen = false;
        bool inPlay = false;

        public Game1()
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
            scenes.Add("Menu", new Scene(MainMenuUpdate, MainMenuDraw));
            scenes.Add("Play", new Scene(PlayUpdate, PlayDraw));
            currentScene = scenes["Menu"];

            playButton = new Button();
            playButton.Texture = texture;
            playButton.Text = "FullScreen Mode";
            playButton.Bounds = new Rectangle(50, 100, 150, 20);
            playButton.Action += FullScreen;
            guiElements.Add(playButton);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }

        // Scene Methods
        void MainMenuUpdate()
        {

        }

        void MainMenuDraw()
        {

        }
        void PlayUpdate()
        {

        }

        void PlayDraw()
        {

        }
    }
}
