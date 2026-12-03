using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Rules;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 029: mở khóa, lượt, mua bằng xu, đóng băng giờ, xe cẩu và giải hộ.
    public sealed class Booster029Tests
    {
        private const int MaxStates = 20000;

        private GameConfig config;
        private Memory storage;
        private ProgressStore progress;
        private BoosterInventory inventory;

        [SetUp]
        public void SetUp()
        {
            config = ScriptableObject.CreateInstance<GameConfig>();
            storage = new Memory();
            progress = new ProgressStore(storage);
            inventory = new BoosterInventory(progress, config);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(config);

        [Test]
        public void Boosters_UnlockAtTheirLevel_AndGrantOnlyOnce()
        {
            Assert.That(inventory.IsUnlocked(BoosterKind.Undo), Is.True, "Hoàn tác mở từ màn 1");
            Assert.That(inventory.TryUnlock(BoosterKind.Freeze, 4), Is.False);
            Assert.That(inventory.IsUnlocked(BoosterKind.Freeze), Is.False);
            Assert.That(inventory.TryUnlock(BoosterKind.Freeze, 5), Is.True);
            Assert.That(inventory.Count(BoosterKind.Freeze), Is.EqualTo(config.BoosterGrant));
            Assert.That(inventory.TryUnlock(BoosterKind.Freeze, 9), Is.False, "chơi lại không tặng thêm");
            Assert.That(inventory.Count(BoosterKind.Freeze), Is.EqualTo(config.BoosterGrant));
            Assert.That(config.BoosterUnlockLevel(BoosterKind.Crane), Is.EqualTo(7));
            Assert.That(config.BoosterUnlockLevel(BoosterKind.Solve), Is.EqualTo(11));
            var again = new BoosterInventory(new ProgressStore(storage), config);
            Assert.That(again.IsUnlocked(BoosterKind.Freeze), Is.True, "lưu qua lần chạy");
        }

        [Test]
        public void Consume_StopsAtZero_AndBuyingNeedsEnoughCoins()
        {
            inventory.TryUnlock(BoosterKind.Crane, 7);
            for (int i = 0; i < config.BoosterGrant; i++) { Assert.That(inventory.Consume(BoosterKind.Crane), Is.True); }
            Assert.That(inventory.Consume(BoosterKind.Crane), Is.False);
            progress.AddCoins(config.BoosterPrice(BoosterKind.Crane) - 1);
            Assert.That(inventory.TryBuy(BoosterKind.Crane), Is.False);
            Assert.That(progress.Coins, Is.EqualTo(config.BoosterPrice(BoosterKind.Crane) - 1), "không đủ thì giữ nguyên xu");
            progress.AddCoins(1);
            Assert.That(inventory.TryBuy(BoosterKind.Crane), Is.True);
            Assert.That(progress.Coins, Is.Zero);
            Assert.That(inventory.Count(BoosterKind.Crane), Is.EqualTo(1));
            Assert.That(inventory.TryBuy(BoosterKind.Solve), Is.False, "chưa mở khóa thì không mua được");
        }

        [Test]
        public void Freeze_HoldsTheClock_ThenItRunsAgain()
        {
            var timer = new LevelTimer(60, 3, .5f, .2f, 100);
            Assert.That(timer.Freeze(10), Is.True);
            timer.Tick(4);
            Assert.That(timer.Freeze(10), Is.True, "dùng chồng được");
            Assert.That(timer.FreezeRemaining, Is.EqualTo(10).Within(.001f), "không cộng dồn giây");
            timer.Tick(4);
            Assert.That(timer.Remaining, Is.EqualTo(60));
            Assert.That(timer.FreezeRemaining, Is.EqualTo(6).Within(.001f));
            timer.Paused = true;
            timer.Tick(50);
            Assert.That(timer.FreezeRemaining, Is.EqualTo(6).Within(.001f), "tạm dừng thì băng cũng đứng");
            timer.Paused = false;
            timer.Tick(8);
            Assert.That(timer.IsFrozen, Is.False);
            Assert.That(timer.Remaining, Is.EqualTo(58).Within(.001f), "phần dư của bước thời gian trừ vào giờ");
            Assert.That(new LevelTimer(0, 3, .5f, .2f).Freeze(10), Is.False, "màn không tính giờ");
        }

        [Test]
        public void Crane_RemovesOneCar_WithoutCountingAMove_AndCannotBeUndone()
        {
            var session = new GameSession(Board(
                "{\"side\":\"r\",\"i\":0,\"color\":\"blue\"},{\"side\":\"r\",\"i\":2,\"color\":\"pink\"}",
                "{\"axis\":\"h\",\"r\":0,\"c\":0,\"color\":\"blue\",\"len\":2},{\"axis\":\"h\",\"r\":2,\"c\":0,\"color\":\"pink\",\"len\":2}"));
            Assert.That(session.Apply(new SolverMove(SolverMoveKind.MoveCar, 1, 1)).Moved, Is.True);
            int moves = session.State.Moves;
            Assert.That(session.Crane(0), Is.True);
            Assert.That(session.State.CarAt(0).Alive, Is.False);
            Assert.That(session.State.Moves, Is.EqualTo(moves), "cẩu không phải một nước: đèn không đổi");
            Assert.That(session.Undo(), Is.False, "không lùi qua lần cẩu");
            Assert.That(session.IsWin, Is.True);
            Assert.That(session.Crane(0), Is.False, "xe đã rời bãi");
        }

        [Test]
        public void CraneRule_DoesNotChangeTheInputState()
        {
            var level = Board("{\"side\":\"r\",\"i\":0,\"color\":\"blue\"}", "{\"axis\":\"h\",\"r\":0,\"c\":0,\"color\":\"blue\",\"len\":2}");
            var state = GameState.Initial(level);
            var result = CraneRule.Remove(level, state, 0);
            Assert.That(result.Moved, Is.True);
            Assert.That(state.CarAt(0).Alive, Is.True);
            Assert.That(result.State.CarAt(0).Alive, Is.False);
        }

        // Xe xanh dương không có cổng nên chỉ xe cẩu mới đưa đi được: cẩu xe kia thì bãi kẹt.
        [Test]
        public void CraneCheck_RefusesWhenTheLotWouldBeStuck()
        {
            var session = new GameSession(Board("{\"side\":\"r\",\"i\":2,\"color\":\"pink\"}",
                "{\"axis\":\"h\",\"r\":0,\"c\":0,\"color\":\"blue\",\"len\":2},{\"axis\":\"h\",\"r\":2,\"c\":0,\"color\":\"pink\",\"len\":2}"));
            var bad = new CraneCheck(session, 1, MaxStates);
            Finish(bad);
            Assert.That(bad.Status, Is.EqualTo(BoosterSearchStatus.Refused));
            Assert.That(bad.WouldStick, Is.True);
            var good = new CraneCheck(session, 0, MaxStates);
            Finish(good);
            Assert.That(good.Status, Is.EqualTo(BoosterSearchStatus.Ready));
            Assert.That(session.State.CarAt(0).Alive, Is.True, "kiểm không đụng bãi thật");
        }

        // 036: quét một lần cho cả bãi; xe xanh dương (không có cổng) chỉ cẩu mới đưa đi được nên cẩu xe hồng làm kẹt.
        [Test]
        public void CraneScan_MarksOnlyTheCarsThatKeepTheLotSolvable()
        {
            var session = new GameSession(Board("{\"side\":\"r\",\"i\":2,\"color\":\"pink\"}",
                "{\"axis\":\"h\",\"r\":0,\"c\":0,\"color\":\"blue\",\"len\":2},{\"axis\":\"h\",\"r\":2,\"c\":0,\"color\":\"pink\",\"len\":2}"));
            var scan = new CraneScan(session, MaxStates);
            Assert.That(scan.IsDone, Is.False, "chưa chia frame nào thì chưa xong");
            while (!scan.IsDone) { scan.Poll(SearchBudget.Start(50)); }
            Assert.That(scan.CarCount, Is.EqualTo(2));
            Assert.That(scan.IsSafe(0), Is.True, "cẩu xe xanh: xe hồng vẫn ra được");
            Assert.That(scan.IsSafe(1), Is.False, "cẩu xe hồng: xe xanh không có cổng, bãi kẹt");
            Assert.That(scan.IsSafe(-1), Is.False);
            Assert.That(scan.IsSafe(2), Is.False);
            Assert.That(session.State.CarAt(1).Alive, Is.True, "quét không đụng bãi thật");
        }

        // 036: xem trước Hoàn tác lấy trạng thái trước nước gần nhất mà không lùi thật.
        [Test]
        public void TryPeekUndo_ShowsThePreviousState_WithoutUndoing()
        {
            var session = new GameSession(Board("{\"side\":\"r\",\"i\":0,\"color\":\"blue\"}",
                "{\"axis\":\"h\",\"r\":0,\"c\":0,\"color\":\"blue\",\"len\":2}"));
            Assert.That(session.TryPeekUndo(out _), Is.False, "chưa đi nước nào thì không có gì để xem");
            Assert.That(session.Apply(new SolverMove(SolverMoveKind.MoveCar, 0, 1)).Moved, Is.True);
            Assert.That(session.TryPeekUndo(out var previous), Is.True);
            Assert.That(previous.CarAt(0).Alive, Is.True, "trước nước đi, xe còn trong bãi");
            Assert.That(session.State.CarAt(0).Alive, Is.False, "xem trước không lùi: xe vẫn đã ra");
            Assert.That(session.UndoCount, Is.EqualTo(1));
            Assert.That(session.Undo(), Is.True);
            Assert.That(session.State.CarAt(0).Alive, Is.True);
        }

        [Test]
        public void CraneScan_SkipsCarsAlreadyOutOfTheLot()
        {
            var session = new GameSession(Board("{\"side\":\"r\",\"i\":0,\"color\":\"blue\"},{\"side\":\"r\",\"i\":2,\"color\":\"pink\"}",
                "{\"axis\":\"h\",\"r\":0,\"c\":0,\"color\":\"blue\",\"len\":2},{\"axis\":\"h\",\"r\":2,\"c\":0,\"color\":\"pink\",\"len\":2}"));
            Assert.That(session.Apply(new SolverMove(SolverMoveKind.MoveCar, 1, 1)).Moved, Is.True);
            var scan = new CraneScan(session, MaxStates);
            while (!scan.IsDone) { scan.Poll(SearchBudget.Start(50)); }
            Assert.That(scan.IsSafe(1), Is.False, "xe đã ra khỏi bãi");
            Assert.That(scan.IsSafe(0), Is.True);
        }

        [Test]
        public void SolvePlan_GivesTheFirstCorrectMoves()
        {
            var session = new GameSession(Board(
                "{\"side\":\"r\",\"i\":0,\"color\":\"blue\"},{\"side\":\"r\",\"i\":1,\"color\":\"green\"},{\"side\":\"r\",\"i\":2,\"color\":\"pink\"},{\"side\":\"r\",\"i\":3,\"color\":\"yellow\"}",
                "{\"axis\":\"h\",\"r\":0,\"c\":0,\"color\":\"blue\",\"len\":2},{\"axis\":\"h\",\"r\":1,\"c\":0,\"color\":\"green\",\"len\":2},"
                + "{\"axis\":\"h\",\"r\":2,\"c\":0,\"color\":\"pink\",\"len\":2},{\"axis\":\"h\",\"r\":3,\"c\":0,\"color\":\"yellow\",\"len\":2}"));
            var plan = new SolvePlan(session, 3, MaxStates);
            while (plan.Poll(SearchBudget.Start(50)) == BoosterSearchStatus.Searching) { }
            Assert.That(plan.Status, Is.EqualTo(BoosterSearchStatus.Ready));
            Assert.That(plan.Moves.Count, Is.EqualTo(3));
            foreach (var move in plan.Moves) { Assert.That(session.Apply(move).Exited, Is.True); }
        }

        [Test]
        public void SolvePlan_RefusesAStuckLot()
        {
            var session = new GameSession(Board("{\"side\":\"r\",\"i\":2,\"color\":\"pink\"}", "{\"axis\":\"h\",\"r\":0,\"c\":0,\"color\":\"blue\",\"len\":2}"));
            var plan = new SolvePlan(session, 3, MaxStates);
            while (plan.Poll(SearchBudget.Start(50)) == BoosterSearchStatus.Searching) { }
            Assert.That(plan.Status, Is.EqualTo(BoosterSearchStatus.Refused));
        }

        [Test]
        public void Difficulty_IsReadFromTheLevel_AndPaysMore()
        {
            const string rest = ",\"cols\":4,\"rows\":4,\"cars\":[{\"axis\":\"h\",\"r\":0,\"c\":0,\"color\":\"blue\",\"len\":2}]}";
            Assert.That(LevelJsonLoader.LoadInfo("{\"name\":\"a\"" + rest).Difficulty, Is.EqualTo(LevelDifficulty.Normal));
            Assert.That(LevelJsonLoader.LoadInfo("{\"difficulty\":\"hard\"" + rest).Difficulty, Is.EqualTo(LevelDifficulty.Hard));
            Assert.That(LevelJsonLoader.LoadInfo("{\"difficulty\":\"super\"" + rest).Difficulty, Is.EqualTo(LevelDifficulty.Super));
            Assert.Throws<System.ArgumentException>(() => LevelJsonLoader.LoadInfo("{\"difficulty\":\"khó\"" + rest));
            Assert.That(config.CoinsFor(LevelDifficulty.Hard), Is.GreaterThan(config.CoinsFor(LevelDifficulty.Normal)));
            Assert.That(config.CoinsFor(LevelDifficulty.Super), Is.GreaterThan(config.CoinsFor(LevelDifficulty.Hard)));
        }

        // Trang chủ chỉ có một nút vào màn: số màn, độ khó và huy hiệu nằm trên chính nút đó,
        // và nút trượt cùng trang chủ.
        [Test]
        public void Scene_HomeHasOneLevelButton()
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
                MenuPager pager = null;
                DifficultyView view = null;
                foreach (var root in scene.GetRootGameObjects())
                {
                    if (pager == null) { pager = root.GetComponentInChildren<MenuPager>(true); }
                    if (view == null) { view = root.GetComponentInChildren<DifficultyView>(true); }
                }

                Assert.That(pager, Is.Not.Null);
                Assert.That(view, Is.Not.Null);
                Assert.That(pager.transform.Find("029 Tray"), Is.Null, "không còn khay số màn tách khỏi nút");
                var play = pager.transform.Find("016 PlayButton");
                Assert.That(play, Is.Not.Null);
                var data = new UnityEditor.SerializedObject(view);
                Assert.That(data.FindProperty("homeButton").objectReferenceValue, Is.EqualTo((Object)play.GetComponent<UnityEngine.UI.Image>()), "thiếu trong scene hoặc asset");
                foreach (var field in new[] { "homeLevel", "homeName", "homeBadge" })
                {
                    var part = data.FindProperty(field).objectReferenceValue as Component;
                    Assert.That(part, Is.Not.Null, field);
                    Assert.That(part.transform.parent, Is.EqualTo(play), field);
                }

                var items = new UnityEditor.SerializedObject(pager).FindProperty("pages").GetArrayElementAtIndex(MenuPager.Home).FindPropertyRelative("items");
                bool listed = false;
                for (int i = 0; i < items.arraySize; i++)
                {
                    var item = items.GetArrayElementAtIndex(i).objectReferenceValue;
                    Assert.That(item, Is.Not.Null, "trang chủ không giữ tham chiếu rỗng");
                    listed |= item == (Object)play;
                }

                Assert.That(listed, Is.True);
                // Ba độ khó là ba hình khác nhau; huy hiệu có cho Khó và Siêu khó.
                var sprites = data.FindProperty("homeSprites");
                Assert.That(sprites.arraySize, Is.EqualTo(3));
                var shapes = new HashSet<Object>();
                for (int i = 0; i < sprites.arraySize; i++) { shapes.Add(sprites.GetArrayElementAtIndex(i).objectReferenceValue); }
                Assert.That(shapes, Has.Count.EqualTo(3));
                Assert.That(shapes, Has.None.Null);
                Assert.That(shapes, Does.Contain((Object)play.GetComponent<UnityEngine.UI.Image>().sprite));
            }
            finally
            {
                if (opened) { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true); }
            }
        }

        // Bộ hình booster đã duyệt: mỗi ô một icon riêng, ô khóa khác ô mở, dấu + vẽ sẵn trong hình,
        // bàn tay hướng dẫn cùng bộ.
        [Test]
        public void Scene_BoosterSlotsUseTheApprovedArt()
        {
            const string art = "Assets/_Project/Art/UI/Booster/";
            const string path = "Assets/_Project/Scenes/Play.unity";
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
            bool opened = !scene.isLoaded;
            if (opened)
            {
                scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path, UnityEditor.SceneManagement.OpenSceneMode.Additive);
            }

            try
            {
                BoosterHud hud = null;
                foreach (var root in scene.GetRootGameObjects())
                {
                    if (hud == null) { hud = root.GetComponentInChildren<BoosterHud>(true); }
                }

                Assert.That(hud, Is.Not.Null);
                var slots = hud.GetComponentsInChildren<BoosterSlot>(true);
                Assert.That(slots, Has.Length.EqualTo(3));
                foreach (var slot in slots)
                {
                    var data = new UnityEditor.SerializedObject(slot);
                    var open = (Sprite)data.FindProperty("openBody").objectReferenceValue;
                    var locked = (Sprite)data.FindProperty("lockedBody").objectReferenceValue;
                    Assert.That(UnityEditor.AssetDatabase.GetAssetPath(open), Is.EqualTo(art + "slot_on.png"), "thiếu trong scene hoặc asset");
                    Assert.That(UnityEditor.AssetDatabase.GetAssetPath(locked), Is.EqualTo(art + "slot_locked.png"));
                    var icon = slot.transform.Find("013 ButtonVisual/013 Icon").GetComponent<UnityEngine.UI.Image>();
                    Assert.That(icon.sprite.name, Is.EqualTo("ic_boost_" + slot.Kind.ToString().ToLowerInvariant()));
                    var plus = slot.transform.Find("013 ButtonVisual/029 Plus");
                    Assert.That(plus.GetComponent<UnityEngine.UI.Image>().sprite.name, Is.EqualTo("badge_plus"));
                    Assert.That(plus.childCount, Is.Zero, "không còn chữ + tạm chồng lên hình");
                }

                var undo = hud.transform.Find("UndoButton/013 ButtonVisual/013 Icon").GetComponent<UnityEngine.UI.Image>();
                Assert.That(undo.sprite.name, Is.EqualTo("ic_boost_undo"));
                var theme = UnityEditor.AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
                Assert.That(UnityEditor.AssetDatabase.GetAssetPath(theme.TutorialDragHand), Is.EqualTo(art + "hand.png"));
                Assert.That(theme.TutorialTapFrames, Has.All.SameAs(theme.TutorialDragHand));
            }
            finally
            {
                if (opened) { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true); }
            }
        }

        private static void Finish(CraneCheck check)
        {
            while (check.Poll(SearchBudget.Start(50)) == BoosterSearchStatus.Searching) { }
        }

        private static LevelDef Board(string gates, string cars) =>
            LevelJsonLoader.Load("{\"cols\":4,\"rows\":4,\"gates\":[" + gates + "],\"cars\":[" + cars + "]}", "029");

        private sealed class Memory : IProgressStorage
        {
            private readonly Dictionary<string, int> values = new Dictionary<string, int>();
            public int GetInt(string key, int fallback) => values.TryGetValue(key, out int value) ? value : fallback;
            public void SetInt(string key, int value) => values[key] = value;
            public void Save() { }
        }
    }
}
