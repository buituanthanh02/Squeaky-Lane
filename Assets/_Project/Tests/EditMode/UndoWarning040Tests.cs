using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Tests.EditMode
{
    // 040: cảnh báo sau Hoàn tác và chặn nước làm kẹt.
    public sealed class UndoWarning040Tests
    {
        private const int MaxStates = 20000;

        private static UndoWarning Finish(LevelDef level, GameState state, SolverMove move)
        {
            var warning = new UndoWarning(level, state, move, MaxStates);
            while (warning.Poll(SearchBudget.Start(1000)) == UndoWarningKind.Searching) { }
            return warning;
        }

        // Duyệt mọi màn dọc đường giải: nước nào bị gọi là thủ phạm thì đúng là từ thắng được thành hết thắng được.
        [Test]
        public void Culprits_TurnAWinnableLotIntoADeadOne_AndAreBlockedOnlyThere()
        {
            int culprits = 0, named = 0;
            foreach (var guid in AssetDatabase.FindAssets("level_ t:TextAsset", new[] { "Assets/_Project/Resources/Levels" }))
            {
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(AssetDatabase.GUIDToAssetPath(guid));
                if (asset.name == "level_order") { continue; }
                var level = LevelJsonLoader.Load(asset.text, asset.name, out _);
                var session = new GameSession(level);
                var path = Solver.Solve(level, session.State, MaxStates).Moves;
                if (path == null) { continue; }
                var blocked = new BlockedMoves(level);
                foreach (var right in path)
                {
                    for (int car = 0; car < session.State.CarCount; car++)
                    {
                        for (int sign = -1; sign <= 1; sign += 2)
                        {
                            if (!session.State.CarAt(car).Alive) { continue; }
                            var move = new SolverMove(SolverMoveKind.MoveCar, car, sign);
                            var result = move.Apply(level, session.State, false);
                            if (!result.Moved) { continue; }
                            var warning = Finish(level, session.State, move);
                            if (warning.Kind != UndoWarningKind.Culprit) { continue; }
                            culprits++;
                            if (warning.Trapped.Count > 0) { named++; }
                            Assert.That(Solver.Solve(level, result.State, MaxStates).Moves, Is.Null, asset.name);
                            blocked.Add(warning);
                            Assert.That(blocked.Find(session.State, move, out _), Is.True);
                            Assert.That(blocked.Find(result.State, move, out _), Is.False, "bãi khác thì không chặn");
                        }
                    }

                    Assert.That(Finish(level, session.State, right).Kind, Is.EqualTo(UndoWarningKind.None), asset.name);
                    session.Apply(right);
                }
            }

            TestContext.WriteLine("Thủ phạm: " + culprits + ", chỉ ra được xe kẹt: " + named);
            Debug.Log("040 UndoWarning: thủ phạm " + culprits + ", chỉ ra được xe kẹt " + named);
            Assert.That(culprits, Is.GreaterThan(0));
        }

        [Test]
        public void Session_RemembersTheMoveTakenFromEachState()
        {
            var asset = Resources.Load<TextAsset>("Levels/level_101");
            var session = new GameSession(LevelJsonLoader.Load(asset.text, asset.name, out _));
            var path = Solver.Solve(session.Level, session.State, MaxStates).Moves;
            var states = new List<GameState>();
            foreach (var move in path) { states.Add(session.State); session.Apply(move); }
            for (int i = 0; i < states.Count; i++)
            {
                Assert.That(session.TryStepAt(i, out var state, out var move), Is.True);
                Assert.That(state, Is.SameAs(states[i]));
                Assert.That(move.Index, Is.EqualTo(path[i].Index));
                Assert.That(move.Sign, Is.EqualTo(path[i].Sign));
            }

            Assert.That(session.TryStepAt(states.Count, out _, out _), Is.False);
        }
    }
}
