using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using SimpleRecursiveRenderer.Models;

namespace SimpleRecursiveRenderer
{
    public class Shader
    {
        int Handle;
        int Compute;

        public Shader(string vertexPath, string fragmentPath, string computePath)
        {

            // Read in Shaders

            int VertexShader;
            int FragmentShader;
            int ComputeShader;

            string VertexShaderSource = File.ReadAllText(vertexPath);
            string FragmentShaderSource = File.ReadAllText(fragmentPath);
            string ComputeShaderSource = File.ReadAllText(computePath);

            VertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(VertexShader, VertexShaderSource);

            FragmentShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(FragmentShader, FragmentShaderSource);

            ComputeShader = GL.CreateShader(ShaderType.ComputeShader);
            GL.ShaderSource(ComputeShader, ComputeShaderSource);

            // Compile Shaders

            GL.CompileShader(VertexShader);

            GL.GetShader(VertexShader, ShaderParameter.CompileStatus, out int success1);
            if (success1 == 0)
            {
                string infoLog = GL.GetShaderInfoLog(VertexShader);
                Console.WriteLine(infoLog);
            }

            GL.CompileShader(FragmentShader);

            GL.GetShader(FragmentShader, ShaderParameter.CompileStatus, out int success2);
            if (success2 == 0)
            {
                string infoLog = GL.GetShaderInfoLog(FragmentShader);
                Console.WriteLine(infoLog);
            }

            GL.CompileShader(ComputeShader);

            GL.GetShader(ComputeShader, ShaderParameter.CompileStatus, out int success3);
            if (success3 == 0)
            {
                string infoLog = GL.GetShaderInfoLog(ComputeShader);
                Console.WriteLine(infoLog);
            }

            // Create the GPU Shader

            Handle = GL.CreateProgram();

            GL.AttachShader(Handle, VertexShader);
            GL.AttachShader(Handle, FragmentShader);

            GL.LinkProgram(Handle);

            GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int success4);
            if (success4 == 0)
            {
                string infoLog = GL.GetProgramInfoLog(Handle);
                Console.WriteLine(infoLog);
            }

            Compute = GL.CreateProgram();

            GL.AttachShader(Compute, ComputeShader);

            GL.LinkProgram(Compute);

            GL.GetProgram(Compute, GetProgramParameterName.LinkStatus, out int success5);
            if (success5 == 0)
            {
                string infoLog = GL.GetProgramInfoLog(Compute);
                Console.WriteLine(infoLog);
            }

            // Closing the Shaders

            GL.DetachShader(Handle, VertexShader);
            GL.DetachShader(Handle, FragmentShader);
            GL.DetachShader(Compute, ComputeShader);
            GL.DeleteShader(FragmentShader);
            GL.DeleteShader(VertexShader);
            GL.DeleteShader(ComputeShader);
        }

        public void ExecuteCompute()
        {
            GL.UseProgram(Compute);
        }

        public void Use(int width, int height, Matrix4 view, float FOV)
        {

            Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(FOV), (float)width / (float)height, 0.1f, 1000.0f);

            GL.UseProgram(Handle);

            SetMatrix4("view", view);
            SetMatrix4("projection", projection);
            
        }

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

        private bool disposedValue = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                GL.DeleteProgram(Handle);

                disposedValue = true;
            }
        }

        ~Shader()
        {
            if (disposedValue == false)
            {
                Console.WriteLine("GPU Resource leak! Did you forget to call Dispose()?");
            }
        }


        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}