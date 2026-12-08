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
    // 042: phóng to rồi giữ và vuốt để dời khung nhìn; vẽ nhỏ lại trên màn quá nét.
    public sealed class Pan042Tests
    {
        private GameObject root;
        private BoardView board;
        private InputController input;
        private Camera camera;
        private RenderTexture texture;
        private VisualPalette palette;
        private Material material;
        private GameConfig config;
        private readonly List<SolverMove> commands = new List<SolverMove>();
        private Vector2 panned;

        [SetUp]
        public void Setup()
        {
            root = new GameObject("Pan board");
            board = root.AddComponent<BoardView>();
            input = root.AddComponent<InputController>();
            config = ScriptableObject.CreateInstance<GameConfig>();
            palette = ScriptableObject.CreateInstance<VisualPalette>();
            material = new Material(Shader.Find("Standard"));
            typeof(VisualPalette).GetField("material", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(palette, material);
            var level = new LevelDefBuilder(6, 3);
            level.Cars.Add(new CarDef(Axis.Horizontal, 0, 1, TileColor.Pink));
            level.Gates.Add(new GateDef(GateEdge.Right, 0, TileColor.Pink));
            var session = new GameSession(level.Build());
            board.Build(session.Level, session.State, palette);
            var cameraObject = new GameObject("Pan camera");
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
            panned = Vector2.zero;
            input.Initialize(camera, board, config);
            input.Command += commands.Add;
            input.Panned += moved => panned += moved;
            input.CanPan = () => true;
            input.Accepting = true;
        }

        [TearDown]
        public void Cleanup()
        {
            camera.targetTexture = null;
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(texture);
            Object.DestroyImmediate(palette);
            Object.DestroyImmediate(material);
            Object.DestroyImmediate(config);
        }

        private float Threshold => Mathf.Max(1, Mathf.Min(Screen.width, Screen.height) * config.SwipeShortSideRatio);

        private Vector2 On(float along, float side = 0)
        {
            var view = board.Car(0).transform;
            return camera.WorldToScreenPoint(view.position + view.right * along + view.forward * side);
        }

        private Vector2 Along => (On(1) - On(0)).normalized;
        private Vector2 Across => (On(0, 1) - On(0)).normalized;
        private float Beside(float outside) => -(board.Car(0).GetComponent<BoxCollider>().size.z * .5f + outside);

        private void Swipe(Vector2 start, Vector2 direction)
        {
            input.Press(0, start);
            input.Resolve();
            input.Move(0, start + direction * (Threshold * 2));
            input.Resolve();
            input.Lift(0, start + direction * (Threshold * 3));
            input.Resolve();
        }

        [Test]
        public void SwipeOnEmptyGroundMovesTheViewByTheFingerPath()
        {
            Swipe(On(.4f, Beside(1.5f)), Along);
            Assert.That(commands, Is.Empty);
            Assert.That(Vector2.Distance(panned, Along * (Threshold * 3)), Is.LessThan(.5f));
        }

        [Test]
        public void SwipeAlongTheCarStillDrivesIt()
        {
            Swipe(On(.4f), Along);
            Assert.That(commands.Count, Is.EqualTo(1));
            Assert.That(panned, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void SwipeAcrossTheCarMovesTheView()
        {
            Swipe(On(.4f), Across);
            Assert.That(commands, Is.Empty);
            Assert.That(panned.magnitude, Is.GreaterThan(Threshold));
        }

        [Test]
        public void NearMissSwipeMovesTheViewOnlyWhenZoomed()
        {
            Swipe(On(.4f, Beside(.25f)), Along);
            Assert.That(commands, Is.Empty);
            input.CanPan = () => false;
            Swipe(On(.4f, Beside(.25f)), Along);
            Assert.That(commands.Count, Is.EqualTo(1));
        }

        [Test]
        public void HoldingBesideACarWaitsForReleaseWhileZoomed()
        {
            var point = On(.4f, Beside(.25f));
            input.Press(0, point);
            input.Resolve(config.TapHoldSeconds + 1);
            Assert.That(commands, Is.Empty);
            input.Lift(0, point);
            input.Resolve();
            Assert.That(commands.Count, Is.EqualTo(1), "chạm cạnh xe vẫn chạy xe khi nhả tay");
        }

        [Test]
        public void OneFingerDragNeedsAManualZoomAndStaysOnTheLot()
        {
            var screen = new Vector2(camera.pixelWidth, camera.pixelHeight);
            var zoom = new CameraZoom();
            zoom.Bind(camera, Vector3.zero, 10, Vector2.zero, new Vector2(1, .7f), new Vector2(5, 7));
            zoom.Reset(1.5f);
            Assert.That(zoom.CanPan, Is.False, "đang tự phóng thì chưa kéo");
            zoom.Pinch(1.4f, screen * .5f, Vector2.zero, screen, 2.2f);
            Assert.That(zoom.CanPan, Is.True);
            var before = zoom.Pan;
            zoom.Drag(new Vector2(0, -50), screen);
            Assert.That(zoom.Pan.y, Is.GreaterThan(before.y), "kéo xuống thì xem phần trên");
            zoom.Drag(new Vector2(0, -100000), screen);
            var edge = zoom.Pan;
            zoom.Drag(new Vector2(0, -100), screen);
            Assert.That(zoom.Pan, Is.EqualTo(edge), "không dời quá mép bãi");
        }

        [TestCase(1080, 2400, 810, 810, 1800)]
        [TestCase(720, 1600, 810, 720, 1600)]
        [TestCase(1440, 3200, 0, 1440, 3200)]
        public void OnlySharperScreensAreDrawnSmaller(int width, int height, int cap, int toWidth, int toHeight)
        {
            Assert.That(RenderBudget.Fit(width, height, cap), Is.EqualTo(new Vector2Int(toWidth, toHeight)));
        }
    }
}
