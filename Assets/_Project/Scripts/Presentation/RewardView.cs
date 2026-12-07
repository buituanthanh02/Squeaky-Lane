using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 023: bảng nhận thưởng khi thắng (chữ khen đập xuống, chồng xu bật ra) và xu bay về ô tiền ở main menu.
    // NavigationView sở hữu luồng; lớp này chỉ giữ hình và chuyển động.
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
        private int total, pending, flying, arrived, shown = -1, level = -1, written = -1, counted = -1;
        private float revealAge = float.MaxValue, flyAge, spin;
        private bool held;
        // 030-g: có thì xu trồi ra từ nút màn theo nhịp biến hình; trống thì nổ giữa màn.
        private RectTransform source;
        private PlayPopFeel pop;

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

        // 039: xu thưởng đã cộng vào tổng nhưng chưa bay vào ô tiền.
        public int Pending => pending;

        public void SetTotal(int value)
        {
            total = value;
            if (flying == 0) { Write(value); }
        }

        // Nội dung của lượt vừa thắng; coins đã được cộng vào tổng từ trước.
        public string NumberPrefix { get; set; } = "";

        public void SetWin(int levelId, int reward)
        {
            pending = reward;
            if (header != null && level != levelId)
            {
                level = levelId;
                header.text = "Màn " + NumberPrefix + levelId;
            }

            if (amount != null && written != reward)
            {
                written = reward;
                counted = reward;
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

        // from và feel cùng có (030-g): delay là lúc nút bắt đầu co, mốc xu lấy trong feel.
        public void Fly(float delay = 0, bool hold = false, RectTransform from = null, PlayPopFeel feel = null)
        {
            held = hold;
            source = feel != null ? from : null;
            pop = feel;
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

        // 038: chặn bước để một khung bị khựng không làm số xu và xu bay nhảy cóc.
        private void Update() { Advance(Mathf.Min(Time.unscaledDeltaTime, 1f / 30)); }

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
            // Đích là đồng xu trên ô tiền, theo tọa độ của lớp bay.
            Vector2 end = flyLayer.InverseTransformPoint(totalIcon.position);
            int done = 0;
            for (int i = 0; i < Coins; i++)
            {
                if (source != null ? PoseFromButton(i, end) : PoseFromCentre(i, end)) { done++; }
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

        // Cả hai cách bay: đặt xu thứ i ở tuổi hiện tại, trả về true khi xu đã tới ô tiền.
        private bool PoseFromCentre(int i, Vector2 end)
        {
            float t = Mathf.Clamp01((flyAge - i * theme.CoinFlyStagger) / theme.CoinFlySeconds);
            var coin = coins[i];
            coin.enabled = t > 0 && t < 1;
            if (t >= 1) { return true; }
            if (!coin.enabled) { return false; }
            Vector2 start = Vector2.zero;
            float angle = i * 2.39996f;
            var spread = start + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (theme.CoinBurstRadius * (.45f + .55f * Mathf.Repeat(i * .618f, 1)));
            // Nửa đầu nổ tung ra, nửa sau lao nhanh dần về ô tiền.
            float burst = Mathf.Clamp01(t / .35f), pull = Mathf.Clamp01((t - .35f) / .65f);
            var position = Vector2.Lerp(start, spread, Ease.OutQuad(burst));
            coin.rectTransform.anchoredPosition = Vector2.Lerp(position, end, pull * pull);
            coin.rectTransform.localScale = Vector3.one * Mathf.Lerp(Mathf.Clamp01(t * 6), .55f, pull);
            return false;
        }

        // 030-g: trồi từ nút, tụ thành chùm xoay phía trên, rồi lần lượt bay theo đường cong lên ô tiền.
        private bool PoseFromButton(int i, Vector2 end)
        {
            float born = pop.CoinSeconds + i * pop.CoinStep;
            float p = Mathf.Clamp01((flyAge - pop.CoinLeaveSeconds - i * pop.CoinLeaveStep) / pop.CoinFlySeconds);
            var coin = coins[i];
            coin.enabled = flyAge > born && p < 1;
            if (p >= 1) { return true; }
            if (!coin.enabled) { return false; }
            Vector2 centre = flyLayer.InverseTransformPoint(source.position);
            float angle = i * 2.39996f;
            float reach = Mathf.Lerp(pop.CoinSpread.x, pop.CoinSpread.y, Mathf.Repeat(i * .618f, 1));
            var start = centre + new Vector2(0, 83);
            var hang = centre + new Vector2(Mathf.Cos(angle) * reach * 1.25f, pop.CoinHangHeight - Mathf.Sin(angle) * reach * .55f);
            float u = Mathf.Clamp01((flyAge - born) / pop.CoinRiseSeconds);
            var position = Vector2.Lerp(start, hang, Ease.OutCubic(u));
            position.y += 30 * Mathf.Sin(u * Mathf.PI) + 9 * Mathf.Sin(flyAge * 6 + i);
            if (p > 0)
            {
                float pull = p * p * (1.6f - .6f * p);
                position = Vector2.Lerp(position, end, pull);
                position.x += Mathf.Sin(p * Mathf.PI) * (i % 2 == 1 ? 114 : -84) * (1 - p);
            }

            coin.rectTransform.anchoredPosition = position;
            // Xu lật quanh trục đứng: chỉ bề ngang co giãn.
            float flip = .28f + .72f * Mathf.Abs(Mathf.Cos(flyAge * 7.5f + i * .9f));
            float size = pop.CoinScale * Mathf.Min(u * 2.4f, 1) * (1 - .35f * p);
            coin.rectTransform.localScale = new Vector3(size * flip, size, 1);
            return false;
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

            // 038: chồng xu bật ra trước, rồi số đếm lên.
            if (amount != null && written > 0 && theme.RewardCountSeconds > 0 && Application.isPlaying)
            {
                int value = Mathf.RoundToInt(written * Mathf.Clamp01((revealAge - .45f) / theme.RewardCountSeconds));
                if (value != counted)
                {
                    counted = value;
                    amount.text = value.ToString();
                }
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
            var item = new GameObject("Coin_" + index, typeof(RectTransform));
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
