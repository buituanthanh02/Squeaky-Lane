using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 040: bảng vào màn (bấm nút màn ở trang chủ) và Đóng băng chọn trước.
    public sealed partial class GameBootstrap
    {
        private int introIndex = -1;
        private bool freezePicked, freezePending;

        private LevelIntroDialog LevelIntro => navigationView.LevelIntro;

        private void BindLevelIntro()
        {
            navigationView.PlayPressed += OpenLevelIntro;
            if (LevelIntro == null) { return; }
            LevelIntro.Theme = navigationView.Theme;
            LevelIntro.FreezePressed += ToggleIntroFreeze;
            LevelIntro.PlayPressed += PlayFromIntro;
            LevelIntro.ClosePressed += () => { PlayClick(); LevelIntro.Hide(); };
        }

        private void OpenLevelIntro(int index)
        {
            if (LevelIntro == null)
            {
                Navigate(NavigationAction.SelectLevel, index);
                return;
            }

            if (transitioning || !progress.IsUnlocked(order, index, UnlockAll)) { return; }
            introIndex = index;
            freezePicked = freezePending = false;
            LevelIntro.Show(index + 1, progress.Stars(order[index]), progress.BestCombo(order[index]));
            RefreshIntroFreeze();
        }

        private void RefreshIntroFreeze()
        {
            var json = configs.Level(order[introIndex]);
            LevelJsonLoader.Load(json.text, json.name, out var metadata);
            bool timed = new LevelSetup(metadata, introIndex, gameConfig.TutorialLevelsUntimed, gameConfig.BaseSeconds,
                gameConfig.SecondsPerMove, gameConfig.UnknownMinimumMoves).TimeLimit > 0;
            bool open = DevUnlimited || inventory.IsUnlocked(BoosterKind.Freeze);
            var slot = Hud != null ? Hud.Slot(BoosterKind.Freeze) : null;
            LevelIntro.ShowFreeze(timed, open ? 0 : gameConfig.BoosterUnlockLevel(BoosterKind.Freeze),
                DevUnlimited ? -1 : inventory.Count(BoosterKind.Freeze), freezePicked, slot != null ? slot.Icon : null);
        }

        private void ToggleIntroFreeze()
        {
            PlayClick();
            if (!freezePicked && !DevUnlimited && inventory.Count(BoosterKind.Freeze) == 0)
            {
                // Hết lượt: hộp mua có sẵn; mua được thì chọn luôn.
                var slot = Hud != null ? Hud.Slot(BoosterKind.Freeze) : null;
                Popups?.ShowBuy(slot != null ? slot.Icon : null, BoosterName(BoosterKind.Freeze), BoosterText(BoosterKind.Freeze),
                    gameConfig.BoosterPrice(BoosterKind.Freeze), progress.Coins, () =>
                    {
                        if (inventory.TryBuy(BoosterKind.Freeze))
                        {
                            feedback.Play(SoundCue.Coin);
                            navigationView.RefreshCoins(progress.Coins);
                            freezePicked = true;
                        }

                        RefreshIntroFreeze();
                    }, null);
                return;
            }

            freezePicked = !freezePicked;
            RefreshIntroFreeze();
        }

        private void PlayFromIntro()
        {
            PlayClick();
            freezePending = freezePicked;
            LevelIntro.Hide();
            Navigate(NavigationAction.SelectLevel, introIndex);
        }

        // Nút Back của Android khi bảng vào màn đang mở: đóng hộp mua trước, rồi tới bảng.
        private bool BackFromLevelIntro()
        {
            if (LevelIntro == null || !LevelIntro.IsOpen) { return false; }
            if (Popups != null && Popups.IsOpen) { Popups.Back(); }
            else { LevelIntro.Hide(); }
            return true;
        }

        // Gọi sau băng "Màn khó", các bảng giới thiệu và bài dạy: dùng lượt Đóng băng đã chọn, một lần.
        private void UsePickedFreeze()
        {
            if (!freezePending || session == null || transitioning || selected != introIndex || tutorial.Active) { return; }
            freezePending = false;
            if (!DevUnlimited && inventory.Count(BoosterKind.Freeze) == 0) { return; }
            if (Hud == null) { FirePickedFreeze(); return; }
            Hud.PlayFreezeLoad(() => CanPlay && !clockPaused, FreezeLoadSound, FirePickedFreeze);
        }

        // Tiếng cho từng đoạn, mượn bộ tiếng sẵn có: hiện ra, xì hơi (hai nhịp tụt cao độ), bị hút, vào nút.
        private void FreezeLoadSound(LoadStage stage)
        {
            switch (stage)
            {
                case LoadStage.Appear: feedback.Play(SoundCue.ComboUp); break;
                case LoadStage.Fly: feedback.Play(SoundCue.RecordWhoosh, 1.5f); break;
                case LoadStage.FlyAgain: feedback.Play(SoundCue.RecordWhoosh, 1.15f); break;
                case LoadStage.Suck: feedback.Play(SoundCue.Tele, .85f); break;
                default: feedback.Play(SoundCue.RecordSlam, 1.2f); break;
            }
        }

        // Biểu tượng đã chui vào nút: lúc này mới đóng băng, trừ lượt và bắn tia.
        private void FirePickedFreeze()
        {
            if (!timer.Freeze(gameConfig.FreezeSeconds) || !Pay(BoosterKind.Freeze)) { return; }
            feedback.Play(SoundCue.Hint);
            if (Hud != null) { Hud.PlayBeam(BoosterKind.Freeze, navigationView.ClockRect); }
        }
    }
}
