using System.Collections.Generic;
using NUnit.Framework;
using SqueakyLane.Game;

namespace SqueakyLane.Tests.EditMode
{
    // 029: phần luật mà trang Tiến trình của bảng DEV dùng. Chạy trên bộ nhớ tạm, không chạm PlayerPrefs.
    public sealed class DevTools029Tests
    {
        [Test]
        public void ClearLevel_ZeroesOnlyThatLevel()
        {
            var progress = new ProgressStore(new Memory());
            progress.RecordWin(101, 3);
            progress.RecordWin(102, 2);
            progress.RecordCombo(101, 4);
            progress.ClearLevel(101);
            Assert.That(progress.Stars(101), Is.Zero);
            Assert.That(progress.BestCombo(101), Is.Zero);
            Assert.That(progress.Stars(102), Is.EqualTo(2));
        }

        [Test]
        public void ForgetBooster_LetsItBeGrantedAgain()
        {
            var progress = new ProgressStore(new Memory());
            progress.SetBoosterCount(BoosterKind.Crane, 4);
            progress.MarkBoosterGranted(BoosterKind.Crane);
            progress.ForgetBooster(BoosterKind.Crane);
            Assert.That(progress.BoosterCount(BoosterKind.Crane), Is.Zero);
            Assert.That(progress.BoosterGranted(BoosterKind.Crane), Is.False);
        }

        [Test]
        public void AddTime_OnlyForTimedLevels()
        {
            var timed = new LevelTimer(60, 5, 5, .5f, .2f);
            timed.AddSeconds(30);
            Assert.That(timed.Remaining, Is.EqualTo(90));
            var free = new LevelTimer(0, 5, 5, .5f, .2f);
            free.AddSeconds(30);
            Assert.That(free.Remaining, Is.Zero);
            Assert.That(free.IsOver, Is.False);
            Assert.That(() => timed.AddSeconds(-1), Throws.Exception);
        }

        [Test]
        public void AddUndos_KeepsUnlimitedUnlimited()
        {
            var limited = new UndoAllowance(0);
            limited.Add(5);
            Assert.That(limited.Remaining, Is.EqualTo(5));
            Assert.That(limited.CanUse, Is.True);
            var free = new UndoAllowance(UndoAllowance.Unlimited);
            free.Add(5);
            Assert.That(free.Remaining, Is.EqualTo(UndoAllowance.Unlimited));
            Assert.That(() => limited.Add(-1), Throws.Exception);
        }

        private sealed class Memory : IProgressStorage
        {
            private readonly Dictionary<string, int> values = new Dictionary<string, int>();
            public int GetInt(string key, int fallback) => values.TryGetValue(key, out int value) ? value : fallback;
            public void SetInt(string key, int value) { values[key] = value; }
            public void Save() { }
        }
    }
}
