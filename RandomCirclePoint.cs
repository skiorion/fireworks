using System;
using System.Numerics;

namespace fireworks

{
    internal class RandomCirclePoint
    {
        public static Vector2 GenerateRandomPoint(double radius, Random random)
        {
            double theta = random.NextDouble() * 2 * Math.PI;
            double r = Math.Sqrt(random.NextDouble());

            double x = radius * r * Math.Cos(theta);
            double y = radius * r * Math.Sin(theta);

            return new Vector2((float)x, (float)y);
        }
    }
}
