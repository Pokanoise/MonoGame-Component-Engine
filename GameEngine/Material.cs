
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;


namespace CPI311.GameEngine
{
    public class Material
    {
        public Effect effect;
        public Texture2D DiffuseTexture;

        public float Shininess { get; set; }

        public Vector3 Diffuse { get; set; }


        //public Light Light { get; set; } 
        public int CurrentTechnique { get; set; }
        public int Passes { get { return effect.CurrentTechnique.Passes.Count; } }

        

        public Material(Matrix world, Camera camera, ContentManager content)
        {
            effect = content.Load<Effect>("");
            //world = world;
            //Camera = camera;

            // Default properties
            //Texture = texture;
            //Diffuse  = Color.Gray.ToVector3();
            //Ambient  = Color.Gray.ToVector3();
            //Specular = Color.Gray.ToVector3();
        }
    }
}
