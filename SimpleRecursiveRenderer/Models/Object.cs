using OpenTK.Mathematics;
using System.Xml.Serialization;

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
    }
}
