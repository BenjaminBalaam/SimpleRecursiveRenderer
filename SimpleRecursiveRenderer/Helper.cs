using OpenTK.Mathematics;

namespace SimpleRecursiveRenderer
{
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
    }
}
