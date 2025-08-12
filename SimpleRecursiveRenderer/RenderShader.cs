using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer
{
    public class RenderShader
    {
        public int Handle;

        public RenderShader(string vertexPath, string fragmentPath)
        {
            int VertexShader;
            int FragmentShader;

            // Read in shaders
            string VertexShaderSource = File.ReadAllText(vertexPath);
            string FragmentShaderSource = File.ReadAllText(fragmentPath);

            // Creates the shader
            VertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(VertexShader, VertexShaderSource);

            FragmentShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(FragmentShader, FragmentShaderSource);

            // <Compiles the shaders>
            GL.CompileShader(VertexShader);

            // Outputs any errors
            GL.GetShader(VertexShader, ShaderParameter.CompileStatus, out int success1);
            if (success1 == 0)
            {
                string infoLog = GL.GetShaderInfoLog(VertexShader);
                System.Diagnostics.Debug.WriteLine(infoLog);
            }

            GL.CompileShader(FragmentShader);

            // Outputs any errors
            GL.GetShader(FragmentShader, ShaderParameter.CompileStatus, out int success2);
            if (success2 == 0)
            {
                string infoLog = GL.GetShaderInfoLog(FragmentShader);
                System.Diagnostics.Debug.WriteLine(infoLog);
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
                System.Diagnostics.Debug.WriteLine(infoLog);
            }

            // Closes the shaders
            GL.DetachShader(Handle, VertexShader);
            GL.DetachShader(Handle, FragmentShader);
            GL.DeleteShader(FragmentShader);
            GL.DeleteShader(VertexShader);
        }

        public void Use()
        {
            GL.UseProgram(Handle);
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
        ~RenderShader()
        {
            if (disposedValue == false)
            {
                System.Diagnostics.Debug.WriteLine("GPU Resource leak! Did you forget to call Dispose()?");
            }
        }
    }
}
