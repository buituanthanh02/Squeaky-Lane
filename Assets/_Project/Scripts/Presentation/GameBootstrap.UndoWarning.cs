using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 040: sau Hoàn tác, nháy đỏ xe sẽ kẹt vì nước vừa lùi, và không cho đi lại đúng nước đó.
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
            focusAfterRescue = false;
            ClearStuckReason();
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
            ExplainTrap(undoWarning);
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

        // Chỉ xe sẽ kẹt nháy đỏ; chữ ngắn và to. Không riêng xe nào kẹt thì chỉ có chữ.
        private void ShowUndoWarning(UndoWarning warning)
        {
            foreach (int car in warning.Trapped)
            {
                board.Car(car).Warn();
            }

            string text = warning.Kind == UndoWarningKind.StillStuck ? "Vẫn kẹt, lùi thêm" : TrappedText(warning.Trapped);
            string size = Mathf.RoundToInt(feelConfig.UndoWarnTextScale * 100).ToString();
            navigationView.ShowMessage("<size=" + size + "%>" + text + "</size>", feelConfig.UndoWarnTextSeconds);
        }

        private string TrappedText(IReadOnlyList<int> trapped)
        {
            if (trapped.Count == 0) { return "Sẽ kẹt xe"; }
            if (trapped.Count > 1) { return trapped.Count + " xe bị kẹt"; }
            string name = CarName(trapped[0]);
            return char.ToUpper(name[0]) + name.Substring(1) + " bị kẹt";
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
