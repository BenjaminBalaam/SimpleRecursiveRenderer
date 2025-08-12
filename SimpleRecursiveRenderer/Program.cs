using OpenTK.Mathematics;
using SimpleRecursiveRenderer.Models;

namespace SimpleRecursiveRenderer
{
    class Program
    {
        static void Main(string[] args)
        {
            using (Window window = new Window(960, 540, "Simple Recursive Renderer"))
            {
                window.Run();
            }
        }
    }
}