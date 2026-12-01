using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 030: vuốt nhạy hơn, chạm trượt vẫn bắt xe, mỗi ngón một lệnh, phản hồi khi chạm và mức rung.
    public sealed class Touch030Tests
    {
        private GameObject root;
        private BoardView board;
        private InputController input;
        private Camera camera;
        private RenderTexture texture;
        private VisualPalette palette;
        private Material material;
        private FeelConfig feel;
        private GameConfig config;
        private readonly List<SolverMove> commands = new List<SolverMove>();

        [SetUp]
        public void Setup()
        {
            root = new GameObject("Touch board");
            board = root.AddComponent<BoardView>();
            input = root.AddComponent<InputController>();
            feel = ScriptableObject.CreateInstance<FeelConfig>();
            config = ScriptableObject.CreateInstance<GameConfig>();
            palette = ScriptableObject.CreateInstance<VisualPalette>();
            material = new Material(Shader.Find("Standard"));
            typeof(VisualPalette).GetField("material", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(palette, material);

            // Hai xe ngang cách nhau một hàng trống, nhìn thẳng từ trên xuống.
            var level = new LevelDefBuilder(6, 3);
            level.Cars.Add(new CarDef(Axis.Horizontal, 0, 1, TileColor.Pink));
            level.Cars.Add(new CarDef(Axis.Horizontal, 2, 1, TileColor.Blue));
            level.Gates.Add(new GateDef(GateEdge.Right, 0, TileColor.Pink));
            level.Gates.Add(new GateDef(GateEdge.Right, 2, TileColor.Blue));
            var session = new GameSession(level.Build());
            board.Build(session.Level, session.State, palette);

            var cameraObject = new GameObject("Touch camera");
            cameraObject.transform.SetParent(root.transform);
            camera = cameraObject.AddComponent<Camera>();
            texture = new RenderTexture(Mathf.Max(64, Screen.width), Mathf.Max(64, Screen.height), 0);
            camera.targetTexture = texture;
            camera.orthographic = true;
            camera.orthographicSize = 6;
            camera.transform.position = new Vector3(0, 20, 0);
            camera.transform.rotation = Quaternion.Euler(90, 0, 0);
            Physics.SyncTransforms();

            commands.Clear();
            input.Initialize(camera, board, config);
            input.Command += commands.Add;
            input.Accepting = true;
        }

        [TearDown]
        public void Cleanup()
        {
            input.Command -= commands.Add;
            camera.targetTexture = null;
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(texture);
            Object.DestroyImmediate(palette);
            Object.DestroyImmediate(material);
            Object.DestroyImmediate(feel);
            Object.DestroyImmediate(config);
        }

        private float Threshold => Mathf.Max(1, Mathf.Min(Screen.width, Screen.height) * config.SwipeShortSideRatio);

        // Điểm trên màn hình của một chỗ trên xe, lệch theo trục thân và theo bề ngang (ô).
        private Vector2 On(int car, float along = .4f, float side = 0)
        {
            var view = board.Car(car).transform;
            return camera.WorldToScreenPoint(view.position + view.right * along + view.forward * side);
        }

        [Test]
        public void DefaultsAreTheApprovedNumbers()
        {
            Assert.That(config.SwipeShortSideRatio, Is.EqualTo(.03f).Within(1e-5f));
            Assert.That(config.SwipeAxisMinDot, Is.EqualTo(.5f).Within(1e-5f));
            Assert.That(config.NearCarCells, Is.EqualTo(.35f).Within(1e-5f));
            Assert.That(feel.AccelCells, Is.EqualTo(.6f).Within(1e-5f));
        }

        [TestCase(0, true)]
        [TestCase(55, true)]
        [TestCase(66, false)]
        public void SwipeAcceptsUpToSixtyDegreesOffAxis(float degrees, bool expected)
        {
            var gesture = new CarGesture();
            gesture.Begin(Vector2.zero, Vector2.up, 1, 40);
            Vector2 drag = Quaternion.Euler(0, 0, degrees) * Vector2.up * 60;
            Assert.That(gesture.TryDrag(drag, out _), Is.EqualTo(expected));
        }

        [Test]
        public void TwoOverlappingTapsMoveBothCars()
        {
            input.Press(0, On(0));
            input.Resolve();
            input.Press(1, On(1));
            input.Resolve();
            input.Lift(0, On(0));
            input.Resolve();
            input.Lift(1, On(1));
            input.Resolve();
            Assert.That(commands.Count, Is.EqualTo(2));
            Assert.That(commands[0].Index, Is.EqualTo(0));
            Assert.That(commands[1].Index, Is.EqualTo(1));
            Assert.That(commands[0].Sign, Is.EqualTo(1));
        }

        [Test]
        public void SecondRestingFingerDoesNotSwallowASwipe()
        {
            var start = On(0);
            var axis = (On(0, 1) - On(0, 0)).normalized;
            input.Press(0, start);
            input.Press(1, On(1));
            input.Resolve();
            input.Move(0, start + axis * (Threshold * 1.5f));
            input.Resolve();
            Assert.That(commands.Count, Is.EqualTo(1));
            Assert.That(commands[0].Index, Is.EqualTo(0));
            Assert.That(input.LastCommandWasSwipe, Is.True);
            Assert.That(input.IsPinching, Is.False);
        }

        [Test]
        public void FingersMovingApartZoomAndSendNoCommand()
        {
            int zooms = 0;
            input.Pinched += (scale, middle, delta) => zooms++;
            var a = On(0);
            var b = On(1);
            var apart = (a - b).normalized * (Threshold * .6f);
            input.Press(0, a);
            input.Press(1, b);
            input.Resolve();
            for (int step = 1; step <= 6; step++)
            {
                input.Move(0, a + apart * step);
                input.Move(1, b - apart * step);
                input.Resolve();
            }

            Assert.That(input.IsPinching, Is.True);
            input.Lift(0, a + apart * 6);
            input.Resolve();
            input.Lift(1, b - apart * 6);
            input.Resolve();
            Assert.That(commands, Is.Empty);
            Assert.That(zooms, Is.GreaterThan(0));
            Assert.That(input.IsPinching, Is.False);
        }

        [TestCase(.25f, true)]
        [TestCase(.55f, false)]
        public void NearMissBesideACarStillSelectsIt(float outside, bool expected)
        {
            var box = board.Car(0).GetComponent<BoxCollider>();
            var point = On(0, .4f, -(box.size.z * .5f + outside));
            input.Press(0, point);
            input.Resolve();
            input.Lift(0, point);
            input.Resolve();
            Assert.That(commands.Count, Is.EqualTo(expected ? 1 : 0));
        }

        // 035: chạm vào chỗ bị nút DEV che thì xe nằm dưới không nhận lệnh.
        [Test]
        public void BlockedAreaSwallowsTheTouch()
        {
            var point = On(0);
            input.Blocked = at => Vector2.Distance(at, point) < 1;
            input.Press(0, point);
            input.Resolve();
            input.Lift(0, point);
            input.Resolve();
            Assert.That(commands, Is.Empty);
            input.Blocked = null;
            input.Press(0, point);
            input.Resolve();
            input.Lift(0, point);
            input.Resolve();
            Assert.That(commands.Count, Is.EqualTo(1));
        }

        [Test]
        public void TouchedCarReactsUntilShortlyAfterRelease()
        {
            var car = board.Car(0);
            car.ConfigureFeel(feel);
            car.Press();
            car.Pull(1, Vector2.right);
            car.AdvanceFeel(.05f);
            Assert.That(car.Highlighted, Is.True);
            car.LetGo();
            car.AdvanceFeel(.02f);
            Assert.That(car.Highlighted, Is.True);
            car.AdvanceFeel(feel.TouchOutlineHoldSeconds + .05f);
            Assert.That(car.Highlighted, Is.False);
        }

        [Test]
        public void PinchNeedsBothFingersToChangeTheirSpread()
        {
            Vector2 a = new Vector2(100, 100), b = new Vector2(300, 100), step = new Vector2(40, 0);
            Assert.That(InputController.IsPinch(a, a - step, b, b + step, 30), Is.True);
            Assert.That(InputController.IsPinch(a, a - step * 2, b, b, 30), Is.False, "chỉ một ngón đi là vuốt");
            Assert.That(InputController.IsPinch(a, a + step, b, b + step, 30), Is.False, "hai ngón đi cùng hướng");
        }

        [Test]
        public void OutsideDistanceIsZeroInsideTheFootprint()
        {
            var half = new Vector3(1, 1, .4f);
            Assert.That(InputController.OutsideDistance(new Vector3(.5f, 3, .2f), half), Is.EqualTo(0));
            Assert.That(InputController.OutsideDistance(new Vector3(1.3f, 0, .8f), half), Is.EqualTo(.5f).Within(1e-5f));
        }

        [Test]
        public void StrongerPulseBreaksThroughTheGapWeakerOneIsDropped()
        {
            var throttle = new HapticThrottle();
            Assert.That(throttle.Allow(HapticKind.Tap, 1, .12f), Is.True);
            Assert.That(throttle.Allow(HapticKind.Tap, 1.05f, .12f), Is.False);
            Assert.That(throttle.Allow(HapticKind.Crash, 1.05f, .12f), Is.True);
            Assert.That(throttle.Allow(HapticKind.Bump, 1.1f, .12f), Is.False);
            Assert.That(throttle.Allow(HapticKind.Tap, 1.3f, .12f), Is.True);
        }

        [Test]
        public void PatternsGrowStrongerAndBlockedIsDouble()
        {
            long[] tap, bump, blocked;
            int[] tapPower, bumpPower, blockedPower;
            Haptics.Pattern(feel, HapticKind.Tap, out tap, out tapPower);
            Haptics.Pattern(feel, HapticKind.Bump, out bump, out bumpPower);
            Haptics.Pattern(feel, HapticKind.Blocked, out blocked, out blockedPower);
            Assert.That(bump[1], Is.GreaterThan(tap[1]));
            Assert.That(bumpPower[1], Is.GreaterThan(tapPower[1]));
            Assert.That(blocked.Length, Is.EqualTo(4));
            Assert.That(blockedPower.Length, Is.EqualTo(blocked.Length));
        }
    }
}
