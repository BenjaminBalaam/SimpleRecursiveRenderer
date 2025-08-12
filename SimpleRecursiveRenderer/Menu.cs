using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using ImGuiNET;
using SimpleRecursiveRenderer.Models;
using System.ComponentModel;

namespace SimpleRecursiveRenderer
{
    public class Menu : WindowMode
    {
        // Main Objects
        ImGuiController GuiController;

        // ImGui Flags
        ImGuiWindowFlags windowFlags;

        // Fonts
        ImFontPtr tiny_font;
        ImFontPtr small_font;
        ImFontPtr big_font;

        // General global data
        bool mouse_can_scroll;
        bool file_browser_open;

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

            ImGui.Begin("Load Project", ImGuiWindowFlags.NoSavedSettings);
            ImGui.SetWindowPos(new System.Numerics.Vector2(20, 20));
            ImGui.End();

            // <Fonts>
            tiny_font = io.Fonts.AddFontFromFileTTF(@"ProggyVector.ttf", 15);
            small_font = io.Fonts.AddFontFromFileTTF(@"Forque.ttf", 50);
            big_font = io.Fonts.AddFontFromFileTTF(@"Forque.ttf", 90);

            // Reloads font textures for new fonts
            GuiController.CreateDeviceResources();
            // </>

            // </>

            // General global data
            mouse_can_scroll = false;
            file_browser_open = false;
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

        public override void OnMouseWheel(MouseWheelEventArgs e)
        {
            ImGui.GetIO().AddMouseWheelEvent(e.OffsetX, e.OffsetY);

            if (ImGui.GetIO().WantCaptureMouse)
            {
                mouse_can_scroll = false;

                return;
            }

            mouse_can_scroll = true;
        }

        public override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            
        }

        public override void OnTextInput(TextInputEventArgs e)
        {
            // Tell ImGui a key has been pressed
            ImGui.GetIO().AddInputCharactersUTF8(e.AsString);
        }

        public override void OnClosing(CancelEventArgs e)
        {
            
        }

        void DrawGui()
        {
            // Creates the window
            ImGui.Begin("Main Menu", windowFlags);

            ImGui.SetWindowPos(System.Numerics.Vector2.Zero);
            ImGui.SetWindowSize(new System.Numerics.Vector2(window_size.X, window_size.Y));
            ImGui.GetStyle().ItemSpacing = new System.Numerics.Vector2(10, 10);

            // Everything until the font is popped will use the small font
            ImGui.PushFont(small_font);

            // Everything until the font is popped will use the big font
            ImGui.PushFont(big_font);
            CreateText("Simple Recursive Renderer", 2.0f);
            ImGui.PopFont();

            if (CreateButton("New Scene", 0.0f))
            {
                // Close the mode
                Dispose();

                // Move to the preview mode
                window.NewScene();

                return;
            }

            if (CreateButton("Load Scene", -1.0f))
            {
                file_browser_open = true;
            }

            if (file_browser_open)
            {
                ImGui.PushFont(tiny_font);

                ImGui.Begin("Load Project", ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize);

                ImGui.SetWindowSize(new System.Numerics.Vector2(420, 510));

                FileBrowser browser = FileBrowser.GetFilePicker(this, "C:/", "open", ".srr");

                if (browser.Draw())
                {
                    if (browser.result)
                    {
                        LoadProject(browser.SelectedFile);

                        FileBrowser.RemoveFilePicker(browser);

                        file_browser_open = false;

                        return;
                    }

                    file_browser_open = false;
                }

                ImGui.End();

                ImGui.PopFont();
            }

            if (CreateButton("Exit", -2.0f))
            {
                Close();
            }

            ImGui.PopFont();

            ImGui.End();

            GuiController.Render();

            // Checks if OpenGL has any errors
            ImGuiController.CheckGLError("End of frame");
        }

        bool CreateButton(string name, float line=0)
        {
            float padding_y = 20;

            // Calculates the size of the button
            float size_x = 500;
            float size_y = ImGui.CalcTextSize(name).Y + padding_y * 2;

            // Sets the position to start drawing
            ImGui.SetCursorPosX((window_size.X - (size_x)) / 2);
            ImGui.SetCursorPosY((window_size.Y - (size_y + ImGui.GetStyle().ItemSpacing.Y * 2) * (1 + 2*line)) / 2);

            return ImGui.Button(name, new System.Numerics.Vector2(size_x, size_y));
        }

        void CreateText(string name, float line=0)
        {
            // Calculates the size of the text
            float size_x = ImGui.CalcTextSize(name).X;
            float size_y = ImGui.CalcTextSize(name).Y;

            // Sets the position to start drawing
            ImGui.SetCursorPosX((window_size.X - (size_x + ImGui.GetStyle().ItemSpacing.X * 2)) / 2);
            ImGui.SetCursorPosY((window_size.Y - (size_y + ImGui.GetStyle().ItemSpacing.Y * 2) * (1 + 2*line)) / 2);

            ImGui.Text(name);
        }

        void LoadProject(string path)
        {
            using (StreamReader file = new StreamReader(path))
            {
                string text = file.ReadToEnd();

                World world = World.FromLoad(text);

                // Close the mode
                Dispose();

                // Move to the preview mode
                window.LoadScene(world);

                return;
            }
        }

        public override void Dispose()
        {
            // The gui must be deleted before the Menu is closed
            GuiController.Dispose();
        }
    }
}