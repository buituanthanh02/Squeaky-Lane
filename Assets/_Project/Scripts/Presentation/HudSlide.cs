using System.Collections.Generic;
using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 038: khi vào màn, phần HUD neo mép trên trượt xuống, phần neo đáy trượt lên.
    public sealed class HudSlide : MonoBehaviour
    {
        private const float MaxStep = 1f / 30;

        private readonly List<RectTransform> parts = new List<RectTransform>();
        private readonly List<float> offsets = new List<float>();
        private float age, seconds;
        // Lượng đã cộng vào vị trí ở khung trước; chỉ cộng trừ phần chênh nên code khác vẫn dời HUD được.
        private float applied;

        public static void Play(Transform hud, UiTheme theme)
        {
            if (hud == null || theme == null || theme.HudSlideSeconds <= 0 || !Application.isPlaying) { return; }
            var slide = hud.GetComponent<HudSlide>();
            if (slide == null) { slide = hud.gameObject.AddComponent<HudSlide>(); }
            slide.Begin(theme.HudSlideSeconds, theme.HudSlideDistance);
        }

        private void Begin(float duration, float distance)
        {
            Settle();
            seconds = duration;
            age = 0;
            foreach (Transform child in transform)
            {
                var rect = child as RectTransform;
                if (rect == null || rect.anchorMin.y != rect.anchorMax.y || (rect.anchorMin.y != 0 && rect.anchorMin.y != 1)) { continue; }
                parts.Add(rect);
                offsets.Add(rect.anchorMin.y > 0 ? distance : -distance);
            }

            enabled = true;
            Move(1);
        }

        private void Update()
        {
            age += Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            float t = Mathf.Clamp01(age / seconds);
            Move(1 - Ease.OutCubic(t));
            if (t >= 1) { Settle(); }
        }

        private void Move(float amount)
        {
            for (int i = 0; i < parts.Count; i++)
            {
                if (parts[i] != null) { parts[i].anchoredPosition += Vector2.up * (offsets[i] * (amount - applied)); }
            }

            applied = amount;
        }

        private void Settle()
        {
            Move(0);
            parts.Clear();
            offsets.Clear();
            enabled = false;
        }

        private void OnDisable()
        {
            if (parts.Count > 0) { Settle(); }
        }
    }
}
