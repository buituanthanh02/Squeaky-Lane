using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 028: màn đang tải (tranh menu, logo, thanh xanh chạy) che lúc mở game và lúc qua lại giữa menu và màn chơi.
    // Bố cục nằm trong scene (menu '028 UI/Build Loading'); code chỉ bật tắt, kéo thanh và xoay quầng sáng.
    public sealed class LoadingView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group = null;
        [SerializeField, Tooltip("Ruột thanh tải: mép phải (anchorMax.x) chạy theo tiến độ.")] private RectTransform fill = null;
        [SerializeField, Range(0, .5f), Tooltip("Bề rộng tối thiểu của ruột thanh để hai đầu bo tròn không bị bóp.")] private float emptyWidth = .12f;
        [SerializeField, Tooltip("Quầng sáng xoay sau logo; trống thì không xoay.")] private RectTransform spinner = null;
        [SerializeField, Tooltip("Tốc độ xoay, độ/giây.")] private float spinDegrees = 50;

        public bool Visible => group != null && group.alpha > 0;
        public float Progress { get; private set; }

        // Hiện ngay, che kín và chặn chạm, thanh về đầu.
        public void Show()
        {
            SetAlpha(1);
            SetProgress(0);
        }

        public void Hide() { SetAlpha(0); }

        public void SetAlpha(float alpha)
        {
            if (group == null) { return; }
            group.alpha = Mathf.Clamp01(alpha);
            group.interactable = false;
            group.blocksRaycasts = alpha > 0;
        }

        public void SetProgress(float value)
        {
            Progress = Mathf.Clamp01(value);
            if (fill == null) { return; }
            var max = fill.anchorMax;
            max.x = Mathf.Lerp(emptyWidth, 1, Progress);
            fill.anchorMax = max;
        }

        // Dùng đồng hồ không scale như các hộp thoại.
        private void Update()
        {
            if (spinner != null && Visible) { spinner.Rotate(0, 0, -spinDegrees * Time.unscaledDeltaTime); }
        }
    }
}
