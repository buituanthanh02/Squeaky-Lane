using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 015 cổng rửa: có hầm rửa (WashGate) thì xe chạy xuyên hẳn ra ngoài bãi, bò chậm, rồi lùi về; luật Core không đổi.
    public sealed class WashGate015Tests
    {
        private GameObject root, gatePrefab;
        private BoardView board;
        private ActionAnimator animator;
        private FeelConfig feel;
        private VisualPalette palette;
        private MechanicCatalog catalog;
        private Material block;

        [SetUp]
        public void Setup()
        {
            root = new GameObject("015 wash gate test");
            board = root.AddComponent<BoardView>();
            animator = root.AddComponent<ActionAnimator>();
            feel = ScriptableObject.CreateInstance<FeelConfig>();
            palette = ScriptableObject.CreateInstance<VisualPalette>();
            catalog = ScriptableObject.CreateInstance<MechanicCatalog>();
            block = new Material(Shader.Find("Standard"));
            Set(palette, "material", block);
            // Prefab giả: chỉ cần MechanicView loại WashGate + WashStationView + một chổi đứng (Spin xoay để X local chỉ lên).
            gatePrefab = new GameObject("WashGate test");
            gatePrefab.AddComponent<MechanicView>().Configure(MechanicKind.WashGate);
            var roller = new GameObject("Roller L");
            roller.transform.SetParent(gatePrefab.transform, false);
            var spin = new GameObject("Spin");
            spin.transform.SetParent(roller.transform, false);
            spin.transform.localRotation = Quaternion.Euler(0, 0, 90);
            gatePrefab.AddComponent<WashStationView>();
            var entry = new MechanicCatalog.Entry { kind = MechanicKind.WashGate, variant = 0, prefab = gatePrefab };
            Set(catalog, "entries", new[] { entry });
        }

        [TearDown]
        public void Cleanup()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(gatePrefab);
            Object.DestroyImmediate(feel);
            Object.DestroyImmediate(palette);
            Object.DestroyImmediate(catalog);
            Object.DestroyImmediate(block);
        }

        // Bãi 4×1, xe hồng 2 ô ở cột 0-1 dính bùn, cổng nước bên phải hàng 0: chạy phải 2 ô, rửa, lùi về cột 0.
        private GameSession Bind()
        {
            var builder = new LevelDefBuilder(4, 1);
            builder.Cars.Add(new CarDef(Axis.Horizontal, 0, 0, TileColor.Pink, mud: 1));
            builder.Gates.Add(new GateDef(GateEdge.Right, 0, TileColor.Water));
            var session = new GameSession(builder.Build());
            board.Build(session.Level, session.State, palette, null, catalog);
            animator.Initialize(board, feel, session.State);
            var command = new SolverMove(SolverMoveKind.MoveCar, 0, 1);
            animator.Enqueue(command, session.State, session.Apply(command));
            return session;
        }

        [Test]
        public void CarDrivesFullyThroughGateThenBacksIntoLot()
        {
            Set(feel, "washGateReachCells", 1.35f);
            Set(feel, "washGateCrawlSeconds", 1f);
            Set(feel, "washGatePauseSeconds", .1f);
            var session = Bind();
            var car = board.Car(0);
            float edge = board.Cell(0, 3.5f).x;
            var station = board.WashGateAt(new GateDef(GateEdge.Right, 0, TileColor.Water));
            Assert.That(station, Is.Not.Null, "Cổng nước phải dựng thành hầm rửa khi catalog có WashGate");

            float farthest = float.MinValue;
            bool washing = false;
            for (int i = 0; i < 300; i++)
            {
                animator.Advance(.01f);
                farthest = Mathf.Max(farthest, car.transform.localPosition.x);
                washing |= station.IsActive;
            }
            Assert.That(washing, Is.True, "Chổi/vòi của hầm phải chạy khi xe đi qua");
            // 036: xe chui hầm vừa đủ qua hai vòm, cả xe còn trong màn hình.
            Assert.That(farthest + car.Length * .5f, Is.EqualTo(edge + 1.35f).Within(.02f), "Đầu xe tiến đúng quãng vào hầm");
            Assert.That(animator.IsBusy, Is.False);
            Assert.That(car.transform.localPosition.x, Is.EqualTo(board.Position(session.State.CarAt(0), car.Length).x).Within(.001f),
                "Kết thúc đúng chỗ Core trả về (lùi về cột 0)");
            Assert.That(session.State.CarAt(0).Mud, Is.Zero);
            Assert.That(car.HasMud, Is.False);
        }

        // 036: màn rửa chỉ chạy đúng một lần mỗi lượt vào hầm, và xe khựng lại khoe sau khi lùi ra sạch.
        [Test]
        public void TunnelEvents_FireOnceEach_AndTheCarHoldsStillToShowOff()
        {
            Set(feel, "washGateShineSeconds", .4f);
            var session = Bind();
            var car = board.Car(0);
            int entered = 0, left = 0;
            float busy = 0;
            animator.TunnelEntered += (view, station, crawl, until) => { entered++; busy = until; Assert.That(left, Is.Zero, "vào hầm phải trước khi ra"); };
            animator.TunnelLeft += view => { left++; Assert.That(entered, Is.EqualTo(1)); };
            const float dt = .01f;
            float leftAt = -1, movedAt = -1, x = car.transform.localPosition.x;
            for (int i = 0; i < 600 && animator.IsBusy; i++)
            {
                animator.Advance(dt);
                float now = car.transform.localPosition.x;
                if (left == 1 && leftAt < 0) { leftAt = i * dt; x = now; }
                else if (leftAt >= 0 && movedAt < 0 && Mathf.Abs(now - x) > .005f) { movedAt = i * dt; }
            }

            Assert.That(entered, Is.EqualTo(1));
            Assert.That(left, Is.EqualTo(1));
            Assert.That(busy, Is.GreaterThan(feel.WashGateCrawlSeconds + feel.WashGatePauseSeconds), "chổi quay tới khi xe lùi ra tới nơi");
            Assert.That(movedAt - leftAt, Is.GreaterThanOrEqualTo(.4f - .03f), "xe phải khựng lại sau khi sạch");
            Assert.That(session.State.CarAt(0).Mud, Is.Zero);
        }

        // Lỗi người làm quay video 26/11: lùi khỏi thảm chậm rồi các ô lùi sau nhảy lên tốc độ tối đa.
        // Từ lúc bắt đầu lùi tới khi dừng, tốc độ chỉ tăng dần (bứt tốc) rồi giữ trần 1/StepSeconds.
        [Test]
        public void BackingOutAcceleratesSmoothlyWithoutSpeedJump()
        {
            Set(feel, "washGatePauseSeconds", .1f);
            // 036: nhịp khựng khoe sau khi lùi ra là dừng có chủ đích; bài này soi đoạn lùi liền mạch khi không khựng.
            Set(feel, "washGateShineSeconds", 0f);
            var builder = new LevelDefBuilder(6, 1);
            builder.Cars.Add(new CarDef(Axis.Horizontal, 0, 4, TileColor.Pink, mud: 1));
            builder.Gates.Add(new GateDef(GateEdge.Right, 0, TileColor.Water));
            var session = new GameSession(builder.Build());
            board.Build(session.Level, session.State, palette, null, catalog);
            animator.Initialize(board, feel, session.State);
            var command = new SolverMove(SolverMoveKind.MoveCar, 0, 1);
            animator.Enqueue(command, session.State, session.Apply(command));
            const float dt = .01f;
            float max = 1 / feel.StepSeconds, previousX = board.Car(0).transform.localPosition.x, previousSpeed = 0;
            bool backing = false;
            int frames = 0;
            while (animator.IsBusy && frames++ < 2000)
            {
                animator.Advance(dt);
                float x = board.Car(0).transform.localPosition.x;
                float speed = (previousX - x) / dt; // dương khi lùi sang trái
                if (speed > .01f) { backing = true; }
                // Chỉ xét đoạn lùi tới ô cuối; cú va tường (Stop) sau đó có nhịp riêng.
                if (backing && speed > .01f && x > board.Cell(0, .5f).x + .01f)
                {
                    Assert.That(speed, Is.LessThanOrEqualTo(max * 1.02f), "Không vượt tốc độ tối đa khi lùi");
                    Assert.That(speed, Is.GreaterThanOrEqualTo(previousSpeed - max * .02f), "Đang lùi thì không được chậm lại rồi vọt lên (tốc độ chỉ tăng dần)");
                    Assert.That(speed - previousSpeed, Is.LessThan(max * .12f), "Không nhảy tốc giữa hai khung (video 26/11: 5 → 10 ô/s)");
                    previousSpeed = speed;
                }
                previousX = x;
            }
            Assert.That(backing, Is.True);
        }

        [Test]
        public void UndoMidWashStopsGateAndRestoresMud()
        {
            var session = Bind();
            var station = board.WashGateAt(new GateDef(GateEdge.Right, 0, TileColor.Water));
            for (int i = 0; i < 60; i++) { animator.Advance(.01f); }
            Assert.That(station.IsActive, Is.True);
            session.Undo();
            animator.CancelAndSnap(session.State);
            Assert.That(station.IsActive, Is.False);
            Assert.That(board.Car(0).HasMud, Is.True);
        }

        [Test]
        public void StandingRollerSpinsAroundItsOwnAxis()
        {
            var view = gatePrefab.GetComponent<WashStationView>();
            var spin = gatePrefab.transform.Find("Roller L/Spin");
            var rest = spin.localRotation;
            var longAxis = spin.TransformDirection(Vector3.right);
            view.Begin(.5f, 360);
            view.Advance(.2f);
            Assert.That(Quaternion.Angle(rest, spin.localRotation), Is.GreaterThan(1f), "Chổi phải quay");
            Assert.That(Vector3.Angle(longAxis, spin.TransformDirection(Vector3.right)), Is.LessThan(.01f), "Quay quanh trục dài nên trục dài không đổi hướng");
            view.Cancel();
        }

        private static void Set(object target, string name, object value)
        {
            target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }
    }
}
