using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer
{
    // A set of helpful mathematical functions to be used throughout the project
    public class Helper
    {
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
    }
}
