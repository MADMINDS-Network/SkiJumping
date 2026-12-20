using UnityEngine;
using static UnityEngine.Mathf;

namespace SkiJumping
{
    sealed class JumperView
    {
        const int Suit = 0xf7372e, Bright = 0xff513a, Navy = 0x122342, Dark = 0x09162b;
        const int White = 0xfffcf6, Blue = 0x164dab, Lime = 0xe0ff48;

        readonly Transform root, chest, head;
        readonly Transform[] skis = new Transform[2], thighs = new Transform[2], shins = new Transform[2],
            upperArms = new Transform[2], forearms = new Transform[2];

        public JumperView(Transform parent, Material paint)
        {
            root = new GameObject("Jumper").transform;
            root.SetParent(parent, false);
            chest = Bib().Attach("Bib", root, paint);
            head = Helmet().Attach("Helmet", root, paint);
            for (int i = 0; i < 2; i++)
            {
                skis[i] = Ski().Attach("Ski and boot", root, paint);
                thighs[i] = Limb(0.083f, 0.119f, Navy, Suit).Attach("Thigh", root, paint);
                shins[i] = Limb(0.062f, 0.087f, Blue, Navy).Attach("Shin", root, paint);
                upperArms[i] = Limb(0.067f, 0.09f, Suit, Bright).Attach("Sleeve", root, paint);
                forearms[i] = Limb(0.05f, 0.069f, Navy, Suit, glove: true).Attach("Glove and cuff", root, paint);
            }
        }

        // Limb meshes span one unit of local Y. The joints determine their length and direction.
        static Geometry Limb(float baseRadius, float endRadius, int bottom, int top, bool glove = false)
        {
            var m = new Geometry();
            var up = Vector3.up;
            float mid = Lerp(baseRadius, endRadius, 0.47f);
            m.Band(-0.09f * up, baseRadius * 0.78f, baseRadius, up * 0.4f, mid, mid, bottom);
            m.Band(up * 0.4f, mid, mid, up * 0.5f, mid, mid, White);
            m.Band(up * 0.5f, mid, mid, up, endRadius, endRadius, top);
            m.Band(up, endRadius, endRadius, up * 1.13f, 0, 0, top);
            m.Band(-0.09f * up, baseRadius * 0.78f, baseRadius, -0.16f * up, 0, 0, bottom);
            if (glove)
            {
                m.Round(-0.21f * up, new Vector3(0.05f, 0.36f, 0.064f), Navy);
                m.Round(new Vector3(0, -0.2f, 0.048f), new Vector3(0.035f, 0.19f, 0.04f), Dark);
                m.Band(up * 0.02f, 0.056f, 0.062f, up * 0.12f, 0.054f, 0.06f, Lime);
            }
            return m;
        }

        static Geometry Bib()
        {
            var m = new Geometry();
            var up = Vector3.up;
            m.Round(Vector3.zero, new Vector3(0.192f, 0.13f, 0.14f), Navy);
            m.Band(Vector3.zero, 0.196f, 0.14f, up * 0.18f, 0.165f, 0.125f, Suit);
            m.Band(up * 0.18f, 0.166f, 0.125f, up * 0.225f, 0.179f, 0.134f, Blue);
            m.Band(up * 0.225f, 0.179f, 0.134f, up * 0.53f, 0.255f, 0.14f, White);
            m.Band(up * 0.53f, 0.255f, 0.14f, up * 0.59f, 0.184f, 0.116f, Suit);
            m.Band(up * 0.59f, 0.184f, 0.116f, up * 0.62f, 0.085f, 0.088f, Navy);
            m.Band(up * 0.62f, 0.085f, 0.088f, up * 0.72f, 0.084f, 0.084f, Navy);
            foreach (int side in new[] { -1, 1 })
            {
                var centre = new Vector3(0, 0.36f, 0.142f * side);
                var right = Vector3.left * side;
                m.Box(centre - right * 0.058f, new Vector3(0.029f, 0.157f, 0.005f), Navy);
                m.Box(centre - right * 0.077f + up * 0.065f, new Vector3(0.043f, 0.027f, 0.005f), Navy);
                m.Box(centre + right * 0.039f + up * 0.065f, new Vector3(0.111f, 0.027f, 0.005f), Navy);
                m.Beam(centre + right * 0.078f + up * 0.064f, centre + right * 0.009f - up * 0.078f,
                    0.005f, 0.03f, Navy);
                m.Box(centre + up * 0.125f, new Vector3(0.165f, 0.02f, 0.005f), Suit);
            }
            return m;
        }

        static Geometry Helmet()
        {
            var m = new Geometry();
            // Face covering, flared shell, goggle strap, mirrored lens and two highlights.
            m.Round(new Vector3(0, -0.036f, 0.028f), new Vector3(0.133f, 0.143f, 0.142f), Dark, 20);
            m.Round(new Vector3(0, 0.037f, -0.012f), new Vector3(0.173f, 0.169f, 0.18f), Bright, 20);
            m.Band(Vector3.up * 0.021f, 0.176f, 0.19f, Vector3.up * 0.045f, 0.175f, 0.188f, White, 20);
            m.Band(-Vector3.up * 0.054f, 0.165f, 0.172f, Vector3.up * 0.024f, 0.18f, 0.193f, Navy, 20);
            m.Band(-Vector3.up * 0.021f, 0.176f, 0.19f, Vector3.up * 0.008f, 0.182f, 0.195f, Blue, 20);
            m.Round(new Vector3(0, -0.021f, 0.105f), new Vector3(0.167f, 0.085f, 0.103f), Dark, 24);
            m.Round(new Vector3(0, -0.015f, 0.118f), new Vector3(0.155f, 0.069f, 0.1f), 0x18afe2, 24);
            m.Box(new Vector3(-0.025f, 0.007f, 0.216f), new Vector3(0.096f, 0.009f, 0.003f), White);
            m.Box(new Vector3(0.049f, 0.007f, 0.214f), new Vector3(0.027f, 0.009f, 0.003f), White);
            foreach (int side in new[] { -1, 1 })
            {
                m.Round(new Vector3(0.143f * side, -0.061f, 0), new Vector3(0.035f, 0.07f, 0.066f), Navy);
                m.Box(new Vector3(0.18f * side, -0.025f, 0), new Vector3(0.009f, 0.032f, 0.053f), White);
            }
            return m;
        }

        static Geometry Ski()
        {
            var m = new Geometry();
            m.Box(new Vector3(0, 0.023f, 0.25f), new Vector3(0.122f, 0.04f, 2.36f), Dark);
            m.Box(new Vector3(0, 0.047f, 0.25f), new Vector3(0.121f, 0.016f, 2.36f), Lime);
            m.Beam(new Vector3(0, 0.026f, 1.42f), new Vector3(0, 0.107f, 1.622f), 0.122f, 0.045f, Lime);
            m.Beam(new Vector3(0, 0.107f, 1.622f), new Vector3(0, 0.168f, 1.69f), 0.111f, 0.04f, Dark);
            foreach (float z in new[] { -0.86f, -0.75f, 1.14f, 1.25f })
                m.Box(new Vector3(0, 0.057f, z), new Vector3(0.12f, 0.008f, 0.057f), Dark);
            m.Box(new Vector3(0, 0.056f, 0.63f), new Vector3(0.054f, 0.006f, 0.72f), Navy);
            m.Box(new Vector3(0, 0.065f, 0.058f), new Vector3(0.129f, 0.044f, 0.415f), Blue);
            m.Box(new Vector3(0, 0.138f, 0.064f), new Vector3(0.128f, 0.12f, 0.29f), Navy);
            m.Box(new Vector3(0, 0.186f, 0), new Vector3(0.147f, 0.163f, 0.164f), Dark);
            m.Box(new Vector3(0, 0.228f, 0), new Vector3(0.154f, 0.029f, 0.17f), White);
            m.Box(new Vector3(0, 0.187f, 0.15f), new Vector3(0.132f, 0.033f, 0.09f), Bright);
            return m;
        }

        static void Joint(Transform limb, Vector3 from, Vector3 to)
        {
            Vector3 axis = to - from;
            limb.localPosition = from;
            limb.localRotation = Quaternion.LookRotation(Vector3.Cross(Vector3.right, axis), axis);
            limb.localScale = new Vector3(1, axis.magnitude, 1);
        }

        static Vector3 Knee(Vector3 ankle, Vector3 hip)
        {
            // Two equal length leg segments with the knee pointing down the skis.
            Vector3 leg = hip - ankle;
            float bend = Sqrt(Max(0, 0.465f * 0.465f - leg.sqrMagnitude * 0.25f));
            return (hip + ankle) * 0.5f + Vector3.Cross(Vector3.right, leg).normalized * bend;
        }

        public void Pose(JumpFrame frame, Vector3 position, float slope)
        {
            root.SetPositionAndRotation(position, Quaternion.Euler(slope, 0, 0));
            float t = (float)frame.PhaseSeconds;
            float tuck = 1, fly = 0, prepare = 0, land = 0, sit = 0;
            switch (frame.Phase)
            {
                case JumpPhase.Gate: sit = 1; break;
                case JumpPhase.Inrun: sit = 1 - SmoothStep(0, 1, t / 0.62f); break;
                case JumpPhase.Flight:
                    prepare = SmoothStep(0, 1, (float)frame.SkiClosure);
                    fly = SmoothStep(0, 1, t / 0.40f) * (1 - prepare);
                    break;
                case JumpPhase.Landing:
                    prepare = 1;
                    land = Sin(PI * Clamp01(t / 0.58f));
                    break;
                case JumpPhase.Results: prepare = 1; break;
            }
            tuck -= fly + prepare + sit;
            var hip = new Vector3(0, 0.47f, -0.32f) * tuck
                + new Vector3(0, 0.55f, -0.69f) * sit
                + new Vector3(0, 0.56f, 0.78f) * fly
                + new Vector3(0, 0.97f - land * 0.36f, -0.19f - land * 0.19f) * prepare;
            float lean = 75 * tuck + (11 - slope) * sit + 69 * fly + (12 + 35 * land - slope * 0.52f) * prepare;
            chest.localPosition = hip;
            chest.localRotation = Quaternion.Euler(lean, 0, 0);
            Vector3 up = chest.localRotation * Vector3.up;
            head.localPosition = hip + up * 0.708f + Vector3.up * 0.074f;
            head.localRotation = Quaternion.Euler(lean * 0.42f - slope * 0.35f, 0, 0);

            for (int i = 0; i < 2; i++)
            {
                int s = i == 0 ? -1 : 1;
                var side = Vector3.right * s;
                var foot = side * (0.175f + 0.142f * fly);
                skis[i].localPosition = foot;
                skis[i].localRotation = Quaternion.Euler(0, s * 15 * fly, s * -6 * fly);
                Vector3 ankle = foot + Vector3.up * 0.20f;
                Vector3 socket = hip + side * 0.10f;
                Vector3 knee = Knee(ankle, socket);
                Joint(thighs[i], knee, socket);
                Joint(shins[i], ankle, knee);

                Vector3 shoulder = hip + up * 0.49f + side * 0.235f;
                Vector3 elbow = shoulder + new Vector3(s * (0.058f + 0.22f * prepare),
                    -0.04f * (tuck + fly) - 0.29f * sit - 0.11f * prepare,
                    -0.325f * tuck - 0.31f * fly + 0.142f * sit - 0.082f * prepare);
                Vector3 wrist = elbow + new Vector3(s * (0.04f + 0.21f * prepare),
                    -0.054f * tuck - 0.08f * fly - 0.12f * sit - 0.12f * prepare,
                    -0.265f * (tuck + fly) + 0.235f * sit + 0.042f * prepare);
                Joint(upperArms[i], elbow, shoulder);
                Joint(forearms[i], wrist, elbow);
            }
        }
    }
}
