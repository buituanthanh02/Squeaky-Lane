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
        // 040: nước đã đi từ từng trạng thái trong history, để biết nước vừa lùi là nước nào.
        private readonly Stack<SolverMove> moves = new Stack<SolverMove>();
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
                history.Push(State); moves.Push(command); State = result.State; Changed?.Invoke();
            }
            return result;
        }
        // 036: trạng thái bãi nếu Hoàn tác ngay bây giờ (không lùi thật), để xem trước.
        public bool TryPeekUndo(out GameState previous)
        {
            previous = history.Count > 0 ? history.Peek() : null;
            return previous != null;
        }

        // 040: bãi ở độ sâu cho trước và nước đã đi từ đó.
        public bool TryStepAt(int depth, out GameState state, out SolverMove move)
        {
            state = null; move = default;
            if (depth < 0 || depth >= history.Count) return false;
            int skip = history.Count - 1 - depth;
            foreach (var item in history) if (skip-- == 0) { state = item; break; }
            skip = history.Count - 1 - depth;
            foreach (var item in moves) if (skip-- == 0) { move = item; break; }
            return true;
        }

        public bool Undo()
        {
            if (history.Count == 0) return false;
            State = history.Pop(); moves.Pop(); Changed?.Invoke(); return true;
        }
        // Lùi nhiều nước một lần về độ sâu cho trước (0 = đầu màn); chỉ báo Changed một lần.
        public bool RewindTo(int depth)
        {
            if (depth < 0 || depth >= history.Count) return false;
            while (history.Count > depth) { State = history.Pop(); moves.Pop(); }
            Changed?.Invoke(); return true;
        }
        public void Restart()
        { history.Clear(); moves.Clear(); State = GameState.Initial(Level); Changed?.Invoke(); }

        // 029: booster Xe cẩu. Xóa lịch sử để Hoàn tác không đưa xe quay lại (mất lượt cẩu oan).
        public bool Crane(int car)
        {
            var result = CraneRule.Remove(Level, State, car);
            if (!result.Moved) return false;
            history.Clear(); moves.Clear(); State = result.State; Changed?.Invoke(); return true;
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
