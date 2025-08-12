using System;
using System.IO;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer.Models
{
    internal class Texture
    {
        public int Handle;

        public Texture(int handle)
        {
            Handle = handle;
        }

        public static Texture LoadFromPixelArray(Color4[,] pixels)
        {

            int handle = GL.GenTexture();

            // Activates the texture
            GL.ActiveTexture(TextureUnit.Texture0);

            // Binds the texture
            GL.BindTexture(TextureTarget.Texture2D, handle);

            // Convert Color4 array into bytes
            byte[] pixel_bytes = new byte[pixels.Length * 4];

            for (int y = 0; y < pixels.GetLength(0); y++)
            {
                for (int x = 0; x < pixels.GetLength(1); x++)
                {
                    int r = (int)MathHelper.Round(pixels[y, x].R * 255);
                    int g = (int)MathHelper.Round(pixels[y, x].G * 255);
                    int b = (int)MathHelper.Round(pixels[y, x].B * 255);
                    int a = (int)MathHelper.Round(pixels[y, x].A * 255);

                    pixel_bytes[4 * (y * pixels.GetLength(0) + x) + 0] = (byte)r;
                    pixel_bytes[4 * (y * pixels.GetLength(0) + x) + 1] = (byte)g;
                    pixel_bytes[4 * (y * pixels.GetLength(0) + x) + 2] = (byte)b;
                    pixel_bytes[4 * (y * pixels.GetLength(0) + x) + 3] = (byte)a;
                }
            }

            // Loads the pixels into the texture
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, pixels.GetLength(1), pixels.GetLength(0), 0, PixelFormat.Rgba, PixelType.UnsignedByte, pixel_bytes);

            // Sets the texture flags and settings
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

            return new Texture(handle);
        }

        public void Use(TextureUnit unit, Color4[,] pixels)
        {
            // Reactivates the texture
            GL.ActiveTexture(unit);

            // Binds the texture
            GL.BindTexture(TextureTarget.Texture2D, Handle);

            // Convert Color4 array into bytes
            byte[] pixel_bytes = new byte[pixels.Length * 4];

            for (int y = 0; y < pixels.GetLength(0); y++)
            {
                for (int x = 0; x < pixels.GetLength(1); x++)
                {
                    int r = (int)MathHelper.Round(pixels[y, x].R * 255);
                    int g = (int)MathHelper.Round(pixels[y, x].G * 255);
                    int b = (int)MathHelper.Round(pixels[y, x].B * 255);
                    int a = (int)MathHelper.Round(pixels[y, x].A * 255);

                    pixel_bytes[4 * (y * pixels.GetLength(0) + x) + 0] = (byte)r;
                    pixel_bytes[4 * (y * pixels.GetLength(0) + x) + 1] = (byte)g;
                    pixel_bytes[4 * (y * pixels.GetLength(0) + x) + 2] = (byte)b;
                    pixel_bytes[4 * (y * pixels.GetLength(0) + x) + 3] = (byte)a;
                }
            }

            // Loads the pixels into the texture
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, pixels.GetLength(1), pixels.GetLength(0), 0, PixelFormat.Rgba, PixelType.UnsignedByte, pixel_bytes);

            // Sets the texture flags and settings
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);
        }
    }
}