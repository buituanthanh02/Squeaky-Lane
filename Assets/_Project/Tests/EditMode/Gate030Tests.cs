using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 030: cổng cọc chổi — gọn trong một ô, quay ra ngoài ở cả bốn cạnh, xe qua thì cọc ngả.
    public sealed class Gate030Tests
    {
        private GameObject root;
        private FeelConfig feel;
        private VisualPalette palette;
        private MechanicCatalog catalog;
        private Material material;
        private BoardView board;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("gate test");
            feel = ScriptableObject.CreateInstance<FeelConfig>();
            palette = ScriptableObject.CreateInstance<VisualPalette>();
            material = new Material(Shader.Find("Standard"));
            typeof(VisualPalette).GetField("material", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(palette, material);
            catalog = AssetDatabase.LoadAssetAtPath<MechanicCatalog>("Assets/_Project/Config/MechanicCatalog.asset");
            board = root.AddComponent<BoardView>();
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
        public void Prefabs_StayInsideOneCellWidth([NUnit.Framework.Range(0, 5)] int color)
        {
            var prefab = catalog.Prefab(MechanicKind.ColorGate, color);
            var gate = prefab.GetComponent<GateView>();
            Assert.That(gate, Is.Not.Null, "chạy menu 030 Art/Build Brush Gates");
            Assert.That(gate.IsConfigured, Is.True);
            var bounds = SceneThemeView.LocalBounds(prefab);
            Assert.That(bounds.min.x, Is.GreaterThan(-.5f), "cổng liền nhau không đè nhau");
            Assert.That(bounds.max.x, Is.LessThan(.5f));
            Assert.That(bounds.min.z, Is.GreaterThan(-.01f), "không lấn vào bãi ở mặt đất");
        }

        [Test]
        public void Board_PlacesGatesOnTheEdge_FacingOutward()
        {
            var level = FourGates();
            board.Build(level, GameState.Initial(level), palette, null, catalog);
            foreach (var gate in level.Gates)
            {
                var view = board.ColorGateAt(gate);
                Assert.That(view, Is.Not.Null, gate.Edge.ToString());
                var at = view.transform.localPosition;
                var outward = gate.Edge == GateEdge.Top ? Vector3.forward : gate.Edge == GateEdge.Bottom ? Vector3.back
                    : gate.Edge == GateEdge.Left ? Vector3.left : Vector3.right;
                Assert.That(Vector3.Dot(view.transform.localRotation * Vector3.forward, outward), Is.GreaterThan(.99f), gate.Edge.ToString());
                float half = gate.Edge == GateEdge.Left || gate.Edge == GateEdge.Right ? level.Cols * .5f : level.Rows * .5f;
                Assert.That(Vector3.Dot(at, outward), Is.EqualTo(half).Within(.001f), "gốc cổng nằm đúng mép bãi");
            }
        }

        [Test]
        public void Pass_LeansThePosts_ThenRests()
        {
            var level = FourGates();
            board.Build(level, GameState.Initial(level), palette, null, catalog);
            var gate = board.ColorGateAt(level.Gates[0]);
            Assert.That(gate.IsActive, Is.False);
            gate.Pass(.35f, feel);
            gate.Advance(.15f);
            Assert.That(gate.Tilt, Is.EqualTo(feel.GatePostTilt).Within(.01f), "cọc ngả hết cỡ lúc xe đang qua");
            for (int i = 0; i < 200; i++) { gate.Advance(.02f); }
            Assert.That(gate.IsActive, Is.False);
            Assert.That(gate.Tilt, Is.Zero);
        }

        [Test]
        public void CarLeaving_TriggersItsGate_PauseHoldsIt_UndoClearsIt()
        {
            var level = FourGates();
            var session = new GameSession(level);
            board.Build(session.Level, session.State, palette, null, catalog);
            var animator = root.AddComponent<ActionAnimator>();
            animator.Initialize(board, feel, session.State);
            var gate = board.ColorGateAt(level.Gates[0]);
            var command = new SolverMove(SolverMoveKind.MoveCar, 0, 1);
            var before = session.State;
            var result = session.Apply(command);
            Assert.That(result.State.CarAt(0).Alive, Is.False, "xe ra cổng phải");
            animator.Enqueue(command, before, result);
            for (int i = 0; i < 200 && !gate.IsActive; i++) { animator.Advance(.01f); }
            Assert.That(gate.IsActive, Is.True);
            foreach (var other in level.Gates)
            {
                if (other.Edge != level.Gates[0].Edge) { Assert.That(board.ColorGateAt(other).IsActive, Is.False); }
            }

            animator.Advance(.15f);
            float tilt = gate.Tilt;
            animator.Paused = true;
            animator.Advance(1);
            Assert.That(gate.Tilt, Is.EqualTo(tilt), "tạm dừng thì cổng đứng");
            animator.Paused = false;
            session.Undo();
            animator.CancelAndSnap(session.State);
            Assert.That(gate.IsActive, Is.False);
            Assert.That(gate.Tilt, Is.Zero);
        }

        // Cổng đầu tiên (phải, hàng 1) trùng màu xe 0 đang nằm ngang ở hàng đó.
        private static LevelDef FourGates()
        {
            var builder = new LevelDefBuilder(4, 4);
            builder.Cars.Add(new CarDef(Axis.Horizontal, 1, 0, TileColor.Pink));
            builder.Gates.Add(new GateDef(GateEdge.Right, 1, TileColor.Pink));
            builder.Gates.Add(new GateDef(GateEdge.Top, 2, TileColor.Blue));
            builder.Gates.Add(new GateDef(GateEdge.Bottom, 1, TileColor.Yellow));
            builder.Gates.Add(new GateDef(GateEdge.Left, 3, TileColor.Green));
            return builder.Build();
        }
    }
}
