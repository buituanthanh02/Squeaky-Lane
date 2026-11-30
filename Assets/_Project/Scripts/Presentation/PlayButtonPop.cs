using System;
using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    public sealed class PlayButtonPop : MonoBehaviour
    {
        [SerializeField, Tooltip("RectTransform của 016 PlayButton, pivot ở giữa.")]
        private RectTransform buttonVisual;
        [SerializeField, Tooltip("Quầng vàng sau nút, raycast tắt.")]
        private Image glow;
        [SerializeField, Tooltip("Bản trắng theo alpha của sprite nút sẽ hiện, đặt trên cả chữ.")]
        private Image flash;
        [SerializeField, Tooltip("Tia sáng sau nút, raycast tắt.")]
        private Image rays;

        [SerializeField, Min(0f), Tooltip("030: sau khi trang chủ hiện ra, nút giữ số màn cũ ngần này giây rồi mới co và phồng.")]
        private float leadSeconds = .7f;
        [SerializeField, Min(.01f), Tooltip("Số giây co nút trước khi phồng.")]
        private float shrinkSeconds = .1f;
        [SerializeField, Range(.5f, 1f), Tooltip("Tỉ lệ nhỏ nhất của nút trước khi phồng.")]
        private float shrinkScale = .93f;
        [SerializeField, Min(.01f), Tooltip("Số giây phồng nút.")]
        private float growSeconds = .15f;
        [SerializeField, Min(1f), Tooltip("Tỉ lệ lớn nhất của nút.")]
        private float growScale = 1.25f;
        [SerializeField, Min(0f), Tooltip("Số giây giữ ở điểm phồng lớn nhất.")]
        private float holdSeconds = .15f;
        [SerializeField, Min(.01f), Tooltip("Số giây thu từ điểm phồng đến khung đổi số.")]
        private float settleSeconds = .2f;
        [SerializeField, Min(1f), Tooltip("Tỉ lệ của nút đúng lúc lóe và đổi số.")]
        private float swapScale = 1.05f;
        [SerializeField, Min(.01f), Tooltip("Số giây tắt lóe trắng và trả nút về cỡ gốc.")]
        private float flashSeconds = .18f;
        [SerializeField, Min(.01f), Tooltip("Số giây cho tia sáng nở và tan.")]
        private float raysSeconds = 1f;
        [SerializeField, Range(0f, 1f), Tooltip("Alpha cực đại của quầng vàng.")]
        private float glowOpacity = .9f;
        [SerializeField, Range(0f, 1f), Tooltip("Alpha cực đại của chớp trắng.")]
        private float flashOpacity = 1f;
        [SerializeField, Range(0f, 1f), Tooltip("Alpha ban đầu của tia sáng.")]
        private float rayOpacity = .72f;
        [SerializeField, Min(1f), Tooltip("Tỉ lệ nở của tia sáng so với kích thước đặt trong scene.")]
        private float rayExpansion = 1.34f;

        private Action pendingSwap;
        private Vector3 buttonStart, raysStart;
        private float age;

        public bool IsPlaying { get; private set; }
        // Đang chờ trang chủ hiện ra (màn đang tải còn che): chưa chạy nhịp nào.
        public bool Waiting { get; private set; }
        public float LeadSeconds => leadSeconds;

        public void Release() { Waiting = false; }

        public void Play(Action onSwap, bool wait = false)
        {
            Complete();
            if (!isActiveAndEnabled || buttonVisual == null)
            {
                onSwap?.Invoke();
                return;
            }

            buttonStart = buttonVisual.localScale;
            if (rays != null) { raysStart = rays.rectTransform.localScale; }
            pendingSwap = onSwap;
            age = -leadSeconds;
            IsPlaying = true;
            Waiting = wait;
            Advance(0f);
        }

        private void Awake()
        {
            HideEffects();
        }

        private void Update()
        {
            Advance(Time.unscaledDeltaTime);
        }

        private void OnDisable()
        {
            Complete();
        }

        public void Advance(float seconds)
        {
            if (!IsPlaying || Waiting) { return; }

            float growAt = shrinkSeconds;
            float holdAt = growAt + growSeconds;
            float settleAt = holdAt + holdSeconds;
            float swapAt = settleAt + settleSeconds;
            bool beforeSwap = age < swapAt;
            age += Mathf.Max(0f, seconds);
            float after = age - swapAt;
            if (after >= Mathf.Max(flashSeconds, raysSeconds))
            {
                Complete();
                return;
            }

            float scale;
            if (age < growAt)
            {
                scale = Mathf.SmoothStep(1f, shrinkScale, age / shrinkSeconds);
            }
            else if (age < holdAt)
            {
                scale = Mathf.SmoothStep(shrinkScale, growScale, (age - growAt) / growSeconds);
            }
            else if (age < settleAt)
            {
                scale = growScale;
            }
            else if (beforeSwap && after >= 0f)
            {
                scale = swapScale;
            }
            else if (after < 0f)
            {
                scale = Mathf.SmoothStep(growScale, swapScale, (age - settleAt) / settleSeconds);
            }
            else
            {
                scale = Mathf.SmoothStep(swapScale, 1f, after / flashSeconds);
            }

            buttonVisual.localScale = buttonStart * scale;
            float glowBlend = Mathf.Min((age - growAt) / growSeconds, (swapAt - age) / settleSeconds);
            SetAlpha(glow, glowOpacity * Mathf.Clamp01(glowBlend));
            if (after < 0f) { return; }

            float rayT = Mathf.Clamp01(after / raysSeconds);
            if (rays != null)
            {
                rays.rectTransform.localScale = raysStart * Mathf.SmoothStep(1f, rayExpansion, rayT);
            }

            SetAlpha(rays, rayOpacity * (1f - rayT) * (1f - rayT));
            float flashT = beforeSwap ? 0f : Mathf.Clamp01(after / flashSeconds);
            SetAlpha(flash, flashOpacity * (1f - flashT) * (1f - flashT));
            InvokeSwap();
        }

        // Rời trang hoặc thay lượt: áp đổi số còn chờ đúng một lần rồi dọn hình.
        public void Complete()
        {
            if (!IsPlaying) { return; }

            IsPlaying = false;
            Waiting = false;
            if (buttonVisual != null) { buttonVisual.localScale = buttonStart; }
            if (rays != null) { rays.rectTransform.localScale = raysStart; }
            HideEffects();
            InvokeSwap();
        }

        private void InvokeSwap()
        {
            Action swap = pendingSwap;
            pendingSwap = null;
            swap?.Invoke();
        }

        private void HideEffects()
        {
            SetAlpha(glow, 0f);
            SetAlpha(flash, 0f);
            SetAlpha(rays, 0f);
        }

        private static void SetAlpha(Image image, float alpha)
        {
            if (image == null) { return; }

            Color tint = image.color;
            tint.a = alpha;
            image.color = tint;
            image.enabled = alpha > 0f;
        }
    }
}

