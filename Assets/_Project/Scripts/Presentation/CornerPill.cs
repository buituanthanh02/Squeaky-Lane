using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 039: ô tim / ô xu ở góc trên của bảng, chép từ ô tương ứng của menu để cùng hình.
    // Xu bên trái, tim bên phải. Đổi số: hiện số cũ, một nhịp sau hình giật, "-1"/"+1" rơi ra, số mới.
    public sealed class CornerPill : MonoBehaviour
    {
        private const float MaxStep = 1f / 30;
        private const float PulsePeriod = 1f;

        private RectTransform icon;
        private TMP_Text value, note, delta;
        private FeelConfig feel;
        private string afterValue, afterNote;
        private Vector3 iconRest;
        private Vector2 iconAt, deltaAt;
        private float age, wait;
        private bool pulsing, changing;

        // source: ô của menu; iconName: hình; valuePath: số; notePath: dòng phụ (trống nếu không có).
        public static CornerPill Create(RectTransform source, Transform dialog, string name, Vector2 position,
            string iconName, string valuePath, string notePath, FeelConfig feel)
        {
            var clone = Instantiate(source, dialog, false);
            clone.name = name;
            clone.anchoredPosition = position;
            var faded = clone.GetComponent<CanvasGroup>();
            if (faded != null) { faded.alpha = 1; }
            foreach (var graphic in clone.GetComponentsInChildren<Graphic>(true)) { graphic.raycastTarget = false; }

            var pill = clone.gameObject.AddComponent<CornerPill>();
            pill.feel = feel;
            pill.icon = (RectTransform)clone.Find(iconName);
            pill.value = clone.Find(valuePath).GetComponent<TMP_Text>();
            pill.note = string.IsNullOrEmpty(notePath) ? null : clone.Find(notePath).GetComponent<TMP_Text>();
            pill.delta = Instantiate(pill.value, pill.icon, false);
            pill.delta.name = "039 Delta";
            var rect = pill.delta.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            pill.delta.alignment = TextAlignmentOptions.Center;
            pill.delta.color = Color.white;
            pill.iconRest = pill.icon.localScale;
            pill.iconAt = pill.icon.anchoredPosition;
            pill.deltaAt = rect.anchoredPosition;
            pill.delta.gameObject.SetActive(false);
            return pill;
        }

        // Dấu "+" chép sẵn từ ô của menu, chỉ để báo còn mua được. Bấm chỗ nào trong ô cũng gọi onClick.
        public void SetPlus(bool visible, System.Action onClick = null)
        {
            var plus = transform.Find("039 Plus");
            if (plus != null) { plus.gameObject.SetActive(visible); }
            var button = GetComponent<Button>();
            if (button == null) { return; }
            button.onClick.RemoveAllListeners();
            foreach (var graphic in GetComponentsInChildren<Graphic>(true)) { graphic.raycastTarget = false; }
            var body = GetComponent<Graphic>();
            if (onClick == null || body == null) { return; }
            body.raycastTarget = true;
            button.onClick.AddListener(() => onClick());
        }

        // Đứng yên với số hiện có; pulse: hình đập nhẹ để báo sắp bị trừ.
        public void ShowValue(string text, string noteText, bool pulse)
        {
            Begin();
            pulsing = pulse;
            Write(text, noteText);
        }

        public void ShowChange(string before, string beforeNote, string after, string newNote, string change, float delay)
        {
            Begin();
            changing = true;
            wait = delay;
            Write(before, beforeNote);
            afterValue = after;
            afterNote = newNote;
            delta.text = change;
        }

        private void Write(string text, string noteText)
        {
            value.text = text;
            if (note != null) { note.text = noteText; }
        }

        private void Begin()
        {
            gameObject.SetActive(true);
            pulsing = changing = false;
            age = 0;
            icon.localScale = iconRest;
            icon.anchoredPosition = iconAt;
            delta.gameObject.SetActive(false);
        }

        private void Update() { Advance(Mathf.Min(Time.unscaledDeltaTime, MaxStep)); }

        public void Advance(float seconds)
        {
            age += seconds;
            if (pulsing)
            {
                float beat = Mathf.Max(0, Mathf.Sin(age / PulsePeriod * Mathf.PI * 2));
                icon.localScale = iconRest * (1 + feel.HeartPulseScale * beat);
                return;
            }

            float after = age - wait;
            if (!changing || after < 0) { return; }
            float t = Mathf.Clamp01(after / feel.HeartLossSeconds);
            Write(afterValue, afterNote);
            float left = (1 - t) * (1 - t);
            icon.localScale = iconRest * (1 + feel.HeartLossPunch * left);
            icon.anchoredPosition = iconAt + Vector2.right * Mathf.Sin(after * 60) * feel.HeartLossShake * left;
            delta.gameObject.SetActive(t < 1);
            delta.rectTransform.anchoredPosition = deltaAt + Vector2.down * feel.HeartLossFall * Ease.OutQuad(t);
            delta.rectTransform.localScale = Vector3.one * (1 + feel.HeartLossPunch * left);
            delta.alpha = 1 - t * t;
        }
    }
}
