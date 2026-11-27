using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 027: mỗi lượt chơi chỉ được hoàn tác một số lần (HUD và hộp Kẹt xe chung một quỹ); kẹt mà hết lượt thì thua.
    public sealed class Undo027Tests
    {
        [Test]
        public void Allowance_IsSharedAndStopsAtTheLimit()
        {
            var session = Practised(out var move);
            var undos = new UndoAllowance(2);
            Assert.That(undos.TryUndo(session), Is.True);
            Assert.That(undos.Remaining, Is.EqualTo(1));
            Assert.That(undos.TryRewind(session, 0), Is.False, "đang ở đầu màn thì không lùi được");
            Assert.That(session.Apply(move).Moved, Is.True);
            MoveAny(session);
            Assert.That(session.UndoCount, Is.EqualTo(2));
            Assert.That(undos.TryRewind(session, 0), Is.True, "hộp Kẹt xe lùi hai nước");
            Assert.That(session.UndoCount, Is.Zero);
            Assert.That(undos.Remaining, Is.Zero, "lùi nhiều nước vẫn chỉ tính một lượt");
            Assert.That(undos.CanUse, Is.False);

            session.Apply(move);
            var state = session.State;
            Assert.That(undos.TryUndo(session), Is.False);
            Assert.That(undos.TryRewind(session, 0), Is.False);
            Assert.That(session.State, Is.SameAs(state), "hết lượt thì bãi giữ nguyên");
            Assert.That(session.UndoCount, Is.EqualTo(1));
        }

        [Test]
        public void Allowance_DoesNotSpendWhenNothingIsUndone()
        {
            var session = Practised(out _);
            session.Restart();
            var undos = new UndoAllowance(3);
            Assert.That(undos.TryUndo(session), Is.False);
            Assert.That(undos.Remaining, Is.EqualTo(3));
        }

        [Test]
        public void EveryAttemptStartsFull_AndUntimedAttemptsAreUnlimited()
        {
            var session = Practised(out var move);
            var first = UndoAllowance.ForAttempt(true, 1);
            Assert.That(first.TryUndo(session), Is.True);
            Assert.That(first.CanUse, Is.False);
            Assert.That(UndoAllowance.ForAttempt(true, 1).Remaining, Is.EqualTo(1), "lượt mới được cấp lại đủ");

            var untimed = UndoAllowance.ForAttempt(false, 1);
            for (int i = 0; i < 4; i++)
            {
                session.Apply(move);
                Assert.That(untimed.TryUndo(session), Is.True);
            }

            Assert.That(untimed.Remaining, Is.EqualTo(UndoAllowance.Unlimited));
            Assert.That(new UndoAllowance(-7).Remaining, Is.EqualTo(UndoAllowance.Unlimited));
            Assert.That(new UndoAllowance(0).CanUse, Is.False);
        }

        [Test]
        public void ConfigAsset_GivesFiveUndos()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Config/GameConfig.asset");
            Assert.That(config.UndosPerAttempt, Is.EqualTo(5));
        }

        [Test]
        public void Navigator_StuckWithoutUndosFailsStraightAway()
        {
            var nav = new Navigator(3);
            nav.Handle(NavigationAction.SelectLevel, 2);
            Assert.That(nav.Handle(NavigationAction.OutOfUndos), Is.Empty, "chưa kẹt thì hết lượt không làm thua");
            nav.SetStuck(true);
            var failed = nav.Handle(NavigationAction.OutOfUndos);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.Failed));
            Assert.That(failed.Select(c => c.Kind), Does.Contain(NavigationCommandKind.PauseClock));
            Assert.That(nav.Handle(NavigationAction.Rescue), Is.Empty);
            Assert.That(nav.Handle(NavigationAction.Restart).Select(c => c.Kind), Does.Contain(NavigationCommandKind.RestartLevel));
            Assert.That(nav.LevelIndex, Is.EqualTo(2));
            Assert.That(nav.IsStuck, Is.False);
        }

        [Test]
        public void StuckButtonText_ShowsCountAndTimeCost()
        {
            Assert.That(NavigationView.StuckUndoText(true, 50, 2), Is.EqualTo("Hoàn tác (còn 2, -50% giờ)"));
            Assert.That(NavigationView.StuckUndoText(true, 0, 2), Is.EqualTo("Hoàn tác (còn 2)"));
            Assert.That(NavigationView.StuckUndoText(true, 50, -1), Is.EqualTo("Hoàn tác (-50% giờ)"));
            Assert.That(NavigationView.StuckUndoText(false, 50, -1), Is.EqualTo("Hoàn tác"));
        }

        [Test]
        public void FailedDialog_SaysWhenUndosRanOut()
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
                    Field(field).SetValue(nav, group);
                    return group;
                }

                foreach (var field in new[] { "levelSelect", "playing", "paused", "won", "lost", "stuckDialog", "failedDialog" }) { Make(field); }
                // Test assembly không tham chiếu TMP: lấy đúng loại từ field.
                var type = Field("failedMessage").FieldType;
                var label = new GameObject("message", typeof(RectTransform));
                label.transform.SetParent(root.transform, false);
                var text = label.AddComponent(type.Assembly.GetType("TMPro.TextMeshProUGUI"));
                Field("failedMessage").SetValue(nav, text);
                string Message() => (string)text.GetType().GetProperty("text").GetValue(text);

                nav.OutOfUndos = true;
                nav.ShowScreen(ScreenState.Failed);
                Assert.That(Message(), Does.Contain("Hết lượt hoàn tác!"));
                nav.ShowScreen(ScreenState.Lost);
                Assert.That(Message(), Is.EqualTo("Hết giờ!"));
                nav.OutOfUndos = false;
                nav.ShowScreen(ScreenState.Failed);
                Assert.That(Message(), Is.EqualTo("Thất bại!"));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static FieldInfo Field(string name) => typeof(NavigationView).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);

        // Bãi tập bùn lây, đã đi nước đầu của bài; trả về chính nước đó để đi lại sau khi lùi.
        private static GameSession Practised(out SolverMove move)
        {
            var file = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Resources/Tutorial/lesson_20_splash.json");
            var lesson = TutorialLesson.Parse(file.text, file.name);
            var step = lesson.Steps.First(s => s.Action == TutorialAction.Move);
            move = new SolverMove(SolverMoveKind.MoveCar, step.Target, step.Sign);
            var session = new GameSession(lesson.Board);
            Assert.That(session.Apply(move).Moved, Is.True);
            return session;
        }

        // Đi một nước bất kỳ còn đi được.
        private static void MoveAny(GameSession session)
        {
            for (int car = 0; car < session.Level.Cars.Count; car++)
            {
                foreach (var sign in new[] { 1, -1 })
                {
                    if (session.Apply(new SolverMove(SolverMoveKind.MoveCar, car, sign)).Moved) { return; }
                }
            }

            Assert.Fail("không còn nước nào đi được");
        }
    }
}
