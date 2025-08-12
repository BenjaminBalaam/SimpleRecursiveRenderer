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
            return "(" + mesh.ToSave() + ") " + position.X + "," + position.Y + "," + position.Z + " " + rotation.X + "," + rotation.Y + "," + rotation.Z + "," + rotation.W + "("
                 + material.ToSave() + ") " + name;
        }
    }
}
