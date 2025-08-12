using System;
using System.IO;
using OpenTK.Graphics.OpenGL4;
using StbImageSharp;

namespace SimpleRecursiveRenderer.Models
{
    internal class FileTexture
    {
        public int Handle;

        public FileTexture(int handle)
        {
            Handle = handle;
        }

        public static FileTexture LoadFromFile(string path)
        {
            int handle = GL.GenTexture();

            // Activates the texture
            GL.ActiveTexture(TextureUnit.Texture0);

            // Binds the texture
            GL.BindTexture(TextureTarget.Texture2D, handle);

            // Loads the image into the texture
            StbImage.stbi_set_flip_vertically_on_load(1);
            using (Stream stream = File.OpenRead(path))
            {
                ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);

                GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, image.Width, image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
            }

            // Sets the texture flags and settings
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

            return new FileTexture(handle);
        }

        public void Use(TextureUnit unit)
        {
            // Reactivates the texture
            GL.ActiveTexture(unit);

            // Binds the texture
            GL.BindTexture(TextureTarget.Texture2D, Handle);
        }
    }
}