using UnityEngine;
using static UnityEngine.Mathf;
using Random = System.Random;

namespace SkiJumping
{
    static class WinterValley
    {
        const int Snow = 0xe9f4fc;
        const int Pine = 0x255567;

        public static void Build(Transform root, Material paint)
        {
            var rng = new Random(7120);
            Mountains(rng).Attach("Alpine skyline", root, paint);
            var terrain = new Geometry();
            for (int k = -29; k < 29; k++)
            for (int j = -42; j < 52; j++)
            {
                float x = k * 12;
                float z = j * 8;
                int colour = rng.Next(2) == 0 ? 0xd7e9f6 : 0xe3edf8;
                terrain.Quad(Ground(x, z), Ground(x, z + 8), Ground(x + 12, z + 8), Ground(x + 12, z), colour);
            }
            terrain.Attach("Snowfields", root, paint);

            foreach (int side in new[] { -1, 1 })
            {
                var forest = new Geometry();
                for (int i = 0; i < 580; i++)
                {
                    float z = rng.Next(-154, 342);
                    float margin = z < 0 ? 5 : Min(18, 6 + z * 0.10f);
                    if (z > 75 && z < 203) margin = 32;
                    float x = (margin + (float)rng.NextDouble() * 97) * side;
                    PineTree(forest, Ground(x, z), 3.7f + (float)rng.NextDouble() * 8.6f);
                }
                for (int i = 0; i < 17; i++)
                {
                    float z = -90 + i * 7;
                    PineTree(forest, Ground(side * rng.Next(6, 12), z), rng.Next(5, 11));
                }
                forest.Attach("Firs", root, paint);

                var stands = new Geometry();
                for (int z = 82; z < 186; z += 3)
                {
                    var basePoint = new Vector3(side * ((float)JumpHill.HalfWidth(z) + 2.5f),
                        (float)JumpHill.SnowHeight(z), z);
                    Stands(stands, basePoint, side, rng);
                }
                for (int i = 0; i < 6; i++)
                    Cabin(stands, Ground(side * rng.Next(22, 42), 203 + i * 11));
                stands.Attach("Spectators and lodges", root, paint);
            }
        }

        static Vector3 Ground(float x, float z)
        {
            float y = z < 0
                ? (float)JumpHill.RampHeight(Max((float)JumpHill.Gate, z)) - 3.2f
                : (float)JumpHill.SnowHeight(z) - 0.2f;
            float edge = Max(0, Abs(x) - 18);
            return new Vector3(x, y + edge * (0.27f + 0.15f * Sin(z * 0.042f + x * 0.023f)), z);
        }

        static Geometry Mountains(Random rng)
        {
            var mesh = new Geometry();
            const int count = 224;
            const int levels = 13;
            for (int layer = 0; layer < 2; layer++)
            {
                var last = new Vector3[count];
                for (int j = 0; j <= levels; j++)
                {
                    var current = new Vector3[count];
                    float t = j / (float)levels;
                    for (int i = 0; i < count; i++)
                    {
                        float a = i * 2 * PI / count;
                        float noise = (float)rng.NextDouble();
                        float ridge = Abs(Sin(5 * a + layer) + 0.45f * Sin(11 * a) + 0.23f * Cos(27 * a));
                        float r = 310 + 115 * layer + (100 + 40 * layer) * t
                            + 21 * Sin(17 * a + t) + 9 * Sin(40 * a) + 10 * noise;
                        float peak = (layer == 0 ? -44 : 68) + (50 + 10 * layer) * ridge
                            + 13 * Sin(23 * a) + 14 * noise;
                        current[i] = new Vector3(r * Sin(a), Lerp(-140, peak, t), r * Cos(a) + 42);
                    }
                    if (j > 0)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            int k = (i + 1) % count;
                            bool high = j >= levels - 1 - rng.Next(3);
                            int rock = layer == 0 ? 0x6585a3 : 0x667f9e;
                            mesh.Tri(last[i], current[i], current[k], high ? Snow : rock);
                            mesh.Tri(last[i], current[k], last[k], high && rng.Next(5) != 0 ? 0xcbdff3 : rock);
                        }
                    }
                    last = current;
                }
            }
            return mesh;
        }

        static void PineTree(Geometry mesh, Vector3 centre, float height)
        {
            var up = Vector3.up * height;
            mesh.Band(centre - up * 0.07f, 0.15f, 0.15f, centre + up * 0.44f, 0.08f, 0.08f, 0x554247, 5);
            for (int j = 0; j < 3; j++)
            {
                float size = (0.23f - j * 0.05f) * height;
                Vector3 bottom = centre + up * (0.13f + j * 0.215f);
                Vector3 top = bottom + up * 0.45f;
                mesh.Band(bottom, size, size, top, 0, 0, Pine, 6);
                mesh.Band(bottom + up * 0.09f, size * 0.9f, size * 0.9f, top + up * 0.02f, 0, 0, Snow, 6);
            }
        }

        static readonly int[] Coats = { 0xf44235, 0x223651, 0x18448a, 0x2b8799, 0xffba42, 0xe8e8e4 };

        static void Stands(Geometry mesh, Vector3 origin, int side, Random rng)
        {
            for (int row = 0; row < 3; row++)
            {
                var seat = origin + new Vector3(side * row * 1.18f, row * 0.77f, 0);
                mesh.Box(seat - Vector3.up * 1.68f, new Vector3(1.2f, 3.4f, 3.0f), 0x465b7a);
                for (int j = 0; j < 4; j++)
                {
                    Vector3 p = seat + new Vector3(0, rng.Next(15) / 50f, -1.05f + j * 0.71f);
                    mesh.Box(p + Vector3.up * 0.52f, new Vector3(0.38f, 1.16f, 0.52f), Coats[rng.Next(Coats.Length)]);
                    mesh.Box(p + Vector3.up * 1.26f, Vector3.one * 0.32f, Coats[rng.Next(Coats.Length)]);
                }
            }
        }

        static void Cabin(Geometry mesh, Vector3 centre)
        {
            mesh.Box(centre + Vector3.up, new Vector3(9, 7, 6), 0x83534a);
            foreach (int s in new[] { -1, 1 })
            {
                mesh.Box(centre + new Vector3(s * 2.66f, 5.6f, 0), new Vector3(6.1f, 0.53f, 7.4f),
                    Quaternion.Euler(0, 0, -s * 21), Snow);
                mesh.Box(centre + new Vector3(s * 2.1f, 2.7f, -3.02f), new Vector3(1.63f, 1.54f, 0.2f), 0xfac886);
            }
        }
    }
}
