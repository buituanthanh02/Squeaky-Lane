using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace SqueakyLane.Presentation
{
    // Phản hồi khi giữ nút. 030: có hình "đang giữ" thì mặt nút lõm vào viền và chữ lún theo; không có thì
    // chữ co và hạ như cũ. Luôn phục hồi khi nhả, kéo ra ngoài hoặc panel bị tắt.
    public sealed class UiButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private UiTheme theme;
        [SerializeField] private RectTransform label;
        [SerializeField, Tooltip("030: hình mang mặt nút, được thay bằng hình đang giữ. Trống thì chỉ co chữ.")] private Image face;
        [SerializeField, Tooltip("030: dòng chữ khác cùng lún theo mặt nút (ví dụ tên độ khó trên nút màn).")] private RectTransform[] others = new RectTransform[0];
        private Vector2 offset;
        private Vector3 originalScale;
        private bool pressed, sunkOthers;
        private Selectable selectable;
        public bool Sunk => pressed && face != null && face.overrideSprite != face.sprite;
        public void Configure(UiTheme value, RectTransform text, Image body = null, params RectTransform[] more)
        { theme = value; label = text; face = body; others = more ?? new RectTransform[0]; }
        private void Awake() { selectable = GetComponent<Selectable>(); }
        public void OnPointerDown(PointerEventData data)
        {
            Restore();
            if (theme == null) { return; }
            if (selectable != null && !selectable.IsInteractable()) { return; }
            var down = face != null ? theme.Pressed(face.sprite) : null;
            if (down == null && label == null) { return; }
            pressed = true;
            if (down != null) { face.overrideSprite = down; }
            if (label == null) { return; }
            originalScale = label.localScale;
            float unit = theme.HasHudSkin ? theme.HudUnit : 1;
            offset = Vector2.down * (down != null ? theme.PressedLabelDrop : theme.PressOffset * unit);
            label.anchoredPosition += offset;
            if (down == null) { label.localScale = originalScale * theme.PressScale; return; }
            ShiftOthers(offset);
            sunkOthers = true;
        }
        public void OnPointerUp(PointerEventData data) { Restore(); }
        public void OnPointerExit(PointerEventData data) { Restore(); }
        private void Restore()
        {
            if (pressed)
            {
                if (face != null) { face.overrideSprite = null; }
                if (label != null)
                {
                    label.anchoredPosition -= offset;
                    label.localScale = originalScale;
                }
                if (sunkOthers) { ShiftOthers(-offset); }
            }
            pressed = sunkOthers = false;
            offset = Vector2.zero;
        }
        private void OnDisable() { Restore(); }
        private void ShiftOthers(Vector2 by)
        {
            if (others == null) { return; }
            foreach (var item in others)
            {
                if (item != null) { item.anchoredPosition += by; }
            }
        }
    }
}
