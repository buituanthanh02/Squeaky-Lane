using System;
using System.Collections.Generic;

namespace SqueakyLane.Game
{
    public enum ScreenState { LevelSelect, Playing, Paused, Won, Lost, Stuck, Failed, ConfirmLeave }
    public enum NavigationAction { SelectLevel, Pause, Resume, Back, Won, Lost, Restart, NextLevel, LevelSelect, Stuck, Rescue, GiveUp, OutOfUndos, Home, ConfirmLeave }
    public enum NavigationCommandKind { StartLevel, RestartLevel, EndLevel, PauseClock, ResumeClock, ShowScreen, ShowStuck, HideStuck, ShowHome }

    public readonly struct NavigationCommand
    {
        public NavigationCommandKind Kind { get; }
        public int LevelIndex { get; }
        public ScreenState Screen { get; }
        public NavigationCommand(NavigationCommandKind kind, int levelIndex = -1, ScreenState screen = ScreenState.LevelSelect)
        { Kind = kind; LevelIndex = levelIndex; Screen = screen; }
    }

    // Không biết Unity, timer hay session. Lớp nối bên ngoài thực hiện các lệnh theo đúng thứ tự trả về.
    public sealed class Navigator
    {
        public ScreenState Screen { get; private set; } = ScreenState.LevelSelect;
        public int LevelIndex { get; private set; } = -1;
        public int LevelCount { get; }
        public bool IsStuck { get; private set; }
        // 028: lượt đang chơi mà bỏ giữa chừng thì mất 1 tim. Lớp nối đặt khi nạp bãi (bãi tập: false).
        public bool LeaveCostsLife { get; set; }
        // Việc đang chờ xác nhận ở hộp mất tim: Restart, LevelSelect hoặc Home.
        public NavigationAction PendingLeave { get; private set; }
        private ScreenState leaveFrom;
        // 039: hộp Thất bại đang mở vì người chơi tự bỏ dở (không phải hết giờ hay kẹt).
        public bool LeftByChoice { get; private set; }
        // Bãi đứng hình: đang Tạm dừng, kể cả khi hộp mất tim mở từ Tạm dừng.
        public bool Frozen => Screen == ScreenState.Paused || Screen == ScreenState.ConfirmLeave && leaveFrom == ScreenState.Paused;
        public Navigator(int levelCount)
        {
            if (levelCount < 1) throw new ArgumentOutOfRangeException(nameof(levelCount));
            LevelCount = levelCount;
        }
        public IReadOnlyList<NavigationCommand> Handle(NavigationAction action, int levelIndex = -1)
        {
            switch (action)
            {
                case NavigationAction.SelectLevel:
                    if (Screen != ScreenState.LevelSelect) return None();
                    if (levelIndex < 0 || levelIndex >= LevelCount) throw new ArgumentOutOfRangeException(nameof(levelIndex));
                    return Start(levelIndex, false);
                case NavigationAction.Pause:
                    return Screen == ScreenState.Playing ? Dialog(ScreenState.Paused) : None();
                case NavigationAction.Resume:
                    // 028: ở hộp mất tim, "Chơi tiếp" và dấu X trả về đúng hộp vừa rời.
                    if (Screen == ScreenState.ConfirmLeave) return ReturnFromConfirm();
                    if (Screen != ScreenState.Paused) return None();
                    Screen = ScreenState.Playing;
                    return new[] { new NavigationCommand(NavigationCommandKind.ResumeClock), Show(Screen) };
                case NavigationAction.Back:
                    if (Screen == ScreenState.LevelSelect) return None();
                    if (Screen == ScreenState.Playing) return Dialog(ScreenState.Paused);
                    if (Screen == ScreenState.Paused || Screen == ScreenState.ConfirmLeave) return Handle(NavigationAction.Resume);
                    if (Screen == ScreenState.Stuck) return None(); // Kẹt xe phải chọn Hoàn tác hoặc Chơi lại.
                    return Select(); // Won/Lost đã kết thúc; Back về chọn, không tiếp tục màn cũ.
                case NavigationAction.Won:
                    return Screen == ScreenState.Playing ? Dialog(ScreenState.Won) : None();
                case NavigationAction.Lost:
                    return Screen == ScreenState.Playing ? Dialog(ScreenState.Lost) : None();
                case NavigationAction.Stuck:
                    return Screen == ScreenState.Playing && IsStuck ? Dialog(ScreenState.Stuck) : None();
                case NavigationAction.Rescue:
                    // Lớp nối đã lùi nước trước khi gửi lệnh này.
                    if (Screen != ScreenState.Stuck) return None();
                    Screen = ScreenState.Playing;
                    return new[] { new NavigationCommand(NavigationCommandKind.ResumeClock), Show(Screen) };
                case NavigationAction.GiveUp:
                    return Screen == ScreenState.Stuck ? Dialog(ScreenState.Failed) : None();
                case NavigationAction.OutOfUndos:
                    // 027: kẹt mà đã hết lượt hoàn tác thì không còn gì để chọn, thua luôn.
                    return Screen == ScreenState.Playing && IsStuck ? Dialog(ScreenState.Failed) : None();
                case NavigationAction.Restart:
                    if (Screen == ScreenState.LevelSelect || Screen == ScreenState.ConfirmLeave) return None();
                    return MustConfirm() ? Ask(action) : Start(LevelIndex, true);
                case NavigationAction.NextLevel:
                    if (Screen != ScreenState.Won) return None();
                    return LevelIndex + 1 < LevelCount ? Start(LevelIndex + 1, false) : Select();
                case NavigationAction.LevelSelect:
                    if (Screen == ScreenState.LevelSelect || Screen == ScreenState.ConfirmLeave) return None();
                    return MustConfirm() ? Ask(action) : Select();
                case NavigationAction.Home:
                    if (Screen == ScreenState.LevelSelect || Screen == ScreenState.ConfirmLeave) return None();
                    return MustConfirm() ? Ask(action) : Home();
                case NavigationAction.ConfirmLeave:
                    if (Screen != ScreenState.ConfirmLeave) return None();
                    // 039: chấp nhận mất tim thì báo đã mất, người chơi tự chọn Chơi lại hay Trang chủ.
                    LeftByChoice = true;
                    return Dialog(ScreenState.Failed);
                default: throw new ArgumentOutOfRangeException(nameof(action));
            }
        }
        public IReadOnlyList<NavigationCommand> SetStuck(bool stuck)
        {
            if (Screen != ScreenState.Playing || IsStuck == stuck) return None();
            IsStuck = stuck;
            return new[] { new NavigationCommand(stuck ? NavigationCommandKind.ShowStuck : NavigationCommandKind.HideStuck) };
        }
        // Chỉ hỏi khi lượt còn dang dở: Tạm dừng hoặc hộp Kẹt xe. Hộp Thắng/Thua thì lượt đã xong.
        private bool MustConfirm() => LeaveCostsLife && (Screen == ScreenState.Paused || Screen == ScreenState.Stuck);
        private IReadOnlyList<NavigationCommand> Ask(NavigationAction action)
        {
            PendingLeave = action; leaveFrom = Screen; Screen = ScreenState.ConfirmLeave;
            // Đồng hồ đã dừng từ hộp trước; giữ nguyên trạng thái kẹt để quay lại không mất.
            return new[] { Show(Screen) };
        }
        private IReadOnlyList<NavigationCommand> ReturnFromConfirm()
        {
            Screen = leaveFrom;
            return new[] { Show(Screen) };
        }
        // Về main menu: như rời màn, thêm lệnh mở main menu.
        private IReadOnlyList<NavigationCommand> Home()
        {
            var commands = new List<NavigationCommand>(Select()) { new NavigationCommand(NavigationCommandKind.ShowHome) };
            return commands;
        }
        private IReadOnlyList<NavigationCommand> Start(int index, bool restart)
        {
            LevelIndex = index; Screen = ScreenState.Playing; IsStuck = false; LeftByChoice = false;
            return new[] {
                new NavigationCommand(NavigationCommandKind.HideStuck),
                new NavigationCommand(restart ? NavigationCommandKind.RestartLevel : NavigationCommandKind.StartLevel, index),
                new NavigationCommand(NavigationCommandKind.ResumeClock), Show(Screen)
            };
        }
        private IReadOnlyList<NavigationCommand> Dialog(ScreenState screen)
        {
            Screen = screen;
            // Pause giữ trạng thái banner để Resume không làm mất thông tin kẹt.
            if (screen == ScreenState.Paused) return new[] { new NavigationCommand(NavigationCommandKind.PauseClock), Show(screen) };
            IsStuck = false;
            return new[] { new NavigationCommand(NavigationCommandKind.HideStuck), new NavigationCommand(NavigationCommandKind.PauseClock), Show(screen) };
        }
        private IReadOnlyList<NavigationCommand> Select()
        {
            Screen = ScreenState.LevelSelect; LevelIndex = -1; IsStuck = false; LeftByChoice = false;
            return new[] {
                new NavigationCommand(NavigationCommandKind.PauseClock), new NavigationCommand(NavigationCommandKind.EndLevel),
                new NavigationCommand(NavigationCommandKind.HideStuck), Show(Screen)
            };
        }
        private static NavigationCommand Show(ScreenState screen) => new NavigationCommand(NavigationCommandKind.ShowScreen, screen: screen);
        private static NavigationCommand[] None() => Array.Empty<NavigationCommand>();
    }
}
