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
    // 041: bộ màn chính (trước là "chương 2", nay là level_order) — mọi màn giải được đúng số nước ghi trong file, trong ngân sách bộ giải lúc chơi.
    public sealed class Chapter2LevelsTests
    {
        private const int RuntimeStates = 300000;

        private static int[] Order() => JsonUtility.FromJson<OrderData>(Resources.Load<TextAsset>("Levels/level_order").text).ids;
        // Màn rộng (id 240+) quá lớn để giải bằng tìm kiếm; các màn còn lại phải giải đúng minMoves.
        private const int Regular = 27;
        private const int FirstBigId = 240;
        private static IEnumerable<int> Ids() => Order().Where(id => id < FirstBigId);
        private static IEnumerable<int> BigIds() => Order().Where(id => id >= FirstBigId);

        [Test]
        public void Order_HasTwentySevenLevels()
        {
            var order = Order();
            Assert.That(order.Length, Is.EqualTo(Regular));
            Assert.That(order.Distinct().Count(), Is.EqualTo(order.Length));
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

        // Màn rộng dựng ngược nên lời giải đã kiểm ngoài Unity (Node); ở đây chỉ chắc là nạp được và đủ đông xe.
        [TestCaseSource(nameof(BigIds))]
        public void BigLevel_LoadsWithManyCars(int id)
        {
            var json = Resources.Load<TextAsset>("Levels/level_" + id).text;
            var level = LevelJsonLoader.Load(json, "level " + id, out var info);
            Assert.That(level.Cars.Count, Is.GreaterThanOrEqualTo(30));
            Assert.That(GameState.Initial(level), Is.Not.Null);
        }

        [System.Serializable]
        private sealed class OrderData
        {
            public int[] ids = null;
        }
    }
}
