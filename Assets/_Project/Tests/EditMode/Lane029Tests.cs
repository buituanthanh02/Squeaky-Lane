using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 029: đường một lối ra đi lên, xe nối đuôi nhau không chặn lượt chạm, phố trang trí không che đường.
    public sealed class Lane029Tests
    {
        private static RoadRoute Route() => new RoadRoute(2.5f, 2, 1, .6f, .45f, 14);

        [Test]
        public void Route_BothBranchesAreContinuous_AndLeaveUpwardAtTheTopMiddle()
        {
            var route = Route();
            foreach (int side in new[] { -1, 1 })
            {
                var last = route.Point(side, 0, out _);
                Assert.That(last, Is.EqualTo(new Vector2(0, -route.HalfZ)), "hai nhánh bắt đầu giữa cạnh dưới");
                for (float d = .05f; d <= route.Length; d += .05f)
                {
                    var p = route.Point(side, d, out var heading);
                    Assert.That(Vector2.Distance(p, last), Is.LessThan(.056f), "đứt đoạn ở " + d);
                    Assert.That(heading.magnitude, Is.EqualTo(1).Within(.001f));
                    Assert.That(Vector2.Dot(heading, p - last), Is.GreaterThan(0), "hướng đầu xe ngược chiều chạy ở " + d);
                    Assert.That(p.x * side, Is.GreaterThanOrEqualTo(-.001f));
                    last = p;
                }

                var end = route.Point(side, route.Length, out var up);
                Assert.That(end.x, Is.EqualTo(0).Within(.001f));
                Assert.That(end.y, Is.GreaterThan(route.HalfZ + 10));
                Assert.That(up.y, Is.EqualTo(1).Within(.001f));
            }
        }

        [Test]
        public void Traffic_FollowerKeepsItsGap_NeverBacksUp_AndBothLeave()
        {
            var route = Route();
            var traffic = new RoadTraffic();
            traffic.Reset(route);
            traffic.Join(0, 1, new Vector2(route.HalfX, .5f), 2, TileColor.Pink);
            traffic.Join(1, 1, new Vector2(route.HalfX, -1.2f), 2, TileColor.Blue);
            var done = new bool[2];
            var distance = new float[2];
            for (int step = 0; step < 600 && traffic.Count > 0; step++)
            {
                traffic.Advance(.02f, 6, .3f, .8f);
                float lead = -1, follow = -1;
                for (int i = 0; i < traffic.Count; i++)
                {
                    var rider = traffic[i];
                    Assert.That(rider.Distance, Is.GreaterThanOrEqualTo(distance[rider.Car] - .0001f), "xe lùi");
                    distance[rider.Car] = rider.Distance;
                    done[rider.Car] |= rider.Done;
                    if (rider.Car == 0 && !rider.Done) { lead = rider.Distance; }
                    if (rider.Car == 1) { follow = rider.Distance; }
                }

                // Sau vài nhịp đầu (xe vừa nhập sát nhau thì chờ) hai xe cách nhau ít nhất một thân.
                if (step > 30 && lead >= 0 && follow >= 0) { Assert.That(lead - follow, Is.GreaterThanOrEqualTo(1.6f), "xe sau húc xe trước"); }
            }

            Assert.That(done, Is.All.True);
            Assert.That(traffic.Count, Is.Zero);
        }

        [Test]
        public void Traffic_BranchesMergeOneBehindAnother()
        {
            var route = Route();
            var traffic = new RoadTraffic();
            traffic.Reset(route);
            traffic.Join(0, 1, new Vector2(1.2f, route.HalfZ), 2, TileColor.Pink);
            traffic.Join(1, -1, new Vector2(-1.2f, route.HalfZ), 2, TileColor.Blue);
            float start = route.Length - route.MergeLength;
            for (int step = 0; step < 600 && traffic.Count > 0; step++)
            {
                traffic.Advance(.02f, 6, .3f, .8f);
                if (traffic.Count < 2 || traffic[0].Done) { continue; }
                // Khi cả hai đã ở đoạn chung thì không đè lên nhau.
                if (traffic[0].Distance > start && traffic[1].Distance > start)
                {
                    Assert.That(Mathf.Abs(traffic[0].Distance - traffic[1].Distance), Is.GreaterThanOrEqualTo(1.6f));
                }
            }

            Assert.That(traffic.Count, Is.Zero, "không xe nào kẹt lại");
        }

        [Test]
        public void Exit_HandsTheCarToTheRoad_WithoutBlockingInput_AndUndoBringsItBack()
        {
            var root = new GameObject("029 lane test");
            var feel = ScriptableObject.CreateInstance<FeelConfig>();
            var palette = ScriptableObject.CreateInstance<VisualPalette>();
            var theme = ScriptableObject.CreateInstance<UiTheme>();
            var lane = ScriptableObject.CreateInstance<LaneTheme>();
            var block = new Material(Shader.Find("Standard"));
            var environment = new GameObject("environment", typeof(SceneThemeView));
            try
            {
                var board = root.AddComponent<BoardView>();
                var animator = root.AddComponent<ActionAnimator>();
                Set(palette, "material", block);
                Set(lane, "groundMaterial", block);
                Set(lane, "propMaterial", block);
                Set(lane, "props", new[] { new LaneTheme.Prop { name = "cây", group = PropGroup.Tree, width = .8f, aspect = 1.2f, uv = new Rect(0, 0, 1, 1) } });
                Set(theme, "environmentPrefab", environment);
                Set(theme, "groundMaterial", block);
                Set(theme, "laneTheme", lane);
                Set(theme, "sceneStyle", SceneStyle.Lane);
                Set(board, "sceneTheme", theme);

                var builder = new LevelDefBuilder(4, 3);
                builder.Cars.Add(new CarDef(Axis.Horizontal, 1, 2, TileColor.Pink));
                builder.Cars.Add(new CarDef(Axis.Horizontal, 0, 0, TileColor.Blue));
                builder.Gates.Add(new GateDef(GateEdge.Right, 1, TileColor.Pink));
                builder.Gates.Add(new GateDef(GateEdge.Left, 0, TileColor.Blue));
                var session = new GameSession(builder.Build());
                board.Build(session.Level, session.State, palette);
                Assert.That(board.Road, Is.Not.Null);
                animator.Initialize(board, feel, session.State);
                var before = session.State;
                var command = new SolverMove(SolverMoveKind.MoveCar, 0, 1);
                animator.Enqueue(command, before, session.Apply(command));
                var car = board.Car(0);
                for (int i = 0; i < 100 && animator.IsBusy; i++) { animator.Advance(.02f); }
                Assert.That(animator.IsBusy, Is.False);
                Assert.That(animator.CarsOnRoad, Is.EqualTo(1), "xe còn chạy trên đường nhưng không chặn lượt chạm");
                Assert.That(car.gameObject.activeSelf, Is.True);

                animator.CancelAndSnap(before);
                Assert.That(animator.CarsOnRoad, Is.Zero);
                Assert.That(car.transform.localPosition, Is.EqualTo(board.Position(before.CarAt(0), car.Length)), "Hoàn tác trả xe về bãi");

                session = new GameSession(session.Level);
                animator.CancelAndSnap(session.State);
                animator.Enqueue(command, session.State, session.Apply(command));
                float highest = float.MinValue;
                for (int i = 0; i < 600 && (animator.IsBusy || animator.CarsOnRoad > 0); i++)
                {
                    animator.Advance(.02f);
                    if (car.gameObject.activeSelf) { highest = Mathf.Max(highest, car.transform.localPosition.z); }
                }

                Assert.That(animator.CarsOnRoad, Is.Zero);
                Assert.That(highest, Is.GreaterThan(8), "xe đi lên theo đường ra");
                Assert.That(car.gameObject.activeSelf && car.transform.localScale.x > .01f, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(environment);
                Object.DestroyImmediate(feel);
                Object.DestroyImmediate(palette);
                Object.DestroyImmediate(theme);
                Object.DestroyImmediate(lane);
                Object.DestroyImmediate(block);
            }
        }

        [Test]
        public void Town_FillsEveryLevel_WithoutCoveringTheRoad()
        {
            var lane = AssetDatabase.LoadAssetAtPath<LaneTheme>("Assets/_Project/Config/LaneTheme.asset");
            Assert.That(lane, Is.Not.Null, "chạy menu 029 Art/Build Lane Town");
            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
            Assert.That(theme.SceneStyle, Is.EqualTo(SceneStyle.Lane3D));
            Assert.That(theme.Lane, Is.SameAs(lane));
            float sin = Mathf.Sin(lane.ViewTilt * Mathf.Deg2Rad);
            for (int id = 101; id <= 125; id++)
            {
                var text = Resources.Load<TextAsset>("Levels/level_" + id);
                Assert.That(text, Is.Not.Null, "level " + id);
                var level = LevelJsonLoader.Load(text.text, "level_" + id);
                var route = lane.Route(level.Cols, level.Rows);
                var placed = LaneProps.Layout(level, lane, route);
                Assert.That(placed.Count, Is.GreaterThanOrEqualTo(40), "phố thưa ở màn " + id);
                var ring = Rect.MinMaxRect(-route.HalfX - lane.RoadWidth * .5f, -(route.HalfZ + lane.RoadWidth * .5f) * sin,
                    route.HalfX + lane.RoadWidth * .5f, (route.HalfZ + lane.RoadWidth * .5f) * sin);
                var exit = Rect.MinMaxRect(-lane.RoadWidth * .5f, 0, lane.RoadWidth * .5f, 99);
                foreach (var item in placed)
                {
                    Assert.That(item.Screen.Overlaps(ring) || item.Screen.Overlaps(exit), Is.False, "vật che đường ở màn " + id);
                }

                var again = LaneProps.Layout(level, lane, route);
                Assert.That(again.Count, Is.EqualTo(placed.Count));
                Assert.That(again[0].X, Is.EqualTo(placed[0].X), "phố phải giống nhau mỗi lần vào màn");
            }
        }

        [Test]
        public void Town3D_StandsClearOfTheRoad_WithinTriangleBudget()
        {
            var lane = AssetDatabase.LoadAssetAtPath<LaneTheme>("Assets/_Project/Config/LaneTheme.asset");
            Assert.That(lane, Is.Not.Null);
            Assert.That(lane.Ready3D, Is.True, "chạy menu 029 Art/Build Lane 3D");
            float sin = Mathf.Sin(lane.ViewTilt * Mathf.Deg2Rad), cos = Mathf.Cos(lane.ViewTilt * Mathf.Deg2Rad);
            for (int id = 101; id <= 125; id++)
            {
                var text = Resources.Load<TextAsset>("Levels/level_" + id);
                Assert.That(text, Is.Not.Null, "level " + id);
                var level = LevelJsonLoader.Load(text.text, "level_" + id);
                var route = lane.Route(level.Cols, level.Rows);
                var mesh = CityBuilder.BuildLane(level, lane, route);
                try
                {
                    Assert.That(mesh.triangles.Length / 3, Is.InRange(5000, 60000), "tam giác phố 3D màn " + id);
                    float road = lane.RoadWidth * .5f;
                    float ringX = route.HalfX + road, ringV = (route.HalfZ + road) * sin;
                    int covering = 0;
                    foreach (var vertex in mesh.vertices)
                    {
                        float height = vertex.y - CityBuilder.Ground;
                        if (height < .03f) { continue; } // ô cỏ, lối đi nằm sát đất
                        float v = vertex.z * sin + height * cos, u = Mathf.Abs(vertex.x);
                        if ((u < ringX && Mathf.Abs(v) < ringV) || (u < road && v > 0)) { covering++; }
                    }

                    Assert.That(covering, Is.Zero, "vật che đường ở màn " + id);
                }
                finally { Object.DestroyImmediate(mesh); }
            }
        }

        private static void Set(object target, string name, object value)
        {
            target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }
    }
}
