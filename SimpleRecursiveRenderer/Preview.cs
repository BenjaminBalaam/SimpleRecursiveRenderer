using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL;
using ImGuiNET;
using SimpleRecursiveRenderer.Models;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using System.ComponentModel.Design;
using System.Collections.Specialized;

namespace SimpleRecursiveRenderer
{
    public class Preview : WindowMode
    {
        // Main objects
        public World world;
        ImGuiController GuiController;
        PreviewShader shader;

        // OpenGL Buffers and Arrays
        int VertexBufferObject;
        int VertexArrayObject;
        int FaceBufferObject;

        // Raw data used in rendering
        float[] raw_vertex_data;
        uint[] raw_face_data;

        // ImGui flags
        ImGuiWindowFlags windowFlags;

        // Fonts
        ImFontPtr small_font;
        ImFontPtr big_font;

        // Constants
        const float uiDragSpeed = 0.03f;
        const float scroll_speed = 1.0f;
        const float look_speed = 0.01f;
        const float keyboard_move_speed = 0.005f;

        // Currently selected object
        Models.Object selected_object;

        // <Data for gui fields>
        // Object data
        Vector3 objPos;
        Vector3 objEuler;
        Vector3 objScale;
        bool objLockedScale;
        Vector3 objOldScale;

        // Camera data
        Vector3 camPos;
        Vector3 camEuler;
        float camFOV;

        // World data

        // Render data
        Vector2i resolution;
        int samples;
        int bounces;
        // </>

        // Camera orbit data
        float orbitDistance;
        Vector3 orbitFocus;

        // Preview camera data
        Vector3 viewPos;
        Quaternion viewRot;

        // Keyboard Shortcut Data
        string moving;
        string rotating;
        string scaling;
        Vector2 mouse_origin;
        Vector2 current_mouse_pos;
        Models.Object old_object;
        bool duplicating;

        // Latest Save File
        string latest_save_file;

        // General global data
        public bool tutorial_mode;
        bool mouse_clicked;
        bool mouse_can_scroll;
        bool shifting;
        bool file_browser_open;
        bool obj_browser_open;
        bool add_object_open;
        bool close_after;
        public bool closing_program;
        string material_open;

        public Preview(World world)
        {
            this.world = world;
        }

        public override void OnLoad()
        {
            // Creates the shader object
            shader = new PreviewShader("preview_shader.vert", "preview_shader.frag");

            // Creates the vertices and faces raw data based on the world
            CreateRawData();

            // <OpenGL Initialisation>
            GL.ClearColor(world.bgMaterial.colour);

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

            // Sets ImGui flags and settings
            ImGui.GetIO().ConfigFlags = ImGuiConfigFlags.NavEnableKeyboard;

            windowFlags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoSavedSettings;
            ImGui.GetStyle().WindowRounding = 5.0f;

            ImGui.Begin("Side Menu", ImGuiWindowFlags.NoSavedSettings);
            ImGui.SetWindowPos(System.Numerics.Vector2.Zero);
            ImGui.SetWindowSize(new System.Numerics.Vector2(300, 625));
            ImGui.End();
            ImGui.Begin("Save Project", ImGuiWindowFlags.NoSavedSettings);
            ImGui.SetWindowPos(new System.Numerics.Vector2(300, 0));
            ImGui.End();
            ImGui.Begin("Load Object", ImGuiWindowFlags.NoSavedSettings);
            ImGui.SetWindowPos(new System.Numerics.Vector2(300, 0));
            ImGui.End();

            // <Fonts>
            small_font = ImGui.GetIO().Fonts.AddFontFromFileTTF(@"ProggyVector.ttf", 15);
            big_font = ImGui.GetIO().Fonts.AddFontFromFileTTF(@"ProggyVector.ttf", 30);

            // Reloads font textures for new fonts
            GuiController.CreateDeviceResources();
            // </>

            // </>

            InitialiseData();
        }

        public override void OnUpdateFrame(FrameEventArgs e, MouseState mouseState, KeyboardState keyboardState)
        {
            ProcessMouseInput(mouseState);
            ProcessKeyboardInput(keyboardState);

            // Updates the ImGui IO state
            GuiController.Update(window, (float)e.Time);

            if (tutorial_mode)
            {
                ProcessTutorialGuiInput();
            }
            else
            {
                ProcessGuiInput();
            }
        }

        public override void OnRenderFrame(FrameEventArgs e)
        {
            // Updates the vertices and faces raw data
            CreateRawData();

            GL.ClearColor(world.bgMaterial.colour);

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

            // Rebinds the face array
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, FaceBufferObject);

            // Copies the face raw data into the buffer
            GL.BufferData(BufferTarget.ElementArrayBuffer, raw_face_data.Length * sizeof(uint), raw_face_data, BufferUsageHint.DynamicDraw);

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

            if (window.IsFocused)
            {
                if (tutorial_mode)
                {
                    DrawTutorialGui();
                }
                else
                {
                    DrawGui();
                }
            }

            // Swaps the screen buffers so the screen is updated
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

            mouse_clicked = true;
        }

        public override void OnMouseUp(MouseButtonEventArgs e)
        {
            mouse_clicked = false;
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
            if (!CheckBeforeExit())
            {
                e.Cancel = true;

                closing_program = true;
            }
        }

        public void InitialiseData()
        {
            // Sets the initial selected object
            selected_object = world.objects[0];

            // <Sets the initial data for gui fields>
            // Object data
            objPos = selected_object.position;
            objEuler = Helper.RadiansToDegrees(selected_object.rotation.ToEulerAngles());
            objScale = selected_object.scale;
            objLockedScale = false;
            objOldScale = objScale;

            // Camera data
            camPos = world.camera.position;
            camEuler = Helper.RadiansToDegrees(world.camera.rotation.ToEulerAngles());
            camFOV = world.camera.FOV;

            // World data

            // Render data
            resolution = world.resolution;
            samples = world.samples;
            bounces = world.bounces;
            // </>

            // Sets the initial camera orbit data
            orbitDistance = world.camera.position.Length;
            orbitFocus = selected_object.position;

            // Sets the initial preview camera data
            viewPos = world.viewPos;
            viewRot = world.viewRot;

            // Sets the keyboard shortcut data
            moving = "";
            rotating = "";
            scaling = "";
            mouse_origin = Vector2.Zero;
            current_mouse_pos = Vector2.Zero;
            duplicating = false;

            // General global data
            mouse_clicked = false;
            mouse_can_scroll = false;
            shifting = false; 
            file_browser_open = false;
            obj_browser_open = false;
            add_object_open = false;
            closing_program = false;
            material_open = "";
        }

        void CreateRawData()
        {
            List<float> vert_list = new List<float>();
            List<uint> face_list = new List<uint>();

            foreach (Models.Object obj in this.world.objects)
            {
                // The matrix representing the transform from local space to world space
                Matrix4 local = Matrix4.CreateScale(obj.scale) * Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);

                foreach (Triangle tri in obj.mesh.triangles)
                {
                    // The colour of each face is slightly adjusted based on the normal so you can see the different faces
                    float scaler = 0.1f;
                    Vector3 n = Helper.NormaliseAndAbs(Vector3.Cross(obj.mesh.vertices[tri.v2] - obj.mesh.vertices[tri.v1], obj.mesh.vertices[tri.v3] - obj.mesh.vertices[tri.v1]));
                    int seed = int.Parse(((int)Math.Abs(n.X * 1000)).ToString() + ((int)Math.Abs(n.Y * 1000)).ToString() + ((int)Math.Abs(n.Z * 1000)).ToString());
                    Random rand = new Random(seed);
                    float adjustment = (float)(rand.NextDouble() - 0.5) * scaler;
                    Color4 col = new Color4(obj.material.colour.R + adjustment, obj.material.colour.G + adjustment, obj.material.colour.B + adjustment, obj.material.colour.A);

                    //Color4 col = new Color4(obj.material.colour.R + scaler * n.X, obj.material.colour.G + scaler * n.Y, obj.material.colour.B + scaler * n.Z, obj.material.colour.A);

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
            Matrix4 local = Matrix4.CreateScale(obj.scale) * Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);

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

        void ProcessMouseInput(MouseState mouseState)
        {
            current_mouse_pos = mouseState.Position;

            if (moving != "")
            {
                if (moving == "X")
                {
                    float distance = Helper.SignedLength(current_mouse_pos - mouse_origin);

                    selected_object.position.X = old_object.position.X + distance * keyboard_move_speed;

                    ReassignGui();
                }
                else if (moving == "Y")
                {
                    float distance = Helper.SignedLength(current_mouse_pos - mouse_origin);

                    selected_object.position.Y = old_object.position.Y - distance * keyboard_move_speed;

                    ReassignGui();
                }
                else if (moving == "Z")
                {
                    float distance = Helper.SignedLength(current_mouse_pos - mouse_origin);

                    selected_object.position.Z = old_object.position.Z + distance * keyboard_move_speed;

                    ReassignGui();
                }

                if (mouse_clicked)
                {
                    moving = "";
                }

                return;
            }
            else if (rotating != "")
            {
                if (rotating == "X")
                {
                    float distance = Helper.SignedLength(current_mouse_pos - mouse_origin);

                    selected_object.rotation = old_object.rotation + Quaternion.FromEulerAngles(distance * keyboard_move_speed, 0, 0);

                    ReassignGui();
                }
                else if (rotating == "Y")
                {
                    float distance = Helper.SignedLength(current_mouse_pos - mouse_origin);

                    selected_object.rotation = old_object.rotation + Quaternion.FromEulerAngles(0, distance * keyboard_move_speed, 0);

                    ReassignGui();
                }
                else if (rotating == "Z")
                {
                    float distance = Helper.SignedLength(current_mouse_pos - mouse_origin);

                    selected_object.rotation = old_object.rotation + Quaternion.FromEulerAngles(0, 0, distance * keyboard_move_speed);

                    ReassignGui();
                }

                if (mouse_clicked)
                {
                    rotating = "";
                }

                return;
            }
            else if (scaling != "")
            {
                if (scaling == "X")
                {
                    float distance = Helper.SignedLength(current_mouse_pos - mouse_origin);

                    selected_object.scale.X = old_object.scale.X + distance * keyboard_move_speed;

                    ReassignGui();
                }
                else if (scaling == "Y")
                {
                    float distance = Helper.SignedLength(current_mouse_pos - mouse_origin);

                    selected_object.scale.Y = old_object.scale.Y + distance * keyboard_move_speed;

                    ReassignGui();
                }
                else if (scaling == "Z")
                {
                    float distance = Helper.SignedLength(current_mouse_pos - mouse_origin);

                    selected_object.scale.Z = old_object.scale.Z + distance * keyboard_move_speed;

                    ReassignGui();
                }

                if (mouse_clicked)
                {
                    scaling = "";
                }

                return;
            }

            if (mouse_can_scroll && mouseState.ScrollDelta.Y != 0)
            {
                // If mouse is scrolling, change the orbit distance based on this, then update view position accordingly
                orbitDistance = Helper.ZeroClamp(orbitDistance + mouseState.ScrollDelta.Y * -scroll_speed);
                viewPos = orbitFocus + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();
            }

            if (mouse_clicked)
            {
                if (mouseState.IsButtonDown(MouseButton.Right))
                {
                    // If right clicked, orbit and move the view based on the vertical and horizontal mouse movement
                    Vector3 axis = Vector3.Cross(Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)), new Vector3(0, 1, 0));

                    viewRot = Quaternion.FromAxisAngle(axis, mouseState.Delta.Y * look_speed) * viewRot;
                    viewRot = Quaternion.FromAxisAngle(new Vector3(0, 1, 0), mouseState.Delta.X * -look_speed) * viewRot;

                    viewPos = orbitFocus + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();
                }

                if (mouseState.IsButtonReleased(MouseButton.Right))
                {
                    // If right click is released, update the view position one last time
                    viewPos = orbitFocus + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot));
                }

                if ((Helper.DegreesToRadians(camEuler) / (2 * float.Pi)).Normalized() * 2 * float.Pi != world.camera.rotation.ToEulerAngles())
                {
                    // Sets the gui field for camera rotation to the real camera rotation
                    camEuler = Helper.RadiansToDegrees(world.camera.rotation.ToEulerAngles());
                }

                if (mouseState.IsButtonPressed(MouseButton.Left))
                {
                    // If left clicked, a ray is cast from where they clicked
                    Ray ray = MouseRayCast(mouseState.Position);

                    // If the ray hit an object make this the selected object and update the gui accordingly
                    if (ray.hit)
                    {
                        selected_object = ray.hit_obj;
                        ReassignGui();
                    }
                }

                if (mouseState.IsButtonDown(MouseButton.Middle))
                {
                    if (shifting)
                    {
                        // If middle clicking and holding shift, Drag the screen
                        Vector3 x_axis = Helper.RemoveHomogeneity(new Vector4(1, 0, 0, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();
                        Vector3 y_axis = Helper.RemoveHomogeneity(new Vector4(0, 1, 0, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();

                        viewPos += x_axis * mouseState.Delta.X * -look_speed + y_axis * mouseState.Delta.Y * look_speed;
                        orbitFocus += x_axis * mouseState.Delta.X * -look_speed + y_axis * mouseState.Delta.Y * look_speed;
                    }
                    else
                    {
                        // If middle clicked, rotate the view based on the vertical and horizontal mouse movement
                        Vector3 axis = Vector3.Cross(Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)), new Vector3(0, 1, 0));

                        viewRot = Quaternion.FromAxisAngle(axis, mouseState.Delta.Y * look_speed) * viewRot;
                        viewRot = Quaternion.FromAxisAngle(new Vector3(0, 1, 0), mouseState.Delta.X * -look_speed) * viewRot;

                        Vector3 forward = -Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();

                        orbitFocus = viewPos + forward * orbitDistance;
                    }
                }
            }

            world.viewPos = viewPos;
            world.viewRot = viewRot;
        }

        void ProcessKeyboardInput(KeyboardState keyboardState)
        {
            if (keyboardState.IsKeyDown(Keys.LeftShift) || keyboardState.IsKeyDown(Keys.RightShift))
            {
                shifting = true;
            }
            else
            {
                shifting = false;
            }

            if (!file_browser_open && keyboardState.IsKeyDown(Keys.S) && (keyboardState.IsKeyDown(Keys.LeftControl) || keyboardState.IsKeyDown(Keys.RightControl)))
            {
                file_browser_open = true;
            }

            if (!obj_browser_open && keyboardState.IsKeyDown(Keys.O) && (keyboardState.IsKeyDown(Keys.LeftControl) || keyboardState.IsKeyDown(Keys.RightControl)))
            {
                obj_browser_open = true;
            }

            if (keyboardState.IsKeyPressed(Keys.Escape))
            {
                if (moving != "" || rotating != "" || scaling != "")
                {
                    moving = "";
                    rotating = "";
                    scaling = "";

                    world.objects[Array.IndexOf(world.objects, selected_object)] = old_object;
                    selected_object = old_object;

                    ReassignGui();
                }
                else if (window.close_confirm_open)
                {
                    window.close_confirm_open = false;

                    window.close_once = false;
                }
                else if (file_browser_open)
                {
                    file_browser_open = false;
                }
                else if (obj_browser_open)
                {
                    obj_browser_open = false;
                }
                else if (add_object_open)
                {
                    add_object_open = false;
                }
                else if (material_open != "")
                {
                    material_open = "";
                }
            }

            if (!(window.close_confirm_open || file_browser_open || obj_browser_open || add_object_open || (material_open != "")))
            {
                if (keyboardState.IsKeyPressed(Keys.M) && rotating == "" && scaling == "")
                {
                    if (moving == "")
                    {
                        moving = ".";

                        old_object = selected_object.Clone();
                    }

                    mouse_origin = current_mouse_pos;
                }
                else if (keyboardState.IsKeyPressed(Keys.R) && moving == "" && scaling == "")
                {
                    if (rotating == "")
                    {
                        rotating = ".";

                        old_object = selected_object.Clone();
                    }

                    mouse_origin = current_mouse_pos;
                }
                else if (keyboardState.IsKeyPressed(Keys.S) && moving == "" && rotating == "")
                {
                    if (scaling == "")
                    {
                        scaling = ".";

                        old_object = selected_object.Clone();
                    }

                    mouse_origin = current_mouse_pos;
                }

                if (keyboardState.IsKeyPressed(Keys.X))
                {
                    if (moving != "")
                    {
                        moving = "X";
                    }
                    else if (rotating != "")
                    {
                        rotating = "X";
                    }
                    else if (scaling != "")
                    {
                        scaling = "X";
                    }
                }
                else if (keyboardState.IsKeyPressed(Keys.Y))
                {
                    if (moving != "")
                    {
                        moving = "Y";
                    }
                    else if (rotating != "")
                    {
                        rotating = "Y";
                    }
                    else if (scaling != "")
                    {
                        scaling = "Y";
                    }
                }
                else if (keyboardState.IsKeyPressed(Keys.Z))
                {
                    if (moving != "")
                    {
                        moving = "Z";
                    }
                    else if (rotating != "")
                    {
                        rotating = "Z";
                    }
                    else if (scaling != "")
                    {
                        scaling = "Z";
                    }
                }

                if (keyboardState.IsKeyPressed(Keys.F5))
                {
                    // Close the mode
                    Dispose();

                    // Move to the render mode
                    window.ToRender(world);

                    return;
                }

                if (keyboardState.IsKeyPressed(Keys.Delete))
                {
                    if (world.objects.Length > 1)
                    {
                        int i = Array.IndexOf(world.objects, selected_object);

                        if (i + 1 == world.objects.Length)
                        {
                            i--;
                        }

                        world.RemoveObject(selected_object);

                        selected_object = world.objects[i];

                        ReassignGui();
                    }
                }

                if ((keyboardState.IsKeyDown(Keys.LeftControl) || keyboardState.IsKeyDown(Keys.RightControl)) && keyboardState.IsKeyDown(Keys.D))
                {
                    if (!duplicating)
                    {
                        duplicating = true;

                        world.AddObject(selected_object.Clone());
                    }
                }
                else if (duplicating)
                {
                    duplicating = false;
                }
            }
        }

        void ProcessGuiInput()
        {
            selected_object.position = objPos;
            selected_object.rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(objEuler));

            if (objLockedScale)
            {
                if (objOldScale.X != objScale.X)
                {
                    if (objOldScale.X != 0)
                    {
                        float scaler = objScale.X / objOldScale.X;

                        objScale.Y *= scaler;
                        objScale.Z *= scaler;
                    }
                    else
                    {
                        objScale.Y = objScale.X;
                        objScale.Z = objScale.X;
                    }
                }
                else if (objOldScale.Y != objScale.Y)
                {
                    if (objOldScale.Y != 0)
                    {
                        float scaler = objScale.Y / objOldScale.Y;

                        objScale.X *= scaler;
                        objScale.Z *= scaler;
                    }
                    else
                    {
                        objScale.X = objScale.Y;
                        objScale.Z = objScale.Y;
                    }
                }
                else if (objOldScale.Z != objScale.Z)
                {
                    if (objOldScale.Z != 0)
                    {
                        float scaler = objScale.Z / objOldScale.Z;

                        objScale.X *= scaler;
                        objScale.Y *= scaler;
                    }
                    else
                    {
                        objScale.X = objScale.Z;
                        objScale.Y = objScale.Z;
                    }
                }
            }

            selected_object.scale = objScale;

            world.camera.position = camPos;
            world.camera.rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(camEuler));

            world.resolution = resolution;
            world.samples = samples;
            world.bounces = bounces;
        }

        void ProcessTutorialGuiInput()
        {
            selected_object.position = objPos;
            selected_object.rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(objEuler));

            selected_object.scale = objScale;

            world.camera.position = viewPos;
            world.camera.rotation = viewRot;

            world.resolution = resolution;
        }

        void DrawGui()
        {
            // Creates the window
            ImGui.Begin("Side Menu", windowFlags);

            // Everything until the font is popped will use the small font
            ImGui.PushFont(small_font);

            // Creates a tab bar where the user can select different tabs
            if (ImGui.BeginTabBar("Main"))
            {
                if (ImGui.BeginTabItem("Object"))
                {
                    ImGui.Text(selected_object.name);

                    ImGui.Separator();

                    ImGui.Text("Position");
                    ImGui.DragFloat("X", ref objPos.X, uiDragSpeed);
                    ImGui.DragFloat("Y", ref objPos.Y, uiDragSpeed);
                    ImGui.DragFloat("Z", ref objPos.Z, uiDragSpeed);

                    ImGui.Text("Rotation");
                    ImGui.DragFloat("Pitch", ref objEuler.X, uiDragSpeed);
                    ImGui.DragFloat("Yaw", ref objEuler.Y, uiDragSpeed);
                    ImGui.DragFloat("Roll", ref objEuler.Z, uiDragSpeed);

                    objOldScale = objScale;

                    ImGui.Text("Scale");
                    ImGui.DragFloat("X##Scale", ref objScale.X, uiDragSpeed, 0, float.MaxValue);
                    ImGui.DragFloat("Y##Scale", ref objScale.Y, uiDragSpeed, 0, float.MaxValue);
                    ImGui.DragFloat("Z##Scale", ref objScale.Z, uiDragSpeed, 0, float.MaxValue);

                    ImGui.Checkbox("Lock Scale Ratio", ref objLockedScale);

                    if (ImGui.Button("Edit Material"))
                    {
                        material_open = "object";
                    }

                    if (material_open == "object")
                    {
                        bool is_open = true;
                        selected_object.material.MaterialGui(ref is_open, small_font, uiDragSpeed);
                        if (!is_open)
                        {
                            material_open = "";
                        }
                    }

                    if (ImGui.Button("Focus Object"))
                    {
                        FocusOnObject();
                    }

                    if (ImGui.Button("Duplicate Object"))
                    {
                        world.AddObject(selected_object.Clone());

                        selected_object = world.objects[world.objects.Length - 1];

                        ReassignGui();
                    }

                    if (ImGui.Button("Delete Object") && world.objects.Length > 1)
                    {
                        int i = Array.IndexOf(world.objects, selected_object);

                        if (i + 1 == world.objects.Length)
                        {
                            i--;
                        }

                        world.RemoveObject(selected_object);

                        selected_object = world.objects[i];

                        ReassignGui();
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

                    ImGui.Text("Field of View");
                    ImGui.DragFloat("FOV", ref camFOV, uiDragSpeed * 2, 0.06f, 179.94f);

                    if (ImGui.Button("Camera to view"))
                    {
                        camPos = viewPos;
                        camEuler = Helper.RadiansToDegrees(viewRot.ToEulerAngles());
                    }
                    if (ImGui.Button("View to camera"))
                    {
                        viewPos = world.camera.position;
                        viewRot = world.camera.rotation;
                    }

                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem("World"))
                {
                    ImGui.Text("Background Material");

                    if (ImGui.Button("Edit Material"))
                    {
                        material_open = "world";
                    }

                    if (material_open == "world")
                    {
                        bool is_open = true;
                        world.bgMaterial.MaterialGui(ref is_open, small_font, uiDragSpeed);
                        if (!is_open)
                        {
                            material_open = "";
                        }
                    }

                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem("Render"))
                {
                    ImGui.Text("Resolution");
                    ImGui.DragInt("X", ref resolution.X, uiDragSpeed, 1, int.MaxValue);
                    ImGui.DragInt("Y", ref resolution.Y, uiDragSpeed, 1, int.MaxValue);

                    ImGui.DragInt("Samples", ref samples, uiDragSpeed, 1, int.MaxValue);
                    ImGui.DragInt("Bounces", ref bounces, uiDragSpeed, 1, int.MaxValue);
                }
                ImGui.EndTabBar();
            }

            ImGui.Separator();

            if (ImGui.Button("Return to Main Menu"))
            {
                if (CheckBeforeExit())
                {
                    // Close the mode
                    Dispose();

                    // Move to the menu
                    window.ToMainMenu();

                    return;
                }
            }

            if (ImGui.Button("Save to file"))
            {
                file_browser_open = true;
            }

            if (file_browser_open)
            {
                ImGui.Begin("Save Project", windowFlags | ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize);

                ImGui.SetWindowSize(new System.Numerics.Vector2(420, 510));

                FileBrowser browser = FileBrowser.GetFilePicker(this, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "save", ".srr");

                if (browser.Draw())
                {
                    if (browser.result)
                    {
                        SaveProject(browser.SelectedFile);

                        FileBrowser.RemoveFilePicker(browser);

                        if (close_after)
                        {
                            // Close the mode
                            Dispose();

                            if (closing_program)
                            {
                                // Close Program
                                window.Close();
                            }
                            else
                            {
                                // Move to the main menu
                                window.ToMainMenu();
                            }

                            return;
                        }
                    }

                    file_browser_open = false;

                    window.close_once = false;
                }

                ImGui.End();
            }

            if (ImGui.Button("Load object from file"))
            {
                obj_browser_open = true;
            }

            if (obj_browser_open)
            {
                ImGui.Begin("Load Object", ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize);

                ImGui.SetWindowSize(new System.Numerics.Vector2(420, 510));

                FileBrowser browser = FileBrowser.GetFilePicker(this, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "open", ".obj");

                if (browser.Draw())
                {
                    if (browser.result)
                    {
                        LoadObject(browser.SelectedFile);

                        FileBrowser.RemoveFilePicker(browser);

                        obj_browser_open = false;

                        return;
                    }

                    obj_browser_open = false;
                }

                ImGui.End();
            }

            if (ImGui.Button("Add Default Object"))
            {
                add_object_open = !add_object_open;
            }

            if (add_object_open)
            {
                ImGui.Begin("Add Default Object", ref add_object_open, ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoCollapse);

                ImGui.SetWindowSize(new System.Numerics.Vector2(250, 320));

                ImGui.Text("Add Object");

                ImGui.Separator();

                foreach (KeyValuePair<string, Func<Models.Object>> entry in Models.Object.DefaultObjects)
                {
                    if (ImGui.Button(entry.Key))
                    {
                        // Runs creation function
                        Models.Object obj = entry.Value();

                        // Adds to world
                        world.AddObject(obj);

                        selected_object = world.objects[world.objects.Length - 1];

                        ReassignGui();

                        add_object_open = false;
                    }
                }

                ImGui.End();
            }

            // Sets the position to start drawing
            ImGui.SetCursorPosY(ImGui.GetWindowSize().Y - (50 + ImGui.GetStyle().ItemSpacing.Y * 2));

            // Everything until the font is popped will use the big font
            ImGui.PushFont(big_font);

            if (ImGui.Button("RENDER", new System.Numerics.Vector2(ImGui.GetWindowSize().X - ImGui.GetStyle().ItemSpacing.X * 2, 50)))
            {
                // Close the mode
                Dispose();

                // Move to the render mode
                window.ToRender(world);

                return;
            }

            ImGui.PopFont();

            ImGui.PopFont();

            ImGui.End();

            ImGui.Begin("Outliner", windowFlags | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove);

            ImGui.SetWindowPos(new System.Numerics.Vector2(window_size.X - 200, 0));
            ImGui.SetWindowSize(new System.Numerics.Vector2(200, 300));

            ImGui.Text("Outliner");

            ImGui.Separator();

            for (int i = 0; i < world.objects.Length; i++)
            {
                ImGui.PushItemWidth((200 - 2 * ImGui.GetStyle().ItemSpacing.X) / 2);

                System.Numerics.Vector2 pos = ImGui.GetCursorPos();

                string temp = world.objects[i].name;
                ImGui.InputText("##InputText" + i, ref temp, 200);
                world.objects[i].name = temp;

                ImGui.SameLine();
                ImGui.SetCursorPosX(pos.X + (200 - 2 * ImGui.GetStyle().ItemSpacing.X) / 2);

                if (world.objects[i] == selected_object)
                {
                    ImGui.PushStyleColor(ImGuiCol.Button, new System.Numerics.Vector4(0.3f, 0.3f, 0.3f, 1.0f));
                    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new System.Numerics.Vector4(0.3f, 0.3f, 0.3f, 1.0f));
                    ImGui.PushStyleColor(ImGuiCol.ButtonActive, new System.Numerics.Vector4(0.3f, 0.3f, 0.3f, 1.0f));
                }

                float height = ImGui.CalcTextSize("Outliner").Y + 2 * ImGui.GetStyle().FramePadding.Y;

                if (ImGui.Button("##Button" + i, new System.Numerics.Vector2((200 - 2 * ImGui.GetStyle().ItemSpacing.X) / 2, height)))
                {
                    selected_object = world.objects[i];
                    ReassignGui();
                }

                if (world.objects[i] == selected_object)
                {
                    ImGui.PopStyleColor();
                    ImGui.PopStyleColor();
                    ImGui.PopStyleColor();
                }

                ImGui.PopItemWidth();
            }

            ImGui.End();

            // Draws the close without saving window if necessary
            if (window.close_confirm_open)
            {
                close_after = window.CloseConfirm(GuiController, "You have made changes since your last save,\nare you sure you want to close without saving?",
                    () => { file_browser_open = true; },
                    () => {
                        // Close the mode
                        Dispose();

                        if (closing_program)
                        {
                            // Close Program
                            window.Close();
                        }
                        else
                        {
                            // Move to the main menu
                            window.ToMainMenu();
                        }

                        return;
                    }, small_font
                );
            }

            GuiController.Render();

            // Checks if OpenGL has any errors
            ImGuiController.CheckGLError("End of frame");
        }

        void DrawTutorialGui()
        {
            // Creates the window
            ImGui.Begin("Side Menu", windowFlags);

            // Everything until the font is popped will use the small font
            ImGui.PushFont(small_font);

            // Creates a tab bar where the user can select different tabs
            if (ImGui.BeginTabBar("Main"))
            {
                if (ImGui.BeginTabItem("Object"))
                {
                    ImGui.Text(selected_object.name);

                    ImGui.Separator();

                    ImGui.Text("Position");

                    ImGui.Text("X-Axis");
                    CreateIncrementors(0, ref objPos.X, 0.01f);

                    ImGui.Text("Y-Axis");
                    CreateIncrementors(1, ref objPos.Y, 0.01f);

                    ImGui.Text("Z-Axis");
                    CreateIncrementors(2, ref objPos.Z, 0.01f);

                    ImGui.Text("Rotation");

                    ImGui.Text("X-Axis");
                    CreateIncrementors(3, ref objEuler.X, 0.1f);

                    ImGui.Text("Y-Axis");
                    CreateIncrementors(4, ref objEuler.Y, 0.1f);

                    ImGui.Text("Z-Axis");
                    CreateIncrementors(5, ref objEuler.Z, 0.1f);

                    ImGui.Text("Scale");

                    ImGui.Text("Size");
                    CreateIncrementors(6, ref objScale.X, 0.002f);

                    if (objScale.X < 0)
                    {
                        objScale.X = 0;
                    }

                    objScale.Y = objScale.X;
                    objScale.Z = objScale.X;

                    if (ImGui.Button("Edit Colour"))
                    {
                        material_open = "object";
                    }

                    if (material_open == "object")
                    {
                        bool is_open = true;
                        selected_object.material.MaterialTutorialGui(ref is_open, small_font, uiDragSpeed);
                        if (!is_open)
                        {
                            material_open = "";
                        }
                    }

                    if (ImGui.Button("Focus Object"))
                    {
                        FocusOnObject();
                    }

                    if (ImGui.Button("Delete Object") && world.objects.Length > 1)
                    {
                        world.RemoveObject(selected_object);

                        selected_object = world.objects[world.objects.Length - 1];

                        ReassignGui();
                    }

                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem("Render"))
                {
                    ImGui.Text("Resolution");
                    ImGui.DragInt("X", ref resolution.X, uiDragSpeed, 1, int.MaxValue);
                    ImGui.DragInt("Y", ref resolution.Y, uiDragSpeed, 1, int.MaxValue);
                }
                ImGui.EndTabBar();
            }

            ImGui.Separator();

            if (ImGui.Button("Return to Main Menu"))
            {
                if (CheckBeforeExit())
                {
                    // Close the mode
                    Dispose();

                    // Move to the menu
                    window.ToMainMenu();

                    return;
                }
            }

            if (ImGui.Button("Save to file"))
            {
                file_browser_open = true;
            }

            if (file_browser_open)
            {
                ImGui.Begin("Save Project", windowFlags | ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize);

                ImGui.SetWindowSize(new System.Numerics.Vector2(420, 510));

                FileBrowser browser = FileBrowser.GetFilePicker(this, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "save", ".srr");

                if (browser.Draw())
                {
                    if (browser.result)
                    {
                        SaveProject(browser.SelectedFile);

                        FileBrowser.RemoveFilePicker(browser);

                        if (close_after)
                        {
                            // Close the mode
                            Dispose();

                            if (closing_program)
                            {
                                // Close Program
                                window.Close();
                            }
                            else
                            {
                                // Move to the main menu
                                window.ToMainMenu();
                            }

                            return;
                        }
                    }

                    file_browser_open = false;

                    window.close_once = false;
                }

                ImGui.End();
            }

            if (ImGui.Button("Add Object"))
            {
                add_object_open = !add_object_open;
            }

            if (add_object_open)
            {
                ImGui.Begin("Add Object", ref add_object_open, ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoCollapse);

                ImGui.SetWindowSize(new System.Numerics.Vector2(250, 320));

                ImGui.Text("Add Object");

                ImGui.Separator();

                foreach (KeyValuePair<string, Func<Models.Object>> entry in Models.Object.DefaultObjects)
                {
                    if (ImGui.Button(entry.Key))
                    {
                        // Runs creation function
                        Models.Object obj = entry.Value();

                        // Adds to world
                        world.AddObject(obj);

                        add_object_open = false;
                    }
                }

                ImGui.End();
            }

            // Sets the position to start drawing
            ImGui.SetCursorPosY(ImGui.GetWindowSize().Y - (50 + ImGui.GetStyle().ItemSpacing.Y * 2));

            // Everything until the font is popped will use the big font
            ImGui.PushFont(big_font);

            if (ImGui.Button("RENDER", new System.Numerics.Vector2(ImGui.GetWindowSize().X - ImGui.GetStyle().ItemSpacing.X * 2, 50)))
            {
                // Close the mode
                Dispose();

                // Move to the render mode
                window.ToRender(world);

                return;
            }

            ImGui.PopFont();

            ImGui.PopFont();

            ImGui.End();

            ImGui.Begin("Outliner", windowFlags | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove);

            ImGui.SetWindowPos(new System.Numerics.Vector2(window_size.X - 200, 0));
            ImGui.SetWindowSize(new System.Numerics.Vector2(200, 300));

            ImGui.Text("Outliner");

            ImGui.Separator();

            for (int i = 0; i < world.objects.Length; i++)
            {
                ImGui.PushItemWidth((200 - 2 * ImGui.GetStyle().ItemSpacing.X) / 2);

                System.Numerics.Vector2 pos = ImGui.GetCursorPos();

                string temp = world.objects[i].name;
                ImGui.InputText("##InputText" + i, ref temp, 200);
                world.objects[i].name = temp;

                ImGui.SameLine();
                ImGui.SetCursorPosX(pos.X + (200 - 2 * ImGui.GetStyle().ItemSpacing.X) / 2);

                if (world.objects[i] == selected_object)
                {
                    ImGui.PushStyleColor(ImGuiCol.Button, new System.Numerics.Vector4(0.3f, 0.3f, 0.3f, 1.0f));
                    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new System.Numerics.Vector4(0.3f, 0.3f, 0.3f, 1.0f));
                    ImGui.PushStyleColor(ImGuiCol.ButtonActive, new System.Numerics.Vector4(0.3f, 0.3f, 0.3f, 1.0f));
                }

                float height = ImGui.CalcTextSize("Outliner").Y + 2 * ImGui.GetStyle().FramePadding.Y;

                if (ImGui.Button("##Button" + i, new System.Numerics.Vector2((200 - 2 * ImGui.GetStyle().ItemSpacing.X) / 2, height)))
                {
                    selected_object = world.objects[i];
                    ReassignGui();
                }

                if (world.objects[i] == selected_object)
                {
                    ImGui.PopStyleColor();
                    ImGui.PopStyleColor();
                    ImGui.PopStyleColor();
                }

                ImGui.PopItemWidth();
            }

            ImGui.End();

            // Draws the close without saving window if necessary
            if (window.close_confirm_open)
            {
                close_after = window.CloseConfirm(GuiController, "You have made changes since your last save,\nare you sure you want to close without saving?",
                    () => { file_browser_open = true; },
                    () => {
                        // Close the mode
                        Dispose();

                        if (closing_program)
                        {
                            // Close Program
                            window.Close();
                        }
                        else
                        {
                            // Move to the main menu
                            window.ToMainMenu();
                        }

                        return;
                    }, small_font
                );
            }

            GuiController.Render();

            // Checks if OpenGL has any errors
            ImGuiController.CheckGLError("End of frame");
        }

        void CreateIncrementors(int i, ref float value, float change_factor)
        {
            ImGui.SameLine();
            ImGui.Button("+##" + i);
            if (ImGui.IsItemActive())
            {
                value += change_factor;
            }
            ImGui.SameLine();
            ImGui.Button("-##" + i);
            if (ImGui.IsItemActive())
            {
                value -= change_factor;
            }
        }

        void LoadObject(string path)
        {
            using (StreamReader file = new StreamReader(path))
            {
                string text = file.ReadToEnd();

                // Load from OBJ file format
                Models.Object obj = Models.Object.FromOBJ(text);

                // Add to world
                world.AddObject(obj);

                selected_object = world.objects[world.objects.Length - 1];

                ReassignGui();
            }
        }

        public Ray MouseRayCast(Vector2 click_pos)
        {
            Vector3 pixel_vector = Ray.CalculatePixelVector(window_size, camFOV, click_pos);

            Vector3 direction = (pixel_vector * Matrix3.CreateFromQuaternion(viewRot)).Normalized();

            Ray ray = new Ray(viewPos, direction);

            ray.Cast(world.objects, Triangle.Dummy());

            return ray;
        }

        void ReassignGui()
        {
            // Sets Gui inputs for Object to the data for the newly selected object
            objPos = selected_object.position;
            objEuler = Helper.RadiansToDegrees(selected_object.rotation.ToEulerAngles());
            objScale = selected_object.scale;

            objOldScale = objScale;
        }

        void FocusOnObject()
        {
            // If the user presses the button, the camera will change to orbit around the selected object
            orbitFocus = selected_object.position;

            viewPos = orbitFocus + orbitDistance * Helper.RemoveHomogeneity(new Vector4(0, 0, 1, 1) * Matrix4.CreateFromQuaternion(viewRot)).Normalized();
        }

        void SaveProject(string path)
        {
            using (StreamWriter file = new StreamWriter(path))
            {
                string text = world.ToSave();

                file.Write(text);

                latest_save_file = text;
            }
        }

        public bool CheckBeforeExit()
        {
            string current_save = world.ToSave();

            if (current_save != latest_save_file)
            {
                window.close_confirm_open = true;

                return false;
            }

            return true;
        }

        public override void Dispose()
        {
            // The gui must be deleted before the Preview is closed
            GuiController.Dispose();

            // The shader must be deleted before the Preview is closed
            shader.Dispose();
        }
    }
}