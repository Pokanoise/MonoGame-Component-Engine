using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI311.GameEngine;
using System.Collections.Generic;
using System;

using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Audio;
using System.Xml.Linq;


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

        Texture2D texture;
        SpriteFont font;

        Dictionary<String, Scene> scenes;
        Scene currentScene;

        // Scene Transition Stack
        private Stack<Scene> sceneHistory = new Stack<Scene>();

        // Buttons
        Button exitButton, fullScreenButton, playButton, infoButton, pauseButton, returnButton, resumeButton;
        List<GUIElement> guiElements;
        private SoundEffect buttonClickSound;

        bool toggleFullScreen = false;
        bool inPlay = false;
        bool inPause = false;

        // Background Images
        private Texture2D MainMenuBG, keyControlsBG, pauseBG;
    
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
        private float musicVolume = 0.5f;
        private bool isMuted = false;

        //**********************
        Model groundPlane, citizen;
        Texture2D groundTexture, citizenTexture;
        //**********************

        // Camera Properties
        Camera camera, worldCamera;
        Transform cameraTransform, worldCameraTransform;
        int cameraMode = 0;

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
                ClickSound = buttonClickSound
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

            guiElements.Add(playButton);
            guiElements.Add(infoButton);
            guiElements.Add(exitButton);
            guiElements.Add(returnButton);
            guiElements.Add(pauseButton);
            guiElements.Add(resumeButton);
            

            MainMenuBG    = Content.Load<Texture2D>("Skyline Premier");
            keyControlsBG = Content.Load<Texture2D>("ControlsPage");
            pauseBG = Content.Load<Texture2D>("Pause Screen");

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
            cameraTransform = new Transform();
            camera = new Camera();
            camera.Transform = cameraTransform;

            worldCameraTransform = new Transform();
            worldCamera = new Camera();
            worldCamera.Transform = worldCameraTransform;
            worldCameraTransform.localPosition = new Vector3(0, 30, 0);


        }

        protected override void Update(GameTime gameTime)
        {
            
            Time.Update(gameTime);
            InputManager.Update();
            currentScene.Update();
            ButtonStateManager();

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

            if (InputManager.IsKeyPressed(Keys.Escape))
            {
                currentScene = scenes["Pause"];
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
            
            
        }

        void PlayDraw()
        {
            // Begin drawing with the SpriteBatch
            _spriteBatch.Begin();

            // Rotate Plane
            Quaternion groundPlaneRotation = Quaternion.CreateFromAxisAngle(Vector3.Left, MathHelper.PiOver2);

            Vector3 groundRotationAxis = Vector3.Left; // Z-axis

            // Define the rotation angle (in radians)
            float groundRotationAngleZ = MathHelper.ToRadians(90); // Example: 45-degree rotation on the Z-axis

            // Draw the ground plane with rotation along the Z-axis
            DrawModel(groundPlane, new Vector3(0, -40, 0), 100f, groundRotationAngleZ, groundRotationAxis, worldCamera, groundTexture);

            // End drawing with the SpriteBatch
            _spriteBatch.End();
        }

        void PlayMode(GUIElement element)
        {
            currentScene = scenes["PlayMode"];
            sceneHistory.Push(currentScene);
            inPlay = !inPlay;
            MediaPlayer.Volume = 0.2f;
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

        private void VolumeUp()
        {
            MediaPlayer.Volume += 0.1f;
        }

        private void VolumeDown()
        {
            MediaPlayer.Volume -= 0.1f;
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
                    meshEffect.SpecularPower = 32;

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

                    returnButton.isActive = false;
                    resumeButton.isActive = false;
                    break;

                case "PlayMode":
                    // Handle button state for PlayMode scene
                    pauseButton.isActive = false;

                    returnButton.isActive = false;
                    resumeButton.isActive = false;
                    exitButton.isActive   = false;
                    infoButton.isActive   = false;
                    break;

                case "Pause":
                    // Handle button state for Pause scene
                    resumeButton.isActive = true;
                    infoButton.isActive   = true;
                    exitButton.isActive   = true;

                    playButton.isActive   = false;
                    pauseButton.isActive  = false;
                    returnButton.isActive = false;

                    break;

                case "Info":
                    // Handle button state for Info scene
                    returnButton.isActive = true;

                    playButton.isActive   = false;
                    infoButton.isActive   = false;
                    exitButton.isActive   = false;
                    resumeButton.isActive = false;
                    break;

                default:
                    // Set all button states to false
                    resumeButton.isActive = false;
                    infoButton.isActive   = false;
                    exitButton.isActive   = false; 
                    playButton.isActive   = false;
                    pauseButton.isActive  = false;
                    returnButton.isActive = false;
                    break;
            }
        }
    }
}
