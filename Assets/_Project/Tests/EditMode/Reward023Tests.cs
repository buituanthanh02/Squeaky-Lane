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
                    Assert.That(slot, Is.Not.Null, name + ": thiếu trong scene hoặc asset");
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
                // 028 (người làm yêu cầu 27/11, thay hộp nhỏ 021): Cài đặt là một trang giãn kín màn.
                Assert.That(panel.anchorMax.x - panel.anchorMin.x, Is.GreaterThan(.85f), "thiếu trong scene hoặc asset");
                Assert.That(panel.anchorMax.y - panel.anchorMin.y, Is.GreaterThan(.55f));
                Assert.That(settings.Find("016 Dim"), Is.Null);
                // 032 (người làm yêu cầu 30/11): dải đầu trang có nút X về trang chủ, dưới là một ô ba công tắc.
                Assert.That(panel.Find("029 TopBand"), Is.Not.Null, "thiếu trong scene hoặc asset");
                var close = panel.Find("032 Close");
                Assert.That(close, Is.Not.Null, "thiếu trong scene hoặc asset");
                var closes = data.FindProperty("menuSettingsCloseButtons");
                Assert.That(closes.arraySize, Is.EqualTo(1), "thiếu trong scene hoặc asset");
                Assert.That(closes.GetArrayElementAtIndex(0).objectReferenceValue, Is.EqualTo(close.GetComponent<Button>()));
                Assert.That(close.GetSiblingIndex(), Is.GreaterThan(panel.Find("021 HeaderTab").GetSiblingIndex()), "X vẽ trên biển tiêu đề");
                var toggles = (RectTransform)panel.Find("021 ToggleBox");
                var row = new[] { "016 SoundToggle", "032 MusicToggle", "016 HapticsToggle" };
                for (int i = 0; i < row.Length; i++)
                {
                    var toggle = (RectTransform)panel.Find(row[i]);
                    Assert.That(toggle, Is.Not.Null, row[i] + ": thiếu trong scene hoặc asset");
                    Assert.That(toggle.anchoredPosition.x, Is.EqualTo((i - 1) * 270).Within(.5f), row[i]);
                    Assert.That(toggle.localScale, Is.EqualTo(Vector3.one), row[i] + ": cỡ thật đúng bằng cỡ khai báo");
                    Assert.That(toggle.rect.width, Is.LessThanOrEqualTo(270), row[i] + " không đè công tắc bên cạnh");
                    Assert.That(Mathf.Abs(toggle.anchoredPosition.x) + toggle.rect.width * .5f, Is.LessThan(toggles.rect.width * .5f), row[i] + " nằm trong ô");
                    Assert.That(toggle.GetSiblingIndex(), Is.GreaterThan(toggles.GetSiblingIndex()), row[i] + " vẽ trên ô");
                }

                // Một ở trang Cài đặt, một ở bảng Tạm dừng (đang chơi tắt nhạc được).
                Assert.That(data.FindProperty("musicToggles").arraySize, Is.EqualTo(2), "thiếu trong scene hoặc asset");
                Assert.That(panel.Find("019 ReplayTutorial"), Is.Null, "xem lại hướng dẫn chỉ còn ở bảng DEV");
                // 029: trang Cài đặt dùng ô xanh đậm. 030 (người làm duyệt 30/11): Tạm dừng là bảng nổi nên theo khung chung
                // của mọi bảng nổi; đừng gán lại bộ màu cũ.
                var pause = ((CanvasGroup)data.FindProperty("paused").objectReferenceValue).transform.Find("013 Card");
                Assert.That(toggles.GetComponent<Image>().sprite.name, Is.EqualTo("panel_inset_navy"), "thiếu trong scene hoặc asset");
                Assert.That(toggles.GetComponent<Image>().sprite.border.x, Is.GreaterThan(0), "ô phải cắt 9 mảnh");
                Assert.That(pause.Find("013 Body/013 Toggles").GetComponent<Image>().sprite.name, Is.EqualTo("panel_inset"), "thiếu trong scene hoặc asset");

                Assert.That(pause.Find("013 Frame").GetComponent<Image>().sprite.name, Is.EqualTo("frame030_blue"), "thiếu trong scene hoặc asset");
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
