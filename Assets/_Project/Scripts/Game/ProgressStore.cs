using System;
using System.Collections.Generic;
using UnityEngine;

namespace SqueakyLane.Game
{
    public interface IProgressStorage
    {
        int GetInt(string key, int fallback);
        void SetInt(string key, int value);
        void Save();
    }

    public sealed class ProgressStore
    {
        private const string Prefix = "squeaky-lane.";
        private readonly IProgressStorage storage;
        private bool soundEnabled, hapticsEnabled, musicEnabled;
        public ProgressStore(IProgressStorage storage = null)
        {
            this.storage = storage ?? new PlayerPrefsStorage();
            soundEnabled = this.storage.GetInt(Prefix + "sound", 1) != 0;
            hapticsEnabled = this.storage.GetInt(Prefix + "haptics", 1) != 0;
            musicEnabled = this.storage.GetInt(Prefix + "music", 1) != 0;
        }
        public bool SoundEnabled
        {
            get => soundEnabled;
            set { if (value == soundEnabled) return; soundEnabled = value; Write(Prefix + "sound", value ? 1 : 0); }
        }
        public bool HapticsEnabled
        {
            get => hapticsEnabled;
            set { if (value == hapticsEnabled) return; hapticsEnabled = value; Write(Prefix + "haptics", value ? 1 : 0); }
        }
        // 032: nhạc nền, tách riêng khỏi tiếng hiệu ứng.
        public bool MusicEnabled
        {
            get => musicEnabled;
            set { if (value == musicEnabled) return; musicEnabled = value; Write(Prefix + "music", value ? 1 : 0); }
        }
        public int Stars(int levelId)
        {
            CheckId(levelId);
            return Math.Max(0, Math.Min(3, storage.GetInt(Prefix + "stars." + levelId, 0)));
        }
        public void RecordWin(int levelId, int stars)
        {
            CheckId(levelId);
            if (stars < 1 || stars > 3) throw new ArgumentOutOfRangeException(nameof(stars));
            if (stars > Stars(levelId)) Write(Prefix + "stars." + levelId, stars);
        }
        // 023: xu thưởng cộng dồn.
        public int Coins => Math.Max(0, storage.GetInt(Prefix + "coins", 0));
        public void AddCoins(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > 0) Write(Prefix + "coins", (int)Math.Min(int.MaxValue, (long)Coins + amount));
        }
        // 029: tiêu xu mua booster; không đủ thì giữ nguyên.
        public bool SpendCoins(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > Coins) return false;
            if (amount > 0) Write(Prefix + "coins", Coins - amount);
            return true;
        }
        // 039: tim và mốc giờ (giây Unix) bắt đầu đếm tim kế; HeartBank giữ luật.
        public int Hearts(int fallback) => Math.Max(0, storage.GetInt(Prefix + "hearts", fallback));
        public long HeartSince => storage.GetInt(Prefix + "hearts.since", 0);
        public void SetHearts(int count, long since)
        {
            Write(Prefix + "hearts", Math.Max(0, count));
            Write(Prefix + "hearts.since", (int)Math.Max(0, Math.Min(int.MaxValue, since)));
        }
        // 034: màn người chơi đang đứng (id màn). 0 = chưa chọn màn nào, nơi dùng tự suy từ sao.
        public int CurrentLevel
        {
            get => Math.Max(0, storage.GetInt(Prefix + "current", 0));
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
                if (value != CurrentLevel) Write(Prefix + "current", value);
            }
        }
        // 034: thắng màn ở vị trí `index` thì đứng ở màn ngay sau nó trong danh sách; màn cuối thì ở lại.
        public static int NextIndex(int index, int count) => Math.Max(0, Math.Min(index + 1, count - 1));
        // 029: số lượt booster và cờ đã mở khóa.
        public int BoosterCount(BoosterKind kind) => Math.Max(0, storage.GetInt(BoosterKey(kind, "count"), 0));
        public void SetBoosterCount(BoosterKind kind, int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            if (count != BoosterCount(kind)) Write(BoosterKey(kind, "count"), count);
        }
        public bool BoosterGranted(BoosterKind kind) => storage.GetInt(BoosterKey(kind, "granted"), 0) != 0;
        public void MarkBoosterGranted(BoosterKind kind) { if (!BoosterGranted(kind)) Write(BoosterKey(kind, "granted"), 1); }
        private static string BoosterKey(BoosterKind kind, string field) => Prefix + "booster." + kind.ToString().ToLowerInvariant() + "." + field;
        // 029: công cụ dev xóa từng phần tiến trình (ghi 0, không xóa khóa).
        public void ForgetBooster(BoosterKind kind)
        {
            SetBoosterCount(kind, 0);
            if (BoosterGranted(kind)) Write(BoosterKey(kind, "granted"), 0);
        }
        public void ClearLevel(int levelId)
        {
            if (Stars(levelId) != 0) Write(Prefix + "stars." + levelId, 0);
            if (BestCombo(levelId) != 0) Write(Prefix + "combo." + levelId, 0);
        }
        // Combo = số xe ra cổng liên tiếp; từ 2 xe mới gọi là combo. Kỷ lục lưu riêng từng màn.
        public const int MinCombo = 2;
        public int BestCombo(int levelId)
        {
            CheckId(levelId);
            return Math.Max(0, storage.GetInt(Prefix + "combo." + levelId, 0));
        }
        // true khi vừa phá kỷ lục của màn (lần đầu đạt combo cũng tính).
        public bool RecordCombo(int levelId, int combo)
        {
            if (combo < MinCombo || combo <= BestCombo(levelId)) return false;
            Write(Prefix + "combo." + levelId, combo);
            return true;
        }
        // Bài tập đã học (xong hoặc bỏ qua) thì không tự hiện lại.
        public bool TutorialSeen(string key) => storage.GetInt(TutorialKey(key), 0) != 0;
        public void MarkTutorialSeen(string key) { if (!TutorialSeen(key)) Write(TutorialKey(key), 1); }
        public void ResetTutorial(string key) { if (TutorialSeen(key)) Write(TutorialKey(key), 0); }
        // 042: lời giải thích Kẹt xe chỉ dạy ở màn gặp đầu tiên. 0 = chưa gặp; id màn = đang dạy ở màn đó; -1 = thôi hẳn.
        public bool StuckLessonOpen(int levelId)
        {
            CheckId(levelId);
            int at = storage.GetInt(Prefix + "stucklesson", 0);
            return at == 0 || at == levelId;
        }
        public int StuckLessonShown(string kind) => Math.Max(0, storage.GetInt(Prefix + "stucklesson." + kind, 0));
        public void RecordStuckLesson(string kind, int levelId)
        {
            CheckId(levelId);
            if (storage.GetInt(Prefix + "stucklesson", 0) == 0) Write(Prefix + "stucklesson", levelId);
            Write(Prefix + "stucklesson." + kind, StuckLessonShown(kind) + 1);
        }
        // Gọi khi nạp một màn: đã sang màn khác màn đang dạy thì thôi hẳn, quay lại cũng không dạy nữa.
        public void EnterLevelForStuckLesson(int levelId)
        {
            CheckId(levelId);
            int at = storage.GetInt(Prefix + "stucklesson", 0);
            if (at > 0 && at != levelId) Write(Prefix + "stucklesson", -1);
        }
        public void ResetStuckLesson(params string[] kinds)
        {
            Write(Prefix + "stucklesson", 0);
            foreach (var kind in kinds) Write(Prefix + "stucklesson." + kind, 0);
        }
        private static string TutorialKey(string key)
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentException("Thiếu key bài tập", nameof(key));
            return Prefix + "tutorial." + key;
        }
        public bool IsUnlocked(IReadOnlyList<int> order, int index, bool unlockAll)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));
            if (index < 0 || index >= order.Count) throw new ArgumentOutOfRangeException(nameof(index));
            // Khóa theo thứ tự danh sách, không suy từ id số học: order có thể là 21, 3, 17...
            return unlockAll || index == 0 || Stars(order[index - 1]) > 0;
        }
        private void Write(string key, int value) { storage.SetInt(key, value); storage.Save(); }
        private static void CheckId(int id) { if (id < 1) throw new ArgumentOutOfRangeException(nameof(id)); }
        // Adapter duy nhất chạm PlayerPrefs; test dùng bộ nhớ riêng, không xóa tiến trình của người làm.
        private sealed class PlayerPrefsStorage : IProgressStorage
        {
            public int GetInt(string key, int fallback) => PlayerPrefs.GetInt(key, fallback);
            public void SetInt(string key, int value) => PlayerPrefs.SetInt(key, value);
            public void Save() => PlayerPrefs.Save();
        }
    }
}
