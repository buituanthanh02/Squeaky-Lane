using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Rules;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Tests.EditMode
{
    // 041: bộ thử chương 2 — mọi màn giải được đúng số nước ghi trong file, trong ngân sách bộ giải lúc chơi.
    public sealed class Chapter2LevelsTests
    {
        private const int RuntimeStates = 300000;

        private static int[] Order() => JsonUtility.FromJson<OrderData>(Resources.Load<TextAsset>("Levels/chapter2_order").text).ids;
        private static IEnumerable<int> Ids() => Order();

        [Test]
        public void Order_HasTwentyFiveLevelsApartFromTheReleaseSet()
        {
            var order = Order();
            Assert.That(order.Length, Is.EqualTo(25));
            Assert.That(order.Distinct().Count(), Is.EqualTo(25));
            Assert.That(order.Min(), Is.GreaterThan(200), "id riêng để sao không lẫn với chương 1");
        }

        [TestCaseSource(nameof(Ids))]
        public void Level_IsSolvableWithItsStatedMinimum(int id)
        {
            var json = Resources.Load<TextAsset>("Levels/level_" + id).text;
            var level = LevelJsonLoader.Load(json, "level " + id, out var info);
            var result = Solver.Solve(level, GameState.Initial(level), RuntimeStates);
            Assert.That(result.Moves, Is.Not.Null, "không giải được trong " + RuntimeStates + " thế");
            Assert.That(info.MinMoves, Is.EqualTo(result.Moves.Count));
            var state = GameState.Initial(level);
            foreach (var move in result.Moves)
            {
                var step = move.Apply(level, state);
                Assert.That(step.Moved, Is.True);
                state = step.State;
            }

            Assert.That(GameRules.IsWin(state), Is.True);
        }

        [System.Serializable]
        private sealed class OrderData
        {
            public int[] ids = null;
        }
    }
}
