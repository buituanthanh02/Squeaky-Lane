using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 023: xu thưởng được cộng dồn; xu bay đếm đúng tổng; rời bảng Thắng thì về main menu.
    public sealed class Reward023Tests
    {
        private GameObject root;
        private UiTheme theme;
        private Texture2D texture;
        private Sprite sprite;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("reward test", typeof(RectTransform));
            theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
            texture = new Texture2D(4, 4);
            sprite = Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(.5f, .5f));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(sprite);
            Object.DestroyImmediate(texture);
        }

        [Test]
        public void Coins_Accumulate_AndStartAtZero()
        {
            var memory = new Memory();
            var progress = new ProgressStore(memory);
            Assert.That(progress.Coins, Is.Zero);
            progress.AddCoins(20);
            progress.AddCoins(20);
            Assert.That(new ProgressStore(memory).Coins, Is.EqualTo(40));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => progress.AddCoins(-1));
        }

        [Test]
        public void FlyingCoins_CountUpToTheNewTotal()
        {
            var view = MakeReward();
            view.SetTotal(100);
            view.SetWin(3, 20);
            int arrived = 0;
            view.CoinArrived += () => arrived++;
            view.Fly();
            Assert.That(view.Flying, Is.True);
            Assert.That(view.ShownTotal, Is.EqualTo(80), "bắt đầu từ số trước khi thưởng");
            for (int i = 0; i < 300; i++) { view.Advance(.01f); }
            Assert.That(view.Flying, Is.False);
            Assert.That(view.ShownTotal, Is.EqualTo(100));
            Assert.That(arrived, Is.EqualTo(10));
            view.Fly();
            Assert.That(view.Flying, Is.False, "một lần thắng chỉ bay một lần");
        }

        [Test]
        public void LeavingWinDialog_OpensMainMenu_ButLosingDoesNot()
        {
            var nav = root.AddComponent<NavigationView>();
            Set(nav, "reward", MakeReward());
            foreach (var field in new[] { "levelSelect", "playing", "paused", "won", "lost", "mainMenu" })
            {
                var item = new GameObject(field, typeof(RectTransform), typeof(CanvasGroup));
                item.transform.SetParent(root.transform, false);
                var group = item.GetComponent<CanvasGroup>();
                group.alpha = 0;
                Set(nav, field, group);
            }

            nav.ShowScreen(ScreenState.Lost);
            nav.ShowScreen(ScreenState.LevelSelect);
            Assert.That(nav.MainMenuOpen, Is.False);
            nav.ShowScreen(ScreenState.Won);
            nav.ShowScreen(ScreenState.LevelSelect);
            Assert.That(nav.MainMenuOpen, Is.True);
        }

        [Test]
        public void MenuTopBar_HasThreeSlots_UnderTheSettingsPage()
        {
            const string path = "Assets/_Project/Scenes/Play.unity";
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
            // Scene đang mở thì chỉ đọc; chưa mở thì mở kèm rồi đóng lại, không lưu.
            bool opened = !scene.isLoaded;
            if (opened)
            {
                scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path, UnityEditor.SceneManagement.OpenSceneMode.Additive);
            }

            try
            {
                Transform menu = null;
                foreach (var item in scene.GetRootGameObjects())
                {
                    foreach (var child in item.GetComponentsInChildren<Transform>(true))
                    {
                        if (child.name == "016 MainMenu") { menu = child; }
                    }
                }

                Assert.That(menu, Is.Not.Null);
                int settings = menu.Find("016 MenuSettings").GetSiblingIndex();
                foreach (var name in new[] { "023 Avatar", "023 CoinPill", "023 LivesPill" })
                {
                    var slot = menu.Find(name);
                    Assert.That(slot, Is.Not.Null, name + ": chạy menu 023 UI/Build Reward");
                    Assert.That(slot.GetSiblingIndex(), Is.LessThan(settings), name + " không được đè lên trang Cài đặt");
                }
            }
            finally
            {
                if (opened) { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true); }
            }
        }

        [Test]
        public void MenuSettings_IsAFullPageBesideTheHomePage()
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
                var data = new SerializedObject(nav);
                var settings = ((CanvasGroup)data.FindProperty("menuSettings").objectReferenceValue).transform;
                var panel = (RectTransform)settings.Find("016 Panel");
                // 028 (người làm yêu cầu 27/11, thay hộp nhỏ 021): Cài đặt là một trang giãn kín màn, không có X.
                Assert.That(panel.anchorMax.x - panel.anchorMin.x, Is.GreaterThan(.85f), "chạy menu 028 UI/Build Menu Pages");
                Assert.That(panel.anchorMax.y - panel.anchorMin.y, Is.GreaterThan(.55f));
                Assert.That(panel.Find("016 Close").gameObject.activeSelf, Is.False);
                Assert.That(settings.Find("016 Dim").gameObject.activeSelf, Is.False);
                // 029: trang đầy màn có dải đầu trang và hai ô: công tắc ở trên, hướng dẫn ở dưới.
                Assert.That(panel.Find("029 TopBand"), Is.Not.Null, "chạy menu 029 UI/Build Settings Page");
                var toggles = (RectTransform)panel.Find("021 ToggleBox");
                var help = (RectTransform)panel.Find("029 HelpBox");
                var replay = (RectTransform)panel.Find("019 ReplayTutorial");
                Assert.That(help.anchoredPosition.y, Is.LessThan(toggles.anchoredPosition.y - toggles.rect.height), "hai ô không đè nhau");
                Assert.That(replay.anchoredPosition.y, Is.InRange(help.anchoredPosition.y - help.rect.height + replay.rect.height, help.anchoredPosition.y), "nút nằm trong ô hướng dẫn");
                Assert.That(replay.GetSiblingIndex(), Is.GreaterThan(help.GetSiblingIndex()), "nút vẽ trên ô");
                // 029: trang Cài đặt dùng ô xanh đậm. 030 (người làm duyệt 30/11): Tạm dừng là bảng nổi nên theo khung chung
                // của mọi bảng nổi; chạy lại riêng menu 029 Apply Settings Colours sẽ đổi nó về bộ cũ.
                var pause = ((CanvasGroup)data.FindProperty("paused").objectReferenceValue).transform.Find("013 Card");
                foreach (var box in new[] { toggles, help })
                {
                    Assert.That(box.GetComponent<Image>().sprite.name, Is.EqualTo("panel_inset_navy"), box.name + ": chạy menu 029 UI/Apply Settings Colours");
                    Assert.That(box.GetComponent<Image>().sprite.border.x, Is.GreaterThan(0), "ô phải cắt 9 mảnh");
                }
                Assert.That(pause.Find("013 Body/013 Toggles").GetComponent<Image>().sprite.name, Is.EqualTo("panel_inset"), "chạy menu 030 UI/Apply Dialog Frames");

                var icon = (RectTransform)replay.Find("029 Icon");
                Assert.That(icon, Is.Not.Null, "chạy menu 029 UI/Style Help Button");
                var words = (RectTransform)replay.Find("Label");
                float left = icon.anchoredPosition.x - icon.rect.width * .5f, right = words.anchoredPosition.x + words.rect.width * .5f;
                Assert.That(left, Is.GreaterThan(-replay.rect.width * .5f + 20), "biểu tượng nằm trong nút");
                Assert.That(right, Is.LessThan(replay.rect.width * .5f - 20), "chữ nằm trong nút");
                Assert.That(icon.anchoredPosition.x + icon.rect.width * .5f, Is.LessThan(words.anchoredPosition.x - words.rect.width * .5f + 8), "chữ không đè biểu tượng");
                Assert.That(pause.Find("013 Frame").GetComponent<Image>().sprite.name, Is.EqualTo("frame030_blue"), "chạy menu 030 UI/Apply Dialog Frames");
                Assert.That(pause.Find("013 Header/013 Skin").GetComponent<Image>().sprite.name, Is.EqualTo("ribbon030_blue"));
                Assert.That(nav.Pager, Is.Not.Null);
                var bar = settings.parent.Find("016 NavBar");
                Assert.That(bar.GetSiblingIndex(), Is.GreaterThan(settings.GetSiblingIndex()), "thanh tab nằm trên trang Cài đặt");
            }
            finally
            {
                if (opened) { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true); }
            }
        }

        private RewardView MakeReward()
        {
            var host = new GameObject("reward", typeof(RectTransform));
            host.transform.SetParent(root.transform, false);
            var view = host.AddComponent<RewardView>();
            var fly = new GameObject("fly", typeof(RectTransform));
            fly.transform.SetParent(host.transform, false);
            var icon = new GameObject("icon", typeof(RectTransform), typeof(Image));
            icon.transform.SetParent(host.transform, false);
            var label = new GameObject("total", typeof(RectTransform));
            label.transform.SetParent(host.transform, false);
            var type = typeof(RewardView).GetField("totalLabel", BindingFlags.Instance | BindingFlags.NonPublic).FieldType;
            Set(view, "totalLabel", label.AddComponent(type.Assembly.GetType("TMPro.TextMeshProUGUI")));
            Set(view, "theme", theme);
            Set(view, "flyLayer", (RectTransform)fly.transform);
            Set(view, "totalIcon", (RectTransform)icon.transform);
            Set(view, "coinSprite", sprite);
            return view;
        }

        private static void Set(object target, string field, object value)
        {
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }

        private sealed class Memory : IProgressStorage
        {
            private readonly Dictionary<string, int> values = new Dictionary<string, int>();
            public int GetInt(string key, int fallback) => values.TryGetValue(key, out var found) ? found : fallback;
            public void SetInt(string key, int value) { values[key] = value; }
            public void Save() { }
        }
    }
}
