using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 039: ô tim ở góc trên của hộp hỏi và hộp thua, chép từ ô tim của menu để cùng hình.
    // Hộp hỏi: tim đập nhẹ, cho thấy đang có bao nhiêu. Hộp thua: số cũ, một nhịp sau tim giật,
    // "-1" rơi ra và số tụt xuống số còn lại.
    public sealed class HeartLossPill : MonoBehaviour
    {
        private const float MaxStep = 1f / 30;
        private const float PulsePeriod = 1f;

        private RectTransform heart;
        private TMP_Text count, timer, minus;
        private FeelConfig feel;
        private string afterCount, afterTimer;
        private Vector3 heartRest;
        private Vector2 heartAt, minusAt;
        private float age;
        private bool losing;

        // source: ô tim của menu; con "Tim" là hình, con của nó là số, "Số mạng" là dòng giờ.
        public static HeartLossPill Create(RectTransform source, Transform dialog, TMP_Text count, TMP_Text timer, Image icon, FeelConfig feel)
        {
            var clone = Instantiate(source, dialog, false);
            clone.name = "039 Hearts";
            clone.anchoredPosition = feel.HeartPillPosition;
            foreach (var graphic in clone.GetComponentsInChildren<Graphic>(true)) { graphic.raycastTarget = false; }

            var pill = clone.gameObject.AddComponent<HeartLossPill>();
            pill.feel = feel;
            pill.heart = (RectTransform)clone.Find(icon.name);
            pill.count = pill.heart.Find(count.name).GetComponent<TMP_Text>();
            pill.timer = clone.Find(timer.name).GetComponent<TMP_Text>();
            pill.minus = Instantiate(pill.count, pill.heart, false);
            pill.minus.name = "039 Falling Minus";
            pill.minus.text = "-1";
            pill.heartRest = pill.heart.localScale;
            pill.heartAt = pill.heart.anchoredPosition;
            pill.minusAt = pill.minus.rectTransform.anchoredPosition;
            return pill;
        }

        public void ShowAtRisk(string countText, string timerText)
        {
            Begin(false);
            count.text = afterCount = countText;
            timer.text = afterTimer = timerText;
        }

        public void ShowLost(string beforeCount, string beforeTimer, string newCount, string newTimer)
        {
            Begin(true);
            count.text = beforeCount;
            timer.text = beforeTimer;
            afterCount = newCount;
            afterTimer = newTimer;
        }

        private void Begin(bool lose)
        {
            gameObject.SetActive(true);
            losing = lose;
            age = 0;
            heart.localScale = heartRest;
            heart.anchoredPosition = heartAt;
            minus.gameObject.SetActive(false);
        }

        private void Update() { Advance(Mathf.Min(Time.unscaledDeltaTime, MaxStep)); }

        public void Advance(float seconds)
        {
            age += seconds;
            if (!losing)
            {
                float beat = Mathf.Max(0, Mathf.Sin(age / PulsePeriod * Mathf.PI * 2));
                heart.localScale = heartRest * (1 + feel.HeartPulseScale * beat);
                return;
            }

            float after = age - feel.HeartLossDelay;
            if (after < 0) { return; }
            float t = Mathf.Clamp01(after / feel.HeartLossSeconds);
            count.text = afterCount;
            timer.text = afterTimer;
            float left = (1 - t) * (1 - t);
            heart.localScale = heartRest * (1 + feel.HeartLossPunch * left);
            heart.anchoredPosition = heartAt + Vector2.right * Mathf.Sin(after * 60) * feel.HeartLossShake * left;
            minus.gameObject.SetActive(t < 1);
            minus.rectTransform.anchoredPosition = minusAt + Vector2.down * feel.HeartLossFall * Ease.OutQuad(t);
            minus.rectTransform.localScale = Vector3.one * (1 + feel.HeartLossPunch * left);
            minus.alpha = 1 - t * t;
        }
    }
}
