using System;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 040: gậy phép của Giải hộ: bay từ ô booster lên, vẫy, rồi "bụp" ở đầu sao. Popped = lúc xe được phép chạy;
    // cú bụp vẫn nở và tan tiếp sau đó. Hai Image tạo một lần rồi dùng lại, không chặn chạm.
    public sealed class WandShow : MonoBehaviour
    {
        // Núm cầm (góc dưới trái của ảnh) là tâm vẫy; sao nằm gần góc trên phải.
        private static readonly Vector2 Grip = new Vector2(.14f, .12f);
        private static readonly Vector2 Star = new Vector2(.7f, .72f);

        private FeelConfig feel;
        private Image wand, pop;
        private Func<bool> running;
        private Vector2 from, to, popAt;
        private float age;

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
            // Đặt núm cầm sao cho lúc đứng thẳng đầu sao nằm đúng điểm đích.
            to = popAt - (Star - Grip) * feel.WandSize;
            running = keepGoing;
            age = 0;
            Popped = false;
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

        private void Pose()
        {
            float fly = feel.WandFlySeconds, wave = feel.WandWaveSeconds;
            float size = feel.WandSize;
            if (age < fly)
            {
                float t = Mathf.SmoothStep(0, 1, age / fly);
                var at = Vector2.Lerp(from, to, t) + Vector2.up * (Mathf.Sin(t * Mathf.PI) * size * .4f);
                Place(wand, at, size * Mathf.Lerp(.4f, 1, t), 1, Mathf.Lerp(-40, 0, t));
                pop.enabled = false;
                return;
            }

            if (age < fly + wave)
            {
                // Hai nhịp vẫy.
                float t = (age - fly) / wave;
                Place(wand, to, size, 1, Mathf.Sin(t * Mathf.PI * 4) * feel.WandWaveDegrees);
                pop.enabled = false;
                return;
            }

            Popped = true;
            float burst = (age - fly - wave) / feel.WandPopSeconds;
            if (burst >= 1)
            {
                Stop();
                return;
            }

            Place(wand, to, size * (1 + .15f * Mathf.Sin(burst * Mathf.PI)), 1 - burst, 0);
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
