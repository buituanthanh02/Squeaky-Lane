using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 024: kẹt xe mở hộp phải chọn: Hoàn tác (mất nửa giờ còn lại, lùi về chỗ còn giải được) hoặc Chơi lại (hộp Thất bại).
    public sealed class Stuck024Tests
    {
        [Test]
        public void Navigator_StuckDialogNeedsAChoice()
        {
            var nav = new Navigator(3);
            nav.Handle(NavigationAction.SelectLevel, 1);
            Assert.That(nav.Handle(NavigationAction.Stuck), Is.Empty, "chưa kẹt thì không mở hộp");
            nav.SetStuck(true);
            var open = nav.Handle(NavigationAction.Stuck);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.Stuck));
            Assert.That(open.Select(c => c.Kind), Does.Contain(NavigationCommandKind.PauseClock));
            Assert.That(nav.Handle(NavigationAction.Back), Is.Empty);
            Assert.That(nav.Handle(NavigationAction.Pause), Is.Empty);
            Assert.That(nav.Handle(NavigationAction.Won), Is.Empty);

            var rescue = nav.Handle(NavigationAction.Rescue);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.Playing));
            Assert.That(nav.IsStuck, Is.False);
            Assert.That(rescue.Select(c => c.Kind), Is.EqualTo(new[] { NavigationCommandKind.ResumeClock, NavigationCommandKind.ShowScreen }),
                "hoàn tác không nạp lại màn");
            Assert.That(nav.Handle(NavigationAction.GiveUp), Is.Empty);

            nav.SetStuck(true);
            nav.Handle(NavigationAction.Stuck);
            nav.Handle(NavigationAction.GiveUp);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.Failed));
            var retry = nav.Handle(NavigationAction.Restart);
            Assert.That(retry.Select(c => c.Kind), Does.Contain(NavigationCommandKind.RestartLevel));
            Assert.That(nav.LevelIndex, Is.EqualTo(1));

            nav.SetStuck(true);
            nav.Handle(NavigationAction.Stuck);
            nav.Handle(NavigationAction.GiveUp);
            nav.Handle(NavigationAction.Back);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.LevelSelect));
        }

        [Test]
        public void RescueUndo_TakesAFractionOfTheRemainingTime()
        {
            var timer = new LevelTimer(40, 3, 5, .5f, .2f);
            timer.Paused = true;
            timer.ChargeFraction(.5f);
            Assert.That(timer.Remaining, Is.EqualTo(20).Within(.001f));
            timer.ChargeFraction(.5f);
            Assert.That(timer.Remaining, Is.EqualTo(10).Within(.001f));
            Assert.That(timer.IsOver, Is.False, "mất một nửa phần còn lại nên không bao giờ hết giờ vì hoàn tác");
            Assert.Throws<System.ArgumentOutOfRangeException>(() => timer.ChargeFraction(1.1f));
            var untimed = new LevelTimer(0, 3, 5, .5f, .2f);
            untimed.ChargeFraction(.5f);
            Assert.That(untimed.IsTimed, Is.False);
        }

        [Test]
        public void RescueDepth_GoesBackToTheLastPositionThatCanStillBeWon()
        {
            var lessonFile = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Resources/Tutorial/lesson_20_splash.json");
            var lesson = TutorialLesson.Parse(lessonFile.text, lessonFile.name);
            // Bãi tập bùn lây: hai nước đầu của bài dẫn vào thế kẹt.
            var moves = lesson.Steps.Where(s => s.Action == TutorialAction.Move).Take(2)
                .Select(s => new SolverMove(SolverMoveKind.MoveCar, s.Target, s.Sign)).ToArray();

            var session = new GameSession(lesson.Board);
            using (var detector = new StuckDetector(session, 300000))
            {
                Assert.That(Solve(detector), Is.EqualTo(StuckStatus.Winnable));
                foreach (var move in moves)
                {
                    Assert.That(session.Apply(move).Moved, Is.True);
                    Solve(detector);
                    if (detector.Status == StuckStatus.Stuck) { break; }
                }

                Assert.That(detector.Status, Is.EqualTo(StuckStatus.Stuck));
                int dead = session.UndoCount;
                Assert.That(detector.RescueDepth, Is.EqualTo(dead - 1), "đã kiểm từng nước thì chỉ lùi một nước");
                Assert.That(session.RewindTo(detector.RescueDepth), Is.True);
                Assert.That(Solve(detector), Is.EqualTo(StuckStatus.Winnable));
            }

            // Đi nhanh hơn bộ dò: chưa kiểm nước giữa thì lùi hẳn về chỗ đã chắc chắn giải được.
            var quick = new GameSession(lesson.Board);
            using (var detector = new StuckDetector(quick, 300000))
            {
                foreach (var move in moves) { quick.Apply(move); }
                Assert.That(detector.RescueDepth, Is.Zero);
                Assert.That(quick.RewindTo(detector.RescueDepth), Is.True);
                Assert.That(quick.UndoCount, Is.Zero);
                Assert.That(quick.RewindTo(0), Is.False);
            }
        }

        [Test]
        public void Scene_HasBothDialogsAndTheirButtonsWired()
        {
            const string path = "Assets/_Project/Scenes/Play.unity";
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
            bool opened = !scene.isLoaded;
            if (opened)
            {
                scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path, UnityEditor.SceneManagement.OpenSceneMode.Additive);
            }

            try
            {
                NavigationView nav = null;
                foreach (var item in scene.GetRootGameObjects()) { nav = nav != null ? nav : item.GetComponentInChildren<NavigationView>(true); }
                Assert.That(nav, Is.Not.Null);
                Assert.That(nav.HasStuckDialog, Is.True, "chạy menu 024 UI/Build Stuck Dialogs");
                var data = new SerializedObject(nav);
                foreach (var field in new[] { "stuckUndoButton", "stuckRestartButton", "failedRetryButton", "failedCloseButton" })
                {
                    var button = (Button)data.FindProperty(field).objectReferenceValue;
                    Assert.That(button, Is.Not.Null, field);
                    var dialog = (CanvasGroup)data.FindProperty(field.StartsWith("stuck") ? "stuckDialog" : "failedDialog").objectReferenceValue;
                    Assert.That(button.transform.IsChildOf(dialog.transform), Is.True, field);
                    Assert.That(dialog.alpha, Is.Zero, "hộp ẩn sẵn");
                }

                Assert.That(data.FindProperty("stuckUndoLabel").objectReferenceValue, Is.Not.Null);
                Assert.That(data.FindProperty("failedTitle").objectReferenceValue, Is.Not.Null);
            }
            finally
            {
                if (opened) { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true); }
            }
        }

        [Test]
        public void ClosingTheFailedDialog_ReturnsToTheMainMenu()
        {
            var root = new GameObject("nav", typeof(RectTransform));
            try
            {
                var nav = root.AddComponent<NavigationView>();
                CanvasGroup Make(string field)
                {
                    var item = new GameObject(field, typeof(RectTransform), typeof(CanvasGroup));
                    item.transform.SetParent(root.transform, false);
                    var group = item.GetComponent<CanvasGroup>();
                    group.alpha = 0;
                    typeof(NavigationView).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(nav, group);
                    return group;
                }

                foreach (var field in new[] { "levelSelect", "playing", "paused", "won", "lost", "mainMenu" }) { Make(field); }
                var stuck = Make("stuckDialog");
                var failed = Make("failedDialog");
                nav.ShowScreen(ScreenState.Stuck);
                Assert.That(stuck.alpha, Is.EqualTo(1));
                Assert.That(stuck.blocksRaycasts, Is.True);
                nav.ShowScreen(ScreenState.Failed);
                Assert.That(stuck.alpha, Is.Zero);
                Assert.That(failed.alpha, Is.EqualTo(1));
                nav.ShowScreen(ScreenState.LevelSelect);
                Assert.That(failed.alpha, Is.Zero);
                Assert.That(nav.MainMenuOpen, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static StuckStatus Solve(StuckDetector detector)
        {
            for (int i = 0; i < 200 && detector.Status == StuckStatus.Unknown; i++) { detector.Poll(SearchBudget.Start(50)); }
            return detector.Status;
        }
    }
}
