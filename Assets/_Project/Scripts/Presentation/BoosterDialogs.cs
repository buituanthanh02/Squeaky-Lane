using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    // 029: hai hộp của booster — "Tính năng mới" (lúc mở khóa) và "Mua & dùng" (lúc hết lượt).
    public sealed class BoosterDialogs : MonoBehaviour
    {
        [Header("Tính năng mới")]
        [SerializeField] private CanvasGroup unlock = null;
        [SerializeField] private TMP_Text unlockName = null, unlockText = null;
        [SerializeField] private Image unlockIcon = null;
        [SerializeField, Tooltip("Chùm tia quay chậm sau icon.")] private RectTransform unlockRays = null;
        [SerializeField] private RectTransform unlockPop = null;
        [SerializeField] private Button unlockButton = null;
        [Header("Mua 1 lượt")]
        [SerializeField] private CanvasGroup buy = null;
        [SerializeField] private TMP_Text buyName = null, buyText = null, buyPrice = null, buyCoins = null;
        [SerializeField] private Image buyIcon = null;
        [SerializeField] private Button buyButton = null, buyClose = null;
        [Header("Chuyển động")]
        [SerializeField, Min(.01f)] private float popSeconds = .35f;
        [SerializeField, Tooltip("Độ/giây của chùm tia.")] private float raySpeed = 20;

        private Action unlockDone, buyAccept, buyCancel;
        private float age;

        public bool UnlockOpen { get; private set; }
        public bool BuyOpen { get; private set; }
        public bool IsOpen => UnlockOpen || BuyOpen;
        public event Action ButtonClicked;

        private void Awake()
        {
            if (unlockButton != null)
            {
                unlockButton.onClick.AddListener(() => Close(ref unlockDone));
            }

            if (buyButton != null)
            {
                buyButton.onClick.AddListener(() => Close(ref buyAccept));
            }

            if (buyClose != null)
            {
                buyClose.onClick.AddListener(() => Close(ref buyCancel));
            }

            Hide();
        }

        public void ShowUnlock(Sprite icon, string title, string text, Action done)
        {
            Hide();
            UnlockOpen = true;
            unlockDone = done;
            age = 0;
            if (unlockIcon != null)
            {
                unlockIcon.sprite = icon;
                unlockIcon.enabled = icon != null;
            }

            if (unlockName != null)
            {
                unlockName.text = title;
            }

            if (unlockText != null)
            {
                unlockText.text = text;
            }

            Group(unlock, true);
        }

        public void ShowBuy(Sprite icon, string title, string text, int price, int coins, Action accept, Action cancel)
        {
            Hide();
            BuyOpen = true;
            buyAccept = accept;
            buyCancel = cancel;
            if (buyIcon != null)
            {
                buyIcon.sprite = icon;
                buyIcon.enabled = icon != null;
            }

            if (buyName != null)
            {
                buyName.text = title;
            }

            bool enough = coins >= price;
            if (buyText != null)
            {
                buyText.text = enough ? text : "Chưa đủ xu. Thắng thêm màn để kiếm xu!";
            }

            if (buyPrice != null)
            {
                buyPrice.text = "Mua & dùng  " + price;
            }

            if (buyCoins != null)
            {
                buyCoins.text = coins.ToString();
            }

            if (buyButton != null)
            {
                buyButton.interactable = enough;
            }

            Group(buy, true);
        }

        // Nút Back của Android: chỉ hộp mua đóng được; hộp mở khóa phải bấm Tiếp tục.
        public void Back()
        {
            if (BuyOpen)
            {
                Close(ref buyCancel);
            }
        }

        public void Hide()
        {
            UnlockOpen = BuyOpen = false;
            unlockDone = buyAccept = buyCancel = null;
            Group(unlock, false);
            Group(buy, false);
        }

        private void Update()
        {
            if (!UnlockOpen)
            {
                return;
            }

            age += Time.unscaledDeltaTime;
            if (unlockRays != null)
            {
                unlockRays.localRotation = Quaternion.Euler(0, 0, age * raySpeed);
            }

            if (unlockPop != null)
            {
                // Bật to quá một chút rồi lắng lại.
                float t = Mathf.Clamp01(age / popSeconds);
                float back = 1 + 2.70158f * Mathf.Pow(t - 1, 3) + 1.70158f * Mathf.Pow(t - 1, 2);
                unlockPop.localScale = Vector3.one * Mathf.Max(0, back);
            }
        }

        private void Close(ref Action callback)
        {
            var next = callback;
            ButtonClicked?.Invoke();
            Hide();
            next?.Invoke();
        }

        private static void Group(CanvasGroup group, bool visible)
        {
            if (group == null)
            {
                return;
            }

            group.alpha = visible ? 1 : 0;
            group.interactable = group.blocksRaycasts = visible;
        }
    }
}
