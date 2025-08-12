using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using ImGuiNET;
using SimpleRecursiveRenderer.Models;

namespace SimpleRecursiveRenderer
{
    public class Render : WindowMode
    {
        // Main Objects
        World world;
        ImGuiController GuiController;

        // ImGui Flags
        ImGuiWindowFlags windowFlags;

        // Fonts
        ImFontPtr small_font;
        ImFontPtr big_font;

        public Render(World world)
        {
            this.world = world;
        }

        public override void OnLoad()
        {
            // <OpenGL Initialisation>
            GL.ClearColor(Color4.Black);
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
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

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

        public override void Dispose()
        {
            // The gui must be deleted before the Menu is closed
            GuiController.Dispose();
        }
    }
}
