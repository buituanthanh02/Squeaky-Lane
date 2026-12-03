using SqueakyLane.Core.Model;
using SqueakyLane.Core.Rules;
using SqueakyLane.Core.Solver;

namespace SqueakyLane.Game
{
    // 040: chạm vào đâu trên xe cũng đi đúng hướng khi chỉ có một hướng đáng đi, để khỏi chạm trượt rồi đâm tường.
    // Chỉ dùng cho CHẠM; vuốt luôn theo hướng vuốt nên người chơi vẫn ép được xe đi hướng khác.
    // Đổi hướng khi: (a) hướng kia đưa xe ra cổng ngay còn hướng chạm thì không, hoặc (b) hướng chạm bị chặn ngay.
    // Điều kiện chung: nước đó không xô hay làm bẩn xe khác, và đi xong màn vẫn còn đường thắng.
    public static class TapAssist
    {
        public static int Resolve(LevelDef level, GameState state, int car, int tapped, int maxStates, double milliseconds = 1000)
        {
            if (!state.CarAt(car).Alive) return tapped;
            var here = MoveResolver.Move(level, state, car, tapped, false);
            if (here.Exited) return tapped;
            var there = MoveResolver.Move(level, state, car, -tapped, false);
            if (!there.Moved) return tapped;
            if (here.Moved && !there.Exited) return tapped;
            if (TouchesOthers(state, there.State, car)) return tapped;
            return Winnable(level, there.State, maxStates, milliseconds) ? -tapped : tapped;
        }

        private static bool TouchesOthers(GameState before, GameState after, int car)
        {
            for (int i = 0; i < before.CarCount; i++)
            {
                if (i == car) continue;
                var was = before.CarAt(i);
                var now = after.CarAt(i);
                if (was.R != now.R || was.C != now.C || was.Mud != now.Mud || was.Alive != now.Alive) return true;
            }

            return false;
        }

        // Giống dò kẹt nhưng chạy ngay lúc chạm, có hạn thời gian để xe không khựng;
        // chưa chứng minh được trong hạn thì không tự đổi hướng.
        private static bool Winnable(LevelDef level, GameState state, int maxStates, double milliseconds)
        {
            var search = new WinSearch(level, state, maxStates);
            var budget = SearchBudget.Start(milliseconds);
            while (!search.IsDone && !budget.Expired) search.Step(16);
            return search.IsDone && search.Win;
        }
    }
}
