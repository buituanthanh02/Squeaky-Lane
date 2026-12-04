using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 040: Đóng băng chọn trước "nạp đạn": biểu tượng hiện giữa màn, bay loạn như bóng xì hơi, rồi bị hút
    // méo vào nút Đóng băng; tới nơi mới báo để bắn tia. Vẽ ảnh booster bằng một lưới ô để kéo méo được.
    public sealed class FreezeLoadShow : MaskableGraphic
    {
        private const int Cells = 10;

        private FeelConfig feel;
        private Sprite sprite;
        private RectTransform slot;
        private Func<bool> running;
        private Action arrived;
        private Vector2 start, turn, hole;
        private Vector3 slotScale;
        private float age;
        private bool flying;

        public bool IsPlaying => flying || age >= 0;
        public override Texture mainTexture => sprite != null ? sprite.texture : s_WhiteTexture;

        public static FreezeLoadShow Create(RectTransform parent, FeelConfig feel)
        {
            var rect = UiNodes.FullArea(parent, "040 Freeze Load", typeof(CanvasRenderer), typeof(FreezeLoadShow));
            var show = rect.GetComponent<FreezeLoadShow>();
            show.feel = feel;
            show.raycastTarget = false;
            show.Stop();
            return show;
        }

        // keepGoing = false thì đứng tại chỗ (đang tạm dừng); onArrive gọi đúng một lần khi đã chui vào nút.
        public void Play(Sprite icon, RectTransform target, Func<bool> keepGoing, Action onArrive)
        {
            Stop();
            sprite = icon;
            slot = target;
            slotScale = target.localScale;
            running = keepGoing;
            arrived = onArrive;
            var space = rectTransform;
            start = space.rect.center;
            hole = space.InverseTransformPoint(target.TransformPoint(target.rect.center));
            // Chỗ bóng hết hơi: hơi chếch lên về một bên để cú hút xuống có đường cong.
            turn = start + new Vector2(feel.LoadRadius * .45f, feel.LoadRadius * .55f);
            age = 0;
            flying = true;
            enabled = true;
            SetAllDirty();
        }

        public void Stop()
        {
            if (age >= 0 && slot != null)
            {
                slot.localScale = slotScale;
            }

            flying = false;
            age = -1;
            arrived = null;
            enabled = false;
        }

        private void Update()
        {
            if (!IsPlaying || running != null && !running())
            {
                return;
            }

            age += Time.unscaledDeltaTime;
            float end = feel.LoadPopSeconds + feel.LoadFlightSeconds + feel.LoadSuckSeconds;
            if (flying && age >= end)
            {
                flying = false;
                var done = arrived;
                arrived = null;
                done?.Invoke();
            }

            // Nút nảy một nhịp khi "đạn" đã nạp.
            float punch = (age - end) / feel.LoadPunchSeconds;
            if (punch >= 1)
            {
                Stop();
                return;
            }

            if (punch > 0 && slot != null)
            {
                slot.localScale = slotScale * (1 + feel.LoadPunchScale * Mathf.Sin(punch * Mathf.PI));
            }

            SetVerticesDirty();
        }

        // Đường bay xì hơi: lượn hai vòng, rung nhanh, từ giữa màn tới chỗ hết hơi.
        private Vector2 Balloon(float t)
        {
            float swell = Mathf.Sin(t * Mathf.PI);
            float angle = t * Mathf.PI * 2 * feel.LoadLoops;
            var loop = new Vector2(Mathf.Sin(angle), 1 - Mathf.Cos(angle)) * (feel.LoadRadius * swell);
            var shake = new Vector2(Mathf.Sin(t * 47), Mathf.Cos(t * 31)) * (feel.LoadRadius * .12f * swell);
            return Vector2.Lerp(start, turn, Mathf.SmoothStep(0, 1, t)) + loop + shake;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (!flying || sprite == null)
            {
                return;
            }

            var center = start;
            var scale = Vector2.one;
            float spin = 0, suck = 0;
            float time = age;
            if (time < feel.LoadPopSeconds)
            {
                scale *= Mathf.Max(0, Ease.OutBack(time / feel.LoadPopSeconds, 1.7f));
            }
            else if ((time -= feel.LoadPopSeconds) < feel.LoadFlightSeconds)
            {
                float t = time / feel.LoadFlightSeconds;
                center = Balloon(t);
                var heading = Balloon(Mathf.Min(1, t + .02f)) - Balloon(Mathf.Max(0, t - .02f));
                // Đầu ảnh chúi theo hướng bay; vào và ra thì xoay dần để không giật.
                spin = (Mathf.Atan2(heading.y, heading.x) - Mathf.PI * .5f) * Mathf.Clamp01(Mathf.Sin(t * Mathf.PI) * 3);
                float squash = Mathf.Sin(t * 60) * .12f * Mathf.Sin(t * Mathf.PI);
                scale = new Vector2(1 - squash, 1 + squash) * Mathf.Lerp(1, .8f, t);
            }
            else
            {
                suck = Mathf.Clamp01((time - feel.LoadFlightSeconds) / feel.LoadSuckSeconds);
                center = turn;
                scale *= .8f;
            }

            var uv = DataUtility.GetOuterUV(sprite);
            float size = feel.LoadSize;
            float cos = Mathf.Cos(spin), sin = Mathf.Sin(spin);
            var toHole = hole - center;
            var axis = toHole.sqrMagnitude > .01f ? toHole.normalized : Vector2.down;
            Color32 tint = color;
            for (int y = 0; y <= Cells; y++)
            {
                for (int x = 0; x <= Cells; x++)
                {
                    float u = x / (float)Cells, v = y / (float)Cells;
                    var local = new Vector2((u - .5f) * scale.x, (v - .5f) * scale.y) * size;
                    var point = center + new Vector2(local.x * cos - local.y * sin, local.x * sin + local.y * cos);
                    if (suck > 0)
                    {
                        // Phần gần lỗ bị kéo đi trước, phần xa theo sau: ảnh giãn thành đuôi rồi thắt vào lỗ.
                        float far = .5f - Vector2.Dot(point - center, axis) / (size * 1.2f);
                        float pull = Mathf.Clamp01(suck * 1.8f - Mathf.Clamp01(far) * .8f);
                        pull *= pull;
                        var side = point - center - axis * Vector2.Dot(point - center, axis);
                        point = Vector2.Lerp(point - side * Mathf.Clamp01(suck * 1.6f) * .55f, hole, pull);
                    }

                    mesh.AddVert(point, tint, new Vector2(Mathf.Lerp(uv.x, uv.z, u), Mathf.Lerp(uv.y, uv.w, v)));
                }
            }

            int row = Cells + 1;
            for (int y = 0; y < Cells; y++)
            {
                for (int x = 0; x < Cells; x++)
                {
                    int i = y * row + x;
                    mesh.AddTriangle(i, i + row, i + row + 1);
                    mesh.AddTriangle(i, i + row + 1, i + 1);
                }
            }
        }
    }
}
