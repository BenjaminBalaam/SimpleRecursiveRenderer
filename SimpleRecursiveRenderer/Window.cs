using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using OpenTK;
using SimpleRecursiveRenderer.Models;

namespace SimpleRecursiveRenderer
{
    public class Window : GameWindow
    {
        // Object which holds the world to be rendered
        public World world;

        // Objects which hold references to where the vertices are stored
        int VertexBufferObject;
        int VertexArrayObject;

        // Similar but holds for the faces
        int ElementBufferObject;

        Shader shader;

        public Window(int width, int height, string title, World world) : base(GameWindowSettings.Default, new NativeWindowSettings() { Size = (width, height), Title = title })
        {
            this.world = world;
        }

        // Runs on window creation
        protected override void OnLoad()
        {
            base.OnLoad();

            // Sets the colour to black
            GL.ClearColor(0, 0, 0, 1);

            // Creates the shader
            shader = new Shader("shader.vert", "shader.frag");

            // Creates the two objects to hold the vertices
            // (However they will not hold anything yet as there are no vertices)
            VertexBufferObject = GL.GenBuffer();

            VertexArrayObject = GL.GenVertexArray();

            // Sets the two objects to be in their respective formats
            GL.BindVertexArray(VertexArrayObject);
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            // Does the same for the faces object
            ElementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);

            // Enables the system which calculates the depth of a triangle so
            // further away ones are not drawn infront
            GL.Enable(EnableCap.DepthTest);
        }

        // Runs every frame to process updates
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            // Rebinds the object based on any updates to the vertices
            // (There are none as there are no vertices yet)
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            // Check to see if the window is focused
            if (!IsFocused)
            {
                return;
            }

            // Closes the window and program if the ESCAPE key is pressed
            KeyboardState input = KeyboardState;

            if (input.IsKeyDown(Keys.Escape))
            {
                Close();
            }
        }

        // Runs every frame to render the frame
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            // Clears the screen
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            Matrix4 view = Matrix4.Identity;

            // Runs the shader
            shader.Use(ClientSize.X, ClientSize.Y, view);

            // Redraws all the triangles onto the screen
            GL.BindVertexArray(VertexArrayObject);
            GL.DrawElements(PrimitiveType.Triangles, 0, DrawElementsType.UnsignedInt, 0);

            // Updates the screen
            SwapBuffers();
        }
    }
}