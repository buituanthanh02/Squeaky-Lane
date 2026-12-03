using System;

namespace SqueakyLane.Game
{
    // 039: tim chơi. Thua hoặc bỏ dở thì mất một; cứ một quãng thời gian thật thì hồi một, tới mức tối đa.
    // Lưu số tim và mốc bắt đầu đếm; đóng game vẫn hồi vì tính theo giờ máy.
    public sealed class HeartBank
    {
        private readonly ProgressStore progress;
        private readonly int regenSeconds;
        private readonly Func<long> now;

        public int Max { get; }

        public HeartBank(ProgressStore progress, int max, int regenSeconds, Func<long> now = null)
        {
            if (max < 1) { throw new ArgumentOutOfRangeException(nameof(max)); }
            if (regenSeconds < 1) { throw new ArgumentOutOfRangeException(nameof(regenSeconds)); }
            this.progress = progress ?? throw new ArgumentNullException(nameof(progress));
            this.regenSeconds = regenSeconds;
            this.now = now ?? (() => DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            Max = max;
        }

        public int Count
        {
            get
            {
                int count = Math.Min(progress.Hearts(Max), Max);
                if (count >= Max) { return Max; }
                long time = now(), since = progress.HeartSince;
                // Đồng hồ máy bị chỉnh lùi (hoặc chưa có mốc): đếm lại từ bây giờ.
                if (since <= 0 || time < since)
                {
                    progress.SetHearts(count, time);
                    return count;
                }

                long gained = (time - since) / regenSeconds;
                if (gained <= 0) { return count; }
                int next = (int)Math.Min(Max, count + gained);
                progress.SetHearts(next, next >= Max ? 0 : since + gained * regenSeconds);
                return next;
            }
        }

        // Giây còn lại tới tim kế; đầy thì 0.
        public int SecondsToNext
        {
            get
            {
                if (Count >= Max) { return 0; }
                return (int)Math.Max(0, regenSeconds - (now() - progress.HeartSince));
            }
        }

        public void Lose()
        {
            int count = Count;
            if (count <= 0) { return; }
            // Đang đầy thì mốc hồi bắt đầu từ lúc này; đang hồi dở thì giữ mốc cũ.
            progress.SetHearts(count - 1, count >= Max ? now() : progress.HeartSince);
        }

        // Mua một tim bằng xu; đầy tim hoặc không đủ xu thì giữ nguyên.
        public bool TryBuy(int price)
        {
            int count = Count;
            if (count >= Max || !progress.SpendCoins(price)) { return false; }
            progress.SetHearts(count + 1, count + 1 >= Max ? 0 : progress.HeartSince);
            return true;
        }

        public void Refill() => progress.SetHearts(Max, 0);
    }
}
