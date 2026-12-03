using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 039: nối tim vào luồng chơi: trừ khi thua hoặc bỏ dở, chặn vào lượt mới khi hết, mời mua bằng xu.
    public sealed partial class GameBootstrap
    {
        private const float HeartRefreshSeconds = .5f;
        private HeartBank hearts;
        private float heartRefresh;
        private bool heartJustLost;

        // Màn dạy không tính giờ thì không trừ và không chặn; lệnh dev vô hạn cũng vậy.
        private bool AtStake(int position) => position >= gameConfig.TutorialLevelsUntimed && !DevUnlimited;

        private void ChargeHeart(NavigationAction action)
        {
            bool ended = action == NavigationAction.Lost || action == NavigationAction.GiveUp
                || action == NavigationAction.OutOfUndos || action == NavigationAction.ConfirmLeave;
            if (!ended || session == null || devTouched || !AtStake(selected)) { return; }
            int before = hearts.Count;
            hearts.Lose();
            heartJustLost = hearts.Count < before;
            heartRefresh = 0;
        }

        // Gọi ngay sau khi hộp hiện, để ô tim trên hộp diễn đúng lúc.
        private void ShowHeartStatus(ScreenState screen)
        {
            navigationView.ShowHeartStatus(screen, hearts.Count, hearts.Max, hearts.SecondsToNext, heartJustLost, progress.Coins, feelConfig);
            heartJustLost = false;
        }

        private bool BlockedByHearts(NavigationAction action, int index)
        {
            int target;
            switch (action)
            {
                case NavigationAction.SelectLevel:
                    if (navigator.Screen != ScreenState.LevelSelect) { return false; }
                    target = index;
                    break;
                case NavigationAction.NextLevel:
                    if (navigator.Screen != ScreenState.Won) { return false; }
                    target = navigator.LevelIndex + 1;
                    break;
                case NavigationAction.Restart:
                    if (navigator.Screen == ScreenState.LevelSelect || navigator.Screen == ScreenState.ConfirmLeave) { return false; }
                    // Giữa chừng thì Chơi lại mới chỉ mở hộp hỏi, chưa vào lượt mới: không chặn ở đây.
                    if (navigator.LeaveCostsLife && (navigator.Screen == ScreenState.Paused || navigator.Screen == ScreenState.Stuck)) { return false; }
                    target = navigator.LevelIndex;
                    break;
                default:
                    return false;
            }

            if (target < 0 || target >= order.Length || !AtStake(target) || hearts.Count > 0) { return false; }
            OfferHearts();
            return true;
        }

        private void OfferHearts()
        {
            if (Popups == null || Popups.BuyOpen || hearts.Count >= hearts.Max) { return; }
            int wait = hearts.SecondsToNext;
            string clock = (wait / 60).ToString("00") + ":" + (wait % 60).ToString("00");
            string reason = "Tim kế hồi sau " + clock + ".";
            Popups.ShowBuy(navigationView.HeartSprite, "Thêm 1 tim", reason, gameConfig.HeartPrice, progress.Coins, () =>
            {
                if (hearts.TryBuy(gameConfig.HeartPrice))
                {
                    feedback.Play(SoundCue.Coin);
                    navigationView.RefreshCoins(progress.Coins);
                    navigationView.PlayHeartBought(hearts.Count, hearts.Max, hearts.SecondsToNext, progress.Coins, gameConfig.HeartPrice, feelConfig);
                }

                heartRefresh = 0;
            }, null, "Mua 1 tim  ", "Chưa đủ xu. Tim kế hồi sau " + clock + ".", hearts.Count == 0 ? "Hết tim!" : "Thêm tim", feelConfig.HeartLossSeconds + feelConfig.HeartBoughtHold);
            navigationView.DressBuyDialog(Popups.BuyPanel, progress.Coins, true, hearts.Count, hearts.Max, hearts.SecondsToNext, feelConfig);
        }

        private void TickHearts()
        {
            if (hearts == null) { return; }
            heartRefresh -= Time.unscaledDeltaTime;
            if (heartRefresh > 0) { return; }
            heartRefresh = HeartRefreshSeconds;
            navigationView.RefreshHearts(hearts.Count, hearts.Max, hearts.SecondsToNext);
        }
    }
}
