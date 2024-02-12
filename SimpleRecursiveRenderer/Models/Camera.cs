using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer.Models
{
    public class Camera
    {
        public Vector3 position;
        public Quaternion rotation;

        public Camera(Vector3 position, Quaternion rotation)
        {
            this.position = position;
            this.rotation = rotation;
        }
    }
}