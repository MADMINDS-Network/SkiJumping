using UnityEngine;
using UnityEngine.UI;

namespace SkiJumping
{
    sealed class JumpDisplay
    {
        static readonly Color Orange = Geometry.Colour(0xff492d);
        static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        static readonly Vector2 TopLeft = new Vector2(0, 1);
        static readonly Vector2 MiddleLeft = new Vector2(0, 0.5f);
        readonly Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        readonly Canvas canvas;
        readonly RectTransform content, gate, result, live, action;
        readonly Text label, stage, metric, measurement, points;
        readonly Camera camera;
        JumpPhase? lastPhase;
        int lastValue = -1;

        public JumpDisplay(Transform root, Camera camera)
        {
            this.camera = camera;
            var go = new GameObject("Jump display", typeof(RectTransform), typeof(Canvas));
            go.transform.SetParent(root, false);
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 0.7f;
            content = Area(go.transform, "Safe area");

            // Both the opening and the score use the left of the frame, clear of the jumper.
            gate = Area(content, "Gate");
            Intro(gate);
            Write(gate, "SKI", new Rect(64, 50, 400, 110), 98, true);
            Write(gate, "JUMPING", new Rect(64, -31, 537, 110), 98, true);
            Write(gate, "K120   /   H135", new Rect(69, -123, 330, 48), 28);

            result = Area(content, "Results");
            Intro(result);
            Write(result, "DISTANCE", new Rect(68, 78, 310, 42), 25);
            measurement = Write(result, "", new Rect(64, 13, 520, 108), 82, true);
            points = Write(result, "", new Rect(68, -77, 550, 55), 32);

            live = Area(content, "Attempt");
            Panel(live, "Readout", TopLeft, new Rect(152, -94, 229, 116), new Color(0.024f, 0.092f, 0.20f, 0.86f), 15);
            Panel(live, "Stripe", TopLeft, new Rect(45, -94, 22, 116), Orange, 15);
            stage = Write(live, "", new Rect(70, -67, 176, 33), 20, false, TopLeft);
            metric = Write(live, "", new Rect(67, -113, 195, 63), 42, true, TopLeft);

            action = Place(content, "Action", new Vector2(0.5f, 0), new Rect(0, 87, 295, 86));
            Panel(action, "Edge", Centre, new Rect(0, -6, 295, 86), Geometry.Colour(0xb92321), 19);
            Panel(action, "Face", Centre, new Rect(0, 0, 295, 86), Orange, 19);
            label = Write(action, "", new Rect(-10, 1, 232, 64), 35, true, Centre);
            label.alignment = TextAnchor.MiddleCenter;
            for (int i = -1; i <= 1; i += 2)
            {
                var stroke = Panel(action, "Arrow", Centre, new Rect(97, 7 * i, 6, 22), Color.white);
                stroke.localRotation = Quaternion.Euler(0, 0, i * 44);
            }
        }

        void Intro(Transform panel)
        {
            Panel(panel, "Contrast", MiddleLeft, new Rect(287, 0, 930, 1400), new Color(0.012f, 0.062f, 0.15f, 0.96f), 0, true);
            Panel(panel, "Start line", MiddleLeft, new Rect(117, 152, 96, 11), Orange, 4);
            Panel(panel, "Start line", MiddleLeft, new Rect(178, 152, 12, 11), Color.white, 4);
        }

        static RectTransform Area(Transform parent, string name)
        {
            var r = Place(parent, name, Centre, Rect.zero);
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            return r;
        }

        static RectTransform Place(Transform parent, string name, Vector2 anchor, Rect layout)
        {
            var r = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = anchor;
            r.sizeDelta = layout.size;
            r.anchoredPosition = layout.position;
            return r;
        }

        static RectTransform Panel(Transform parent, string name, Vector2 anchor, Rect layout,
            Color colour, float slant = 0, bool fade = false)
        {
            var r = Place(parent, name, anchor, layout);
            var panel = r.gameObject.AddComponent<PanelGraphic>();
            panel.color = colour;
            panel.Slant = slant;
            panel.FadeRight = fade;
            panel.raycastTarget = false;
            return r;
        }

        Text Write(Transform parent, string value, Rect layout,
            int size, bool italic = false, Vector2? anchor = null)
        {
            var r = Place(parent, "Label", anchor ?? MiddleLeft, layout);
            r.pivot = anchor == Centre ? Centre : MiddleLeft;
            var text = r.gameObject.AddComponent<Text>();
            text.raycastTarget = false;
            text.font = font;
            text.fontSize = size;
            text.fontStyle = italic ? FontStyle.BoldAndItalic : FontStyle.Bold;
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.color = Color.white;
            text.text = value;
            return text;
        }

        public bool OnButton(Vector2 position) =>
            RectTransformUtility.RectangleContainsScreenPoint(action, position, camera);

        public void Show(JumpFrame frame)
        {
            int w = camera.pixelWidth, h = camera.pixelHeight;
            canvas.scaleFactor = Mathf.Max(0.1f, Mathf.Min(w / 1280f, h / 720f));
            if (camera.targetTexture == null && w > 0 && h > 0)
            {
                var safe = Screen.safeArea;
                content.anchorMin = new Vector2(safe.xMin / w, safe.yMin / h);
                content.anchorMax = new Vector2(safe.xMax / w, safe.yMax / h);
            }
            if (lastPhase != frame.Phase)
            {
                lastPhase = frame.Phase;
                lastValue = -1;
                bool results = frame.Phase == JumpPhase.Results;
                gate.gameObject.SetActive(frame.FrontView);
                result.gameObject.SetActive(results);
                action.gameObject.SetActive(results || frame.FrontView);
                live.gameObject.SetActive(!results && !frame.FrontView);
                label.text = results ? "RETRY" : "START";
                stage.text = frame.Phase.ToString().ToUpperInvariant();
                if (results)
                {
                    measurement.text = frame.Distance.MetresText;
                    points.text = frame.Distance.PointsText + "  DISTANCE POINTS";
                }
            }
            if (!live.gameObject.activeSelf) return;
            bool inrun = frame.Phase == JumpPhase.Inrun;
            int value = inrun ? Mathf.RoundToInt((float)frame.Speed * 3.6f) :
                frame.Phase == JumpPhase.Flight ? (int)JumpHill.DistanceAt(frame.Forward) : (int)frame.Distance.Metres;
            if (value == lastValue) return;
            lastValue = value;
            metric.text = frame.Phase == JumpPhase.Landing ? frame.Distance.MetresText :
                value + (inrun ? " km/h" : " m");
        }
    }
}
