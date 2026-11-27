using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 018/026: con dấu "KỶ LỤC MỚI!" đặt sẵn trên thẻ hộp thoại (object "025 Record Stamp").
    // Vị trí, cỡ, hình, độ nghiêng: chỉnh bằng mắt trong Scene. Code chỉ bật tắt và diễn cú đóng dấu
    // QUANH tư thế đặt sẵn: chờ → dấu rơi từ cao (whoosh) → đập (rung, vòng xung, sao) → phập phồng.
    public sealed class ComboSummary : MonoBehaviour
    {
        [SerializeField, Tooltip("Gốc con dấu. Ẩn khi không phá kỷ lục.")] private RectTransform stamp = null;
        [SerializeField, Tooltip("Hình con dấu; cỡ, chỗ đặt và độ nghiêng lấy đúng như trong Scene.")] private Image badge = null;
        [SerializeField, Tooltip("Quầng sáng sau dấu; màu đặt trên Image.")] private Image glow = null;
        [SerializeField] private Image ring = null;
        [SerializeField, Tooltip("Sao lấp lánh quanh dấu; code tự xếp chỗ.")] private Image[] sparks = new Image[0];
        [SerializeField, Tooltip("Cả vùng giao diện rung khi đóng dấu; trống thì không rung.")] private RectTransform shakeRoot = null;

        private UiTheme theme;
        private FeelConfig feel;
        private bool captured;
        private Vector2 badgeAt;
        private Vector3 badgeScale;
        private Quaternion badgeTurn;
        private Color glowColor;
        private Vector2 shakeAt;
        private bool shaking;
        private float age;
        private bool playing, whooshed, slammed;

        public bool IsNewRecord { get; private set; }
        public bool BadgeShown => stamp != null && stamp.gameObject.activeSelf;
        public event System.Action Whoosh, Slam;

        public void Configure(UiTheme art, FeelConfig config)
        {
            theme = art;
            feel = config;
            Hide();
        }

        // Gọi khi hộp thoại kết thúc lượt hiện ra. Chỉ phá kỷ lục mới đóng dấu.
        public void Show(bool newRecord)
        {
            Hide();
            IsNewRecord = newRecord;
            if (!newRecord || theme == null || feel == null || stamp == null || badge == null) { return; }
            Capture();
            age = 0;
            playing = true;
            whooshed = slammed = false;
        }

        public void Hide()
        {
            playing = false;
            StopShake();
            if (captured)
            {
                var rect = badge.rectTransform;
                rect.anchoredPosition = badgeAt;
                rect.localScale = badgeScale;
                rect.localRotation = badgeTurn;
                badge.color = Color.white;
                if (glow != null) { glow.color = glowColor; }
            }

            if (ring != null) { ring.enabled = false; }
            foreach (var spark in sparks) { if (spark != null) { spark.enabled = false; } }
            if (stamp != null) { stamp.gameObject.SetActive(false); }
        }

        // Nhớ tư thế người làm đặt trong Scene, một lần, trước khi hoạt hình đụng vào.
        private void Capture()
        {
            if (captured) { return; }
            captured = true;
            var rect = badge.rectTransform;
            badgeAt = rect.anchoredPosition;
            badgeScale = rect.localScale;
            badgeTurn = rect.localRotation;
            if (glow != null) { glowColor = glow.color; }
        }

        private void Update() { Advance(Time.unscaledDeltaTime); }

        public void Advance(float seconds)
        {
            if (!playing || seconds < 0) { return; }
            age += seconds;
            float intro = feel.RecordIntroSeconds;
            if (age < intro) { return; }
            stamp.gameObject.SetActive(true);
            if (!whooshed)
            {
                whooshed = true;
                Whoosh?.Invoke();
            }

            var rect = badge.rectTransform;
            float drop = Mathf.Clamp01((age - intro) / feel.RecordWhooshSeconds);
            if (drop < 1)
            {
                // Rơi nhanh dần từ cao, to → đúng cỡ, xoay dần về độ nghiêng đã đặt: cảm giác đóng dấu.
                float ease = drop * drop * drop;
                rect.anchoredPosition = badgeAt + Vector2.up * Mathf.Lerp(feel.RecordDropDistance, 0, ease);
                rect.localScale = badgeScale * Mathf.Lerp(feel.RecordSlamScale, 1, ease);
                rect.localRotation = badgeTurn * Quaternion.Euler(0, 0, Mathf.Lerp(feel.RecordTiltDegrees * 2, 0, ease));
                badge.color = new Color(1, 1, 1, Mathf.Clamp01(drop * 2.5f));
                if (glow != null) { glow.enabled = false; }
                return;
            }

            if (!slammed)
            {
                slammed = true;
                StartShake();
                Slam?.Invoke();
            }

            float after = age - intro - feel.RecordWhooshSeconds;
            float hit = Mathf.Clamp01(after / feel.RecordImpactSeconds);
            if (shaking)
            {
                float power = feel.RecordShakeDistance * (1 - hit) * (1 - hit);
                shakeRoot.anchoredPosition = shakeAt + new Vector2(Mathf.Sin(after * 83) * .6f, Mathf.Cos(after * 61)) * power;
                if (hit >= 1) { StopShake(); }
            }

            float size = rect.rect.height;
            float spread = 1 - (1 - hit) * (1 - hit);
            if (ring != null)
            {
                ring.enabled = hit < 1;
                ring.rectTransform.sizeDelta = Vector2.one * size * Mathf.Lerp(.7f, 2.6f, spread);
                ring.color = new Color(1, 1, 1, 1 - hit);
            }

            // Sau cú đóng: dấu lún rồi nảy, phập phồng và chớp sáng; quầng xoay phía sau, sao lấp lánh quanh.
            float wave = .5f + .5f * Mathf.Sin(after / feel.RecordPulseSeconds * Mathf.PI * 2);
            float squash = hit < .35f ? Mathf.Sin(hit / .35f * Mathf.PI) * .16f : 0;
            rect.anchoredPosition = badgeAt;
            rect.localRotation = badgeTurn;
            rect.localScale = Vector3.Scale(badgeScale, new Vector3(1 + squash, 1 - squash, 1)) * (1 + feel.RecordPulseScale * wave);
            badge.color = Color.Lerp(Color.white, theme.RecordFlashColor, wave * .6f);
            if (glow != null)
            {
                glow.enabled = true;
                glow.rectTransform.localRotation = Quaternion.Euler(0, 0, -after * feel.ComboBurstDegrees);
                var tint = glowColor;
                tint.a *= hit * (.6f + .4f * wave);
                glow.color = tint;
            }

            float reach = Mathf.Lerp(.3f, 1, spread);
            for (int i = 0; i < sparks.Length; i++)
            {
                if (sparks[i] == null) { continue; }
                float angle = (i + .5f) / sparks.Length * Mathf.PI * 2;
                float twinkle = Mathf.Abs(Mathf.Sin(after * 4 + i * 1.7f));
                sparks[i].enabled = true;
                sparks[i].rectTransform.anchoredPosition = badgeAt
                    + new Vector2(Mathf.Cos(angle) * size * .75f * reach, Mathf.Sin(angle) * size * .5f * reach);
                sparks[i].rectTransform.sizeDelta = Vector2.one * size * (.07f + .11f * twinkle);
                sparks[i].color = new Color(1, 1, 1, .35f + .65f * twinkle);
            }
        }

        private void StartShake()
        {
            if (shakeRoot == null) { return; }
            shaking = true;
            shakeAt = shakeRoot.anchoredPosition;
        }

        private void StopShake()
        {
            if (!shaking) { return; }
            shaking = false;
            shakeRoot.anchoredPosition = shakeAt;
        }

        private void OnDisable() { StopShake(); }

        // 0 → vọt quá cỡ → về 1.
        public static float Overshoot(float t, float peak)
        {
            if (t <= 0) { return 0; }
            if (t >= 1) { return 1; }
            return t < .6f ? Mathf.Lerp(0, peak, t / .6f) : Mathf.Lerp(peak, 1, (t - .6f) / .4f);
        }
    }
}
