using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer.Models
{
    public class Triangle
    {
        public uint v1;
        public uint v2;
        public uint v3;

        public Triangle(uint vertex1, uint vertex2, uint vertex3) {
            v1 = vertex1;
            v2 = vertex2;
            v3 = vertex3;
        }

        public static Triangle Dummy()
        {
            return new Triangle(0, 0, 0);
        }
    }
}