using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SqueakyLane.Core.Solver;

namespace SqueakyLane.Game
{
    public enum StuckStatus { Unknown, Winnable, Stuck }

    public readonly struct SearchBudget
    {
        private readonly long deadline;
        private SearchBudget(long deadline) { this.deadline = deadline; }
        public bool Expired => Stopwatch.GetTimestamp() >= deadline;
        public static SearchBudget Start(double milliseconds)
        {
            if (double.IsNaN(milliseconds) || double.IsInfinity(milliseconds) || milliseconds < 0)
                throw new ArgumentOutOfRangeException(nameof(milliseconds));
            return new SearchBudget(Stopwatch.GetTimestamp() + (long)(milliseconds * Stopwatch.Frequency / 1000.0));
        }
    }

    public sealed class StuckDetector : IDisposable
    {
        private readonly GameSession session;
        private readonly int maxStates;
        private PathSearch search;
        private bool started;
        public StuckStatus Status { get; private set; }
        // 042: đường thắng gần nhất đã biết. Có thể đã cũ, nên phải chạy lại bằng PathReplay rồi mới được tin.
        public IReadOnlyList<SolverMove> KnownPath { get; private set; }
        private int safeDepth;
        // Nước gần nhất để lùi về khi kẹt: sâu nhất đã chứng minh còn giải được, và luôn lùi ít nhất một nước.
        // Mọi trạng thái đứng trước một trạng thái giải được trên cùng đường đi cũng giải được.
        public int RescueDepth => Math.Max(0, Math.Min(safeDepth, session.UndoCount - 1));
        public StuckDetector(GameSession session, int maxStates)
        {
            this.session = session ?? throw new ArgumentNullException(nameof(session));
            if (maxStates < 1) throw new ArgumentOutOfRangeException(nameof(maxStates));
            this.maxStates = maxStates; session.Changed += OnChanged;
        }
        public StuckStatus Poll(SearchBudget budget)
        {
            if (budget.Expired || Status != StuckStatus.Unknown) return Status;
            if (!started) { search = new PathSearch(session.Level, session.State, maxStates); started = true; }
            while (!search.IsDone && !budget.Expired) search.Step(1);
            if (search.IsDone) Status = search.Result.Moves != null ? StuckStatus.Winnable : search.Result.Exhausted ? StuckStatus.Stuck : StuckStatus.Unknown;
            if (Status == StuckStatus.Winnable) { safeDepth = session.UndoCount; KnownPath = search.Result.Moves; }
            return Status;
        }
        // Đưa đường đã biết theo nước vừa đi, để chạm tiếp ngay vẫn có cái mà kiểm trong lúc đang dò lại.
        // Thử cả bản bỏ nước đầu: nếu vừa đi đúng nước đó thì đi lại lần nữa (bàn xoay, trụ) sẽ làm lệch.
        private void OnChanged()
        {
            Cancel();
            if (KnownPath == null) return;
            if (PathReplay.TryWin(session.Level, session.State, KnownPath, out var next)
                || PathReplay.TryWin(session.Level, session.State, KnownPath.Skip(1).ToArray(), out next)) KnownPath = next;
        }
        public void Cancel()
        {
            search = null; started = false; Status = StuckStatus.Unknown;
            safeDepth = Math.Min(safeDepth, session.UndoCount); // Đã lùi qua thì nhánh cũ không còn.
        }
        public void Dispose() { session.Changed -= OnChanged; Cancel(); KnownPath = null; }
    }
}
