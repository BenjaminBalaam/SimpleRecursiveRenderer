using OpenTK.Mathematics;
using System.Xml.Serialization;

namespace SimpleRecursiveRenderer.Models
{
    public class Object
    {
        public Mesh mesh;
        public Vector3 position;
        public Quaternion rotation;
        public Color4 colour;
        public string name;

        public Object(Mesh mesh, Vector3 position, Quaternion rotation, Color4 colour, string name)
        {
            this.mesh = mesh;
            this.position = position;
            this.rotation = rotation;
            this.colour = colour;
            this.name = name;
        }
    }
}
