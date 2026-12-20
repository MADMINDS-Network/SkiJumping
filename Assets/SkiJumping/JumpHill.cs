using System;

namespace SkiJumping
{
    // Metres, with the take-off lip at (forward, height) = (0, 0).
    public static class JumpHill
    {
        public const double Gate = -84;
        public const double K = 120;
        public const double H = 135;

        public static double RampHeight(double z) => z * (0.003 * z - 0.18);
        public static double RampGrade(double z) => 0.18 - 0.006 * z;

        public static double HalfWidth(double z) => Math.Min(14, 3.1 + 0.09 * z);

        public static double SnowHeight(double z)
        {
            // The knoll steepens to a 70% grade, then flattens into the outrun.
            double knoll = Math.Min(45, z);
            double runout = Math.Max(0, Math.Min(72, z - 120));
            return -3 - 0.22 * knoll - 0.24 / 45 * knoll * knoll
                - 0.70 * Math.Max(0, Math.Min(192, z) - 45) + 0.35 / 72 * runout * runout;
        }

        // The markings follow the surface, from the knoll directly below the lip.
        // Sum half-metre chords once. Interpolate within the final chord at touchdown.
        static readonly double[] distances = MeasureSnow();

        static double[] MeasureSnow()
        {
            var metres = new double[385];
            for (int i = 1; i < metres.Length; i++)
            {
                double rise = SnowHeight(i * 0.5) - SnowHeight((i - 1) * 0.5);
                metres[i] = metres[i - 1] + Math.Sqrt(0.25 + rise * rise);
            }
            return metres;
        }

        public static double DistanceAt(double z)
        {
            if (z <= 0) return 0;
            if (z >= 192) return distances[384] + z - 192;
            int i = (int)(2 * z);
            return distances[i] + (2 * z - i) * (distances[i + 1] - distances[i]);
        }
    }
}
