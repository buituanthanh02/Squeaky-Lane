using System;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 030-g: bọt xà phòng quanh mép nút và sao lấp lánh. Mọi hạt nằm trong một lưới duy nhất, lấy hình từ một
    // bảng 4 x 2 ô: không tạo object cho từng hạt, không cấp phát mỗi khung, cùng một tuổi luôn ra cùng một hình.
    // Gốc tọa độ của lưới là tâm nút màn.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PlayBurstGraphic : MaskableGraphic
    {
        private const int Columns = 4, Rows = 2;
        // Hình trong bảng chừa viền trống quanh mỗi ô, nên miếng vẽ rộng hơn cỡ hạt một chút.
        private const float CellFill = 128f / 124f;
        private const int FirstBubbleCell = 1, FirstStarCell = 3, StarCells = 3;
        private const int Seed = 11;

        [SerializeField, Tooltip("Bảng hạt: bọt, hai bong bóng, ba màu sao.")] private Texture2D bits = null;
        [Header("Dáng nút (đơn vị Canvas, so với tâm nút)")]
        [SerializeField] private Vector2 bodySize = new Vector2(577, 270);
        [SerializeField] private Vector2 bodyCentre = new Vector2(0, -6.5f);
        [SerializeField, Min(0)] private float bodyCorner = 84;
        [SerializeField, Tooltip("Tâm huy hiệu nhô lên ở màn Khó và Siêu khó.")] private Vector2 badgeCentre = new Vector2(0, 152);
        [SerializeField, Min(0)] private float badgeRadius = 55;

        private struct Bit
        {
            public Vector2 From, Travel;
            public float Size, Born, Life, Phase;
            public int Cell;
        }

        private Bit[] foam = Array.Empty<Bit>();
        private Bit[] stars = Array.Empty<Bit>();
        private PlayPopFeel feel;
        private float age;

        public override Texture mainTexture => bits != null ? bits : s_WhiteTexture;

        // Rải hạt cho một lần diễn; badge = true khi nút cũ hoặc mới có huy hiệu nhô lên.
        public void Prepare(PlayPopFeel settings, bool badge)
        {
            feel = settings;
            age = 0;
            raycastTarget = false;
            if (feel == null) { return; }
            var random = new System.Random(Seed);
            ScatterFoam(random, badge);
            ScatterStars(random);
            SetVerticesDirty();
        }

        public void Show(float seconds)
        {
            age = seconds;
            SetVerticesDirty();
        }

        public void Clear()
        {
            feel = null;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh) => Fill(mesh);

        // Tách khỏi OnPopulateMesh để test đọc được lưới mà không cần Canvas vẽ.
        public void Fill(VertexHelper mesh)
        {
            mesh.Clear();
            if (feel == null) { return; }
            Vector2 origin = rectTransform.rect.center;
            for (int i = 0; i < foam.Length; i++) { Foam(mesh, origin, foam[i]); }
            for (int i = 0; i < stars.Length; i++) { Star(mesh, origin, stars[i]); }
        }

        private void ScatterFoam(System.Random random, bool badge)
        {
            Vector2 half = bodySize * .5f + Vector2.one * 5;
            float corner = bodyCorner + 5;
            int around = Mathf.Max(1, Mathf.FloorToInt(PerimeterLength(half, corner) / feel.FoamSpacing));
            float radius = badgeRadius + 5;
            // Huy hiệu: thêm một cung bọt nửa trên để nó cũng bị trùm.
            int arc = badge ? Mathf.Max(2, Mathf.FloorToInt(Mathf.PI * radius / feel.FoamSpacing) + 1) : 0;
            if (foam.Length != around + arc) { foam = new Bit[around + arc]; }
            for (int i = 0; i < foam.Length; i++)
            {
                Vector2 at;
                if (i < around)
                {
                    at = bodyCentre + Perimeter(i / (float)around, half, corner);
                }
                else
                {
                    float angle = Mathf.PI * (i - around) / (arc - 1);
                    at = badgeCentre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                }

                at += new Vector2(Range(random, -8, 8), Range(random, -8, 8));
                // Nút bè ngang nên kéo hướng bay theo chiều dọc để vành nở thành hình bầu dục.
                var way = at - bodyCentre;
                way.y *= 2;
                way = way.normalized;
                float far = Range(random, feel.FoamTravel);
                foam[i] = new Bit
                {
                    From = at,
                    Travel = new Vector2(way.x * far, way.y * far * .75f),
                    Size = Range(random, feel.FoamSize.x, i % 2 == 1 ? feel.FoamSize.y : feel.FoamSize.y * .86f),
                    Born = Range(random, 0, .05f),
                    Life = Range(random, feel.FoamLife),
                    Phase = Range(random, 0, Mathf.PI * 2),
                    Cell = FirstBubbleCell + random.Next(2)
                };
            }
        }

        private void ScatterStars(System.Random random)
        {
            if (stars.Length != feel.StarCount) { stars = new Bit[feel.StarCount]; }
            Vector2 half = bodySize * .5f + Vector2.one * 6;
            for (int i = 0; i < stars.Length; i++)
            {
                var at = bodyCentre + Perimeter((float)random.NextDouble(), half, bodyCorner + 6);
                var way = at - bodyCentre;
                float angle = Mathf.Atan2(way.y * 2.1f, way.x) + Range(random, -.28f, .28f);
                float far = Mathf.Lerp(feel.StarTravel.x, feel.StarTravel.y, Mathf.Pow((float)random.NextDouble(), .75f));
                stars[i] = new Bit
                {
                    From = at,
                    Travel = new Vector2(Mathf.Cos(angle) * far, Mathf.Sin(angle) * far * .8f),
                    // Nhiều sao nhỏ, ít sao to.
                    Size = Mathf.Lerp(feel.StarSize.x, feel.StarSize.y, Mathf.Pow((float)random.NextDouble(), 1.6f)),
                    Born = Range(random, feel.StarDelay),
                    Life = Range(random, feel.StarLife),
                    Phase = Range(random, 0, Mathf.PI * 2),
                    Cell = FirstStarCell + random.Next(StarCells)
                };
            }
        }

        // Cục bọt phồng ra hơi lố, đứng che mép nút, rồi bay ra, nhỏ dần và đổi thành bong bóng trong.
        private void Foam(VertexHelper mesh, Vector2 origin, in Bit bit)
        {
            float grow = (age - feel.FoamSeconds - bit.Born) / feel.FoamGrowSeconds;
            if (grow <= 0) { return; }
            float u = Mathf.Max(0, (age - feel.FoamBurstSeconds - bit.Born) / bit.Life);
            if (u >= 1) { return; }
            float left = Mathf.Min(grow, 1) - 1;
            float swell = 1 + 2.2f * left * left * left + 1.2f * left * left;
            float go = 1 - Mathf.Pow(1 - u, 2.6f);
            var at = bit.From + bit.Travel * go;
            at.x += 11 * Mathf.Sin(bit.Phase + u * 7) * u;
            at.y += feel.FoamRise * u * u;
            float width = bit.Size * swell * (1 - .45f * u);
            float solid = Mathf.Max(0, 1 - Mathf.Max(0, u - .08f) / .3f);
            Quad(mesh, origin + at, width, 0, solid);
            Quad(mesh, origin + at, width, bit.Cell, (1 - solid) * Mathf.Min(1, (1 - u) * 1.8f));
        }

        private void Star(VertexHelper mesh, Vector2 origin, in Bit bit)
        {
            float u = (age - feel.StarSeconds - bit.Born) / bit.Life;
            if (u <= 0 || u >= 1) { return; }
            float go = 1 - Mathf.Pow(1 - u, 2.4f);
            var at = bit.From + bit.Travel * go;
            at.y -= 14 * u * u;
            float twinkle = .72f + .28f * Mathf.Sin(bit.Phase + age * 24);
            float alpha = Mathf.Min(u * 9, 1) * Mathf.Min(1, (1 - u) * 1.7f);
            Quad(mesh, origin + at, bit.Size * (1.15f - .55f * u) * twinkle, bit.Cell, alpha);
        }

        private void Quad(VertexHelper mesh, Vector2 at, float width, int cell, float alpha)
        {
            if (alpha <= .003f || width <= .5f) { return; }
            float half = width * CellFill * .5f;
            float left = cell % Columns / (float)Columns, right = left + 1f / Columns;
            // Hàng 0 của bảng nằm trên cùng ảnh, tức là phía v lớn.
            float top = 1 - cell / Columns / (float)Rows, bottom = top - 1f / Rows;
            Color tint = color;
            tint.a *= alpha;
            Color32 packed = tint;
            int first = mesh.currentVertCount;
            mesh.AddVert(new Vector3(at.x - half, at.y - half), packed, new Vector4(left, bottom));
            mesh.AddVert(new Vector3(at.x - half, at.y + half), packed, new Vector4(left, top));
            mesh.AddVert(new Vector3(at.x + half, at.y + half), packed, new Vector4(right, top));
            mesh.AddVert(new Vector3(at.x + half, at.y - half), packed, new Vector4(right, bottom));
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first + 2, first + 3, first);
        }

        private static float PerimeterLength(Vector2 half, float corner)
            => 4 * (half.x - corner) + 4 * (half.y - corner) + 2 * Mathf.PI * corner;

        // Điểm trên mép hình chữ nhật bo góc; along chạy 0..1, bắt đầu ở đầu trái cạnh trên, đi theo chiều kim đồng hồ.
        private static Vector2 Perimeter(float along, Vector2 half, float corner)
        {
            float wide = 2 * (half.x - corner), tall = 2 * (half.y - corner), bend = Mathf.PI * .5f * corner;
            float left = Mathf.Repeat(along, 1) * PerimeterLength(half, corner);
            var inner = half - Vector2.one * corner;
            // Bốn lượt giống nhau (cạnh rồi góc), mỗi lượt quay thêm 90 độ.
            for (int side = 0; side < 4; side++)
            {
                bool flat = side % 2 == 0;
                float edge = flat ? wide : tall;
                if (left <= edge)
                {
                    float step = left - edge * .5f;
                    if (side == 0) { return new Vector2(step, half.y); }
                    if (side == 1) { return new Vector2(half.x, -step); }
                    if (side == 2) { return new Vector2(-step, -half.y); }
                    return new Vector2(-half.x, step);
                }

                left -= edge;
                if (left <= bend)
                {
                    float angle = (90 - 90 * side) * Mathf.Deg2Rad - left / Mathf.Max(.01f, corner);
                    var centre = new Vector2(side < 2 ? inner.x : -inner.x, side == 0 || side == 3 ? inner.y : -inner.y);
                    return centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * corner;
                }

                left -= bend;
            }

            return new Vector2(-inner.x, half.y);
        }

        private static float Range(System.Random random, float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
        private static float Range(System.Random random, Vector2 range) => Range(random, range.x, range.y);
    }
}
