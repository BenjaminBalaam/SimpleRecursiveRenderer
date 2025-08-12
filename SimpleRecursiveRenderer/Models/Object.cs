using System.Text.RegularExpressions;
using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer.Models
{
    public class Object
    {
        public Mesh mesh;
        public Vector3 position;
        public Quaternion rotation;
        public Material material;
        public string name;

        public Object(Mesh mesh, Vector3 position, Quaternion rotation, Material material, string name)
        {
            this.mesh = mesh;
            this.position = position;
            this.rotation = rotation;
            this.material = material;
            this.name = name;
        }

        public string ToSave()
        {
            return "(" + mesh.ToSave() + ")" + position.X + "," + position.Y + "," + position.Z + " " + rotation.X + "," + rotation.Y + "," + rotation.Z + "," + rotation.W + "("
                 + material.ToSave() + ")" + name;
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

            i++;

            Material new_material = Material.FromLoad(parts[i]);

            i++;

            string new_name = parts[i];

            return new Object(new_mesh, new_position, new_rotation, new_material, new_name);
        }
    }
}
