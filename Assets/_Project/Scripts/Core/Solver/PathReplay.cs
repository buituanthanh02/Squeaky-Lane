using System.Collections.Generic;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Rules;

namespace SqueakyLane.Core.Solver
{
    // 042: kiểm một đường thắng đã biết trên một bãi khác đi chút ít. Kiểm rẻ hơn tìm hàng trăm lần,
    // nên trả lời được "đi nước này xong còn thắng không" ngay trong lúc người chơi chạm.
    public static class PathReplay
    {
        // Đi lần lượt các nước của path từ state, nước không còn làm được thì bỏ qua.
        // true: chắc chắn còn đường thắng, winning là đúng các nước đã đi. false: CHƯA BIẾT, không có nghĩa là kẹt.
        public static bool TryWin(LevelDef level, GameState state, IReadOnlyList<SolverMove> path, out IReadOnlyList<SolverMove> winning)
        {
            winning = null;
            if (path == null) return false;
            var applied = new List<SolverMove>(path.Count);
            for (int i = 0; i < path.Count && !GameRules.IsWin(state); i++)
            {
                var move = path[i];
                // Xe đã ra khỏi bãi thì bỏ nước của nó (trụ xoay không gắn với xe nào).
                if (move.Kind != SolverMoveKind.RotatePylon && !state.CarAt(move.Index).Alive) continue;
                var result = move.Apply(level, state, false);
                if (!result.Moved) continue;
                state = result.State;
                applied.Add(move);
            }

            if (!GameRules.IsWin(state)) return false;
            winning = applied;
            return true;
        }
    }
}
