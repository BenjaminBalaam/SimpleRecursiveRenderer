using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using ImGuiNET;
using SimpleRecursiveRenderer.Models;

namespace SimpleRecursiveRenderer
{
    public class Preview : GameWindow
    {
        // Main objects
        public World world;
        ImGuiController GuiController;
        Shader shader;

        // OpenGL Buffers and Arrays
        int VertexBufferObject;
        int VertexArrayObject;
        int FaceBufferObject;

        // Raw data used in rendering
        float[] raw_vertex_data;
        uint[] raw_face_data;

        // ImGui flags
        ImGuiWindowFlags windowFlags;

        // Constants
        const float uiDragSpeed = 0.03f;
        const float scroll_speed = 1.0f;
        const float look_speed = 0.01f;

        // Window Size
        public Vector2i window_size;

        // Currently selected object
        Models.Object selected_object;

        // <Data for gui fields>
        // World data
        System.Numerics.Vector4 bgColour;

        // Object data
        Vector3 objPos;
        Vector3 objEuler;
        System.Numerics.Vector4 objColour;

        // Camera data
        Vector3 camPos;
        Vector3 camEuler;
        float camFOV;
        // </>

        // Camera orbit data
        float orbitDistance;
        Vector3 orbitFocus;

        // Preview camera data
        Vector3 viewPos;
        Quaternion viewRot;

        // General global data
        bool mouse_clicked = false;

        public Preview(int width, int height, string title, World world) : base(GameWindowSettings.Default, new NativeWindowSettings() { Size = (width, height), Title = title })
        {
            this.world = world;
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            // Sets the window size
            window_size = ClientSize;

            // Creates the shader object
            shader = new Shader("shader.vert", "shader.frag", "shader.compute");

            // Creates the vertices and faces raw data based on the world
            CreateRawData();

            // <OpenGL Initialisation>
            GL.ClearColor(world.bgColour);

            // Creates the vertex buffer and array
            VertexBufferObject = GL.GenBuffer();
            VertexArrayObject = GL.GenVertexArray();

            // Binds the vertex buffer and array
            GL.BindVertexArray(VertexArrayObject);
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            // Copies the vertex raw data into the buffer
            GL.BufferData(BufferTarget.ArrayBuffer, raw_vertex_data.Length * sizeof(float), raw_vertex_data, BufferUsageHint.DynamicDraw);
            
            // <Sets the pointers to different attributes within the vertex array>
            // Position of the vertex
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 23 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            // Colour of the vertex
            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            // Transform matrix for the object the vertex is part of
            GL.VertexAttribPointer(2, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 7 * sizeof(float));
            GL.EnableVertexAttribArray(2);
            GL.VertexAttribPointer(3, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 11 * sizeof(float));
            GL.EnableVertexAttribArray(3);
            GL.VertexAttribPointer(4, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 15 * sizeof(float));
            GL.EnableVertexAttribArray(4);
            GL.VertexAttribPointer(5, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 19 * sizeof(float));
            GL.EnableVertexAttribArray(5);
            // </>

            // Creates the face buffer
            FaceBufferObject = GL.GenBuffer();

            // Binds the face buffer
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, FaceBufferObject);

            // Copies the face raw data into the buffer
            GL.BufferData(BufferTarget.ElementArrayBuffer, raw_face_data.Length * sizeof(uint), raw_face_data, BufferUsageHint.DynamicDraw);

            // Sets OpenGL flags and settings
            GL.Enable(EnableCap.DepthTest);
            GL.PolygonOffset(-2, 0);
            GL.LineWidth(2);
            // </>
            
            // <ImGui Initialisation>
            GuiController = new ImGuiController(window_size.X, window_size.Y);

            // Setting flags
            windowFlags = ImGuiWindowFlags.NoTitleBar;
            // </>

            InitialiseData();
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            // Is the window unfocused
            if (!IsFocused)
            {
                return;
            }
            
            ProcessMouseInput();
            ProcessKeyboardInput();

            // Updates the ImGui IO state
            GuiController.Update(this, (float)e.Time);

            ProcessGuiInput();
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            // Updates the vertices and faces raw data
            CreateRawData();

            GL.ClearColor(world.bgColour);

            // Clears the colour buffers
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            // A matrix representing the transformation from world space to camera space
            Matrix4 view = Matrix4.CreateTranslation(-viewPos) * Matrix4.CreateFromQuaternion(viewRot.Inverted());

            // Runs the shader
            shader.Use(window_size.X, window_size.Y, view, camFOV);

            // Rebinds the vertex buffer
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            // Copies the vertex raw data into the buffer
            GL.BufferData(BufferTarget.ArrayBuffer, raw_vertex_data.Length * sizeof(float), raw_vertex_data, BufferUsageHint.DynamicDraw);
            
            // Rebinds the vertex array
            GL.BindVertexArray(VertexArrayObject);

            // Draws the normal preview into the screen buffer
            GL.DrawElements(PrimitiveType.Triangles, raw_face_data.Length, DrawElementsType.UnsignedInt, 0);

            // Sets OpenGL to draw wireframe and offsets the drawing to be infront of the previous pass
            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Line);
            GL.Enable(EnableCap.PolygonOffsetLine);

            // Updates the vertices and faces raw data for the wireframe pass
            CreateRawWireframeData();

            // Rebinds the vertex buffer
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            // Copies the vertex raw data into the buffer
            GL.BufferData(BufferTarget.ArrayBuffer, raw_vertex_data.Length * sizeof(float), raw_vertex_data, BufferUsageHint.DynamicDraw);

            // Rebinds the vertex array
            GL.BindVertexArray(VertexArrayObject);

            // Draws the wireframe pass (for the selected object outline) into the screen buffer
            GL.DrawElements(PrimitiveType.Triangles, raw_face_data.Length, DrawElementsType.UnsignedInt, 0);

            // Sets OpenGL to draw filled and removes the offset
            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Fill);
            GL.Disable(EnableCap.PolygonOffsetLine);

            DrawGui();

            // Swaps the screen buffers so the screen is updated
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

        protected override void OnUnload()
        {
            base.OnUnload();

            // The shader must be deleted before the Preview is closed
            shader.Dispose();
        }

        protected override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            // Tell ImGui a key has been pressed
            ImGui.GetIO().AddInputCharacter((uint)e.Key);
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            // Make sure clicks do not persist through the Gui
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

        public void InitialiseData()
        {
            // Sets the initial selected object
            selected_object = world.objects[0];

            // <Sets the initial data for gui fields>
            // World data
            bgColour = Helper.OpenTKToSystemVector4((Vector4)world.bgColour);

            // Object data
            objPos = selected_object.position;
            objEuler = Helper.RadiansToDegrees(selected_object.rotation.ToEulerAngles());
            objColour = Helper.OpenTKToSystemVector4((Vector4)selected_object.colour);

            // Camera data
            camPos = world.camera.position;
            camEuler = Helper.RadiansToDegrees(world.camera.rotation.ToEulerAngles());
            camFOV = 45.0f;
            // </>

            // Sets the initial camera orbit data
            orbitDistance = world.camera.position.Length;
            orbitFocus = selected_object.position;

            // Sets the initial preview camera data
            viewPos = world.camera.position;
            viewRot = world.camera.rotation;
        }

        void ReassignGui()
        {
            // Sets Gui inputs for Object to the data for the newly selected object
            objPos = selected_object.position;
            objEuler = Helper.RadiansToDegrees(selected_object.rotation.ToEulerAngles());
            objColour = Helper.OpenTKToSystemVector4((Vector4)selected_object.colour);
        }

        void CreateRawData()
        {
            List<float> vert_list = new List<float>();
            List<uint> face_list = new List<uint>();

            foreach (Models.Object obj in this.world.objects)
            {
                // The matrix representing the transform from local space to world space
                Matrix4 local = Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);

                foreach (Triangle tri in obj.mesh.triangles)
                {
                    // The colour of each face is slightly adjusted based on the normal so you can see the different faces
                    float scaler = 0.3f * Helper.GetColourMagnitude(obj.colour);
                    Vector3 n = Helper.NormaliseAndAbs(Vector3.Cross(obj.mesh.vertices[tri.v2] - obj.mesh.vertices[tri.v1], obj.mesh.vertices[tri.v3] - obj.mesh.vertices[tri.v1]));
                    Color4 col = new Color4(obj.colour.R + scaler * n.X, obj.colour.G + scaler * n.Y, obj.colour.B + scaler * n.Z, obj.colour.A);

                    // Adds the vertex data to the list
                    vert_list.AddRange(new[] { obj.mesh.vertices[tri.v1].X, obj.mesh.vertices[tri.v1].Y, obj.mesh.vertices[tri.v1].Z,
                                               col.R, col.G, col.B, col.A });
                    vert_list.AddRange(Helper.Matrix4ToArray(local));
                    vert_list.AddRange(new[] { obj.mesh.vertices[tri.v2].X, obj.mesh.vertices[tri.v2].Y, obj.mesh.vertices[tri.v2].Z,
                                               col.R, col.G, col.B, col.A });
                    vert_list.AddRange(Helper.Matrix4ToArray(local));
                    vert_list.AddRange(new[] { obj.mesh.vertices[tri.v3].X, obj.mesh.vertices[tri.v3].Y, obj.mesh.vertices[tri.v3].Z,
                                               col.R, col.G, col.B, col.A });
                    vert_list.AddRange(Helper.Matrix4ToArray(local));

                    // Adds the face data to the list
                    face_list.AddRange(new [] { (uint)(vert_list.Count / 23 - 1), (uint)(vert_list.Count / 23 - 2), (uint)(vert_list.Count / 23 - 3) });
                }
            }

            raw_vertex_data = vert_list.ToArray();
            raw_face_data = face_list.ToArray();
        }

        void CreateRawWireframeData()
        {
            List<float> vert_list = new List<float>();
            List<uint> face_list = new List<uint>();

            // This pass will only draw the selected object
            Models.Object obj = selected_object;

            // The wireframe is black
            Color4 colour = new Color4(0.0f, 0.0f, 0.0f, 1.0f);

            // The matrix representing the transform from local space to world space
            Matrix4 local = Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);

            foreach (Triangle tri in obj.mesh.triangles)
            {
                // Adds the vertex data to the list
                vert_list.AddRange(new[] { obj.mesh.vertices[tri.v1].X, obj.mesh.vertices[tri.v1].Y, obj.mesh.vertices[tri.v1].Z,
                                            colour.R, colour.G, colour.B, colour.A });
                vert_list.AddRange(Helper.Matrix4ToArray(local));
                vert_list.AddRange(new[] { obj.mesh.vertices[tri.v2].X, obj.mesh.vertices[tri.v2].Y, obj.mesh.vertices[tri.v2].Z,
                                            colour.R, colour.G, colour.B, colour.A });
                vert_list.AddRange(Helper.Matrix4ToArray(local));
                vert_list.AddRange(new[] { obj.mesh.vertices[tri.v3].X, obj.mesh.vertices[tri.v3].Y, obj.mesh.vertices[tri.v3].Z,
                                            colour.R, colour.G, colour.B, colour.A });
                vert_list.AddRange(Helper.Matrix4ToArray(local));

                // Adds the face data to the list
                face_list.AddRange(new[] { (uint)(vert_list.Count / 23 - 1), (uint)(vert_list.Count / 23 - 2), (uint)(vert_list.Count / 23 - 3) });
            }

            raw_vertex_data = vert_list.ToArray();
            raw_face_data = face_list.ToArray();
        }

        public Ray MouseRayCast(Vector2 window_size, Vector3 view_pos, Quaternion view_rot, float cam_FOV, Models.Object[] objects, Vector2 click_pos)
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

    void ProcessMouseInput()
        {
            if (MouseState.ScrollDelta.Y != 0)
            {
                // If mouse is scrolling, change the orbit distance based on this, then update view position accordingly
                orbitDistance = Helper.ZeroClamp(orbitDistance + MouseState.ScrollDelta.Y * -scroll_speed);
                viewPos = orbitFocus + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();
            }

            if (mouse_clicked)
            {
                if (MouseState.IsButtonDown(MouseButton.Right))
                {
                    // If right clicked, rotate and move the view based on the vertical and horizontal mouse movement
                    Vector3 axis = Vector3.Cross(Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)), new Vector3(0, 1, 0));

                    viewRot = Quaternion.FromAxisAngle(axis, MouseState.Delta.Y * look_speed) * viewRot;
                    viewRot = Quaternion.FromAxisAngle(new Vector3(0, 1, 0), MouseState.Delta.X * -look_speed) * viewRot;

                    viewPos = orbitFocus + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();
                }

                if (MouseState.IsButtonReleased(MouseButton.Right))
                {
                    // If right click is released, update the view position one last time
                    viewPos = orbitFocus + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot));
                }

                if ((Helper.DegreesToRadians(camEuler) / (2 * float.Pi)).Normalized() * 2 * float.Pi != world.camera.rotation.ToEulerAngles())
                {
                    // Sets the gui field for camera rotation to the real camera rotation
                    camEuler = Helper.RadiansToDegrees(world.camera.rotation.ToEulerAngles());
                }

                if (MouseState.IsButtonPressed(MouseButton.Left))
                {
                    // If left clicked, a ray is cast from where they clicked
                    Ray ray = MouseRayCast(window_size, viewPos, viewRot, camFOV, world.objects, MouseState.Position);
                    //Ray ray = ClickRaytrace(ClientSize, viewPos, viewRot, camFOV, world.objects, MouseState.Position);

                    // If the ray hit an object make this the selected object and update the gui accordingly
                    if (ray.hit)
                    {
                        selected_object = ray.hit_obj;
                        ReassignGui();
                    }
                }
            }
        }

        void ProcessKeyboardInput()
        {
            KeyboardState input = KeyboardState;

            // If the user pressed escape, quit the program
            if (input.IsKeyDown(Keys.Escape))
            {
                Close();
            }
        }

        void DrawGui()
        {
            // Creates the window
            ImGui.Begin("Menu", windowFlags);

            // Creates a tab bar where the user can select different tabs
            if (ImGui.BeginTabBar("Main"))
            {
                if (ImGui.BeginTabItem("Object"))
                {
                    ImGui.Text(selected_object.name);

                    ImGui.Text("Position");
                    ImGui.DragFloat("X", ref objPos.X, uiDragSpeed);
                    ImGui.DragFloat("Y", ref objPos.Y, uiDragSpeed);
                    ImGui.DragFloat("Z", ref objPos.Z, uiDragSpeed);

                    ImGui.Text("Rotation");
                    ImGui.DragFloat("Pitch", ref objEuler.X, uiDragSpeed);
                    ImGui.DragFloat("Yaw", ref objEuler.Y, uiDragSpeed);
                    ImGui.DragFloat("Roll", ref objEuler.Z, uiDragSpeed);

                    ImGui.ColorEdit4("Colour", ref objColour);

                    if (ImGui.Button("Focus Object"))
                    {
                        FocusOnObject();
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

                    ImGui.DragFloat("FOV", ref camFOV, uiDragSpeed * 2);

                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem("World"))
                {
                    ImGui.ColorEdit4("Background Colour", ref bgColour);

                    ImGui.EndTabItem();
                }
                ImGui.EndTabBar();
            }

            ImGui.End();

            GuiController.Render();

            // Checks if OpenGL has any errors
            ImGuiController.CheckGLError("End of frame");
        }

        void ProcessGuiInput()
        {
            world.bgColour = (Color4)Helper.SystemToOpenTKVector4(bgColour);

            selected_object.position = objPos;
            selected_object.rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(objEuler));
            selected_object.colour = (Color4)Helper.SystemToOpenTKVector4(objColour);

            world.camera.position = camPos;
            world.camera.rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(camEuler));
        }

        void FocusOnObject()
        {
            // If the user presses the button, the camera will change to orbit around the selected object
            orbitFocus = selected_object.position;

            viewPos = orbitFocus + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();
        }
    }
}