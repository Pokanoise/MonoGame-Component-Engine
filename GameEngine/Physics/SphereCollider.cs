using Microsoft.Xna.Framework;

namespace CPI311.GameEngine.Physics
{
    public class SphereCollider : Collider
    {
        public float Radius { get; set; }

        public override bool Collides(Collider other, out Vector3 normal)
        {
            if (other is SphereCollider)
            {
                SphereCollider collider = other as SphereCollider;

                if ((Transform.Position - collider.Transform.Position).LengthSquared() < System.Math.Pow(Radius + collider.Radius, 2))
                {
                    normal = Vector3.Normalize(Transform.Position - collider.Transform.Position);
                    return true;
                }
            }

            else if (other is BoxCollider) return other.Collides(this, out normal);

            return base.Collides(other, out normal);
        }

        public override float? Intersect(Ray ray)
        {
            Matrix worldInv = Matrix.Invert(Transform.World);

            ray.Position  = Vector3.Transform(ray.Position, worldInv);
            ray.Direction = Vector3.TransformNormal(ray.Direction, worldInv);

            float length = ray.Direction.Length();
            ray.Direction /= length;
            
            float? p = new BoundingSphere(Vector3.Zero, Radius).Intersects(ray);

            if (p != null) return (float)p * length;

            return null;
        }
    }
}
