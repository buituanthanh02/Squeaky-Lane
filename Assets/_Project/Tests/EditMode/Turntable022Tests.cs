using NUnit.Framework;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 022: xe trên bàn xoay giữ đúng hướng đầu xe: xoay hai lần thì quay ngược, Hoàn tác trả lại, chạm vẫn đúng chiều luật.
    public sealed class Turntable022Tests
    {
        private GameObject root;
        private FeelConfig feel;
        private VisualPalette palette;
        private Material material;
        private BoardView board;
        private ActionAnimator animator;
        private GameSession session;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("turntable test");
            feel = ScriptableObject.CreateInstance<FeelConfig>();
            palette = ScriptableObject.CreateInstance<VisualPalette>();
            material = new Material(Shader.Find("Standard"));
            typeof(VisualPalette).GetField("material", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(palette, material);
            board = root.AddComponent<BoardView>();
            animator = root.AddComponent<ActionAnimator>();
            var builder = new LevelDefBuilder(5, 2);
            builder.Cars.Add(new CarDef(Axis.Horizontal, 0, 0, TileColor.Pink));
            builder.Tables.Add(new Cell(0, 0));
            session = new GameSession(builder.Build());
            board.Build(session.Level, session.State, palette);
            animator.Initialize(board, feel, session.State);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(feel);
            Object.DestroyImmediate(palette);
            Object.DestroyImmediate(material);
        }

        [Test]
        public void TwoRotations_CarFacesBackwards_ButPositiveDirectionFollowsRules()
        {
            Run(new SolverMove(SolverMoveKind.RotateTable, 0));
            AssertHeading(90, false);
            Run(new SolverMove(SolverMoveKind.RotateTable, 0));
            AssertHeading(180, true);
            Run(new SolverMove(SolverMoveKind.RotateTable, 0));
            AssertHeading(270, true);
            Run(new SolverMove(SolverMoveKind.RotateTable, 0));
            AssertHeading(0, false);
        }

        [Test]
        public void UndoRestoresHeading_AndMovingKeepsIt()
        {
            Run(new SolverMove(SolverMoveKind.RotateTable, 0));
            Run(new SolverMove(SolverMoveKind.RotateTable, 0));
            Run(new SolverMove(SolverMoveKind.MoveCar, 0, 1));
            Assert.That(session.State.CarAt(0).C, Is.GreaterThan(0), "xe chạy sang phải theo luật");
            AssertHeading(180, true);
            Assert.That(session.Undo(), Is.True);
            animator.CancelAndSnap(session.State);
            AssertHeading(180, true);
            Assert.That(session.Undo(), Is.True);
            animator.CancelAndSnap(session.State);
            AssertHeading(90, false);
            session.Restart();
            animator.CancelAndSnap(session.State);
            AssertHeading(0, false);
        }

        // 030: mâm mũi tên vàng khi còn xoay được, xám khi xe trên bàn không xe nào xoay được.
        [Test]
        public void TableTurnsGrey_OnlyWhenCarsOnItCannotRotate()
        {
            var catalog = UnityEditor.AssetDatabase.LoadAssetAtPath<MechanicCatalog>("Assets/_Project/Config/MechanicCatalog.asset");
            var builder = new LevelDefBuilder(3, 3);
            builder.Cars.Add(new CarDef(Axis.Horizontal, 0, 0, TileColor.Pink));
            builder.Cars.Add(new CarDef(Axis.Horizontal, 1, 0, TileColor.Blue));
            builder.Tables.Add(new Cell(0, 0));
            var two = new GameSession(builder.Build());
            board.Build(two.Level, two.State, palette, null, catalog);
            Transform table = null;
            foreach (var view in root.GetComponentsInChildren<MechanicView>(true))
            {
                if (view.Kind == MechanicKind.Turntable) { table = view.transform; }
            }

            Assert.That(table, Is.Not.Null);
            var ready = table.Find("Ready");
            var locked = table.Find("Locked");
            Assert.That(ready, Is.Not.Null, "chạy menu 030 Art/Build Turntable A");
            Assert.That(locked, Is.Not.Null);
            Assert.That(locked.gameObject.activeSelf, Is.True, "hai xe chiếm kín bàn");
            Assert.That(ready.gameObject.activeSelf, Is.False);

            Assert.That(two.Apply(new SolverMove(SolverMoveKind.MoveCar, 0, 1)).Moved, Is.True);
            board.RefreshMechanics(two.State);
            Assert.That(ready.gameObject.activeSelf, Is.True, "một xe rời bàn thì xe còn lại xoay được");
            Assert.That(locked.gameObject.activeSelf, Is.False);

            var empty = new LevelDefBuilder(3, 3);
            empty.Cars.Add(new CarDef(Axis.Horizontal, 2, 0, TileColor.Pink));
            empty.Tables.Add(new Cell(0, 0));
            var level = empty.Build();
            Assert.That(BoardView.TableLocked(level, new GameSession(level).State, level.Tables[0]), Is.False, "bàn trống không khóa");
        }

        private void Run(SolverMove command)
        {
            var before = session.State;
            animator.Enqueue(command, before, session.Apply(command));
            for (int i = 0; i < 400; i++) { animator.Advance(.01f); }
            Assert.That(animator.IsBusy, Is.False);
        }

        private void AssertHeading(float yaw, bool reversed)
        {
            var car = board.Car(0);
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(car.transform.localEulerAngles.y, yaw)), Is.LessThan(.5f), "yaw " + car.transform.localEulerAngles.y);
            Assert.That(car.Reversed, Is.EqualTo(reversed));
            var axis = session.State.CarAt(0).Axis == Axis.Horizontal ? Vector3.right : Vector3.back;
            Assert.That(Vector3.Dot(car.PositiveDirection, axis), Is.GreaterThan(.99f), "chạm nửa xe phải theo chiều luật");
        }
    }
}
