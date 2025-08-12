using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer.Models
{
    public class Camera
    {
        public Vector3 position;
        public Quaternion rotation;
        public float FOV;

        public Camera(Vector3 position, Quaternion rotation, float FOV=45.0f)
        {
            this.position = position;
            this.rotation = rotation;
            this.FOV = FOV;
        }
    }
}