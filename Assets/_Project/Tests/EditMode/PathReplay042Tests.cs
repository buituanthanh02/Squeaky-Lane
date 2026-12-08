using NUnit.Framework;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;
using static SqueakyLane.Tests.EditMode.RuleTestSupport;

namespace SqueakyLane.Tests.EditMode
{
    // 042: giữ sẵn đường thắng rồi chạy lại. Xe 0 và xe 1 nằm ngang, mỗi xe có cổng cùng màu bên phải.
    public sealed class PathReplay042Tests
    {
        private const int States = 1000;

        private static LevelDef TwoCars()
        {
            var b = new LevelDefBuilder(8, 8);
            b.Cars.Add(LaneCar(Axis.Horizontal, 3));
            b.Cars.Add(new CarDef(Axis.Horizontal, 5, 3, TileColor.Blue));
            b.Gates.Add(new GateDef(Edge(Axis.Horizontal, 1), 3, TileColor.Pink));
            b.Gates.Add(new GateDef(Edge(Axis.Horizontal, 1), 5, TileColor.Blue));
            return b.Build();
        }

        private static SolverMove Exit(int car) => new SolverMove(SolverMoveKind.MoveCar, car, 1);

        [Test]
        public void SkipsCarsThatAlreadyLeft_AndReturnsTheMovesItMade()
        {
            var level = TwoCars();
            var state = Exit(0).Apply(level, GameState.Initial(level), false).State;
            Assert.That(PathReplay.TryWin(level, state, new[] { Exit(0), Exit(1) }, out var winning), Is.True);
            Assert.That(winning.Count, Is.EqualTo(1));
            Assert.That(winning[0].Index, Is.EqualTo(1));
        }

        [Test]
        public void PathThatDoesNotFinish_IsNotAProof()
        {
            var level = TwoCars();
            Assert.That(PathReplay.TryWin(level, GameState.Initial(level), new[] { Exit(0) }, out var winning), Is.False);
            Assert.That(winning, Is.Null);
            Assert.That(PathReplay.TryWin(level, GameState.Initial(level), null, out _), Is.False);
        }

        // Không cho bộ giải chút thời gian nào: chỉ đường đã biết mới đổi được hướng.
        [Test]
        public void TapAssist_UsesTheKnownPathWhenThereIsNoTimeToSearch()
        {
            var level = TwoCars();
            var state = GameState.Initial(level);
            Assert.That(TapAssist.Resolve(level, state, 0, -1, States, 0), Is.EqualTo(-1));
            Assert.That(TapAssist.Resolve(level, state, 0, -1, States, 0, new[] { Exit(1) }), Is.EqualTo(1));
        }

        [Test]
        public void StuckDetector_KeepsAWinningPathAcrossMoves()
        {
            var session = new GameSession(TwoCars());
            using (var stuck = new StuckDetector(session, States))
            {
                Assert.That(stuck.Poll(SearchBudget.Start(1000)), Is.EqualTo(StuckStatus.Winnable));
                Assert.That(PathReplay.TryWin(session.Level, session.State, stuck.KnownPath, out _), Is.True);
                Assert.That(session.Apply(stuck.KnownPath[0]).Moved, Is.True);
                // Chưa dò lại mà đường đã đi theo nước vừa rồi.
                Assert.That(stuck.KnownPath.Count, Is.EqualTo(1));
                Assert.That(PathReplay.TryWin(session.Level, session.State, stuck.KnownPath, out _), Is.True);
            }
        }
    }
}
