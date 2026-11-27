using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;
using static SqueakyLane.EditorTools.EditorAssets;
using Object = UnityEngine.Object;

namespace SqueakyLane.EditorTools
{
    // 026: đặt con dấu kỷ lục thành object thật trên thẻ Thắng và thẻ Thất bại (dùng cả khi hết giờ), rồi gán dây.
    // Chỉ tạo cái còn thiếu: dấu đã có thì không đụng vị trí, cỡ hay hình.
    public static class RecordStampTools
    {
        public const string StampName = "025 Record Stamp";
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const int Sparks = 8;
        // Số lúc TẠO MỚI; sau đó chỉnh thẳng trong Scene.
        private const float Height = 230;
        private static readonly Vector2 Corner = new Vector2(-62, 30);

        [MenuItem("Tools/Squeaky Lane/026 UI/Create Record Stamp")]
        public static void Create()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            var combo = Object.FindObjectOfType<ComboFeedback>(true);
            if (nav == null || combo == null) { throw new InvalidOperationException("Thiếu NavigationView hoặc ComboFeedback."); }
            Wire(nav, combo);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText("docs/handoff/021-scene-changes.md", "\n## 026 · Create Record Stamp · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                "\n\nThẻ Thắng và thẻ Thất bại: object " + StampName + " + ComboSummary đã gán. Thẻ Hết giờ cũ: gỡ ComboSummary. " +
                "ComboFeedback.lostSummary → thẻ Thất bại. NavigationView.failedMessage gán.\n");
            Debug.Log("026: con dấu kỷ lục đã nằm trong scene.");
        }

        public static void Wire(NavigationView nav, ComboFeedback combo)
        {
            var theme = RequireAsset<UiTheme>(UiThemePath);
            var feel = RequireAsset<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
            var data = new SerializedObject(nav);
            var safeArea = (RectTransform)data.FindProperty("safeAreaRoot").objectReferenceValue;
            var won = Card(data, "won", "013 Card");
            var failed = Card(data, "failedDialog", "024 Card");
            var wonSummary = Ensure(won, theme, feel, safeArea);
            var failedSummary = Ensure(failed, theme, feel, safeArea);

            // Thẻ "Hết giờ" cũ không còn được mở: bỏ component để khỏi nhầm.
            var lost = (CanvasGroup)data.FindProperty("lost").objectReferenceValue;
            var old = lost != null ? lost.GetComponentInChildren<ComboSummary>(true) : null;
            if (old != null) { Object.DestroyImmediate(old); }

            var message = failed.Find("Inset/Thất bại");
            if (message == null) { throw new InvalidOperationException("Thiếu dòng chữ trong hộp Thất bại; chạy menu 024 trước."); }
            data.Update();
            data.FindProperty("failedMessage").objectReferenceValue = message.GetComponent<TMP_Text>();
            data.ApplyModifiedPropertiesWithoutUndo();

            var wiring = new SerializedObject(combo);
            wiring.FindProperty("wonSummary").objectReferenceValue = wonSummary;
            wiring.FindProperty("lostSummary").objectReferenceValue = failedSummary;
            wiring.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RectTransform Card(SerializedObject data, string field, string name)
        {
            var group = data.FindProperty(field).objectReferenceValue as CanvasGroup;
            var card = group != null ? group.transform.Find(name) as RectTransform : null;
            if (card == null) { throw new InvalidOperationException("Thiếu thẻ " + name + " của " + field + "."); }
            return card;
        }

        private static ComboSummary Ensure(RectTransform card, UiTheme theme, FeelConfig feel, RectTransform shakeRoot)
        {
            var summary = card.GetComponent<ComboSummary>();
            if (summary == null) { summary = card.gameObject.AddComponent<ComboSummary>(); }
            var stamp = card.Find(StampName) as RectTransform;
            if (stamp == null) { stamp = Build(card, theme, feel); }

            var data = new SerializedObject(summary);
            data.FindProperty("stamp").objectReferenceValue = stamp;
            data.FindProperty("glow").objectReferenceValue = Part(stamp, "Quầng");
            data.FindProperty("ring").objectReferenceValue = Part(stamp, "Vòng đập");
            data.FindProperty("badge").objectReferenceValue = Part(stamp, "Dấu");
            var list = data.FindProperty("sparks");
            list.arraySize = Sparks;
            for (int i = 0; i < Sparks; i++) { list.GetArrayElementAtIndex(i).objectReferenceValue = Part(stamp, "Sao " + i); }
            data.FindProperty("shakeRoot").objectReferenceValue = shakeRoot;
            data.ApplyModifiedPropertiesWithoutUndo();
            return summary;
        }

        private static Image Part(Transform stamp, string name)
        {
            var found = stamp.Find(name);
            if (found == null) { throw new InvalidOperationException(StampName + " thiếu '" + name + "'."); }
            return found.GetComponent<Image>();
        }

        private static RectTransform Build(RectTransform card, UiTheme theme, FeelConfig feel)
        {
            var art = theme.RecordBadge;
            var size = new Vector2(Height * (art != null ? art.rect.width / art.rect.height : 1), Height);
            var stamp = Node(card, StampName, size);
            stamp.anchorMin = stamp.anchorMax = new Vector2(1, 0);
            stamp.anchoredPosition = Corner;
            // Không để Layout nào xếp lại con dấu.
            stamp.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            stamp.SetAsLastSibling();

            var glow = Picture(stamp, "Quầng", theme.ComboBurst, Vector2.one * Height * 1.5f);
            glow.color = theme.ComboBurstColor;
            Picture(stamp, "Vòng đập", theme.ComboRing, Vector2.one * Height).enabled = false;
            var badge = Picture(stamp, "Dấu", art, size);
            badge.preserveAspect = true;
            badge.rectTransform.localRotation = Quaternion.Euler(0, 0, feel.RecordTiltDegrees);
            for (int i = 0; i < Sparks; i++)
            {
                var spark = Picture(stamp, "Sao " + i, theme.ComboSpark, Vector2.one * Height * .12f);
                float angle = (i + .5f) / Sparks * Mathf.PI * 2;
                spark.rectTransform.anchoredPosition = new Vector2(Mathf.Cos(angle) * Height * .75f, Mathf.Sin(angle) * Height * .5f);
                spark.enabled = false;
            }

            return stamp;
        }

        private static RectTransform Node(Transform parent, string name, Vector2 size)
        {
            var item = new GameObject(name, typeof(RectTransform));
            item.layer = parent.gameObject.layer;
            var rect = (RectTransform)item.transform;
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            return rect;
        }

        private static Image Picture(Transform parent, string name, Sprite sprite, Vector2 size)
        {
            var image = Node(parent, name, size).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }
    }
}
