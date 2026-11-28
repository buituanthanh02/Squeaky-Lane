using System;
using System.Collections.Generic;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Rules;
using SqueakyLane.Core.Solver;

namespace SqueakyLane.Game
{
    // 029: bốn ô booster ở đáy màn chơi, theo đúng thứ tự trái → phải. Chỉ thêm cuối.
    public enum BoosterKind { Undo = 0, Freeze = 1, Crane = 2, Solve = 3 }

    // Số lượt booster đã tặng/mua (lưu chung cho mọi màn). Hoàn tác không nằm ở đây:
    // nó dùng quỹ riêng mỗi lượt chơi (UndoAllowance).
    public sealed class BoosterInventory
    {
        private readonly ProgressStore progress;
        private readonly GameConfig config;

        public BoosterInventory(ProgressStore progress, GameConfig config)
        {
            this.progress = progress ?? throw new ArgumentNullException(nameof(progress));
            this.config = config != null ? config : throw new ArgumentNullException(nameof(config));
        }

        public static bool IsStocked(BoosterKind kind) => kind != BoosterKind.Undo;

        // Đã mở khóa = đã từng vào tới màn mở khóa. Chơi lại màn cũ vẫn dùng được.
        public bool IsUnlocked(BoosterKind kind) => !IsStocked(kind) || progress.BoosterGranted(kind);

        public int Count(BoosterKind kind) => IsStocked(kind) ? progress.BoosterCount(kind) : 0;

        // Gọi khi vào màn thứ levelNumber (đếm từ 1). Trả true đúng một lần: lúc vừa mở khóa và tặng lượt.
        public bool TryUnlock(BoosterKind kind, int levelNumber)
        {
            if (!IsStocked(kind) || progress.BoosterGranted(kind) || levelNumber < config.BoosterUnlockLevel(kind))
            {
                return false;
            }

            progress.SetBoosterCount(kind, progress.BoosterCount(kind) + config.BoosterGrant);
            progress.MarkBoosterGranted(kind);
            return true;
        }

        public bool Consume(BoosterKind kind)
        {
            int count = Count(kind);
            if (count <= 0)
            {
                return false;
            }

            progress.SetBoosterCount(kind, count - 1);
            return true;
        }

        // Hết lượt: mua đúng một lượt bằng xu.
        public bool TryBuy(BoosterKind kind)
        {
            if (!IsStocked(kind) || !IsUnlocked(kind) || !progress.SpendCoins(config.BoosterPrice(kind)))
            {
                return false;
            }

            progress.SetBoosterCount(kind, progress.BoosterCount(kind) + 1);
            return true;
        }
    }

    public enum BoosterSearchStatus { Searching, Ready, Refused }

    // Xe cẩu: kiểm trước bãi sau khi cẩu còn thắng được không, chia theo frame.
    // Chỉ Ready (đã chứng minh còn đường thắng) mới được cẩu và trừ lượt.
    public sealed class CraneCheck
    {
        private readonly WinSearch search;
        public int Car { get; }
        public BoosterSearchStatus Status { get; private set; }
        // true khi từ chối vì chắc chắn sẽ kẹt; false khi hết ngân sách mà chưa kết luận.
        public bool WouldStick { get; private set; }

        public CraneCheck(GameSession session, int car, int maxStates)
        {
            if (session == null)
            {
                throw new ArgumentNullException(nameof(session));
            }

            Car = car;
            var removed = CraneRule.Remove(session.Level, session.State, car);
            if (!removed.Moved)
            {
                Status = BoosterSearchStatus.Refused;
                return;
            }

            search = new WinSearch(session.Level, removed.State, maxStates);
        }

        public BoosterSearchStatus Poll(SearchBudget budget)
        {
            if (Status != BoosterSearchStatus.Searching)
            {
                return Status;
            }

            while (!search.IsDone && !budget.Expired)
            {
                search.Step(1);
            }

            if (search.IsDone)
            {
                Status = search.Win ? BoosterSearchStatus.Ready : BoosterSearchStatus.Refused;
                WouldStick = !search.Win && search.Exhausted;
            }

            return Status;
        }
    }

    // Giải hộ: tìm đường ít nước nhất rồi lấy vài nước đầu. Bãi quá lớn thì chuyển sang tìm nhanh
    // (vẫn là đường thắng, chỉ không chắc ngắn nhất).
    public sealed class SolvePlan
    {
        private readonly GameSession session;
        private readonly int maxStates, steps;
        private ShortestSearch shortest;
        private PathSearch fallback;
        public BoosterSearchStatus Status { get; private set; }
        public IReadOnlyList<SolverMove> Moves { get; private set; } = Array.Empty<SolverMove>();

        public SolvePlan(GameSession session, int steps, int maxStates)
        {
            this.session = session ?? throw new ArgumentNullException(nameof(session));
            if (steps < 1 || maxStates < 1)
            {
                throw new ArgumentOutOfRangeException();
            }

            this.steps = steps;
            this.maxStates = maxStates;
            if (session.IsWin)
            {
                Status = BoosterSearchStatus.Refused;
            }
        }

        public BoosterSearchStatus Poll(SearchBudget budget)
        {
            if (Status != BoosterSearchStatus.Searching || budget.Expired)
            {
                return Status;
            }

            if (fallback == null)
            {
                if (shortest == null)
                {
                    shortest = new ShortestSearch(session.Level, session.State, maxStates);
                }

                while (!shortest.IsDone && !budget.Expired)
                {
                    shortest.Step(1);
                }

                if (!shortest.IsDone)
                {
                    return Status;
                }

                if (shortest.Result.Moves != null)
                {
                    return Take(shortest.Result);
                }

                // Vét hết mà không có đường thắng thì bãi đã kẹt; hết ngân sách thì thử tìm nhanh.
                if (shortest.Result.Exhausted)
                {
                    Status = BoosterSearchStatus.Refused;
                    return Status;
                }

                shortest = null;
                fallback = new PathSearch(session.Level, session.State, maxStates);
            }

            while (!fallback.IsDone && !budget.Expired)
            {
                fallback.Step(1);
            }

            if (!fallback.IsDone)
            {
                return Status;
            }

            if (fallback.Result.Moves != null)
            {
                return Take(fallback.Result);
            }

            Status = BoosterSearchStatus.Refused;
            return Status;
        }

        private BoosterSearchStatus Take(SolveResult result)
        {
            int count = Math.Min(steps, result.Moves.Count);
            var moves = new SolverMove[count];
            for (int i = 0; i < count; i++)
            {
                moves[i] = result.Moves[i];
            }

            Moves = moves;
            Status = count > 0 ? BoosterSearchStatus.Ready : BoosterSearchStatus.Refused;
            return Status;
        }
    }
}
