using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 029: pháo thắng bắn từ đáy giữa màn: dải sáng dài vút lên và mảnh giấy mỏng bung ra rồi rơi chậm.
    // Tất cả nằm trong một lưới duy nhất, tính lại theo tuổi của màn trình diễn: không tạo object cho từng mảnh,
    // không cấp phát mỗi frame, cùng một tuổi luôn ra cùng một hình.
    // Graphic không tự thêm CanvasRenderer; thiếu nó thì lưới dựng xong nhưng không có gì được vẽ.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class WinBurst : MaskableGraphic
    {
        private const float Drag = 3.2f, FadeTail = .35f;
        // Một dải sáng: sống bao lâu, đầu bay hết đường trong bao lâu, đuôi đuổi theo trễ bao lâu.
        private const float StreakLife = .75f, StreakRise = .6f, StreakLag = .12f;
        private const int StreakSteps = 8;
        // Phát ra từ dưới mép màn một đoạn để không thấy điểm xuất phát.
        private const float Sink = 80;

        private UiTheme theme;
        private FeelConfig feel;
        private float age;

        public void Configure(UiTheme art, FeelConfig settings)
        {
            theme = art;
            feel = settings;
            raycastTarget = false;
        }

        public void Show(float seconds)
        {
            age = seconds;
            SetVerticesDirty();
        }

        // Đợt sau thưa bằng nửa đợt trước (làm tròn lên): 10, 5, 3 dải; 180, 90, 45 mảnh.
        public static int WaveCount(int first, int wave) => Mathf.CeilToInt(first / (float)(1 << wave));

        protected override void OnPopulateMesh(VertexHelper mesh) => Fill(mesh);

        // Tách khỏi OnPopulateMesh để test đọc được lưới mà không cần Canvas vẽ.
        public void Fill(VertexHelper mesh)
        {
            mesh.Clear();
            if (theme == null || feel == null || age >= feel.WinShowSeconds) { return; }
            var area = rectTransform.rect;
            int index = 0;
            for (int wave = 0; wave < feel.WinConfettiVolleys; wave++)
            {
                float start = WinShowTimeline.VolleyStart(feel, wave);
                for (int i = 0; i < WaveCount(theme.WinStreamerCount, wave); i++) { Streak(mesh, area, start, index++, i); }
            }

            for (int wave = 0; wave < feel.WinConfettiVolleys; wave++)
            {
                float start = WinShowTimeline.VolleyStart(feel, wave);
                for (int i = 0; i < WaveCount(theme.WinSliverCount, wave); i++) { Sliver(mesh, area, start, index++, i); }
            }
        }

        // Số giả ngẫu nhiên cố định theo mảnh và kênh: lần nào bắn cũng đẹp như nhau.
        private static float Chance(int index, int channel)
            => Mathf.Repeat(Mathf.Sin((index + 1) * 12.9898f + channel * 78.233f) * 43758.547f, 1);

        private void Streak(VertexHelper mesh, Rect area, float start, int index, int order)
        {
            float t = age - start - Chance(index, 0) * .16f;
            if (t <= 0 || t > StreakLife) { return; }
            var origin = new Vector2(area.center.x + (Chance(index, 1) - .5f) * .34f * area.width, area.yMin - Sink);
            float angle = (90 + (Chance(index, 2) - .5f) * 26) * Mathf.Deg2Rad;
            float reach = area.height * Mathf.Lerp(.95f, 1.3f, Chance(index, 3));
            float head = reach * EaseOut(t / StreakRise), tail = reach * EaseOut((t - StreakLag) / StreakRise);
            if (head - tail < 4) { return; }
            var along = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            var across = new Vector2(-along.y, along.x);
            var tint = theme.WinStreamerColor(order);
            float alpha = Mathf.Clamp01((StreakLife - t) / .18f);
            float half = theme.WinStreamerWidth * .5f;
            // Quầng sáng mềm: ba đỉnh ngang, hai mép trong suốt. Lõi đặc vẽ đè lên.
            Ribbon(mesh, origin, along, across, tail, head, half * 3.4f, tint, alpha * .45f, true);
            Ribbon(mesh, origin, along, across, tail, head, half, Color.Lerp(tint, Color.white, .18f), alpha, false);
            Spark(mesh, origin + along * head, half * 4.2f, Color.Lerp(tint, Color.white, .55f), alpha * .85f);
        }

        private static void Ribbon(VertexHelper mesh, Vector2 origin, Vector2 along, Vector2 across, float tail, float head,
            float half, Color tint, float alpha, bool soft)
        {
            int first = mesh.currentVertCount, columns = soft ? 3 : 2;
            for (int k = 0; k <= StreakSteps; k++)
            {
                // Đuôi mảnh và nhạt, đầu dày và rõ.
                float u = k / (float)StreakSteps;
                var at = origin + along * Mathf.Lerp(tail, head, u);
                var side = across * (half * (.2f + .8f * u));
                var colour = Fade(tint, alpha * (.15f + .85f * u));
                if (soft)
                {
                    Add(mesh, at - side, Fade(tint, 0));
                    Add(mesh, at, colour);
                    Add(mesh, at + side, Fade(tint, 0));
                }
                else
                {
                    Add(mesh, at - side, colour);
                    Add(mesh, at + side, colour);
                }
            }

            for (int k = 0; k < StreakSteps; k++)
            {
                for (int c = 0; c < columns - 1; c++)
                {
                    int a = first + k * columns + c, b = a + columns;
                    mesh.AddTriangle(a, b, b + 1);
                    mesh.AddTriangle(b + 1, a + 1, a);
                }
            }
        }

        // Đốm sáng ở đầu dải: giữa đặc, viền trong suốt.
        private static void Spark(VertexHelper mesh, Vector2 at, float radius, Color tint, float alpha)
        {
            int first = mesh.currentVertCount;
            Add(mesh, at, Fade(tint, alpha));
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI / 4;
                Add(mesh, at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius, Fade(tint, 0));
            }

            for (int k = 0; k < 8; k++) { mesh.AddTriangle(first, first + 1 + (k + 1) % 8, first + 1 + k); }
        }

        private void Sliver(VertexHelper mesh, Rect area, float start, int index, int order)
        {
            float t = age - start - Chance(index, 0) * .1f;
            if (t <= 0) { return; }
            var origin = new Vector2(area.center.x + (Chance(index, 1) - .5f) * .24f * area.width, area.yMin - Sink);
            float angle = Mathf.Lerp(58, 122, Chance(index, 2)) * Mathf.Deg2Rad;
            float reach = area.height * theme.WinConfettiRise * Mathf.Lerp(.33f, 1, Chance(index, 3));
            float fall = theme.WinConfettiFall * Mathf.Lerp(.7f, 1.25f, Chance(index, 4));
            var velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (reach * Drag);
            var at = origin + WinShowTimeline.Flight(velocity, fall, Drag, t);
            float phase = Chance(index, 5) * Mathf.PI * 2;
            at.x += Mathf.Sin(t * 5 + phase) * .022f * area.width * Mathf.Clamp01(t);
            // Lật mảnh giấy: bề ngang co giãn theo cos, mặt sau tối hơn.
            float flip = Mathf.Cos(t * Mathf.Lerp(5, 13, Chance(index, 6)) + phase);
            float turn = phase + t * Mathf.Lerp(-5, 5, Chance(index, 7));
            var length = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * (theme.WinConfettiSize * .5f * Mathf.Clamp01(t * 8));
            var width = new Vector2(-Mathf.Sin(turn), Mathf.Cos(turn)) * (theme.WinSliverWidth * .5f * Mathf.Max(.25f, Mathf.Abs(flip)));
            var tint = theme.WinConfettiColor(order);
            if (flip < 0) { tint = new Color(tint.r * .7f, tint.g * .7f, tint.b * .7f, tint.a); }
            var colour = Fade(tint, Mathf.Clamp01((feel.WinShowSeconds - age) / FadeTail));
            int first = mesh.currentVertCount;
            Add(mesh, at - length - width, colour);
            Add(mesh, at - length + width, colour);
            Add(mesh, at + length + width, colour);
            Add(mesh, at + length - width, colour);
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first + 2, first + 3, first);
        }

        private static float EaseOut(float t)
        {
            float left = 1 - Mathf.Clamp01(t);
            return 1 - left * left;
        }

        private static Color Fade(Color tint, float alpha)
        {
            tint.a *= alpha;
            return tint;
        }

        private static void Add(VertexHelper mesh, Vector2 at, Color colour) => mesh.AddVert(at, colour, Vector4.zero);
    }
}
