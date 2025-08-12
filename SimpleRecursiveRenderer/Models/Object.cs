using System.Drawing;
using System.Text.RegularExpressions;
using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer.Models
{
    public class Object
    {
        public static Dictionary<string, Func<Object>> DefaultObjects = new Dictionary<string, Func<Object>>
        { { "Cube", DefaultCube }, { "Plane", DefaultPlane }, { "Sphere", DefaultSphere }, { "Lamp", DefaultLamp } };

        public Mesh mesh;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public Material material;
        public string name;

        public Object(Mesh mesh, Vector3 position, Quaternion rotation, Vector3 scale, Material material, string name)
        {
            this.mesh = mesh;
            this.position = position;
            this.rotation = rotation;
            this.scale = scale;
            this.material = material;
            this.name = name;
        }

        public Object Clone()
        {
            Mesh mesh = this.mesh;
            Vector3 position = new Vector3(this.position);
            Quaternion rotation = new Quaternion(this.rotation.X, this.rotation.Y, this.rotation.Z, this.rotation.W);
            Vector3 scale = new Vector3(this.scale);
            Material material = new Material(this.material.colour, this.material.smoothness, this.material.specular_colour, this.material.specular_p, this.material.light_colour, this.material.light_strength);
            
            string name = this.name + " Copy";

            return new Object(mesh, position, rotation, scale, material, name);
        }

        public string ToSave()
        {
            return "(" + mesh.ToSave() + ")" + position.X + "," + position.Y + "," + position.Z + " " + rotation.X + "," + rotation.Y + "," + rotation.Z + "," + rotation.W +
                " " + scale.X + "," + scale.Y + "," + scale.Z + "(" + material.ToSave() + ")" + name;
        }

        public static Object FromLoad(string text)
        {
            string[] parts = Regex.Split(text, @"[\(\)]");

            int i = 1;

            Mesh new_mesh = Mesh.FromLoad(parts[i]);

            i++;

            string[] parts2 = parts[i].Split(" ");

            int j = 0;

            string[] f1 = parts2[j].Split(",");
            Vector3 new_position = new Vector3(float.Parse(f1[0]), float.Parse(f1[1]), float.Parse(f1[2]));

            j++;

            string[] f2 = parts2[j].Split(",");
            Quaternion new_rotation = new Quaternion(float.Parse(f2[0]), float.Parse(f2[1]), float.Parse(f2[2]), float.Parse(f2[3]));

            j++;

            string[] f3 = parts2[j].Split(",");
            Vector3 new_scale = new Vector3(float.Parse(f3[0]), float.Parse(f3[1]), float.Parse(f3[2]));

            i++;

            Material new_material = Material.FromLoad(parts[i]);

            i++;

            string new_name = parts[i];

            return new Object(new_mesh, new_position, new_rotation, new_scale, new_material, new_name);
        }

        public static Object FromOBJ(string text)
        {
            string name = "";

            List<Vector3> verts_list = new List<Vector3>();
            List<Triangle> tris_list = new List<Triangle>();

            string[] lines = text.Split("\n", StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                string[] parts = line.Split(" ", StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length > 0)
                {
                    if (parts[0] == "o")
                    {
                        name = parts[1];
                    }
                    else if (parts[0] == "v")
                    {
                        Vector3 v = new Vector3(float.Parse(parts[1]), float.Parse(parts[2]), float.Parse(parts[3]));

                        verts_list.Add(v);
                    }
                    else if (parts[0] == "f" && parts.Length == 4)
                    {
                        List<uint> index_list = new List<uint>();

                        for (int i = 1; i < parts.Length; i++)
                        {
                            string[] indexes = parts[i].Split("/");

                            index_list.Add(uint.Parse(indexes[0]) - 1);
                        }

                        Triangle f = new Triangle(index_list[0], index_list[1], index_list[2]);

                        tris_list.Add(f);
                    }
                }
            }

            Models.Object obj = new Models.Object(new Mesh(verts_list.ToArray(), tris_list.ToArray()), Vector3.Zero, Quaternion.Identity, Vector3.One, Material.Diffuse(Color4.White), name);

            return obj;
        }

        public static Object DefaultCube()
        {
            return new Object(Mesh.DefaultCube(), Vector3.Zero, Quaternion.Identity, Vector3.One, Material.Diffuse(Color4.White), "Cube");
        }

        public static Object DefaultPlane()
        {
            return new Object(new Mesh(new Vector3[] { new Vector3(1, 0, 1), new Vector3(1, 0, -1), new Vector3(-1, 0, 1), new Vector3(-1, 0, -1) },
                new Triangle[] { new Triangle(0, 1, 2), new Triangle(1, 2, 3) }),
                Vector3.Zero, Quaternion.Identity, Vector3.One, Material.Diffuse(Color4.White), "Plane");
        }

        public static Object DefaultSphere()
        {
            return new Object(new Mesh(new Vector3[] {
                    new Vector3(0.000000f, -1.000000f, 0.000000f),
                    new Vector3(0.723600f, -0.447215f, 0.525720f),
                    new Vector3(-0.276385f, -0.447215f, 0.850640f),
                    new Vector3(-0.894425f, -0.447215f, 0.000000f),
                    new Vector3(-0.276385f, -0.447215f, -0.850640f),
                    new Vector3(0.723600f, -0.447215f, -0.525720f),
                    new Vector3(0.276385f, 0.447215f, 0.850640f),
                    new Vector3(-0.723600f, 0.447215f, 0.525720f),
                    new Vector3(-0.723600f, 0.447215f, -0.525720f),
                    new Vector3(0.276385f, 0.447215f, -0.850640f),
                    new Vector3(0.894425f, 0.447215f, 0.000000f),
                    new Vector3(0.000000f, 1.000000f, 0.000000f),
                }, new Triangle[] {
                    new Triangle(0, 1, 2), new Triangle(1, 0, 5),
                    new Triangle(0, 2, 3), new Triangle(0, 3, 4),
                    new Triangle(0, 4, 5), new Triangle(1, 5, 10),
                    new Triangle(2, 1, 6), new Triangle(3, 2, 7),
                    new Triangle(4, 3, 8), new Triangle(5, 4, 9),
                    new Triangle(1, 10, 6), new Triangle(2, 6, 7),
                    new Triangle(3, 7, 8), new Triangle(4, 8, 9),
                    new Triangle(5, 9, 10), new Triangle(6, 10, 11),
                    new Triangle(7, 6, 11), new Triangle(8, 7, 11),
                    new Triangle(9, 8, 11), new Triangle(10, 9, 11),
                }), Vector3.Zero, Quaternion.Identity, Vector3.One, Material.Diffuse(Color4.White), "Sphere");
        }

        public static Object DefaultLamp()
        {
            return new Object(new Mesh(
                new Vector3[]
                {
                    new Vector3(-0.05f, -0.05f, -0.05f),
                    new Vector3( 0.05f, -0.05f, -0.05f),
                    new Vector3(-0.05f,  0.05f, -0.05f), 
                    new Vector3( 0.05f,  0.05f, -0.05f),
                    new Vector3(-0.05f, -0.05f,  0.05f),
                    new Vector3( 0.05f, -0.05f,  0.05f),
                    new Vector3(-0.05f,  0.05f,  0.05f),
                    new Vector3( 0.05f,  0.05f,  0.05f),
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
            ), Vector3.Zero, Quaternion.Identity, Vector3.One, Material.Light(Color4.White), "Lamp");
        }
    }
}
