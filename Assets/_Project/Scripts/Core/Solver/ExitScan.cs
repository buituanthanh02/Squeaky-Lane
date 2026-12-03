using System;
using System.Collections.Generic;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Rules;

namespace SqueakyLane.Core.Solver
{
    // 040: xe nào không còn cách nào ra khỏi bãi nữa (đi mọi nước có thể cũng không ra). Chia được theo frame.
    public sealed class ExitScan
    {
        private readonly LevelDef level;
        private readonly StateKeyEncoder encoder;
        private readonly int maxStates;
        private readonly HashSet<StateKey> seen = new HashSet<StateKey>(StateKeyComparer.Instance);
        private readonly Queue<GameState> queue = new Queue<GameState>();
        private readonly bool[] leaves;
        private int missing;
        public bool IsDone { get; private set; }
        // false = hết ngân sách trước khi duyệt xong, không kết luận được xe nào kẹt.
        public bool Complete { get; private set; }

        public ExitScan(LevelDef level, GameState start, int maxStates)
        {
            this.level = level ?? throw new ArgumentNullException(nameof(level));
            if (start == null) throw new ArgumentNullException(nameof(start));
            if (maxStates < 1) throw new ArgumentOutOfRangeException(nameof(maxStates));
            this.maxStates = maxStates;
            encoder = new StateKeyEncoder(level);
            leaves = new bool[start.CarCount];
            for (int i = 0; i < start.CarCount; i++)
            {
                leaves[i] = !start.CarAt(i).Alive;
                if (!leaves[i]) missing++;
            }

            seen.Add(encoder.Encode(start));
            queue.Enqueue(start);
            if (missing == 0) IsDone = Complete = true;
        }

        public bool Trapped(int car) => Complete && !leaves[car];

        public bool Step(int budget)
        {
            if (budget < 1) throw new ArgumentOutOfRangeException(nameof(budget));
            for (int n = 0; n < budget && !IsDone; n++)
            {
                if (queue.Count == 0) { IsDone = Complete = true; break; }
                Expand(queue.Dequeue());
            }

            return IsDone;
        }

        private void Expand(GameState state)
        {
            for (int i = 0; i < state.CarCount && !IsDone; i++)
            {
                if (!state.CarAt(i).Alive) continue;
                Visit(state, new SolverMove(SolverMoveKind.MoveCar, i, 1));
                Visit(state, new SolverMove(SolverMoveKind.MoveCar, i, -1));
                if (level.Tables.Count > 0) Visit(state, new SolverMove(SolverMoveKind.RotateTable, i));
            }

            for (int i = 0; i < state.PylonCount && !IsDone; i++)
            {
                if (!level.Pylons[i].Fixed) Visit(state, new SolverMove(SolverMoveKind.RotatePylon, i));
            }
        }

        private void Visit(GameState state, SolverMove move)
        {
            if (IsDone) return;
            var result = move.Apply(level, state, false);
            if (!result.Moved || !seen.Add(encoder.Encode(result.State))) return;
            for (int i = 0; i < leaves.Length; i++)
            {
                if (!leaves[i] && !result.State.CarAt(i).Alive) { leaves[i] = true; missing--; }
            }

            // Mọi xe đều còn đường ra thì dừng sớm.
            if (missing == 0) { IsDone = Complete = true; return; }
            if (seen.Count > maxStates) { IsDone = true; return; }
            queue.Enqueue(result.State);
        }
    }
}
