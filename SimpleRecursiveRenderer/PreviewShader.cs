using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using SimpleRecursiveRenderer.Models;

namespace SimpleRecursiveRenderer
{
    public class PreviewShader
    {
        int Handle;
        int Compute;

        public PreviewShader(string vertexPath, string fragmentPath, string computePath)
        {
            int VertexShader;
            int FragmentShader;
            int ComputeShader;

            // Read in shaders
            string VertexShaderSource = File.ReadAllText(vertexPath);
            string FragmentShaderSource = File.ReadAllText(fragmentPath);
            string ComputeShaderSource = File.ReadAllText(computePath);

            // Creates the shaders
            VertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(VertexShader, VertexShaderSource);

            FragmentShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(FragmentShader, FragmentShaderSource);

            ComputeShader = GL.CreateShader(ShaderType.ComputeShader);
            GL.ShaderSource(ComputeShader, ComputeShaderSource);

            // <Compiles the shaders>
            GL.CompileShader(VertexShader);

            // Outputs any errors
            GL.GetShader(VertexShader, ShaderParameter.CompileStatus, out int success1);
            if (success1 == 0)
            {
                string infoLog = GL.GetShaderInfoLog(VertexShader);
                Console.WriteLine(infoLog);
            }

            GL.CompileShader(FragmentShader);

            // Outputs any errors
            GL.GetShader(FragmentShader, ShaderParameter.CompileStatus, out int success2);
            if (success2 == 0)
            {
                string infoLog = GL.GetShaderInfoLog(FragmentShader);
                Console.WriteLine(infoLog);
            }

            GL.CompileShader(ComputeShader);

            // Outputs any errors
            GL.GetShader(ComputeShader, ShaderParameter.CompileStatus, out int success3);
            if (success3 == 0)
            {
                string infoLog = GL.GetShaderInfoLog(ComputeShader);
                Console.WriteLine(infoLog);
            }
            // </>

            // Creates the preview rendering program with the shaders
            Handle = GL.CreateProgram();

            GL.AttachShader(Handle, VertexShader);
            GL.AttachShader(Handle, FragmentShader);

            GL.LinkProgram(Handle);

            // Outputs any errors
            GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int success4);
            if (success4 == 0)
            {
                string infoLog = GL.GetProgramInfoLog(Handle);
                Console.WriteLine(infoLog);
            }

            // Creates the compute program
            Compute = GL.CreateProgram();

            GL.AttachShader(Compute, ComputeShader);

            GL.LinkProgram(Compute);

            // Outputs any errors
            GL.GetProgram(Compute, GetProgramParameterName.LinkStatus, out int success5);
            if (success5 == 0)
            {
                string infoLog = GL.GetProgramInfoLog(Compute);
                Console.WriteLine(infoLog);
            }

            // Closes the shaders
            GL.DetachShader(Handle, VertexShader);
            GL.DetachShader(Handle, FragmentShader);
            GL.DetachShader(Compute, ComputeShader);
            GL.DeleteShader(FragmentShader);
            GL.DeleteShader(VertexShader);
            GL.DeleteShader(ComputeShader);
        }

        public void Use(int width, int height, Matrix4 view, float FOV)
        {

            Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(FOV), (float)width / (float)height, 0.1f, 1000.0f);

            // Runs the preview rendering shader
            GL.UseProgram(Handle);

            // Gives the data to the shader
            SetMatrix4("view", view);
            SetMatrix4("projection", projection);
            
        }
        
        public void ExecuteCompute()
        {
            // Runs the compute shader
            GL.UseProgram(Compute);
        }

        // <Methods to give different types of data to the preview rendering shader>
        public void SetInt(string name, int data)
        {
            GL.UseProgram(Handle);
            GL.Uniform1(GL.GetUniformLocation(Handle, name), data);
        }

        public void SetFloat(string name, float data)
        {
            GL.UseProgram(Handle);
            GL.Uniform1(GL.GetUniformLocation(Handle, name), data);
        }

        public void SetMatrix4(string name, Matrix4 data)
        {
            GL.UseProgram(Handle);
            GL.UniformMatrix4(GL.GetUniformLocation(Handle, name), true, ref data);
        }

        public void SetVector3(string name, Vector3 data)
        {
            GL.UseProgram(Handle);
            GL.Uniform3(GL.GetUniformLocation(Handle, name), data);
        }
        // </>

        private bool disposedValue = false;

        // Calls the internal disposal method
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Deletes the program
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                GL.DeleteProgram(Handle);

                disposedValue = true;
            }
        }

        // Gives warning if shader not disposed
        ~PreviewShader()
        {
            if (disposedValue == false)
            {
                Console.WriteLine("GPU Resource leak! Did you forget to call Dispose()?");
            }
        }
    }
}