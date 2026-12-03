using System;
using System.Collections.Generic;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;

namespace SqueakyLane.Game
{
    // None = nước vừa lùi không có lỗi (hoặc chưa chứng minh được); Culprit = chính nước đó làm kẹt;
    // StillStuck = lùi rồi mà bãi vẫn kẹt, lỗi nằm ở nước sớm hơn.
    public enum UndoWarningKind { Searching, None, Culprit, StillStuck }

    // 040: sau khi Hoàn tác, xét nước vừa lùi có làm bãi hết đường thắng không và xe nào kẹt vì nó.
    public sealed class UndoWarning
    {
        private readonly LevelDef level;
        private readonly int maxStates;
        private readonly GameState restored, undone;
        private readonly List<int> trapped = new List<int>(4);
        private WinSearch search;
        private ExitScan scan;
        private bool checkingRestored;
        private UndoWarningKind pending;
        public SolverMove Move { get; }
        public GameState Restored => restored;
        public UndoWarningKind Kind { get; private set; }
        // Xe không còn đường ra; có thể rỗng (kẹt vì các xe vướng nhau, không riêng xe nào).
        public IReadOnlyList<int> Trapped => trapped;

        public UndoWarning(LevelDef level, GameState restored, SolverMove move, int maxStates)
        {
            this.level = level ?? throw new ArgumentNullException(nameof(level));
            this.restored = restored ?? throw new ArgumentNullException(nameof(restored));
            this.maxStates = maxStates;
            Move = move;
            var result = move.Apply(level, restored, false);
            undone = result.State;
            if (!result.Moved) { Kind = UndoWarningKind.None; return; }
            search = new WinSearch(level, undone, maxStates);
        }

        public UndoWarningKind Poll(SearchBudget budget)
        {
            while (Kind == UndoWarningKind.Searching && !budget.Expired)
            {
                if (scan != null) StepScan();
                else StepSearch();
            }

            return Kind;
        }

        private void StepSearch()
        {
            if (!search.Step(16)) return;
            if (!checkingRestored)
            {
                // Nước vừa lùi vẫn thắng được, hoặc hết ngân sách chưa chứng minh được: không cảnh báo.
                if (search.Win || !search.Exhausted) { Kind = UndoWarningKind.None; return; }
                checkingRestored = true;
                search = new WinSearch(level, restored, maxStates);
                return;
            }

            if (search.Win) { pending = UndoWarningKind.Culprit; scan = new ExitScan(level, undone, maxStates); }
            else if (search.Exhausted) { pending = UndoWarningKind.StillStuck; scan = new ExitScan(level, restored, maxStates); }
            else Kind = UndoWarningKind.None;
        }

        private void StepScan()
        {
            if (!scan.Step(16)) return;
            for (int i = 0; i < restored.CarCount; i++)
            {
                if (restored.CarAt(i).Alive && scan.Trapped(i)) trapped.Add(i);
            }

            Kind = pending;
        }
    }

    // Các nước đã biết là làm kẹt trong lượt này. Chỉ chặn đúng lúc bãi giống hệt lúc đó.
    public sealed class BlockedMoves
    {
        private readonly StateKeyEncoder encoder;
        private readonly List<Entry> entries = new List<Entry>(4);

        public BlockedMoves(LevelDef level) { encoder = new StateKeyEncoder(level); }

        public void Add(UndoWarning warning)
        {
            if (warning.Kind != UndoWarningKind.Culprit || Find(warning.Restored, warning.Move, out _)) return;
            entries.Add(new Entry { State = encoder.Encode(warning.Restored), Warning = warning });
        }

        public bool Find(GameState state, SolverMove move, out UndoWarning warning)
        {
            warning = null;
            if (entries.Count == 0) return false;
            var key = encoder.Encode(state);
            foreach (var entry in entries)
            {
                var blocked = entry.Warning.Move;
                if (blocked.Kind != move.Kind || blocked.Index != move.Index || blocked.Sign != move.Sign || !entry.State.Equals(key)) continue;
                warning = entry.Warning;
                return true;
            }

            return false;
        }

        private struct Entry
        {
            public StateKey State;
            public UndoWarning Warning;
        }
    }
}
