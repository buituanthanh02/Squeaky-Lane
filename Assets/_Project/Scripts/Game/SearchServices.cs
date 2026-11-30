using System;
using System.Diagnostics;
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
        private WinSearch search;
        private bool started;
        public StuckStatus Status { get; private set; }
        private int safeDepth;
        // Nước gần nhất để lùi về khi kẹt: sâu nhất đã chứng minh còn giải được, và luôn lùi ít nhất một nước.
        // Mọi trạng thái đứng trước một trạng thái giải được trên cùng đường đi cũng giải được.
        public int RescueDepth => Math.Max(0, Math.Min(safeDepth, session.UndoCount - 1));
        public StuckDetector(GameSession session, int maxStates)
        {
            this.session = session ?? throw new ArgumentNullException(nameof(session));
            if (maxStates < 1) throw new ArgumentOutOfRangeException(nameof(maxStates));
            this.maxStates = maxStates; session.Changed += Cancel;
        }
        public StuckStatus Poll(SearchBudget budget)
        {
            if (budget.Expired || Status != StuckStatus.Unknown) return Status;
            if (!started) { search = new WinSearch(session.Level, session.State, maxStates); started = true; }
            while (!search.IsDone && !budget.Expired) search.Step(1);
            if (search.IsDone) Status = search.Win ? StuckStatus.Winnable : search.Exhausted ? StuckStatus.Stuck : StuckStatus.Unknown;
            if (Status == StuckStatus.Winnable) safeDepth = session.UndoCount;
            return Status;
        }
        public void Cancel()
        {
            search = null; started = false; Status = StuckStatus.Unknown;
            safeDepth = Math.Min(safeDepth, session.UndoCount); // Đã lùi qua thì nhánh cũ không còn.
        }
        public void Dispose() { session.Changed -= Cancel; Cancel(); }
    }
}
