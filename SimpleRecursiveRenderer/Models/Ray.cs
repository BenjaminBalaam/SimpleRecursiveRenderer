using ImGuiNET;
using OpenTK.Mathematics;
using System.Runtime.Remoting;

namespace SimpleRecursiveRenderer.Models
{
    public class Ray
    {
        Vector3 position;
        Vector3 direction;

        public float hit_λ;
        public Object hit_obj;
        public Triangle hit_face;
        public Vector3 hit_normal;
        public Vector3 hit_position;
        public bool hit = false;

        public Ray(Vector3 position, Vector3 direction)
        {
            this.position = position;
            this.direction = direction;
        }

        public bool Cast(Object[] colliders)
        {
            hit_λ = float.MaxValue;

            foreach (Object obj in colliders)
            {
                foreach (Triangle face in obj.mesh.triangles)
                {
                    Vector3 c1 = obj.mesh.vertices[face.v1];
                    Vector3 c2 = obj.mesh.vertices[face.v2];
                    Vector3 c3 = obj.mesh.vertices[face.v3];

                    // n - Normal
                    Vector3 n = Vector3.Cross(c2 - c1, c3 - c1);

                    float d = Vector3.Dot(c1, n);

                    // If ray is perpendicular to n, ray is parallel to the plane, so is ignored
                    if (Vector3.Dot(n, direction) == 0)
                    {
                        continue;
                    }

                    // λ to the intersection
                    float λ = (d - Vector3.Dot(n, position)) / (Vector3.Dot(n, direction));

                    Vector3 collision_pos = position + direction * λ;

                    Vector3 e0 = c2 - c1;
                    Vector3 e1 = c3 - c2;
                    Vector3 e2 = c1 - c3;

                    Vector3 v0 = collision_pos - c1;
                    Vector3 v1 = collision_pos - c2;
                    Vector3 v2 = collision_pos - c3;

                    // Formula to find, in 3D, if point in triangle
                    bool in_point = Vector3.Dot(n, Vector3.Cross(e0, v0)) >= 0 && Vector3.Dot(n, Vector3.Cross(e1, v1)) >= 0 && Vector3.Dot(n, Vector3.Cross(e2, v2)) >= 0;

                    if (λ >= 0 && in_point && λ < hit_λ)
                    {
                        hit_λ = λ;
                        hit_obj = obj;
                        hit_face = face;
                        hit_normal = n;
                        hit_position = collision_pos;

                        hit = true;
                    }
                }
            }

            return hit;
        }
    }
}
