using TMPro;
using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 036-e: số giây bị Hoàn tác trừ ("−5s") bay từ chỗ xe vừa lùi lên đồng hồ rồi đồng hồ nảy một cái.
    // Chữ là bản sao của chữ đồng hồ (cùng font), tạo một lần rồi bật tắt. Class thường, GameBootstrap gọi Tick mỗi khung.
    public sealed class UndoCostView
    {
        // Phần cuối quãng bay dành cho đồng hồ nảy.
        private const float FlightPortion = .75f, ClockPop = .14f;

        private readonly RectTransform clock;
        private readonly FeelConfig feel;
        private TMP_Text label, time;
        // Khung đồng hồ (cha của chữ giờ): nảy khi số tới nơi.
        private RectTransform pill;
        private Vector3 start, end, clockScale;
        private float age = -1, baseSize = 1;

        public UndoCostView(RectTransform clock, FeelConfig feel)
        {
            this.clock = clock;
            this.feel = feel;
        }

        public void Play(Vector2 screenStart, string text)
        {
            if (clock == null || feel == null || !Build())
            {
                return;
            }

            Hide();
            label.text = text;
            label.color = feel.UndoPenaltyColor;
            // Canvas dạng phủ màn hình: tọa độ thế giới của RectTransform là tọa độ màn hình.
            start = screenStart;
            end = time.rectTransform.TransformPoint(time.rectTransform.rect.center);
            clockScale = pill.localScale;
            age = 0;
            label.gameObject.SetActive(true);
            Pose(0);
        }

        public void Hide()
        {
            if (age >= 0 && pill != null)
            {
                pill.localScale = clockScale;
            }

            age = -1;
            if (label != null)
            {
                label.gameObject.SetActive(false);
            }
        }

        public void Tick(float deltaTime)
        {
            if (age < 0)
            {
                return;
            }

            age += deltaTime;
            float t = age / Mathf.Max(.05f, feel.UndoPenaltySeconds);
            if (t >= 1)
            {
                Hide();
                return;
            }

            Pose(t);
        }

        private void Pose(float t)
        {
            if (t < FlightPortion)
            {
                float u = t / FlightPortion;
                // Bật lên tại chỗ, đứng một nhịp cho đọc kịp rồi lao nhanh dần lên đồng hồ.
                float fly = Mathf.Clamp01((u - .3f) / .7f);
                label.transform.position = Vector3.Lerp(start, end, fly * fly);
                float pop = Ease.OutBack(Mathf.Clamp01(u / .25f));
                label.transform.localScale = Vector3.one * (baseSize * feel.UndoPenaltyScale * pop * Mathf.Lerp(1, .6f, fly));
                return;
            }

            label.gameObject.SetActive(false);
            pill.localScale = clockScale * (1 + ClockPop * Mathf.Sin((t - FlightPortion) / (1 - FlightPortion) * Mathf.PI));
        }

        private bool Build()
        {
            if (label != null)
            {
                return true;
            }

            // clock là phần tô của đồng hồ; chữ giờ nằm cạnh nó, nên dò lên các cha tới khi thấy chữ.
            for (Transform node = clock; node != null && time == null; node = node.parent)
            {
                time = node.GetComponentInChildren<TMP_Text>(true);
            }

            var canvas = clock.GetComponentInParent<Canvas>();
            if (time == null || canvas == null)
            {
                return false;
            }

            pill = (RectTransform)time.transform.parent;
            label = Object.Instantiate(time, canvas.rootCanvas.transform);
            label.name = "036 Undo Cost";
            label.raycastTarget = false;
            label.alignment = TextAlignmentOptions.Center;
            label.enableWordWrapping = false;
            label.overflowMode = TextOverflowModes.Overflow;
            var rect = label.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(320, 120);
            baseSize = 1;
            label.gameObject.SetActive(false);
            return true;
        }
    }
}
