using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.EditorTools;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 026: con dấu kỷ lục là object đặt sẵn trong scene; menu dựng UI không ghi đè bố cục chỉnh tay;
    // hết giờ dùng chung hộp Thất bại.
    public sealed class Stamp026Tests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";

        [Test]
        public void Stamp_PlaysAroundThePoseSetInTheScene_OnlyForANewRecord()
        {
            var card = new GameObject("card", typeof(RectTransform));
            var screen = new GameObject("screen", typeof(RectTransform));
            try
            {
                var theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
                var feel = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
                var stamp = Child(card.transform, "025 Record Stamp");
                var badge = Child(stamp, "Dấu").gameObject.AddComponent<Image>();
                var rect = badge.rectTransform;
                rect.sizeDelta = new Vector2(190, 230);
                rect.anchoredPosition = new Vector2(14, -9);
                rect.localScale = new Vector3(1.2f, 1.2f, 1);
                rect.localRotation = Quaternion.Euler(0, 0, 17);
                var shake = (RectTransform)screen.transform;
                shake.anchoredPosition = new Vector2(0, 12);
                var summary = card.AddComponent<ComboSummary>();
                Set(summary, "stamp", stamp);
                Set(summary, "badge", badge);
                Set(summary, "shakeRoot", shake);
                int whoosh = 0, slam = 0;
                summary.Whoosh += () => whoosh++;
                summary.Slam += () => slam++;
                summary.Configure(theme, feel);
                Assert.That(stamp.gameObject.activeSelf, Is.False, "vào game thì dấu ẩn");

                summary.Show(false);
                for (int i = 0; i < 60; i++) { summary.Advance(.05f); }
                Assert.That(summary.BadgeShown, Is.False);
                Assert.That(whoosh + slam, Is.Zero);

                summary.Show(true);
                float shaken = 0;
                for (int i = 0; i < 60; i++)
                {
                    summary.Advance(.05f);
                    shaken = Mathf.Max(shaken, Vector2.Distance(shake.anchoredPosition, new Vector2(0, 12)));
                }

                Assert.That(summary.BadgeShown, Is.True);
                Assert.That(whoosh, Is.EqualTo(1));
                Assert.That(slam, Is.EqualTo(1));
                Assert.That(shaken, Is.GreaterThan(5), "đóng dấu thì giao diện rung");
                Assert.That(shake.anchoredPosition, Is.EqualTo(new Vector2(0, 12)));
                Assert.That(rect.anchoredPosition, Is.EqualTo(new Vector2(14, -9)), "đứng đúng chỗ đặt trong Scene");
                Assert.That(Quaternion.Angle(rect.localRotation, Quaternion.Euler(0, 0, 17)), Is.LessThan(.1f), "nghiêng đúng như đặt");
                Assert.That(rect.sizeDelta, Is.EqualTo(new Vector2(190, 230)), "code không đổi cỡ");

                summary.Hide();
                Assert.That(summary.BadgeShown, Is.False);
                Assert.That(rect.localScale, Is.EqualTo(new Vector3(1.2f, 1.2f, 1)), "ẩn đi thì trả tư thế gốc");
            }
            finally
            {
                Object.DestroyImmediate(card);
                Object.DestroyImmediate(screen);
            }
        }

        [Test]
        public void Scene_HasTheStampOnBothCardsAndTimeUpUsesTheFailedCard()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
            bool opened = !scene.isLoaded;
            if (opened)
            {
                scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ScenePath, UnityEditor.SceneManagement.OpenSceneMode.Additive);
            }

            try
            {
                NavigationView nav = null;
                ComboFeedback combo = null;
                foreach (var item in scene.GetRootGameObjects())
                {
                    nav = nav != null ? nav : item.GetComponentInChildren<NavigationView>(true);
                    combo = combo != null ? combo : item.GetComponentInChildren<ComboFeedback>(true);
                }

                var wiring = new SerializedObject(combo);
                var data = new SerializedObject(nav);
                var failed = (CanvasGroup)data.FindProperty("failedDialog").objectReferenceValue;
                var lost = (CanvasGroup)data.FindProperty("lost").objectReferenceValue;
                foreach (var field in new[] { "wonSummary", "lostSummary" })
                {
                    var summary = (ComboSummary)wiring.FindProperty(field).objectReferenceValue;
                    Assert.That(summary, Is.Not.Null, field + ": chạy menu 026 UI/Create Record Stamp");
                    var stamp = summary.transform.Find("025 Record Stamp");
                    Assert.That(stamp, Is.Not.Null, field);
                    var part = new SerializedObject(summary);
                    Assert.That(part.FindProperty("stamp").objectReferenceValue, Is.SameAs(stamp));
                    Assert.That(part.FindProperty("badge").objectReferenceValue, Is.Not.Null);
                }

                var late = (ComboSummary)wiring.FindProperty("lostSummary").objectReferenceValue;
                Assert.That(late.transform.IsChildOf(failed.transform), Is.True, "hết giờ đóng dấu trên hộp Thất bại");
                Assert.That(lost.GetComponentInChildren<ComboSummary>(true), Is.Null, "thẻ Hết giờ cũ không còn dấu");
                Assert.That(data.FindProperty("failedMessage").objectReferenceValue, Is.Not.Null);
            }
            finally
            {
                if (opened) { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true); }
            }
        }

        [Test]
        public void TimeUp_OpensTheFailedDialogWithItsOwnWords()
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
                    Set(nav, field, group);
                    return group;
                }

                foreach (var field in new[] { "levelSelect", "playing", "paused", "won", "mainMenu" }) { Make(field); }
                var lost = Make("lost");
                Make("stuckDialog");
                var failed = Make("failedDialog");
                var type = typeof(NavigationView).GetField("failedMessage", BindingFlags.Instance | BindingFlags.NonPublic).FieldType;
                var label = Child(root.transform, "message").gameObject.AddComponent(type.Assembly.GetType("TMPro.TextMeshProUGUI"));
                Set(nav, "failedMessage", label);
                string Words() => (string)label.GetType().GetProperty("text").GetValue(label, null);

                nav.ShowScreen(ScreenState.Lost);
                Assert.That(failed.alpha, Is.EqualTo(1));
                Assert.That(lost.alpha, Is.Zero);
                Assert.That(Words(), Is.EqualTo("Hết giờ!"));
                nav.ShowScreen(ScreenState.Failed);
                Assert.That(Words(), Is.EqualTo("Thất bại!"));
                nav.ShowScreen(ScreenState.Lost);
                nav.ShowScreen(ScreenState.LevelSelect);
                Assert.That(nav.MainMenuOpen, Is.True, "đóng hộp thì về main menu");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void BuildMenus_KeepWhatWasAlreadyArrangedAndOnlyShapeNewThings()
        {
            bool before = KeepLayout.MayOverwrite;
            var root = new GameObject("canvas", typeof(RectTransform));
            try
            {
                KeepLayout.MayOverwrite = false;
                var first = Child(root.transform, "Nút");
                first.anchoredPosition = new Vector2(3, 4);
                var picture = first.gameObject.AddComponent<Image>();
                picture.color = Color.red;
                var twin = Child(root.transform, "Nút");
                twin.sizeDelta = new Vector2(11, 12);

                var keep = KeepLayout.Capture(root);
                twin.SetAsFirstSibling();
                keep.Restore();
                Assert.That(first.GetSiblingIndex(), Is.Zero, "thứ tự lớp cũng giữ nguyên");

                keep = KeepLayout.Capture(root);
                first.anchoredPosition = new Vector2(100, 100);
                first.gameObject.SetActive(false);
                picture.color = Color.blue;
                Object.DestroyImmediate(twin.gameObject);
                var rebuilt = Child(root.transform, "Nút");
                rebuilt.sizeDelta = new Vector2(500, 500);
                var added = Child(root.transform, "Mới");
                added.anchoredPosition = new Vector2(7, 7);
                keep.Restore();

                Assert.That(first.anchoredPosition, Is.EqualTo(new Vector2(3, 4)));
                Assert.That(first.gameObject.activeSelf, Is.True);
                Assert.That(picture.color, Is.EqualTo(Color.red));
                Assert.That(rebuilt.sizeDelta, Is.EqualTo(new Vector2(11, 12)), "xóa rồi tạo lại vẫn giữ chỉnh tay");
                Assert.That(added.anchoredPosition, Is.EqualTo(new Vector2(7, 7)), "cái mới nhận số của menu");

                KeepLayout.MayOverwrite = true;
                var force = KeepLayout.Capture(root);
                first.anchoredPosition = new Vector2(100, 100);
                force.Restore();
                Assert.That(first.anchoredPosition, Is.EqualTo(new Vector2(100, 100)), "đã tick ghi đè thì menu được đổi");
            }
            finally
            {
                KeepLayout.MayOverwrite = before;
                Object.DestroyImmediate(root);
            }
        }

        private static RectTransform Child(Transform parent, string name)
        {
            var item = new GameObject(name, typeof(RectTransform));
            item.transform.SetParent(parent, false);
            return (RectTransform)item.transform;
        }

        private static void Set(object target, string field, object value)
        {
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }
    }
}
