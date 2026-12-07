using System.Collections.Generic;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 042: giải thích đúng lúc chuyện người chơi gặp ngoài bài dạy: kẹt xe, hết giờ, xe nhấp nháy sau Hoàn tác.
    // Lần đầu thì đợi người chơi chạm; những lần sau chỉ dừng một nhịp rồi đi tiếp.
    // Chuyện kẹt xe chỉ giải thích ở màn gặp đầu tiên; sang màn khác thì chỉ còn xe nháy đỏ.
    public sealed partial class GameBootstrap
    {
        private const string StuckKind = "stuck", TrapKind = "trap", TimeUpTip = "tip-time";
        // Quá lâu chưa tìm xong xe nào kẹt thì thôi, không bắt người chơi đợi.
        private const float StuckScanSeconds = 1.5f;
        private const int MaxFocus = 8;
        private readonly List<TutorialTarget> tipTargets = new List<TutorialTarget>(MaxFocus);
        private ExitScan stuckScan;
        private bool stuckTipShown;
        // Mốc (theo stuckWait) mà trước đó chưa mở hộp, để kịp thấy xe nháy đỏ.
        private float stuckHold;

        private void ResetTips()
        {
            progress.ResetTutorial(TimeUpTip);
            progress.ResetStuckLesson(StuckKind, TrapKind);
        }

        private bool ShowOnce(string key, string first, string again)
        {
            bool seen = progress.TutorialSeen(key);
            if (!tutorial.ShowTip(seen ? again : first, tipTargets, seen ? feelConfig.LoseFocusSeconds : 0)) { return false; }
            progress.MarkTutorialSeen(key);
            return true;
        }

        private bool TeachStuck(string kind) =>
            progress.StuckLessonOpen(order[selected]) && progress.StuckLessonShown(kind) < feelConfig.StuckTipRepeats;

        private bool ShowStuckLesson(string kind, string first, string again)
        {
            bool seen = progress.StuckLessonShown(kind) > 0;
            if (!tutorial.ShowTip(seen ? again : first, tipTargets, seen ? feelConfig.LoseFocusSeconds : 0)) { return false; }
            progress.RecordStuckLesson(kind, order[selected]);
            return true;
        }

        private void BeginStuckReason()
        {
            // Kẹt khi đang chơi nốt bài dạy: cất bài, lần chơi lại sẽ dạy lại.
            tutorial.End();
            stuckTipShown = false;
            stuckHold = 0;
            stuckScan = new ExitScan(session.Level, session.State, gameConfig.SearchMaxStates);
        }

        private void ClearStuckReason()
        {
            stuckScan = null;
            if (stuckTipShown && tutorial != null) { tutorial.CloseTip(); }
            stuckTipShown = false;
        }

        // true = còn đang tìm hoặc đang chỉ cho người chơi xem, chưa mở hộp.
        private bool ExplainingStuck(float waited)
        {
            if (stuckScan != null)
            {
                var budget = SearchBudget.Start(gameConfig.SearchMilliseconds);
                while (!stuckScan.IsDone && !budget.Expired) { stuckScan.Step(16); }
                if (!stuckScan.IsDone && waited < StuckScanSeconds) { return true; }
                ShowStuckReason(stuckScan, waited);
                stuckScan = null;
            }

            // Lời đã đóng thì quên đi, kẻo lúc rời thế kẹt lại đóng nhầm lời cảnh báo sau Hoàn tác.
            if (!tutorial.TipOpen) { stuckTipShown = false; }
            return tutorial.TipOpen || waited < stuckHold;
        }

        private void ShowStuckReason(ExitScan scan, float waited)
        {
            var trapped = new List<int>(4);
            for (int i = 0; i < session.State.CarCount; i++)
            {
                if (session.State.CarAt(i).Alive && scan.Trapped(i)) { trapped.Add(i); }
            }

            // Xe hết đường luôn nháy đỏ, có hay không có lời giải thích.
            foreach (int car in trapped) { board.Car(car).Warn(); }
            if (TeachStuck(StuckKind))
            {
                // Không riêng xe nào hết đường: các xe đang chặn nhau, soi cả bãi còn lại.
                if (trapped.Count > 0) { FocusCars(trapped); }
                else { FocusRemaining(); }

                string who = trapped.Count == 0 ? "Các xe đang chặn nhau" : Capital(TrappedNames(trapped)) + " hết đường ra";
                stuckTipShown = ShowStuckLesson(StuckKind, "Kẹt xe! " + who + ", không còn cách thắng. Hãy lùi lại hoặc chơi lại", "Kẹt xe! " + who);
            }

            if (!stuckTipShown && trapped.Count > 0) { stuckHold = waited + feelConfig.LoseFocusSeconds; }
        }

        private void ExplainTimeUp()
        {
            tutorial.End();
            FocusRemaining();
            int left = 0;
            for (int i = 0; i < session.State.CarCount; i++) { if (session.State.CarAt(i).Alive) { left++; } }
            if (tipTargets.Count >= MaxFocus) { tipTargets.RemoveAt(tipTargets.Count - 1); }
            tipTargets.Add(new TutorialTarget(TutorialTargetKind.Clock));
            string hint = inventory.IsUnlocked(BoosterKind.Freeze) ? " Lần sau thử Đóng băng nhé" : "";
            if (!ShowOnce(TimeUpTip, "Hết giờ là thua! Bãi còn " + left + " xe chưa ra." + hint, "Hết giờ! Còn " + left + " xe trong bãi"))
            {
                SetMessage("Hết giờ!");
            }
        }

        // Sau Hoàn tác: chỉ ra xe sẽ kẹt (xe nháy đỏ do ShowUndoWarning lo ở mọi màn).
        private void ExplainTrap(UndoWarning warning)
        {
            if (!TeachStuck(TrapKind)) { return; }
            if (warning.Trapped.Count > 0) { FocusCars(warning.Trapped); }
            else
            {
                tipTargets.Clear();
                var kind = warning.Move.Kind == SolverMoveKind.RotatePylon ? TutorialTargetKind.Pylon : TutorialTargetKind.Car;
                tipTargets.Add(new TutorialTarget(kind, warning.Move.Index));
            }

            string who = warning.Trapped.Count == 0 ? "bãi" : TrappedNames(warning.Trapped);
            string first, again;
            if (warning.Kind == UndoWarningKind.StillStuck)
            {
                first = again = "Vẫn còn kẹt: " + who + " chưa có đường ra. Hãy lùi thêm";
            }
            else
            {
                first = "Nước vừa lùi sẽ làm " + who + " kẹt. Nước đó đã bị khóa, hãy đi cách khác";
                again = Capital(who) + " sẽ kẹt nếu đi lại nước đó";
            }

            if (ShowStuckLesson(TrapKind, first, again)) { navigationView.ShowMessage(""); }
        }

        private void FocusCars(IReadOnlyList<int> cars)
        {
            tipTargets.Clear();
            for (int i = 0; i < cars.Count && i < MaxFocus; i++) { tipTargets.Add(new TutorialTarget(TutorialTargetKind.Car, cars[i])); }
        }

        private void FocusRemaining()
        {
            tipTargets.Clear();
            for (int i = 0; i < session.State.CarCount && tipTargets.Count < MaxFocus; i++)
            {
                if (session.State.CarAt(i).Alive) { tipTargets.Add(new TutorialTarget(TutorialTargetKind.Car, i)); }
            }
        }

        private string TrappedNames(IReadOnlyList<int> cars) => cars.Count == 1 ? CarName(cars[0]) : cars.Count + " xe";

        private static string Capital(string text) => char.ToUpper(text[0]) + text.Substring(1);
    }
}
