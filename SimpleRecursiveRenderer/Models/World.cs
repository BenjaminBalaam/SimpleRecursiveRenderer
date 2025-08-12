using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer.Models
{
    public class World
    {
        public Color4 bgColour;

        public Object[] objects;

        public Camera camera;

        public World(Color4 bgColour, Object[] objects, Camera camera)
        {
            this.bgColour = bgColour;
            this.objects = objects;
            this.camera = camera;
        }
    }
}
