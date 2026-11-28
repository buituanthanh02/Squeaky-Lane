using System;
using System.IO;
using System.Text;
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
    // 029: dựng lớp đóng băng giờ từ bộ hình ĐÃ DUYỆT (Logs/029-art/frost, phiếu 029-c).
    // Chạy sau '029 UI/Build Boosters'. Dựng lại toàn bộ phần con của lớp băng mỗi lần chạy.
    public static class FrostArtTools
    {
        private const string Draft = "Logs/029-art/frost/";
        private const string Art = UiArt + "/Frost/";
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        private const string FeelPath = "Assets/_Project/Config/FeelConfig.asset";
        private const string BackName = "029 Frost Back";

        private static readonly string[] Names =
        {
            "frost_screen", "frost_corner", "icicles", "snow_a", "snow_b", "snow_c", "snow_dot", "ice_clock",
            "frost_pill", "frost_bar_back", "frost_bar_fill",
        };

        // Biên 9 mảnh theo thứ tự trái, dưới, phải, trên (phiếu 029-c).
        public static Vector4 Border(string name)
        {
            if (name == "frost_pill") { return new Vector4(80, 64, 80, 64); }
            return name.StartsWith("frost_bar_") ? new Vector4(28, 24, 28, 24) : Vector4.zero;
        }

        [MenuItem("Tools/Squeaky Lane/029 UI/Apply Frost Art")]
        public static void Apply()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null || nav.Boosters == null) { throw new InvalidOperationException("Chạy '029 UI/Build Boosters' trước."); }

            EnsureFolder(UiArt + "/Frost");
            foreach (var name in Names)
            {
                if (File.Exists(Art + name + ".png")) { continue; }
                if (!File.Exists(Draft + name + ".png")) { throw new InvalidOperationException("Thiếu hình nháp " + Draft + name + ".png"); }
                File.Copy(Draft + name + ".png", Art + name + ".png");
            }

            AssetDatabase.Refresh();
            foreach (var name in Names) { Import(name); }

            var report = new StringBuilder();
            Dress(nav, name => RequireAsset<Sprite>(Art + name + ".png"), report);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 029 · Apply Frost Art · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n\n" + report);
            Debug.Log("029: đã dựng lớp đóng băng.");
        }

        // Dùng được cả trong Play (xem thử với hình nạp tạm, không lưu) lẫn trong menu.
        public static FrostView Dress(NavigationView nav, Func<string, Sprite> load, StringBuilder report)
        {
            var hud = nav.Boosters;
            var playing = (RectTransform)hud.transform;
            var front = (RectTransform)playing.Find("029 Frost");
            var clock = (RectTransform)playing.Find("013 ClockPill");
            var levelPill = (RectTransform)playing.Find("013 LevelPill");
            if (front == null || clock == null || levelPill == null) { throw new InvalidOperationException("Thiếu object HUD cho lớp băng."); }

            Remove(front.Find("Phủ băng"));
            Remove(front.Find("Giây"));
            Remove(front.Find("Mũ đồng hồ"));
            Remove(front.Find("Thẻ"));
            Remove(playing.Find(BackName));

            // Viền băng và tuyết nằm dưới mọi nút HUD.
            var behind = Empty(playing, BackName);
            behind.SetAsFirstSibling();
            Stretch(behind);
            var screen = Picture(behind, "Viền", load("frost_screen"));
            Stretch(screen);
            var icicles = Picture(behind, "Nhũ đá", load("icicles"));
            icicles.anchorMin = new Vector2(0, 1);
            icicles.anchorMax = Vector2.one;
            icicles.pivot = new Vector2(.5f, 1);
            icicles.sizeDelta = new Vector2(0, 220);
            var snow = Empty(behind, "Tuyết");
            Stretch(snow);
            // Góc trên trái là hình gốc; ba góc còn lại lật quanh chính góc đó.
            var corners = new[]
            {
                Corner(behind, "Góc trên trái", load("frost_corner"), new Vector2(0, 1), new Vector3(1, 1, 1)),
                Corner(behind, "Góc trên phải", load("frost_corner"), new Vector2(1, 1), new Vector3(-1, 1, 1)),
                Corner(behind, "Góc dưới trái", load("frost_corner"), new Vector2(0, 0), new Vector3(1, -1, 1)),
                Corner(behind, "Góc dưới phải", load("frost_corner"), new Vector2(1, 0), new Vector3(-1, -1, 1)),
            };

            // Mũ băng ôm ô đồng hồ: cùng neo, nhô ra mỗi phía một chút.
            var cap = Picture(front, "Mũ đồng hồ", load("ice_clock"));
            cap.anchorMin = cap.anchorMax = cap.pivot = new Vector2(0, 1);
            cap.anchoredPosition = clock.anchoredPosition + new Vector2(-14, 10);
            cap.sizeDelta = clock.sizeDelta + new Vector2(22, 30);

            var pill = Picture(front, "Thẻ", load("frost_pill"));
            pill.anchorMin = pill.anchorMax = new Vector2(.5f, 1);
            pill.pivot = new Vector2(.5f, 1);
            pill.anchoredPosition = new Vector2(0, levelPill.anchoredPosition.y - levelPill.sizeDelta.y + 6);
            pill.sizeDelta = new Vector2(280, 86);
            Slice(pill, 2.2f);
            var template = playing.Find("013 LevelPill/LevelTitle").GetComponent<TMP_Text>();
            var words = (RectTransform)Object.Instantiate(template.gameObject, pill, false).transform;
            words.name = "Giây";
            words.anchorMin = words.anchorMax = words.pivot = new Vector2(.5f, .5f);
            words.anchoredPosition = new Vector2(0, 11);
            words.sizeDelta = new Vector2(240, 54);
            var text = words.GetComponent<TMP_Text>();
            text.text = "10s";
            text.enableAutoSizing = false;
            text.fontSize = 46;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            var bar = Picture(pill, "Thanh", load("frost_bar_back"));
            bar.anchorMin = bar.anchorMax = new Vector2(.5f, 0);
            bar.anchoredPosition = new Vector2(0, 22);
            bar.sizeDelta = new Vector2(210, 20);
            Slice(bar, 2.6f);
            var fill = Picture(bar, "Đầy", load("frost_bar_fill"));
            Stretch(fill);
            Slice(fill, 2.6f);

            var backGroup = behind.gameObject.AddComponent<CanvasGroup>();
            var view = front.GetComponent<FrostView>();
            if (view == null) { view = front.gameObject.AddComponent<FrostView>(); }
            view.Configure(front.GetComponent<CanvasGroup>(), backGroup, behind, corners, snow,
                new[] { load("snow_a"), load("snow_b"), load("snow_c") }, load("snow_dot"), text, fill,
                RequireAsset<FeelConfig>(FeelPath));
            // Băng chọn xe vẫn nằm trên cùng để chữ không bị thẻ đếm che.
            var aim = playing.Find("029 Aim");
            if (aim != null && front.GetSiblingIndex() > aim.GetSiblingIndex()) { front.SetSiblingIndex(aim.GetSiblingIndex()); }
            if (!Application.isPlaying)
            {
                var data = new SerializedObject(hud);
                data.FindProperty("frostText").objectReferenceValue = null;
                data.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(view);
            }

            hud.Use(view);
            report?.AppendLine("013 Playing/029 Frost · FrostView: mũ băng đồng hồ, thẻ đếm ngược; 029 Frost Back: viền, nhũ đá, bốn góc, tuyết");
            return view;
        }

        private static void Remove(Transform item)
        {
            if (item != null) { Object.DestroyImmediate(item.gameObject); }
        }

        private static RectTransform Corner(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector3 flip)
        {
            var item = Picture(parent, name, sprite);
            item.anchorMin = item.anchorMax = anchor;
            item.pivot = new Vector2(0, 1);
            item.anchoredPosition = Vector2.zero;
            item.sizeDelta = new Vector2(330, 330);
            item.localScale = flip;
            return item;
        }

        private static void Slice(RectTransform item, float density)
        {
            var image = item.GetComponent<Image>();
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = density;
        }

        private static RectTransform Empty(Transform parent, string name)
        {
            var item = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            item.gameObject.layer = parent.gameObject.layer;
            item.SetParent(parent, false);
            return item;
        }

        private static RectTransform Picture(Transform parent, string name, Sprite sprite)
        {
            var item = Empty(parent, name);
            var image = item.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return item;
        }

        private static void Stretch(RectTransform item)
        {
            item.anchorMin = Vector2.zero;
            item.anchorMax = Vector2.one;
            item.offsetMin = item.offsetMax = Vector2.zero;
        }

        private static void Import(string name)
        {
            var importer = AssetImporter.GetAtPath(Art + name + ".png") as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu hình " + name); }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = Border(name);
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = name == "frost_screen" || name == "icicles" ? 2048 : name == "frost_corner" ? 512 : 512;
            if (name.StartsWith("snow_")) { importer.maxTextureSize = 256; }
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }
    }
}
