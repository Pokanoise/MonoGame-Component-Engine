using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SharpDX.Direct3D9;
using System.Linq;
using CPI311.GameEngine;


namespace Lab03
{
    public class Lab03 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // *** Lab03 
        SpriteFont font;
        Model model;

        Matrix world;
        Matrix projection;
        Matrix view;


        // *** View
        Vector3 cameraPosition = Vector3.Backward * 5;
        Vector3 cameraTarget = Vector3.Zero;
        Vector3 cameraUpVector = Vector3.Up;

        // *** World
        Vector3 torusPosition = Vector3.Zero;
        Vector3 torusRotation = Vector3.Zero;
        Vector3 torusScale = Vector3.One;

        float widthOfScreen = 12;
        float heightOfScreen = 7.2f;
        float centerOfScreenX = 0;
        float centerOfScreenY = 0;



        bool debugMode = false;


        bool worldMatrixOrder = false;//false for World = Scale * Rotation * Translation
                                      //true  for World = Translation* Rotation * Scale
                                      // **********

        bool falseForPerspectiveTrueForOrthdoxal = false;
        bool instruction = true;

        public Lab03()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            InputManager.Initialize();
            Time.Initialize();


            torusPosition = Vector3.Zero;
            torusRotation = Vector3.Zero;
            torusScale = Vector3.One;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            model = Content.Load<Model>("Torus");
            font = Content.Load<SpriteFont>("Font");
            foreach (ModelMesh mesh in model.Meshes)
            {
                foreach (BasicEffect effect in mesh.Effects)
                {
                    effect.EnableDefaultLighting();
                    effect.PreferPerPixelLighting = true;
                }
            }

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            InputManager.Update();
            Time.Update(gameTime);




            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();


            if (InputManager.IsKeyPressed(Keys.H)) debugMode = !debugMode;

            if (InputManager.IsKeyPressed(Keys.Y)) instruction = !instruction;

            //Swtching between world order
            if (InputManager.IsKeyPressed(Keys.Space)) worldMatrixOrder = !worldMatrixOrder;


            //
            if (InputManager.IsKeyPressed(Keys.Tab)) falseForPerspectiveTrueForOrthdoxal = !falseForPerspectiveTrueForOrthdoxal; ;



            //Rotation Done
            float rotationSpeed = 1f;
            if (InputManager.IsKeyDown(Keys.Insert)) torusRotation.X += rotationSpeed * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.Delete)) torusRotation.X -= rotationSpeed * Time.ElapsedGameTime;

            if (InputManager.IsKeyDown(Keys.Home)) torusRotation.Y += rotationSpeed * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.End)) torusRotation.Y -= rotationSpeed * Time.ElapsedGameTime;

            if (InputManager.IsKeyDown(Keys.PageUp)) torusRotation.Z += rotationSpeed * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.PageDown)) torusRotation.Z -= rotationSpeed * Time.ElapsedGameTime;


            float speedOfScreenControl = .3f;


            //
            if (InputManager.IsKeyDown(Keys.W))
            {
                bool notClean = false;
                if (InputManager.IsKeyDown(Keys.LeftShift) || InputManager.IsKeyDown(Keys.RightShift))
                {
                    centerOfScreenY += speedOfScreenControl * Time.ElapsedGameTime;
                    notClean = true;
                }
                if (InputManager.IsKeyDown(Keys.LeftControl) || InputManager.IsKeyDown(Keys.RightControl))
                {
                    heightOfScreen += speedOfScreenControl * Time.ElapsedGameTime;
                    notClean = true;
                }


                if (!notClean)
                    cameraPosition += Vector3.Up * Time.ElapsedGameTime;

            }

            if (InputManager.IsKeyDown(Keys.S))
            {
                bool notClean = false;
                if (InputManager.IsKeyDown(Keys.LeftShift) || InputManager.IsKeyDown(Keys.RightShift))
                {
                    centerOfScreenY -= speedOfScreenControl * Time.ElapsedGameTime;
                    notClean = true;
                }
                if (InputManager.IsKeyDown(Keys.LeftControl) || InputManager.IsKeyDown(Keys.RightControl))
                {
                    heightOfScreen -= speedOfScreenControl * Time.ElapsedGameTime;
                    notClean = true;
                }


                if (!notClean)
                    cameraPosition += Vector3.Down * Time.ElapsedGameTime;

            }
            if (InputManager.IsKeyDown(Keys.A))
            {
                bool notClean = false;
                if (InputManager.IsKeyDown(Keys.LeftShift) || InputManager.IsKeyDown(Keys.RightShift))
                {
                    centerOfScreenX -= speedOfScreenControl * Time.ElapsedGameTime;
                    notClean = true;
                }
                if (InputManager.IsKeyDown(Keys.LeftControl) || InputManager.IsKeyDown(Keys.RightControl))
                {
                    widthOfScreen -= speedOfScreenControl * Time.ElapsedGameTime;
                    notClean = true;
                }


                if (!notClean)
                    cameraPosition += Vector3.Left * Time.ElapsedGameTime * 10;

            }
            if (InputManager.IsKeyDown(Keys.D))
            {
                bool notClean = false;
                if (InputManager.IsKeyDown(Keys.LeftShift) || InputManager.IsKeyDown(Keys.RightShift))
                {
                    centerOfScreenX += speedOfScreenControl * Time.ElapsedGameTime;
                    notClean = true;
                }
                if (InputManager.IsKeyDown(Keys.LeftControl) || InputManager.IsKeyDown(Keys.RightControl))
                {
                    widthOfScreen += speedOfScreenControl * Time.ElapsedGameTime;
                    notClean = true;
                }


                if (!notClean)
                    cameraPosition += Vector3.Right * Time.ElapsedGameTime * 10;


            }

            if (InputManager.IsKeyDown(Keys.Up))
            {
                if (InputManager.IsKeyDown(Keys.LeftShift) || InputManager.IsKeyDown(Keys.RightShift))
                {
                    torusScale += Vector3.One * Time.ElapsedGameTime;

                }
                else torusPosition += Vector3.Up * Time.ElapsedGameTime * 10;
            }
            if (InputManager.IsKeyDown(Keys.Down))
            {
                if (InputManager.IsKeyDown(Keys.LeftShift) || InputManager.IsKeyDown(Keys.RightShift))
                {
                    torusScale -= Vector3.One * Time.ElapsedGameTime;
                    if (torusScale.X < Vector3.Zero.X)
                        torusScale += Vector3.One * Time.ElapsedGameTime;
                }
                else torusPosition += Vector3.Down * Time.ElapsedGameTime * 10;
            }
            if (InputManager.IsKeyDown(Keys.Left))
                torusPosition += Vector3.Left * Time.ElapsedGameTime * 10;
            if (InputManager.IsKeyDown(Keys.Right))
                torusPosition += Vector3.Right * Time.ElapsedGameTime * 10;


            if (!worldMatrixOrder)
            {
                world = Matrix.CreateScale(torusScale)
                    * Matrix.CreateFromYawPitchRoll(torusRotation.X, torusRotation.Y, torusRotation.Z)
                    * Matrix.CreateTranslation(torusPosition);
            }
            else
            {
                world = Matrix.CreateTranslation(torusPosition)
                      * Matrix.CreateFromYawPitchRoll(torusRotation.X, torusRotation.Y, torusRotation.Z)
                     * Matrix.CreateScale(torusScale);
            }

            view = Matrix.CreateLookAt(cameraPosition, cameraPosition + Vector3.Forward, cameraUpVector);


            if (!falseForPerspectiveTrueForOrthdoxal)
            {
                float perspectiveModifier = 0.02f;
                // projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver2, 1.33f, .1f, 100);
                projection = Matrix.CreatePerspectiveOffCenter(centerOfScreenX - perspectiveModifier * widthOfScreen / 2, centerOfScreenX + perspectiveModifier * widthOfScreen / 2,
                                                                centerOfScreenY - perspectiveModifier * heightOfScreen / 2, centerOfScreenY + perspectiveModifier * heightOfScreen / 2
                                                                , .1f, 100);
            }
            else
            {
                projection = Matrix.CreateOrthographicOffCenter(centerOfScreenX - widthOfScreen / 2, centerOfScreenX + widthOfScreen / 2,
                                                                centerOfScreenY - heightOfScreen / 2, centerOfScreenY + heightOfScreen / 2
                                                                , .1f, 100);
            }



            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            //_spriteBatch.Begin();
            GraphicsDevice.BlendState = BlendState.Opaque;
            GraphicsDevice.DepthStencilState = new DepthStencilState();


            //***3D model Draw**************
            model.Draw(world, view, projection);
            //_spriteBatch.End();
            _spriteBatch.Begin();


            if (instruction)
            {
                int instrLine = 0;
                AddLineOfInstruction("Use WASD to change to camera position", instrLine++);
                AddLineOfInstruction("Use ctrl + WASD to change camera width and height", instrLine++);
                AddLineOfInstruction("Use shift + WASD to change camera offset center", instrLine++);
                AddLineOfInstruction("Use Arrow keys to change torus position ", instrLine++);
                AddLineOfInstruction("Use shift + up/down to change torus scale", instrLine++);
                AddLineOfInstruction("Use insert/delete/home/end/pageUp/pageDown ", instrLine++);
                AddLineOfInstruction("to change torus rotation", instrLine++);
                AddLineOfInstruction("Use space to swap world matrix between SRT and TRS", instrLine++);
                AddLineOfInstruction("Use tab to swap between Perspective and Orthographic", instrLine++);
                AddLineOfInstruction("Use H key to hide/unhide debug value", instrLine++);
                AddLineOfInstruction("Use Y key to hide/unhide instruction", instrLine++);
                //     AddLineOfInstruction("Have fun!", instrLine++);
            }


            // *** Debug Mode 2D **************
            if (debugMode)
            {
                int line = 0;


                string Camera = string.Format("Camera");
                AddLineOfDebugCode(Camera, line++);

                string WorldMatrix = string.Format("World Matrix Mode: ");
                if (!worldMatrixOrder) WorldMatrix += "< S R T >";
                else WorldMatrix += "< T R S >";
                AddLineOfDebugCode(WorldMatrix, line++);


                string CameraMode = string.Format("Camera Mode: ");
                if (!falseForPerspectiveTrueForOrthdoxal) CameraMode += "Perspective";
                else CameraMode += "Orthographic";
                AddLineOfDebugCode(CameraMode, line++);

                string cameraPos = string.Format("Camera Position: <{0:N2}, {1:N2}, {2:N2}>", cameraPosition.X, cameraPosition.Y, cameraPosition.Z);
                AddLineOfDebugCode(cameraPos, line++);

                string cameraOffPos = string.Format("Camera Offset : <{0:N2}, {1:N2}>", centerOfScreenX, centerOfScreenY);
                AddLineOfDebugCode(cameraOffPos, line++);

                string cameraHetNWed = string.Format("Camera Size Info - Height: {0:N2}  Width: {1:N2}>", heightOfScreen, widthOfScreen);
                AddLineOfDebugCode(cameraHetNWed, line++);

                string empty = string.Format("");
                AddLineOfDebugCode(empty, line++);

                string Item = string.Format("Item");
                AddLineOfDebugCode(Item, line++);

                AddLineOfDebugCode(string.Format("Item Position: <{0:N2}, {1:N2}, {2:N2}>", torusPosition.X, torusPosition.Y, torusPosition.Z), line++);
                AddLineOfDebugCode(string.Format("Item Rotation: <{0:N2}, {1:N2}, {2:N2}>", torusRotation.X, torusRotation.Y, torusRotation.Z), line++);
                AddLineOfDebugCode(string.Format("Item Scale: <{0:N2}, {1:N2}, {2:N2}>", torusScale.X, torusScale.Y, torusScale.Z), line++);

            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }

        void AddLineOfDebugCode(string content, int line)
        {
            _spriteBatch.DrawString(font, content, Vector2.UnitY * (20 + 18 * line) + Vector2.UnitX * 10, Color.DeepPink);
        }

        void AddLineOfInstruction(string content, int line)
        {
            _spriteBatch.DrawString(font, content, Vector2.UnitY * (20 + 18 * line) + Vector2.UnitX * 380, Color.Orange);
        }

    }
}