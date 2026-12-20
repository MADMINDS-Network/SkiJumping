using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SkiJumping
{
    // Flat-shaded faces share a single material. A stand, tree line or ramp is one draw.
    sealed class Geometry
    {
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Color32> colours = new List<Color32>();
        readonly List<int> indices = new List<int>();

        public static Color32 Colour(int hex) =>
            new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

        public void Tri(Vector3 a, Vector3 b, Vector3 c, int hex)
        {
            int i = vertices.Count;
            var colour = Colour(hex);
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            colours.Add(colour); colours.Add(colour); colours.Add(colour);
            indices.Add(i); indices.Add(i + 1); indices.Add(i + 2);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int hex)
        {
            Tri(a, b, c, hex);
            int i = vertices.Count;
            vertices.Add(d);
            colours.Add(Colour(hex));
            indices.Add(i - 3); indices.Add(i - 1); indices.Add(i);
        }

        public void Box(Vector3 centre, Vector3 size, int hex) => Box(centre, size, Quaternion.identity, hex);

        public void Box(Vector3 centre, Vector3 size, Quaternion rotation, int hex)
        {
            var x = rotation * Vector3.right * (size.x * 0.5f);
            var y = rotation * Vector3.up * (size.y * 0.5f);
            var z = rotation * Vector3.forward * (size.z * 0.5f);
            Side(centre + x, y, z, hex);
            Side(centre - x, z, y, hex);
            Side(centre + y, z, x, hex);
            Side(centre - y, x, z, hex);
            Side(centre + z, x, y, hex);
            Side(centre - z, y, x, hex);
        }

        void Side(Vector3 centre, Vector3 a, Vector3 b, int hex) =>
            Quad(centre - a - b, centre + a - b, centre + a + b, centre - a + b, hex);

        public void Beam(Vector3 a, Vector3 b, float width, float depth, int colour)
        {
            var axis = b - a;
            var up = Mathf.Abs(axis.normalized.y) > 0.99f ? Vector3.forward : Vector3.up;
            Box((a + b) / 2, new Vector3(width, depth, axis.magnitude),
                Quaternion.LookRotation(axis, up), colour);
        }

        // A ring in the horizontal plane. Vary radius and centre to tailor each cross section.
        public void Band(Vector3 from, float w0, float d0, Vector3 to, float w1, float d1,
            int hex, int sides = 12)
        {
            Vector3 a = from + Vector3.forward * d0;
            Vector3 b = to + Vector3.forward * d1;
            for (int i = 1; i <= sides; i++)
            {
                float t = i * (Mathf.PI * 2 / sides);
                var c = from + new Vector3(w0 * Mathf.Sin(t), 0, d0 * Mathf.Cos(t));
                var d = to + new Vector3(w1 * Mathf.Sin(t), 0, d1 * Mathf.Cos(t));
                if (w1 == 0) Tri(a, c, b, hex);
                else if (w0 == 0) Tri(a, d, b, hex);
                else Quad(a, c, d, b, hex);
                a = c;
                b = d;
            }
        }

        public void Round(Vector3 centre, Vector3 radius, int hex, int sides = 12)
        {
            float lastY = -1, lastWidth = 0;
            for (int i = 1; i <= 8; i++)
            {
                float y = -Mathf.Cos(i * Mathf.PI / 8);
                float width = i == 8 ? 0 : Mathf.Sin(i * Mathf.PI / 8);
                Band(centre + Vector3.up * (radius.y * lastY), radius.x * lastWidth, radius.z * lastWidth,
                    centre + Vector3.up * (radius.y * y), radius.x * width, radius.z * width, hex, sides);
                lastY = y;
                lastWidth = width;
            }
        }

        public Transform Attach(string name, Transform parent, Material material)
        {
            var mesh = new Mesh { name = name };
            if (vertices.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetColors(colours);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateNormals();
            mesh.UploadMeshData(true);

            var part = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(parent, false);
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = part.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return part.transform;
        }
    }
}
