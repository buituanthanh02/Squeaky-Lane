using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    public sealed class UiHudTests
    {
        private GameObject root;
        private UiTheme theme;
        private Material preset;
        private GameConfig config;

        [SetUp]
        public void Setup()
        {
            root = new GameObject("HUD test", typeof(RectTransform));
            theme = ScriptableObject.CreateInstance<UiTheme>();
            config = ScriptableObject.CreateInstance<GameConfig>();
            preset = new Material(Shader.Find("UI/Default"));
            Set(theme, "hudOutline", preset);
            Set(theme, "hudSmall", preset);
            Set(theme, "cardText", preset);
        }
        [TearDown]
        public void Cleanup()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(theme);
            Object.DestroyImmediate(preset);
            Object.DestroyImmediate(config);
        }

        [Test]
        public void PressRestoresOriginalTransformAfterExitRepeatedDownAndDisable()
        {
            var button = root.AddComponent<Button>();
            var visual = Child("visual").GetComponent<RectTransform>();
            visual.anchoredPosition = new Vector2(12, 34);
            visual.localScale = new Vector3(1.2f, .9f, 1);
            var position = visual.anchoredPosition;
            var scale = visual.localScale;
            var press = root.AddComponent<UiButtonPress>();
            press.Configure(theme, visual);
            Invoke(press, "Awake");
            press.OnPointerDown(null);
            Assert.That(visual.localScale.x, Is.EqualTo(scale.x * theme.PressScale).Within(.0001f));
            Assert.That(visual.anchoredPosition.y, Is.LessThan(position.y));
            press.OnPointerDown(null);
            press.OnPointerExit(null);
            Assert.That(visual.anchoredPosition, Is.EqualTo(position));
            Assert.That(visual.localScale, Is.EqualTo(scale));
            press.OnPointerDown(null);
            Invoke(press, "OnDisable");
            Assert.That(visual.anchoredPosition, Is.EqualTo(position));
            Assert.That(visual.localScale, Is.EqualTo(scale));
            button.interactable = false;
            press.OnPointerDown(null);
            Assert.That(visual.anchoredPosition, Is.EqualTo(position), "Nút hết lượt không được nhún khi nhận pointer.");
        }

        [Test]
        public void RepeatedMessageRestartsBubbleButHudTicksDoNotKeepItAlive()
        {
            var nav = MakeHud();
            var bubble = (CanvasGroup)Field(nav, "messageBubble").GetValue(nav);
            nav.ShowMessage("Hướng này đang bị chặn");
            Invoke(nav, "TickMessage", theme.MessageHoldSeconds + theme.MessageFadeSeconds * .5f);
            Assert.That(bubble.alpha, Is.EqualTo(.5f).Within(.001f));
            Refresh(nav, new LevelTimer(60, 3, .5f, .2f));
            Invoke(nav, "TickMessage", theme.MessageFadeSeconds);
            Assert.That(bubble.alpha, Is.Zero, "RefreshHud 10 Hz không được kéo dài thông báo.");
            nav.ShowMessage("Hướng này đang bị chặn");
            Assert.That(bubble.alpha, Is.EqualTo(1), "Cùng một lỗi ở lần chạm sau vẫn phải hiện.");
            Assert.That(bubble.blocksRaycasts, Is.False);
            nav.ShowMessage("");
            Assert.That(bubble.alpha, Is.Zero);
        }

        [Test]
        public void ClockShowsMinutesAndSwapsPillSpriteWhenLowOrUntimed()
        {
            var textures = new System.Collections.Generic.List<Object>();
            Sprite MakeSprite()
            {
                var texture = new Texture2D(4, 4);
                var sprite = Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(.5f, .5f));
                textures.Add(texture);
                textures.Add(sprite);
                return sprite;
            }
            try
            {
                var normal = MakeSprite();
                var low = MakeSprite();
                Set(theme, "clockNormal", normal);
                Set(theme, "clockLow", low);
                var nav = MakeHud();
                var fill = (Image)Field(nav, "clockFill").GetValue(nav);
                var timer = new LevelTimer(10, 3, .5f, .2f, 10);
                timer.Tick(9);
                Refresh(nav, timer);
                Assert.That(GetText(nav, "clockText"), Is.EqualTo("00:01"), "Giờ hiển thị mm:ss, không còn thanh chạy.");
                Assert.That(fill.sprite, Is.SameAs(low), "Sắp hết giờ đổi sang pill đỏ.");
                Assert.That(fill.color, Is.EqualTo(Color.white), "Đổi sprite chứ không tint, tint sẽ nhuộm cả viền.");
                Assert.That(GetText(nav, "levelTitle"), Is.EqualTo("Màn 2"), "029: số màn là vị trí trong danh sách, không phải id file.");
                Assert.That(GetText(nav, "undoBadge"), Is.EqualTo("∞"), "027: huy hiệu ghi số lượt hoàn tác, không giới hạn thì ∞.");
                Assert.That(GetText(nav, "wonText"), Does.StartWith("<sprite"), "Tiêu đề Thắng! nằm ở ribbon, thân chỉ có sao và giờ còn.");
                Assert.That(GetText(nav, "wonText"), Does.Contain("Màn 2"));
                timer.Tick(1);
                Refresh(nav, timer);
                Assert.That(GetText(nav, "clockText"), Is.EqualTo("00:00"));
                Assert.That(fill.sprite, Is.SameAs(low));
                Refresh(nav, new LevelTimer(125, 3, .5f, .2f));
                Assert.That(GetText(nav, "clockText"), Is.EqualTo("02:05"));
                Assert.That(fill.sprite, Is.SameAs(normal), "Đủ giờ thì về pill thường.");
                Refresh(nav, new LevelTimer(0, 3, .5f, .2f));
                Assert.That(fill.sprite, Is.SameAs(normal), "Màn không tính giờ về pill thường.");
                Assert.That(GetText(nav, "clockText"), Is.EqualTo("∞"));
            }
            finally
            {
                foreach (var item in textures) { Object.DestroyImmediate(item); }
            }
        }

        [Test]
        public void UndoBadgeShowsTheRemainingCount()
        {
            var nav = MakeHud();
            var timer = new LevelTimer(60, 3, .5f, .2f);
            nav.RefreshHud(timer, 7, true, true, 2, 1, config, 3);
            Assert.That(GetText(nav, "undoBadge"), Is.EqualTo("3"));
            nav.RefreshHud(timer, 7, false, true, 2, 1, config, 0);
            Assert.That(GetText(nav, "undoBadge"), Is.EqualTo("0"));
            Assert.That(((Button)Field(nav, "undoButton").GetValue(nav)).interactable, Is.False);
            // 031: nút có skin chỉ có icon và huy hiệu; không có chữ thì không được ghi đè số lượt.
            Set(nav, "undoLabel", null);
            nav.RefreshHud(timer, 7, true, true, 2, 1, config, 4);
            Assert.That(GetText(nav, "undoBadge"), Is.EqualTo("4"));
        }

        private NavigationView MakeHud()
        {
            var nav = root.AddComponent<NavigationView>();
            Set(nav, "theme", theme);
            Set(nav, "ids", new[] { 1, 30 });
            Set(nav, "playing", Child("playing").AddComponent<CanvasGroup>());
            Set(nav, "messageBubble", Child("bubble").AddComponent<CanvasGroup>());
            Set(nav, "clockFill", Child("fill").AddComponent<Image>());
            ((Image)Field(nav, "clockFill").GetValue(nav)).type = Image.Type.Sliced;
            Set(nav, "undoButton", Child("undo").AddComponent<Button>());
            Set(nav, "normalClock", new Color(.25f, .66f, .96f));
            Set(nav, "lowClock", new Color(.9f, .22f, .21f));
            // Test assembly không thêm tham chiếu TMP/asmdef: lấy đúng loại component từ field đã serialize.
            foreach (string field in new[] { "clockText", "levelTitle", "movesText", "messageText", "wonText", "lostText", "undoLabel", "nextLabel", "undoBadge" })
            {
                var type = Field(nav, field).FieldType;
                var concrete = type.Assembly.GetType("TMPro.TextMeshProUGUI");
                Set(nav, field, Child(field).AddComponent(concrete));
            }
            return nav;
        }
        private void Refresh(NavigationView nav, LevelTimer timer)
        {
            nav.RefreshHud(timer, 7, true, true, 2, 1, config);
        }
        private GameObject Child(string name)
        {
            var child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(root.transform, false);
            return child;
        }
        private static string GetText(NavigationView nav, string field)
        {
            var text = Field(nav, field).GetValue(nav);
            return (string)text.GetType().GetProperty("text").GetValue(text);
        }
        private static FieldInfo Field(object target, string name) => target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        private static void Set(object target, string field, object value) { Field(target, field).SetValue(target, value); }
        private static void Invoke(object target, string method, params object[] arguments)
        { target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, arguments); }
    }
}
