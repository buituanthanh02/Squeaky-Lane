using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Presentation;
using Object = UnityEngine.Object;

namespace SqueakyLane.Tests.EditMode
{
    // 036: cảnh xa được làm rõ nên thanh booster cần khay riêng để nút xanh không lẫn vào cỏ cây.
    public sealed class Hud036Tests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        // Viền be và gờ tối ở mép trên khay (tools/make-booster-tray.py); số đếm thò xuống dưới mép nút.
        private const float Rim = 14, BadgeOverhang = 18;

        [Test]
        public void BoosterTray_SitsBehindEveryBoosterButton_AndCoversTheBottomEdge()
        {
            WithHud((hud, tray) =>
            {
                var image = tray.GetComponent<Image>();
                Assert.That(image.sprite, Is.Not.Null);
                Assert.That(image.type, Is.EqualTo(Image.Type.Sliced));
                Assert.That(image.raycastTarget, Is.False);

                // Máy có vùng an toàn ở đáy: khay phải kéo xuống dưới mép vùng đó.
                Assert.That(tray.anchoredPosition.y, Is.LessThanOrEqualTo(-150));
                foreach (var button in Buttons(hud))
                {
                    Assert.That(tray.GetSiblingIndex(), Is.LessThan(button.GetSiblingIndex()), button.name + " bị khay che");
                }
            });
        }

        // Cha của khay và nút là vùng an toàn, nên y = 0 là mép dưới của vùng đó trên mọi máy.
        [Test]
        public void BoosterRow_IsCentredBetweenTheTrayTopAndTheSafeAreaBottom()
        {
            WithHud((hud, tray) =>
            {
                float innerTop = tray.anchoredPosition.y + tray.sizeDelta.y - Rim;
                foreach (var button in Buttons(hud))
                {
                    Assert.That(button.anchorMin.y, Is.Zero, button.name);
                    float half = button.sizeDelta.y * .5f;
                    float above = innerTop - (button.anchoredPosition.y + half);
                    float below = button.anchoredPosition.y - half - BadgeOverhang;
                    Assert.That(below, Is.GreaterThanOrEqualTo(16), button.name + " sát hoặc ra ngoài vùng an toàn");
                    Assert.That(above, Is.EqualTo(below).Within(1), button.name + " lệch tâm");
                }
            });
        }

        [Test]
        public void Header_IsOneRowOfCoinsClockAndLevel_WithoutOverlap()
        {
            WithHud((hud, tray) =>
            {
                var coin = (RectTransform)hud.Find("036 CoinPill");
                var clock = (RectTransform)hud.Find("013 ClockPill");
                var level = (RectTransform)hud.Find("013 LevelPill");
                Assert.That(coin, Is.Not.Null, "thiếu ô xu trong scene");
                // Cả ba neo mép trên, nên so tâm theo khoảng cách tới mép đó.
                float middle = CentreBelowTop(clock);
                Assert.That(CentreBelowTop(coin), Is.EqualTo(middle).Within(1));
                Assert.That(CentreBelowTop(level), Is.EqualTo(middle).Within(1));

                // Bề ngang canvas hẹp nhất cần đỡ.
                const float width = 940;
                Assert.That(Left(coin, width) + coin.sizeDelta.x, Is.LessThan(Left(clock, width)));
                Assert.That(Left(clock, width) + clock.sizeDelta.x, Is.LessThan(Left(level, width)));
                Assert.That(Left(level, width) + level.sizeDelta.x, Is.LessThan(width));
            });
        }

        [Test]
        public void Header_HidesTheMoveCount_AndKeepsTheFogBehindEverything()
        {
            WithHud((hud, tray) =>
            {
                var moves = hud.Find("013 MovesPill").GetComponent<CanvasGroup>();
                Assert.That(moves, Is.Not.Null);
                Assert.That(moves.alpha, Is.Zero);

                var fog = hud.Find("036 Header Fog");
                Assert.That(fog, Is.Not.Null, "thiếu sương trong scene");
                Assert.That(fog.GetComponent<Image>().raycastTarget, Is.False);
                foreach (var name in new[] { "036 Booster Tray", "PauseButton", "036 CoinPill", "013 ClockPill", "013 LevelPill" })
                {
                    Assert.That(fog.GetSiblingIndex(), Is.LessThan(hud.Find(name).GetSiblingIndex()), name);
                }

                var skin = hud.Find("013 LevelPill/013 Skin").GetComponent<Image>();
                Assert.That(skin.type, Is.EqualTo(Image.Type.Sliced));
                var theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
                Assert.That(theme.ClockNormal.name, Is.EqualTo("hud_clock"));
                Assert.That(theme.ClockLow.name, Is.EqualTo("hud_clock_low"));
            });
        }

        [Test]
        public void Coins_AreWrittenOnTheHeader()
        {
            // asmdef test không tham chiếu TextMeshPro nên lấy kiểu theo tên và đọc chữ qua dữ liệu serialize.
            var textType = System.Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro", true);
            var root = new GameObject("036 Header", typeof(NavigationView));
            var label = new GameObject("Số xu", textType).GetComponent(textType);
            try
            {
                var view = root.GetComponent<NavigationView>();
                var data = new SerializedObject(view);
                data.FindProperty("hudCoins").objectReferenceValue = label;
                data.ApplyModifiedPropertiesWithoutUndo();
                view.RefreshCoins(1234);
                Assert.That(new SerializedObject(label).FindProperty("m_text").stringValue, Is.EqualTo("1234"));
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(label.gameObject);
            }
        }

        [Test]
        public void HeaderCoinLabel_IsWiredInTheScene()
        {
            WithHud((hud, tray) =>
            {
                NavigationView view = null;
                foreach (var root in hud.gameObject.scene.GetRootGameObjects()) { view = view != null ? view : root.GetComponentInChildren<NavigationView>(true); }
                Assert.That(view, Is.Not.Null);
                var wired = new SerializedObject(view).FindProperty("hudCoins").objectReferenceValue as Component;
                Assert.That(wired, Is.Not.Null);
                Assert.That(wired.transform.IsChildOf(hud.Find("036 CoinPill")), Is.True);
            });
        }

        private static float CentreBelowTop(RectTransform item)
        {
            Assert.That(item.anchorMin.y, Is.EqualTo(1), item.name);
            return -(item.anchoredPosition.y + (.5f - item.pivot.y) * item.sizeDelta.y);
        }

        private static float Left(RectTransform item, float width) =>
            item.anchorMin.x * width + item.anchoredPosition.x - item.pivot.x * item.sizeDelta.x;

        private static RectTransform[] Buttons(Transform hud)
        {
            var names = new[] { "UndoButton", "029 Freeze", "029 Crane", "029 Solve" };
            var buttons = new RectTransform[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                buttons[i] = (RectTransform)hud.Find(names[i]);
                Assert.That(buttons[i], Is.Not.Null, names[i]);
            }

            return buttons;
        }

        private static void WithHud(System.Action<Transform, RectTransform> check)
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
            bool opened = !scene.isLoaded;
            if (opened) { scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive); }
            try
            {
                BoosterHud hud = null;
                foreach (var root in scene.GetRootGameObjects()) { hud = hud != null ? hud : root.GetComponentInChildren<BoosterHud>(true); }
                Assert.That(hud, Is.Not.Null);
                var tray = (RectTransform)hud.transform.Find("036 Booster Tray");
                Assert.That(tray, Is.Not.Null, "thiếu khay trong scene");
                check(hud.transform, tray);
            }
            finally
            {
                if (opened) { EditorSceneManager.CloseScene(scene, true); }
            }
        }
    }
}
