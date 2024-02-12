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
        // Object which holds the world to be rendered
        public World world;

        // The object which displays the GUI on the screen
        ImGuiController GuiController;

        float uiDragSpeed = 0.03f;
        
        // Flags and settings to be used when creating the GUI window
        ImGuiWindowFlags windowFlags;

        // Objects which hold references to where the vertices are stored
        int VertexBufferObject;
        int VertexArrayObject;

        // Similar but holds for the faces
        int ElementBufferObject;

        // Holds the raw vertex and face data to be given to the shader
        float[] vertices;
        uint[] indices;

        Shader shader;

        // Defining variables which the GUI edits
        Vector3 objPos = Vector3.Zero;
        Vector3 objEuler = Vector3.Zero;

        Vector3 camPos = Vector3.Zero;
        Vector3 camEuler = Vector3.Zero;

        public Window(int width, int height, string title, World world) : base(GameWindowSettings.Default, new NativeWindowSettings() { Size = (width, height), Title = title })
        {
            this.world = world;
        }

        // Runs on window creation
        protected override void OnLoad()
        {
            base.OnLoad();

            // Takes the current scene and extracts the raw vertex and face data to give to the shader
            ProccessWorld();

            // Sets the colour to black
            GL.ClearColor(world.bgColour);

            // Creates the shader
            shader = new Shader("shader.vert", "shader.frag");

            // Creates the two objects to hold the vertices
            VertexBufferObject = GL.GenBuffer();

            VertexArrayObject = GL.GenVertexArray();

            // Sets the two objects to be in their respective formats
            GL.BindVertexArray(VertexArrayObject);
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            // Puts the vertex data into the buffer
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.DynamicDraw);

            // ### Tells the shader where each piece of data about each vertex is stored

            // Position
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 23 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            // Colour
            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            // Transform matrix
            GL.VertexAttribPointer(2, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 7 * sizeof(float));
            GL.EnableVertexAttribArray(2);
            GL.VertexAttribPointer(3, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 11 * sizeof(float));
            GL.EnableVertexAttribArray(3);
            GL.VertexAttribPointer(4, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 15 * sizeof(float));
            GL.EnableVertexAttribArray(4);
            GL.VertexAttribPointer(5, 4, VertexAttribPointerType.Float, false, 23 * sizeof(float), 19 * sizeof(float));
            GL.EnableVertexAttribArray(5);

            // Creates and sets the format of the face buffer
            ElementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);

            // Puts the face data into the buffer
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.DynamicDraw);

            // Enables the system which calculates the depth of a triangle so
            // further away ones are not drawn infront
            GL.Enable(EnableCap.DepthTest);

            // Creates the new GUI controller
            GuiController = new ImGuiController(ClientSize.X, ClientSize.Y);

            // Sets the flags for drawing GUI windows
            windowFlags = ImGuiWindowFlags.NoTitleBar;

            // Defines the starting values for the controls in the GUI
            objPos = world.objects[0].position;
            objEuler = Helper.RadiansToDegrees(world.objects[0].rotation.ToEulerAngles());

            camPos = world.camera.position;
            camEuler = Helper.RadiansToDegrees(world.camera.rotation.ToEulerAngles());
        }

        // Runs every frame to process updates
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            // Takes the current scene and extracts the raw vertex and face data to give to the shader
            ProccessWorld();

            // Rebinds the object based on any updates to the vertices
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            // Puts the updated vertex data into the buffer
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.DynamicDraw);

            // Check to see if the window is focused
            if (!IsFocused)
            {
                return;
            }

            // Closes the window and program if the ESCAPE key is pressed
            KeyboardState input = KeyboardState;

            if (input.IsKeyDown(Keys.Escape))
            {
                Close();
            }
        }

        // Runs every frame to render the frame
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            // Clears the screen
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            // Updates the GUI Controller
            GuiController.Update(this, (float)e.Time);

            Matrix4 view = Matrix4.CreateTranslation(-world.camera.position) * Matrix4.CreateFromQuaternion(world.camera.rotation.Inverted());

            // Runs the shader
            shader.Use(ClientSize.X, ClientSize.Y, view);

            // Redraws all the triangles onto the screen
            GL.BindVertexArray(VertexArrayObject);
            GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0);
            
            // Creates the GUI window
            ImGui.Begin("Menu", windowFlags);

            // Create a tab bar at the top of the screen
            if (ImGui.BeginTabBar("Main"))
            {
                // Creates the object tab
                if (ImGui.BeginTabItem("Object"))
                {
                    // Allows the user to edit the object position and rotation
                    ImGui.Text("Position");
                    ImGui.DragFloat("X: ", ref objPos.X, uiDragSpeed);
                    ImGui.DragFloat("Y: ", ref objPos.Y, uiDragSpeed);
                    ImGui.DragFloat("Z: ", ref objPos.Z, uiDragSpeed);

                    ImGui.Text("Rotation");
                    ImGui.DragFloat("Pitch: ", ref objEuler.X, uiDragSpeed);
                    ImGui.DragFloat("Yaw: ", ref objEuler.Y, uiDragSpeed);
                    ImGui.DragFloat("Roll: ", ref objEuler.Z, uiDragSpeed);

                    // Updates the world to have the new position and rotation for the object
                    world.objects[0].position = objPos;
                    world.objects[0].rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(objEuler));

                    ImGui.EndTabItem();
                }
                // Creates the camera tab
                if (ImGui.BeginTabItem("Camera"))
                {
                    // Allows the user to edit the camera position and rotation
                    ImGui.Text("Position");
                    ImGui.DragFloat("X: ", ref camPos.X, uiDragSpeed);
                    ImGui.DragFloat("Y: ", ref camPos.Y, uiDragSpeed);
                    ImGui.DragFloat("Z: ", ref camPos.Z, uiDragSpeed);

                    ImGui.Text("Rotation");
                    ImGui.DragFloat("Pitch: ", ref camEuler.X, uiDragSpeed);
                    ImGui.DragFloat("Yaw: ", ref camEuler.Y, uiDragSpeed);
                    ImGui.DragFloat("Roll: ", ref camEuler.Z, uiDragSpeed);

                    // Updates the world to have the new position and rotation for the camera
                    world.camera.position = camPos;
                    world.camera.rotation = Quaternion.FromEulerAngles(Helper.DegreesToRadians(camEuler));

                    ImGui.EndTabItem();
                }
                // Creates the world tab
                if (ImGui.BeginTabItem("World"))
                {
                    ImGui.EndTabItem();
                }
                ImGui.EndTabBar();
            }

            ImGui.End();

            // Tells the GUI controller to draw the GUI to the screen
            GuiController.Render();
            ImGuiController.CheckGLError("End of frame");

            // Updates the screen
            SwapBuffers();
        }

        // Is called when the window is resized
        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            // Tells OpenGL the new window size
            GL.Viewport(0, 0, e.Width, e.Height);

            // Tells the GUI controller the new window size
            GuiController.WindowResized(ClientSize.X, ClientSize.Y);
        }

        // Is called when the window is closed
        protected override void OnUnload()
        {
            base.OnUnload();

            // Closes the shader
            shader.Dispose();
        }

        // Is called when a key is pressed
        protected override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            // Tells the GUI a key has been pressed
            ImGui.GetIO().AddInputCharacter((uint)e.Key);
        }

        // Takes the current scene and extracts the raw vertex and face data to give to the shader
        void ProccessWorld()
        {
            List<float> vert_list = new List<float>();
            List<uint> tris_list = new List<uint>();

            foreach (Models.Object obj in this.world.objects)
            {
                // Creates the transform matrix from the objects position and rotation
                Matrix4 transform = Matrix4.CreateFromQuaternion(obj.rotation) * Matrix4.CreateTranslation(obj.position);

                foreach (Vector3 vert in obj.mesh.vertices)
                {
                    // Adds all the vertex data to the list of vertex data
                    vert_list.AddRange(new[] { vert.X, vert.Y, vert.Z });
                    vert_list.AddRange(new[] { obj.colour.R, obj.colour.G, obj.colour.B, obj.colour.A });
                    vert_list.AddRange(Helper.Matrix4ToArray(transform));
                }

                foreach (Triangle tri in obj.mesh.triangles)
                {
                    // Adds the face dtaa to the list of face data
                    tris_list.AddRange(new[] { tri.v1, tri.v2, tri.v3 });
                }
            }

            // Puts the collected data into the arrays
            vertices = vert_list.ToArray();
            indices = tris_list.ToArray();
        }
    }
}