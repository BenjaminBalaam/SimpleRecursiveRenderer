using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer.Models
{
    public class World
    {
        public Object[] objects;
        public Camera camera;
        public Material bgMaterial;
        public Vector2i resolution;
        public int samples;
        public int bounces;

        public Vector3 viewPos;
        public Quaternion viewRot;

        public World(Object[] objects, Camera camera, Material bgMaterial, Vector2i resolution, int samples, int bounces)
        {
            this.objects = objects;
            this.camera = camera;
            this.bgMaterial = bgMaterial;
            this.resolution = resolution;
            this.samples = samples;
            this.bounces = bounces;

            this.viewPos = camera.position;
            this.viewRot = camera.rotation;
        }

        public string ToSave()
        {
            string objects_str = "";

            foreach (Object obj in objects)
            {
                objects_str += obj.ToSave() + "\n";
            }

            return "Objects\n" + objects_str + "Properties\n" + camera.ToSave() + "\n" + bgMaterial.ToSave() + "\n" + resolution.X + "," + resolution.Y + "\n" + samples + "\n" + bounces;
        }
    }
}
