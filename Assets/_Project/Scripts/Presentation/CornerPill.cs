using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 039: ô tim / ô xu ở góc trên của bảng, chép từ ô tương ứng của menu để cùng hình.
    // Xu bên trái, tim bên phải. Đổi số: hiện số cũ, một nhịp sau hình giật, số mới, và một bản sao hình
    // kèm "+1" / "-1" tách ra: cộng thì trượt lên, trừ thì rơi xuống, mờ dần.
    public sealed class CornerPill : MonoBehaviour
    {
        private const float MaxStep = 1f / 30;
        private const float PulsePeriod = 1f;

        private RectTransform icon;
        private TMP_Text value, note, delta;
        private FeelConfig feel;
        private string afterValue, afterNote;
        private Vector3 iconRest;
        private Vector2 iconAt;
        private RectTransform ghost;
        private CanvasGroup ghostFade;
        private float direction;
        private float age, wait;
        private bool pulsing, changing;

        // source: ô của menu; iconName: hình; valuePath: số; notePath: dòng phụ (trống nếu không có).
        public static CornerPill Create(RectTransform source, Transform dialog, string name, Vector2 position,
            string iconName, string valuePath, string notePath, FeelConfig feel)
        {
            var clone = Instantiate(source, dialog, false);
            clone.name = name;
            // Bảng Tạm dừng, Thắng có lớp tối to hơn màn hình: hạ ô xuống đúng phần tràn để vẫn tính từ mép trên.
            var area = dialog as RectTransform;
            var screen = dialog.parent as RectTransform;
            if (area != null && screen != null) { position.y -= Mathf.Max(0, (area.rect.height - screen.rect.height) * .5f); }
            clone.anchoredPosition = position;
            var faded = clone.GetComponent<CanvasGroup>();
            if (faded != null) { faded.alpha = 1; }
            foreach (var graphic in clone.GetComponentsInChildren<Graphic>(true)) { graphic.raycastTarget = false; }

            var pill = clone.gameObject.AddComponent<CornerPill>();
            pill.feel = feel;
            pill.icon = (RectTransform)clone.Find(iconName);
            pill.value = clone.Find(valuePath).GetComponent<TMP_Text>();
            pill.note = string.IsNullOrEmpty(notePath) ? null : clone.Find(notePath).GetComponent<TMP_Text>();
            pill.iconRest = pill.icon.localScale;
            pill.iconAt = pill.icon.anchoredPosition;
            pill.BuildGhost();
            return pill;
        }

        // Bản sao hình của ô (không kèm số) và chữ cộng / trừ đi cùng nó.
        private void BuildGhost()
        {
            var source = icon.GetComponent<Image>();
            var go = new GameObject("039 Ghost", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
            go.layer = gameObject.layer;
            ghost = (RectTransform)go.transform;
            ghost.SetParent(transform, false);
            ghost.anchorMin = icon.anchorMin;
            ghost.anchorMax = icon.anchorMax;
            ghost.pivot = icon.pivot;
            ghost.sizeDelta = icon.sizeDelta;
            var image = go.GetComponent<Image>();
            image.sprite = source != null ? source.sprite : null;
            image.preserveAspect = true;
            image.raycastTarget = false;
            ghostFade = go.GetComponent<CanvasGroup>();
            ghostFade.blocksRaycasts = false;

            delta = Instantiate(value, ghost, false);
            delta.name = "039 Delta";
            var rect = delta.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            delta.alignment = TextAlignmentOptions.Center;
            delta.color = Color.white;
            delta.raycastTarget = false;
            go.SetActive(false);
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
            direction = change.StartsWith("+", System.StringComparison.Ordinal) ? 1 : -1;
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
            ghost.gameObject.SetActive(false);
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
            ghost.gameObject.SetActive(t < 1);
            ghost.anchoredPosition = iconAt + Vector2.up * direction * feel.HeartLossFall * Ease.OutQuad(t);
            ghost.localScale = iconRest * (1 + feel.HeartLossPunch * left);
            ghostFade.alpha = 1 - t * t;
        }
    }
}
