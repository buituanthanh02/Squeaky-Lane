using System.Collections.Generic;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 040: sau Hoàn tác, nháy đỏ xe liên quan tới nước làm kẹt, nói rõ, và không cho đi lại đúng nước đó.
    public sealed partial class GameBootstrap
    {
        private UndoWarning undoWarning;
        private BlockedMoves blockedMoves;
        // Các nước vừa bị lùi còn chờ xét, theo đúng thứ tự đã đi; bãi lúc lùi xong.
        private readonly Queue<(GameState state, SolverMove move)> undoneSteps = new Queue<(GameState, SolverMove)>();
        private GameState afterUndo;

        private void ResetUndoWarning()
        {
            undoWarning = null;
            undoneSteps.Clear();
            blockedMoves = new BlockedMoves(session.Level);
        }

        // Ghi lại các nước từ độ sâu sắp lùi về. Phải gọi TRƯỚC khi lùi.
        private List<(GameState, SolverMove)> StepsFrom(int depth)
        {
            var steps = new List<(GameState, SolverMove)>();
            for (int i = depth; session.TryStepAt(i, out var state, out var move); i++) { steps.Add((state, move)); }
            return steps;
        }

        // Gọi SAU khi lùi. Hộp Kẹt xe có thể lùi nhiều nước, thủ phạm là nước đầu tiên làm hết đường thắng.
        // Bài dạy cố ý cho đi sai nên không cảnh báo.
        private void BeginUndoWarning(List<(GameState, SolverMove)> steps)
        {
            undoWarning = null;
            undoneSteps.Clear();
            if (tutorial.Active) { return; }
            foreach (var step in steps) { undoneSteps.Enqueue(step); }
            afterUndo = session.State;
            NextUndoStep();
        }

        private void NextUndoStep()
        {
            undoWarning = null;
            if (undoneSteps.Count == 0) { return; }
            var step = undoneSteps.Dequeue();
            undoWarning = new UndoWarning(session.Level, step.state, step.move, gameConfig.SearchMaxStates);
        }

        private void PollUndoWarning()
        {
            if (undoWarning == null)
            {
                return;
            }

            // Người chơi đã đi tiếp thì lời cảnh báo hết hợp.
            if (session.State != afterUndo)
            {
                undoWarning = null;
                return;
            }

            var kind = undoWarning.Poll(SearchBudget.Start(gameConfig.BoosterSearchMilliseconds));
            if (kind == UndoWarningKind.Searching)
            {
                return;
            }

            if (kind == UndoWarningKind.None)
            {
                NextUndoStep();
                return;
            }

            blockedMoves.Add(undoWarning);
            // Đợi xe lùi về tới chỗ rồi mới nháy.
            if (!CanPlay || clockPaused || animator.IsBusy || mechanicsDirty)
            {
                return;
            }

            ShowUndoWarning(undoWarning);
            undoWarning = null;
        }

        private bool RefuseBlocked(SolverMove command)
        {
            if (blockedMoves == null || tutorial.Active || !blockedMoves.Find(session.State, command, out var warning))
            {
                return false;
            }

            ShowUndoWarning(warning);
            feedback.Play(SoundCue.StopWall);
            feedback.Blocked();
            return true;
        }

        private void ShowUndoWarning(UndoWarning warning)
        {
            bool culprit = warning.Kind == UndoWarningKind.Culprit;
            if (culprit && warning.Move.Kind == SolverMoveKind.MoveCar)
            {
                board.Car(warning.Move.Index).Warn();
            }

            foreach (int car in warning.Trapped)
            {
                board.Car(car).Warn();
            }

            navigationView.ShowMessage(culprit ? CulpritText(warning) : "Vẫn kẹt, hoàn tác thêm", feelConfig.UndoWarnTextSeconds);
        }

        private string CulpritText(UndoWarning warning)
        {
            var move = warning.Move;
            string cause = move.Kind == SolverMoveKind.RotateTable ? "Đừng xoay bàn đó"
                : move.Kind == SolverMoveKind.RotatePylon ? "Đừng xoay trụ đó"
                : "Đừng cho " + CarName(move.Index) + " đi hướng đó";
            // Khung thông báo thấp: thu khoảng cách dòng để hai dòng nằm gọn.
            return "<line-height=72%>" + cause + ":\n"+ TrappedText(warning.Trapped) + " sẽ kẹt";
        }

        private string TrappedText(IReadOnlyList<int> trapped)
        {
            if (trapped.Count == 0) { return "bãi"; }
            if (trapped.Count == 1) { return CarName(trapped[0]); }
            return trapped.Count == 2 ? CarName(trapped[0]) + " và " + CarName(trapped[1]) : trapped.Count + " xe";
        }

        private string CarName(int car)
        {
            switch (session.State.CarAt(car).Color)
            {
                case TileColor.Pink: return "xe hồng";
                case TileColor.Blue: return "xe xanh dương";
                case TileColor.Yellow: return "xe vàng";
                case TileColor.Green: return "xe xanh lá";
                case TileColor.Orange: return "xe cam";
                case TileColor.Purple: return "xe tím";
                default: return "xe đó";
            }
        }
    }
}
