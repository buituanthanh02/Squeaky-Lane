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
    // 029: nút "Xem lại hướng dẫn": chữ to có viền xanh rêu và bóng đổ, thêm biểu tượng quyển sách bên trái,
    // cả cụm canh giữa nút. Hình biểu tượng do tools/make-settings-art.py vẽ. Chạy lại được.
    public static class SettingsButtonTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        private const string Fonts = "Assets/_Project/Art/UI/Fonts/";
        private const string IconPath = "Assets/_Project/Art/UI/Buttons/ic_guide.png";
        private static readonly Vector2 ButtonSize = new Vector2(760, 184);
        private const float TextSize = 62, IconSize = 112, Gap = 22;
        private static readonly Color Ink = new Color32(4, 38, 8, 255);

        [MenuItem("Tools/Squeaky Lane/029 UI/Style Help Button")]
        public static void Apply()
        {
            EditorAssets.RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var settings = new SerializedObject(nav).FindProperty("menuSettings").objectReferenceValue as CanvasGroup;
            if (settings == null) { throw new InvalidOperationException("NavigationView thiếu menuSettings."); }
            var button = settings.transform.Find("016 Panel/019 ReplayTutorial") as RectTransform;
            var label = button != null ? button.Find("Label")?.GetComponent<TMP_Text>() : null;
            if (label == null) { throw new InvalidOperationException("Thiếu 019 ReplayTutorial/Label."); }

            var material = TextMaterial(label.font);
            var sprite = Icon();
            button.sizeDelta = ButtonSize;

            label.fontSharedMaterial = material;
            label.fontSize = TextSize;
            label.enableAutoSizing = false;
            label.enableWordWrapping = false;
            label.alignment = TextAlignmentOptions.Center;
            float text = label.GetPreferredValues(label.text).x;
            // Chữ dời sang phải nửa phần biểu tượng chiếm, để cả cụm nằm giữa nút.
            var rect = label.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(text + 10, ButtonSize.y - 24);
            rect.anchoredPosition = new Vector2((IconSize + Gap) * .5f, 6);

            var existing = button.Find("029 Icon") as RectTransform;
            if (existing == null)
            {
                existing = new GameObject("029 Icon", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
                existing.gameObject.layer = button.gameObject.layer;
                existing.SetParent(button, false);
            }

            existing.anchorMin = existing.anchorMax = existing.pivot = new Vector2(.5f, .5f);
            existing.sizeDelta = Vector2.one * IconSize;
            existing.anchoredPosition = new Vector2(-(text + Gap) * .5f, 8);
            var image = existing.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;

            EditorUtility.SetDirty(label);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 029 · Style Help Button · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                "\n\n019 ReplayTutorial: cỡ 716×170 → " + ButtonSize.x + "×" + ButtonSize.y + "; thêm 029 Icon (ic_guide, " + IconSize + ")." +
                "\nLabel: material HudOutline → ButtonGreenText, cỡ chữ 44 → " + TextSize + ", neo giãn → giữa nút, lệch phải nhường biểu tượng.\n");
            Debug.Log("029: đã đổi nút Xem lại hướng dẫn.");
        }

        // Bản sao của HudOutline: viền cùng tông nút và một bóng đổ xuống dưới.
        private static Material TextMaterial(TMP_FontAsset font)
        {
            const string name = "ButtonGreenText";
            var material = AssetDatabase.LoadAssetAtPath<Material>(Fonts + name + ".mat");
            if (material == null)
            {
                var source = AssetDatabase.LoadAssetAtPath<Material>(Fonts + "HudOutline.mat");
                if (source == null || font == null) { throw new InvalidOperationException("Thiếu material HudOutline."); }
                material = new Material(source) { name = name };
                AssetDatabase.CreateAsset(material, Fonts + name + ".mat");
            }

            material.SetColor("_OutlineColor", Ink);
            material.SetFloat("_OutlineWidth", .3f);
            material.SetFloat("_FaceDilate", .2f);
            material.EnableKeyword("UNDERLAY_ON");
            material.SetColor("_UnderlayColor", Ink);
            material.SetFloat("_UnderlayOffsetX", 0);
            material.SetFloat("_UnderlayOffsetY", -.6f);
            material.SetFloat("_UnderlayDilate", .4f);
            material.SetFloat("_UnderlaySoftness", .02f);
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
            return material;
        }

        private static Sprite Icon()
        {
            var importer = AssetImporter.GetAtPath(IconPath) as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu " + IconPath + ": chạy python tools/make-settings-art.py."); }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(IconPath);
            if (sprite == null) { throw new InvalidOperationException("Không đọc được sprite " + IconPath); }
            return sprite;
        }
    }
}
