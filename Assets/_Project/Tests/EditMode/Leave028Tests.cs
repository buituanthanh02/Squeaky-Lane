using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;
using Object = UnityEngine.Object;

namespace SqueakyLane.Tests.EditMode
{
    // 028: nút Trang chủ trên mọi hộp trong màn; bỏ dở màn thì hỏi lại vì mất 1 tim; lượt thua không đóng dấu kỷ lục.
    public sealed class Leave028Tests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";

        [TestCase(NavigationAction.Restart)]
        [TestCase(NavigationAction.LevelSelect)]
        [TestCase(NavigationAction.Home)]
        public void LeavingFromPause_AsksFirst_AndStayingKeepsTheAttempt(NavigationAction action)
        {
            var nav = Playing(true);
            nav.Handle(NavigationAction.Pause);
            var ask = nav.Handle(action);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.ConfirmLeave));
            Assert.That(nav.PendingLeave, Is.EqualTo(action));
            Assert.That(nav.Frozen, Is.True, "bãi vẫn đứng hình");
            Assert.That(ask.Select(c => c.Kind), Is.EqualTo(new[] { NavigationCommandKind.ShowScreen }), "hỏi thì chưa đụng bãi");
            Assert.That(nav.Handle(action), Is.Empty, "đang hỏi thì không bấm chồng");

            nav.Handle(NavigationAction.Resume);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.Paused));
            Assert.That(nav.LevelIndex, Is.EqualTo(1));
            nav.Handle(action);
            nav.Handle(NavigationAction.Back);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.Paused), "nút Back cũng là ở lại");
        }

        [Test]
        public void Confirming_DoesTheThingThatWasAsked()
        {
            var nav = Asked(NavigationAction.Restart);
            var commands = nav.Handle(NavigationAction.ConfirmLeave);
            Assert.That(commands.Select(c => c.Kind), Does.Contain(NavigationCommandKind.RestartLevel));
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.Playing));

            nav = Asked(NavigationAction.Home);
            commands = nav.Handle(NavigationAction.ConfirmLeave);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.LevelSelect));
            Assert.That(commands.Select(c => c.Kind), Does.Contain(NavigationCommandKind.EndLevel));
            Assert.That(commands[commands.Count - 1].Kind, Is.EqualTo(NavigationCommandKind.ShowHome), "mở main menu sau khi hiện màn chọn");

            nav = Asked(NavigationAction.LevelSelect);
            commands = nav.Handle(NavigationAction.ConfirmLeave);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.LevelSelect));
            Assert.That(commands.Select(c => c.Kind), Has.None.EqualTo(NavigationCommandKind.ShowHome));
            Assert.That(nav.Handle(NavigationAction.ConfirmLeave), Is.Empty);
        }

        [Test]
        public void StuckDialog_HomeAsksAndStayingReturnsToTheStuckDialog()
        {
            var nav = Playing(true);
            nav.SetStuck(true);
            nav.Handle(NavigationAction.Stuck);
            nav.Handle(NavigationAction.Home);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.ConfirmLeave));
            Assert.That(nav.Frozen, Is.False);
            nav.Handle(NavigationAction.Resume);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.Stuck));
        }

        [Test]
        public void NothingToLose_LeavesAtOnce()
        {
            // Bãi tập: rời không hỏi.
            var nav = Playing(false);
            nav.Handle(NavigationAction.Pause);
            nav.Handle(NavigationAction.Home);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.LevelSelect));

            // Lượt đã kết thúc (Thắng, Thất bại, Hết giờ): đi thẳng.
            foreach (var end in new[] { NavigationAction.Won, NavigationAction.Lost })
            {
                nav = Playing(true);
                nav.Handle(end);
                var commands = nav.Handle(NavigationAction.Home);
                Assert.That(nav.Screen, Is.EqualTo(ScreenState.LevelSelect), end.ToString());
                Assert.That(commands[commands.Count - 1].Kind, Is.EqualTo(NavigationCommandKind.ShowHome));
            }

            nav = Playing(true);
            nav.SetStuck(true);
            nav.Handle(NavigationAction.OutOfUndos);
            nav.Handle(NavigationAction.Restart);
            Assert.That(nav.Screen, Is.EqualTo(ScreenState.Playing), "Chơi lại ở hộp Thất bại không hỏi");
        }

        [Test]
        public void ConfirmDialog_NamesTheActionAndHomeOpensTheMainMenu()
        {
            var root = new GameObject("nav", typeof(RectTransform));
            try
            {
                var view = root.AddComponent<NavigationView>();
                CanvasGroup Make(string field)
                {
                    var item = new GameObject(field, typeof(RectTransform), typeof(CanvasGroup));
                    item.transform.SetParent(root.transform, false);
                    var group = item.GetComponent<CanvasGroup>();
                    group.alpha = 0;
                    typeof(NavigationView).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(view, group);
                    return group;
                }

                foreach (var field in new[] { "levelSelect", "playing", "won", "lost", "mainMenu" }) { Make(field); }
                var paused = Make("paused");
                var confirm = Make("confirmDialog");
                view.ShowScreen(ScreenState.ConfirmLeave);
                Assert.That(confirm.alpha, Is.EqualTo(1));
                Assert.That(confirm.blocksRaycasts, Is.True);
                Assert.That(paused.alpha, Is.Zero);
                view.ShowScreen(ScreenState.LevelSelect);
                Assert.That(confirm.alpha, Is.Zero);
                Assert.That(view.MainMenuOpen, Is.False, "Chọn màn không mở main menu");
                view.ShowHome();
                Assert.That(view.MainMenuOpen, Is.True);
                Assert.That(NavigationView.LeaveText(NavigationAction.Restart), Is.EqualTo("Chơi lại"));
                Assert.That(NavigationView.LeaveText(NavigationAction.Home), Is.EqualTo("Về trang chủ"));
                Assert.That(NavigationView.LeaveText(NavigationAction.LevelSelect), Is.EqualTo("Chọn màn"));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void Scene_EveryInLevelDialogHasAWiredHomeButton()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
            bool opened = !scene.isLoaded;
            if (opened) { scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive); }
            try
            {
                NavigationView nav = null;
                foreach (var item in scene.GetRootGameObjects()) { nav = nav != null ? nav : item.GetComponentInChildren<NavigationView>(true); }
                var data = new SerializedObject(nav);
                var list = data.FindProperty("dialogHomeButtons");
                var homes = Enumerable.Range(0, list.arraySize).Select(i => (Button)list.GetArrayElementAtIndex(i).objectReferenceValue).ToList();
                foreach (var field in new[] { "paused", "won", "stuckDialog", "failedDialog" })
                {
                    var dialog = (CanvasGroup)data.FindProperty(field).objectReferenceValue;
                    var home = homes.SingleOrDefault(b => b != null && b.transform.IsChildOf(dialog.transform));
                    Assert.That(home, Is.Not.Null, field + ": chạy menu 028 UI/Build Home Buttons");
                    Assert.That(home.gameObject.activeSelf, Is.True, field);
                    var body = home.transform.Find("013 ButtonVisual/013 Body");
                    Assert.That(body.GetComponent<Image>().sprite.name, Is.EqualTo("btn_blue"), field);
                }

                var confirm = (CanvasGroup)data.FindProperty("confirmDialog").objectReferenceValue;
                Assert.That(confirm, Is.Not.Null);
                Assert.That(confirm.alpha, Is.Zero, "hộp ẩn sẵn");
                Assert.That(confirm.GetComponentInChildren<ComboSummary>(true), Is.Null);
                var accept = (Button)data.FindProperty("confirmAcceptButton").objectReferenceValue;
                Assert.That(accept.transform.IsChildOf(confirm.transform), Is.True);
                var stays = data.FindProperty("confirmStayButtons");
                Assert.That(stays.arraySize, Is.EqualTo(2));
                for (int i = 0; i < stays.arraySize; i++)
                {
                    var button = (Button)stays.GetArrayElementAtIndex(i).objectReferenceValue;
                    Assert.That(button.transform.IsChildOf(confirm.transform), Is.True);
                    Assert.That(button, Is.Not.SameAs(accept));
                }

                Assert.That(data.FindProperty("confirmAcceptLabel").objectReferenceValue, Is.Not.Null);
            }
            finally
            {
                if (opened) { EditorSceneManager.CloseScene(scene, true); }
            }
        }

        [Test]
        public void WashRoof_TricklesUntilACarIsInside_ThenRains()
        {
            var feel = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
            var catalog = AssetDatabase.LoadAssetAtPath<MechanicCatalog>("Assets/_Project/Config/MechanicCatalog.asset");
            var station = Object.Instantiate(catalog.Prefab(MechanicKind.WashStation, 0));
            try
            {
                var view = station.GetComponent<WashStationView>();
                var bubbles = station.transform.Find("Idle Bubbles").GetComponent<ParticleSystem>();
                float full = bubbles.main.startSize.constantMax;
                view.Configure(feel);
                Assert.That(bubbles.emission.rateOverTime.constant, Is.EqualTo(feel.WashIdleBubbleRate).Within(.001f));
                Assert.That(bubbles.main.startSize.constantMax, Is.EqualTo(full * feel.WashIdleBubbleSize).Within(.001f));
                Assert.That(feel.WashRainBubbleRate, Is.GreaterThan(feel.WashIdleBubbleRate * 5), "lúc rửa phải khác hẳn lúc trống");

                view.Begin(.5f, 360);
                Assert.That(view.IsRaining, Is.True);
                Assert.That(bubbles.emission.rateOverTime.constant, Is.EqualTo(feel.WashRainBubbleRate).Within(.001f));
                view.Advance(.5f + feel.WashRainTailSeconds + .05f);
                Assert.That(view.IsRaining, Is.False);
                Assert.That(bubbles.emission.rateOverTime.constant, Is.EqualTo(feel.WashIdleBubbleRate).Within(.001f));

                view.Begin(.5f, 360);
                view.Cancel();
                Assert.That(view.IsRaining, Is.False, "Hoàn tác thì tắt mưa ngay");
            }
            finally
            {
                Object.DestroyImmediate(station);
            }
        }

        [Test]
        public void Shadows_FollowEveryCarModelAndNeverCountAsCarShape()
        {
            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
            Assert.That(theme.PlanarShadowMaterial, Is.Not.Null, "chạy menu 028 Art/Setup Shadows");
            var cars = AssetDatabase.LoadAssetAtPath<CarCatalog>("Assets/_Project/Config/CarCatalog.asset");
            var palette = AssetDatabase.LoadAssetAtPath<VisualPalette>("Assets/_Project/Config/VisualPalette.asset");
            var car = Object.Instantiate(cars.Prefab(SqueakyLane.Core.Model.TileColor.Pink, false));
            try
            {
                var view = car.GetComponent<CarView>();
                view.Initialize(0, 2, palette, cars, false, SqueakyLane.Core.Model.TileColor.Pink, null);
                view.ConfigureShadow(theme);
                view.Show(Vector3.zero, 0, SqueakyLane.Core.Model.TileColor.Pink, 0, true);
                int first = Count(car, PlanarShadow.ChildName);
                Assert.That(first, Is.GreaterThan(0));
                view.Show(Vector3.zero, 0, SqueakyLane.Core.Model.TileColor.Pink, 0, true);
                Assert.That(Count(car, PlanarShadow.ChildName), Is.EqualTo(first), "không tạo trùng");
                Assert.That(view.TryGetVisualBounds(out var bounds), Is.True);
                foreach (var item in car.GetComponentsInChildren<MeshRenderer>())
                {
                    if (item.name == PlanarShadow.ChildName) { Assert.That(item.sharedMaterial, Is.SameAs(theme.PlanarShadowMaterial)); }
                }
            }
            finally
            {
                Object.DestroyImmediate(car);
            }
        }

        [Test]
        public void Loading_IsInTheSceneHiddenAndItsBarFollowsProgress()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
            bool opened = !scene.isLoaded;
            if (opened) { scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive); }
            try
            {
                NavigationView nav = null;
                foreach (var item in scene.GetRootGameObjects()) { nav = nav != null ? nav : item.GetComponentInChildren<NavigationView>(true); }
                var loading = nav.Loading;
                Assert.That(loading, Is.Not.Null, "chạy menu 028 UI/Build Loading");
                Assert.That(loading.Visible, Is.False, "ẩn sẵn");
                Assert.That(loading.transform.GetSiblingIndex(), Is.EqualTo(loading.transform.parent.childCount - 1), "nằm trên mọi lớp");
                var copy = Object.Instantiate(loading.gameObject);
                try
                {
                    var view = copy.GetComponent<LoadingView>();
                    var fill = (RectTransform)new SerializedObject(view).FindProperty("fill").objectReferenceValue;
                    view.Show();
                    Assert.That(view.Visible, Is.True);
                    float empty = fill.anchorMax.x;
                    view.SetProgress(.5f);
                    Assert.That(fill.anchorMax.x, Is.GreaterThan(empty));
                    view.SetProgress(1);
                    Assert.That(fill.anchorMax.x, Is.EqualTo(1).Within(.001f));
                    view.Hide();
                    Assert.That(view.Visible, Is.False);
                    Assert.That(copy.GetComponent<CanvasGroup>().blocksRaycasts, Is.False);
                }
                finally
                {
                    Object.DestroyImmediate(copy);
                }
            }
            finally
            {
                if (opened) { EditorSceneManager.CloseScene(scene, true); }
            }
        }

        [Test]
        public void MenuPager_TurnsOnePageByDistanceOrFlick()
        {
            Assert.That(MenuPager.Settle(1, 1.05f, 0, .2f, .9f), Is.EqualTo(1), "kéo ngắn thì quay lại");
            Assert.That(MenuPager.Settle(1, 1.3f, 0, .2f, .9f), Is.EqualTo(2));
            Assert.That(MenuPager.Settle(1, .7f, 0, .2f, .9f), Is.EqualTo(0));
            Assert.That(MenuPager.Settle(1, 1.02f, 2f, .2f, .9f), Is.EqualTo(2), "vuốt nhanh sang trang dù kéo ngắn");
            Assert.That(MenuPager.Settle(1, 1.6f, -2f, .2f, .9f), Is.EqualTo(0), "cú vuốt cuối quyết định hướng");
            Assert.That(MenuPager.Settle(2, 2.1f, 3f, .2f, .9f), Is.EqualTo(2), "hết trang");
            Assert.That(MenuPager.Settle(0, -.1f, -3f, .2f, .9f), Is.EqualTo(0));
        }

        [Test]
        public void MenuPager_SlidesEveryPageAndMovesTheSelectedTab()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
            bool opened = !scene.isLoaded;
            if (opened) { scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive); }
            GameObject copy = null;
            try
            {
                NavigationView nav = null;
                foreach (var item in scene.GetRootGameObjects()) { nav = nav != null ? nav : item.GetComponentInChildren<NavigationView>(true); }
                Assert.That(nav.Pager, Is.Not.Null, "chạy menu 028 UI/Build Menu Pages");
                // Chạy trên bản sao cả Canvas để không xê dịch scene thật.
                copy = Object.Instantiate(nav.transform.root.gameObject);
                var pager = copy.GetComponentInChildren<MenuPager>(true);
                var data = new SerializedObject(pager);
                RectTransform Item(int page) => (RectTransform)data.FindProperty("pages").GetArrayElementAtIndex(page).FindPropertyRelative("items").GetArrayElementAtIndex(0).objectReferenceValue;
                RectTransform Tab(int page) => (RectTransform)data.FindProperty("tabs").GetArrayElementAtIndex(page).objectReferenceValue;
                float home = Item(MenuPager.Home).anchoredPosition.x;
                // 030-h: ô đang chọn là một hộp trượt tới đúng tab.
                var box = (RectTransform)Tab(MenuPager.Home).parent.Find("030 TabBox");
                Assert.That(box, Is.Not.Null, "chạy menu 030 UI/Apply Menu Bars");

                pager.Go(MenuPager.Settings, true);
                Assert.That(Item(MenuPager.Home).anchoredPosition.x, Is.LessThan(home - 500), "trang chủ trượt sang trái");
                Assert.That(Item(MenuPager.Settings).anchoredPosition.x, Is.EqualTo(0).Within(.01f));
                Assert.That(box.anchoredPosition.x, Is.EqualTo(Tab(MenuPager.Settings).anchoredPosition.x).Within(.5f));

                pager.Go(MenuPager.Home);
                for (int i = 0; i < 100; i++) { pager.Advance(.03f); }
                Assert.That(Item(MenuPager.Home).anchoredPosition.x, Is.EqualTo(home).Within(.5f), "về đúng chỗ đặt trong Scene");

                pager.BeginDrag();
                pager.Drag(600);
                pager.EndDrag(0);
                Assert.That(pager.Current, Is.EqualTo(MenuPager.Levels), "kéo sang phải thì tới Chọn màn");
            }
            finally
            {
                if (copy != null) { Object.DestroyImmediate(copy); }
                if (opened) { EditorSceneManager.CloseScene(scene, true); }
            }
        }

        [Test]
        public void DevStats_ReportsAverageAndTheSlowestOnePercent()
        {
            var frames = new float[200];
            for (int i = 0; i < frames.Length; i++) { frames[i] = .01f; }
            frames[17] = .1f;
            frames[93] = .1f;
            DevStats.Summarize(frames, frames.Length, out float average, out float low);
            Assert.That(average, Is.EqualTo(200 / (198 * .01f + .2f)).Within(.01f));
            Assert.That(low, Is.EqualTo(10).Within(.01f), "1% chậm nhất là hai khung 100 ms");
            DevStats.Summarize(frames, 0, out average, out low);
            Assert.That(average + low, Is.Zero);
        }

        [Test]
        public void AutoZoom_StartsAtTheBoardEdgeAndEasesBackAsCarsLeave()
        {
            Assert.That(CameraZoom.AutoZoom(1.3f, 13, 13, .35f), Is.EqualTo(1.3f).Within(.001f));
            float half = CameraZoom.AutoZoom(1.3f, 9, 13, .35f);
            Assert.That(half, Is.InRange(1.01f, 1.29f));
            Assert.That(CameraZoom.AutoZoom(1.3f, 4, 13, .35f), Is.EqualTo(1), "xe thưa thì về khung thường");
            Assert.That(CameraZoom.AutoZoom(1.3f, 0, 13, .35f), Is.EqualTo(1));
            Assert.That(CameraZoom.AutoZoom(.8f, 13, 13, .35f), Is.EqualTo(1), "không bao giờ thu nhỏ hơn khung thường");
        }

        [Test]
        public void Pinch_ZoomsAroundTheFingersStaysInsideTheBoardAndHandsBackToAuto()
        {
            var item = new GameObject("camera", typeof(Camera));
            try
            {
                var camera = item.GetComponent<Camera>();
                camera.orthographic = true;
                camera.aspect = .5f;
                camera.transform.rotation = Quaternion.Euler(58, 0, 0);
                var zoom = new CameraZoom();
                var screen = new Vector2(1000, 2000);
                zoom.Bind(camera, Vector3.zero, 10, Vector2.zero, new Vector2(1, .7f), new Vector2(5, 7));
                zoom.Reset(1.2f);
                Assert.That(camera.orthographicSize, Is.EqualTo(10 / 1.2f).Within(.001f));

                var finger = new Vector2(700, 1300);
                Vector3 Under() => camera.transform.position + camera.transform.right * ((finger.x - 500) * 2 * camera.orthographicSize / 2000)
                    + camera.transform.up * ((finger.y - 1000) * 2 * camera.orthographicSize / 2000);
                var before = Under();
                zoom.Pinch(1.5f, finger, Vector2.zero, screen, 2.2f);
                Assert.That(zoom.Manual, Is.True);
                Assert.That(zoom.Zoom, Is.EqualTo(1.8f).Within(.001f));
                Assert.That(Vector3.Distance(Under(), before), Is.LessThan(.05f), "điểm dưới tay đứng yên");

                zoom.Pinch(10, finger, new Vector2(-5000, 0), screen, 2.2f);
                Assert.That(zoom.Zoom, Is.EqualTo(2.2f).Within(.001f));
                float visible = camera.orthographicSize * .5f;
                Assert.That(zoom.Pan.x, Is.LessThanOrEqualTo(5 - visible + .001f), "không dời quá mép bãi");

                zoom.Follow(1);
                zoom.Advance(1, .1f);
                Assert.That(zoom.Zoom, Is.EqualTo(2.2f).Within(.001f), "đang chụm tay thì chế độ tự động không chen vào");
                zoom.Pinch(.01f, finger, Vector2.zero, screen, 2.2f);
                zoom.EndPinch();
                Assert.That(zoom.Manual, Is.False);
                Assert.That(zoom.Pan, Is.EqualTo(Vector2.zero));
            }
            finally
            {
                Object.DestroyImmediate(item);
            }
        }

        [Test]
        public void BeachScenery_BuildsForEveryBoardSizeWithinTheSameBudget()
        {
            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
            foreach (var id in new[] { 1, 5, 19 })
            {
                var file = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Resources/Levels/level_" + id.ToString("00") + ".json");
                var level = LevelJsonLoader.Load(file.text, file.name, out _);
                var town = CityBuilder.Build(level, theme.StreetInner, theme.StreetWidth, SceneStyle.Town);
                var beach = CityBuilder.Build(level, theme.StreetInner, theme.StreetWidth, SceneStyle.Beach);
                try
                {
                    int Triangles(CityMeshes meshes) => (int)(new[] { meshes.Ground, meshes.Near, meshes.North, meshes.South, meshes.West, meshes.East }
                        .Sum(mesh => (long)mesh.GetIndexCount(0)) / 3);
                    TestContext.WriteLine(id + ": phố " + Triangles(town) + ", biển " + Triangles(beach));
                    Assert.That(beach.Near.vertexCount, Is.GreaterThan(500), "có vật sát bãi, màn " + id);
                    Assert.That(Triangles(beach), Is.LessThan(Triangles(town) * 1.15f), "không nặng hơn khu phố, màn " + id);
                }
                finally
                {
                    foreach (var meshes in new[] { town, beach })
                    {
                        foreach (var mesh in new[] { meshes.Ground, meshes.Near, meshes.North, meshes.South, meshes.West, meshes.East }) { Object.DestroyImmediate(mesh); }
                    }
                }
            }
        }

        private static int Count(GameObject root, string name)
        {
            return root.GetComponentsInChildren<Transform>(true).Count(item => item.name == name);
        }

        private static Navigator Playing(bool costs)
        {
            var nav = new Navigator(3) { LeaveCostsLife = costs };
            nav.Handle(NavigationAction.SelectLevel, 1);
            return nav;
        }

        private static Navigator Asked(NavigationAction action)
        {
            var nav = Playing(true);
            nav.Handle(NavigationAction.Pause);
            nav.Handle(action);
            return nav;
        }
    }
}
