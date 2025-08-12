using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using OpenTK;
using ImGuiNET;
using SimpleRecursiveRenderer.Models;

namespace SimpleRecursiveRenderer
{
    public class Window : GameWindow
    {
        public World world;

        ImGuiController GuiController;

        float uiDragSpeed = 0.03f;

        ImGuiWindowFlags windowFlags;

        int VertexBufferObject;
        int VertexArrayObject;

        int ElementBufferObject;

        float[] vertices;
        uint[] indices;

        Shader shader;

        Vector3 objPos = Vector3.Zero;
        Vector3 objEuler = Vector3.Zero;

        Vector3 camPos = Vector3.Zero;
        Vector3 camEuler = Vector3.Zero;

        public Window(int width, int height, string title, World world) : base(GameWindowSettings.Default, new NativeWindowSettings() { Size = (width, height), Title = title })
        {
            this.world = world;

            //List<float> vert_list = new List<float>();
            //List<uint> tris_list = new List<uint>();

            //foreach (Models.Object obj in this.world.objects )
            //{
            //    Matrix4 transform = Matrix4.CreateTranslation(obj.position) * Matrix4.CreateFromQuaternion(obj.rotation);

            //    foreach (Vector3 vert in obj.mesh.vertices)
            //    {
            //        vert_list.AddRange(new [] { vert.X, vert.Y, vert.Z });
            //        vert_list.AddRange(new [] { obj.colour.R, obj.colour.G, obj.colour.B, obj.colour.A });
            //        vert_list.AddRange(Helper.Matrix4ToArray(transform));
            //    }

            //    foreach (Triangle tri in obj.mesh.triangles)
            //    {
            //        tris_list.AddRange(new[] { tri.v1, tri.v2, tri.v3 });
            //    }
            //}

            //vertices = vert_list.ToArray();
            //indices = tris_list.ToArray();
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            ProccessWorld();

            GL.ClearColor(world.bgColour);

            VertexBufferObject = GL.GenBuffer();

            shader = new Shader("shader.vert", "shader.frag");

            VertexArrayObject = GL.GenVertexArray();

            // ..:: Initialization code (done once (unless your object frequently changes)) :: ..
            // 1. bind Vertex Array Object
            GL.BindVertexArray(VertexArrayObject);
            // 2. copy our vertices array in a buffer for OpenGL to use
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.DynamicDraw);
            // 3. then set our vertex attributes pointers

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 23 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            GL.VertexAttribPointer(2, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 7 * sizeof(float));
            GL.EnableVertexAttribArray(2);
            GL.VertexAttribPointer(3, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 11 * sizeof(float));
            GL.EnableVertexAttribArray(3);
            GL.VertexAttribPointer(4, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 15 * sizeof(float));
            GL.EnableVertexAttribArray(4);
            GL.VertexAttribPointer(5, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 19 * sizeof(float));
            GL.EnableVertexAttribArray(5);

            ElementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.DynamicDraw);

            GuiController = new ImGuiController(ClientSize.X, ClientSize.Y);

            windowFlags = ImGuiWindowFlags.NoTitleBar;

            //ImGui.SetWindowSize(new System.Numerics.Vector2(400, 500));

            GL.Enable(EnableCap.DepthTest);

            //CursorState = CursorState.Grabbed;

            objPos = world.objects[0].position;
            objEuler = Helper.RadiansToDegrees(world.objects[0].rotation.ToEulerAngles());

            camPos = world.camera.position;
            camEuler = Helper.RadiansToDegrees(world.camera.rotation.ToEulerAngles());
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            ProccessWorld();

            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.DynamicDraw);

            if (!IsFocused) // check to see if the window is focused
            {
                return;
            }

            KeyboardState input = KeyboardState;

            if (input.IsKeyDown(Keys.Escape))
            {
                Close();
            }

            float movement_speed = 0.01f;
            float look_speed = 0.2f;
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            GuiController.Update(this, (float)e.Time);

            GL.Clear(ClearBufferMask.ColorBufferBit);

            Matrix4 view = Matrix4.CreateTranslation(-world.camera.position) * Matrix4.CreateFromQuaternion(world.camera.rotation.Inverted());

            shader.Use(ClientSize.X, ClientSize.Y, view);

            GL.BindVertexArray(VertexArrayObject);
            GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0);

            //ImGui.ShowDemoWindow();

            ImGui.Begin("Menu", windowFlags);

            if (ImGui.BeginTabBar("Main"))
            {
                if (ImGui.BeginTabItem("Object"))
                {
                    ImGui.Text("Position");
                    ImGui.DragFloat("X: ", ref objPos.X, uiDragSpeed);
                    ImGui.DragFloat("Y: ", ref objPos.Y, uiDragSpeed);
                    ImGui.DragFloat("Z: ", ref objPos.Z, uiDragSpeed);

                    ImGui.Text("Rotation");
                    ImGui.DragFloat("Pitch: ", ref objEuler.X, uiDragSpeed);
                    ImGui.DragFloat("Yaw: ", ref objEuler.Y, uiDragSpeed);
                    ImGui.DragFloat("Roll: ", ref objEuler.Z, uiDragSpeed);

                    world.objects[0].position = objPos;
                    world.objects[0].rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(objEuler));

                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem("Camera"))
                {
                    ImGui.Text("Position");
                    ImGui.DragFloat("X: ", ref camPos.X, uiDragSpeed);
                    ImGui.DragFloat("Y: ", ref camPos.Y, uiDragSpeed);
                    ImGui.DragFloat("Z: ", ref camPos.Z, uiDragSpeed);

                    ImGui.Text("Rotation");
                    ImGui.DragFloat("Pitch: ", ref camEuler.X, uiDragSpeed);
                    ImGui.DragFloat("Yaw: ", ref camEuler.Y, uiDragSpeed);
                    ImGui.DragFloat("Roll: ", ref camEuler.Z, uiDragSpeed);

                    world.camera.position = camPos;
                    world.camera.rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(camEuler));

                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem("World"))
                {
                    ImGui.EndTabItem();
                }
                ImGui.EndTabBar();
            }

            ImGui.End();

            GuiController.Render();
            ImGuiController.CheckGLError("End of frame");

            SwapBuffers();
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            GL.Viewport(0, 0, e.Width, e.Height);

            GuiController.WindowResized(ClientSize.X, ClientSize.Y);
        }

        protected override void OnUnload()
        {
            base.OnUnload();

            shader.Dispose();
        }

        protected override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            ImGui.GetIO().AddInputCharacter((uint)e.Key);
        }

        void ProccessWorld()
        {
            List<float> vert_list = new List<float>();
            List<uint> tris_list = new List<uint>();

            foreach (Models.Object obj in this.world.objects)
            {
                Matrix4 transform = Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);

                foreach (Vector3 vert in obj.mesh.vertices)
                {
                    vert_list.AddRange(new[] { vert.X, vert.Y, vert.Z });
                    vert_list.AddRange(new[] { obj.colour.R, obj.colour.G, obj.colour.B, obj.colour.A });
                    vert_list.AddRange(Helper.Matrix4ToArray(transform));
                }

                foreach (Triangle tri in obj.mesh.triangles)
                {
                    tris_list.AddRange(new[] { tri.v1, tri.v2, tri.v3 });
                }
            }

            vertices = vert_list.ToArray();
            indices = tris_list.ToArray();
        }
    }
}