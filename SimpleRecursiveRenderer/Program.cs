using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using SimpleRecursiveRenderer.Models;

namespace SimpleRecursiveRenderer
{
    class Program
    {
        static void Main(string[] args)
        {
            World world = new World(new Color4(0.0f, 0.0f, 0.0f, 1.0f), new Models.Object[] {
                new Models.Object(
                        Mesh.DefaultCube(),
                        new Vector3(0.0f, 0.0f, 0.0f),
                        new Quaternion(0.0f, 0.0f, 0.0f),
                        new Color4(0.0f, 1.0f, 0.0f, 1.0f)
                )
            },
            new Camera(new Vector3(0.0f, 2.0f, 3.0f), new Quaternion(0.0f, 0.0f, 0.0f))
            );

            // Creates the window
            using (Window window = new Window(800, 600, "Simple Recursive Renderer", world))
            {
                window.Run();
            }
        }
    }
}