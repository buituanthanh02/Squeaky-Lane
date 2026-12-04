using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    public enum LoadStage { Appear, Fly, FlyAgain, Suck, Loaded }

    // 040: Đóng băng chọn trước "nạp đạn": biểu tượng hiện giữa màn trên nền tối có vầng sao, đứng một nhịp,
    // nền tan rồi nó bay loạn như bóng xì hơi, bị hút méo vào nút Đóng băng; tới nơi mới báo để bắn tia. Vẽ ảnh booster bằng một lưới ô để kéo méo được.
    public sealed class FreezeLoadShow : MaskableGraphic
    {
        private const int Cells = 10;

        private FeelConfig feel;
        private Sprite sprite;
        private RectTransform slot;
        private Func<bool> running;
        private Action arrived;
        private Action<LoadStage> staged;
        private LoadStage next;
        private GameObject backdrop;
        private Image dim, glow, rays;
        private Image[] stars;
        private Vector2 start, turn, hole;
        private Vector3 slotScale;
        private float age;
        // Mỗi lượt bốc lại: vòng lượn quay chiều nào, nghiêng bao nhiêu, rộng bao nhiêu, nhịp rung.
        private float side, tilt, reach, phase;
        private bool flying;

        public bool IsPlaying => flying || age >= 0;
        public override Texture mainTexture => sprite != null ? sprite.texture : s_WhiteTexture;

        public static FreezeLoadShow Create(RectTransform parent, FeelConfig feel)
        {
            // Nền tối và vầng sao nằm trước trong cùng cha để vẽ sau lưng biểu tượng.
            var back = UiNodes.FullArea(parent, "040 Freeze Backdrop");
            var rect = UiNodes.FullArea(parent, "040 Freeze Load", typeof(CanvasRenderer), typeof(FreezeLoadShow));
            var show = rect.GetComponent<FreezeLoadShow>();
            show.feel = feel;
            show.BuildBackdrop(back);
            show.raycastTarget = false;
            show.Stop();
            return show;
        }

        private void BuildBackdrop(RectTransform root)
        {
            backdrop = root.gameObject;
            dim = UiNodes.Picture(root, "Nền tối", null);
            dim.preserveAspect = false;
            // Chờm ra ngoài vùng an toàn để tối kín cả tai thỏ.
            UiNodes.Stretch(dim.rectTransform, 600);
            glow = UiNodes.Picture(root, "Quầng", feel.LoadHaloGlow);
            rays = UiNodes.Picture(root, "Tia", feel.LoadHaloRays);
            stars = new Image[feel.LoadHaloStar != null ? feel.LoadStarCount : 0];
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i] = UiNodes.Picture(root, "Sao", feel.LoadHaloStar);
            }

            glow.enabled = glow.sprite != null;
            rays.enabled = rays.sprite != null;
            backdrop.SetActive(false);
        }

        // strength 0..1: độ hiện của nền tối và vầng sao; pop: độ bung của vầng.
        private void PoseBackdrop(float strength, float pop)
        {
            backdrop.SetActive(strength > 0);
            if (strength <= 0)
            {
                return;
            }

            dim.color = new Color(.02f, .04f, .12f, feel.LoadDimAlpha * strength);
            float radius = feel.LoadStarRadius * pop;
            Set(glow, start, radius * 3.2f, new Color(.45f, .85f, 1, .85f * strength), 0);
            Set(rays, start, radius * 3.6f, new Color(1, 1, 1, .45f * strength), age * 35);
            for (int i = 0; i < stars.Length; i++)
            {
                float angle = (i / (float)stars.Length + age * .08f) * Mathf.PI * 2;
                var at = start + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                float twinkle = .8f + .2f * Mathf.Sin(age * 9 + i * 1.7f);
                // Xen kẽ sao to sao nhỏ cho vầng đỡ đều tăm tắp.
                float size = (i % 2 == 0 ? .52f : .36f) * radius * twinkle;
                Set(stars[i], at, size, new Color(1, .9f, .42f, strength), Mathf.Sin(age * 3 + i) * 18);
            }
        }

        private static void Set(Image image, Vector2 at, float size, Color tint, float degrees)
        {
            image.rectTransform.localPosition = at;
            image.rectTransform.sizeDelta = new Vector2(size, size);
            image.rectTransform.localRotation = Quaternion.Euler(0, 0, degrees);
            image.color = tint;
        }

        private float FlightStart => feel.LoadPopSeconds + feel.LoadHoldSeconds + feel.LoadDimFadeSeconds;

        // Báo từng đoạn đúng một lần, theo thứ tự, để bên ngoài phát tiếng.
        private void Announce(float end)
        {
            while (next <= LoadStage.Loaded)
            {
                float at = next == LoadStage.Appear ? 0
                    : next == LoadStage.Fly ? FlightStart
                    : next == LoadStage.FlyAgain ? FlightStart + feel.LoadFlightSeconds * .5f
                    : next == LoadStage.Suck ? FlightStart + feel.LoadFlightSeconds : end;
                if (age < at)
                {
                    return;
                }

                staged?.Invoke(next++);
            }
        }

        // keepGoing = false thì đứng tại chỗ (đang tạm dừng); onArrive gọi đúng một lần khi đã chui vào nút.
        public void Play(Sprite icon, RectTransform target, Func<bool> keepGoing, Action<LoadStage> onStage, Action onArrive)
        {
            Stop();
            sprite = icon;
            slot = target;
            slotScale = target.localScale;
            running = keepGoing;
            arrived = onArrive;
            staged = onStage;
            next = LoadStage.Appear;
            var space = rectTransform;
            start = space.rect.center;
            hole = space.InverseTransformPoint(target.TransformPoint(target.rect.center));
            side = UnityEngine.Random.value < .5f ? -1 : 1;
            tilt = UnityEngine.Random.Range(-.8f, .8f);
            reach = feel.LoadRadius * UnityEngine.Random.Range(.8f, 1.15f);
            phase = UnityEngine.Random.Range(0, Mathf.PI * 2);
            // Chỗ bóng hết hơi: chếch lên về một bên để cú hút xuống có đường cong.
            turn = start + new Vector2(UnityEngine.Random.Range(-.8f, .8f), UnityEngine.Random.Range(.2f, .8f)) * feel.LoadRadius;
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
            staged = null;
            enabled = false;
            if (backdrop != null)
            {
                backdrop.SetActive(false);
            }
        }

        private void Update()
        {
            if (!IsPlaying || running != null && !running())
            {
                return;
            }

            // Khung ngay sau khi nạp màn hay bị khựng; chặn bước để hoạt ảnh không nhảy cóc.
            age += Mathf.Min(Time.unscaledDeltaTime, .05f);
            float end = FlightStart + feel.LoadFlightSeconds + feel.LoadSuckSeconds;
            Announce(end);
            float fade = (age - feel.LoadPopSeconds - feel.LoadHoldSeconds) / feel.LoadDimFadeSeconds;
            float pop = Mathf.Clamp01(age / feel.LoadPopSeconds);
            PoseBackdrop(Mathf.Min(pop, 1 - Mathf.Clamp01(fade)), Mathf.Max(0, Ease.OutBack(pop, 1.2f)));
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

        // Đường bay xì hơi: lượn vòng có rung, từ giữa màn tới chỗ hết hơi; hình dạng đổi theo từng lượt.
        private Vector2 Balloon(float t)
        {
            float swell = Mathf.Sin(t * Mathf.PI);
            float angle = t * Mathf.PI * 2 * feel.LoadLoops;
            var loop = new Vector2(Mathf.Sin(angle) * side, 1 - Mathf.Cos(angle)) * (reach * swell);
            float cos = Mathf.Cos(tilt), sin = Mathf.Sin(tilt);
            loop = new Vector2(loop.x * cos - loop.y * sin, loop.x * sin + loop.y * cos);
            var shake = new Vector2(Mathf.Sin(t * 23 + phase), Mathf.Cos(t * 17 + phase * 2)) * (reach * .14f * swell);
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
            else if (time < FlightStart)
            {
                // Đứng giữa vầng sao, thở nhẹ.
                scale *= 1 + .04f * Mathf.Sin((time - feel.LoadPopSeconds) * 6);
            }
            else if ((time -= FlightStart) < feel.LoadFlightSeconds)
            {
                float t = time / feel.LoadFlightSeconds;
                center = Balloon(t);
                // Ảnh xoay đúng một vòng theo chiều lượn, không bám hướng bay để khỏi quay loạn vì rung.
                spin = -side * Mathf.PI * 2 * Mathf.SmoothStep(0, 1, t);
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
