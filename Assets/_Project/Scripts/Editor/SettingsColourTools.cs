using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Presentation;
using Object = UnityEngine.Object;

namespace SqueakyLane.EditorTools
{
    // 029: bộ màu xanh đậm cho tab Cài đặt và bảng Tạm dừng (hình từ tools/make-settings-art.py): dải đầu sáng,
    // nền đậm, ô lõm đậm hơn, nút giữ nguyên nên nổi hẳn lên. Chỉ đổi hình và màu, không dời chỗ. Chạy lại được.
    public static class SettingsColourTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        private const string Frames = "Assets/_Project/Art/UI/Frames/";
        // Ô lõm bo tròn hơn khung gốc một mức.
        private const float BoxCorner = .65f;
        private static readonly Color Page = new Color32(27, 42, 109, 255);
        // Nền sau bảng Tạm dừng: đủ tối để bảng nổi lên (dự án dùng không gian màu Linear nên alpha phải cao).
        private static readonly Color Dim = new Color32(8, 10, 34, 224);

        [MenuItem("Tools/Squeaky Lane/029 UI/Apply Settings Colours")]
        public static void Apply()
        {
            EditorAssets.RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var data = new SerializedObject(nav);
            var settings = Child(Group(data, "menuSettings"), "016 Panel");
            if (settings.Find("029 TopBand") == null) { throw new InvalidOperationException("Chạy menu 029 UI/Build Settings Page trước."); }
            var dialog = Group(data, "paused");
            var pause = Child(dialog, "013 Card");

            var frame = Import("panel_navy", "panel_blue");
            var header = Import("panel_header_royal", "panel_header");
            var box = Import("panel_inset_navy", "panel_inset");
            var band = Import("settings_band", null);
            var shade = Import("settings_shade", null);

            Paint(Child(settings, "024 Frame"), null, Page, 1);
            Paint(Child(settings, "029 TopBand"), band, Color.white, 1);
            Paint(Child(settings, "021 HeaderTab"), header, Color.white, null);
            Paint(Child(settings, "021 ToggleBox"), box, Color.white, BoxCorner);
            Paint(Child(settings, "029 HelpBox"), box, Color.white, BoxCorner);
            if (settings.Find("029 TopShade") == null)
            {
                var line = Child(settings, "029 TopLine");
                var under = new GameObject("029 TopShade", typeof(RectTransform)).AddComponent<Image>();
                under.gameObject.layer = settings.gameObject.layer;
                var rect = under.rectTransform;
                rect.SetParent(settings, false);
                rect.SetSiblingIndex(line.GetSiblingIndex());
                rect.anchorMin = new Vector2(0, 1);
                rect.anchorMax = Vector2.one;
                rect.offsetMin = new Vector2(0, line.offsetMin.y - 44);
                rect.offsetMax = new Vector2(0, line.offsetMin.y);
                under.sprite = shade;
                under.raycastTarget = false;
            }

            Paint((RectTransform)dialog, null, Dim, null);
            Paint(Child(pause, "013 Frame"), frame, Color.white, null);
            Paint(Child(pause, "013 Header/013 Skin"), header, Color.white, null);
            Paint(Child(pause, "013 Body/013 Toggles"), box, Color.white, BoxCorner);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 029 · Apply Settings Colours · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                "\n\n016 MenuSettings/016 Panel: 024 Frame màu (26, 108, 255) → (27, 42, 109); 029 TopBand → settings_band; thêm 029 TopShade;" +
                " 021 HeaderTab panel_header → panel_header_royal; 021 ToggleBox, 029 HelpBox panel_inset → panel_inset_navy, pixelsPerUnitMultiplier 1 → 0,65." +
                "\nPaused: màu nền sau bảng (15, 8, 41, 153) → (8, 10, 34, 224)." +
                "\nPaused/013 Card: 013 Frame panel_blue → panel_navy; 013 Header/013 Skin panel_header → panel_header_royal;" +
                " 013 Body/013 Toggles panel_inset → panel_inset_navy, pixelsPerUnitMultiplier 1 → 0,65.\n");
            Debug.Log("029: đã đổi màu Cài đặt và Tạm dừng.");
        }

        private static void Paint(RectTransform target, Sprite sprite, Color colour, float? corner)
        {
            var image = target.GetComponent<Image>();
            if (image == null) { throw new InvalidOperationException(target.name + " không có Image."); }
            image.sprite = sprite;
            image.color = colour;
            if (corner.HasValue) { image.pixelsPerUnitMultiplier = corner.Value; }
            EditorUtility.SetDirty(image);
        }

        // Importer chép viền cắt 9 mảnh và cách nén từ hình gốc cùng cỡ; dải màu thì không cần viền.
        private static Sprite Import(string name, string like)
        {
            string path = Frames + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu " + path + ": chạy python tools/make-settings-art.py."); }
            if (like != null)
            {
                var source = AssetImporter.GetAtPath(Frames + like + ".png") as TextureImporter;
                if (source == null) { throw new InvalidOperationException("Thiếu hình gốc " + like); }
                var copy = new TextureImporterSettings();
                source.ReadTextureSettings(copy);
                importer.SetTextureSettings(copy);
                importer.SetPlatformTextureSettings(source.GetDefaultPlatformTextureSettings());
                importer.textureCompression = source.textureCompression;
            }
            else
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
            }

            importer.SaveAndReimport();
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) { throw new InvalidOperationException("Không đọc được sprite " + path); }
            return sprite;
        }

        private static Transform Group(SerializedObject data, string field)
        {
            var group = data.FindProperty(field).objectReferenceValue as CanvasGroup;
            if (group == null) { throw new InvalidOperationException("NavigationView thiếu " + field); }
            return group.transform;
        }

        private static RectTransform Child(Transform parent, string path)
        {
            var found = parent.Find(path) as RectTransform;
            if (found == null) { throw new InvalidOperationException("Thiếu " + parent.name + "/" + path); }
            return found;
        }
    }
}
