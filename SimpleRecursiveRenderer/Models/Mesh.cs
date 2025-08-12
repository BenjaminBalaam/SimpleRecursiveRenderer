using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;

namespace SimpleRecursiveRenderer.Models
{
    public class Mesh
    {
        public Vector3[] vertices;
        public Triangle[] triangles;

        public Mesh(Vector3[] vertices, Triangle [] triangles)
        {
            this.vertices = vertices;
            this.triangles = triangles;
        }

        public string ToSave()
        {
            string vertices_str = "";

            foreach (Vector3 vertex in vertices)
            {
                vertices_str += vertex.X + "," + vertex.Y + "," + vertex.Z + " ";
            }

            vertices_str = vertices_str.Remove(vertices_str.Length - 1, 1);

            string triangles_str = "";

            foreach (Triangle triangle in triangles)
            {
                triangles_str += triangle.v1 + "," + triangle.v2 + "," + triangle.v3 + " ";
            }

            triangles_str = triangles_str.Remove(triangles_str.Length - 1, 1);

            return vertices_str + "|" + triangles_str;
        }

        public static Mesh FromLoad(string text)
        {
            string[] lists = text.Split('|');

            string[] parts1 = lists[0].Split(' ');

            List<Vector3> new_vertices = new List<Vector3>();

            for (int i = 0; i < parts1.Length; i++)
            {
                string[] f1 = parts1[i].Split(",");

                Vector3 new_vertex = new Vector3(float.Parse(f1[0]), float.Parse(f1[1]), float.Parse(f1[2]));

                new_vertices.Add(new_vertex);
            }

            string[] parts2 = lists[1].Split(' ');

            List<Triangle> new_triangles = new List<Triangle>();

            for (int j = 0; j < parts2.Length; j++)
            {
                string[] f2 = parts2[j].Split(",");

                Triangle new_triangle = new Triangle(uint.Parse(f2[0]), uint.Parse(f2[1]), uint.Parse(f2[2]));

                new_triangles.Add(new_triangle);
            }

            return new Mesh(new_vertices.ToArray(), new_triangles.ToArray());
        }

        public static Mesh DefaultCube()
        {
            // Cube with side length 2
            return new Mesh(
                new Vector3[]
                {
                    new Vector3(-1, -1, -1),
                    new Vector3( 1, -1, -1),
                    new Vector3(-1,  1, -1),
                    new Vector3( 1,  1, -1),
                    new Vector3(-1, -1,  1),
                    new Vector3( 1, -1,  1),
                    new Vector3(-1,  1,  1),
                    new Vector3( 1,  1,  1),
                },
                new Triangle[]
                {
                    new Triangle(0, 1, 2),
                    new Triangle(1, 2, 3),
                    new Triangle(0, 1, 4),
                    new Triangle(1, 4, 5),
                    new Triangle(0, 2, 4),
                    new Triangle(2, 4, 6),
                    new Triangle(1, 3, 5),
                    new Triangle(3, 5, 7),
                    new Triangle(2, 3, 6),
                    new Triangle(3, 6, 7),
                    new Triangle(4, 5, 6),
                    new Triangle(5, 6, 7),
                }
            );
        }

        public static Mesh Floor()
        {
            // Plane with side length 200
            return new Mesh(
                new Vector3[]
                {
                    new Vector3(-100f, 0f, -100f),
                    new Vector3(-100f, 0f,  100f),
                    new Vector3( 100f, 0f, -100f),
                    new Vector3( 100f, 0f,  100f),
                },
                new Triangle[]
                {
                    new Triangle(0, 1, 2),
                    new Triangle(1, 2, 3),
                }
            );
        }

        public static Mesh Plane()
        {
            // Plane with side length 4
            return new Mesh(
                new Vector3[]
                {
                    new Vector3(-2.0f, 0f, -2.0f),
                    new Vector3(-2.0f, 0f,  2.0f),
                    new Vector3( 2.0f, 0f, -2.0f),
                    new Vector3( 2.0f, 0f,  2.0f),
                },
                new Triangle[]
                {
                    new Triangle(0, 1, 2),
                    new Triangle(1, 2, 3),
                }
            );
        }

        public static Mesh SmallPlane()
        {
            // Plane with side length 1
            return new Mesh(
                new Vector3[]
                {
                    new Vector3(-0.5f, 0f, -0.5f),
                    new Vector3(-0.5f, 0f,  0.5f),
                    new Vector3( 0.5f, 0f, -0.5f),
                    new Vector3( 0.5f, 0f,  0.5f),
                },
                new Triangle[]
                {
                    new Triangle(0, 1, 2),
                    new Triangle(1, 2, 3),
                }
            );
        }
    }
}