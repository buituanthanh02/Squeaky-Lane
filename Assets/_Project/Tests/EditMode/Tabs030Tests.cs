using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 030-h: thanh tab ở menu — hộp đi theo trang, lún giữa đường rồi nảy; chỉ tab đang chọn hiện chữ.
    public sealed class Tabs030Tests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private GameObject root;
        private FeelConfig feel;
        private TabBarView view;
        private Image box;
        private RectTransform[] icons;

        [SetUp]
        public void SetUp()
        {
            feel = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
            root = new GameObject("bar test", typeof(RectTransform));
            view = root.AddComponent<TabBarView>();
            box = New("box").gameObject.AddComponent<Image>();
            icons = new[] { New("a"), New("b"), New("c") };
            var data = new SerializedObject(view);
            data.FindProperty("feel").objectReferenceValue = feel;
            data.FindProperty("box").objectReferenceValue = box;
            var list = data.FindProperty("icons");
            list.arraySize = icons.Length;
            for (int i = 0; i < icons.Length; i++) { list.GetArrayElementAtIndex(i).objectReferenceValue = icons[i]; }
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown() { Object.DestroyImmediate(root); }

        private RectTransform New(string name)
        {
            var item = new GameObject(name, typeof(RectTransform));
            item.transform.SetParent(root.transform, false);
            return (RectTransform)item.transform;
        }

        [Test]
        public void Box_FollowsThePage_AndGrowsOnlyTheChosenIcon()
        {
            view.Show(1);
            Assert.That(box.rectTransform.anchoredPosition.x, Is.Zero.Within(.01f));
            Assert.That(icons[1].sizeDelta.x, Is.GreaterThan(icons[0].sizeDelta.x + 20));
            Assert.That(icons[0].sizeDelta.x, Is.EqualTo(icons[2].sizeDelta.x).Within(.01f));

            view.Show(1.5f);
            Assert.That(box.rectTransform.anchoredPosition.x, Is.EqualTo(163).Within(.5f), "đang vuốt thì hộp nằm giữa hai tab");
            Assert.That(view.Rise, Is.EqualTo(1 - feel.TabDip).Within(.001f), "giữa đường lún nhiều nhất");
        }

        [Test]
        public void Box_PopsOnceWhenItArrives_NotOnAnInstantJump()
        {
            view.Show(1);
            view.Show(0);
            Assert.That(view.Popping, Is.False, "nhảy thẳng thì không nảy");

            view.Show(.6f);
            view.Show(1);
            Assert.That(view.Popping, Is.True);
            view.Advance(feel.TabPopSeconds * .5f);
            Assert.That(view.Rise, Is.GreaterThan(1.05f));
            view.Advance(feel.TabPopSeconds);
            Assert.That(view.Popping, Is.False);
            Assert.That(view.Rise, Is.EqualTo(1).Within(.001f));
        }

        [Test]
        public void HeldTab_SinksUntilReleased()
        {
            view.Show(1);
            view.Press(2, true);
            Assert.That(icons[2].localScale.x, Is.EqualTo(feel.TabPressScale).Within(.001f));
            view.Press(0, false);
            Assert.That(icons[2].localScale.x, Is.EqualTo(feel.TabPressScale).Within(.001f), "nhả tab khác không ảnh hưởng");
            view.Press(2, false);
            Assert.That(icons[2].localScale.x, Is.EqualTo(1).Within(.001f));
        }

        [Test]
        public void Scene_UsesTheNewBars_AndNoBorrowedTabArt()
        {
            var yaml = System.IO.File.ReadAllText(ScenePath);
            foreach (var name in new[] { "030 TabBox", "030 Divider A", "030 Sparkle" }) { Assert.That(yaml, Does.Contain("m_Name: " + name)); }
            foreach (var old in new[] { "Sprites/Pack/bg_main_nav", "Sprites/Pack/bg_main_nav_bg", "Sprites/Pack/ic_main_home", "Library/ic_calendar", "Library/ic_main_settings" })
            {
                // 036: các ảnh mượn đã bị xóa khỏi repo; còn file thì scene vẫn không được trỏ tới.
                var guid = AssetDatabase.AssetPathToGUID("Assets/_Project/Art/UI/" + old + ".png");
                if (!string.IsNullOrEmpty(guid)) { Assert.That(yaml, Does.Not.Contain(guid), old + " còn trong scene"); }
            }
        }

        [Test]
        public void Scene_BarIsWired()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
            bool opened = !scene.isLoaded;
            if (opened) { scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ScenePath, UnityEditor.SceneManagement.OpenSceneMode.Additive); }
            try
            {
                var bar = scene.GetRootGameObjects().SelectMany(item => item.GetComponentsInChildren<TabBarView>(true)).Single();
                var data = new SerializedObject(bar);
                foreach (var name in new[] { "boxSprites", "icons", "captions", "dividers" })
                {
                    var list = data.FindProperty(name);
                    Assert.That(list.arraySize, Is.GreaterThan(0), name);
                    for (int i = 0; i < list.arraySize; i++) { Assert.That(list.GetArrayElementAtIndex(i).objectReferenceValue, Is.Not.Null, name + " " + i); }
                }

                Assert.That(data.FindProperty("boxRises").arraySize, Is.EqualTo(data.FindProperty("boxSprites").arraySize));
                Assert.That(bar.GetComponentsInChildren<TabPress>(true).Length, Is.EqualTo(3));
                var pager = scene.GetRootGameObjects().SelectMany(item => item.GetComponentsInChildren<MenuPager>(true)).Single();
                Assert.That(new SerializedObject(pager).FindProperty("tabBar").objectReferenceValue, Is.EqualTo(bar));
            }
            finally
            {
                if (opened) { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true); }
            }
        }
    }
}
