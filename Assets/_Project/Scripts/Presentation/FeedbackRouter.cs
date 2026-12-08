using SqueakyLane.Core.Model;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // Gom âm/rung và công tắc cài đặt; không sở hữu trạng thái luật hoặc điều hướng.
    public sealed class FeedbackRouter
    {
        private readonly SfxPlayer sfx;
        private readonly Haptics haptics;
        private readonly MusicPlayer music;
        private readonly ProgressStore progress;
        private readonly FeelConfig feel;
        private InputController input;
        private ActionAnimator animator;
        private NavigationView navigation;
        public FeedbackRouter(SfxPlayer player, Haptics vibration, FeelConfig feel, ProgressStore store, MusicPlayer background = null)
        {
            sfx = player;
            haptics = vibration;
            progress = store;
            this.feel = feel;
            if (sfx != null)
            {
                sfx.Configure(feel, progress);
            }

            if (haptics != null)
            {
                haptics.Configure(feel, progress);
            }

            music = background;
            if (music != null)
            {
                music.Configure(feel, progress);
            }
        }

        public void InMenu(bool value) { if (music != null) { music.InMenu(value); } }
        public void RushMusic(bool value) { if (music != null) { music.Rush(value); } }

        public void Connect(InputController commands, ActionAnimator animation, NavigationView view)
        {
            Disconnect();
            input = commands;
            animator = animation;
            navigation = view;
            input.CarSelected += SelectedCar;
            animator.EventStarted += VisualEvent;
            animator.CarStarted += CarStarted;
            animator.WashStarted += Washing;
            animator.TunnelLeft += Shone;
            if (navigation != null)
            {
                navigation.ButtonClicked += UiClicked;
                navigation.SoundChanged += SoundChanged;
                navigation.HapticsChanged += HapticsChanged;
                navigation.MusicChanged += MusicChanged;
            }
        }

        public void Disconnect()
        {
            if (input != null)
            {
                input.CarSelected -= SelectedCar;
            }

            if (animator != null)
            {
                animator.EventStarted -= VisualEvent;
                animator.CarStarted -= CarStarted;
                animator.WashStarted -= Washing;
                animator.TunnelLeft -= Shone;
            }

            if (navigation != null)
            {
                navigation.ButtonClicked -= UiClicked;
                navigation.SoundChanged -= SoundChanged;
                navigation.HapticsChanged -= HapticsChanged;
                navigation.MusicChanged -= MusicChanged;
            }

            input = null;
            animator = null;
            navigation = null;
        }

        public void Play(SoundCue cue)
        {
            if (sfx != null)
            {
                sfx.Play(cue);
            }

            // 030: hoàn tác và booster rung nhẹ theo đúng tiếng của chúng.
            if (cue == SoundCue.Undo || cue == SoundCue.Hint)
            {
                Pulse(HapticKind.Tap);
            }
        }

        // 042: tiếng đếm ngược; chỉ vài giây cuối mới kèm rung để không rung suốt.
        public void Countdown(bool lastSeconds)
        {
            if (!lastSeconds || feel == null) { Play(SoundCue.Countdown); return; }
            Play(SoundCue.Countdown, feel.LowTimeLastPitch);
            Pulse(HapticKind.Tap);
        }

        // 042: mỗi đồng xu về ô có tiếng và một nhịp rung (người làm chọn); muốn thưa thì chỉnh cấu hình.
        // Xu trong cùng một chùm cao dần lên; ngừng quá CoinChainSeconds thì tính chùm mới.
        private const float CoinChainSeconds = .4f;
        private float nextCoinPulse, lastCoin = float.NegativeInfinity;
        private int coinChain;
        public void CoinLanded()
        {
            float now = UnityEngine.Time.unscaledTime;
            coinChain = now - lastCoin < CoinChainSeconds ? coinChain + 1 : 0;
            lastCoin = now;
            Play(SoundCue.Coin, feel == null ? 1 : 1 + feel.CoinPitchStep * coinChain);
            if (feel == null || haptics == null || now < nextCoinPulse) { return; }
            nextCoinPulse = now + feel.CoinHapticGapSeconds;
            haptics.Tick();
        }

        // 040: cùng một tiếng nhưng đổi cao độ; không kèm rung.
        public void Play(SoundCue cue, float pitchScale)
        {
            if (sfx != null)
            {
                sfx.Play(cue, pitchScale);
            }
        }

        // 030: lệnh chạy xe bị chặn ngay: rung đôi (nhịp "dừng" theo sau yếu hơn nên bị bỏ).
        public void Blocked() => Pulse(HapticKind.Blocked);

        // Cú đập đáng nhớ (kỷ lục mới): tiếng kèm rung mạnh.
        public void Impact(SoundCue cue)
        {
            Play(cue);
            Pulse(HapticKind.Result);
        }

        public void StopAll()
        {
            if (sfx != null)
            {
                sfx.StopAll();
            }
        }

        public void Result(bool won)
        {
            Play(won ? SoundCue.Won : SoundCue.Lost);
            Pulse(HapticKind.Result);
        }

        private void Pulse(HapticKind kind)
        {
            if (haptics != null)
            {
                haptics.Pulse(kind);
            }
        }

        private void VisualEvent(MoveEventKind kind, StopReason? reason)
        {
            bool heard = kind == MoveEventKind.Spray && animator != null && animator.SprayAlreadyHeard;
            if (sfx != null && !heard)
            {
                // 033: tiếng ra cổng leo theo số xe đã ra; xe cuối thì nhạc hạ nhỏ nhường chỗ.
                if (kind == MoveEventKind.Exit && animator != null)
                {
                    sfx.PlayExit(animator.ExitNumber, animator.ExitWasLast, animator.ExitCombo);
                    if (animator.ExitWasLast && progress.SoundEnabled && music != null) { music.Duck(); }
                }
                else { sfx.PlayEvent(kind, reason); }
            }

            if (kind == MoveEventKind.Stop)
            {
                bool hard = animator != null && feel != null && animator.LastSlideCells >= feel.HapticCrashCells;
                Pulse(hard ? HapticKind.Crash : HapticKind.Bump);
            }
            else if (kind == MoveEventKind.Exit || kind == MoveEventKind.Push)
            {
                Pulse(HapticKind.Bump);
            }
            else if (kind == MoveEventKind.Rotate || kind == MoveEventKind.Pyl || kind == MoveEventKind.Tele)
            {
                Pulse(HapticKind.Tap);
            }
        }

        private void SelectedCar()
        {
            Play(SoundCue.SelectCar);
            Pulse(HapticKind.Tap);
        }
        private void CarStarted() => Play(SoundCue.Move);
        private void Washing() => Play(SoundCue.Spray);
        // 036: tiếng "ting" khi xe lùi ra khỏi hầm, sạch bóng.
        private void Shone(CarView car) => Play(SoundCue.Shine);
        private void UiClicked() => Play(SoundCue.Ui);
        private void SoundChanged(bool enabled)
        {
            progress.SoundEnabled = enabled;
            if (!enabled)
            {
                StopAll();
            }

            navigation.RefreshSettings(progress);
        }

        private void MusicChanged(bool enabled)
        {
            progress.MusicEnabled = enabled;
            if (music != null)
            {
                music.Refresh();
            }

            navigation.RefreshSettings(progress);
        }

        private void HapticsChanged(bool enabled)
        {
            progress.HapticsEnabled = enabled;
            navigation.RefreshSettings(progress);
            if (enabled)
            {
                Pulse(HapticKind.Bump);
            }
        }
    }
}
