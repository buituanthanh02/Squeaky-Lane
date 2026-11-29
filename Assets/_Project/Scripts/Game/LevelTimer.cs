using System;

namespace SqueakyLane.Game
{
    public sealed class LevelTimer
    {
        private readonly float undoPenalty, hintPenalty, star3, star2;
        private readonly float maxTickSeconds;
        public float TimeLimit { get; }
        public float Remaining { get; private set; }
        public bool Paused { get; set; }
        public bool IsTimed => TimeLimit > 0;
        public bool IsOver => IsTimed && Remaining <= 0;

        public LevelTimer(float timeLimit, float undoPenalty, float hintPenalty, float star3, float star2, float maxTickSeconds = .25f)
        {
            if (!Finite(timeLimit) || !Finite(undoPenalty) || !Finite(hintPenalty) || !Finite(star3) || !Finite(star2) || undoPenalty < 0 || hintPenalty < 0 || star2 < 0 || star3 < star2 || star3 > 1 || !Finite(maxTickSeconds) || maxTickSeconds <= 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            TimeLimit = timeLimit;
            Remaining = Math.Max(0, timeLimit);
            this.undoPenalty = undoPenalty;
            this.hintPenalty = hintPenalty;
            this.star3 = star3;
            this.star2 = star2;
            this.maxTickSeconds = maxTickSeconds;
        }

        public void Tick(float dt)
        {
            if (!Finite(dt) || dt < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dt));
            }

            if (!Paused && IsTimed)
            {
                float step = Math.Min(dt, maxTickSeconds);
                // 029: đang đóng băng thì thời gian trôi trừ vào phần băng trước.
                if (FreezeRemaining > 0)
                {
                    float used = Math.Min(FreezeRemaining, step);
                    FreezeRemaining -= used;
                    step -= used;
                }

                Remaining = Math.Max(0, Remaining - step);
            }
        }

        // 029: số giây đồng hồ còn đứng yên. Tạm dừng thì phần này cũng đứng.
        public float FreezeRemaining { get; private set; }
        public bool IsFrozen => FreezeRemaining > 0;

        // Chỉ đóng băng được đồng hồ đang đếm và chưa đóng băng (không chồng lượt).
        public bool Freeze(float seconds)
        {
            if (!Finite(seconds) || seconds <= 0 || !IsTimed || IsOver || IsFrozen)
            {
                return false;
            }

            FreezeRemaining = seconds;
            return true;
        }

        // Lượt đã ngã ngũ (thắng hoặc thua): bỏ phần băng còn lại để lớp băng tan, không che màn ăn mừng.
        public void Thaw() => FreezeRemaining = 0;

        // 029: công cụ dev cộng giờ; màn không tính giờ thì không đổi.
        public void AddSeconds(float seconds)
        {
            if (!Finite(seconds) || seconds < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(seconds));
            }

            if (IsTimed)
            {
                Remaining += seconds;
            }
        }

        // Phạt là hành động tường minh, không phụ thuộc trạng thái pause của đồng hồ.
        public void ChargeUndo()
        {
            if (IsTimed)
            {
                Remaining = Math.Max(0, Remaining - undoPenalty);
            }
        }

        public void ChargeHint()
        {
            if (IsTimed)
            {
                Remaining = Math.Max(0, Remaining - hintPenalty);
            }
        }

        // Phạt theo phần giờ đang còn (0,5 = mất một nửa).
        public void ChargeFraction(float fraction)
        {
            if (!Finite(fraction) || fraction < 0 || fraction > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(fraction));
            }

            if (IsTimed)
            {
                Remaining = Math.Max(0, Remaining - Remaining * fraction);
            }
        }

        public int StarsOnWin()
        {
            if (!IsTimed)
            {
                return 3;
            }

            // 0,2f không biểu diễn chính xác trong nhị phân; Mono có thể giữ phép chia ở độ chính xác khác.
            // Sai số một phần mười triệu tỷ lệ chỉ bù làm tròn, không nới ngưỡng thiết kế.
            const double roundingTolerance = 1e-7;
            double ratio = (double)Remaining / TimeLimit;
            return ratio + roundingTolerance >= star3 ? 3 : ratio + roundingTolerance >= star2 ? 2 : 1;
        }

        private static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
