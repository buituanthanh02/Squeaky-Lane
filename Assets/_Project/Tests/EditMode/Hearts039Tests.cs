using System.Collections.Generic;
using NUnit.Framework;
using SqueakyLane.Game;

namespace SqueakyLane.Tests.EditMode
{
    public class Hearts039Tests
    {
        private sealed class Memory : IProgressStorage
        {
            private readonly Dictionary<string, int> values = new Dictionary<string, int>();
            public int GetInt(string key, int fallback) => values.TryGetValue(key, out int value) ? value : fallback;
            public void SetInt(string key, int value) => values[key] = value;
            public void Save() { }
        }

        private long time;
        private ProgressStore progress;
        private HeartBank hearts;

        [SetUp]
        public void SetUp()
        {
            time = 1000;
            progress = new ProgressStore(new Memory());
            hearts = new HeartBank(progress, 5, 900, () => time);
        }

        [Test]
        public void StartsFull_AndLosingStartsTheClock()
        {
            Assert.That(hearts.Count, Is.EqualTo(5));
            Assert.That(hearts.SecondsToNext, Is.Zero);
            hearts.Lose();
            Assert.That(hearts.Count, Is.EqualTo(4));
            Assert.That(hearts.SecondsToNext, Is.EqualTo(900));
        }

        [Test]
        public void RegainsOneEveryQuarterHour_KeepingTheRemainder()
        {
            for (int i = 0; i < 5; i++) { hearts.Lose(); }
            time += 899;
            Assert.That(hearts.Count, Is.Zero);
            time += 1 + 450;
            Assert.That(hearts.Count, Is.EqualTo(1));
            Assert.That(hearts.SecondsToNext, Is.EqualTo(450));
            time += 100000;
            Assert.That(hearts.Count, Is.EqualTo(5));
        }

        [Test]
        public void LosingWhileRecharging_DoesNotResetTheClock()
        {
            hearts.Lose();
            time += 600;
            hearts.Lose();
            Assert.That(hearts.SecondsToNext, Is.EqualTo(300));
        }

        [Test]
        public void ClockTurnedBack_CountsAgainFromNow()
        {
            hearts.Lose();
            time -= 500;
            Assert.That(hearts.Count, Is.EqualTo(4));
            Assert.That(hearts.SecondsToNext, Is.EqualTo(900));
        }

        [Test]
        public void Buying_NeedsCoinsAndRoom()
        {
            progress.AddCoins(50);
            Assert.That(hearts.TryBuy(30), Is.False, "đầy tim thì không bán");
            hearts.Lose();
            hearts.Lose();
            Assert.That(hearts.TryBuy(30), Is.True);
            Assert.That(hearts.Count, Is.EqualTo(4));
            Assert.That(progress.Coins, Is.EqualTo(20));
            Assert.That(hearts.TryBuy(30), Is.False, "không đủ xu");
        }
    }
}
