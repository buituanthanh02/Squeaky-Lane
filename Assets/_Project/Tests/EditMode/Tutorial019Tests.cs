using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Tests.EditMode
{
    // 019 + 029: bài dạy nằm ngay trong file màn. Chạy thật từng bước trên màn đó,
    // để sửa màn hoặc luật làm hỏng bài thì test báo.
    public sealed class Tutorial019Tests
    {
        private const int MaxStates = 300000;

        private static int[] Order() => JsonUtility.FromJson<OrderData>(Resources.Load<TextAsset>("Levels/level_order").text).ids;
        private static TextAsset File(int id) => Resources.Load<TextAsset>("Levels/level_" + id.ToString("00"));
        private static TutorialLesson LessonOf(int id) => TutorialLesson.FromLevel(File(id).text, "level " + id);
        private static IEnumerable<int> LevelsWithLesson() => Order().Where(id => LessonOf(id) != null);

        [Test]
        public void Lessons_HaveUniqueKeys_AndFirstLevelHasOne()
        {
            var keys = LevelsWithLesson().Select(id => LessonOf(id).Key).ToArray();
            Assert.That(keys.Distinct().Count(), Is.EqualTo(keys.Length));
            Assert.That(LessonOf(Order()[0]), Is.Not.Null);
        }

        [TestCaseSource(nameof(LevelsWithLesson))]
        public void ScriptedSteps_CanBePlayed_AndNeverStrandThePlayer(int id)
        {
            var lesson = LessonOf(id);
            var runner = new TutorialRunner(lesson);
            var session = new GameSession(lesson.Board);
            Assert.That(Solve(session), Is.True, "màn phải giải được từ đầu");
            while (!runner.IsDone && runner.Current.Action != TutorialAction.Win)
            {
                var step = runner.Current;
                switch (step.Action)
                {
                    case TutorialAction.Next:
                        runner.Next();
                        break;
                    case TutorialAction.Pinch:
                        Assert.That(runner.AllowsZoom, Is.True);
                        runner.Zoomed();
                        break;
                    case TutorialAction.Booster:
                        var kind = (BoosterKind)step.Target;
                        Assert.That(runner.AllowsBooster(kind), Is.True);
                        if (kind == BoosterKind.Solve) { PlaySolve(session); }
                        runner.BoosterUsed(kind);
                        break;
                    case TutorialAction.Crane:
                        Assert.That(runner.AllowsCrane(step.Target), Is.True);
                        var check = new CraneCheck(session, step.Target, MaxStates);
                        while (check.Poll(SearchBudget.Start(50)) == BoosterSearchStatus.Searching) { }
                        Assert.That(check.Status, Is.EqualTo(BoosterSearchStatus.Ready), "xe được chỉ phải cẩu được");
                        Assert.That(session.Crane(step.Target), Is.True);
                        runner.Craned();
                        break;
                    case TutorialAction.Undo:
                        Assert.That(runner.AllowsUndo, Is.True);
                        Assert.That(session.Undo(), Is.True, "phải có nước để lùi");
                        runner.Undone();
                        break;
                    default:
                        var command = Command(step, session);
                        Assert.That(runner.Allows(command, step.Gesture == TutorialGesture.Swipe), Is.True);
                        Assert.That(session.Apply(command).Moved, Is.True, "bước " + runner.Index + ": " + step.Text);
                        runner.Moved();
                        break;
                }

                if (!session.IsWin) { Assert.That(Solve(session), Is.True, "đi theo bài rồi vẫn phải giải được"); }
            }
        }

        // Người chơi mới chưa biết Hoàn tác: sau các bước dạy của màn đầu không được còn thế kẹt.
        [Test]
        public void FirstLesson_HasNoDeadEnd_AfterItsScriptedMoves()
        {
            var lesson = LessonOf(Order()[0]);
            var runner = new TutorialRunner(lesson);
            var session = new GameSession(lesson.Board);
            while (runner.Current.Action != TutorialAction.Win)
            {
                if (runner.Current.Action == TutorialAction.Next) { runner.Next(); continue; }
                Assert.That(session.Apply(Command(runner.Current, session)).Moved, Is.True);
                runner.Moved();
            }

            var seen = new HashSet<string>();
            var open = new Queue<GameState>();
            open.Enqueue(session.State);
            seen.Add(Describe(session.State));
            while (open.Count > 0)
            {
                var state = open.Dequeue();
                var search = new WinSearch(lesson.Board, state, MaxStates);
                while (!search.IsDone) { search.Step(1000); }
                Assert.That(search.Win, Is.True, "kẹt ở thế " + Describe(state));
                for (int car = 0; car < state.CarCount; car++)
                {
                    for (int sign = -1; sign <= 1; sign += 2)
                    {
                        var result = new SolverMove(SolverMoveKind.MoveCar, car, sign).Apply(lesson.Board, state);
                        if (result.Moved && seen.Add(Describe(result.State))) { open.Enqueue(result.State); }
                    }
                }
            }
        }

        [Test]
        public void EveryMechanic_IsTaughtOnTheFirstLevelThatUsesIt()
        {
            string[] mechanics = { "mud", "water", "spray", "puddle", "splash", "paint", "table", "light", "truck", "portal", "pylon" };
            var taught = new HashSet<string>();
            foreach (int id in Order())
            {
                var level = LevelJsonLoader.Load(File(id).text, "level " + id);
                var lesson = LessonOf(id);
                if (lesson != null) { foreach (var name in lesson.Teaches) { taught.Add(name); } }
                foreach (var mechanic in mechanics)
                {
                    if (TutorialMechanics.Has(level, mechanic))
                    {
                        Assert.That(taught, Does.Contain(mechanic), "màn " + id + " dùng " + mechanic + " trước khi dạy");
                    }
                }

                // Cọc, barie, chốt chưa có bài: màn nào dùng thì phải thêm bài trước khi đưa vào danh sách.
                Assert.That(level.Cones.Count + level.Barriers.Count + level.Switches.Count, Is.Zero, "màn " + id);
            }
        }

        [Test]
        public void EachBooster_IsPractisedOnItsUnlockLevel()
        {
            var config = ScriptableObject.CreateInstance<GameConfig>();
            try
            {
                var order = Order();
                for (var kind = BoosterKind.Freeze; kind <= BoosterKind.Solve; kind++)
                {
                    int number = config.BoosterUnlockLevel(kind);
                    var lesson = LessonOf(order[number - 1]);
                    Assert.That(lesson, Is.Not.Null, "màn " + number);
                    Assert.That(lesson.Steps.Any(s => s.Action == TutorialAction.Booster && s.Target == (int)kind), Is.True, "màn " + number + " dạy " + kind);
                }
            }
            finally { Object.DestroyImmediate(config); }
        }

        [Test]
        public void Runner_BlocksWrongCar_WrongDirection_AndWrongGesture()
        {
            var lesson = LessonOf(Order()[0]);
            var runner = new TutorialRunner(lesson);
            var tap = lesson.Steps[0];
            var right = new SolverMove(SolverMoveKind.MoveCar, tap.Target, tap.Sign);
            Assert.That(runner.Allows(right, true), Is.False, "bước chạm không nhận vuốt");
            Assert.That(runner.Allows(new SolverMove(SolverMoveKind.MoveCar, tap.Target, -tap.Sign), false), Is.False);
            Assert.That(runner.Allows(new SolverMove(SolverMoveKind.MoveCar, 1 - tap.Target, tap.Sign), false), Is.False);
            Assert.That(runner.AllowsUndo, Is.False);
            Assert.That(runner.AllowsBooster(BoosterKind.Freeze), Is.False);
            Assert.That(runner.IsGuiding, Is.True);
            runner.Next();
            runner.Undone();
            Assert.That(runner.Index, Is.Zero, "chạm màn hình hay Hoàn tác không qua được bước chạy xe");
            Assert.That(runner.Allows(right, false), Is.True);
            runner.Moved();
            Assert.That(runner.Index, Is.EqualTo(1));
            runner.Finish();
            Assert.That(runner.IsDone, Is.True);
            Assert.That(runner.Allows(right, false), Is.False);
        }

        [Test]
        public void BoosterSteps_OnlyAcceptTheTaughtBoosterAndCar()
        {
            var lesson = LessonOf(Order()[new GameConfigProbe().CraneLevel - 1]);
            var runner = new TutorialRunner(lesson);
            Assert.That(runner.AllowsBooster(BoosterKind.Freeze), Is.False);
            Assert.That(runner.AllowsBooster(BoosterKind.Crane), Is.True);
            Assert.That(runner.AllowsCrane(0), Is.False, "chưa bấm ô Xe cẩu thì chưa chọn xe được");
            runner.BoosterUsed(BoosterKind.Crane);
            int target = runner.Current.Target;
            Assert.That(runner.AllowsCrane(target), Is.True);
            Assert.That(runner.AllowsCrane((target + 1) % lesson.Board.Cars.Count), Is.False);
            runner.Craned();
            Assert.That(runner.IsDone, Is.True);
        }

        // 035 + 042: chụm hai ngón dạy ở bãi rộng đầu tiên; ở bước đó chỉ phóng to mới qua được.
        [Test]
        public void FirstWideLot_TeachesPinch_AndOnlyZoomingPassesIt()
        {
            var order = Order();
            int wide = order.ToList().FindIndex(id => { var board = LevelJsonLoader.Load(File(id).text, "level " + id); return board.Cols * board.Rows >= 100; });
            Assert.That(wide, Is.GreaterThanOrEqualTo(0));
            var lesson = LessonOf(order[wide]);
            Assert.That(lesson, Is.Not.Null, "bãi rộng đầu tiên phải có bài");
            var runner = new TutorialRunner(lesson);
            while (runner.Current.Action != TutorialAction.Pinch) { runner.Next(); }
            int at = runner.Index;
            Assert.That(runner.AllowsZoom, Is.True);
            Assert.That(runner.IsGuiding, Is.True, "đang dạy thì đồng hồ đứng");
            Assert.That(runner.Allows(new SolverMove(SolverMoveKind.MoveCar, 0, 1), false), Is.False);
            Assert.That(runner.AllowsUndo, Is.False);
            runner.Next();
            Assert.That(runner.Index, Is.EqualTo(at), "chạm màn hình không qua được");
            runner.Zoomed();
            Assert.That(runner.Index, Is.EqualTo(at + 1));
        }

        // 042: lời giải thích Kẹt xe chỉ ở màn gặp đầu tiên; đã sang màn khác thì quay lại cũng không dạy nữa.
        [Test]
        public void StuckLesson_StaysOnItsFirstLevel_UntilThePlayerMovesOn()
        {
            var progress = new ProgressStore(new Memory());
            progress.EnterLevelForStuckLesson(5);
            progress.EnterLevelForStuckLesson(6);
            Assert.That(progress.StuckLessonOpen(6), Is.True, "chưa kẹt lần nào thì màn nào cũng còn dạy được");
            progress.RecordStuckLesson("stuck", 6);
            progress.EnterLevelForStuckLesson(6);
            Assert.That(progress.StuckLessonOpen(6), Is.True, "chơi lại đúng màn đó vẫn dạy");
            Assert.That(progress.StuckLessonShown("stuck"), Is.EqualTo(1));
            progress.EnterLevelForStuckLesson(7);
            Assert.That(progress.StuckLessonOpen(7), Is.False);
            progress.EnterLevelForStuckLesson(6);
            Assert.That(progress.StuckLessonOpen(6), Is.False);
            progress.ResetStuckLesson("stuck");
            Assert.That(progress.StuckLessonOpen(7), Is.True);
            Assert.That(progress.StuckLessonShown("stuck"), Is.EqualTo(0));
        }

        [Test]
        public void Seen_IsStoredPerLesson_AndCanBeReset()
        {
            var storage = new Memory();
            var progress = new ProgressStore(storage);
            Assert.That(progress.TutorialSeen("l101"), Is.False);
            progress.MarkTutorialSeen("l101");
            Assert.That(new ProgressStore(storage).TutorialSeen("l101"), Is.True);
            Assert.That(progress.TutorialSeen("l104"), Is.False);
            progress.ResetTutorial("l101");
            Assert.That(progress.TutorialSeen("l101"), Is.False);
        }

        [Test]
        public void Parse_RejectsBadLesson_AndAcceptsLevelWithoutOne()
        {
            const string board = "{\"cols\":4,\"rows\":4,\"cars\":[{\"axis\":\"h\",\"r\":0,\"c\":0,\"color\":\"blue\",\"len\":2}],";
            Assert.That(TutorialLesson.FromLevel(board + "\"name\":\"x\"}", "không có bài"), Is.Null);
            Assert.Throws<System.FormatException>(() => TutorialLesson.Parse(board + "\"name\":\"x\"}", "thiếu lesson"));
            Assert.Throws<System.FormatException>(() => TutorialLesson.Parse(board
                + "\"lesson\":{\"key\":\"k\",\"teaches\":[\"always\"],\"steps\":[{\"action\":\"move\",\"car\":3,\"text\":\"a\"}]}}", "sai xe"));
            Assert.Throws<System.FormatException>(() => TutorialLesson.Parse(board
                + "\"lesson\":{\"key\":\"k\",\"teaches\":[\"gió\"],\"steps\":[{\"action\":\"win\",\"text\":\"a\"}]}}", "sai cơ chế"));
            Assert.Throws<System.FormatException>(() => TutorialLesson.Parse(board
                + "\"lesson\":{\"key\":\"k\",\"teaches\":[\"booster\"],\"steps\":[{\"action\":\"booster\",\"booster\":\"bom\",\"text\":\"a\"}]}}", "sai booster"));
        }

        private static void PlaySolve(GameSession session)
        {
            var plan = new SolvePlan(session, 3, MaxStates);
            while (plan.Poll(SearchBudget.Start(50)) == BoosterSearchStatus.Searching) { }
            Assert.That(plan.Status, Is.EqualTo(BoosterSearchStatus.Ready));
            foreach (var move in plan.Moves) { Assert.That(session.Apply(move).Moved, Is.True); }
        }

        private static SolverMove Command(TutorialStep step, GameSession session)
        {
            if (step.Action == TutorialAction.RotatePylon) { return new SolverMove(SolverMoveKind.RotatePylon, step.Target); }
            if (step.Action == TutorialAction.RotateTable) { return new SolverMove(SolverMoveKind.RotateTable, step.Target); }
            if (step.Sign != 0) { return new SolverMove(SolverMoveKind.MoveCar, step.Target, step.Sign); }
            var forward = new SolverMove(SolverMoveKind.MoveCar, step.Target, 1);
            return forward.Apply(session.Level, session.State).Moved ? forward : new SolverMove(SolverMoveKind.MoveCar, step.Target, -1);
        }

        private static bool Solve(GameSession session)
        {
            var search = new WinSearch(session.Level, session.State, MaxStates);
            while (!search.IsDone) { search.Step(1000); }
            Assert.That(search.Win || search.Exhausted, Is.True, "solver phải kết luận được");
            return search.Win;
        }

        private static string Describe(GameState state)
        {
            var text = new System.Text.StringBuilder();
            for (int i = 0; i < state.CarCount; i++)
            {
                var car = state.CarAt(i);
                text.Append(car.Alive ? car.R + "," + car.C + "," + car.Axis + "," + car.Color + "," + car.Mud : "x").Append(';');
            }

            text.Append(state.Moves & 1);
            return text.ToString();
        }

        // Số màn mở Xe cẩu lấy từ mặc định của GameConfig.
        private sealed class GameConfigProbe
        {
            public int CraneLevel
            {
                get
                {
                    var config = ScriptableObject.CreateInstance<GameConfig>();
                    int level = config.BoosterUnlockLevel(BoosterKind.Crane);
                    Object.DestroyImmediate(config);
                    return level;
                }
            }
        }

        [System.Serializable]
        private sealed class OrderData
        {
            public int[] ids = null;
        }

        private sealed class Memory : IProgressStorage
        {
            private readonly Dictionary<string, int> values = new Dictionary<string, int>();
            public int GetInt(string key, int fallback) => values.TryGetValue(key, out int value) ? value : fallback;
            public void SetInt(string key, int value) => values[key] = value;
            public void Save() { }
        }
    }
}
