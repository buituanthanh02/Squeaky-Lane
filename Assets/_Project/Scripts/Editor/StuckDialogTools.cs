using System;
using System.IO;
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
    // 024: khung hộp thoại có bóng và vát cạnh cho mọi hộp, hộp "Kẹt xe" (xe khóc, Hoàn tác / Chơi lại) và hộp "Thất bại" (-1 tim).
    // Chạy lại được. Chạy SAU '021 UI/Apply Layout', '023 UI/Build Reward' và '023 UI/Settings Popup' (các menu đó gán khung cũ).
    public static class StuckDialogTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string StuckArt = UiArt + "/Stuck/";
        private const string FrameArt = UiArt + "/Frames/";
        private const string Library = UiArt + "/Library/";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        // Lề bóng đổ vẽ sẵn trong ảnh khung (phiếu 024-a): trái/phải, trên, dưới. Khung nới ra đúng chừng đó.
        private const float Side = 16, Top = 12, Bottom = 28;
        private const float CardWidth = 780;
        // Dải tiêu đề giữ đúng cao ảnh gốc để hai cạnh chéo không đổi độ dốc.
        private const float BannerHeight = 224;
        private static readonly Color32 Shade = new Color32(8, 12, 36, 232);

        private static Sprite panel, header, inset;

        [MenuItem("Tools/Squeaky Lane/024 UI/Build Stuck Dialogs")]
        public static void Build()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            var keep = KeepLayout.Capture(scene);
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var theme = RequireAsset<UiTheme>(UiThemePath);
            var data = new SerializedObject(nav);

            // Biên 9-slice theo phiếu 024-a, thứ tự Unity: trái, dưới, phải, trên.
            panel = Import(FrameArt + "panel_blue", new Vector4(88, 100, 88, 84));
            header = Import(FrameArt + "panel_header", new Vector4(140, 100, 140, 90));
            inset = Import(FrameArt + "panel_inset", new Vector4(48, 48, 48, 48));
            var car = Import(StuckArt + "car_cry_3d", Vector4.zero);
            var heart = Import(StuckArt + "heart_broken_3d", Vector4.zero);

            ApplyFrames(data);
            BuildStuck(data, theme, car, heart);
            BuildFailed(data, theme, heart);
            data.ApplyModifiedPropertiesWithoutUndo();

            keep.Restore();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 024 · Build Stuck Dialogs · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                "\n\nPaused/Won/Lost 013 Frame và 013 Skin, Paused/013 Toggles, 016 MenuSettings, 016 Ribbon, LevelScroll: khung mới có bóng." +
                "\nSafeArea: thêm 024 Stuck, 024 Failed (sau Lost). NavigationView: gán stuckDialog, failedDialog, bốn nút và hai nhãn.\n");
            Debug.Log("024: đã dựng khung mới, hộp Kẹt xe và hộp Thất bại.");
        }

        private static void ApplyFrames(SerializedObject data)
        {
            foreach (var name in new[] { "paused", "won", "lost" })
            {
                var card = Child(Group(data, name), "013 Card");
                Framed(Child(card, "013 Frame"), panel);
                var title = Child(card, "013 Header");
                Banner(Child(title, "013 Skin"), title.sizeDelta.x);
            }

            Boxed(Child(Group(data, "paused"), "013 Card/013 Body/013 Toggles"));

            var settings = Child(Group(data, "menuSettings"), "016 Panel");
            Backed(settings);
            var tab = Child(settings, "021 HeaderTab");
            tab.sizeDelta = new Vector2(560 + Side * 2, BannerHeight);
            tab.anchoredPosition = new Vector2(0, 100 + Top);
            Sliced(Component<Image>(tab), header);
            Boxed(Child(settings, "021 ToggleBox"));

            var levels = Group(data, "levelSelect");
            Sliced(Child(levels, "016 Ribbon").GetComponent<Image>(), header);
            Backed(Child(levels, "LevelScroll"));
        }

        private static void BuildStuck(SerializedObject data, UiTheme theme, Sprite car, Sprite heart)
        {
            var card = Dialog(data, "024 Stuck", 1, new Vector2(CardWidth, 1100), out var group);
            Header(card, theme, "Kẹt xe rồi!");

            var box = Inset(card, 130, 580);
            var crying = Picture(box, "Xe khóc", car, new Vector2(580, 399));
            Middle(crying.rectTransform, new Vector2(0, 72));
            var small = Picture(box, "Mất tim", heart, new Vector2(126, 112));
            Middle(small.rectTransform, new Vector2(-236, -200));
            var warning = Label(box, "Cảnh báo", "Chơi lại sẽ mất 1 tim", theme, 48);
            warning.rectTransform.sizeDelta = new Vector2(490, 90);
            Middle(warning.rectTransform, new Vector2(48, -202));

            var undo = GreenButton(data, card, "024 Undo", 750, new Vector2(640, 150), "Hoàn tác", 52, out var undoLabel);
            var restart = GreenButton(data, card, "024 Restart", 916, new Vector2(640, 138), "Chơi lại", 52, out _);
            Child(restart.transform, "013 ButtonVisual/013 Body").GetComponent<Image>().sprite = RequireAsset<Sprite>(Library + "btn_red.png");

            Assign(data, "stuckDialog", group);
            Assign(data, "stuckUndoButton", undo);
            Assign(data, "stuckRestartButton", restart);
            Assign(data, "stuckUndoLabel", undoLabel);
        }

        private static void BuildFailed(SerializedObject data, UiTheme theme, Sprite heart)
        {
            var card = Dialog(data, "024 Failed", 2, new Vector2(CardWidth, 960), out var group);
            var title = Header(card, theme, "Màn 1");

            var box = Inset(card, 130, 600);
            var big = Picture(box, "Mất tim", heart, new Vector2(420, 373));
            Middle(big.rectTransform, new Vector2(0, 66));
            var text = Label(box, "Thất bại", "Thất bại!", theme, 92);
            text.rectTransform.sizeDelta = new Vector2(620, 130);
            Middle(text.rectTransform, new Vector2(0, -206));

            var retry = GreenButton(data, card, "024 Retry", 766, new Vector2(520, 148), "Chơi lại", 58, out _);

            // Cùng dấu X đỏ với bảng nhận thưởng.
            var source = Child(Group(data, "won"), "013 Card/023 Close");
            var close = card.Find("024 Close") as RectTransform;
            if (close == null)
            {
                close = (RectTransform)Object.Instantiate(source.gameObject, card, false).transform;
                close.name = "024 Close";
            }

            close.SetAsLastSibling();
            Assign(data, "failedDialog", group);
            Assign(data, "failedRetryButton", retry);
            Assign(data, "failedCloseButton", close.GetComponent<Button>());
            Assign(data, "failedTitle", title);
        }

        // Một hộp thoại phủ vùng an toàn, nằm ngay sau bảng Hết giờ; ẩn sẵn.
        private static RectTransform Dialog(SerializedObject data, string name, int after, Vector2 size, out CanvasGroup group)
        {
            var lost = Group(data, "lost");
            var root = Fresh(lost.parent, name);
            Stretch(root, Vector2.zero, Vector2.zero);
            root.SetSiblingIndex(lost.GetSiblingIndex() + (root.GetSiblingIndex() < lost.GetSiblingIndex() ? after - 1 : after));
            group = Component<CanvasGroup>(root);
            group.alpha = 0;
            group.interactable = group.blocksRaycasts = false;
            var dim = Fresh(root, "Dim");
            Stretch(dim, new Vector2(-300, -400), new Vector2(300, 400));
            var shade = Component<Image>(dim);
            shade.color = Shade;
            shade.raycastTarget = true;

            var card = Fresh(root, "024 Card");
            Middle(card, new Vector2(0, -40));
            card.sizeDelta = size;
            var back = Fresh(card, "Frame");
            back.SetAsFirstSibling();
            Framed(back, panel);
            return card;
        }

        private static TMP_Text Header(RectTransform card, UiTheme theme, string value)
        {
            var tab = Fresh(card, "Header");
            AtTop(tab, -(100 + Top), new Vector2(600 + Side * 2, BannerHeight));
            Sliced(Component<Image>(tab), header);
            var text = Label(tab, "Title", value, theme, 76);
            Stretch(text.rectTransform, new Vector2(Side, Bottom), new Vector2(-Side, -Top));
            return text;
        }

        private static RectTransform Inset(RectTransform card, float top, float height)
        {
            var box = Fresh(card, "Inset");
            AtTop(box, top, new Vector2(660, height));
            Boxed(box);
            return box;
        }

        // Nút cùng kiểu (nhún khi bấm) với nút Tiếp tục của bảng Thắng.
        private static Button GreenButton(SerializedObject data, RectTransform card, string name, float top, Vector2 size,
            string value, float fontSize, out TMP_Text label)
        {
            var found = card.Find(name) as RectTransform;
            if (found == null)
            {
                var source = (Button)data.FindProperty("nextButton").objectReferenceValue;
                found = (RectTransform)Object.Instantiate(source.gameObject, card, false).transform;
                found.name = name;
                var element = found.GetComponent<LayoutElement>();
                if (element != null) { Object.DestroyImmediate(element); }
            }

            AtTop(found, top, size);
            label = found.GetComponentInChildren<TMP_Text>(true);
            label.text = value;
            label.enableAutoSizing = false;
            label.fontSize = fontSize;
            EditorUtility.SetDirty(label);
            return found.GetComponent<Button>();
        }

        // Khung vẽ nền ngay trên đối tượng (nền Cài đặt, danh sách màn): chuyển sang một lớp con để bù được lề bóng,
        // ảnh cũ để trong suốt nhưng vẫn nhận chạm.
        private static void Backed(RectTransform target)
        {
            var own = target.GetComponent<Image>();
            own.color = new Color(1, 1, 1, 0);
            EditorUtility.SetDirty(own);
            var back = Fresh(target, "024 Frame");
            back.SetAsFirstSibling();
            Framed(back, panel);
            back.GetComponent<Image>().raycastTarget = false;
        }

        // Đặt dải tiêu đề sao cho phần thân (không tính lề bóng) nằm giữa cha.
        private static void Banner(RectTransform rect, float width)
        {
            Middle(rect, new Vector2(0, (Top - Bottom) * .5f));
            rect.sizeDelta = new Vector2(width + Side * 2, BannerHeight);
            rect.localScale = Vector3.one;
            Sliced(Component<Image>(rect), header);
        }

        private static void Framed(RectTransform rect, Sprite sprite)
        {
            Stretch(rect, new Vector2(-Side, -Bottom), new Vector2(Side, Top));
            rect.localScale = Vector3.one;
            Sliced(Component<Image>(rect), sprite);
        }

        private static void Sliced(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1;
            image.color = Color.white;
            image.preserveAspect = false;
            EditorUtility.SetDirty(image);
        }

        private static void Boxed(RectTransform rect)
        {
            var image = Component<Image>(rect);
            Sliced(image, inset);
            image.raycastTarget = false;
        }

        private static Image Picture(RectTransform parent, string name, Sprite sprite, Vector2 size)
        {
            var rect = Fresh(parent, name);
            var image = Component<Image>(rect);
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            rect.sizeDelta = size;
            return image;
        }

        private static TMP_Text Label(RectTransform parent, string name, string value, UiTheme theme, float size)
        {
            var rect = Fresh(parent, name);
            var text = Component<TextMeshProUGUI>(rect);
            text.font = theme.TitleFont;
            text.fontSharedMaterial = theme.HudOutline;
            text.text = value;
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Center;
            text.enableWordWrapping = false;
            text.raycastTarget = false;
            return text;
        }

        private static void Middle(RectTransform rect, Vector2 position)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
        }

        // top: khoảng cách từ mép trên của cha xuống mép trên của phần tử.
        private static void AtTop(RectTransform rect, float top, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, 1);
            rect.anchoredPosition = new Vector2(0, -top);
            rect.sizeDelta = size;
        }

        private static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = min;
            rect.offsetMax = max;
        }

        private static void Assign(SerializedObject data, string field, Object value)
        {
            data.FindProperty(field).objectReferenceValue = value;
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

        private static RectTransform Fresh(Transform parent, string name)
        {
            var found = parent.Find(name) as RectTransform;
            if (found != null) { return found; }
            var item = new GameObject(name, typeof(RectTransform));
            item.layer = parent.gameObject.layer;
            item.transform.SetParent(parent, false);
            return (RectTransform)item.transform;
        }

        private static T Component<T>(RectTransform target) where T : Component
        {
            var found = target.GetComponent<T>();
            return found != null ? found : target.gameObject.AddComponent<T>();
        }

        private static Sprite Import(string path, Vector4 border)
        {
            path += ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu hình " + path); }
            if (importer.textureType != TextureImporterType.Sprite || importer.mipmapEnabled || importer.spriteBorder != border
                || importer.spriteImportMode != SpriteImportMode.Single || importer.npotScale != TextureImporterNPOTScale.None)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spriteBorder = border;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.maxTextureSize = 1024;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }

            return RequireAsset<Sprite>(path);
        }
    }
}
