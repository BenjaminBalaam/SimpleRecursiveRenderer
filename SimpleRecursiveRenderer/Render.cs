using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using SimpleRecursiveRenderer.Models;
using ImGuiNET;
using System.Drawing;
using System.ComponentModel;
using System.Text.Json.Serialization.Metadata;
using System.Reflection;
using System.Xml.Schema;

namespace SimpleRecursiveRenderer
{
    public class Render : WindowMode
    {
        // Main Objects
        World world;
        ImGuiController GuiController;
        RenderShader shader;
        Texture texture;
        Random random;

        // OpenGL Buffers and Arrays
        int VertexBufferObject;
        int VertexArrayObject;
        int FaceBufferObject;

        // Vertices and triangles for the one quad we draw
        float[] vertices;
        uint[] faces;

        // ImGui Flags
        ImGuiWindowFlags windowFlags;

        // Fonts
        ImFontPtr small_font;
        ImFontPtr big_font;

        // Pixels
        Color4[,] pixels;
        Vector3[,] pixels_internal;
        Color4[,] pixels_to_file;
        int next_pixel_index;
        int[] pixels_left;

        // Samples
        int current_sample;

        // General global data
        bool threads_close;
        bool mouse_can_scroll;
        bool file_browser_open;
        bool close_after;
        bool closing_program;
        bool saved;
        public bool rendering_paused;
        object render_lock;

        public Render(World world)
        {
            this.world = world;
            pixels = new Color4[world.resolution.Y, world.resolution.X];
            pixels_internal = new Vector3[world.resolution.Y, world.resolution.X];
            pixels_to_file = new Color4[world.resolution.Y, world.resolution.X];
        }

        public override void OnLoad()
        {
            // Define the vertices and faces of the quad
            vertices = new float[]
            {
                 1.0f,  1.0f, 0.0f, 1.0f, 1.0f,
                 1.0f, -1.0f, 0.0f, 1.0f, 0.0f,
                -1.0f,  1.0f, 0.0f, 0.0f, 1.0f,
                -1.0f, -1.0f, 0.0f, 0.0f, 0.0f
            };

            faces = new uint[]
            {
                0, 1, 2,
                1, 2, 3
            };

            // Creates the shader object
            shader = new RenderShader("render_shader.vert", "render_shader.frag");

            // Creates the random number generator
            random = new Random();

            // <OpenGL Initialisation>
            GL.ClearColor(Color4.Black);
            
            // Creates the vertex buffer and array
            VertexBufferObject = GL.GenBuffer();
            VertexArrayObject = GL.GenVertexArray();

            // Binds the vertex buffer and array
            GL.BindVertexArray(VertexArrayObject);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, VertexBufferObject);

            // Copies the vertices into the buffer
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

            // <Sets the pointers to the positions and texture coordinates within the vertex array>
            // Position of the vertex
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            // Texture coordinate of the vertex
            GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);
            // </>

            // Creates the face buffer
            FaceBufferObject = GL.GenBuffer();

            // Binds the face buffer
            GL.BindBuffer(BufferTarget.ArrayBuffer, FaceBufferObject);

            // Copies the faces into the buffer
            GL.BufferData(BufferTarget.ElementArrayBuffer, faces.Length * sizeof(uint), faces, BufferUsageHint.StaticDraw);

            // Sets OpenGL flags and settings
            GL.Disable(EnableCap.DepthTest);
            // </>

            // <ImGui Initialisation>
            GuiController = new ImGuiController(window_size.X, window_size.Y);

            ImGuiIOPtr io = ImGui.GetIO();

            // Sets ImGui flags and settings
            io.ConfigFlags = ImGuiConfigFlags.NavEnableKeyboard;

            windowFlags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoSavedSettings;
            ImGui.GetStyle().WindowRounding = 5.0f;

            ImGui.Begin("Render Menu");
            ImGui.SetWindowPos(System.Numerics.Vector2.Zero);
            ImGui.SetWindowSize(new System.Numerics.Vector2(200, 250));
            ImGui.End();
            ImGui.Begin("Save Image");
            ImGui.SetWindowPos(new System.Numerics.Vector2(200, 0));
            ImGui.End();

            // <Fonts>
            small_font = io.Fonts.AddFontFromFileTTF(@"ProggyVector.ttf", 15);
            big_font = io.Fonts.AddFontFromFileTTF(@"ProggyVector.ttf", 30);

            // Reloads font textures for new fonts
            GuiController.CreateDeviceResources();
            // </>

            // </>

            // Load texture from pixel array
            texture = Texture.LoadFromPixelArray();

            // Pixels
            next_pixel_index = 0;
            pixels_left = new int[world.samples];
            Array.Fill(pixels_left, world.resolution.X * world.resolution.Y);

            // Samples
            current_sample = 0;

            // General global data
            mouse_can_scroll = false;
            file_browser_open = false;
            closing_program = false;
            rendering_paused = false;
            render_lock = new object();

            // Create and start rendering thread
            threads_close = false;

            Thread[] threads = new Thread[Environment.ProcessorCount];
            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(RenderingWorker);

                threads[i].Start();
            }
        }

        public override void OnUpdateFrame(FrameEventArgs e, MouseState mouseState, KeyboardState keyboardState)
        {
            ProcessKeyboardInput(keyboardState);

            // Updates the ImGui IO state
            GuiController.Update(window, (float)e.Time);
        }

        public override void OnRenderFrame(FrameEventArgs e)
        {
            GL.ClearColor(Color4.Black);

            // Clears the colour buffers
            GL.Clear(ClearBufferMask.ColorBufferBit);

            // Reloads texture
            texture.Use(TextureUnit.Texture0, pixels);

            // Runs the shader
            shader.Use();

            // Rebinds the vertex buffer
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            // Draws the rendered image into the screen buffer
            GL.DrawElements(PrimitiveType.Triangles, faces.Length, DrawElementsType.UnsignedInt, 0);

            if (window.IsFocused)
            {
                DrawGui();
            }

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
            if (!CheckBeforeExit())
            {
                e.Cancel = true;

                closing_program = true;
            }
            else
            {
                e.Cancel = true;

                // Close the mode
                Dispose();

                // Move to preview with closing
                window.ToPreview(world, true);
            }
        }

        void ProcessKeyboardInput(KeyboardState keyboardState)
        {
            if (!file_browser_open && keyboardState.IsKeyDown(Keys.S) && (keyboardState.IsKeyDown(Keys.LeftControl) || keyboardState.IsKeyDown(Keys.RightControl)))
            {
                file_browser_open = true;
            }

            if (keyboardState.IsKeyPressed(Keys.Escape))
            {
                if (window.close_confirm_open)
                {
                    window.close_confirm_open = false;

                    window.close_once = false;

                    rendering_paused = false;
                }
                else if (file_browser_open)
                {
                    file_browser_open = false;
                }
                else
                {
                    if (CheckBeforeExit())
                    {
                        // Close the mode
                        Dispose();

                        // Move to preview
                        window.ToPreview(world);

                        return;
                    }
                }
            }
        }

        void DrawGui()
        {
            // Creates the window
            ImGui.Begin("Render Menu", windowFlags);

            // Everything until the font is popped will use the small font
            ImGui.PushFont(small_font);

            // Everything until the font is popped will use the big font
            ImGui.PushFont(big_font);

            ImGui.Text("RENDER");

            ImGui.PopFont();

            ImGui.Text("Samples: " + current_sample + "/" + world.samples);

            if (ImGui.Button("Save to file", new System.Numerics.Vector2(ImGui.GetWindowSize().X - ImGui.GetStyle().ItemSpacing.X * 2, 50)))
            {
                file_browser_open = true;

                rendering_paused = true;
            }

            if (file_browser_open)
            {
                ImGui.Begin("Save Image", windowFlags | ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize);

                ImGui.SetWindowSize(new System.Numerics.Vector2(420, 531));

                FileBrowser browser = FileBrowser.GetFilePicker(this, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "save_image", ".png|.jpg|.bmp");

                if (browser.Draw())
                {
                    if (browser.result)
                    {
                        SaveImage(browser.SelectedFile);

                        FileBrowser.RemoveFilePicker(browser);

                        if (close_after)
                        {
                            // Close the mode
                            Dispose();

                            if (closing_program)
                            {
                                // Move to preview with closing
                                window.ToPreview(world, true);
                            }
                            else
                            {
                                // Move to preview
                                window.ToPreview(world);
                            }

                            return;
                        }
                    }

                    file_browser_open = false;

                    rendering_paused = false;

                    window.close_once = false;
                }

                ImGui.End();
            }

            if (ImGui.Button("Return to editor", new System.Numerics.Vector2(ImGui.GetWindowSize().X - ImGui.GetStyle().ItemSpacing.X * 2, 50)))
            {
                if (CheckBeforeExit())
                {
                    // Close the mode
                    Dispose();

                    // Move to preview
                    window.ToPreview(world);

                    return;
                }
            }

            string text;
            if (!rendering_paused)
            {
                text = "Pause rendering";
            }
            else
            {
                text = "Unpause rendering";
            }

            if (ImGui.Button(text, new System.Numerics.Vector2(ImGui.GetWindowSize().X - ImGui.GetStyle().ItemSpacing.X * 2, 50)))
            {
                rendering_paused = !rendering_paused;
            }

            ImGui.PopFont();

            if (window.close_confirm_open)
            {
                close_after = window.CloseConfirm(GuiController, "You have rendered an image but not saved it,\nare you sure you want to discard it without saving?",
                    () => { file_browser_open = true; },
                    () => {
                        // Close the mode
                        Dispose();

                        if (closing_program)
                        {
                            // Move to preview with closing
                            window.ToPreview(world, true);
                        }
                        else
                        {
                            // Move to preview
                            window.ToPreview(world);
                        }

                        return;
                    }, small_font
                );
            }

            ImGui.End();

            GuiController.Render();

            // Checks if OpenGL has any errors
            ImGuiController.CheckGLError("End of frame");
        }
        void RenderingWorker()
        {
            while (!threads_close)
            {
                if (rendering_paused)
                {
                    continue;
                }

                int x;
                int y;
                Ray ray;

                lock (render_lock)
                {
                    x = next_pixel_index % world.resolution.X;
                    y = next_pixel_index / world.resolution.X;

                    next_pixel_index = (next_pixel_index + 1) % (world.resolution.X * world.resolution.Y);

                    if (current_sample == 0)
                    {
                        pixels_internal[(pixels.GetLength(0) - 1) - y, x] = Vector3.Zero;
                    }

                    pixels[(pixels.GetLength(0) - 1) - y, x] = Color4.White;

                    Vector3 pixel_vector = Ray.CalculatePixelVector(world.resolution, world.camera.FOV, new Vector2(x, y));

                    Vector3 direction = (pixel_vector * Matrix3.CreateFromQuaternion(world.camera.rotation)).Normalized();

                    ray = new Ray(world.camera.position, direction);
                }

                Vector3 new_colour = Trace(ray);

                lock (render_lock)
                {
                    pixels_internal[(pixels.GetLength(0) - 1) - y, x] += new_colour;

                    pixels[(pixels.GetLength(0) - 1) - y, x] = Helper.VectorToColour(pixels_internal[(pixels.GetLength(0) - 1) - y, x] / (current_sample + 1));

                    // pixels[(pixels.GetLength(0) - 1) - y, x] = BlurKernel(1, pixels_internal, x, y);

                    if (!threads_close)
                    {
                        pixels_left[current_sample]--;
                    }
                    else
                    {
                        continue;
                    }

                    if (pixels_left[current_sample] <= 0)
                    {
                        current_sample++;   

                        if (current_sample >= world.samples)
                        {
                            threads_close = true;
                        }

                        pixels_to_file = pixels;
                    }
                }
            }
        }

        Vector3 Trace(Ray ray)
        {
            Vector3 total_light = Vector3.Zero;
            Vector3 ray_colour = Vector3.One;

            for (int i = 0; i < world.bounces; i++)
            {
                Triangle excluding_face;
                if (ray.hit)
                {
                    excluding_face = ray.hit_face;
                }
                else
                {
                    excluding_face = Triangle.Dummy();
                }

                ray.Cast(world.objects, excluding_face);

                if (ray.hit)
                {
                    Material material = ray.hit_obj.material;

                    bool is_specular = material.specular_p >= random.NextDouble();

                    ray.position = ray.hit_position;

                    ray.direction *= -1;

                    int specular_multiplier = 1;

                    if (Vector3.Dot(ray.hit_normal, ray.direction) < 0)
                    {
                        ray.hit_normal *= -1;
                    }

                    // Difuse and specular are essentially how shiny the object is
                    Vector3 diffuse_direction = (ray.hit_normal + RandomDirection()).Normalized();
                    Vector3 specular_direction = -(ray.direction - 2 * Vector3.Dot(ray.direction, ray.hit_normal) * ray.hit_normal).Normalized();

                    // Mixes the diffuse and specular based on the smoothness
                    ray.direction = Vector3.Lerp(diffuse_direction, specular_direction, material.smoothness * (is_specular ? 1 : 0));

                    Vector3 light = Helper.ColourToVector(material.light_colour) * material.light_strength;
                    total_light += light * ray_colour;

                    ray_colour *= Vector3.Lerp(Helper.ColourToVector(material.colour), Helper.ColourToVector(material.specular_colour), is_specular ? 1 : 0);

                    float max = MathHelper.Max(ray_colour.X, MathHelper.Max(ray_colour.Y, ray_colour.Z));

                    if (random.NextDouble() >= max)
                    {
                        break;
                    }

                    ray_colour *= 1 / max;
                }
                else
                {
                    if (i == 0)
                    {
                        total_light = Helper.ColourToVector(world.bgMaterial.colour);
                    }
                    else
                    {
                        Vector3 light = Helper.ColourToVector(world.bgMaterial.light_colour) * world.bgMaterial.light_strength;
                        total_light += light * ray_colour;
                    }

                    break;
                }
            }
            return total_light;
        }

        void SaveImage(string path)
        {
            Bitmap bmp = new Bitmap(world.resolution.X, world.resolution.Y);

            for (int y = 0; y < world.resolution.Y; y++)
            {
                for (int x = 0; x < world.resolution.X; x++)
                {
                    int r = (int)MathHelper.Round(pixels_to_file[y, x].R * 255);
                    int g = (int)MathHelper.Round(pixels_to_file[y, x].G * 255);
                    int b = (int)MathHelper.Round(pixels_to_file[y, x].B * 255);
                    int a = (int)MathHelper.Round(pixels_to_file[y, x].A * 255);

                    bmp.SetPixel(x, world.resolution.Y - y - 1, Color.FromArgb(a, r, g, b));
                }
            }

            string extension = path.Substring(path.Length - 4, 4).ToLower();

            System.Drawing.Imaging.ImageFormat format;

            if (extension == ".png")
            {
                format = System.Drawing.Imaging.ImageFormat.Png;
            }
            else if (extension == ".jpg")
            {
                format = System.Drawing.Imaging.ImageFormat.Jpeg;
            }
            else if (extension == ".bmp")
            {
                format = System.Drawing.Imaging.ImageFormat.Bmp;
            }
            else
            {
                format = System.Drawing.Imaging.ImageFormat.Png;
            }

            bmp.Save(path, format);

            saved = true;
        }

        bool CheckBeforeExit()
        {
            if (!saved)
            {
                window.close_confirm_open = true;

                rendering_paused = true;

                return false;
            }

            return true;
        }

        float RandomHalf()
        {
            return (float)random.NextDouble() - 0.5f;
        }

        Vector3 RandomDirection()
        {
            float x = RandomNormalDistribution();
            float y = RandomNormalDistribution();
            float z = RandomNormalDistribution();

            return new Vector3(x, y, z).Normalized();
        }

        float RandomNormalDistribution()
        {
            float θ = 2 * float.Pi * (float)random.NextDouble();

            float rho = (float)MathHelper.Sqrt(-2 * MathHelper.Log(random.NextDouble()));

            return rho * (float)MathHelper.Cos(θ);
        }

        Color4 BlurKernel(int kernel_size, Vector3[,] pixels, int x, int y)
        {
            int count = 3;

            Vector3 total = 3 * pixels[(pixels.GetLength(0) - 1) - y, x] / (current_sample + 1);

            for (int i = -kernel_size; i < kernel_size + 1; i++)
            {
                for (int j = -kernel_size; j < kernel_size + 1; j++)
                {
                    if ((pixels.GetLength(0) - 1 < y + i) || (0 > y + i) || (pixels.GetLength(1) - 1 < x + j) || (0 > x + j))
                    {
                        continue;
                    }

                        count++;

                        total += pixels[(pixels.GetLength(0) - 1) - (y + i), (x + j)] / (current_sample + 1);
                }
            }

            return Helper.VectorToColour(total / count);
        }

        public override void Dispose()
        {
            threads_close = true;

            // The gui must be deleted before the Menu is closed
            GuiController.Dispose();

            // The shader must be deleted before the Preview is closed
            shader.Dispose();
        }
    }
}