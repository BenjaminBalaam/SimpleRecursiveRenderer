using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Windowing.Desktop;
using System;
using OpenTK.Mathematics;
using SimpleRecursiveRenderer.Models;
using ImGuiNET;
using System.Security.Cryptography;

namespace SimpleRecursiveRenderer
{
    public class Render : WindowMode
    {
        // Main Objects
        World world;
        ImGuiController GuiController;
        RenderShader shader;
        Texture texture;

        // OpenGL Buffers and Arrays
        int VertexBufferObject;
        int VertexArrayObject;
        int FaceBufferObject;

        // Vertices and triangles for the one quad we draw
        float[] vertices;
        uint[] faces;

        // ImGui Flags
        ImGuiWindowFlags windowFlags;

        // Fonts
        ImFontPtr small_font;
        ImFontPtr big_font;

        // Pixels
        Color4[,] pixels;

        public Render(World world, Vector2i resolution)
        {
            this.world = world;
            pixels = new Color4[resolution.Y, resolution.X];
        }

        public override void OnLoad()
        {
            // Define the vertices and faces of the quad
            vertices = new float[]
            {
                 1.0f,  1.0f, 0.0f, 1.0f, 1.0f,
                 1.0f, -1.0f, 0.0f, 1.0f, 0.0f,
                -1.0f,  1.0f, 0.0f, 0.0f, 1.0f,
                -1.0f, -1.0f, 0.0f, 0.0f, 0.0f
            };

            faces = new uint[]
            {
                0, 1, 2,
                1, 2, 3
            };

            // Creates the shader object
            shader = new RenderShader("render_shader.vert", "render_shader.frag");

            // <OpenGL Initialisation>
            GL.ClearColor(Color4.Black);

            // Creates the vertex buffer and array
            VertexBufferObject = GL.GenBuffer();
            VertexArrayObject = GL.GenVertexArray();

            // Binds the vertex buffer and array
            GL.BindVertexArray(VertexArrayObject);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, VertexBufferObject);

            // Copies the vertices into the buffer
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

            // <Sets the pointers to the positions and texture coordinates within the vertex array>
            // Position of the vertex
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            // Texture coordinate of the vertex
            GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);
            // </>

            // Creates the face buffer
            FaceBufferObject = GL.GenBuffer();

            // Binds the face buffer
            GL.BindBuffer(BufferTarget.ArrayBuffer, FaceBufferObject);

            // Copies the faces into the buffer
            GL.BufferData(BufferTarget.ElementArrayBuffer, faces.Length * sizeof(uint), faces, BufferUsageHint.StaticDraw);

            // Sets OpenGL flags and settings
            GL.Disable(EnableCap.DepthTest);
            // </>

            // <ImGui Initialisation>
            GuiController = new ImGuiController(window_size.X, window_size.Y);

            ImGuiIOPtr io = ImGui.GetIO();

            // Sets ImGui flags and settings
            windowFlags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoSavedSettings;
            ImGui.GetStyle().WindowRounding = 5.0f;

            ImGui.Begin("Render Menu");
            ImGui.SetWindowPos(System.Numerics.Vector2.Zero);
            ImGui.SetWindowSize(new System.Numerics.Vector2(200, 250));
            ImGui.End();

            // <Fonts>
            small_font = io.Fonts.AddFontFromFileTTF(@"ProggyVector.ttf", 15);
            big_font = io.Fonts.AddFontFromFileTTF(@"ProggyVector.ttf", 30);

            // Reloads font textures for new fonts
            GuiController.CreateDeviceResources();
            // </>

            // </>

            // Create and start rendering thread
            Thread render_thread = new Thread(RenderImage);
            render_thread.Start();

            // Load texture from file [TEMPORARY]
            texture = Texture.LoadFromPixelArray(pixels);
            texture.Use(TextureUnit.Texture0, pixels);
        }

        public override void OnUpdateFrame(FrameEventArgs e, MouseState mouseState, KeyboardState keyboardState)
        {
            // Updates the ImGui IO state
            GuiController.Update(window, (float)e.Time);
        }

        public override void OnRenderFrame(FrameEventArgs e)
        {
            GL.ClearColor(Color4.Black);

            // Clears the colour buffers
            GL.Clear(ClearBufferMask.ColorBufferBit);

            // Reloads texture
            texture.Use(TextureUnit.Texture0, pixels);

            // Runs the shader
            shader.Use();

            // Rebinds the vertex buffer
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            // Draws the rendered image into the screen buffer
            GL.DrawElements(PrimitiveType.Triangles, faces.Length, DrawElementsType.UnsignedInt, 0);

            DrawGui();

            SwapBuffers();
        }

        public override void OnResize(ResizeEventArgs e)
        {
            // Sets the size of the OpenGL viewport
            GL.Viewport(0, 0, e.Width, e.Height);

            GuiController.WindowResized(window_size.X, window_size.Y);
        }

        public override void OnMouseDown(MouseButtonEventArgs e)
        {
            // Make sure clicks do not persist through the Gui
            if (ImGui.GetIO().WantCaptureMouse)
            {
                return;
            }
        }

        public override void OnMouseUp(MouseButtonEventArgs e)
        {

        }

        public override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            // Tell ImGui a key has been pressed
            ImGui.GetIO().AddInputCharacter((uint)e.Key);
        }

        void DrawGui()
        {
            // Creates the window
            ImGui.Begin("Render Menu", windowFlags);

            // Everything until the font is popped will use the small font
            ImGui.PushFont(small_font);

            // Everything until the font is popped will use the big font
            ImGui.PushFont(big_font);

            ImGui.Text("RENDER");

            ImGui.PopFont();

            if (ImGui.Button("Save to file", new System.Numerics.Vector2(ImGui.GetWindowSize().X - ImGui.GetStyle().ItemSpacing.X * 2, 50)))
            {
                Console.WriteLine("TODO: Save Image");
            }

            if (ImGui.Button("Return to editor", new System.Numerics.Vector2(ImGui.GetWindowSize().X - ImGui.GetStyle().ItemSpacing.X * 2, 50)))
            {
                // Close the mode
                Dispose();

                window.ToPreview(world);

                return;
            }

            if (ImGui.Button("Return to main menu", new System.Numerics.Vector2(ImGui.GetWindowSize().X - ImGui.GetStyle().ItemSpacing.X * 2, 50)))
            {
                // Close the mode
                Dispose();

                // Move to the menu
                window.ToMainMenu();

                return;
            }

            ImGui.PopFont();

            ImGui.End();

            GuiController.Render();

            // Checks if OpenGL has any errors
            ImGuiController.CheckGLError("End of frame");
        }

        void RenderImage()
        {
            Random random = new Random();

            for (int y = 0; y < pixels.GetLength(0); y++)
            {
                for (int x = 0; x < pixels.GetLength(1); x++)
                {
                    pixels[y, x] = new Color4((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble(), 1.0f);
                }
            }
        }

        public override void Dispose()
        {
            // The gui must be deleted before the Menu is closed
            GuiController.Dispose();
        }
    }
}