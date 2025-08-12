using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using ImGuiNET;
using SimpleRecursiveRenderer.Models;

namespace SimpleRecursiveRenderer
{
    public class Menu : GameWindow
    {
        // Main Objects
        ImGuiController GuiController;

        // ImGui Flags
        ImGuiWindowFlags windowFlags;

        // Window Size
        public Vector2i window_size;

        // Fonts
        ImFontPtr big_font;

        public Menu(int width, int height, string title) : base(GameWindowSettings.Default, new NativeWindowSettings() { Size = (width, height), Title = title })
        {

        }

        protected override void OnLoad()
        {
            base.OnLoad();

            // Sets the window size
            window_size = ClientSize;

            // <OpenGL Initialisation>
            GL.ClearColor(Color4.Black);
            // </>

            // <ImGui Initialisation>
            GuiController = new ImGuiController(window_size.X, window_size.Y);

            // Sets ImGui flags and settings

            // Stops the Gui remebering where your windows were automatically
            ImGui.GetIO().WantSaveIniSettings = false;

            windowFlags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoCollapse;
            ImGui.GetStyle().WindowRounding = 0.0f;
            // </>
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            if (KeyboardState.IsKeyDown(Keys.Escape))
            {
                Close();
            }

            GuiController.Update(this, (float)e.Time);
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.ClearColor(Color4.Black);

            // Clears the colour buffers
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            ImGui.Begin("Main Menu", windowFlags);

            ImGui.SetWindowPos(System.Numerics.Vector2.Zero);
            ImGui.SetWindowSize(new System.Numerics.Vector2(window_size.X, window_size.Y));

            CreateText("Simple Recursive Renderer", 1.5f);

            if (CreateButton("New Scene", 0.5f))
            {
                Program.OpenPreview();
            }
            CreateButton("Load Scene", -0.5f);
            CreateButton("Exit", -1.5f);

            ImGui.End();

            GuiController.Render();

            // Checks if OpenGL has any errors
            ImGuiController.CheckGLError("End of frame");

            SwapBuffers();
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            // Updates the window size information
            window_size = ClientSize;

            // Sets the size of the OpenGL viewport
            GL.Viewport(0, 0, e.Width, e.Height);

            GuiController.WindowResized(ClientSize.X, ClientSize.Y);
        }

        bool CreateButton(string name, float line=0)
        {
            ImGui.SetCursorPosX((window_size.X - (ImGui.CalcTextSize(name).X + ImGui.GetStyle().ItemSpacing.X*2)) / 2);
            ImGui.SetCursorPosY((window_size.Y - (ImGui.CalcTextSize(name).Y + ImGui.GetStyle().ItemSpacing.Y*2) * (1 + 2*line)) / 2);
            return ImGui.Button(name);
        }

        void CreateText(string name, float line=0)
        {
            ImGui.SetCursorPosX((window_size.X - (ImGui.CalcTextSize(name).X + ImGui.GetStyle().ItemSpacing.X*2)) / 2);
            ImGui.SetCursorPosY((window_size.Y - (ImGui.CalcTextSize(name).Y + ImGui.GetStyle().ItemSpacing.Y*2) * (1 + 2*line)) / 2);
            ImGui.Text(name);
        }
    }
}