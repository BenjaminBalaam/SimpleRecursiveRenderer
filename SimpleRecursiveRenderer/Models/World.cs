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

        public World(Object[] objects, Camera camera, Material bgMaterial, Vector2i resolution, int samples, int bounces)
        {
            this.objects = objects;
            this.camera = camera;
            this.bgMaterial = bgMaterial;
            this.resolution = resolution;
            this.samples = samples;
            this.bounces = bounces;
        }
    }
}
