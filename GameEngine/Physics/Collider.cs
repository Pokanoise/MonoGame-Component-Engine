using Microsoft.Xna.Framework;
using System.Security.Policy;

namespace CPI311.GameEngine.Physics
{
    public class Collider : Component
    {
        public virtual bool Collides(Collider other, out Vector3 normal)
        {
            normal = Vector3.Zero;
            return false;
        }

        // *** Lab08 Update ***
        // Ray casted from screen to world
        public virtual float? Intersect(Ray ray)
        {
            return null;
        }
    }
}
