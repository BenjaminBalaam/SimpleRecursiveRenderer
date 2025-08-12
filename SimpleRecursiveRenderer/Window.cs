using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using OpenTK;
using ImGuiNET;
using SimpleRecursiveRenderer.Models;
using OpenTK.Platform.Windows;
using System;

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

        bool mouse_clicked = false;

        SimpleRecursiveRenderer.Models.Object selected_object;

        Vector3 objPos = Vector3.Zero;
        Vector3 objEuler = Vector3.Zero;
        System.Numerics.Vector4 objColour = System.Numerics.Vector4.Zero;

        Vector3 camPos = Vector3.Zero;
        Vector3 camEuler = Vector3.Zero;

        float camFOV = 45.0f;

        System.Numerics.Vector4 bgColour = System.Numerics.Vector4.Zero;

        float orbitDistance = 0;
        Vector3 orbitPos = Vector3.Zero;

        Vector3 viewPos = Vector3.Zero;
        Quaternion viewRot = Quaternion.Identity;

        public Window(int width, int height, string title, World world) : base(GameWindowSettings.Default, new NativeWindowSettings() { Size = (width, height), Title = title })
        {
            this.world = world;
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            ProcessWorld();

            GL.ClearColor(world.bgColour);

            VertexBufferObject = GL.GenBuffer();

            shader = new Shader("shader.vert", "shader.frag", "shader.compute");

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
            GL.PolygonOffset(-2, 0);
            GL.LineWidth(2);

            //CursorState = CursorState.Grabbed;

            selected_object = world.objects[0];

            objPos = selected_object.position;
            objEuler = Helper.RadiansToDegrees(selected_object.rotation.ToEulerAngles());
            objColour = Helper.OpenTKToSystemVector4((Vector4)selected_object.colour);

            camPos = world.camera.position;
            camEuler = Helper.RadiansToDegrees(world.camera.rotation.ToEulerAngles());

            bgColour = Helper.OpenTKToSystemVector4((Vector4)world.bgColour);

            viewPos = world.camera.position;
            viewRot = world.camera.rotation;
            orbitDistance = world.camera.position.Length;
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            ProcessWorld();

            GL.ClearColor(world.bgColour);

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

            float scroll_speed = 1.0f;
            float look_speed = 0.01f;

            // orbitPos = selected_object.position;

            if (MouseState.ScrollDelta.Y != 0)
            {
                orbitDistance = Helper.ZeroClamp(orbitDistance + MouseState.ScrollDelta.Y * -scroll_speed);

                viewPos = orbitPos + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();
            }

            if (mouse_clicked)
            {
                if (MouseState.IsButtonDown(MouseButton.Right))
                {
                    Vector3 axis = Vector3.Cross(Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)), new Vector3(0, 1, 0));
                    viewRot = Quaternion.FromAxisAngle(axis, MouseState.Delta.Y * look_speed) * viewRot;

                    viewRot = Quaternion.FromAxisAngle(new Vector3(0, 1, 0), MouseState.Delta.X * -look_speed) * viewRot;

                    viewPos = orbitPos + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();
                }

                if (MouseState.IsButtonReleased(MouseButton.Right))
                {
                    viewPos = orbitPos + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot));
                }

                if ((Helper.DegreesToRadians(camEuler) / (2 * float.Pi)).Normalized() * 2 * float.Pi != world.camera.rotation.ToEulerAngles())
                {
                    camEuler = Helper.RadiansToDegrees(world.camera.rotation.ToEulerAngles());
                }

                if (MouseState.IsButtonPressed(MouseButton.Left))
                {
                    Ray ray = ClickRaytrace(ClientSize, viewPos, viewRot, camFOV, world.objects, MouseState.Position);

                    if (ray.hit)
                    {
                        selected_object = ray.hit_obj;
                        ReassignUI();
                    }
                }
            }
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            GuiController.Update(this, (float)e.Time);

            GL.Clear(ClearBufferMask.ColorBufferBit);

            Matrix4 view = Matrix4.CreateTranslation(-viewPos) * Matrix4.CreateFromQuaternion(viewRot.Inverted());

            shader.Use(ClientSize.X, ClientSize.Y, view, camFOV);

            GL.BindVertexArray(VertexArrayObject);
            GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0);

            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Line);
            GL.Enable(EnableCap.PolygonOffsetLine);

            ProcessWireframeWorld();

            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.DynamicDraw);

            GL.BindVertexArray(VertexArrayObject);

            GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0);

            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Fill);
            GL.Disable(EnableCap.PolygonOffsetLine);

            ImGui.Begin("Menu", windowFlags);

            if (ImGui.BeginTabBar("Main"))
            {
                if (ImGui.BeginTabItem("Object"))
                {
                    ImGui.Text(selected_object.name);

                    ImGui.Text("Position");
                    ImGui.DragFloat("X: ", ref objPos.X, uiDragSpeed);
                    ImGui.DragFloat("Y: ", ref objPos.Y, uiDragSpeed);
                    ImGui.DragFloat("Z: ", ref objPos.Z, uiDragSpeed);

                    ImGui.Text("Rotation");
                    ImGui.DragFloat("Pitch: ", ref objEuler.X, uiDragSpeed);
                    ImGui.DragFloat("Yaw: ", ref objEuler.Y, uiDragSpeed);
                    ImGui.DragFloat("Roll: ", ref objEuler.Z, uiDragSpeed);

                    selected_object.position = objPos;
                    selected_object.rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(objEuler));

                    ImGui.ColorEdit4("Colour: ", ref objColour);

                    selected_object.colour = (Color4)Helper.SystemToOpenTKVector4(objColour);

                    if (ImGui.Button("Focus Object"))
                    {
                        orbitPos = selected_object.position;

                        viewPos = orbitPos + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();
                    }

                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem("Camera"))
                {
                    ImGui.Text("Position");
                    ImGui.DragFloat("X", ref camPos.X, uiDragSpeed);
                    ImGui.DragFloat("Y", ref camPos.Y, uiDragSpeed);
                    ImGui.DragFloat("Z", ref camPos.Z, uiDragSpeed);

                    ImGui.Text("Rotation");
                    ImGui.DragFloat("Pitch", ref camEuler.X, uiDragSpeed);
                    ImGui.DragFloat("Yaw", ref camEuler.Y, uiDragSpeed);
                    ImGui.DragFloat("Roll", ref camEuler.Z, uiDragSpeed);

                    world.camera.position = camPos;
                    world.camera.rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(camEuler));

                    ImGui.DragFloat("FOV", ref camFOV, uiDragSpeed*2);

                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem("World"))
                {
                    ImGui.ColorEdit4("Colour: ", ref bgColour);

                    world.bgColour = (Color4)Helper.SystemToOpenTKVector4(bgColour);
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

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            if (ImGui.GetIO().WantCaptureMouse)
            {
                return;
            }

            mouse_clicked = true;
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            mouse_clicked = false;
        }

        void ReassignUI()
        {
            objPos = selected_object.position;
            objEuler = Helper.RadiansToDegrees(selected_object.rotation.ToEulerAngles());
            objColour = Helper.OpenTKToSystemVector4((Vector4)selected_object.colour);
        }

        void ProcessWorld()
        {
            List<float> vert_list = new List<float>();
            List<uint> tris_list = new List<uint>();

            foreach (Models.Object obj in this.world.objects)
            {
                Matrix4 transform = Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);

                foreach (Triangle tri in obj.mesh.triangles)
                {
                    float scaler = 0.3f;
                    Vector3 n = Helper.NormaliseAndAbs(Vector3.Cross(obj.mesh.vertices[tri.v2] - obj.mesh.vertices[tri.v1], obj.mesh.vertices[tri.v3] - obj.mesh.vertices[tri.v1]));

                    Color4 col = new Color4(obj.colour.R + scaler * n.X, obj.colour.G + scaler * n.Y, obj.colour.B + scaler * n.Z, obj.colour.A);

                    vert_list.AddRange(new[] { obj.mesh.vertices[tri.v1].X, obj.mesh.vertices[tri.v1].Y, obj.mesh.vertices[tri.v1].Z,
                                               col.R, col.G, col.B, col.A });
                    vert_list.AddRange(Helper.Matrix4ToArray(transform));
                    vert_list.AddRange(new[] { obj.mesh.vertices[tri.v2].X, obj.mesh.vertices[tri.v2].Y, obj.mesh.vertices[tri.v2].Z,
                                               col.R, col.G, col.B, col.A });
                    vert_list.AddRange(Helper.Matrix4ToArray(transform));
                    vert_list.AddRange(new[] { obj.mesh.vertices[tri.v3].X, obj.mesh.vertices[tri.v3].Y, obj.mesh.vertices[tri.v3].Z,
                                               col.R, col.G, col.B, col.A });
                    vert_list.AddRange(Helper.Matrix4ToArray(transform));

                    tris_list.AddRange(new [] { (uint)(vert_list.Count / 23 - 1), (uint)(vert_list.Count / 23 - 2), (uint)(vert_list.Count / 23 - 3) });
                }
            }

            vertices = vert_list.ToArray();
            indices = tris_list.ToArray();
        }

        void ProcessWireframeWorld()
        {
            List<float> vert_list = new List<float>();
            List<uint> tris_list = new List<uint>();

            Models.Object obj = selected_object;

            Color4 colour = new Color4(0.0f, 0.0f, 0.0f, 1.0f);

            Matrix4 local = Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);

            foreach (Triangle tri in obj.mesh.triangles)
            {
                vert_list.AddRange(new[] { obj.mesh.vertices[tri.v1].X, obj.mesh.vertices[tri.v1].Y, obj.mesh.vertices[tri.v1].Z,
                                           colour.R, colour.G, colour.B, colour.A });
                vert_list.AddRange(Helper.Matrix4ToArray(local));
                vert_list.AddRange(new[] { obj.mesh.vertices[tri.v2].X, obj.mesh.vertices[tri.v2].Y, obj.mesh.vertices[tri.v2].Z,
                                           colour.R, colour.G, colour.B, colour.A });
                vert_list.AddRange(Helper.Matrix4ToArray(local));
                vert_list.AddRange(new[] { obj.mesh.vertices[tri.v3].X, obj.mesh.vertices[tri.v3].Y, obj.mesh.vertices[tri.v3].Z,
                                           colour.R, colour.G, colour.B, colour.A });
                vert_list.AddRange(Helper.Matrix4ToArray(local));

                tris_list.AddRange(new[] { (uint)(vert_list.Count / 23 - 1), (uint)(vert_list.Count / 23 - 2), (uint)(vert_list.Count / 23 - 3) });
            }

            vertices = vert_list.ToArray();
            indices = tris_list.ToArray();
        }

        public static Ray ClickRaytrace(Vector2 window_size, Vector3 view_pos, Quaternion view_rot, float cam_FOV, Models.Object[] objects, Vector2 click_pos)
        {
            Models.Object[] objs = new Models.Object[objects.Length];

            for (int i = 0; i < objects.Length; i++)
            {
                Models.Object obj = objects[i];

                Matrix4 transform = Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);
                Matrix4 view = Matrix4.CreateTranslation(-view_pos) * Matrix4.CreateFromQuaternion(view_rot.Inverted());
                Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(cam_FOV), (float)window_size.X / (float)window_size.Y, 0.1f, 1000.0f);

                Vector3[] verts = new Vector3[obj.mesh.vertices.Length];

                foreach (Triangle tri in obj.mesh.triangles)
                {
                    verts[tri.v1] = Helper.RemoveHomogeneity(new Vector4(obj.mesh.vertices[tri.v1], 1) * transform * view * projection);
                    verts[tri.v2] = Helper.RemoveHomogeneity(new Vector4(obj.mesh.vertices[tri.v2], 1) * transform * view * projection);
                    verts[tri.v3] = Helper.RemoveHomogeneity(new Vector4(obj.mesh.vertices[tri.v3], 1) * transform * view * projection);
                }

                objs[i] = new Models.Object(new Mesh(verts, obj.mesh.triangles), Vector3.Zero, Quaternion.Identity, obj.colour, obj.name);

            }

            Ray ray = new Ray(new Vector3(2 * click_pos.X / window_size.X - 1, -2 * click_pos.Y / window_size.Y + 1, -1), Vector3.UnitZ);

            ray.Cast(objs);

            if (ray.hit)
            {
                for (int i = 0; i < objs.Length; i++)
                {
                    if (objs[i] == ray.hit_obj)
                    {
                        ray.hit_obj = objects[i];

                        Matrix4 view = Matrix4.CreateTranslation(-view_pos) * Matrix4.CreateFromQuaternion(view_rot.Inverted());
                        Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(cam_FOV), (float)window_size.X / (float)window_size.Y, 0.1f, 100.0f);

                        ray.hit_position = Helper.RemoveHomogeneity(new Vector4(ray.hit_position, 1) * projection.Inverted() * view.Inverted());
                        ray.hit_normal = Helper.RemoveHomogeneity(new Vector4(ray.hit_normal, 1) * projection.Inverted() * Matrix4.CreateFromQuaternion(view_rot)).Normalized();

                        //ray.hit_position = (new Vector4((new Vector4(ray.hit_position, 1) * projection.Inverted()).Xyz, 1) * view.Inverted()).Xyz;
                        //ray.hit_normal = (new Vector4((new Vector4(ray.hit_normal, 1) * projection.Inverted()).Xyz, 1) * Matrix4.CreateFromQuaternion(view_rot)).Xyz;
                    }
                }
            }

            return ray;
        }
    }
}