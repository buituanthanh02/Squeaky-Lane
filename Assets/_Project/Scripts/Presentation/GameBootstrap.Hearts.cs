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

        // Màn dạy không tính giờ thì không trừ và không chặn; lệnh dev vô hạn cũng vậy.
        private bool AtStake(int position) => position >= gameConfig.TutorialLevelsUntimed && !DevUnlimited;

        private void ChargeHeart(NavigationAction action)
        {
            bool ended = action == NavigationAction.Lost || action == NavigationAction.GiveUp
                || action == NavigationAction.OutOfUndos || action == NavigationAction.ConfirmLeave;
            if (!ended || session == null || devTouched || !AtStake(selected)) { return; }
            hearts.Lose();
            heartRefresh = 0;
        }

        private bool BlockedByHearts(NavigationAction action, int index)
        {
            int target;
            int needed = 1;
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
                    target = navigator.LevelIndex;
                    // Chơi lại giữa chừng tốn một tim rồi mới vào lượt mới nên cần hai.
                    if (navigator.LeaveCostsLife && (navigator.Screen == ScreenState.Paused || navigator.Screen == ScreenState.Stuck)) { needed = 2; }
                    break;
                default:
                    return false;
            }

            if (target < 0 || target >= order.Length || !AtStake(target) || hearts.Count >= needed) { return false; }
            OfferHearts();
            return true;
        }

        private void OfferHearts()
        {
            if (Popups == null) { return; }
            int count = hearts.Count, wait = hearts.SecondsToNext;
            string clock = (wait / 60).ToString("00") + ":" + (wait % 60).ToString("00");
            string title = count == 0 ? "Thêm 1 tim" : "Còn " + count + " tim";
            string reason = count == 0 ? "Tim kế hồi sau " + clock + "." : "Chơi lại giữa chừng cần 2 tim.";
            Popups.ShowBuy(navigationView.HeartSprite, title, reason, gameConfig.HeartPrice, progress.Coins, () =>
            {
                if (hearts.TryBuy(gameConfig.HeartPrice))
                {
                    feedback.Play(SoundCue.Coin);
                    navigationView.RefreshCoins(progress.Coins);
                }

                heartRefresh = 0;
            }, null, "Mua 1 tim  ", "Chưa đủ xu. Tim kế hồi sau " + clock + ".", count == 0 ? "Hết tim!" : "Thiếu tim!");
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
