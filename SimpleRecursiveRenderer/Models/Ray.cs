using ImGuiNET;
using OpenTK.Mathematics;
using System.Runtime.Remoting;
using System.Security.Cryptography;

namespace SimpleRecursiveRenderer.Models
{
    public class Ray
    {
        public Vector3 position;
        public Vector3 direction;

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

        public bool Cast(Object[] colliders, Triangle excluding_face)
        {
            hit = false;

            Mesh[] meshes = TransformVertices(colliders);

            hit_λ = float.MaxValue;

            for (int i = 0; i < meshes.Length; i++)
            {
                Mesh mesh = meshes[i];

                foreach (Triangle face in mesh.triangles)
                {
                    if (face == excluding_face) continue;

                    (bool in_point, Vector3 collision_pos, Vector3 n, float λ) = DoesRayHitTriangle(mesh.vertices[face.v1],
                                                                                                    mesh.vertices[face.v2],
                                                                                                    mesh.vertices[face.v3]);

                    // If ray passes through plane and the collision point is in the triangle,
                    // check if point is closer than any previous, then assign the new information
                    if (in_point && λ >= 0 && λ < hit_λ)
                    {
                        hit_λ = λ;
                        hit_obj = colliders[i];
                        hit_face = face;
                        hit_normal = n.Normalized();
                        hit_position = collision_pos;

                        hit = true;
                    }
                }
            }

            return hit;
        }

        Mesh[] TransformVertices(Object[] colliders)
        {
            Mesh[] meshes = new Mesh[colliders.Length];

            for (int i = 0; i < colliders.Length; i++)
            {
                Object obj = colliders[i];

                Matrix4 local = Matrix4.CreateScale(obj.scale) * Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);

                Vector3[] verts = new Vector3[obj.mesh.vertices.Length];

                // Transforms each vertex from local space into clip space
                foreach (Triangle tri in obj.mesh.triangles)
                {
                    verts[tri.v1] = Helper.RemoveHomogeneity(new Vector4(obj.mesh.vertices[tri.v1], 1) * local);
                    verts[tri.v2] = Helper.RemoveHomogeneity(new Vector4(obj.mesh.vertices[tri.v2], 1) * local);
                    verts[tri.v3] = Helper.RemoveHomogeneity(new Vector4(obj.mesh.vertices[tri.v3], 1) * local);
                }

                meshes[i] = new Mesh(verts, obj.mesh.triangles);

            }

            return meshes;
        }

        (bool, Vector3, Vector3, float) DoesRayHitTriangle(Vector3 c1, Vector3 c2, Vector3 c3)
        {
            // The normal to the plane of the triangle
            Vector3 n = Vector3.Cross(c2 - c1, c3 - c1);

            float d = Vector3.Dot(c1, n);

            // If ray is perpendicular to n, ray is parallel to the plane, so is ignored
            if (Vector3.Dot(n, direction) == 0)
            {
                return (false, Vector3.Zero, Vector3.Zero, 0.0f);
            }

            // The multiplier on the ray direction vector to get to the intersection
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

            return (in_point, collision_pos, n, λ);
        }

        public static Vector3 CalculatePixelVector(Vector2i window_size, float camFOV, Vector2 screen_pos)
        {
            // This is effectively the distance between the camera screen and the camera focal point
            float z = -window_size.Y / (2 * (float)MathHelper.Tan(MathHelper.DegreesToRadians(camFOV) / 2));

            float x = screen_pos.X - window_size.X / 2;
            float y = window_size.Y / 2 - screen_pos.Y;

            return new Vector3(x, y, z);
        }
    }
}
