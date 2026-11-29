using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Presentation;
using Object = UnityEngine.Object;

namespace SqueakyLane.EditorTools
{
    // 029: tab Cài đặt xếp theo kiểu một trang đầy màn (người làm chọn học bố cục Car Match, hình và màu của mình):
    // dải đầu trang có biển tiêu đề, ô công tắc, ô hướng dẫn, số bản ở cuối. Chỉ dựng một lần; đã có thì giữ nguyên
    // chỗ người làm chỉnh trong Scene. Chạy sau '028 UI/Build Menu Pages'.
    public static class SettingsPageTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        // Trang chủ (cha của trang Cài đặt) cao hơn safe area ngần này ở mỗi đầu.
        private const float Bleed = 170;
        private static readonly Color Page = new Color32(26, 108, 255, 255);
        private static readonly Color Band = new Color32(19, 82, 214, 255);
        private static readonly Color Line = new Color32(246, 221, 184, 255);

        [MenuItem("Tools/Squeaky Lane/029 UI/Build Settings Page")]
        public static void Build()
        {
            EditorAssets.RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var settings = new SerializedObject(nav).FindProperty("menuSettings").objectReferenceValue as CanvasGroup;
            if (settings == null) { throw new InvalidOperationException("NavigationView thiếu menuSettings."); }
            var panel = Child(settings.transform, "016 Panel");
            if (panel.Find("029 TopBand") != null)
            {
                Debug.Log("029: trang Cài đặt đã dựng, không đổi gì.");
                return;
            }

            // Trang giãn kín safe area.
            panel.anchorMin = Vector2.zero;
            panel.anchorMax = Vector2.one;
            panel.offsetMin = new Vector2(0, Bleed);
            panel.offsetMax = new Vector2(0, -Bleed);

            // Khung nổi cũ thành nền trang phẳng, tràn lên vùng tai thỏ và xuống đáy.
            var frame = Child(panel, "024 Frame");
            frame.anchorMin = Vector2.zero;
            frame.anchorMax = Vector2.one;
            frame.offsetMin = new Vector2(0, -Bleed);
            frame.offsetMax = new Vector2(0, Bleed);
            var page = frame.GetComponent<Image>();
            page.sprite = null;
            page.color = Page;
            EditorUtility.SetDirty(page);

            var band = Strip(panel, "029 TopBand", Band, Bleed, -150);
            var line = Strip(panel, "029 TopLine", Line, -150, -160);
            band.SetSiblingIndex(frame.GetSiblingIndex() + 1);
            line.SetSiblingIndex(band.GetSiblingIndex() + 1);

            Top(Child(panel, "021 HeaderTab"), 0, -20);
            Top(Child(panel, "016 Header"), 0, -70);

            var box = Child(panel, "021 ToggleBox");
            Top(box, 0, -330);
            box.sizeDelta = new Vector2(860, 420);
            foreach (var (name, x) in new[] { ("016 SoundToggle", -200f), ("016 HapticsToggle", 200f) })
            {
                var toggle = Child(panel, name);
                Top(toggle, x, -390);
                toggle.localScale = new Vector3(1.2f, 1.2f, 1);
            }

            var replay = Child(panel, "019 ReplayTutorial");
            var help = (RectTransform)Object.Instantiate(box.gameObject, panel, false).transform;
            help.name = "029 HelpBox";
            help.SetSiblingIndex(replay.GetSiblingIndex());
            Top(help, 0, -800);
            help.sizeDelta = new Vector2(860, 400);

            var header = Child(panel, "016 Header").GetComponent<TMP_Text>();
            var title = new GameObject("029 HelpTitle", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            title.gameObject.layer = panel.gameObject.layer;
            title.rectTransform.SetParent(panel, false);
            title.rectTransform.SetSiblingIndex(replay.GetSiblingIndex());
            title.rectTransform.anchorMin = title.rectTransform.anchorMax = title.rectTransform.pivot = new Vector2(.5f, 1);
            title.rectTransform.sizeDelta = new Vector2(760, 90);
            title.rectTransform.anchoredPosition = new Vector2(0, -835);
            title.font = header.font;
            title.fontSharedMaterial = header.fontSharedMaterial;
            title.fontSize = 58;
            title.alignment = TextAlignmentOptions.Center;
            title.text = "Hướng dẫn";
            title.raycastTarget = false;

            Top(replay, 0, -960);

            var version = Child(panel, "028 Version");
            version.anchoredPosition = new Vector2(0, 420);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 029 · Build Settings Page · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                "\n\n016 MenuSettings/016 Panel: neo (0,04; 0,205)–(0,96; 0,84) → kín safe area (offset ±170)." +
                "\n024 Frame: giãn kín màn; Image.sprite panel_blue → không; màu trắng → (26, 108, 255)." +
                "\nThêm 029 TopBand, 029 TopLine, 029 HelpBox (nhân bản ToggleBox), 029 HelpTitle \"Hướng dẫn\"." +
                "\n021 HeaderTab y 112 → -20; 016 Header y 62 → -70; 021 ToggleBox y -190 → -330, cỡ 780×340 → 860×420." +
                "\n016 SoundToggle, 016 HapticsToggle: (∓190, -238) → (∓200, -390), scale 1 → 1,2." +
                "\n019 ReplayTutorial y -640 → -960; 028 Version y 80 → 420.\n");
            Debug.Log("029: đã xếp lại trang Cài đặt.");
        }

        // Dải ngang hết bề rộng, tính từ mép trên safe area: từ `from` xuống `to`.
        private static RectTransform Strip(Transform parent, string name, Color color, float from, float to)
        {
            var image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
            image.gameObject.layer = parent.gameObject.layer;
            var rect = image.rectTransform;
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(0, to);
            rect.offsetMax = new Vector2(0, from);
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        private static void Top(RectTransform rect, float x, float y)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1);
            rect.anchoredPosition = new Vector2(x, y);
        }

        private static RectTransform Child(Transform parent, string path)
        {
            var found = parent.Find(path) as RectTransform;
            if (found == null) { throw new InvalidOperationException("Thiếu " + parent.name + "/" + path); }
            return found;
        }
    }
}
