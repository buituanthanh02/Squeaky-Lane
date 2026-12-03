using System;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 040: gậy phép của Giải hộ: bay từ ô booster lên, lượn một vòng, gõ xuống rồi "bụp" ở đầu sao, kéo theo dải cầu vồng. Popped = lúc xe được phép chạy;
    // cú bụp và dải vẫn tan tiếp sau đó. Hai Image tạo một lần rồi dùng lại, không chặn chạm.
    public sealed class WandShow : MonoBehaviour
    {
        // Khoảng lấy mẫu đường đi của đầu sao cho dải: dày để vòng tròn không gãy khúc.
        private const float TrailStep = .015f;

        // Núm cầm (góc dưới trái của ảnh) là tâm xoay; sao nằm gần góc trên phải.
        private static readonly Vector2 Grip = new Vector2(.14f, .12f);
        private static readonly Vector2 Star = new Vector2(.7f, .72f);

        private FeelConfig feel;
        private Image wand, pop;
        private Func<bool> running;
        private RainbowTrail trail;
        private Vector2 from, popAt;
        private float age, sampled;

        public bool Popped { get; private set; }

        public static WandShow Create(RectTransform parent, FeelConfig feel)
        {
            if (feel == null || feel.WandSprite == null || feel.WandPopSprite == null)
            {
                return null;
            }

            var root = new GameObject("040 Wand", typeof(RectTransform));
            root.layer = parent.gameObject.layer;
            var rect = (RectTransform)root.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var show = root.AddComponent<WandShow>();
            show.feel = feel;
            if (feel.WandTrailSprite != null)
            {
                var band = new GameObject("Cầu vồng", typeof(RectTransform), typeof(CanvasRenderer), typeof(RainbowTrail));
                band.layer = root.layer;
                var area = (RectTransform)band.transform;
                area.SetParent(rect, false);
                area.anchorMin = Vector2.zero;
                area.anchorMax = Vector2.one;
                area.offsetMin = area.offsetMax = Vector2.zero;
                show.trail = band.GetComponent<RainbowTrail>();
                show.trail.Setup(feel.WandTrailSprite.texture, feel.WandTrailWidth, feel.WandTrailSeconds);
            }

            show.wand = Child(rect, "Gậy", feel.WandSprite, Grip);
            show.pop = Child(rect, "Bụp", feel.WandPopSprite, new Vector2(.5f, .5f));
            show.Stop();
            return show;
        }

        private static Image Child(RectTransform parent, string name, Sprite sprite, Vector2 pivot)
        {
            var item = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            item.layer = parent.gameObject.layer;
            item.transform.SetParent(parent, false);
            var image = item.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            image.preserveAspect = true;
            image.rectTransform.pivot = pivot;
            return image;
        }

        // target là điểm trên màn hình (pixel) mà đầu sao tới khi bụp.
        public bool Play(RectTransform source, Vector2 target, Func<bool> keepGoing)
        {
            var space = (RectTransform)transform;
            var canvas = space.GetComponentInParent<Canvas>(true);
            var eye = canvas != null && canvas.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.rootCanvas.worldCamera : null;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(space, target, eye, out popAt))
            {
                return false;
            }

            transform.SetAsLastSibling();
            from = space.InverseTransformPoint(source.TransformPoint(source.rect.center));
            running = keepGoing;
            age = sampled = 0;
            Popped = false;
            if (trail != null)
            {
                trail.Clear();
            }

            gameObject.SetActive(true);
            Pose();
            return true;
        }

        public void Stop()
        {
            Popped = true;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (running != null && !running())
            {
                return;
            }

            // Khựng khung thì không nhảy cóc qua đoạn vẫy.
            age += Mathf.Min(Time.unscaledDeltaTime, .05f);
            Pose();
        }

        private float PopTime => feel.WandFlySeconds + feel.WandLoopSeconds + feel.WandStrikeSeconds;

        // Đầu sao, góc và cỡ của gậy tại một thời điểm; popAt là chỗ gõ xuống.
        private void Path(float time, out Vector2 star, out float angle, out float scale)
        {
            float fly = feel.WandFlySeconds, loop = feel.WandLoopSeconds, radius = feel.WandLoopRadius;
            var centre = popAt + Vector2.up * (radius * .4f);
            var top = centre + Vector2.up * radius;
            scale = 1;
            if (time < fly)
            {
                // Bay lên từ ô booster tới đỉnh vòng, tới nơi đang hướng sang trái để nối vào vòng lượn.
                float t = Mathf.SmoothStep(0, 1, time / fly);
                var bend = top + Vector2.right * radius * 1.4f;
                float u = 1 - t;
                star = u * u * from + 2 * u * t * bend + t * t * top;
                angle = Mathf.Lerp(-40, 0, t);
                scale = Mathf.Lerp(.4f, 1, t);
                return;
            }

            if (time < fly + loop)
            {
                float t = (time - fly) / loop;
                float turn = (90 + 360 * t) * Mathf.Deg2Rad;
                star = centre + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * radius;
                // Cuối vòng thì ngả ra sau lấy đà.
                angle = Mathf.Sin(t * Mathf.PI * 2) * 22 + 35 * Mathf.SmoothStep(0, 1, (t - .75f) * 4);
                return;
            }

            float strike = Mathf.Clamp01((time - fly - loop) / Mathf.Max(.01f, feel.WandStrikeSeconds));
            float fall = strike * strike;
            // Gõ theo đường cong tiếp từ hướng đang lượn (sang trái), để gậy và dải không gãy góc.
            var swing = top + Vector2.left * radius * .8f;
            float rest = 1 - fall;
            star = rest * rest * top + 2 * rest * fall * swing + fall * fall * popAt;
            angle = Mathf.Lerp(35, -30, fall);
        }

        private void Pose()
        {
            float hit = PopTime;
            float size = feel.WandSize;
            if (trail != null)
            {
                while (sampled < Mathf.Min(age, hit))
                {
                    sampled = Mathf.Min(sampled + TrailStep, Mathf.Min(age, hit));
                    Path(sampled, out var mark, out _, out _);
                    trail.Add(mark, sampled);
                }

                trail.Advance(age);
            }

            float burst = (age - hit) / feel.WandPopSeconds;
            Path(Mathf.Min(age, hit), out var star, out var angle, out var scale);
            float wide = size * scale;
            // Ảnh xoay quanh núm cầm: đặt núm sao cho đầu sao nằm đúng trên đường bay.
            Vector2 grip = star - (Vector2)(Quaternion.Euler(0, 0, angle) * ((Star - Grip) * wide));
            if (burst < 0)
            {
                Place(wand, grip, wide, 1, angle);
                pop.enabled = false;
                return;
            }

            Popped = true;
            if (burst >= 1)
            {
                wand.enabled = pop.enabled = false;
                if (trail == null || trail.IsEmpty)
                {
                    Stop();
                }

                return;
            }

            Place(wand, grip, wide, 1 - burst, angle);
            Place(pop, popAt, feel.WandPopSize * Mathf.Lerp(.3f, 1, Ease.OutCubic(burst)), 1 - burst * burst, burst * 30);
        }

        private static void Place(Image image, Vector2 at, float size, float alpha, float angle)
        {
            image.enabled = true;
            var rect = image.rectTransform;
            rect.localPosition = new Vector3(at.x, at.y, 0);
            rect.sizeDelta = new Vector2(size, size);
            rect.localRotation = Quaternion.Euler(0, 0, angle);
            image.color = new Color(1, 1, 1, Mathf.Clamp01(alpha));
        }
    }
}
