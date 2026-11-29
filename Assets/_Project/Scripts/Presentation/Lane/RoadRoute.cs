using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 029: đường một lối ra. Đường bao quanh bãi, hai nhánh trái và phải gặp nhau giữa cạnh trên rồi đi thẳng lên.
    // Toạ độ (x, z) theo BoardView, đơn vị ô. Khoảng cách `d` đo từ giữa cạnh dưới (d = 0) tới cuối đường ra (d = Length);
    // hai nhánh đối xứng nên cùng độ dài.
    public sealed class RoadRoute
    {
        private const float Quarter = Mathf.PI * .5f;
        private readonly float a, b, c, d, e, f, g;

        // Nửa bề rộng và nửa chiều sâu của tim đường.
        public float HalfX { get; }
        public float HalfZ { get; }
        public float Corner { get; }
        public float ExitRadius { get; }
        public float Length { get; }
        // Đoạn cuối chung cho hai nhánh (cua vào đường ra và đoạn thẳng đi lên).
        public float MergeLength => f + g;

        public RoadRoute(float boardHalfX, float boardHalfZ, float offset, float corner, float exitRadius, float exitLength)
        {
            HalfX = boardHalfX + offset;
            HalfZ = boardHalfZ + offset;
            Corner = Mathf.Clamp(corner, .05f, Mathf.Min(HalfX, HalfZ) * .5f);
            ExitRadius = Mathf.Clamp(exitRadius, .05f, HalfX - Corner);
            a = HalfX - Corner;
            b = Corner * Quarter;
            c = 2 * (HalfZ - Corner);
            d = Corner * Quarter;
            e = HalfX - Corner - ExitRadius;
            f = ExitRadius * Quarter;
            g = Mathf.Max(.1f, exitLength - ExitRadius);
            Length = a + b + c + d + e + f + g;
        }

        // Nhánh phải = +1, nhánh trái = -1.
        public static int SideOf(float x) => x >= -.001f ? 1 : -1;

        // Vị trí và hướng chạy tại khoảng cách `distance` trên nhánh `side`.
        public Vector2 Point(int side, float distance, out Vector2 heading)
        {
            float t = Mathf.Clamp(distance, 0, Length);
            Vector2 p;
            if (t <= a) { p = new Vector2(t, -HalfZ); heading = Vector2.right; }
            else if ((t -= a) <= b) { p = Arc(new Vector2(HalfX - Corner, -HalfZ + Corner), Corner, -Quarter + t / Corner, 1, out heading); }
            else if ((t -= b) <= c) { p = new Vector2(HalfX, -HalfZ + Corner + t); heading = Vector2.up; }
            else if ((t -= c) <= d) { p = Arc(new Vector2(HalfX - Corner, HalfZ - Corner), Corner, t / Corner, 1, out heading); }
            else if ((t -= d) <= e) { p = new Vector2(HalfX - Corner - t, HalfZ); heading = Vector2.left; }
            // Cua từ hướng sang trái thành hướng đi lên: tâm nằm phía trên, đi theo chiều kim đồng hồ.
            else if ((t -= e) <= f) { p = Arc(new Vector2(ExitRadius, HalfZ + ExitRadius), ExitRadius, -Quarter - t / ExitRadius, -1, out heading); }
            else { t -= f; p = new Vector2(0, HalfZ + ExitRadius + t); heading = Vector2.up; }

            p.x *= side;
            heading.x *= side;
            return p;
        }

        private static Vector2 Arc(Vector2 centre, float radius, float angle, int turn, out Vector2 heading)
        {
            var out_ = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            heading = new Vector2(-out_.y, out_.x) * turn;
            return centre + out_ * radius;
        }

        // Khoảng cách trên nhánh gần điểm đã cho nhất (dò đều; chỉ gọi khi một xe nhập đường).
        public float Nearest(int side, Vector2 point)
        {
            const float Step = .04f;
            float best = 0, bestGap = float.MaxValue;
            for (float t = 0; t <= Length; t += Step)
            {
                float gap = (Point(side, t, out _) - point).sqrMagnitude;
                if (gap < bestGap) { bestGap = gap; best = t; }
            }

            return best;
        }
    }
}
