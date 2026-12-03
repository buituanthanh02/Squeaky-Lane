using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    // 038: mở và đóng một nhóm UI cho mượt: lớp tối mờ dần, thẻ phóng vào / co lại, nút bật so le.
    // Đồng hồ không scale vì bảng mở lúc game đứng. Ngoài Play (test EditMode, preview) thì bật tắt ngay.
    public sealed class UiMotion : MonoBehaviour
    {
        // Khung hình dựng bảng có thể rất dài: chặn bước thời gian để chuyển động không bị nhảy cóc.
        private const float MaxStep = 1f / 30;

        private readonly List<Transform> buttons = new List<Transform>();
        private readonly List<Vector3> buttonRests = new List<Vector3>();
        private CanvasGroup group, cardGroup;
        private Transform card;
        private GameObject blocker;
        private Vector3 cardRest;
        private UiTheme theme;
        private float age, from;
        private bool opening, closing, swapped, closingCard;

        public bool Closing => closing;

        // swap: đang có bảng khác che sẵn, giữ nguyên lớp tối và chỉ đổi thẻ (tránh lóe sáng một nhịp).
        public static void Set(CanvasGroup target, bool visible, UiTheme theme, bool swap = false, bool stagger = false)
        {
            if (target == null) { return; }
            if (!Application.isPlaying || theme == null || theme.UiFadeSeconds <= 0)
            {
                UnityObjects.Show(target, visible);
                return;
            }

            var motion = target.GetComponent<UiMotion>();
            if (motion == null)
            {
                if (!visible && target.alpha <= 0)
                {
                    UnityObjects.Show(target, false);
                    return;
                }

                motion = target.gameObject.AddComponent<UiMotion>();
                motion.group = target;
            }

            motion.theme = theme;
            if (visible) { motion.Open(swap, stagger); }
            else if (swap) { motion.Snap(false); }
            else { motion.Close(); }
        }

        private void Open(bool swap, bool stagger)
        {
            if (!closing && (opening || group.alpha >= 1)) { return; }
            Restore();
            from = swap ? 1 : group.alpha;
            swapped = swap;
            opening = true;
            closing = false;
            age = 0;
            FindCard();
            if (stagger) { CollectButtons(); }
            group.interactable = group.blocksRaycasts = true;
            // Chặn chạm bằng một tấm trong suốt thay vì interactable = false, để nút không đổi sang màu bị khóa.
            Block(true);
            Pose();
        }

        private void Close()
        {
            if (closing) { return; }
            if (group.alpha <= 0)
            {
                Snap(false);
                return;
            }

            Restore();
            from = group.alpha;
            opening = false;
            closing = true;
            age = 0;
            FindCard();
            closingCard = card != null;
            // Vẫn chặn chạm trong lúc tan để cú chạm không lọt xuống bãi.
            group.blocksRaycasts = true;
            Block(true);
        }

        private void Snap(bool visible)
        {
            Restore();
            opening = closing = false;
            UnityObjects.Show(group, visible);
        }

        private void Update()
        {
            if (!opening && !closing) { return; }
            age += Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            Pose();
        }

        private void Pose()
        {
            if (closing)
            {
                float t = Mathf.Clamp01(age / theme.UiCloseSeconds);
                float fall = t * t;
                group.alpha = from * (1 - fall);
                if (closingCard) { card.localScale = cardRest * Mathf.Lerp(1, theme.UiCloseScale, fall); }
                if (t >= 1) { Snap(false); }
                return;
            }

            float fade = Mathf.Clamp01(age / theme.UiFadeSeconds);
            group.alpha = Mathf.Lerp(from, 1, Ease.OutQuad(fade));
            if (swapped && cardGroup != null) { cardGroup.alpha = fade; }
            for (int i = 0; i < buttons.Count; i++)
            {
                float u = Mathf.Clamp01((age - theme.UiStaggerDelay * .5f - i * theme.UiStaggerStep) / theme.UiStaggerSeconds);
                if (buttons[i] != null) { buttons[i].localScale = buttonRests[i] * (u <= 0 ? 0 : Mathf.LerpUnclamped(.6f, 1, Ease.OutBack(u))); }
            }

            if (age >= theme.UiInputDelay) { Block(false); }
            float end = Mathf.Max(theme.UiFadeSeconds, theme.UiInputDelay);
            if (buttons.Count > 0) { end = Mathf.Max(end, theme.UiStaggerDelay + (buttons.Count - 1) * theme.UiStaggerStep + theme.UiStaggerSeconds); }
            if (age >= end) { Snap(true); }
        }

        private void FindCard()
        {
            card = null;
            cardGroup = null;
            foreach (Transform child in transform)
            {
                if (!child.name.EndsWith("Card", System.StringComparison.Ordinal)) { continue; }
                card = child;
                // Thẻ đang nảy dở thì đưa về cỡ thật trước khi lấy làm mốc.
                var pop = child.GetComponent<DialogPop>();
                if (pop != null && closing) { pop.Stop(); }
                cardRest = child.localScale;
                cardGroup = child.GetComponent<CanvasGroup>();
                if (cardGroup == null) { cardGroup = child.gameObject.AddComponent<CanvasGroup>(); }
                return;
            }
        }

        private void CollectButtons()
        {
            // Tiêu đề rồi tới ô hình, sau đó mới tới các nút.
            if (card != null)
            {
                Add(card.Find("Header"));
                Add(card.Find("Inset"));
            }

            foreach (var button in GetComponentsInChildren<Button>())
            {
                Add(button.transform);
            }
        }

        private void Add(Transform piece)
        {
            if (piece == null) { return; }
            buttons.Add(piece);
            buttonRests.Add(piece.localScale);
        }

        private void Restore()
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                if (buttons[i] != null) { buttons[i].localScale = buttonRests[i]; }
            }

            buttons.Clear();
            buttonRests.Clear();
            if (closingCard && card != null) { card.localScale = cardRest; }
            closingCard = false;
            if (cardGroup != null) { cardGroup.alpha = 1; }
            Block(false);
        }

        private void Block(bool on)
        {
            if (blocker == null)
            {
                if (!on) { return; }
                blocker = new GameObject("038 Blocker", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                blocker.GetComponent<LayoutElement>().ignoreLayout = true;
                blocker.GetComponent<Image>().color = Color.clear;
                var rect = (RectTransform)blocker.transform;
                rect.SetParent(transform, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
            }

            if (on) { blocker.transform.SetAsLastSibling(); }
            blocker.SetActive(on);
        }

        private void OnDisable()
        {
            if (opening) { Snap(true); }
            else if (closing) { Snap(false); }
        }
    }
}
