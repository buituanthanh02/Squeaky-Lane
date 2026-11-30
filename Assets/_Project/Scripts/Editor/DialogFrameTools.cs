using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Presentation;

namespace SqueakyLane.EditorTools
{
    // 030: đưa khung và nền bảng mới (phiếu 030-a) vào Play.unity, gắn hình nút đang giữ (030-c) nếu đã có.
    // Chạy lại được: lớp đã có thì chỉ gán lại hình và vị trí.
    public static class DialogFrameTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string ThemePath = "Assets/_Project/Config/UiTheme.asset";
        private const string Frames = "Assets/_Project/Art/UI/Frames030/";
        private const string Downs = "Assets/_Project/Art/UI/Buttons030/";
        // Hình vẽ theo màn rộng 1284 px; Canvas tham chiếu phóng 1,3116 lần.
        private const float PixelsPerUnit = 1.3116f;
        private static readonly string[] Themes = { "blue", "red", "purple" };

        private struct Dialog
        {
            public string Card, Frame, Ribbon, Header;
            public float Glow;
            public bool Won;
        }

        // Một nút cho cả đợt 030: viền xe, rồi khung bảng và hình nút đang giữ.
        [MenuItem("Tools/Squeaky Lane/030 Apply All")]
        public static void ApplyAll()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (EditorApplication.isPlaying || scene.path != ScenePath || scene.isDirty)
            {
                throw new InvalidOperationException("Mở Play.unity, không Play và lưu scene trước khi chạy.");
            }

            CarOutlineTools.Setup();
            Apply();
            MenuMotionTools.Apply();
            PlayPopTools.Apply();
            MenuBarsTools.Apply();
        }

        [MenuItem("Tools/Squeaky Lane/030 UI/Apply Dialog Frames")]
        public static void Apply()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (EditorApplication.isPlaying || scene.path != ScenePath || scene.isDirty)
            {
                throw new InvalidOperationException("Mở Play.unity, không Play và lưu scene trước khi chạy.");
            }

            ImportFrames();
            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>(ThemePath);
            var canvas = GameObject.Find("Canvas");
            var navigation = UnityEngine.Object.FindObjectOfType<NavigationView>(true);
            if (theme == null || canvas == null || navigation == null) { throw new InvalidOperationException("Thiếu UiTheme, Canvas hoặc NavigationView."); }
            var report = new StringBuilder("030 khung bảng:\n");
            var dialogs = new[]
            {
                new Dialog { Card = "Won/013 Card", Frame = "013 Frame", Ribbon = "013 Header/013 Skin", Header = "013 Header", Glow = 1, Won = true },
                new Dialog { Card = "Paused/013 Card", Frame = "013 Frame", Ribbon = "013 Header/013 Skin", Header = "013 Header", Glow = .45f },
                new Dialog { Card = "024 Stuck/024 Card", Frame = "Frame", Ribbon = "Header", Header = "Header", Glow = .45f },
                new Dialog { Card = "024 Failed/024 Card", Frame = "Frame", Ribbon = "Header", Header = "Header", Glow = .45f },
                new Dialog { Card = "028 Confirm/028 Card", Frame = "Frame", Ribbon = "Header", Header = "Header", Glow = .45f },
                new Dialog { Card = "029 Booster Dialogs/Unlock/Card", Frame = "Frame", Ribbon = "Header", Header = "Header", Glow = .6f },
                new Dialog { Card = "029 Booster Dialogs/Buy/Card", Frame = "Frame", Ribbon = "Header", Header = "Header", Glow = .6f },
            };
            foreach (var dialog in dialogs) { Dress(canvas.transform, dialog, navigation, report); }

            // Nền sau bảng gần đen để bảng bật ra (dự án dùng không gian màu Linear nên alpha phải cao).
            var shade = new Color(.02f, .015f, .05f, .965f);
            foreach (var path in new[]
            {
                "Won", "Paused", "024 Stuck/Dim", "024 Failed/Dim", "028 Confirm/Dim",
                "029 Booster Dialogs/Unlock/Dim", "029 Booster Dialogs/Buy/Dim"
            })
            {
                var image = Find(canvas.transform, path).GetComponent<Image>();
                if (image != null) { image.color = shade; EditorUtility.SetDirty(image); }
            }

            report.Append("Nền sau 7 bảng: alpha → 0,965.\n");
            var toggles = Find(canvas.transform, "Paused/013 Card/013 Body/013 Toggles").GetComponent<Image>();
            var inset = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/Frames/panel_inset.png");
            if (toggles != null && inset != null) { toggles.sprite = inset; EditorUtility.SetDirty(toggles); }
            PressedButtons(theme, canvas.transform, report);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log(report.ToString());
        }

        private static Transform Find(Transform canvas, string path)
        {
            var found = canvas.Find("UIRoot/SafeArea/" + path);
            if (found == null) { throw new InvalidOperationException("Không thấy " + path); }
            return found;
        }

        private static void Dress(Transform canvas, Dialog dialog, NavigationView navigation, StringBuilder report)
        {
            var card = (RectTransform)Find(canvas, dialog.Card);
            var frame = (RectTransform)card.Find(dialog.Frame);
            var ribbon = (RectTransform)card.Find(dialog.Ribbon);
            var header = (RectTransform)card.Find(dialog.Header);
            if (frame == null || ribbon == null || header == null) { throw new InvalidOperationException(dialog.Card + " thiếu khung hoặc ruy băng."); }
            float height = card.sizeDelta.y;

            var body = Layer(card, "030 Body", 0);
            Paint(body, "body030_blue", Image.Type.Sliced);
            Stretch(body.rectTransform);
            var floor = Layer(card, "030 Floor", 1);
            Paint(floor, "floor030_blue", Image.Type.Sliced);
            var floorRect = floor.rectTransform;
            floorRect.anchorMin = Vector2.zero;
            floorRect.anchorMax = new Vector2(1, 0);
            floorRect.pivot = new Vector2(.5f, 0);
            floorRect.anchoredPosition = Vector2.zero;
            floorRect.sizeDelta = new Vector2(0, Mathf.Round(.42f * height + 38 / PixelsPerUnit));
            var glow = Layer(card, "030 Glow", 2);
            Paint(glow, "glow030_blue", Image.Type.Simple);
            glow.color = new Color(1, 1, 1, dialog.Glow);
            var glowRect = glow.rectTransform;
            glowRect.anchorMin = glowRect.anchorMax = new Vector2(.5f, 1);
            glowRect.pivot = new Vector2(.5f, .5f);
            glowRect.anchoredPosition = new Vector2(0, -.48f * height);
            glowRect.sizeDelta = new Vector2(884 / 950f * card.sizeDelta.x, .61f * height);

            var edge = frame.GetComponent<Image>();
            Paint(edge, "frame030_blue", Image.Type.Sliced);
            Stretch(frame);
            frame.SetSiblingIndex(3);

            header.anchorMin = header.anchorMax = new Vector2(.5f, 1);
            header.pivot = new Vector2(.5f, .5f);
            header.anchoredPosition = new Vector2(0, -28);
            header.sizeDelta = new Vector2(.75f * card.sizeDelta.x, 205 / PixelsPerUnit);
            var band = ribbon.GetComponent<Image>();
            Paint(band, "ribbon030_blue", Image.Type.Sliced);
            if (ribbon != header) { Stretch(ribbon); }

            foreach (var item in new Component[] { body, floor, glow, edge, band, frame, header }) { EditorUtility.SetDirty(item); }
            report.Append(dialog.Card).Append(": thêm 030 Body/Floor/Glow, ").Append(dialog.Frame).Append(" → frame030 phủ đúng thẻ, ")
                .Append(dialog.Ribbon).Append(" → ribbon030.\n");
            if (!dialog.Won) { return; }

            var badge = Layer(card, "030 Badge", card.childCount);
            badge.raycastTarget = false;
            badge.preserveAspect = true;
            badge.enabled = false;
            var badgeRect = badge.rectTransform;
            badgeRect.anchorMin = badgeRect.anchorMax = new Vector2(.5f, 1);
            badgeRect.pivot = new Vector2(.5f, .5f);
            badgeRect.anchoredPosition = new Vector2(0, 108);
            badgeRect.sizeDelta = new Vector2(150, 150);

            var skin = card.GetComponent<DialogSkin>();
            if (skin == null) { skin = card.gameObject.AddComponent<DialogSkin>(); }
            var data = new SerializedObject(skin);
            var layers = data.FindProperty("layers");
            var targets = new[] { body, floor, glow, edge, band };
            var names = new[] { "body030_", "floor030_", "glow030_", "frame030_", "ribbon030_" };
            layers.arraySize = targets.Length;
            for (int i = 0; i < targets.Length; i++)
            {
                var layer = layers.GetArrayElementAtIndex(i);
                layer.FindPropertyRelative("target").objectReferenceValue = targets[i];
                var sprites = layer.FindPropertyRelative("sprites");
                sprites.arraySize = Themes.Length;
                for (int t = 0; t < Themes.Length; t++) { sprites.GetArrayElementAtIndex(t).objectReferenceValue = Load(Frames + names[i] + Themes[t]); }
            }

            data.FindProperty("badge").objectReferenceValue = badge;
            var badges = data.FindProperty("badges");
            badges.arraySize = 2;
            badges.GetArrayElementAtIndex(0).objectReferenceValue = Load("Assets/_Project/Art/UI/Booster/badge_hard");
            badges.GetArrayElementAtIndex(1).objectReferenceValue = Load("Assets/_Project/Art/UI/Booster/badge_super");
            data.ApplyModifiedPropertiesWithoutUndo();
            var nav = new SerializedObject(navigation);
            nav.FindProperty("wonSkin").objectReferenceValue = skin;
            nav.ApplyModifiedPropertiesWithoutUndo();
            report.Append("Won: thêm 030 Badge, DialogSkin; NavigationView.wonSkin.\n");
        }

        private static Image Layer(RectTransform card, string name, int sibling)
        {
            var found = card.Find(name);
            if (found == null)
            {
                var item = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
                item.layer = card.gameObject.layer;
                item.transform.SetParent(card, false);
                item.GetComponent<LayoutElement>().ignoreLayout = true;
                found = item.transform;
            }

            found.SetSiblingIndex(sibling);
            var image = found.GetComponent<Image>();
            image.raycastTarget = false;
            return image;
        }

        private static void Paint(Image image, string sprite, Image.Type type)
        {
            image.sprite = Load(Frames + sprite);
            image.type = type;
            image.color = Color.white;
            image.pixelsPerUnitMultiplier = PixelsPerUnit;
            image.fillCenter = true;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(.5f, .5f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static Sprite Load(string pathWithoutExtension)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(pathWithoutExtension + ".png");
            if (sprite == null) { throw new InvalidOperationException("Thiếu sprite " + pathWithoutExtension); }
            return sprite;
        }

        private static void ImportFrames()
        {
            foreach (var theme in Themes)
            {
                Import(Frames + "frame030_" + theme + ".png", new Vector4(166, 166, 166, 166), 100);
                Import(Frames + "body030_" + theme + ".png", new Vector4(166, 166, 166, 166), 100);
                Import(Frames + "floor030_" + theme + ".png", new Vector4(166, 166, 166, 0), 100);
                Import(Frames + "glow030_" + theme + ".png", Vector4.zero, 100);
                Import(Frames + "ribbon030_" + theme + ".png", new Vector4(140, 0, 140, 0), 100);
            }
        }

        private static void Import(string path, Vector4 border, float pixelsPerUnit)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu ảnh " + path); }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.spriteBorder = border;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        // Ghép mỗi hình "<tên>_down" với hình thường cùng tên, rồi gắn cho mọi nút đang dùng hình đó.
        private static void PressedButtons(UiTheme theme, Transform canvas, StringBuilder report)
        {
            if (!Directory.Exists(Downs)) { report.Append("Chưa có hình nút đang giữ, bỏ qua.\n"); return; }
            var pairs = new List<KeyValuePair<Sprite, Sprite>>();
            foreach (var file in Directory.GetFiles(Downs, "*_down.png"))
            {
                var path = file.Replace('\\', '/');
                var name = Path.GetFileNameWithoutExtension(path);
                name = name.Substring(0, name.Length - "_down".Length);
                Sprite normal = null;
                foreach (var folder in new[] { "Assets/_Project/Art/UI/Buttons/", "Assets/_Project/Art/UI/Booster/" })
                {
                    normal = normal != null ? normal : AssetDatabase.LoadAssetAtPath<Sprite>(folder + name + ".png");
                }

                if (normal == null) { continue; }
                Import(path, normal.border, normal.pixelsPerUnit);
                pairs.Add(new KeyValuePair<Sprite, Sprite>(normal, Load(path.Substring(0, path.Length - 4))));
            }

            var data = new SerializedObject(theme);
            var list = data.FindProperty("pressedSprites");
            list.arraySize = pairs.Count;
            for (int i = 0; i < pairs.Count; i++)
            {
                list.GetArrayElementAtIndex(i).FindPropertyRelative("normal").objectReferenceValue = pairs[i].Key;
                list.GetArrayElementAtIndex(i).FindPropertyRelative("down").objectReferenceValue = pairs[i].Value;
            }

            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(theme);
            int wired = 0;
            foreach (var button in canvas.GetComponentsInChildren<Button>(true))
            {
                var body = button.transform.Find("013 Body");
                var face = body != null ? body.GetComponent<Image>() : button.targetGraphic as Image;
                if (face == null) { face = button.GetComponent<Image>(); }
                if (face == null || theme.Pressed(face.sprite) == null && face.name != "016 PlayButton") { continue; }
                var press = button.GetComponent<UiButtonPress>();
                if (press == null) { press = button.gameObject.AddComponent<UiButtonPress>(); }
                // Nút đã có chữ gắn sẵn (có thể là cụm chữ và biểu tượng) thì giữ nguyên.
                var label = new SerializedObject(press).FindProperty("label").objectReferenceValue as RectTransform;
                var texts = button.GetComponentsInChildren<TMP_Text>(true);
                if (label == null && texts.Length > 0 && texts[0].transform != face.transform) { label = texts[0].rectTransform; }
                var more = new List<RectTransform>();
                if (label != null && button.name == "016 PlayButton")
                {
                    foreach (var text in texts) { if (text.rectTransform != label) { more.Add(text.rectTransform); } }
                }

                press.Configure(theme, label, face, more.ToArray());
                EditorUtility.SetDirty(press);
                wired++;
            }

            report.Append("Nút đang giữ: ").Append(pairs.Count).Append(" cặp hình, ").Append(wired).Append(" nút.\n");
        }
    }
}
