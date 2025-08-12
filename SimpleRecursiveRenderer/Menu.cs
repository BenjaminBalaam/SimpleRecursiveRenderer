using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using ImGuiNET;
using SimpleRecursiveRenderer.Models;

namespace SimpleRecursiveRenderer
{
    public class Menu : WindowMode
    {
        // Main Objects
        ImGuiController GuiController;

        // ImGui Flags
        ImGuiWindowFlags windowFlags;

        // Fonts
        ImFontPtr small_font;
        ImFontPtr big_font;

        public override void OnLoad()
        {
            // <OpenGL Initialisation>
            GL.ClearColor(Color4.Black);
            // </>

            // <ImGui Initialisation>
            GuiController = new ImGuiController(window_size.X, window_size.Y);

            ImGuiIOPtr io = ImGui.GetIO();

            // Sets ImGui flags and settings
            windowFlags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoSavedSettings;
            ImGui.GetStyle().WindowRounding = 0.0f;
            // </>

            // <Fonts>
            small_font = io.Fonts.AddFontFromFileTTF(@"ProggySquare.ttf", 30);
            big_font = io.Fonts.AddFontFromFileTTF(@"ProggySquare.ttf", 50);

            // Reloads font textures for new fonts
            GuiController.CreateDeviceResources();
            // </>
        }

        public override void OnUpdateFrame(FrameEventArgs e, MouseState mouseState, KeyboardState keyboardState)
        {
            if (keyboardState.IsKeyDown(Keys.Escape))
            {
                Close();
            }

            GuiController.Update(window, (float)e.Time);
        }

        public override void OnRenderFrame(FrameEventArgs e)
        {
            GL.ClearColor(Color4.Black);

            // Clears the colour buffers
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            ImGui.Begin("Main Menu", windowFlags);

            ImGui.SetWindowPos(System.Numerics.Vector2.Zero);
            ImGui.SetWindowSize(new System.Numerics.Vector2(window_size.X, window_size.Y));
            ImGui.GetStyle().ItemSpacing = new System.Numerics.Vector2(10, 10);
            ImGui.PushFont(small_font);

            ImGui.PushFont(big_font);
            CreateText("Simple Recursive Renderer", 2f);
            ImGui.PopFont();

            if (CreateButton("New Scene", 0f))
            {
                GuiController.Dispose();

                window.ToPreview();

                return;
            }
            CreateButton("Load Scene", -1f);
            CreateButton("Exit", -2f);

            ImGui.PopFont();

            ImGui.End();

            GuiController.Render();

            // Checks if OpenGL has any errors
            ImGuiController.CheckGLError("End of frame");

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

        public override void OnUnload()
        {
            GuiController.Dispose();
        }

        bool CreateButton(string name, float line=0)
        {
            float padding_y = 20;

            float size_x = 500;
            float size_y = ImGui.CalcTextSize(name).Y + padding_y * 2;

            ImGui.SetCursorPosX((window_size.X - (size_x)) / 2);
            ImGui.SetCursorPosY((window_size.Y - (size_y + ImGui.GetStyle().ItemSpacing.Y * 2) * (1 + 2*line)) / 2);
            return ImGui.Button(name, new System.Numerics.Vector2(size_x, size_y));
        }

        void CreateText(string name, float line=0)
        {
            ImGui.SetCursorPosX((window_size.X - (ImGui.CalcTextSize(name).X + ImGui.GetStyle().ItemSpacing.X * 2)) / 2);
            ImGui.SetCursorPosY((window_size.Y - (ImGui.CalcTextSize(name).Y + ImGui.GetStyle().ItemSpacing.Y * 2) * (1 + 2*line)) / 2);
            ImGui.Text(name);
        }
    }
}