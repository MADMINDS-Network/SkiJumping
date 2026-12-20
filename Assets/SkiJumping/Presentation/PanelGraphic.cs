using UnityEngine;
using UnityEngine.UI;

namespace SkiJumping
{
    [RequireComponent(typeof(CanvasRenderer))]
    sealed class PanelGraphic : Graphic
    {
        public float Slant;
        public bool FadeRight;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            vh.AddVert(new Vector3(r.xMin, r.yMin), color, Vector2.zero);
            vh.AddVert(new Vector3(r.xMin + Slant, r.yMax), color, Vector2.zero);
            var right = color;
            if (FadeRight)
            {
                // Keep the title and numbers legible against snow before fading into the hill.
                float edge = Mathf.Lerp(r.xMin, r.xMax, 0.71f);
                vh.AddVert(new Vector3(edge, r.yMin), color, Vector2.zero);
                vh.AddVert(new Vector3(edge, r.yMax), color, Vector2.zero);
                right.a = 0;
            }
            vh.AddVert(new Vector3(r.xMax - Slant, r.yMin), right, Vector2.zero);
            vh.AddVert(new Vector3(r.xMax, r.yMax), right, Vector2.zero);
            for (int i = 0; i + 3 < vh.currentVertCount; i += 2)
            {
                vh.AddTriangle(i, i + 1, i + 3);
                vh.AddTriangle(i, i + 3, i + 2);
            }
        }
    }
}
