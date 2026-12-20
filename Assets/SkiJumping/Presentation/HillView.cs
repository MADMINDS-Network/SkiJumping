using UnityEngine;
using static UnityEngine.Mathf;

namespace SkiJumping
{
    sealed class HillView
    {
        const int Navy = 0x173659, Steel = 0x7294b2, Snow = 0xf2f8fc;
        const int Red = 0xff493e, Blue = 0x1782d6, Frost = 0xbad4ec;
        readonly Transform gate;
        readonly Transform shadow;
        readonly Transform[] powder = new Transform[26];

        public HillView(Transform root, Material paint)
        {
            WinterValley.Build(root, paint);
            Ramp().Attach("Inrun", root, paint);
            Slope().Attach("Landing hill", root, paint);
            gate = StartGate().Attach("Starting bar", root, paint);

            var shade = new Geometry();
            shade.Round(Vector3.zero, new Vector3(0.39f, 0.005f, 1.1f), 0x84a9cb, 18);
            shadow = shade.Attach("Ski shadow", root, paint);
            var flake = new Geometry();
            flake.Band(Vector3.zero, 0.04f, 0.04f, Vector3.up * 0.1f, 0, 0, 0xffffff, 5);
            powder[0] = flake.Attach("Powder", root, paint);
            for (int i = 1; i < powder.Length; i++)
                powder[i] = Object.Instantiate(powder[0], root);
        }

        public void Show(JumpFrame frame, Vector3 feet, float slope)
        {
            gate.gameObject.SetActive(frame.FrontView);
            float height = (float)frame.Clearance;
            shadow.gameObject.SetActive(height < 5);
            shadow.position = feet + Vector3.up * (0.025f - height) + Vector3.right * (0.09f + height * 0.42f);
            shadow.rotation = Quaternion.Euler(slope, 0, 0);
            shadow.localScale = Vector3.one * Clamp01(1 - height / 5);

            bool impact = frame.Phase == JumpPhase.Landing && frame.PhaseSeconds < 1.05;
            for (int i = 0; i < powder.Length; i++)
            {
                var crystal = powder[i];
                float age = ((float)frame.PhaseSeconds - i * 0.013f) * 1.45f;
                bool active = impact && age >= 0 && age < 1;
                if (crystal.gameObject.activeSelf != active) crystal.gameObject.SetActive(active);
                if (!active) continue;
                float side = (i % 2 == 0 ? 1 : -1) * (0.14f + age * (0.6f + (i % 6) * 0.23f));
                crystal.position = feet + shadow.rotation * new Vector3(side,
                    (1.6f + i % 4 * 0.34f) * age * (1 - age), -0.18f - age * (1.5f + i % 5 * 0.4f));
                crystal.localScale = Vector3.one * ((1 - age) * 1.8f);
                crystal.rotation = Quaternion.Euler(30 + 110 * age, 20 * i, side * -65);
            }
        }

        static Vector3 RampPoint(float x, float z, float offset) =>
            new Vector3(x, (float)JumpHill.RampHeight(z) + offset, z);

        static void Strip(Geometry mesh, float left, float right, float from, float to,
            float offset, int colour)
        {
            mesh.Quad(RampPoint(left, from, offset), RampPoint(left, to, offset),
                RampPoint(right, to, offset), RampPoint(right, from, offset), colour);
        }

        static Geometry Ramp()
        {
            var mesh = new Geometry();
            for (int z = -86; z < 0; z++)
            {
                Strip(mesh, -1.68f, 1.68f, z, z + 1, 0, Snow);
                foreach (int side in new[] { -1, 1 })
                {
                    float x = side * 0.175f;
                    Strip(mesh, x - 0.086f, x + 0.086f, z, z + 1, 0.004f, 0x82aacb);
                    Strip(mesh, x - 0.065f, x + 0.065f, z, z + 1, 0.006f, 0xc4e0f4);
                    float rail = side * 1.68f;
                    mesh.Quad(RampPoint(rail, z, -0.36f), RampPoint(rail, z, 0.5f),
                        RampPoint(rail, z + 1, 0.5f), RampPoint(rail, z + 1, -0.36f),
                        z >= -9 ? Red : z % 12 < -5 ? 0x2068b3 : Navy);
                    mesh.Beam(RampPoint(rail, z, 0.52f), RampPoint(rail, z + 1, 0.52f), 0.18f, 0.1f, Snow);
                    if (z % 3 == 0)
                        mesh.Box(RampPoint(rail, z, 0.12f), new Vector3(0.09f, 0.76f, 0.08f), Steel);
                    if (z % 5 == 0)
                        Strip(mesh, side * 0.65f, side * 1.55f, z, z + 0.065f, 0.006f, 0x799fc6);
                    if (z % 10 == 0)
                        Flag(mesh, RampPoint(side * 1.85f, z, 0), side, z >= -10 ? Red : Blue);
                }
            }
            Strip(mesh, -1.65f, 1.65f, -0.2f, 0, 0.01f, Red);
            mesh.Box(new Vector3(0, -0.26f, -0.1f), new Vector3(3.5f, 0.5f, 0.2f), Navy);
            return mesh;
        }

        static Geometry StartGate()
        {
            var mesh = new Geometry();
            float z = (float)JumpHill.Gate;
            Vector3 foot = RampPoint(0, z, 0);
            mesh.Box(foot + new Vector3(0, 0.73f, -0.32f), new Vector3(3.6f, 0.11f, 0.32f), 0xca8758);
            mesh.Box(foot + new Vector3(0, 0.61f, -0.32f), new Vector3(3.6f, 0.14f, 0.2f), Navy);
            foreach (int s in new[] { -1, 1 })
            {
                var pillar = foot + new Vector3(1.54f * s, 0.57f, -0.38f);
                mesh.Box(pillar, new Vector3(0.22f, 1.3f, 0.25f), Navy);
                mesh.Box(pillar + Vector3.up * 0.67f, new Vector3(0.24f, 0.07f, 0.28f), Snow);
                mesh.Box(pillar + Vector3.forward * 0.13f, new Vector3(0.12f, 1.24f, 0.03f), Blue);
                Flag(mesh, foot + new Vector3(s * 2.45f, -0.68f, -2), s, Red);
            }
            return mesh;
        }

        static void Flag(Geometry mesh, Vector3 basePoint, int direction, int colour)
        {
            var height = Vector3.up * 3.5f;
            mesh.Beam(basePoint, basePoint + height, 0.045f, 0.045f, Navy);
            var offset = new Vector3(0.59f * direction, -0.18f, 0.21f);
            var top = basePoint + height;
            mesh.Quad(top, top + offset, top + offset - 1.8f * Vector3.up, top - 2.2f * Vector3.up, colour);
            mesh.Quad(top + Vector3.forward * 0.01f - Vector3.up * 0.32f,
                top + offset + Vector3.forward * 0.01f - Vector3.up * 0.69f,
                top + offset + Vector3.forward * 0.01f - Vector3.up * 0.86f,
                top + Vector3.forward * 0.01f - Vector3.up * 0.49f, Snow);
        }

        static float Width(float z) => Min(14, 3.1f + 0.09f * z);
        static Vector3 SnowPoint(float x, float z, float offset = 0) =>
            new Vector3(x, (float)JumpHill.SnowHeight(z) + offset, z);

        static Geometry Slope()
        {
            var mesh = new Geometry();
            int nextLine = 5;
            for (int i = 0; i < 500; i++)
            {
                float z = i * 0.5f;
                float w = Width(z), w2 = Width(z + 0.5f);
                mesh.Quad(SnowPoint(-w, z), SnowPoint(-w2, z + 0.5f), SnowPoint(w2, z + 0.5f),
                    SnowPoint(w, z), Snow);
                foreach (int s in new[] { -1, 1 })
                {
                    var a = SnowPoint(s * w, z);
                    var b = SnowPoint(s * w2, z + 0.5f);
                    mesh.Quad(a - Vector3.up * 0.35f, a + Vector3.up, b + Vector3.up, b - Vector3.up * 0.35f,
                        i % 40 < 16 ? Blue : Navy);
                    mesh.Quad(a + Vector3.up, b + Vector3.up, b + Vector3.up * 1.1f, a + Vector3.up * 1.1f, Frost);
                    if (i % 10 == 0)
                        mesh.Box(a + Vector3.up * 0.44f, new Vector3(0.13f, 1.35f, 0.17f), Steel);
                    if (i % 30 == 0)
                        Flag(mesh, a + Vector3.right * s * 0.4f, s, i % 60 == 0 ? Red : Blue);
                }

                float distance = (float)JumpHill.DistanceAt(z);
                float end = (float)JumpHill.DistanceAt(z + 0.5f);
                if (nextLine > 165 || nextLine > end) continue;
                float line = z + 0.5f * (nextLine - distance) / (end - distance);
                bool landmark = nextLine == JumpHill.K || nextLine == JumpHill.H;
                int colour = nextLine == JumpHill.K ? Red : Blue;
                foreach (int s in new[] { -1, 1 })
                {
                    float from = landmark ? 0 : s * (w - (nextLine % 10 == 0 ? 3.2f : 1.5f));
                    float to = s * (w - 0.08f);
                    float thickness = landmark ? 0.34f : 0.15f;
                    mesh.Quad(SnowPoint(from, line, 0.018f), SnowPoint(to, line, 0.018f),
                        SnowPoint(to, line + thickness, 0.018f), SnowPoint(from, line + thickness, 0.018f),
                        landmark ? colour : 0x5a91b9);
                    if (landmark || (nextLine >= 60 && nextLine % 10 == 0))
                        Number(mesh, nextLine, s * (w - 2.3f), line + 0.72f, landmark ? colour : Navy);
                }
                nextLine += 5;
            }
            return mesh;
        }

        static readonly int[] Digits = { 63, 6, 91, 79, 102, 109, 125, 7, 127, 111 };

        static void Number(Geometry mesh, int metres, float centre, float z, int colour)
        {
            string text = metres.ToString();
            for (int i = 0; i < text.Length; i++)
            {
                int mask = Digits[text[i] - '0'];
                float x = centre + (i - text.Length / 2f) * 1.04f;
                for (int segment = 0; segment < 7; segment++)
                {
                    if ((mask & (1 << segment)) == 0) continue;
                    bool horizontal = segment == 0 || segment == 3 || segment == 6;
                    float left = x + (segment == 1 || segment == 2 ? 0.66f : 0);
                    float bottom = z + (segment == 0 ? 1.8f :
                        segment == 1 || segment == 5 || segment == 6 ? 0.9f : 0);
                    float top = bottom + (horizontal ? 0.16f : 1.05f);
                    float right = left + (horizontal ? 0.82f : 0.16f);
                    mesh.Quad(SnowPoint(left, bottom, 0.024f), SnowPoint(left, top, 0.024f),
                        SnowPoint(right, top, 0.024f), SnowPoint(right, bottom, 0.024f), colour);
                }
            }
        }
    }
}
