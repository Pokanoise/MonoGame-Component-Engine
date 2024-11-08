using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI311.GameEngine;
using System.Collections.Generic;
using System;

namespace Lab09
{
    public class Lab09 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Model cube, sphere, car;
        AStarSearch search;
        List<Vector3> path;
        int size = 100;
        Random random = new Random();

        Camera camera;
        Transform cameraTransform;

        // Car properties
        int currentPathIndex = 0;
        bool isMovingForward = true;
        float carSpeed = 50f;
        float progress = 0f;
        Transform carTransform;


        public Lab09()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            Time.Initialize();
            InputManager.Initialize();
            ScreenManager.Initialize(_graphics);

            // Search
            search = new AStarSearch(size, size); // size of grid 

            foreach (AStarNode node in search.Nodes)
                if (random.NextDouble() < 0.2)
                    search.Nodes[random.Next(size), random.Next(size)].Passable = false;

            search.Start = search.Nodes[0, 0];
            search.Start.Passable = true;
            search.End = search.Nodes[size - 1, size - 1];
            search.End.Passable = true;

           // *** Main Search Process ************
            search.Search(); // A search is made here.

           
            path = new List<Vector3>();
            AStarNode current = search.End;
            while (current != null)
            {
                path.Insert(0, current.Position);
                current = current.Parent;
            }

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            cube = Content.Load<Model>("cube");
            sphere = Content.Load<Model>("Sphere");
            car = Content.Load<Model>("Sphere");
            cameraTransform = new Transform();
            carTransform = new Transform();
            camera = new Camera();
            camera.Transform = cameraTransform;
            camera.Transform.LocalPosition = Vector3.Right * 50 +  Vector3.Backward * 50 + Vector3.Up * 50;

            cameraTransform.Rotate(Vector3.Right, -MathHelper.PiOver2);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            Time.Update(gameTime);
            InputManager.Update();

            if (InputManager.IsKeyPressed(Keys.Space))
            {
             

                // Update the AStarSearch and search again!
                while (!(search.Start = search.Nodes[random.Next(search.Cols), random.Next(search.Rows)]).Passable) ;
                while (!(search.End = search.Nodes[random.Next(search.Cols), random.Next(search.Rows)]).Passable) ;


                // *** Main Search Process ************
                search.Search(); // A search is made here.


                path = new List<Vector3>();
                AStarNode current = search.End;
                while (current != null)
                {
                    path.Insert(0, current.Position);
                    current = current.Parent;
                }

            }
            
            // generate new random field of nodes
            if (InputManager.IsKeyPressed(Keys.Enter))
            {
                // Search
                search = new AStarSearch(size, size); // size of grid 

                foreach (AStarNode node in search.Nodes)
                    if (random.NextDouble() < 0.2)
                        search.Nodes[random.Next(size), random.Next(size)].Passable = false;

                search.Start = search.Nodes[0, 0];
                search.Start.Passable = true;
                search.End = search.Nodes[size - 1, size - 1];
                search.End.Passable = true;

                // *** Main Search Process ************
                search.Search(); // A search is made here.


                path = new List<Vector3>();
                AStarNode current = search.End;
                while (current != null)
                {
                    path.Insert(0, current.Position);
                    current = current.Parent;
                }


            }

            base.Update(gameTime);

            // Check if the path is long enough
            if (path.Count > 1)
            {
                // Calculate progress based on speed and elapsed game time
                progress += carSpeed * Time.ElapsedGameTime;

                // If progress exceeds 1, move to the next point in the path
                if (progress >= 0.98f)
                {
                    progress = 0f; //

                    // Move to the next or previous point in the path depending on direction
                    if (isMovingForward)
                        currentPathIndex++;
                    else
                        currentPathIndex--;

                    // If we reach the end of the path, reverse direction
                    if (currentPathIndex >= path.Count - 1)
                    {
                        currentPathIndex = path.Count - 1; 
                        isMovingForward = false;           // Reverse direction
                    }
                    else if (currentPathIndex <= 0)
                    {
                        currentPathIndex = 0;    // Stay at the first point
                        isMovingForward = true;  // Move forward
                    }
                }

                int prevIndex = Math.Max(currentPathIndex - 1, 0);
                int nextIndex = Math.Min(currentPathIndex + 1, path.Count - 1); 
                int nextNextIndex = Math.Min(currentPathIndex + 2, path.Count - 1);

                // Catmull-Rom interpolation
                Vector3 previousPoint = path[prevIndex];
                Vector3 startPoint = path[currentPathIndex];
                Vector3 endPoint = path[nextIndex];
                Vector3 nextNextPoint = path[nextNextIndex];

                Vector3 carPosition = Vector3.CatmullRom(previousPoint, startPoint, endPoint, nextNextPoint, progress);

                carTransform.LocalPosition = carPosition;
            }

        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here
            foreach (AStarNode node in search.Nodes)
                if (!node.Passable)
                    cube.Draw(Matrix.CreateScale(0.5f, 0.05f, 0.5f) *
                       Matrix.CreateTranslation(node.Position), camera.View, camera.Projection);

            foreach (Vector3 position in path)
                sphere.Draw(Matrix.CreateScale(0.1f, 0.1f, 0.1f) *
                  Matrix.CreateTranslation(position), camera.View, camera.Projection);

            
            for (int i = 0; i < path.Count; i++)
            {
                
                float t = (float)i / (path.Count - 1);
                Color color = Color.Lerp(Color.Blue, Color.Orange, t);

                // Draw each sphere along the path
                foreach (ModelMesh mesh in sphere.Meshes)
                {
                    foreach (BasicEffect effect in mesh.Effects)
                    {
                        effect.EnableDefaultLighting();
                        effect.DiffuseColor = color.ToVector3();
                        effect.View = camera.View;
                        effect.Projection = camera.Projection;
                        effect.World = Matrix.CreateScale(0.1f) *
                                       Matrix.CreateTranslation(path[i]);
                    }
                    mesh.Draw();
                }
            }

            
            car.Draw(carTransform.World, camera.View, camera.Projection);


            base.Draw(gameTime);
        }
    }
}
