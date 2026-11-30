using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    // 034: mặt đường uốn hình sin của trang Chọn màn, vẽ thành một lưới duy nhất (viền kem, nhựa, vạch đứt).
    // Tọa độ: x tính từ giữa, y tính từ đáy của RectTransform (pivot đặt ở giữa đáy).
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LevelRoad : MaskableGraphic
    {
        [SerializeField, Min(1)] private float halfWidth = 82, edge = 15, feather = 2.5f, sample = 9;
        [SerializeField] private Color edgeColor = new Color32(245, 220, 180, 255), asphalt = new Color32(92, 99, 138, 255), dash = new Color32(232, 236, 250, 235);
        [SerializeField, Min(0)] private float dashHalfWidth = 5, dashLength = 34, dashGap = 30;
        private float amplitude, phasePerUnit, origin, from, to;

        // Đầu trên của đường: phải nằm khuất trong mây cuối trang.
        public float Top => to;

        // x(y) = amplitude * sin((y - origin) * phasePerUnit), vẽ từ `bottom` tới `top`.
        public void SetCurve(float width, float radiansPerUnit, float zeroAt, float bottom, float top)
        {
            amplitude = width;
            phasePerUnit = radiansPerUnit;
            origin = zeroAt;
            from = bottom;
            to = top;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (to <= from) { return; }
            Strip(mesh, from, to, halfWidth + edge, edgeColor);
            Strip(mesh, from, to, halfWidth, asphalt);
            if (dashLength <= 0) { return; }
            for (float y = from; y < to; y += dashLength + dashGap) { Strip(mesh, y, Mathf.Min(y + dashLength, to), dashHalfWidth, dash); }
        }

        // Một dải dọc đường cong, hai mép mờ dần trong `feather` để không răng cưa.
        private void Strip(VertexHelper mesh, float bottom, float top, float half, Color colour)
        {
            int steps = Mathf.Max(1, Mathf.CeilToInt((top - bottom) / sample));
            var clear = colour;
            clear.a = 0;
            for (int i = 0; i <= steps; i++)
            {
                float y = Mathf.Lerp(bottom, top, (float)i / steps);
                float angle = (y - origin) * phasePerUnit;
                var centre = new Vector2(amplitude * Mathf.Sin(angle), y);
                var along = new Vector2(amplitude * phasePerUnit * Mathf.Cos(angle), 1).normalized;
                var across = new Vector2(along.y, -along.x);
                int first = mesh.currentVertCount;
                Add(mesh, centre - across * (half + feather), clear);
                Add(mesh, centre - across * half, colour);
                Add(mesh, centre + across * half, colour);
                Add(mesh, centre + across * (half + feather), clear);
                if (i == 0) { continue; }
                for (int k = 0; k < 3; k++)
                {
                    int a = first - 4 + k, b = first + k;
                    mesh.AddTriangle(a, b, b + 1);
                    mesh.AddTriangle(a, b + 1, a + 1);
                }
            }
        }

        private static void Add(VertexHelper mesh, Vector2 position, Color colour)
        {
            var vertex = UIVertex.simpleVert;
            vertex.position = position;
            vertex.color = colour;
            mesh.AddVert(vertex);
        }
    }
}
