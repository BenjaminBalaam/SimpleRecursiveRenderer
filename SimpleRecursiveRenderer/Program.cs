namespace SimpleRecursiveRenderer
{
    class Program
    {
        static void Main(string[] args)
        {
            using (Window window = new Window(800, 600, "Simple Recursive Renderer"))
            {
                window.Run();
            }
        }
    }
}