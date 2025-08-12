using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using SimpleRecursiveRenderer.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRecursiveRenderer
{
    public class Window : GameWindow
    {
        Menu menu;
        Preview preview;
        Render render;

        WindowMode current_mode;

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


        protected override void OnUnload()
        {
            base.OnUnload();

            current_mode.Dispose();
        }

        public void NewScene()
        {
            // Creates a new world
            World world = CreateSampleWorld3();

            // Creates the preview
            preview = new Preview(world);
            current_mode = preview;

            // Sets preview data
            preview.window = this;
            preview.Close = Close;
            preview.SwapBuffers = SwapBuffers;
            preview.window_size = ClientSize;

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

        public void ToPreview(World world)
        {
            // Creates the preview
            preview = new Preview(world);
            current_mode = preview;

            // Sets preview data
            preview.window = this;
            preview.Close = Close;
            preview.SwapBuffers = SwapBuffers;
            preview.window_size = ClientSize;

            preview.OnLoad();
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

        World CreateNewWorld()
        {
            return new World(new Models.Object[] {
                new Models.Object(
                    Mesh.DefaultCube(),
                    new Vector3(0.0f, 0.0f, 0.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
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
                    Material.Diffuse(Color4.White),
                    "Floor"
                ),
                new Models.Object(
                    Mesh.DefaultCube(),
                    new Vector3(0.0f, 0.0f, 0.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
                    Material.Diffuse(Color4.Red),
                    "Cube1"
                ),
                new Models.Object(
                    Mesh.DefaultCube(),
                    new Vector3(2.0f, 0.0f, 0.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
                    Material.Diffuse(Color4.Green),
                    "Cube2"
                ),
                new Models.Object(
                    Mesh.DefaultCube(),
                    new Vector3(0.0f, 2.0f, 0.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
                    Material.Diffuse(Color4.Blue),
                    "Cube3"
                ),
                new Models.Object(
                    Mesh.DefaultCube(),
                    new Vector3(0.0f, 0.0f, 2.0f),
                    new Quaternion(0.0f, 0.0f, 0.0f),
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
                    new Material(Color4.White, 0.5f, Color4.White, 1, Color4.Black, 0),
                    "Floor"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(0.0f, 1.0f, 0.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, 0),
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
                    new Material(Color4.White, 0, Color4.Black, 0, Color4.White, 5),
                    "LightSource"
                ),                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(2.0f, 0.0f, 0.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, float.Pi/2),
                    Material.Diffuse(Color4.White),
                    "Wall1"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(0.0f, 0.0f, 2.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, 0),
                    Material.Diffuse(Color4.White),
                    "Wall2"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(-2.0f, 0.0f, 0.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, float.Pi/2),
                    Material.Diffuse(Color4.White),
                    "Wall3"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(0.0f, 0.0f, -2.0f),
                    Quaternion.FromEulerAngles(float.Pi/2, 0, 0),
                    Material.Diffuse(Color4.White),
                    "Wall4"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(0.0f, -2.0f, 0.0f),
                    Quaternion.FromEulerAngles(0, 0, 0),
                    Material.Diffuse(Color4.White),
                    "Wall5"
                ),
                new Models.Object(
                    Mesh.Plane(),
                    new Vector3(0.0f, 2.0f, 0.0f),
                    Quaternion.FromEulerAngles(0, 0, 0),
                    Material.Diffuse(Color4.White),
                    "Wall6"
                ),
            }, new Camera(new Vector3(4.330127f, 6.123724f, 4.330127f), new Quaternion(-0.353553f, 0.353553f, 0.146447f, 0.853553f), 45.0f),
            new Material(new Color4(0.2f, 0.2f, 0.2f, 1.0f), 0, Color4.Black, 0, Color4.White, 0), ClientSize / 5, 500, 5);
        }
    }
}