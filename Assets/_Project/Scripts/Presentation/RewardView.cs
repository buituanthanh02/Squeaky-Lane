using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    // 023: bảng nhận thưởng khi thắng (chữ khen đập xuống, chồng xu bật ra) và xu bay về ô tiền ở main menu.
    // NavigationView sở hữu luồng; lớp này chỉ giữ hình và chuyển động. Menu '023 UI/Build Reward' dựng và gán.
    public sealed class RewardView : MonoBehaviour
    {
        private const int Coins = 10;

        [SerializeField] private UiTheme theme = null;
        [SerializeField, Tooltip("Nút Tiếp tục và nút X của bảng Thắng.")] private Button[] continueButtons = Array.Empty<Button>();
        [SerializeField, Tooltip("Chữ trên dải tiêu đề bảng Thắng.")] private TMP_Text header = null;
        [SerializeField] private TMP_Text amount = null;
        [SerializeField] private RectTransform banner = null, pile = null, glow = null;
        [SerializeField, Tooltip("Số tiền trên ô tiền ở main menu.")] private TMP_Text totalLabel = null;
        [SerializeField, Tooltip("Đích xu bay tới.")] private RectTransform totalIcon = null;
        [SerializeField, Tooltip("Lớp phủ toàn menu để vẽ xu bay.")] private RectTransform flyLayer = null;
        [SerializeField] private Sprite coinSprite = null;

        private readonly Image[] coins = new Image[Coins];
        private int total, pending, flying, arrived, shown = -1, level = -1, written = -1;
        private float revealAge = float.MaxValue, flyAge, spin;
        private bool held;

        public event Action Continue;
        public event Action CoinArrived;
        public bool Flying => flying > 0;
        public int ShownTotal => shown;

        public void Initialize()
        {
            foreach (var button in continueButtons)
            {
                if (button == null) { throw new InvalidOperationException("RewardView có nút Tiếp tục để trống"); }
                button.onClick.AddListener(() => { if (Continue != null) { Continue(); } });
            }
        }

        public void SetTotal(int value)
        {
            total = value;
            if (flying == 0) { Write(value); }
        }

        // Nội dung của lượt vừa thắng; coins đã được cộng vào tổng từ trước.
        public void SetWin(int levelId, int reward)
        {
            pending = reward;
            if (header != null && level != levelId)
            {
                level = levelId;
                header.text = "Màn " + levelId;
            }

            if (amount != null && written != reward)
            {
                written = reward;
                amount.text = reward.ToString();
            }
        }

        public void PlayReveal()
        {
            revealAge = 0;
            Pose();
        }

        // Gọi khi vừa về main menu từ bảng Thắng: số tiền lùi về trước khi thưởng rồi tăng dần theo từng xu tới nơi.
        // 030: hold = true thì xu đứng chờ tới khi Release (màn đang tải còn che trang chủ).
        public void Release() { held = false; }

        public void Fly(float delay = 0, bool hold = false)
        {
            held = hold;
            if (pending <= 0 || flyLayer == null || totalIcon == null || coinSprite == null || theme == null)
            {
                Write(total);
                return;
            }

            for (int i = 0; i < Coins; i++)
            {
                if (coins[i] == null) { coins[i] = Create(i); }
                coins[i].enabled = false;
            }

            flying = pending;
            pending = 0;
            arrived = 0;
            // 030: chờ thì ô tiền vẫn ghi số cũ, xu hiện sau khi hết chờ.
            flyAge = -Mathf.Max(0, delay);
            Write(total - flying);
        }

        private void Update() { Advance(Time.unscaledDeltaTime); }

        public void Advance(float seconds)
        {
            if (seconds < 0 || theme == null) { return; }
            if (revealAge < float.MaxValue)
            {
                revealAge += seconds;
                spin += seconds * theme.RewardGlowDegrees;
                Pose();
            }

            if (flying == 0 || held) { return; }
            flyAge += seconds;
            // Điểm xuất phát là giữa màn, đích là đồng xu trên ô tiền, cả hai theo tọa độ của lớp bay.
            Vector2 start = Vector2.zero;
            Vector2 end = flyLayer.InverseTransformPoint(totalIcon.position);
            int done = 0;
            for (int i = 0; i < Coins; i++)
            {
                float t = Mathf.Clamp01((flyAge - i * theme.CoinFlyStagger) / theme.CoinFlySeconds);
                var coin = coins[i];
                coin.enabled = t > 0 && t < 1;
                if (t >= 1)
                {
                    done++;
                    continue;
                }

                if (!coin.enabled) { continue; }
                float angle = i * 2.39996f;
                var spread = start + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (theme.CoinBurstRadius * (.45f + .55f * Mathf.Repeat(i * .618f, 1)));
                // Nửa đầu nổ tung ra, nửa sau lao nhanh dần về ô tiền.
                float burst = Mathf.Clamp01(t / .35f), pull = Mathf.Clamp01((t - .35f) / .65f);
                var position = Vector2.Lerp(start, spread, 1 - (1 - burst) * (1 - burst));
                coin.rectTransform.anchoredPosition = Vector2.Lerp(position, end, pull * pull);
                coin.rectTransform.localScale = Vector3.one * Mathf.Lerp(Mathf.Clamp01(t * 6), .55f, pull);
            }

            while (arrived < done)
            {
                arrived++;
                Write(total - flying + flying * arrived / Coins);
                if (CoinArrived != null) { CoinArrived(); }
            }

            if (totalIcon != null)
            {
                float bump = arrived > 0 && arrived < Coins ? Mathf.Abs(Mathf.Sin(flyAge * 28)) * .18f : 0;
                totalIcon.localScale = Vector3.one * (1 + bump);
            }

            if (arrived >= Coins)
            {
                flying = 0;
                Write(total);
            }
        }

        private void Pose()
        {
            if (banner != null)
            {
                float t = WinShowTimeline.Progress(revealAge, .12f, theme.RewardBannerSeconds);
                banner.localScale = Vector3.one * (t <= 0 ? 0 : WinShowTimeline.Slam(t, 2));
            }

            if (pile != null)
            {
                float t = WinShowTimeline.Progress(revealAge, .3f, .35f);
                pile.localScale = Vector3.one * ComboSummary.Overshoot(t, 1.18f);
            }

            if (glow != null) { glow.localRotation = Quaternion.Euler(0, 0, -spin); }
        }

        private void Write(int value)
        {
            if (totalLabel == null || value == shown) { return; }
            shown = value;
            totalLabel.text = value.ToString();
        }

        private Image Create(int index)
        {
            var item = new GameObject("Coin " + index, typeof(RectTransform));
            item.layer = flyLayer.gameObject.layer;
            var rect = (RectTransform)item.transform;
            rect.SetParent(flyLayer, false);
            rect.sizeDelta = Vector2.one * theme.CoinFlySize;
            var image = item.AddComponent<Image>();
            image.sprite = coinSprite;
            image.raycastTarget = false;
            return image;
        }

        private void OnDisable()
        {
            flying = 0;
            held = false;
            revealAge = float.MaxValue;
            for (int i = 0; i < Coins; i++)
            {
                if (coins[i] != null) { coins[i].enabled = false; }
            }
        }
    }
}
