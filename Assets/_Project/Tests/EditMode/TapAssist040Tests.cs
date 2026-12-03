using NUnit.Framework;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;
using static SqueakyLane.Tests.EditMode.RuleTestSupport;

namespace SqueakyLane.Tests.EditMode
{
    // 040: chạm tự đi. Mọi ca dùng một xe ngang ở cột 3 của bãi 8 ô (xe chiếm cột 3–4).
    public sealed class TapAssist040Tests
    {
        private const int States = 1000;

        private static LevelDefBuilder Board()
        {
            var b = new LevelDefBuilder(8, 8);
            b.Cars.Add(LaneCar(Axis.Horizontal, 3));
            return b;
        }

        private static int Resolve(LevelDefBuilder b, int tapped)
        {
            var level = b.Build();
            return TapAssist.Resolve(level, GameState.Initial(level), 0, tapped, States);
        }

        [Test]
        public void TapAwayFromTheExit_StillExits()
        {
            var b = Board();
            b.Gates.Add(new GateDef(Edge(Axis.Horizontal, 1), 3, TileColor.Pink));
            Assert.That(Resolve(b, -1), Is.EqualTo(1));
            Assert.That(Resolve(b, 1), Is.EqualTo(1));
        }

        [Test]
        public void TapTowardABlockedSide_GoesTheOnlyWay()
        {
            var b = Board();
            b.Cones.Add(new Cell(3, 5));
            // Cổng bên trái để đi sang trái xong vẫn còn đường thắng.
            b.Gates.Add(new GateDef(Edge(Axis.Horizontal, -1), 3, TileColor.Pink));
            Assert.That(Resolve(b, 1), Is.EqualTo(-1));
        }

        [Test]
        public void NoWayToWinAfterwards_KeepsTheTappedSide()
        {
            var b = Board();
            b.Cones.Add(new Cell(3, 5));
            Assert.That(Resolve(b, 1), Is.EqualTo(1));
        }

        [Test]
        public void BothSidesOpenAndNoExit_KeepsTheTappedSide()
        {
            var b = Board();
            Assert.That(Resolve(b, 1), Is.EqualTo(1));
            Assert.That(Resolve(b, -1), Is.EqualTo(-1));
        }

        [Test]
        public void ExitsBothWays_KeepsTheTappedSide()
        {
            var b = Board();
            b.Gates.Add(new GateDef(Edge(Axis.Horizontal, 1), 3, TileColor.Pink));
            b.Gates.Add(new GateDef(Edge(Axis.Horizontal, -1), 3, TileColor.Pink));
            Assert.That(Resolve(b, 1), Is.EqualTo(1));
            Assert.That(Resolve(b, -1), Is.EqualTo(-1));
        }
    }
}
