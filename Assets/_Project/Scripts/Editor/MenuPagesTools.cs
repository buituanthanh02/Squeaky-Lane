using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Presentation;
using static SqueakyLane.EditorTools.EditorAssets;
using Object = UnityEngine.Object;

namespace SqueakyLane.EditorTools
{
    // 028: biến main menu thành ba trang trượt ngang; Cài đặt thành trang kín màn; thanh tab đứng yên trên mọi trang.
    // Chỉ chạy một lần trên bố cục hiện có (đã có MenuPager thì không đổi gì). Chạy sau các menu '016', '021', '023', '027 UI'.
    public static class MenuPagesTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";

        [MenuItem("Tools/Squeaky Lane/028 UI/Build Menu Pages")]
        public static void Build()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var data = new SerializedObject(nav);
            var menu = Group(data, "mainMenu");
            var levels = Group(data, "levelSelect");
            var settings = Group(data, "menuSettings");
            if (menu.GetComponent<MenuPager>() != null)
            {
                if (!EnsureSky(menu, menu.GetComponent<MenuPager>()))
                {
                    Debug.Log("028: menu đã là ba trang, không đổi gì.");
                    return;
                }

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                File.AppendAllText(ReportPath, "\n## 028 · Build Menu Pages (nền trời) · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                    "\n\n016 MainMenu: thêm 028 Sky (dưới cùng, trượt theo trang chủ) che dải hở phía trên tranh.\n");
                Debug.Log("028: đã thêm nền trời cho trang chủ.");
                return;
            }

            var theme = RequireAsset<UiTheme>(UiThemePath);
            var pager = menu.gameObject.AddComponent<MenuPager>();
            var bar = Child(menu, "016 NavBar");

            SettingsPage(settings, levels, theme);

            // Thanh tab vẽ trên trang Cài đặt, dưới lớp xu bay.
            bar.SetSiblingIndex(settings.GetSiblingIndex());
            // Danh sách màn nhường đáy cho thanh tab; nút nhà riêng không còn cần.
            var list = Child(levels, "LevelScroll");
            list.anchorMin = new Vector2(list.anchorMin.x, .165f);
            Child(levels, "016 HomeButton").gameObject.SetActive(false);

            var fields = new SerializedObject(pager);
            var pages = fields.FindProperty("pages");
            pages.arraySize = MenuPager.Count;
            Items(pages, MenuPager.Levels, levels);
            Items(pages, MenuPager.Home, new[] { "016 HeroFloor", "021 Logo", "016 PlayButton", "023 Avatar", "023 CoinPill", "023 LivesPill" }
                .Select(name => Child(menu, name)).ToArray());
            Items(pages, MenuPager.Settings, settings);
            var tabs = new[] { "016 TabLevels", "016 TabHome", "016 TabSettings" }.Select(name => Child(bar, name)).ToArray();
            var list2 = fields.FindProperty("tabs");
            list2.arraySize = tabs.Length;
            for (int i = 0; i < tabs.Length; i++)
            {
                list2.GetArrayElementAtIndex(i).objectReferenceValue = tabs[i];
                var button = tabs[i].GetComponent<Button>();
                button.interactable = true;
                button.transition = Selectable.Transition.None;
                EditorUtility.SetDirty(button);
            }

            fields.ApplyModifiedPropertiesWithoutUndo();

            foreach (var target in new[] { menu, levels, list })
            {
                var drag = target.gameObject.AddComponent<PagerDrag>();
                var one = new SerializedObject(drag);
                one.FindProperty("pager").objectReferenceValue = pager;
                one.ApplyModifiedPropertiesWithoutUndo();
            }

            data.FindProperty("pager").objectReferenceValue = pager;
            data.FindProperty("menuHomeButton").objectReferenceValue = tabs[MenuPager.Home].GetComponent<Button>();
            data.ApplyModifiedPropertiesWithoutUndo();
            EnsureSky(menu, pager);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 028 · Build Menu Pages · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                "\n\n016 MainMenu: MenuPager, PagerDrag; 016 NavBar lên trên 016 MenuSettings; ba tab bấm được." +
                "\n016 MenuSettings: thêm 028 Backdrop, tắt 016 Dim và 016 Panel/016 Close; 016 Panel giãn neo (0,04; 0,205)–(0,96; 0,84); ToggleBox, hai công tắc, nút Xem lại hướng dẫn xếp lại; thêm 028 Version." +
                "\nLevelSelect: PagerDrag (cả LevelScroll); LevelScroll anchorMin.y 0,165; tắt 016 HomeButton. NavigationView.pager, menuHomeButton gán.\n");
            Debug.Log("028: đã dựng menu ba trang.");
        }

        // Tranh trang chủ đặt thấp hơn mép trên: lót một nền cùng màu trời để không hở dải trên cùng.
        private static bool EnsureSky(RectTransform menu, MenuPager pager)
        {
            if (menu.Find("028 Sky") != null) { return false; }
            var sky = new GameObject("028 Sky", typeof(RectTransform)).AddComponent<Image>();
            sky.gameObject.layer = menu.gameObject.layer;
            var rect = sky.rectTransform;
            rect.SetParent(menu, false);
            rect.SetAsFirstSibling();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            sky.color = new Color32(66, 166, 252, 255);
            sky.raycastTarget = false;

            var fields = new SerializedObject(pager);
            var items = fields.FindProperty("pages").GetArrayElementAtIndex(MenuPager.Home).FindPropertyRelative("items");
            // Phần tử đầu của trang chủ giữ nguyên chỗ; nền thêm vào cuối danh sách.
            items.arraySize++;
            items.GetArrayElementAtIndex(items.arraySize - 1).objectReferenceValue = rect;
            fields.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        // Cài đặt thành một trang: nền riêng, khung lớn, không X và không chạm ra ngoài để đóng.
        private static void SettingsPage(RectTransform settings, RectTransform levels, UiTheme theme)
        {
            var source = Child(levels, "016 Backdrop");
            var backdrop = (RectTransform)Object.Instantiate(source.gameObject, settings, false).transform;
            backdrop.name = "028 Backdrop";
            backdrop.SetAsFirstSibling();
            backdrop.anchorMin = Vector2.zero;
            backdrop.anchorMax = Vector2.one;
            backdrop.offsetMin = backdrop.offsetMax = Vector2.zero;
            foreach (var image in backdrop.GetComponentsInChildren<Image>(true)) { image.raycastTarget = false; }
            // Nền chặn chạm xuống trang phía dưới và là chỗ bắt đầu cú vuốt.
            Child(backdrop, "016 HeroFloor").GetComponent<Image>().raycastTarget = true;

            Child(settings, "016 Dim").gameObject.SetActive(false);
            var panel = Child(settings, "016 Panel");
            panel.anchorMin = new Vector2(.04f, .205f);
            panel.anchorMax = new Vector2(.96f, .84f);
            panel.offsetMin = panel.offsetMax = Vector2.zero;
            Child(panel, "016 Close").gameObject.SetActive(false);

            var box = Child(panel, "021 ToggleBox");
            box.anchoredPosition = new Vector2(0, -190);
            box.sizeDelta = new Vector2(780, 340);
            Child(panel, "016 SoundToggle").anchoredPosition = new Vector2(-190, -238);
            Child(panel, "016 HapticsToggle").anchoredPosition = new Vector2(190, -238);
            var replay = Child(panel, "019 ReplayTutorial");
            replay.anchoredPosition = new Vector2(0, -640);
            replay.sizeDelta = new Vector2(716, 170);

            var version = new GameObject("028 Version", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            version.gameObject.layer = panel.gameObject.layer;
            version.rectTransform.SetParent(panel, false);
            version.rectTransform.anchorMin = version.rectTransform.anchorMax = new Vector2(.5f, 0);
            version.rectTransform.anchoredPosition = new Vector2(0, 80);
            version.rectTransform.sizeDelta = new Vector2(760, 70);
            version.font = theme.TitleFont;
            version.fontSharedMaterial = theme.HudOutline;
            version.text = "Squeaky Lane · bản " + PlayerSettings.bundleVersion;
            version.fontSize = 44;
            version.alignment = TextAlignmentOptions.Center;
            version.raycastTarget = false;
        }

        private static void Items(SerializedProperty pages, int index, params RectTransform[] items)
        {
            var list = pages.GetArrayElementAtIndex(index).FindPropertyRelative("items");
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) { list.GetArrayElementAtIndex(i).objectReferenceValue = items[i]; }
        }

        private static RectTransform Group(SerializedObject data, string field)
        {
            var group = data.FindProperty(field).objectReferenceValue as CanvasGroup;
            if (group == null) { throw new InvalidOperationException("NavigationView thiếu " + field); }
            return (RectTransform)group.transform;
        }

        private static RectTransform Child(Transform parent, string path)
        {
            var found = parent.Find(path) as RectTransform;
            if (found == null) { throw new InvalidOperationException("Thiếu " + parent.name + "/" + path); }
            return found;
        }
    }
}
