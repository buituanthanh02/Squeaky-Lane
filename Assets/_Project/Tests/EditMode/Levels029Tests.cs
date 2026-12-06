using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Tests.EditMode
{
    // 029: bộ 25 màn phát hành — giải được, đúng số nước ghi trong file, đủ nhẹ cho điện thoại và đúng nhịp khó.
    public sealed class Levels029Tests
    {
        // Ngân sách để dò kẹt, giải hộ và cẩu chạy được trên máy yếu (searchMaxStates trong config rộng hơn nhiều).
        private const int PhoneStates = 60000;

        private static int[] Order() => JsonUtility.FromJson<OrderData>(Resources.Load<TextAsset>("Levels/chapter1_order").text).ids;
        private static string Json(int id) => Resources.Load<TextAsset>("Levels/level_" + id.ToString("00")).text;
        private static IEnumerable<int> Ids() => Order();

        [Test]
        public void Order_HasTwentyFiveDistinctLevels()
        {
            var order = Order();
            Assert.That(order.Length, Is.EqualTo(25));
            Assert.That(order.Distinct().Count(), Is.EqualTo(25));
            Assert.That(order.Min(), Is.GreaterThan(100), "id mới để sao đã lưu của bộ cũ không gán nhầm vào màn mới");
        }

        [TestCaseSource(nameof(Ids))]
        public void Level_IsSolvableWithinThePhoneBudget_AndMatchesItsMinimum(int id)
        {
            var level = LevelJsonLoader.Load(Json(id), "level " + id, out var info);
            var result = Solver.Solve(level, GameState.Initial(level), PhoneStates);
            Assert.That(result.Moves, Is.Not.Null, "không giải được trong " + PhoneStates + " thế");
            Assert.That(info.MinMoves, Is.EqualTo(result.Moves.Count));
            var state = GameState.Initial(level);
            foreach (var move in result.Moves)
            {
                var step = move.Apply(level, state);
                Assert.That(step.Moved, Is.True);
                state = step.State;
            }

            Assert.That(SqueakyLane.Core.Rules.GameRules.IsWin(state), Is.True);
            Assert.That(info.TimeLimit.HasValue && info.TimeLimit.Value >= 5 * result.Moves.Count + 20, Is.True, "giờ không ít hơn công thức cũ");
        }

        [Test]
        public void Difficulty_FollowsThePacing()
        {
            var difficulty = Order().Select(id => LevelJsonLoader.LoadInfo(Json(id)).Difficulty).ToArray();
            Assert.That(difficulty.Take(9).All(d => d == LevelDifficulty.Normal), Is.True, "chín màn đầu để học");
            Assert.That(difficulty.Count(d => d == LevelDifficulty.Hard), Is.EqualTo(3));
            Assert.That(difficulty.Count(d => d == LevelDifficulty.Super), Is.EqualTo(3));
            Assert.That(difficulty[24], Is.EqualTo(LevelDifficulty.Super));
            // Sau màn khó là một màn thường để thở (riêng cặp cuối: Khó rồi Siêu khó).
            for (int i = 0; i < difficulty.Length - 2; i++)
            {
                if (difficulty[i] != LevelDifficulty.Normal)
                {
                    Assert.That(difficulty[i + 1], Is.EqualTo(LevelDifficulty.Normal), "sau màn " + (i + 1));
                }
            }
        }

        // Màn khó phải khó thật: nhiều nước hơn trung bình màn thường.
        [Test]
        public void HardLevels_NeedMoreMovesThanNormalOnes()
        {
            var infos = Order().Select(id => LevelJsonLoader.LoadInfo(Json(id))).ToArray();
            double normal = infos.Where(i => i.Difficulty == LevelDifficulty.Normal).Average(i => i.MinMoves);
            double hard = infos.Where(i => i.Difficulty == LevelDifficulty.Hard).Average(i => i.MinMoves);
            double super = infos.Where(i => i.Difficulty == LevelDifficulty.Super).Average(i => i.MinMoves);
            Assert.That(hard, Is.GreaterThan(normal + 2));
            Assert.That(super, Is.GreaterThan(hard));
        }

        [System.Serializable]
        private sealed class OrderData
        {
            public int[] ids = null;
        }
    }
}
