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
        public void MenuSettings_IsASmallPopup_ClosedByTheCrossOrOutside()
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
                Assert.That(panel.anchorMin, Is.EqualTo(panel.anchorMax), "hộp không giãn đầy màn: chạy menu 023 UI/Settings Popup");
                Assert.That(panel.sizeDelta.x, Is.LessThan(900));
                Assert.That(panel.sizeDelta.y, Is.LessThan(900));

                var closes = data.FindProperty("menuSettingsCloseButtons");
                var buttons = new List<Object>();
                for (int i = 0; i < closes.arraySize; i++) { buttons.Add(closes.GetArrayElementAtIndex(i).objectReferenceValue); }
                var outside = settings.Find("016 Dim").GetComponent<Button>();
                Assert.That(outside.enabled, Is.True);
                Assert.That(buttons, Does.Contain(outside));
                Assert.That(buttons, Does.Contain(panel.Find("016 Close").GetComponent<Button>()));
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
