using OpenTK.Audio.OpenAL;
using OpenTK.Mathematics;
using System.Drawing;

namespace SimpleRecursiveRenderer
{
    public class Helper
    {
        public static Vector3 DegreesToRadians(Vector3 degrees)
        {
            degrees.X = MathHelper.DegreesToRadians(degrees.X);
            degrees.Y = MathHelper.DegreesToRadians(degrees.Y);
            degrees.Z = MathHelper.DegreesToRadians(degrees.Z);

            return degrees;
        }

        public static Vector3 RadiansToDegrees(Vector3 radians)
        {
            radians.X = MathHelper.RadiansToDegrees(radians.X);
            radians.Y = MathHelper.RadiansToDegrees(radians.Y);
            radians.Z = MathHelper.RadiansToDegrees(radians.Z);

            return radians;
        }

        public static System.Numerics.Vector4 OpenTKToSystemVector4(Vector4 v)
        {
            return new System.Numerics.Vector4(v.X, v.Y, v.Z, v.W);
        }

        public static Vector4 SystemToOpenTKVector4(System.Numerics.Vector4 v)
        {
            return new Vector4(v.X, v.Y, v.Z, v.W);
        }

        public static float[] Matrix4ToArray(Matrix4 matrix)
        {
            List<float> result = new List<float>();

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    result.Add(matrix[j, i]);
                }
            }

            return result.ToArray();
        }

        public static Vector3 ColourToVector(Color4 colour)
        {
            return new Vector3(colour.R, colour.G, colour.B);
        }

        public static Color4 VectorToColour(Vector3 vector)
        {
            return new Color4(MathHelper.Clamp(vector.X, 0, 1), MathHelper.Clamp(vector.Y, 0, 1), MathHelper.Clamp(vector.Z, 0, 1), 1.0f);
        }

        public static Vector3 RemoveHomogeneity(Vector4 v)
        {
            // Basically converts a Vector4 into a Vector3
            float w = v.W;

            if (w == 0)
            {
                return v.Xyz;
            }
            else
            {
                return new Vector3(v.X / w, v.Y / w, v.Z / w);
            }
        }

        public static Vector3 NormaliseAndAbs(Vector3 v)
        {
            Vector3 n = v.Normalized();

            if (n.X > 0)
            {
                return n;
            }
            else if (n.X < 0)
            {
                return -n;
            }
            else
            {
                if (n.Y > 0)
                {
                    return n;
                }
                else if (n.Y < 0)
                {
                    return -n;
                }
                else
                {
                    if (n.Z > 0)
                    {
                        return n;
                    }
                    else if (n.Z < 0)
                    {
                        return -n;
                    }
                    else
                    {
                        return n;
                    }
                }
            }
        }

        public static float SignedLength(Vector2 v)
        {
            return v.Length * Math.Sign(v.X + v.Y);
        }

        public static float GetColourMagnitude(Color4 colour)
        {
            return (float)Math.Sqrt(Math.Pow(colour.R, 2) + Math.Pow(colour.G, 2) + Math.Pow(colour.B, 2));
        }

        public static Vector3 ScreenNormalise(Vector3 colour)
        {
            float max = Math.Max(colour.X, Math.Max(colour.Y, colour.Z));

            if (max != 0)
            {
                return colour / max;
            }
            else
            {
                return colour;
            }
        }

        public static float ZeroClamp(float x)
        {
            return x < 0 ? 0 : x;
        }
    }
}
