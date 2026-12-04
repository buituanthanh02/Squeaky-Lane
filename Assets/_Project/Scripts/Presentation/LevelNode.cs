using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 034: một nút màn trên con đường, cùng bộ hình với nút màn ở trang chủ (viền kem, Khó có sừng, Siêu khó sừng vàng).
    public sealed class LevelNode : MonoBehaviour
    {
        private const float FaceAspect = 420f / 900f, HaloAspect = 550f / 964f;

        [SerializeField] private Image face = null, halo = null, badge = null;
        [SerializeField] private TMP_Text number = null, stars = null;
        [Header("Hình theo độ khó: Thường, Khó, Siêu khó (huy hiệu của Thường để trống)")]
        [SerializeField] private Sprite[] faces = new Sprite[3];
        [SerializeField] private Sprite[] halos = new Sprite[3];
        [SerializeField] private Sprite[] badges = new Sprite[3];
        [Header("Cỡ (đơn vị Canvas)")]
        [SerializeField, Min(10), Tooltip("Bề rộng nút màn Thường.")] private float width = 280;
        [SerializeField, Min(10), Tooltip("Bề rộng nút Khó và Siêu khó.")] private float hardWidth = 300;
        [SerializeField, Min(10), Tooltip("Bề rộng nút màn đang đứng.")] private float currentWidth = 380;
        [SerializeField, Min(10)] private float badgeSize = 86, currentBadgeSize = 124;
        [SerializeField, Min(1)] private float numberSize = 68, currentNumberSize = 80;
        [SerializeField, Tooltip("Màu phủ lên nút chưa mở.")] private Color lockedTint = new Color(.55f, .58f, .72f);

        public RectTransform Rect => (RectTransform)transform;
        public Sprite Face => face != null ? face.sprite : null;
        public string Number => number != null ? number.text : "";
        public bool Current { get; private set; }

        public void Show(int level, string earned, LevelDifficulty difficulty, bool current, bool unlocked, string prefix = "")
        {
            Current = current;
            int kind = Mathf.Clamp((int)difficulty, 0, faces.Length - 1);
            float w = current ? currentWidth : kind > 0 ? hardWidth : width, h = w * FaceAspect;
            Rect.sizeDelta = new Vector2(w, h);

            face.sprite = faces[kind];
            face.color = unlocked ? Color.white : lockedTint;
            Place(face.rectTransform, 0, w, h);

            var glow = kind < halos.Length ? halos[kind] : null;
            halo.enabled = current && glow != null;
            halo.sprite = glow;
            Place(halo.rectTransform, 0, w * 1.6f, w * 1.6f * HaloAspect);

            var mark = kind < badges.Length ? badges[kind] : null;
            badge.enabled = mark != null;
            badge.sprite = mark;
            float size = current ? currentBadgeSize : badgeSize;
            // Huy hiệu ngồi trên mép nút, cao đủ để không chạm số.
            Place(badge.rectTransform, h * .5f + size * .12f, size, size);

            number.text = prefix + level;
            // "2-25" dài gấp đôi "25": thu chữ lại để còn nằm trong lòng nút.
            number.fontSize = (current ? currentNumberSize : numberSize) * (string.IsNullOrEmpty(prefix) ? 1 : .8f);
            // Số nằm giữa lòng nút; nút có sừng và huy hiệu thì hạ nhẹ.
            Place(number.rectTransform, kind > 0 ? -h * .06f : h * .02f, w, h);

            stars.text = earned;
            Place(stars.rectTransform, -h * .5f, w, h * .5f);
        }

        private static void Place(RectTransform item, float y, float w, float h)
        {
            item.anchorMin = item.anchorMax = item.pivot = new Vector2(.5f, .5f);
            item.anchoredPosition = new Vector2(0, y);
            item.sizeDelta = new Vector2(w, h);
        }
    }
}
