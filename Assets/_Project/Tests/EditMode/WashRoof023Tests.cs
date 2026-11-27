using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 023: ô vòi xịt là mái trạm rửa: che xe đang đi qua, mờ đi khi có xe đứng lại bên dưới, rõ lại khi xe rời đi.
    public sealed class WashRoof023Tests
    {
        [Test]
        public void Roof_IsSolidWhileEmpty_SeeThroughWhenACarParksUnderIt()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<MechanicCatalog>("Assets/_Project/Config/MechanicCatalog.asset");
            var prefab = catalog.Prefab(MechanicKind.WashStation, 0);
            Assert.That(prefab.name, Is.EqualTo("WashRoof_0"), "chạy menu 023 VFX/Create Wash Roof");
            Assert.That(prefab.GetComponent<MechanicOcclusion>().IsConfigured, Is.True);
            Assert.That(prefab.transform.Find("Idle Bubbles").GetComponent<ParticleSystem>().main.loop, Is.True);

            var root = new GameObject("roof test");
            var feel = ScriptableObject.CreateInstance<FeelConfig>();
            var palette = ScriptableObject.CreateInstance<VisualPalette>();
            var material = new Material(Shader.Find("Standard"));
            try
            {
                typeof(VisualPalette).GetField("material", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(palette, material);
                var builder = new LevelDefBuilder(6, 1);
                builder.Cars.Add(new CarDef(Axis.Horizontal, 0, 0, TileColor.Pink));
                builder.Sprays.Add(new Cell(0, 4));
                var session = new GameSession(builder.Build());
                var board = root.AddComponent<BoardView>();
                var animator = root.AddComponent<ActionAnimator>();
                board.Build(session.Level, session.State, palette, null, catalog);
                animator.Initialize(board, feel, session.State);
                var station = board.WashStationAt(0, 4);
                Assert.That(station, Is.Not.Null);
                Assert.That(station.SeeThrough, Is.False);
                var occluders = (System.Collections.IList)typeof(BoardView).GetField("occluders", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(board);
                Assert.That(occluders.Contains(station.GetComponent<MechanicOcclusion>()), Is.False, "mái phải che xe đang chui qua");

                Run(animator, session, 1);
                Assert.That(session.State.CarAt(0).C, Is.EqualTo(4), "xe dừng ngay trên ô rửa");
                Assert.That(station.SeeThrough, Is.True);

                Run(animator, session, -1);
                Assert.That(station.SeeThrough, Is.False);
                Assert.That(session.Undo(), Is.True);
                animator.CancelAndSnap(session.State);
                Assert.That(station.SeeThrough, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(feel);
                Object.DestroyImmediate(palette);
                Object.DestroyImmediate(material);
            }
        }

        private static void Run(ActionAnimator animator, GameSession session, int sign)
        {
            var before = session.State;
            var command = new SolverMove(SolverMoveKind.MoveCar, 0, sign);
            animator.Enqueue(command, before, session.Apply(command));
            for (int i = 0; i < 600; i++) { animator.Advance(.01f); }
            Assert.That(animator.IsBusy, Is.False);
        }
    }
}
