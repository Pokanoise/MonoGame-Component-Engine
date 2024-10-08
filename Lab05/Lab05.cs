using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI311.GameEngine;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab05
{
    public class Lab05 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // *** Lab 05 
        Model model;
        Camera camera;
        Transform modelTransform;
        Transform cameraTransform;
        Texture DiffuseTexture;
        Effect effect;

        private int currentTechnique;

        public Lab05()
        {
            _graphics = new GraphicsDeviceManager(this);

            _graphics.GraphicsProfile = GraphicsProfile.HiDef;

            Content.RootDirectory = "Content";
            IsMouseVisible = true;


        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            // *** Initilize our Managers
            InputManager.Initialize();
            Time.Initialize();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            model = Content.Load<Model>("Torus");
            modelTransform = new Transform();

            // Camera Properties
            cameraTransform = new Transform();
            //cameraTransform.LocalPosition = new Vector3(0, 10, 0);
           
            camera = new Camera();
            camera.Transform = cameraTransform;

            // *** Default Lighting ON ******************
            foreach (ModelMesh mesh in model.Meshes)
                foreach (BasicEffect effect in mesh.Effects)
                {
                    effect.EnableDefaultLighting();
                    effect.PreferPerPixelLighting = true;
                }
            //******************************************

            // Load shader effect
            effect = Content.Load<Effect>("SimpleShading");

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            float rotationSpeed = Time.ElapsedGameTime * 0.5f;

            // *** Update our Managers
            InputManager.Update();
            Time.Update(gameTime);
            //****************************

            // Camera Forward, Backward, Looking Left and Right
            if (InputManager.IsKeyDown(Keys.W))
                cameraTransform.LocalPosition += cameraTransform.Forward * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.S))
                cameraTransform.LocalPosition += cameraTransform.Backward * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.A))
                cameraTransform.Rotate(Vector3.Up, Time.ElapsedGameTime);
            if (InputManager.IsKeyDown(Keys.D))
                cameraTransform.Rotate(Vector3.Down, Time.ElapsedGameTime);


            // Camera Up, Down, Right, Left
            if (InputManager.IsKeyDown(Keys.Up))    
                cameraTransform.LocalPosition += cameraTransform.Up * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.Down))
                cameraTransform.LocalPosition += cameraTransform.Down * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.Right))
                cameraTransform.LocalPosition += cameraTransform.Right * Time.ElapsedGameTime;
            if (InputManager.IsKeyDown(Keys.Left))
                cameraTransform.LocalPosition += cameraTransform.Left * Time.ElapsedGameTime;

            // Camera Rotation
            // Rotate up and down (yaw) using Home and End (Y-axis rotation)
            if (InputManager.IsKeyDown(Keys.Home))  // Rotate up (clockwise on X-axis)
                cameraTransform.Rotate(Vector3.Right, rotationSpeed);
            if (InputManager.IsKeyDown(Keys.End))  // Rotate down (counterclockwise on X-axis)
                cameraTransform.Rotate(Vector3.Right, -rotationSpeed);

            // Rotate left and right (pitch) using Insert and Delete (Y-axis rotation)
            if (InputManager.IsKeyDown(Keys.Insert))  // Rotate left (counterclockwise on Y-axis)
                cameraTransform.Rotate(Vector3.Up, rotationSpeed);
            if (InputManager.IsKeyDown(Keys.PageUp))  // Rotate right (clockwise on Y-axis)
                cameraTransform.Rotate(Vector3.Up, -rotationSpeed);

            // Rotate around Z-axis (roll) with Page Up and Page Down
            if (InputManager.IsKeyDown(Keys.PageDown))  // Rotate clockwise on Z-axis
                cameraTransform.Rotate(Vector3.Forward, rotationSpeed);
            if (InputManager.IsKeyDown(Keys.Delete))  // Rotate counterclockwise on Z-axis
                cameraTransform.Rotate(Vector3.Forward, -rotationSpeed);

            // Increment the current technique
            if (InputManager.IsKeyDown(Keys.Tab)) currentTechnique++;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            Matrix view = camera.View;
            Matrix projection = camera.Projection;

            effect.CurrentTechnique = effect.Techniques[currentTechnique % 4]; //"0" is the first technique
            effect.Parameters["World"].SetValue(modelTransform.World);
            effect.Parameters["View"].SetValue(view);
            effect.Parameters["Projection"].SetValue(projection);
            effect.Parameters["LightPosition"].SetValue(Vector3.Backward * 10 + Vector3.Right * 5);
            effect.Parameters["CameraPosition"].SetValue(cameraTransform.Position);
            effect.Parameters["Shininess"].SetValue(20f);
            effect.Parameters["AmbientColor"].SetValue(new Vector3(0.2f, 0.2f, 0.2f));
            effect.Parameters["DiffuseColor"].SetValue(new Vector3(0.5f, 0, 0));
            
            effect.Parameters["SpecularColor"].SetValue(new Vector3(0, 0, 0.5f));
            effect.Parameters["DiffuseTexture"].SetValue(DiffuseTexture);

            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                foreach (ModelMesh mesh in model.Meshes)
                    foreach (ModelMeshPart part in mesh.MeshParts)
                    {
                        GraphicsDevice.SetVertexBuffer(part.VertexBuffer);
                        GraphicsDevice.Indices = part.IndexBuffer;
                        GraphicsDevice.DrawIndexedPrimitives(
                        PrimitiveType.TriangleList,
                        part.VertexOffset,
                        0,
                        part.PrimitiveCount);
                    }
            }

            //model.Draw(modelTransform.World, camera.View, camera.Projection);

            base.Draw(gameTime);
        }
    }
}
