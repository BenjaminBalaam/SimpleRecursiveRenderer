using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using ImGuiNET;
using SimpleRecursiveRenderer.Models;
using System.ComponentModel;
using System.Xml.Linq;

namespace SimpleRecursiveRenderer
{
    public class Window : GameWindow
    {
        Menu menu;
        Preview preview;
        Render render;

        WindowMode current_mode;

        public bool tutorial_mode;

        public bool close_confirm_open;

        public bool close_once;

        public Window(int width, int height, string title) : base(GameWindowSettings.Default, new NativeWindowSettings() { Size = (width, height), Title = title }) { }

        protected override void OnLoad()
        {
            base.OnLoad();

            // Creates the menu
            menu = new Menu();
            current_mode = menu;

            // Sets menu data
            menu.window = this;
            menu.Close = Close;
            menu.SwapBuffers = SwapBuffers;
            menu.window_size = ClientSize;

            menu.OnLoad();

            // Other settings
            close_confirm_open = false;
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            // Is the window unfocused
            if (!IsFocused)
            {
                return;
            }

            current_mode.OnUpdateFrame(e, MouseState, KeyboardState);
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            current_mode.OnRenderFrame(e);
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            current_mode.window_size = ClientSize;
            current_mode.OnResize(e);
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);

            current_mode.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            base.OnMouseUp(e);

            current_mode.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);

            current_mode.OnMouseWheel(e);
        }

        protected override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            base.OnKeyDown(e);

            current_mode.OnKeyDown(e);
        }

        protected override void OnTextInput(TextInputEventArgs e)
        {
            base.OnTextInput(e);

            current_mode.OnTextInput(e);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            if (!close_once)
            {
                current_mode.OnClosing(e);
            }

            close_once = true;
        }

        protected override void OnUnload()
        {
            base.OnUnload();

            current_mode.Dispose();
        }

        public void NewScene()
        {
            // Creates a new world
            World world = CreateDefaultWorld();

            // Creates the preview
            preview = new Preview(world);
            current_mode = preview;

            // Sets preview data
            preview.window = this;
            preview.Close = Close;
            preview.SwapBuffers = SwapBuffers;
            preview.window_size = ClientSize;
            preview.tutorial_mode = tutorial_mode;

            preview.OnLoad();
        }

        public void LoadScene(World world)
        {
            // Creates the preview
            preview = new Preview(world);
            current_mode = preview;

            // Sets preview data
            preview.window = this;
            preview.Close = Close;
            preview.SwapBuffers = SwapBuffers;
            preview.window_size = ClientSize;
            preview.tutorial_mode = tutorial_mode;

            preview.OnLoad();
        }

        public void ToMainMenu()
        {
            // Creates the menu
            menu = new Menu();
            current_mode = menu;

            // Sets menu data
            menu.window = this;
            menu.Close = Close;
            menu.SwapBuffers = SwapBuffers;
            menu.window_size = ClientSize;

            menu.OnLoad();
        }

        public void ToPreview(World world, bool closing=false)
        {
            // Creates the preview
            preview = new Preview(world);
            current_mode = preview;

            // Sets preview data
            preview.window = this;
            preview.Close = Close;
            preview.SwapBuffers = SwapBuffers;
            preview.window_size = ClientSize;
            preview.tutorial_mode = tutorial_mode;

            preview.OnLoad();

            if (closing)
            {
                if (!preview.CheckBeforeExit())
                {
                    preview.closing_program = true;
                }
                else
                {
                    Close();
                }
            }
        }

        public void ToRender(World world)
        {
            // Creates the render mode
            render = new Render(world);
            current_mode = render;

            // Sets render data
            render.window = this;
            render.Close = Close;
            render.SwapBuffers = SwapBuffers;
            render.window_size = ClientSize;

            render.OnLoad();
        }

        World CreateDefaultWorld()
        {
            return new World(new Models.Object[] { Models.Object.DefaultCube() }, new Camera(new Vector3(4.330127f, 6.123724f, 4.330127f), new Quaternion(-0.353553f, 0.353553f, 0.146447f, 0.853553f), 45.0f),
            new Material(new Color4(0.2f, 0.2f, 0.2f, 1.0f), 0, Color4.Black, 0, Color4.White, 0), ClientSize / 5, 500, 5);
        }

        World CreateNewWorld()
        {
            return new World(new Models.Object[] {
                new Models.Object(
                    Mesh.DefaultCube(),
                    new Vector3(0.0f, 0.0f, 0.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.White),
                    "Cube"
                )
            }, new Camera(new Vector3(4.330127f, 6.123724f, 4.330127f), new Quaternion(-0.353553f, 0.353553f, 0.146447f, 0.853553f), 45.0f),
            new Material(new Color4(0.2f, 0.2f, 0.2f, 1.0f), 0, Color4.Black, 0, Color4.White, 0.1f), ClientSize, 50, 2);
        }

        World CreateSampleWorld1()
        {
            return new World(new Models.Object[] {
                new Models.Object(
                    Mesh.Floor(),
                    new Vector3(0.0f, -1.0f, 0.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.White),
                    "Floor"
                ),
                new Models.Object(
                    Mesh.DefaultCube(),
                    new Vector3(0.0f, 0.0f, 0.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.Red),
                    "Cube1"
                ),
                new Models.Object(
                    Mesh.DefaultCube(),
                    new Vector3(2.0f, 0.0f, 0.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.Green),
                    "Cube2"
                ),
                new Models.Object(
                    Mesh.DefaultCube(),
                    new Vector3(0.0f, 2.0f, 0.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.Blue),
                    "Cube3"
                ),
                new Models.Object(
                    Mesh.DefaultCube(),
                    new Vector3(0.0f, 0.0f, 2.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.Yellow),
                    "Cube4"
                )
            }, new Camera(new Vector3(0.0f, 20.0f, 20.0f), Quaternion.FromEulerAngles(0, 0, 0), 45.0f),
            new Material(new Color4(0.2f, 0.2f, 0.2f, 1.0f), 0, Color4.Black, 0, Color4.White, 0.1f), ClientSize, 50, 2);
        }

        World CreateSampleWorld2()
        {
            return new World(new Models.Object[] {
                new Models.Object(
                    Mesh.Floor(),
                    new Vector3(0.0f, -1.0f, 0.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    new Material(Color4.White, 0.5f, Color4.White, 1, Color4.Black, 0),
                    "Floor"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(0.0f, 1.0f, 0.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, 0),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    new Material(Color4.White, 0, Color4.Black, 0, Color4.White, 10),
                    "LightSource"
                )
            }, new Camera(new Vector3(4.330127f, 6.123724f, 4.330127f), new Quaternion(-0.353553f, 0.353553f, 0.146447f, 0.853553f), 45.0f),
            new Material(new Color4(0.2f, 0.2f, 0.2f, 1.0f), 0, Color4.Black, 0, Color4.White, 0), ClientSize / 5, 50, 2);
        }

        World CreateSampleWorld3()
        {
            return new World(new Models.Object[] {

                new Models.Object(
                    Mesh.SmallPlane(),
                    new Vector3(1.9f, 0.0f, 0.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, float.Pi/2),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    new Material(Color4.White, 0, Color4.Black, 0, Color4.White, 5),
                    "LightSource"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(2.0f, 0.0f, 0.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, float.Pi/2),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.White),
                    "Wall1"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(0.0f, 0.0f, 2.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, 0),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.White),
                    "Wall2"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(-2.0f, 0.0f, 0.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, float.Pi/2),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.White),
                    "Wall3"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(0.0f, 0.0f, -2.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, 0),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.White),
                    "Wall4"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(0.0f, -2.0f, 0.0f),
                    Quaternion.FromEulerAngles(0, 0, 0),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.White),
                    "Wall5"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(0.0f, 2.0f, 0.0f),
                    Quaternion.FromEulerAngles(0, 0, 0),
                    new Vector3(1.0f, 1.0f, 1.0f),
                    Material.Diffuse(Color4.White),
                    "Wall6"
                ),
            }, new Camera(new Vector3(4.330127f, 6.123724f, 4.330127f), new Quaternion(-0.353553f, 0.353553f, 0.146447f, 0.853553f), 45.0f),
            new Material(new Color4(0.2f, 0.2f, 0.2f, 1.0f), 0, Color4.Black, 0, Color4.White, 0), ClientSize / 5, 500, 5);
        }

        public bool CloseConfirm(ImGuiController GuiController, string text, Action save, Action close)
        {
            bool close_after = false;

            ImFontPtr font = ImGui.GetIO().Fonts.AddFontFromFileTTF(@"ProggyVector.ttf", 15);
            GuiController.CreateDeviceResources();

            ImGui.PushFont(font);

            ImGui.Begin("Confirm close without saving", ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoSavedSettings);

            ImGui.SetWindowSize(new System.Numerics.Vector2(400, 200));
            ImGui.SetWindowPos(new System.Numerics.Vector2(ClientSize.X / 2 - 200, ClientSize.Y / 2 - 100));

            // Calculates the size of the text
            float size_x = ImGui.CalcTextSize(text).X;
            float size_y = ImGui.CalcTextSize(text).Y;

            // Sets the position to start drawing
            ImGui.SetCursorPosX((400 - (size_x + ImGui.GetStyle().ItemSpacing.X)) / 2);
            ImGui.SetCursorPosY((200 - (size_y + ImGui.GetStyle().ItemSpacing.Y)) / 2);

            ImGui.Text(text);

            size_y = ImGui.CalcTextSize("Save and close").Y;

            ImGui.SetCursorPosX(10);
            ImGui.SetCursorPosY(200 - (size_y + 20));

            if (ImGui.Button("Save and close"))
            {
                close_confirm_open = false;

                save();

                close_after = true;

                return close_after;
            }

            ImGui.SameLine();

            ImGui.SetCursorPosX((400 - (ImGui.CalcTextSize("Close without saving").X + ImGui.GetStyle().ItemSpacing.X)) / 2);

            if (ImGui.Button("Close without saving"))
            {
                close_confirm_open = false;

                close();

                return close_after;
            }

            ImGui.SameLine();

            ImGui.SetCursorPosX(400 - ImGui.CalcTextSize("Cancel").X - ImGui.GetStyle().ItemSpacing.X - 10);

            if (ImGui.Button("Cancel"))
            {
                close_confirm_open = false;

                close_once = false;

                if (render is not null)
                {
                    render.rendering_paused = false;
                }
            }

            ImGui.PopFont();
    
            ImGui.End();

            return close_after;
        }
    }
}