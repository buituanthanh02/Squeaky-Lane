using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 029: một ô booster ở đáy màn chơi. Chỉ giữ hình; luật mở khóa và số lượt do lớp nối đưa vào.
    public sealed class BoosterSlot : MonoBehaviour
    {
        [SerializeField] private BoosterKind kind = BoosterKind.Freeze;
        [SerializeField] private Button button = null;
        [SerializeField, Tooltip("Nền ô.")] private Image body = null;
        [SerializeField] private Image icon = null;
        [SerializeField, Tooltip("Huy hiệu số lượt.")] private GameObject badge = null;
        [SerializeField] private TMP_Text badgeText = null;
        [SerializeField, Tooltip("Dấu + khi hết lượt (bấm để mua).")] private GameObject plus = null;
        [SerializeField, Tooltip("Ổ khóa và thẻ 'Màn N' khi chưa mở.")] private GameObject lockRoot = null;
        [SerializeField] private TMP_Text lockText = null;
        [SerializeField] private Sprite openBody = null, lockedBody = null;
        [SerializeField, Range(0, .5f), Tooltip("038: biểu tượng, huy hiệu, dấu + vừa hiện thì nảy vào trong bao lâu, giây. 0 = hiện ngay.")] private float appearSeconds = .22f;
        [SerializeField, Range(0, 1), Tooltip("038: nảy từ cỡ này.")] private float appearFrom = .4f;

        private int shownCount = int.MinValue, shownLevel = -1;
        private bool shownOpen, applied;
        private float popAge, popSeconds = 1, popScale = 1;

        public BoosterKind Kind => kind;
        public RectTransform Rect => (RectTransform)transform;
        public Sprite Icon => icon != null ? icon.sprite : null;
        public event Action<BoosterKind> Pressed;

        private void Awake()
        {
            if (button != null)
            {
                button.onClick.AddListener(() => Pressed?.Invoke(kind));
            }

            // Update chỉ chạy trong lúc huy hiệu đang phồng.
            enabled = false;
        }

        // 036: huy hiệu số lượt phồng lên rồi lắng lại khi vừa bị trừ một lượt, để mắt thấy lượt hao đi.
        public void Pop(float scale, float seconds)
        {
            if (badge == null)
            {
                return;
            }

            popScale = scale;
            popSeconds = Mathf.Max(.05f, seconds);
            popAge = 0;
            enabled = true;
        }

        private void Update()
        {
            popAge += Time.unscaledDeltaTime;
            float t = popAge / popSeconds;
            bool done = t >= 1;
            badge.transform.localScale = Vector3.one * (done ? 1 : 1 + (popScale - 1) * Mathf.Sin(t * Mathf.PI));
            if (done)
            {
                enabled = false;
            }
        }

        private static bool Active(GameObject target) => target != null && target.activeSelf;

        private void Appear(GameObject target)
        {
            if (!Active(target)) { return; }
            var pop = target.GetComponent<DialogPop>();
            if (pop == null) { pop = target.AddComponent<DialogPop>(); }
            pop.Play(appearSeconds, appearFrom, 1.12f);
        }

        // count < 0 = không giới hạn (lệnh dev). usable = bấm được ngay lúc này.
        public void Show(bool open, int count, int unlockLevel, bool usable)
        {
            if (button != null)
            {
                button.interactable = open && usable;
            }

            if (applied && open == shownOpen && count == shownCount && unlockLevel == shownLevel)
            {
                return;
            }

            // Lần đầu dựng HUD thì hiện sẵn; chỉ những đổi thay sau đó mới nảy.
            bool animate = applied && appearSeconds > 0 && Application.isPlaying;
            bool hadIcon = Active(icon != null ? icon.gameObject : null), hadBadge = Active(badge);
            bool hadPlus = Active(plus), hadLock = Active(lockRoot);
            bool gained = applied && open && shownOpen && count > shownCount;
            applied = true;
            shownOpen = open;
            shownCount = count;
            shownLevel = unlockLevel;
            var plate = open ? openBody : lockedBody;
            if (body != null && plate != null)
            {
                body.sprite = plate;
            }

            if (icon != null)
            {
                icon.gameObject.SetActive(open);
            }

            if (lockRoot != null)
            {
                lockRoot.SetActive(!open);
            }

            if (lockText != null && !open)
            {
                lockText.text = "Màn " + unlockLevel;
            }

            if (badge != null)
            {
                badge.SetActive(open && count != 0);
            }

            if (badgeText != null && open)
            {
                badgeText.text = count < 0 ? "∞" : count.ToString();
            }

            if (plus != null)
            {
                plus.SetActive(open && count == 0);
            }

            if (!animate) { return; }
            if (!hadIcon && icon != null) { Appear(icon.gameObject); }
            if (!hadLock) { Appear(lockRoot); }
            if (!hadPlus) { Appear(plus); }
            // Mua thêm lượt cũng nảy huy hiệu, kể cả khi nó đang hiện.
            if (!hadBadge || gained) { Appear(badge); }
        }
    }
}
