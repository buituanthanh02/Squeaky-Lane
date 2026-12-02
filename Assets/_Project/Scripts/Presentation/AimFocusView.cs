using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 036: lớp tối phủ bãi và khoét khung sáng bo góc quanh những xe người chơi được chọn (Xe cẩu: xe cẩu đi mà bãi còn thắng được;
    // Giải hộ: xe sắp đi). Cùng kiểu lớp tối của hướng dẫn nhưng khung và viền rộng hơn. Không chặn chạm.
    // Object dựng sẵn trong scene (dưới Playing, nằm dưới các nút HUD để nút vẫn sáng). Chỉ chạy Update trong lúc hiện.
    public sealed class AimFocusView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group = null;
        [SerializeField, Tooltip("Lớp tối khoét lỗ.")] private SpotlightGraphic shade = null;
        [SerializeField, Tooltip("Viền sáng quanh lỗ (SpotlightGraphic bật Outline).")] private SpotlightGraphic ring = null;
        [SerializeField] private FeelConfig feel = null;

        private readonly List<Rect> local = new List<Rect>(8);
        private float age;

        public bool IsShowing => enabled;

        private void Awake()
        {
            Hide();
        }

        // screenRects: pixel màn hình. Gọi mỗi frame được (khung bám theo xe khi người chơi phóng to); lưới chỉ dựng lại khi đổi.
        public void Show(List<Rect> screenRects)
        {
            if (feel == null || shade == null || ring == null || group == null)
            {
                return;
            }

            if (!enabled)
            {
                // Lớp tối đậm hơn trước (0,62 → theo FeelConfig) để chỗ được khoét nổi hẳn lên.
                var shadeColor = shade.color;
                shadeColor.a = feel.AimShadeAlpha;
                shade.color = shadeColor;
                Fit();
                age = 0;
                group.alpha = 0;
                enabled = true;
            }

            var root = (RectTransform)transform;
            local.Clear();
            float pad = feel.AimHolePadding;
            for (int i = 0; i < screenRects.Count; i++)
            {
                var min = Local(root, screenRects[i].min);
                var max = Local(root, screenRects[i].max);
                local.Add(Rect.MinMaxRect(min.x - pad, min.y - pad, max.x + pad, max.y + pad));
            }

            shade.Show(local, feel.AimCornerRadius, 0, 0);
            ring.Show(local, feel.AimCornerRadius, feel.AimRingWidth, 0);
        }

        public void Hide()
        {
            enabled = false;
            if (group != null)
            {
                group.alpha = 0;
                group.interactable = group.blocksRaycasts = false;
            }
        }

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(age / feel.AimFadeSeconds);
            // Viền thở nhẹ để mắt tìm ra xe được chọn; chỉ đổi alpha của renderer.
            float pulse = .5f + .5f * Mathf.Cos(age / feel.AimPulseSeconds * 2 * Mathf.PI);
            ring.canvasRenderer.SetAlpha(Mathf.Lerp(feel.AimRingAlphaMin, 1, pulse));
        }

        // Khung phủ khớp canvas gốc để lớp tối kín cả phần ngoài vùng an toàn (như FrostView).
        private void Fit()
        {
            var canvas = GetComponentInParent<Canvas>();
            var self = (RectTransform)transform;
            if (canvas == null)
            {
                return;
            }

            var world = new Vector3[4];
            ((RectTransform)canvas.rootCanvas.transform).GetWorldCorners(world);
            var parent = (RectTransform)self.parent;
            var low = parent.InverseTransformPoint(world[0]);
            var high = parent.InverseTransformPoint(world[2]);
            self.anchorMin = self.anchorMax = self.pivot = new Vector2(.5f, .5f);
            self.sizeDelta = new Vector2(high.x - low.x, high.y - low.y);
            self.localPosition = (low + high) * .5f;
        }

        // Pixel màn hình → tọa độ cục bộ (Canvas Screen Space Overlay).
        private static Vector2 Local(RectTransform root, Vector2 screen)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, screen, null, out var point);
            return point;
        }
    }
}
