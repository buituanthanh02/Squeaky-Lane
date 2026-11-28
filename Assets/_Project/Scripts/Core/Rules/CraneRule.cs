using System;
using SqueakyLane.Core.Model;

namespace SqueakyLane.Core.Rules
{
    // 029 — Booster Xe cẩu: nhấc một xe ra khỏi bãi. Không phải một nước đi: không đổi pha đèn,
    // không rửa, không gạt chốt; các xe khác đứng yên. Solver không dùng lệnh này.
    public static class CraneRule
    {
        public static MoveResult Remove(LevelDef level, GameState state, int car)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (car < 0 || car >= state.CarCount)
            {
                throw new ArgumentOutOfRangeException(nameof(car));
            }

            if (!state.CarAt(car).Alive)
            {
                return MoveResult.Unchanged(state);
            }

            var next = state.Copy();
            next.SetCar(car, next.CarAt(car).WithAlive(false));
            return new MoveResult(next, (System.Collections.Generic.List<MoveEvent>)null, true, true);
        }
    }
}
