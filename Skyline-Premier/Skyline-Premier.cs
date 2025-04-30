using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI311.GameEngine;
using System.Collections.Generic;
using System;

using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using static Building;


namespace Skyline_Premier
{
    public class Game1 : Game
    {
        private readonly GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public class Scene
        {
            public delegate void CallMethod();
            public CallMethod Update;
            public CallMethod Draw;
            public Scene(CallMethod update, CallMethod draw)
            { Update = update; Draw = draw; }
        }

        Texture2D texture;
        SpriteFont font;

        Dictionary<String, Scene> scenes;
        Scene currentScene;

        // Scene Transition Stack
        private readonly Stack<Scene> sceneHistory = new Stack<Scene>();

        // ***** Buttons **************************
        Button exitButton, fullScreenButton, playButton, infoButton, 
               pauseButton, returnButton, resumeButton, helpButton,

               buildingButton, cycleList,
               smallA, smallB, smallC, smallD, largeA, largeB, largeC, largeD;

        List<GUIElement> guiElements;
        private SoundEffect buttonClickSound, click2;
        int listMode = 0;
        // ***************************************

        //readonly bool toggleFullScreen = false;
        bool inPlay = false;
        bool inPause = false;

        // Background Images
        private Texture2D MainMenuBG, keyControlsBG, pauseBG, HUD, 
                          helpOverlay, cinemaBar, buildButton, smallBuildList, largeBuildList;
    
        // Music
        public enum SoundTrack
        {
            LoungingAround,     // 03:05 - https://www.newgrounds.com/audio/listen/1372124
            Ruby_no_Kokoro,     // 05:26 - https://www.youtube.com/watch?v=VpULaK5y4UU
            lilac,              // 02:24 - https://www.newgrounds.com/audio/listen/1338671
            Submerge,           // 03:03 - https://www.youtube.com/watch?v=awsYwKTpbyA
            Flourish,           // 02:37 - https://www.newgrounds.com/audio/listen/1284721
            Autmn_Leaves,       // 01:53 - https://www.newgrounds.com/audio/listen/911253
            Benikurage,         // 03:37 - https://www.youtube.com/watch?v=hmvlfBwVJBo
            Urban_Constell,     // 02:02 - https://www.youtube.com/watch?v=BDgKmJNgW0w
            Corazn_Bossa_Nova,  // 03:58 - https://www.newgrounds.com/audio/listen/1253681
            twilight_saunder,   // 03:23 - https://www.newgrounds.com/audio/listen/1132491
            spiral              // 04:20
        }

        private Dictionary<SoundTrack, Song> songs;
        private SoundTrack currentSong;
        private TimeSpan songIntermission;  // Time between songs (delay)
        private TimeSpan fadeInDuration = TimeSpan.FromSeconds(2);  // Fade-in duration (2 seconds)
        private TimeSpan fadeInProgress;    // Track the fade-in progress
        private float musicVolume = 0.25f;
        private bool isMuted = false;
        private static bool playerChangedVolume = false;

        private bool toggleHelp = false;

        //**********************
        Model groundPlane, citizen;
        Texture2D groundTexture, citizenTexture, citySky;
        Model car1;
        Model smallBuildingA, smallBuildingB, smallBuildingC, smallBuildingD, 
              largeBuildingA, largeBuildingB, largeBuildingC, largeBuildingD;

        List<Building> buildings = new List<Building>();
        //**********************

        // Lighting
        Light light, _sunLight, _ambientLight;
        Effect effect;

        // Camera Properties
        Camera camera1, camera2, camera3, activeCamera, cinemaCamera;
        Transform camera1Transform, camera2Transform, camera3Transform, cinemaCameraTransform;
        int cameraMode = 0;

        public static class CameraStartPos
        {
            public const float Camera1X = 0f;
            public const float Camera1Y = 10000f;
            public const float Camera1Z = 18000f;

            // Add other camera positions
            public const float Camera2X = 5000f;
            public const float Camera2Y = 8000f;
            public const float Camera2Z = 12000f;
        }

        // Currency
        Currency currency = new Currency();

        // City Time
        CityTime cityTime = new CityTime();

        // Building
        Building building = new Building();

        // Cinema Mode Toggle
        bool inCinema = false;
        int frameCounter = 0;
        int barheight = 0;

        // Building
        bool inBuildingMode = false;

        // ******** ASTAR SEARCH  *********************************
        Model pedestrian;
        AStarSearch search;
        List<Vector3> path;
        int size = 2000;
        Random random = new Random();

        int currentPathIndex = 0;
        bool isMovingForward = true;
        float pedestrianSpeed = 50f;
        float progress = 0f;
        Transform pedestrianTransform;
        // ********************************************************

        int cinemaCameraSpeedFactor;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this)
            {
                IsFullScreen = false,
                PreferredBackBufferWidth = 1920,
                PreferredBackBufferHeight = 1080
            };

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.GraphicsProfile = GraphicsProfile.HiDef;

            // First Song
            Random random     = new Random();
            Array soundTracks = Enum.GetValues(typeof(SoundTrack));
            currentSong       = (SoundTrack)soundTracks.GetValue(random.Next(soundTracks.Length));
            songIntermission  = TimeSpan.Zero; 
            fadeInProgress    = TimeSpan.Zero; 
        }

        protected override void Initialize()
        {
            Time.Initialize();
            InputManager.Initialize();
            ScreenManager.Initialize(_graphics);

            scenes = new Dictionary<string, Scene>();
            guiElements = new List<GUIElement>();

            songs = new Dictionary<SoundTrack, Song>();

     

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            texture = Content.Load<Texture2D>("Square");
            font = Content.Load<SpriteFont>("Font");

            scenes.Add("Menu", new Scene(MainMenuUpdate, MainMenuDraw));
            scenes.Add("PlayMode", new Scene(PlayUpdate, PlayDraw));
            scenes.Add("Pause", new Scene(PauseUpdate, PauseDraw));
            scenes.Add("Info", new Scene(InfoUpdate, InfoDraw));
            currentScene = scenes["Menu"];

            // Push the current Scene "Menu" onto the stack
            sceneHistory.Push(currentScene);

            buttonClickSound = Content.Load<SoundEffect>("clickSound");
            click2           = Content.Load<SoundEffect>("click");

            // Buttons setup
            playButton = new Button()
            {
                isActive = true,
                Texture = texture,
                Text = "Play",
                Bounds = new Rectangle(793, 361, 333, 83),
                ClickSound = buttonClickSound
            }; playButton.Action += PlayMode;

            infoButton = new Button()
            {
                isActive = true,
                Texture = texture,
                Text = "Help?",
                Bounds = new Rectangle(793, 498, 333, 83),
                ClickSound = buttonClickSound
            }; infoButton.Action += DisplayControls;

            exitButton = new Button
            {
                isActive = true,
                Texture = texture,
                Text = "Exit",
                Bounds = new Rectangle(793, 635, 333, 83),
                //ClickSound = buttonClickSound
            }; exitButton.Action += ExitGame;

            returnButton = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(0, 0, 418, 126),
                ClickSound = buttonClickSound
            }; returnButton.Action += ReturnToScene;

            pauseButton = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(0, 0, 218, 126),
                ClickSound = buttonClickSound
            }; pauseButton.Action += Pause;

            // Almost Identical to Return Button
            resumeButton = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(793, 361, 333, 83),  // Different Position
                ClickSound = buttonClickSound
            }; resumeButton.Action += Resume;

            helpButton = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(24, 18, 126, 84),  // Different Position
                ClickSound = click2
            }; helpButton.Action += Help;

            buildingButton = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(1530, 861, 215, 110),
                ClickSound = click2
            }; buildingButton.Action += BuildingMode;

            cycleList = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(1762, 190, 65, 624),  
                ClickSound = click2
            }; cycleList.Action += cycleBuildingList;

            smallA = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(1530, 190, 215, 110),
                ClickSound = click2
            }; smallA.Action += PurchaseSmallA;

            smallB = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(1530, 361, 215, 110),
                ClickSound = click2
            }; smallB.Action += PurchaseSmallB;

            smallC = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(1530, 532, 215, 110),
                ClickSound = click2
            }; smallC.Action += PurchaseSmallC;

            smallD = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(1530, 703, 215, 110),
                ClickSound = click2
            }; smallD.Action += PurchaseSmallD;

            largeA = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(1530, 190, 215, 110),
                ClickSound = click2
            }; largeA.Action += PurchaseLargeA;

            largeB = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(1530, 361, 215, 110),
                ClickSound = click2
            }; largeB.Action += PurchaseLargeB;

            largeC = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(1530, 532, 215, 110),
                ClickSound = click2
            }; largeC.Action += PurchaseLargeC;

            largeD = new Button()
            {
                isActive = false,
                Texture = texture,
                Text = "",
                Bounds = new Rectangle(1530, 703, 215, 110),
                ClickSound = click2
            }; largeD.Action += PurchaseLargeD;

            guiElements.Add(playButton);
            guiElements.Add(infoButton);
            guiElements.Add(exitButton);
            guiElements.Add(returnButton);
            guiElements.Add(pauseButton);
            guiElements.Add(resumeButton);
            guiElements.Add(helpButton);

            guiElements.Add(buildingButton);
            guiElements.Add(cycleList);

            guiElements.Add(smallA);
            guiElements.Add(smallB);
            guiElements.Add(smallC);
            guiElements.Add(smallD);

            guiElements.Add(largeA);
            guiElements.Add(largeB);
            guiElements.Add(largeC);
            guiElements.Add(largeD);

            MainMenuBG    = Content.Load<Texture2D>("Skyline Premier");
            keyControlsBG = Content.Load<Texture2D>("ControlsPage02");
            pauseBG       = Content.Load<Texture2D>("Pause Screen");
            HUD           = Content.Load<Texture2D>("SP_HUD");
            helpOverlay   = Content.Load<Texture2D>("SP_Help_Overlay");
            cinemaBar     = Content.Load<Texture2D>("cinemaBar");
            citySky       = Content.Load<Texture2D>("graycloud_ft");

            buildButton    = Content.Load<Texture2D>("Building Button");
            smallBuildList = Content.Load<Texture2D>("Small Building List");
            largeBuildList = Content.Load<Texture2D>("Large Building List");


            songs[SoundTrack.LoungingAround]    = Content.Load<Song>("1372124_Lounging-Around");
            songs[SoundTrack.Ruby_no_Kokoro]    = Content.Load<Song>("Ruby no Kokoro");
            songs[SoundTrack.lilac]             = Content.Load<Song>("1338671_lilac");
            songs[SoundTrack.Submerge]          = Content.Load<Song>("Submerge");
            songs[SoundTrack.Flourish]          = Content.Load<Song>("1284721_Flourish");
            songs[SoundTrack.Autmn_Leaves]      = Content.Load<Song>("911253_Nat-King-Cole---Autmn-Leav");
            songs[SoundTrack.Benikurage]        = Content.Load<Song>("Benikurage");
            songs[SoundTrack.Urban_Constell]    = Content.Load<Song>("Urban-Constellations");
            songs[SoundTrack.Corazn_Bossa_Nova] = Content.Load<Song>("1253681_Corazn-Bossa-Nova");
            songs[SoundTrack.twilight_saunder]  = Content.Load<Song>("1132491_twilight-saunter-by-the-wa");
            songs[SoundTrack.spiral]            = Content.Load<Song>("spiral");

            MediaPlayer.Play(songs[currentSong]);
            MediaPlayer.Volume = 0f;

            // *** Load World Models ***
            groundPlane = Content.Load<Model>("Plane");
            citizen     = Content.Load<Model>("Sphere");

            groundTexture = Content.Load<Texture2D>("cityGrass");

            // Camera properties
            camera1Transform = new Transform();
            camera1 = new Camera();
            camera1.Transform = camera1Transform;
            camera1.Transform.LocalPosition = new Vector3(0, 14000, 35000);

            camera2Transform = new Transform();
            camera2 = new Camera();
            camera2.Transform = camera2Transform;
            camera2.Transform.LocalPosition = new Vector3(0, 50000, -20000);
            camera2.Transform.LocalRotation = Quaternion.CreateFromAxisAngle(Vector3.Right, MathHelper.ToRadians(-90));

            cinemaCameraTransform = new Transform();
            cinemaCamera = new Camera();
            cinemaCamera.Transform = cinemaCameraTransform;
            cinemaCameraTransform.localPosition = new Vector3(0, 10000, 18000);


            // Load Lighting
            Transform lightTransform = new Transform();
            lightTransform.LocalPosition = Vector3.Backward * 10 + Vector3.Right * 5;
            light = new Light();
            light.Transform = lightTransform;
            light.Transform.LocalScale = new Vector3(5000f, 5000f, 5000f);
            effect = Content.Load<Effect>("SimpleShading");

            _sunLight = new Light
            {
                Ambient = Color.White * 0.2f, // Dim ambient light
                Diffuse = Color.Yellow,        // Bright diffuse light (sun color)
                Specular = Color.White         // White specular highlights
            };

            _ambientLight = new Light
            {
                Ambient = Color.White * 0.5f,  // Moderate ambient light
                Diffuse = Color.White,          // White diffuse light
                Specular = Color.White          // White specular highlights
            };

            // Set the current light to _sunLight
            Light.Current = _sunLight;


            // Load Models
            car1 = Content.Load<Model>("Car_1_1");

            smallBuildingA = Content.Load<Model>("small_buildingA");
            smallBuildingB = Content.Load<Model>("small_buildingB");
            smallBuildingC = Content.Load<Model>("small_buildingC");
            smallBuildingD = Content.Load<Model>("small_buildingD");

            largeBuildingA = Content.Load<Model>("large_buildingA");
            largeBuildingB = Content.Load<Model>("large_buildingB");
            largeBuildingC = Content.Load<Model>("large_buildingC");
            largeBuildingD = Content.Load<Model>("large_buildingD");

            // Load Pedestrian

            activeCamera = camera1;
        }

        protected override void Update(GameTime gameTime)
        {
            
            Time.Update(gameTime);
            InputManager.Update();
            currentScene.Update();
            ButtonStateManager();
            cityTime.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
            frameCounter++;

            // Input Check

            // Increase Music Volume
            if (InputManager.IsKeyDown(Keys.LeftControl) && InputManager.IsKeyPressed(Keys.Up))
                    VolumeUp();

            // Decrease Music Volume
            if (InputManager.IsKeyDown(Keys.LeftControl) && InputManager.IsKeyPressed(Keys.Down))
                    VolumeDown();

            // Togge Mute Music
            if (InputManager.IsKeyDown(Keys.LeftControl) && InputManager.IsKeyPressed(Keys.M))
                    ToggleMute();

            // Play Next Song
            if (InputManager.IsKeyDown(Keys.LeftControl) && InputManager.IsKeyPressed(Keys.N))
                    PlayNextSong();
            
            // Pause Game
            if (InputManager.IsKeyPressed(Keys.Escape)) currentScene = scenes["Pause"];

            // Cinema Mode
            if (InputManager.IsKeyPressed(Keys.CapsLock)) inCinema = !inCinema;

            // Switch Perspective
            if (InputManager.IsKeyDown(Keys.LeftShift) && InputManager.IsKeyPressed(Keys.Tab))
                SwitchPerspective();

            // Reset Perspectve to Default
            if (InputManager.IsKeyDown(Keys.LeftShift) && InputManager.IsKeyPressed(Keys.R))
                DefaultView();

            // Zoom Functionality
            int scrollDelta = InputManager.ScrollWheelDelta;
            const float zoomSpeed = 0.001f;

            switch (cameraMode)
            {
                case 0: // Default Camera
                    // Pan Camera (X, Y) axis
                    if (InputManager.IsKeyDown(Keys.W))
                        camera1.Transform.LocalPosition += new Vector3(0, 10000 * Time.ElapsedGameTime, 0);
                    if (InputManager.IsKeyDown(Keys.S))
                        camera1.Transform.LocalPosition += new Vector3(0, -10000 * Time.ElapsedGameTime, 0);
                    if (InputManager.IsKeyDown(Keys.A))
                        camera1.Transform.LocalPosition += new Vector3(-10000 * Time.ElapsedGameTime, 0, 0);
                    if (InputManager.IsKeyDown(Keys.D))
                        camera1.Transform.LocalPosition += new Vector3(10000 * Time.ElapsedGameTime, 0, 0);
                    // Rotate Camera
                    if (InputManager.IsKeyDown(Keys.LeftShift) && InputManager.IsKeyDown(Keys.Up))
                        camera1Transform.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.Right, Time.ElapsedGameTime);
                    if (InputManager.IsKeyDown(Keys.LeftShift) && InputManager.IsKeyDown(Keys.Down))
                        camera1Transform.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.Left, Time.ElapsedGameTime);
                    if (InputManager.IsKeyDown(Keys.LeftShift) && InputManager.IsKeyDown(Keys.Left))
                        camera1Transform.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.Up, Time.ElapsedGameTime);
                    if (InputManager.IsKeyDown(Keys.LeftShift) && InputManager.IsKeyDown(Keys.Right))
                        camera1Transform.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.Down, Time.ElapsedGameTime);
                    camera1.UpdateFieldOfView(scrollDelta * zoomSpeed);
                    break;
                case 1: // 2nd Camera
                    //// Pan Camera (X, Y) axis
                    //if (InputManager.IsKeyDown(Keys.W))
                    //    camera2.Transform.LocalPosition += new Vector3(0, 0, -10000 * Time.ElapsedGameTime);
                    //if (InputManager.IsKeyDown(Keys.S))
                    //    camera2.Transform.LocalPosition += new Vector3(0, 0, 10000 * Time.ElapsedGameTime);
                    //if (InputManager.IsKeyDown(Keys.A))
                    //    camera2.Transform.LocalPosition += new Vector3(-10000 * Time.ElapsedGameTime, 0, 0);
                    //if (InputManager.IsKeyDown(Keys.D))
                    //    camera2.Transform.LocalPosition += new Vector3(10000 * Time.ElapsedGameTime, 0, 0);
                    //// Rotate Camera
                    //if (InputManager.IsKeyDown(Keys.LeftShift) && InputManager.IsKeyDown(Keys.Up))
                    //    camera2Transform.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.Right, Time.ElapsedGameTime);
                    //if (InputManager.IsKeyDown(Keys.LeftShift) && InputManager.IsKeyDown(Keys.Down))
                    //    camera2Transform.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.Left, Time.ElapsedGameTime);
                    //if (InputManager.IsKeyDown(Keys.LeftShift) && InputManager.IsKeyDown(Keys.Left))
                    //    camera2Transform.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.Up, Time.ElapsedGameTime);
                    //if (InputManager.IsKeyDown(Keys.LeftShift) && InputManager.IsKeyDown(Keys.Right))
                    //    camera2Transform.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.Down, Time.ElapsedGameTime);
                    //camera2.UpdateFieldOfView(scrollDelta * zoomSpeed);
                    break;
            }


            // Media Player State
            if (MediaPlayer.State == MediaState.Stopped)
            {
                // Update the intermission timer
                songIntermission += gameTime.ElapsedGameTime;

                if (songIntermission >= TimeSpan.FromSeconds(2))
                {
                    songIntermission = TimeSpan.Zero;
                    PlayNextSong();
                }
            }

            // Fade-in effect
            if (fadeInProgress < fadeInDuration)
            {
                fadeInProgress += gameTime.ElapsedGameTime;
                // Gradually increase volume over time
                MediaPlayer.Volume = (float)(fadeInProgress.TotalSeconds / fadeInDuration.TotalSeconds) * musicVolume;

            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            currentScene.Draw();

            base.Draw(gameTime);
        }

        // Scene Methods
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

            _spriteBatch.Draw(MainMenuBG, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.White);

            _spriteBatch.End();
        }

        void PlayUpdate()
        {
            foreach (GUIElement element in guiElements)
                element.Update();

            // Call the Revenue and Matainence Managers
            RevenueManager();
            MaintenanceManager();
            LevelManager();



        }

        void PlayDraw()
        { 
                activeCamera = getActiveCamera();
                cycleList.isActive = false;
                
                // Begin drawing the skybox image
                _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Opaque); // Opaque blending for the skybox
                _spriteBatch.Draw(citySky,
                                  new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight),
                                  Color.White);
                _spriteBatch.End();

                // Begin drawing with the SpriteBatch
                _spriteBatch.Begin();
            


                  GraphicsDevice.DepthStencilState = DepthStencilState.Default;
                // Draw Ground Plane
                Vector3 groundRotationAxis = Vector3.Left; // Z-axis
                float groundRotationAngleZ = MathHelper.ToRadians(90); // Example: 45-degree rotation on the Z-axis
                DrawModel(groundPlane, new Vector3(0, 0, -20000), 3000f, groundRotationAngleZ, groundRotationAxis, activeCamera, groundTexture);

            
                foreach (Building building in buildings)
                {
                    building.Draw();
                }


                    //DrawModel(largeBuildingB, new Vector3(0, -20, 0), 200f, 0f, Vector3.Zero, activeCamera, texture);

            // Draw HUD while not in Cinema Mode
            if (!inCinema)
                {
                    barheight = 0;

                    // Draw HUD
                    _spriteBatch.Draw(HUD, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, 130), Color.White);
                    _spriteBatch.Draw(buildButton, new Rectangle(1530, 862, 215, 110), Color.White);

                    // Money
                    _spriteBatch.DrawString(font, currency.GetBalance().ToString("N0"), new Vector2(1675, 48), Color.AntiqueWhite, 0f, Vector2.Zero, 2.5f, SpriteEffects.None, 0f);

                    // Score
                     _spriteBatch.DrawString(font, scoreManager().ToString("N0"), new Vector2(1350, 48), Color.AntiqueWhite, 0f, Vector2.Zero, 2.5f, SpriteEffects.None, 0f);

                    // Week, Day, Hour
                    _spriteBatch.DrawString(font, cityTime.GetWeek().ToString("N0"), new Vector2(570 - 280, 22), Color.White, 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0f);
                    _spriteBatch.DrawString(font, cityTime.GetDay().ToString("N0"), new Vector2(570 - 150, 22), Color.White, 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0f);
                    _spriteBatch.DrawString(font, cityTime.GetHour().ToString("N0"), new Vector2(570, 22), Color.White, 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0f);
                    _spriteBatch.DrawString(font, cityTime.GetAMPM().ToString(), new Vector2(599, 22), Color.White, 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0f);

                    // Level
                    _spriteBatch.DrawString(font, LevelManager().ToString(), new Vector2(570 - 280, 74), Color.White, 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0f);
                    
                    // Happinss
                    _spriteBatch.DrawString(font, Happiness().ToString() + " %", new Vector2(800 - 280, 74), Color.White, 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0f);

                       

                    // Draw Help Overlay
                    if (toggleHelp) _spriteBatch.Draw(helpOverlay, new Rectangle(443, 150, 1091, 864), Color.White);

                    helpButton.isActive = true;
                if (cameraMode == 0)
                {
                    if (inBuildingMode)
                    {
                        cycleList.isActive = true;

                        switch (listMode)
                        {
                            case 0:
                                _spriteBatch.Draw(smallBuildList, new Rectangle(1530, 190, 298, 623), Color.White);

                                smallA.isActive = true;
                                smallB.isActive = true;
                                smallC.isActive = true;
                                smallD.isActive = true;

                                largeA.isActive = false;
                                largeB.isActive = false;
                                largeC.isActive = false;
                                largeD.isActive = false;

                                _spriteBatch.DrawString(font, "x " + smallBuildingACount.ToString(), new Vector2(1700, 265), Color.AliceBlue, 0f, Vector2.Zero, 1.3f, SpriteEffects.None, 0f);
                                _spriteBatch.DrawString(font, "x " + smallBuildingBCount.ToString(), new Vector2(1700, 265 + 170), Color.AliceBlue, 0f, Vector2.Zero, 1.3f, SpriteEffects.None, 0f);
                                _spriteBatch.DrawString(font, "x " + smallBuildingCCount.ToString(), new Vector2(1700, 265 + (170 * 2)), Color.AliceBlue, 0f, Vector2.Zero, 1.3f, SpriteEffects.None, 0f);
                                _spriteBatch.DrawString(font, "x " + smallBuildingDCount.ToString(), new Vector2(1700, 265 + (170 * 3)), Color.AliceBlue, 0f, Vector2.Zero, 1.3f, SpriteEffects.None, 0f);
                                break;
                            case 1:
                                _spriteBatch.Draw(largeBuildList, new Rectangle(1530, 190, 298, 623), Color.White);

                                largeA.isActive = true;
                                largeB.isActive = true;
                                largeC.isActive = true;
                                largeD.isActive = true;

                                smallA.isActive = false;
                                smallB.isActive = false;
                                smallC.isActive = false;
                                smallD.isActive = false;

                                _spriteBatch.DrawString(font, "x " + largeBuildingACount.ToString(), new Vector2(1700, 265), Color.AliceBlue, 0f, Vector2.Zero, 1.3f, SpriteEffects.None, 0f);
                                _spriteBatch.DrawString(font, "x " + largeBuildingBCount.ToString(), new Vector2(1700, 265 + 170), Color.AliceBlue, 0f, Vector2.Zero, 1.3f, SpriteEffects.None, 0f);
                                _spriteBatch.DrawString(font, "x " + largeBuildingCCount.ToString(), new Vector2(1700, 265 + (170 * 2)), Color.AliceBlue, 0f, Vector2.Zero, 1.3f, SpriteEffects.None, 0f);
                                _spriteBatch.DrawString(font, "x " + largeBuildingDCount.ToString(), new Vector2(1700, 265 + (170 * 3)), Color.AliceBlue, 0f, Vector2.Zero, 1.3f, SpriteEffects.None, 0f);
                                break;
                        }
                    }
                }
                
            }

            // Variable to store the initial frame counter value when toggling
            int initialFrameCounter = 0;

            if (inCinema)
            {
                helpButton.isActive = false;

                if (frameCounter % 1 == 0) barheight += 4;
                if (barheight >= 128) barheight = 128;

                // Draw top and bottom bar
                _spriteBatch.Draw(cinemaBar, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, barheight), Color.White);
                _spriteBatch.Draw(cinemaBar, new Rectangle(0, _graphics.PreferredBackBufferHeight - barheight, _graphics.PreferredBackBufferWidth, barheight), Color.White);

                // Camera Modes
                activeCamera = camera1;

                // Apply a depth effect
                activeCamera.Transform.LocalPosition += new Vector3((-frameCounter / ((cinemaCameraSpeedFactor + 1) * 100)), 0, 0);

                // If 8 seconds have passed, toggle the cinema view and reset frameCounter
                if (frameCounter % (60 * 8) == 0)
                {
                    toggleCinema();
                    DefaultView();

                    // Reset the frame counter to prevent speed-up after toggling
                    initialFrameCounter = frameCounter;
                }

                // Optionally, you can reset the camera position or other settings if necessary
                if (initialFrameCounter != 0 && frameCounter > initialFrameCounter + 60 * 8)
                {
                    // Reset frameCounter to initialFrameCounter after the toggle effect
                    frameCounter = initialFrameCounter;
                }
            }


            _spriteBatch.End();

        }

        void PlayMode(GUIElement element)
        {
            currentScene = scenes["PlayMode"];
            sceneHistory.Push(currentScene);
            inPlay = !inPlay;
        }

        void Pause(GUIElement element)
        {
            sceneHistory.Push(currentScene);  // Push the current scene (PlayMode) onto the stack
            currentScene = scenes["Pause"];   // Switch to the Pause scene
            inPause = true;

        }
        void PauseUpdate()
        {
            foreach (var element in guiElements)
                element.Update();
        }
        void PauseDraw() 
        {
            _spriteBatch.Begin();

            _spriteBatch.Draw(pauseBG, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.White);

            _spriteBatch.End();
        }
        void InfoUpdate() 
        {
            foreach (var element in guiElements)
                element.Update();
        }
        void InfoDraw()
        {
            _spriteBatch.Begin();

            _spriteBatch.Draw(keyControlsBG, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.White);

            _spriteBatch.End();
        }
        void DisplayControls(GUIElement element)
        {
            currentScene = scenes["Info"];

            // Push the current scene "Info" onto the stack
            sceneHistory.Push(currentScene);
        }
        void ReturnToScene(GUIElement element)
        {
            // Check if there are any scenes in the stack
            if (sceneHistory.Count > 1)
            {
                sceneHistory.Pop();
                currentScene = sceneHistory.Peek();
            }
        }
        void Resume(GUIElement element)
        {
            // Check if there are any scenes in the stack
            currentScene = scenes["PlayMode"];
        }
        void Help(GUIElement element)
        {
            toggleHelp = !toggleHelp;
        }
        void BuildingMode(GUIElement element)
        {
            inBuildingMode = !inBuildingMode;
        }
        void cycleBuildingList(GUIElement element)
        {
            listMode++;
            listMode %= 2;
        }
        void ExitGame(GUIElement element)
        {
            Exit();
        }
        private void PlayNextSong()
        {
            Array soundTracks = Enum.GetValues(typeof(SoundTrack));
            int nextSongIndex = Array.IndexOf(soundTracks, currentSong) + 1;

            if (nextSongIndex >= soundTracks.Length)
            {
                nextSongIndex = 0; // Loop back to the first song
            }

            currentSong = (SoundTrack)soundTracks.GetValue(nextSongIndex);
            MediaPlayer.Play(songs[currentSong]);

            // Reset the fade-in progress
            fadeInProgress = TimeSpan.Zero;
            MediaPlayer.Volume = 0;  // Start with volume at 0
        }

        private void ToggleMute()
        {
            if (isMuted) MediaPlayer.Volume = musicVolume;
            
            else
            {
                // Mute: Store the current volume and set it to 0
                musicVolume = MediaPlayer.Volume;
                MediaPlayer.Volume = 0f;  
            }

            isMuted = !isMuted;
        }

        private static void VolumeUp()
        {
            playerChangedVolume = true;
            MediaPlayer.Volume += 0.1f;
        }

        private static void VolumeDown()
        {
            playerChangedVolume = true;
            MediaPlayer.Volume -= 0.1f;
        }

        void toggleCinema()
        {
            inCinema = !inCinema;
            cinemaCameraSpeedFactor++;
        }
        void SwitchPerspective()
        {
            cameraMode++;
            cameraMode %= 2;
        }

        void DefaultView()
        {
            cameraMode = 0;
            activeCamera.Transform.LocalRotation = Quaternion.Identity;
            activeCamera.Transform.LocalPosition = new Vector3(CameraStartPos.Camera1X, CameraStartPos.Camera1Y, CameraStartPos.Camera1Z);
        }

        Camera getActiveCamera()
        {
            switch (cameraMode)
            {
                case 0:
                    return camera1;
                case 1:
                    camera1.Transform.LocalRotation = Quaternion.CreateFromAxisAngle(Vector3.Right, MathHelper.ToRadians(-90));
                    camera1.Transform.localPosition = new Vector3(0, 50000, -20000);
                    return camera1;
   
            }

            return null;
        }

        void addBuilding(Model model, Transform objTransform, Camera activeCamera, ContentManager content, GraphicsDevice graphicsDevice, String filename, float shininess, Texture2D texture)
        {
            Building newBuilding = new Building();
            buildings.Add(newBuilding);
            newBuilding.Add<Renderer>(new Renderer(model, objTransform, activeCamera, content, graphicsDevice, light, 1,
                        filename, 20f, texture));
        }

        void DrawModel(Model model, Vector3 position, float scale, float rotationAngle, Vector3 rotationAxis, Camera activeCamera, Texture2D texture)
        {
            Matrix scaleMatrix = Matrix.CreateScale(scale);
            Matrix rotationMatrix = Matrix.CreateFromAxisAngle(rotationAxis, rotationAngle);
            Matrix translationMatrix = Matrix.CreateTranslation(position);
            Matrix worldMatrix = scaleMatrix * rotationMatrix * translationMatrix;

            foreach (ModelMesh mesh in model.Meshes)
            {
                foreach (BasicEffect meshEffect in mesh.Effects)
                {
                    meshEffect.EnableDefaultLighting();

                    // Set ambient, diffuse, and specular colors from the current light
                    meshEffect.DiffuseColor = Light.Current.Diffuse.ToVector3();
                    meshEffect.AmbientLightColor = Light.Current.Ambient.ToVector3();
                    meshEffect.SpecularColor = Light.Current.Specular.ToVector3();
                    meshEffect.SpecularPower = 60;

                    meshEffect.World = worldMatrix;
                    meshEffect.View = activeCamera.View;
                    meshEffect.Projection = activeCamera.Projection;

                    meshEffect.TextureEnabled = true;
                    meshEffect.Texture = texture; // Assign the texture to the mesh

                    
                }
                mesh.Draw();
            }
        }
        void ButtonStateManager()
        {
            string currentSceneName = null;
            foreach (var scene in scenes)
            {
                if (scene.Value == currentScene)
                {
                    currentSceneName = scene.Key;
                    break;
                }
            }

            // Use the currentSceneName in your switch statement
            switch (currentSceneName)
            {
                case "Menu":
                    // Handle button state for Menu scene
                    playButton.isActive = true;
                    infoButton.isActive = true;
                    exitButton.isActive = true;

                    buildingButton.isActive = false;
                    helpButton.isActive     = false;
                    returnButton.isActive   = false;
                    resumeButton.isActive   = false;
                    
                    smallA.isActive = false;
                    smallB.isActive = false;
                    smallC.isActive = false;
                    smallD.isActive = false;

                    largeA.isActive = false;
                    largeB.isActive = false;
                    largeC.isActive = false;
                    largeD.isActive = false;
                    break;

                case "PlayMode":
                    // Handle button state for PlayMode scene

                    buildingButton.isActive = true;
                    helpButton.isActive     = true;

                    pauseButton.isActive  = false;
                    playButton.isActive   = false;
                    returnButton.isActive = false;
                    resumeButton.isActive = false;
                    exitButton.isActive   = false;
                    infoButton.isActive   = false;

                    smallA.isActive = false;
                    smallB.isActive = false;
                    smallC.isActive = false;
                    smallD.isActive = false;

                    largeA.isActive = false;
                    largeB.isActive = false;
                    largeC.isActive = false;
                    largeD.isActive = false;
                    break;

                case "Pause":
                    // Handle button state for Pause scene
                    resumeButton.isActive = true;
                    infoButton.isActive   = true;
                    exitButton.isActive   = true;

                    helpButton.isActive   = false;
                    playButton.isActive   = false;
                    pauseButton.isActive  = false;
                    returnButton.isActive = false;

                    smallA.isActive = false;
                    smallB.isActive = false;
                    smallC.isActive = false;
                    smallD.isActive = false;

                    largeA.isActive = false;
                    largeB.isActive = false;
                    largeC.isActive = false;
                    largeD.isActive = false;

                    break;

                case "Info":
                    // Handle button state for Info scene
                    returnButton.isActive = true;

                    helpButton.isActive   = false;
                    playButton.isActive   = false;
                    infoButton.isActive   = false;
                    exitButton.isActive   = false;
                    resumeButton.isActive = false;

                    smallA.isActive = false;
                    smallB.isActive = false;
                    smallC.isActive = false;
                    smallD.isActive = false;

                    largeA.isActive = false;
                    largeB.isActive = false;
                    largeC.isActive = false;
                    largeD.isActive = false;
                    break;

                default:
                    // Set all button states to false
                    helpButton.isActive   = false;
                    resumeButton.isActive = false;
                    infoButton.isActive   = false;
                    exitButton.isActive   = false; 
                    playButton.isActive   = false;
                    pauseButton.isActive  = false;
                    returnButton.isActive = false;

                    smallA.isActive = false;
                    smallB.isActive = false;
                    smallC.isActive = false;
                    smallD.isActive = false;

                    largeA.isActive = false;
                    largeB.isActive = false;
                    largeC.isActive = false;
                    largeD.isActive = false;
                    break;
            }
        }

        private int smallBuildingOffsetIndex = 0;
        private int largeBuildingOffsetIndex = 0;
        private Vector3 offsetStep = new Vector3(1550, 0, 0); // Offset for each new building
        
        private int smallBuildingACount = 0;
        private int smallBuildingBCount = 0;
        private int smallBuildingCCount = 0;
        private int smallBuildingDCount = 0;
        private int largeBuildingACount = 0;
        private int largeBuildingBCount = 0;
        private int largeBuildingCCount = 0;
        private int largeBuildingDCount = 0;

        public void PurchaseSmallA(GUIElement element)
        {
            Vector3 initialPosition;
           
            if (smallBuildingACount < 25)
            {
                if (smallBuildingACount < 10) initialPosition = new Vector3(-7000, 0, -15000);

                else initialPosition = new Vector3(-40000, 0, 8000);

                if (currency.Spend((int)Building.BuildingPrice.small_A)) // Deducts currency only if the player can afford
                {
                    // Create a new building object
                    Building smallBuilding_A = new Building("SmallBuildingA");

                    // Calculate new position using offset
                    Vector3 positionOffset = offsetStep * smallBuildingACount; // Use the count directly for offset
                    smallBuilding_A.Transform.Position = initialPosition + positionOffset;
                    smallBuilding_A.Transform.LocalScale = new Vector3(100f, 100f, 100f);

                    // Create and add a Renderer component
                    Renderer smallBuildingRenderer = new Renderer(
                        objModel: smallBuildingA,
                        objTransform: smallBuilding_A.Transform,
                        camera: activeCamera,
                        content: Content,
                        graphicsDevice: GraphicsDevice,
                        light: light,
                        currentTechnique: 0,
                        filename: null,
                        shininess: 0.5f,
                        texture: texture
                    );
                    smallBuilding_A.Add(smallBuildingRenderer);

                    // Add the new building to the list
                    buildings.Add(smallBuilding_A);

                    // Increment the count only after the building is successfully added
                    smallBuildingACount++;
                }
            }
        }

        public void PurchaseSmallB(GUIElement element)
        {
            Vector3 initialPosition;

            if (smallBuildingBCount < 20)
            {
                if (smallBuildingBCount < 7) initialPosition = new Vector3(-7000, 0, 0);

                else initialPosition = new Vector3(-35000, 0, -35000);


                if (currency.Spend((int)Building.BuildingPrice.small_B))
                {
                    // Create a new building object
                    Building smallBuilding_B = new Building("SmallBuildingB");

                    // Calculate new position using offset
                    Vector3 positionOffset = offsetStep * smallBuildingOffsetIndex;
                    smallBuilding_B.Transform.Position = initialPosition + positionOffset;
                    smallBuilding_B.Transform.LocalScale = new Vector3(150f, 150f, 150f);

                    // Create and add a Renderer component
                    Renderer smallBuildingRenderer = new Renderer(
                        objModel: smallBuildingB,
                        objTransform: smallBuilding_B.Transform,
                        camera: activeCamera,
                        content: Content,
                        graphicsDevice: GraphicsDevice,
                        light: light,
                        currentTechnique: 0,
                        filename: null,
                        shininess: 0.5f,
                        texture: texture
                    );
                    smallBuilding_B.Add(smallBuildingRenderer);

                    // Add the new building to the list
                    buildings.Add(smallBuilding_B);

                    // Increment the offset index for the next building
                    smallBuildingOffsetIndex += 1;
                    smallBuildingBCount++;
                }
            }
        }

        public void PurchaseSmallC(GUIElement element)
        {
            Vector3 initialPosition;

            // Limit to 15 Buildings
            if (smallBuildingCCount < 15)
            {
                if (smallBuildingCCount < 8) initialPosition = new Vector3(-40000, 0, -20000);
               
                else initialPosition = new Vector3(-20000, 0, -42000);

                if (currency.Spend((int)Building.BuildingPrice.small_C))
                {
                    // Create a new building object
                    Building smallBuilding_C = new Building("SmallBuildingC");

                    // Calculate new position using offset
                    Vector3 positionOffset = offsetStep * smallBuildingOffsetIndex;
                    smallBuilding_C.Transform.Position = initialPosition + positionOffset;
                    smallBuilding_C.Transform.LocalScale = new Vector3(160f, 160f, 160f);

                    // Create and add a Renderer component
                    Renderer smallBuildingRenderer = new Renderer(
                        objModel: smallBuildingC,
                        objTransform: smallBuilding_C.Transform,
                        camera: camera1,
                        content: Content,
                        graphicsDevice: GraphicsDevice,
                        light: light,
                        currentTechnique: 0,
                        filename: null,
                        shininess: 0.7f,
                        texture: texture
                    );
                    smallBuilding_C.Add(smallBuildingRenderer);

                    // Add the new building to the list
                    buildings.Add(smallBuilding_C);

                    // Increment the offset index for the next building
                    smallBuildingOffsetIndex += 1;
                    smallBuildingCCount++;
                }
            }
        }
        public void PurchaseSmallD(GUIElement element)
        {
            Vector3 initialPosition;

            // Limit to 12 Buildings
            if (smallBuildingDCount < 12)
            {
                // Generate initial random position
                initialPosition = new Vector3(
                    random.Next(-38000, 34000),  // X: Random horizontal range
                    0,                            // Y: Start with a fixed value
                    random.Next(-48000, 18000)   // Z: Random depth range
                );

                if (currency.Spend((int)Building.BuildingPrice.small_D))
                {
                    // Create a new building object
                    Building smallBuilding_D = new Building("SmallBuildingD");

                    // Calculate new position using offset (change the Y value)
                    Vector3 positionOffset = new Vector3(0, -offsetStep.Y * smallBuildingOffsetIndex, 0); // Vertical offset
                    smallBuilding_D.Transform.Position = initialPosition + positionOffset;
                    smallBuilding_D.Transform.LocalScale = new Vector3(160f, 160f, 160f);

                    // Create and add a Renderer component
                    Renderer smallBuildingRenderer = new Renderer(
                        objModel: smallBuildingC,
                        objTransform: smallBuilding_D.Transform,
                        camera: camera1,
                        content: Content,
                        graphicsDevice: GraphicsDevice,
                        light: light,
                        currentTechnique: 0,
                        filename: null,
                        shininess: 0.7f,
                        texture: texture
                    );
                    smallBuilding_D.Add(smallBuildingRenderer);

                    // Add the new building to the list
                    buildings.Add(smallBuilding_D);

                    // Increment the offset index for the next building
                    smallBuildingOffsetIndex += 1;
                    smallBuildingDCount++;
                }
            }
        }


        public void PurchaseLargeA(GUIElement element)
        {
            Vector3 initialPosition;
            Vector3 largeAOffsetStep = new Vector3(3500f, 0, 3500f); // Increased offset for Large A buildings

            // Limit to 10 Buildings
            if (largeBuildingACount < 10)
            {
                if (largeBuildingACount < 8) initialPosition = new Vector3(-40000, 0, -20000);
                else initialPosition = new Vector3(-30000, 0, -42000);

                if (currency.Spend((int)Building.BuildingPrice.large_A))
                {
                    // Create a new building object
                    Building largeBuilding_A = new Building("LargeBuildingA");

                    // Calculate new position using the larger offset step
                    Vector3 positionOffset = largeAOffsetStep * largeBuildingOffsetIndex;
                    largeBuilding_A.Transform.Position = initialPosition + positionOffset;
                    largeBuilding_A.Transform.LocalScale = new Vector3(300f, 300f, 300f); // Smaller scale

                    // Add a Renderer component
                    Renderer largeBuildingRenderer = new Renderer(
                        objModel: largeBuildingA,
                        objTransform: largeBuilding_A.Transform,
                        camera: camera1,
                        content: Content,
                        graphicsDevice: GraphicsDevice,
                        light: light,
                        currentTechnique: 0,
                        filename: null,
                        shininess: 0.7f,
                        texture: texture
                    );
                    largeBuilding_A.Add(largeBuildingRenderer);

                    // Add the new building to the list
                    buildings.Add(largeBuilding_A);

                    // Increment the offset index for the next building
                    largeBuildingOffsetIndex += 1;
                    largeBuildingACount++;
                }
            }
        }

        public void PurchaseLargeB(GUIElement element)
        {
            Vector3 initialPosition;
            Vector3 largeBOffsetStep = new Vector3(4000f, 0, 4000f); // Increased offset for Large B buildings

            // Limit to 10 Buildings
            if (largeBuildingBCount < 10)
            {
                if (largeBuildingBCount < 8) initialPosition = new Vector3(-20000, 0, -10000);
                else initialPosition = new Vector3(-15000, 0, -30000);

                if (currency.Spend((int)Building.BuildingPrice.large_B))
                {
                    // Create a new building object
                    Building largeBuilding_B = new Building("LargeBuildingB");

                    // Calculate new position using the larger offset step
                    Vector3 positionOffset = largeBOffsetStep * largeBuildingOffsetIndex;
                    largeBuilding_B.Transform.Position = initialPosition + positionOffset;
                    largeBuilding_B.Transform.LocalScale = new Vector3(250f, 250f, 400f); // Smaller scale

                    // Add a Renderer component
                    Renderer largeBuildingRenderer = new Renderer(
                        objModel: largeBuildingB,
                        objTransform: largeBuilding_B.Transform,
                        camera: activeCamera,
                        content: Content,
                        graphicsDevice: GraphicsDevice,
                        light: light,
                        currentTechnique: 0,
                        filename: null,
                        shininess: 0.8f,
                        texture: texture
                    );
                    largeBuilding_B.Add(largeBuildingRenderer);

                    // Add the new building to the list
                    buildings.Add(largeBuilding_B);

                    // Increment the offset index for the next building
                    largeBuildingOffsetIndex += 3;
                    largeBuildingBCount++;
                }
            }
        }

        public void PurchaseLargeC(GUIElement element)
        {
            Vector3 initialPosition;
            Vector3 largeCOffsetStep = new Vector3(4500f, 0, 4500f); // Increased offset for Large C buildings

            // Limit to 10 Buildings
            if (largeBuildingCCount < 10)
            {
                if (largeBuildingCCount < 8) initialPosition = new Vector3(-35000, 0, -25000);
                else initialPosition = new Vector3(-27000, 0, -40000);

                if (currency.Spend((int)Building.BuildingPrice.large_C))
                {
                    // Create a new building object
                    Building largeBuilding_C = new Building("LargeBuildingC");

                    // Calculate new position using the larger offset step
                    Vector3 positionOffset = largeCOffsetStep * largeBuildingOffsetIndex;
                    largeBuilding_C.Transform.Position = initialPosition + positionOffset;
                    largeBuilding_C.Transform.LocalScale = new Vector3(350f, 350f, 350f); // Smaller scale

                    // Add a Renderer component
                    Renderer largeBuildingRenderer = new Renderer(
                        objModel: largeBuildingC,
                        objTransform: largeBuilding_C.Transform,
                        camera: activeCamera,
                        content: Content,
                        graphicsDevice: GraphicsDevice,
                        light: light,
                        currentTechnique: 0,
                        filename: null,
                        shininess: 0.85f,
                        texture: texture
                    );
                    largeBuilding_C.Add(largeBuildingRenderer);

                    // Add the new building to the list
                    buildings.Add(largeBuilding_C);

                    // Increment the offset index for the next building
                    largeBuildingOffsetIndex += 3;
                    largeBuildingCCount++;
                }
            }
        }

        public void PurchaseLargeD(GUIElement element)
        {
            Vector3 initialPosition;
            Vector3 largeDOffsetStep = new Vector3(5000f, 0, 5000f); // Increased offset for Large D buildings

            // Limit to 10 Buildings
            if (largeBuildingDCount < 4)
            {
                if (largeBuildingDCount < 8) initialPosition = new Vector3(-30000, 0, -55000);
                else initialPosition = new Vector3(-20000, 0, -45000);

                if (currency.Spend((int)Building.BuildingPrice.large_D))
                {
                    // Create a new building object
                    Building largeBuilding_D = new Building("LargeBuildingD");

                    // Calculate new position using the larger offset step
                    Vector3 positionOffset = largeDOffsetStep * largeBuildingOffsetIndex;
                    largeBuilding_D.Transform.Position = initialPosition + positionOffset;
                    largeBuilding_D.Transform.LocalScale = new Vector3(600f, 600f, 600f); // Smaller scale

                    // Add a Renderer component
                    Renderer largeBuildingRenderer = new Renderer(
                        objModel: largeBuildingD,
                        objTransform: largeBuilding_D.Transform,
                        camera: activeCamera,
                        content: Content,
                        graphicsDevice: GraphicsDevice,
                        light: light,
                        currentTechnique: 0,
                        filename: null,
                        shininess: 0.9f,
                        texture: texture
                    );
                    largeBuilding_D.Add(largeBuildingRenderer);

                    // Add the new building to the list
                    buildings.Add(largeBuilding_D);

                    // Increment the offset index for the next building
                    largeBuildingOffsetIndex += 3;
                    largeBuildingDCount++;
                }
            }
        }




        private int lastDayChecked = -1; // Keeps track of the last day revenue was processed
        int totalRevenue = 0;
        public int RevenueManager()
        {
            
            // Check if a new day has started
            if (cityTime.Days != lastDayChecked)
            {
                lastDayChecked = cityTime.Days; // Update the last checked day

                int revenueSmallA = (int)Building.BuildingRevenue.small_A * smallBuildingACount;
                int revenueSmallB = (int)Building.BuildingRevenue.small_B * smallBuildingBCount;
                int revenueSmallC = (int)Building.BuildingRevenue.small_C * smallBuildingCCount;
                int revenueSmallD = (int)Building.BuildingRevenue.small_D * smallBuildingDCount;
                int revenueLargeA = (int)Building.BuildingRevenue.large_A * largeBuildingACount;
                int revenueLargeB = (int)Building.BuildingRevenue.large_B * largeBuildingBCount;
                int revenueLargeC = (int)Building.BuildingRevenue.large_C * largeBuildingCCount;
                int revenueLargeD = (int)Building.BuildingRevenue.large_D * largeBuildingDCount;

                currency.Earn( revenueSmallA + revenueSmallB + revenueSmallC + revenueSmallD +
                               revenueLargeA + revenueLargeB + revenueLargeC + revenueLargeD );

                totalRevenue = (revenueSmallA + revenueSmallB + revenueSmallC + revenueSmallD +
                               revenueLargeA + revenueLargeB + revenueLargeC + revenueLargeD);
            }


            return totalRevenue;
        }

        private int lastMaintenanceWeek = -1; // Ensure this is initialized properly
        private int totalMaintenanceCost = 0;

        public int MaintenanceManager()
        {
            // Deduct maintenance costs only if a new week has started
            if (cityTime.Weeks != lastMaintenanceWeek)
            {
                lastMaintenanceWeek = cityTime.Weeks; // Update the last checked week

                int maintenanceCostSmallA = (int)Building.BuildingMaintenance.small_A * smallBuildingACount;
                int maintenanceCostSmallB = (int)Building.BuildingMaintenance.small_B * smallBuildingBCount;
                int maintenanceCostSmallC = (int)Building.BuildingMaintenance.small_C * smallBuildingCCount;
                int maintenanceCostSmallD = (int)Building.BuildingMaintenance.small_D * smallBuildingDCount;
                int maintenanceCostLargeA = (int)Building.BuildingMaintenance.large_A * largeBuildingACount;
                int maintenanceCostLargeB = (int)Building.BuildingMaintenance.large_B * largeBuildingBCount;
                int maintenanceCostLargeC = (int)Building.BuildingMaintenance.large_C * largeBuildingCCount;
                int maintenanceCostLargeD = (int)Building.BuildingMaintenance.large_D * largeBuildingDCount;

                totalMaintenanceCost     = maintenanceCostSmallA + maintenanceCostSmallB + maintenanceCostSmallC +
                                           maintenanceCostSmallD + maintenanceCostLargeA + maintenanceCostLargeB +
                                           maintenanceCostLargeC + maintenanceCostLargeD;

                if (currency.GetBalance() >= totalMaintenanceCost) // Ensure we have enough currency
                {
                    currency.Spend(totalMaintenanceCost);
                }
                
            }

            return totalMaintenanceCost;
        }

        private float currentLevel = 0;
        float LevelManager()
        {
            currentLevel = (Building.BuildingLevelFactor.small_A * smallBuildingACount) +
                           (Building.BuildingLevelFactor.small_B * smallBuildingBCount) +
                           (Building.BuildingLevelFactor.small_C * smallBuildingCCount) +
                           (Building.BuildingLevelFactor.small_D * smallBuildingDCount) +
                           (Building.BuildingLevelFactor.large_A * largeBuildingACount) +
                           (Building.BuildingLevelFactor.large_B * largeBuildingBCount) +
                           (Building.BuildingLevelFactor.large_C * largeBuildingCCount) +
                           (Building.BuildingLevelFactor.large_D * largeBuildingDCount);
            
            return (int)currentLevel;
        }

        int scoreManager()
        {
            // Score calculation could involve several factors, such as:
            // 1. Revenue (higher revenue leads to a higher score)
            // 2. Maintenance costs (less maintenance costs could result in a higher score)
            // 3. Current level (higher level could yield a higher score)
            // You can adjust the weights based on your game's mechanics.

            int revenueScore = totalRevenue / 10;  // Scale down the revenue
            int maintenanceScore = Math.Max(0, (1000 - totalMaintenanceCost) / 10);  // Inverse scoring for maintenance cost
            int levelScore = (int)currentLevel;  // Direct score based on current level

            // Combine the scores (you can adjust the weight as per your game's design)
            int totalScore = revenueScore * maintenanceScore * levelScore;

            // Optionally, apply some multiplier or cap to ensure the score doesn't go beyond a limit
            totalScore = Math.Min(totalScore, 1000);  // Example: cap score at 1 million

            return totalScore;
        }

        int Happiness()
        {
            // Calculate the total happiness for each building type based on the count of each building
            int happinessSmallA = (int)BuildingHappiness.small_A * smallBuildingACount;
            int happinessSmallB = (int)BuildingHappiness.small_B * smallBuildingBCount;
            int happinessSmallC = (int)BuildingHappiness.small_C * smallBuildingCCount;
            int happinessSmallD = (int)BuildingHappiness.small_D * smallBuildingDCount;
            int happinessLargeA = (int)BuildingHappiness.large_A * largeBuildingACount;
            int happinessLargeB = (int)BuildingHappiness.large_B * largeBuildingBCount;
            int happinessLargeC = (int)BuildingHappiness.large_C * largeBuildingCCount;
            int happinessLargeD = (int)BuildingHappiness.large_D * largeBuildingDCount;

            // Total happiness from all buildings
            int totalHappiness = happinessSmallA + happinessSmallB + happinessSmallC + happinessSmallD +
                                 happinessLargeA + happinessLargeB + happinessLargeC + happinessLargeD;

            // Calculate the total possible happiness (assuming all buildings are maximized in happiness)
            // We will multiply the happiness value of each building type by the maximum count (e.g., maximum number of each building)
            int totalPossibleHappiness = (int)BuildingHappiness.small_A * 25 +
                                         (int)BuildingHappiness.small_B * 20 +
                                         (int)BuildingHappiness.small_C * 15 +
                                         (int)BuildingHappiness.small_D * 10 +
                                         (int)BuildingHappiness.large_A * largeBuildingACount +
                                         (int)BuildingHappiness.large_B * 8 +
                                         (int)BuildingHappiness.large_C * 6 +
                                         (int)BuildingHappiness.large_D * 4 ;

            // Return happiness as a fraction of total possible happiness (0 to 1)
            float happinessFraction = (float)totalHappiness / totalPossibleHappiness;

            // Optionally, return it as an integer percentage (0 to 100)
            return (int)(happinessFraction * 100);
        }


    }
}
