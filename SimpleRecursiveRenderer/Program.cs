namespace SimpleRecursiveRenderer
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creates the window
            using (Window window = new Window(800, 600, "Simple Recursive Renderer"))
            {
                window.Run();
            }
        }
    }
}