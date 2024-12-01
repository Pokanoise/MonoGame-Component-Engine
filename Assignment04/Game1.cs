using CPI311.GameEngine;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Game1
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Camera camera;
        Light light;
        //Audio components
        SoundEffect gunSound;
        SoundEffectInstance soundInstance;
        //Visual components
        Ship ship;
        Asteroid[] asteroidList = new Asteroid[GameConstants.NumAsteroids];
        Bullet[] bulletList = new Bullet[GameConstants.NumBullets];
        //Score & background
        int score;
        Texture2D stars;
        SpriteFont lucidaConsole;
        Vector2 scorePosition = new Vector2(100, 50);
        // Particles
        ParticleManager particleManager;
        Texture2D particleTex;
        Effect particleEffect;
        Random random;

        //Audio components
        SoundEffect asteroidExplosion;
        SoundEffect shipExplosion;
        SoundEffect engineSound;

        int bulletCount, asteroidCount;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.GraphicsProfile = GraphicsProfile.HiDef;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            random = new Random();

            Time.Initialize();
            InputManager.Initialize();
            ScreenManager.Initialize(_graphics);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            ScreenManager.Setup(false, 1920, 1080);

            camera = new Camera();
            camera.Transform = new Transform();
            camera.Transform.LocalPosition = Vector3.Up * GameConstants.CameraHeight;
            camera.Transform.Rotate(Vector3.Right, - MathHelper.PiOver2);
            camera.NearPlane = GameConstants.CameraHeight - 1000f;
            camera.FarPlane = GameConstants.CameraHeight + 1000f;

            for (int i = 0; i < GameConstants.NumAsteroids; i++)
            {
                asteroidList[i] = new Asteroid(Content, camera, GraphicsDevice, light);

            }

            ship = new Ship(Content, camera, GraphicsDevice, light);
            for (int i = 0; i < GameConstants.NumBullets; i++)
                bulletList[i] = new Bullet(Content, camera, GraphicsDevice, light);
            ResetAsteroids(); // look at the below private method

            bulletCount = bulletList.Length;
            asteroidCount = asteroidList.Length;

            stars = Content.Load<Texture2D>("B1_stars");
            gunSound = Content.Load<SoundEffect>("tx0_fire1");

            asteroidExplosion = Content.Load<SoundEffect>("explosion2");
            shipExplosion = Content.Load<SoundEffect>("explosion3");
            engineSound = Content.Load<SoundEffect>("engine_2");
            soundInstance = engineSound.CreateInstance();
            //soundInstance.isLooped = true;

            // *** Particle
            particleManager = new ParticleManager(GraphicsDevice, 100);
            particleEffect = Content.Load<Effect>("ParticleShader-complete");
            particleTex = Content.Load<Texture2D>("fire");

            
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            InputManager.Update();
            Time.Update(gameTime);

            ship.Update();

            for (int i = 0; i < GameConstants.NumBullets; i++)
                bulletList[i].Update();
            for (int i = 0; i < GameConstants.NumAsteroids; i++)
                asteroidList[i].Update();

            if ((bool)InputManager.IsMousePressed(0))
            {
                for (int i = 0; i < GameConstants.NumBullets; i++)
                {
                    if (!bulletList[i].isActive)
                    {
                        bulletList[i].Rigidbody.Velocity =
                        (ship.Transform.Forward) * GameConstants.BulletSpeedAdjustment;
                        bulletList[i].Transform.LocalPosition = ship.Transform.Position +
                        (200 * bulletList[i].Transform.Forward);
                        bulletList[i].isActive = true;
                        score -= GameConstants.ShotPenalty;
                        // sound
                        soundInstance = gunSound.CreateInstance();
                        soundInstance.Play();
                        break; //exit the loop
                    }
                }
            }

            // Collsion check between Asteroids and Bullets
            Vector3 normal;
            for (int i = 0; i < asteroidList.Length; i++)
                if (asteroidList[i].isActive)
                    for (int j = 0; j < bulletList.Length; j++)
                        if (bulletList[j].isActive)
                            if (asteroidList[i].Collider.Collides(bulletList[j].Collider, out normal))
                            {
                                // Particles
                                Particle particle = particleManager.getNext();
                                particle.Position = asteroidList[i].Transform.Position;
                                particle.Velocity = new Vector3(
                                random.Next(-5, 5), 2, random.Next(-50, 50));
                                particle.Acceleration = new Vector3(0, 3, 0);
                                particle.MaxAge = random.Next(1, 6);
                                particle.Init();
                                asteroidList[i].isActive = false;
                                bulletList[j].isActive = false;
                                score += GameConstants.KillBonus;
                                break; //no need to check other bullets
                            }


            

            // particles update
            particleManager.Update();

            // Collision Check between Ship and Asteroids
            //for (int i = 0; i < asteroidList.Length; i++)
            //    if (asteroidList[i].isActive)
            //            if (asteroidList[i].Collider.Collides(ship.Collider, out normal))
            //            {
            //                // Particles
            //                Particle particle = particleManager.getNext();
            //                particle.Position = asteroidList[i].Transform.Position;
            //                particle.Velocity = new Vector3(
            //                random.Next(-5, 5), 2, random.Next(-50, 50));
            //                particle.Acceleration = new Vector3(0, 3, 0);
            //                particle.MaxAge = random.Next(1, 6);
            //                particle.Init();
            //                asteroidList[i].isActive = false;
            //                score -= GameConstants.DeathPenalty;
            //                break; //no need to check other bullets
            //            }


            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            GraphicsDevice.DepthStencilState = DepthStencilState.Default;
            _spriteBatch.Begin();
            _spriteBatch.Draw(stars, new Rectangle(0, 0, 1920, 1080), Color.White);
            //_spriteBatch.DrawString(lucidaConsole, "" + ship.Transform.Position, new Vector2(40, 40), Color.White);
            _spriteBatch.End();
            GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            GraphicsDevice.DepthStencilState = DepthStencilState.Default;

            // ship, bullets, and asteroids
            ship.Draw();
            for (int i = 0; i < GameConstants.NumBullets; i++) bulletList[i].Draw();
            for (int i = 0; i < GameConstants.NumAsteroids; i++) asteroidList[i].Draw();

            //particle draw
            GraphicsDevice.DepthStencilState = DepthStencilState.DepthRead;
            particleEffect.CurrentTechnique = particleEffect.Techniques["particle"];
            particleEffect.CurrentTechnique.Passes[0].Apply();
            particleEffect.Parameters["ViewProj"].SetValue(camera.View * camera.Projection);
            particleEffect.Parameters["World"].SetValue(Matrix.Identity);
            particleEffect.Parameters["CamIRot"].SetValue(
            Matrix.Invert(Matrix.CreateFromQuaternion(camera.Transform.Rotation)));
            particleEffect.Parameters["Texture"].SetValue(particleTex);
            particleManager.Draw(GraphicsDevice);

            GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            base.Draw(gameTime);

        }

        private void ResetAsteroids()
        {
            float xStart;
            float yStart;
            for (int i = 0; i < GameConstants.NumAsteroids; i++)
            {
                if (random.Next(2) == 0)
                    xStart = (float)-GameConstants.PlayfieldSizeX;
                else
                    xStart = (float)GameConstants.PlayfieldSizeX;
                yStart = (float)random.NextDouble() * GameConstants.PlayfieldSizeY;
                asteroidList[i] = new Asteroid(Content, camera, GraphicsDevice, light);
                // changed to localposition
                asteroidList[i].Transform.LocalPosition = new Vector3(0, 0.0f, 0);
                double angle = random.NextDouble() * 2 * Math.PI;
                asteroidList[i].Rigidbody.Velocity = new Vector3(
                -(float)Math.Sin(angle), 0, (float)Math.Cos(angle)) *
                (GameConstants.AsteroidMinSpeed + (float)random.NextDouble() *
                GameConstants.AsteroidMaxSpeed);
                asteroidList[i].isActive = true;
            }
        }
    }
}
