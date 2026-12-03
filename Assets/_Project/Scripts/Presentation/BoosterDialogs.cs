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
        private float age, linger, closeIn;

        public Transform BuyPanel => buy != null ? buy.transform : null;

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
                buyButton.onClick.AddListener(Accept);
            }

            if (buyClose != null)
            {
                buyClose.onClick.AddListener(() => Close(ref buyCancel));
            }

            Hide();
        }

        // 038: NavigationView đưa theme vào để hộp mở và đóng cùng kiểu với các bảng khác.
        public UiTheme Theme { get; set; }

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

            UiMotion.Set(unlock, true, Theme, false, true);
        }

        public void ShowBuy(Sprite icon, string title, string text, int price, int coins, Action accept, Action cancel,
            string verb = "Mua & dùng  ", string poor = "Chưa đủ xu. Thắng thêm màn để kiếm xu!", string header = "Hết lượt!", float lingerSeconds = 0)
        {
            Hide();
            // 039: lớn hơn 0 thì bấm mua xong hộp còn đứng lại chừng đó để diễn số đổi.
            linger = lingerSeconds;
            BuyOpen = true;
            buyAccept = accept;
            // 039: dải tiêu đề dùng chung cho booster và tim.
            var heading = buy != null ? buy.transform.Find("Card/Header/Title") : null;
            if (heading != null) { heading.GetComponent<TMP_Text>().text = header; }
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
                buyText.text = enough ? text : poor;
            }

            if (buyPrice != null)
            {
                buyPrice.text = verb + price;
            }

            if (buyCoins != null)
            {
                buyCoins.text = coins.ToString();
            }

            if (buyButton != null)
            {
                buyButton.interactable = enough;
            }

            // 039: hộp mua tim mở được từ bảng Thất bại và menu nên phải nằm trên các bảng đó.
            transform.SetAsLastSibling();
            UiMotion.Set(buy, true, Theme, false, true);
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
            closeIn = 0;
            unlockDone = buyAccept = buyCancel = null;
            UiMotion.Set(unlock, false, Theme);
            UiMotion.Set(buy, false, Theme);
        }

        private void Accept()
        {
            if (linger <= 0)
            {
                Close(ref buyAccept);
                return;
            }

            if (closeIn > 0) { return; }
            var next = buyAccept;
            buyAccept = buyCancel = null;
            ButtonClicked?.Invoke();
            buyButton.interactable = false;
            closeIn = linger;
            next?.Invoke();
        }

        private void Update()
        {
            if (closeIn > 0)
            {
                closeIn -= Time.unscaledDeltaTime;
                if (closeIn <= 0) { Hide(); }
            }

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
                unlockPop.localScale = Vector3.one * Mathf.Max(0, Ease.OutBack(t));
            }
        }

        private void Close(ref Action callback)
        {
            var next = callback;
            ButtonClicked?.Invoke();
            Hide();
            next?.Invoke();
        }

    }
}
