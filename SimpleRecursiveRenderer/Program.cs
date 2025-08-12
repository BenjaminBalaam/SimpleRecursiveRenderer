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
                        Mesh.Floor(),
                        new Vector3(0.0f, -1.0f, 0.0f),
                        new Quaternion(0.0f, 0.0f, 0.0f),
                        new Color4(1.0f, 1.0f, 1.0f, 1.0f),
                        "Floor"
                ),
                //new Models.Object(
                //        Mesh.DefaultCube(),
                //        new Vector3(0.0f, 0.0f, 0.0f),
                //        new Quaternion(0.0f, 0.0f, 0.0f),
                //        new Color4(1.0f, 0.0f, 0.0f, 1.0f),
                //        "Cube1"
                //),
                //new Models.Object(
                //        Mesh.DefaultCube(),
                //        new Vector3(2.0f, 0.0f, 0.0f),
                //        new Quaternion(0.0f, 0.0f, 0.0f),
                //        new Color4(0.0f, 1.0f, 0.0f, 1.0f),
                //        "Cube2"
                //),
                //new Models.Object(
                //        Mesh.DefaultCube(),
                //        new Vector3(0.0f, 2.0f, 0.0f),
                //        new Quaternion(0.0f, 0.0f, 0.0f),
                //        new Color4(0.0f, 0.0f, 1.0f, 1.0f),
                //        "Cube3"
                //),
                //new Models.Object(
                //        Mesh.DefaultCube(),
                //        new Vector3(0.0f, 0.0f, 2.0f),
                //        new Quaternion(0.0f, 0.0f, 0.0f),
                //        new Color4(1.0f, 1.0f, 0.0f, 1.0f),
                //        "Cube4"
                //)
            },

            new Camera(new Vector3(0.0f, 20.0f, 20.0f), Quaternion.FromEulerAngles(-float.Pi/4, 0, 0))
            );

            using (Window window = new Window(960, 540, "Simple Recursive Renderer", world))
            {
                window.Run();
            }
        }
    }
}