using System.Collections.Generic;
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
    // 036: ra cổng thì xe chậm lại một lần xuống tốc độ đường rồi giữ nguyên, kể cả khi vừa thắng.
    public sealed class RoadSpeed036Tests
    {
        private const float Frame = 1f / 60;

        [Test]
        public void ExitingCar_SlowsOnceAtTheGate_ThenKeepsRoadSpeed_EvenWhenTheLevelIsWon()
        {
            var feel = ScriptableObject.CreateInstance<FeelConfig>();
            try
            {
                var speeds = DriveOut(feel);
                float road = feel.RoadSpeedCells, lot = 1 / feel.StepSeconds;
                int fastest = 0;
                for (int i = 1; i < speeds.Count; i++) { if (speeds[i] > speeds[fastest]) { fastest = i; } }

                Assert.That(speeds[fastest], Is.EqualTo(lot).Within(lot * .02f), "trong bãi đạt tốc độ tối đa");
                int settled = speeds.FindIndex(fastest, s => s <= road * 1.02f);
                Assert.That(settled, Is.GreaterThan(fastest), "xe không chậm lại ở cổng");
                for (int i = fastest + 1; i < settled; i++) { Assert.That(speeds[i], Is.LessThanOrEqualTo(speeds[i - 1] + .05f), "hãm mà lại tăng tốc, khung " + i); }

                // Từ đó tới khi khuất: không khựng ở cua, không giật lúc nhập đường, không bứt tốc khi thắng.
                // Cua chia ba đoạn thẳng: khung nằm vắt qua chỗ gãy đo ra ngắn hơn quãng đi thật, tối đa khoảng 5%.
                for (int i = settled; i < speeds.Count; i++) { Assert.That(speeds[i], Is.EqualTo(road).Within(road * .06f), "đổi tốc độ ở khung " + i); }
            }
            finally { Object.DestroyImmediate(feel); }
        }

        [Test]
        public void GameConfigAsset_DoesNotSpeedCarsUpAfterTheWin()
        {
            var feel = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
            Assert.That(feel.RoadWinHurry, Is.EqualTo(1));
            Assert.That(feel.RoadSpeedCells, Is.LessThan(1 / feel.StepSeconds), "đường phải chậm hơn bãi thì mới thấy xe chậm lại ở cổng");
        }

        // Một xe trượt năm ô rồi ra cổng phải, thắng màn ngay (bật Hurry như GameBootstrap). Trả tốc độ từng khung khi còn thấy xe.
        private static List<float> DriveOut(FeelConfig feel)
        {
            var root = new GameObject("036 speed test");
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
                Set(lane, "solidMaterial", block);
                Set(lane, "solidShadowMaterial", block);
                Set(theme, "environmentPrefab", environment);
                Set(theme, "groundMaterial", block);
                Set(theme, "laneTheme", lane);
                Set(board, "sceneTheme", theme);

                var builder = new LevelDefBuilder(7, 3);
                builder.Cars.Add(new CarDef(Axis.Horizontal, 1, 0, TileColor.Pink));
                builder.Gates.Add(new GateDef(GateEdge.Right, 1, TileColor.Pink));
                var session = new GameSession(builder.Build());
                board.Build(session.Level, session.State, palette);
                animator.Initialize(board, feel, session.State);
                var before = session.State;
                animator.Enqueue(new SolverMove(SolverMoveKind.MoveCar, 0, 1), before, session.Apply(new SolverMove(SolverMoveKind.MoveCar, 0, 1)));
                Assert.That(session.IsWin, Is.True);
                animator.Hurry = true;

                var car = board.Car(0);
                var speeds = new List<float>();
                var previous = car.transform.localPosition;
                for (int i = 0; i < 600 && (animator.IsBusy || animator.CarsOnRoad > 0); i++)
                {
                    animator.Advance(Frame);
                    var now = car.transform.localPosition;
                    // Khung cuối xe đã khuất và đoạn đường chỉ còn một phần.
                    if (car.gameObject.activeSelf && car.transform.localScale.x > .01f && animator.CarsOnRoad + (animator.IsBusy ? 1 : 0) > 0)
                    {
                        speeds.Add(Vector3.Distance(now, previous) / Frame);
                    }

                    previous = now;
                }

                Assert.That(animator.CarsOnRoad, Is.Zero);
                return speeds;
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(environment);
                Object.DestroyImmediate(palette);
                Object.DestroyImmediate(theme);
                Object.DestroyImmediate(lane);
                Object.DestroyImmediate(block);
            }
        }

        private static void Set(object target, string name, object value)
        {
            target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }
    }
}
