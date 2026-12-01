using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Presentation;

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
