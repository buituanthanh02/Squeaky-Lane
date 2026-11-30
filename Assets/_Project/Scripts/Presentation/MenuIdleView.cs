using System;
using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    public sealed class MenuIdleView : MonoBehaviour
    {
        [Serializable]
        private struct Bubble
        {
            [Tooltip("Image có Raycast Target tắt. Đặt ở điểm bắt đầu bay.")]
            public Image Image;
            [Tooltip("Độ lệch pha ban đầu, tính theo một chu kỳ.")]
            [Range(0f, 1f)] public float Phase;
        }

        [SerializeField, Tooltip("CanvasGroup của 016 MainMenu, nếu trang chủ chỉ ẩn bằng alpha.")]
        private CanvasGroup menuVisibility;
        [SerializeField, Tooltip("Nhóm xe chứa thân, tròng và mí. Bóng xe là phần tử cùng cấp.")]
        private RectTransform car;
        [SerializeField, Tooltip("RectTransform của lớp tròng, con của kính có Mask.")]
        private RectTransform iris;
        [SerializeField, Tooltip("Mí hồng. Image Filled, Vertical, Top.")]
        private Image lid;
        [SerializeField, Tooltip("Nhóm con của 021 Logo, giữ nguyên RectTransform mà MenuPager đang dời.")]
        private RectTransform logo;
        [SerializeField, Tooltip("Các bong bóng dùng chung nhịp; mỗi ảnh lệch pha.")]
        private Bubble[] bubbles = Array.Empty<Bubble>();

        [SerializeField, Min(.01f), Tooltip("Số giây giữ ở mỗi tư thế xe.")]
        private float poseHoldSeconds = 1f;
        [SerializeField, Min(.01f), Tooltip("Số giây nhích giữa hai tư thế.")]
        private float poseMoveSeconds = .1f;
        [SerializeField, Min(0f), Tooltip("Độ nhún lên/xuống, tính theo đơn vị Canvas.")]
        private float carLift = 7.62f;

        [SerializeField, Min(.05f), Tooltip("Số giây giữa hai lần đổi hướng nhìn.")]
        private float gazeBeatSeconds = 1.15f;
        [SerializeField, Min(.01f), Tooltip("Số giây để tròng trượt sang hướng mới.")]
        private float gazeMoveSeconds = .13f;
        [SerializeField, Min(0f), Tooltip("Độ liếc sang mỗi bên, tính theo đơn vị Canvas.")]
        private float gazeTravel = 6.5f;
        [SerializeField, Min(.25f), Tooltip("Số giây giữa hai lần chớp mắt.")]
        private float blinkIntervalSeconds = 2.4f;
        [SerializeField, Min(0f), Tooltip("Thời điểm bắt đầu chớp lần đầu, tính bằng giây.")]
        private float firstBlinkSeconds = 1.55f;
        [SerializeField, Min(.01f), Tooltip("Số giây để mí khép.")]
        private float blinkCloseSeconds = .055f;
        [SerializeField, Min(0f), Tooltip("Số giây giữ mí khép.")]
        private float blinkHoldSeconds = .035f;
        [SerializeField, Min(.01f), Tooltip("Số giây để mí mở.")]
        private float blinkOpenSeconds = .09f;

        [SerializeField, Min(.05f), Tooltip("Chu kỳ logo trôi lên xuống, tính bằng giây.")]
        private float logoPeriodSeconds = 4.6f;
        [SerializeField, Min(0f), Tooltip("Độ trôi của logo, tính theo đơn vị Canvas.")]
        private float logoLift = 4.6f;
        [SerializeField, Min(.05f), Tooltip("Số giây một bong bóng bay từ đầu đến cuối.")]
        private float bubblePeriodSeconds = 4.8f;
        [SerializeField, Min(0f), Tooltip("Quãng bong bóng bay lên, tính theo đơn vị Canvas.")]
        private float bubbleRise = 166f;
        [SerializeField, Min(0f), Tooltip("Độ lắc ngang của bong bóng, tính theo đơn vị Canvas.")]
        private float bubbleSway = 13f;
        [SerializeField, Range(.01f, .5f), Tooltip("Phần đầu và cuối chu kỳ dùng để hiện/tan.")]
        private float bubbleFadeFraction = .2f;
        [SerializeField, Range(0f, 1f), Tooltip("Alpha cao nhất của bong bóng, nhân với alpha đã đặt trên Image.")]
        private float bubbleOpacity = .68f;

        private Vector2 carHome, irisHome, logoHome;
        private Vector2[] bubbleHomes;
        private Color[] bubbleColors;
        private float poseAge, gazeAge, blinkAge, logoAge, bubbleAge;
        private bool initialized;
        private bool homePage = true;

        private void Awake()
        {
            if (car != null) { carHome = car.anchoredPosition; }
            if (iris != null) { irisHome = iris.anchoredPosition; }
            if (logo != null) { logoHome = logo.anchoredPosition; }
            bubbleHomes = new Vector2[bubbles.Length];
            bubbleColors = new Color[bubbles.Length];

            for (int i = 0; i < bubbles.Length; i++)
            {
                Image bubble = bubbles[i].Image;
                if (bubble != null)
                {
                    bubbleHomes[i] = bubble.rectTransform.anchoredPosition;
                    bubbleColors[i] = bubble.color;
                }
            }

            blinkAge = -firstBlinkSeconds;
            initialized = true;
        }

        private void OnEnable()
        {
            Advance(0f);
        }

        // Gọi từ MenuPager.PageChanged để trang ngoài màn hình không cập nhật UI.
        public void SetHomePage(bool visible)
        {
            homePage = visible;
        }

        private void Update()
        {
            Advance(Time.unscaledDeltaTime);
        }

        public void Advance(float seconds)
        {
            if (!initialized || !homePage || (menuVisibility != null && menuVisibility.alpha <= 0f))
            {
                return;
            }

            float dt = Mathf.Max(0f, seconds);
            float poseBeat = poseHoldSeconds + poseMoveSeconds;
            poseAge = Mathf.Repeat(poseAge + dt, poseBeat * 3f);
            if (car != null)
            {
                float pose = Step(poseAge, poseBeat, poseMoveSeconds, 3);
                car.anchoredPosition = carHome + Vector2.up * (carLift * pose);
            }

            gazeAge = Mathf.Repeat(gazeAge + dt, gazeBeatSeconds * 4f);
            if (iris != null)
            {
                float gaze = Step(gazeAge, gazeBeatSeconds, gazeMoveSeconds, 4);
                iris.anchoredPosition = irisHome + Vector2.right * (gazeTravel * gaze);
            }

            float blinkDuration = blinkCloseSeconds + blinkHoldSeconds + blinkOpenSeconds;
            blinkAge += dt;
            if (blinkAge >= blinkIntervalSeconds)
            {
                blinkAge = Mathf.Repeat(blinkAge, blinkIntervalSeconds);
            }

            if (lid != null)
            {
                float closed = Mathf.Min(blinkAge / blinkCloseSeconds, (blinkDuration - blinkAge) / blinkOpenSeconds);
                lid.fillAmount = Mathf.Clamp01(closed);
                lid.enabled = lid.fillAmount > 0f;
            }

            logoAge = Mathf.Repeat(logoAge + dt, logoPeriodSeconds);
            if (logo != null)
            {
                float wave = Mathf.Sin(logoAge / logoPeriodSeconds * Mathf.PI * 2f);
                logo.anchoredPosition = logoHome + Vector2.up * (logoLift * wave);
            }

            bubbleAge = Mathf.Repeat(bubbleAge + dt, bubblePeriodSeconds);
            for (int i = 0; i < bubbles.Length; i++)
            {
                Image bubble = bubbles[i].Image;
                if (bubble == null) { continue; }

                float t = Mathf.Repeat(bubbleAge / bubblePeriodSeconds + bubbles[i].Phase, 1f);
                var offset = new Vector2(bubbleSway * Mathf.Sin(t * Mathf.PI * 2f), bubbleRise * t);
                bubble.rectTransform.anchoredPosition = bubbleHomes[i] + offset;
                Color tint = bubbleColors[i];
                float fade = Mathf.Min(t, 1f - t) / bubbleFadeFraction;
                tint.a *= bubbleOpacity * Mathf.SmoothStep(0f, 1f, fade);
                bubble.color = tint;
            }
        }

        private static float Step(float age, float beat, float move, int count)
        {
            int index = Mathf.FloorToInt(age / beat);
            float blend = (age - index * beat - (beat - move)) / move;
            return Mathf.SmoothStep(Pose(index, count), Pose((index + 1) % count, count), blend);
        }

        private static float Pose(int index, int count)
        {
            if (count == 3)
            {
                return index == 0 ? 0f : index == 1 ? 1f : -1f;
            }

            return index == 1 ? -1f : index == 3 ? 1f : 0f;
        }
    }
}
