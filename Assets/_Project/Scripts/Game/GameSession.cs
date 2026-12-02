using System;
using System.Collections.Generic;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Rules;
using SqueakyLane.Core.Solver;

namespace SqueakyLane.Game
{
    public sealed class GameSession
    {
        private readonly Stack<GameState> history = new Stack<GameState>();
        public LevelDef Level { get; }
        public GameState State { get; private set; }
        public int UndoCount => history.Count;
        public bool IsWin => GameRules.IsWin(State);
        public event Action Changed;

        public GameSession(LevelDef level)
        { Level = level ?? throw new ArgumentNullException(nameof(level)); State = GameState.Initial(level); }

        public MoveResult Apply(SolverMove command)
        {
            var result = command.Apply(Level, State);
            if (result.Moved)
            {
                history.Push(State); State = result.State; Changed?.Invoke();
            }
            return result;
        }
        // 036: trạng thái bãi nếu Hoàn tác ngay bây giờ (không lùi thật), để xem trước.
        public bool TryPeekUndo(out GameState previous)
        {
            previous = history.Count > 0 ? history.Peek() : null;
            return previous != null;
        }

        public bool Undo()
        {
            if (history.Count == 0) return false;
            State = history.Pop(); Changed?.Invoke(); return true;
        }
        // Lùi nhiều nước một lần về độ sâu cho trước (0 = đầu màn); chỉ báo Changed một lần.
        public bool RewindTo(int depth)
        {
            if (depth < 0 || depth >= history.Count) return false;
            while (history.Count > depth) State = history.Pop();
            Changed?.Invoke(); return true;
        }
        public void Restart()
        { history.Clear(); State = GameState.Initial(Level); Changed?.Invoke(); }

        // 029: booster Xe cẩu. Xóa lịch sử để Hoàn tác không đưa xe quay lại (mất lượt cẩu oan).
        public bool Crane(int car)
        {
            var result = CraneRule.Remove(Level, State, car);
            if (!result.Moved) return false;
            history.Clear(); State = result.State; Changed?.Invoke(); return true;
        }
    }

    // 027: số lần hoàn tác của một lượt chơi; nút HUD và hộp Kẹt xe dùng chung. Mỗi lượt tạo một cái mới.
    public sealed class UndoAllowance
    {
        public const int Unlimited = -1;
        public int Remaining { get; private set; }
        public bool CanUse => Remaining != 0;

        public UndoAllowance(int limit)
        {
            Remaining = limit < 0 ? Unlimited : limit;
        }

        // Màn không tính giờ (màn học luật, bãi tập) thì không giới hạn.
        public static UndoAllowance ForAttempt(bool timed, int limit) => new UndoAllowance(timed ? limit : Unlimited);

        // 029: công cụ dev cộng thêm lượt; đang không giới hạn thì giữ nguyên.
        public void Add(int count)
        {
            if (count < 0) throw new System.ArgumentOutOfRangeException(nameof(count));
            if (Remaining != Unlimited) Remaining += count;
        }

        // Chỉ trừ lượt khi bãi thật sự lùi được.
        public bool TryUndo(GameSession session) => CanUse && Spend(session.Undo());

        // Hộp Kẹt xe có thể lùi nhiều nước một lần nhưng chỉ tính một lượt.
        public bool TryRewind(GameSession session, int depth) => CanUse && Spend(session.RewindTo(depth));

        private bool Spend(bool undone)
        {
            if (undone && Remaining > 0) Remaining--;
            return undone;
        }
    }
}
