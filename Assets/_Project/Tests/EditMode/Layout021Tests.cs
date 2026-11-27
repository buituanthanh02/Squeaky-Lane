using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 021: hai lỗi bảng Thắng (màn cuối có hai nút "Chọn màn", màn không tính giờ ghi "còn 0 s").
    public sealed class Layout021Tests
    {
        private GameObject root;
        private GameConfig config;
        private NavigationView nav;
        private Button wonSelect, pauseSelect;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("HUD test", typeof(RectTransform));
            config = ScriptableObject.CreateInstance<GameConfig>();
            nav = root.AddComponent<NavigationView>();
            Set("ids", new[] { 1, 30 });
            Set("playing", Child("playing", root.transform).AddComponent<CanvasGroup>());
            var won = Child("won", root.transform).AddComponent<CanvasGroup>();
            Set("won", won);
            wonSelect = Child("select", won.transform).AddComponent<Button>();
            pauseSelect = Child("pauseSelect", root.transform).AddComponent<Button>();
            Set("levelSelectButtons", new[] { wonSelect, pauseSelect });
            Set("clockFill", Child("fill", root.transform).AddComponent<Image>());
            Set("hintButton", Child("hint", root.transform).AddComponent<Button>());
            Set("undoButton", Child("undo", root.transform).AddComponent<Button>());
            foreach (var name in new[] { "clockText", "levelTitle", "movesText", "messageText", "wonText", "lostText", "undoLabel", "hintLabel", "nextLabel" })
            {
                var type = Field(name).FieldType.Assembly.GetType("TMPro.TextMeshProUGUI");
                Set(name, Child(name, root.transform).AddComponent(type));
            }
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(config);
        }

        [Test]
        public void LastLevel_ShowsOnlyOneLevelSelectOnWin()
        {
            Refresh(new LevelTimer(60, 3, 5, .5f, .2f), 1);
            Assert.That(Text("nextLabel"), Is.EqualTo("Chọn màn"));
            Assert.That(wonSelect.gameObject.activeSelf, Is.False);
            Assert.That(pauseSelect.gameObject.activeSelf, Is.True, "chỉ ẩn nút của bảng Thắng");
            Refresh(new LevelTimer(60, 3, 5, .5f, .2f), 0);
            Assert.That(Text("nextLabel"), Is.EqualTo("Màn kế"));
            Assert.That(wonSelect.gameObject.activeSelf, Is.True);
        }

        [Test]
        public void UntimedLevel_DoesNotShowRemainingSeconds()
        {
            Refresh(new LevelTimer(0, 3, 5, .5f, .2f), 0);
            Assert.That(Text("wonText"), Does.Not.Contain("còn"));
            Refresh(new LevelTimer(60, 3, 5, .5f, .2f), 0);
            Assert.That(Text("wonText"), Does.Contain("còn 60 s"));
        }

        private void Refresh(LevelTimer timer, int index)
        {
            nav.RefreshHud("Màn", timer, 0, 3, "", false, true, 2, index, config);
        }

        private static GameObject Child(string name, Transform parent)
        {
            var child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return child;
        }

        private string Text(string name)
        {
            var text = Field(name).GetValue(nav);
            return (string)text.GetType().GetProperty("text").GetValue(text);
        }

        private static FieldInfo Field(string name) => typeof(NavigationView).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        private void Set(string name, object value) { Field(name).SetValue(nav, value); }
    }
}
