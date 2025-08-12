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

        public string ToSave()
        {
            return position.X + "," + position.Y + "," + position.Z + " " + rotation.X + "," + rotation.Y + "," + rotation.Z + "," + rotation.W + " " + FOV;
        }

        public static Camera FromLoad(string text)
        {
            string[] parts = text.Split(" ");

            int i = 0;

            string[] f1 = parts[i].Split(",");
            Vector3 new_position = new Vector3(float.Parse(f1[0]), float.Parse(f1[1]), float.Parse(f1[2]));

            i++;

            string[] f2 = parts[i].Split(",");
            Quaternion new_rotation = new Quaternion(float.Parse(f2[0]), float.Parse(f2[1]), float.Parse(f2[2]), float.Parse(f2[3]));

            i++;

            float new_FOV = float.Parse(parts[i]);

            return new Camera(new_position, new_rotation, new_FOV);
        }
    }
}