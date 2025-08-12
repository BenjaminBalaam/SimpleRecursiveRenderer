using ImGuiNET;
using OpenTK.Mathematics;
using System.Runtime.Remoting;
using System.Security.Cryptography;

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

        public bool Cast(Object[] colliders, Matrix4 view, Matrix4 projection)
        {
            Mesh[] meshes = TransformVertices(colliders, view, projection);

            hit_λ = float.MaxValue;

            for (int i = 0; i < meshes.Length; i++)
            {
                Mesh mesh = meshes[i];

                foreach (Triangle face in mesh.triangles)
                {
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

                        // Re-transform the vectors back from clip space into local space
                        hit_normal = Helper.RemoveHomogeneity(new Vector4(n, 0) * projection.Inverted() * view.Inverted()).Normalized();
                        hit_position = Helper.RemoveHomogeneity(new Vector4(collision_pos, 1) * projection.Inverted() * view.Inverted());

                        hit = true;
                    }
                }
            }

            return hit;
        }

        Mesh[] TransformVertices(Object[] colliders, Matrix4 view, Matrix4 projection)
        {
            Mesh[] meshes = new Mesh[colliders.Length];

            for (int i = 0; i < colliders.Length; i++)
            {
                Object obj = colliders[i];

                Matrix4 local = Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);

                Vector3[] verts = new Vector3[obj.mesh.vertices.Length];

                // Transforms each vertex from local space into clip space
                foreach (Triangle tri in obj.mesh.triangles)
                {
                    verts[tri.v1] = Helper.RemoveHomogeneity(new Vector4(obj.mesh.vertices[tri.v1], 1) * local * view * projection);
                    verts[tri.v2] = Helper.RemoveHomogeneity(new Vector4(obj.mesh.vertices[tri.v2], 1) * local * view * projection);
                    verts[tri.v3] = Helper.RemoveHomogeneity(new Vector4(obj.mesh.vertices[tri.v3], 1) * local * view * projection);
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
    }
}
