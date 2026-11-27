using System;
using System.IO;
using System.Text;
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
    // 027: bộ nút riêng (một hình, bốn màu), một nút X đỏ, công tắc Âm thanh/Rung mới và bảng Tạm dừng gọn.
    // Menu này cố ý đổi object đã có, nhưng CHỈ những object còn dùng ảnh cũ: chạy lại không đè chỉnh tay.
    // Chạy SAU các menu dựng UI 021/023/024 (các menu đó tạo object bằng ảnh cũ). Hình: tools/make-button-art.py --game.
    public static class ButtonArtTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        public const string Art = UiArt + "/Buttons/";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        // Lề bóng vẽ sẵn trong ảnh nút (đơn vị UI, ảnh dùng ở 2 px/đơn vị): lớp hình nới ra đúng chừng đó.
        private static readonly Vector2 ShadowMin = new Vector2(-8, -16), ShadowMax = new Vector2(8, 4);
        private static readonly Vector4 ButtonBorder = new Vector4(112, 128, 112, 104);
        // Lớp tối phủ quá vùng an toàn để không hở hai dải trên dưới (giống hộp Kẹt xe).
        private static readonly Vector2 DimOverflow = new Vector2(300, 400);

        private static StringBuilder report;

        [MenuItem("Tools/Squeaky Lane/027 UI/Apply Buttons")]
        public static void Apply()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var data = new SerializedObject(nav);
            report = new StringBuilder();

            var green = Import("btn_green", ButtonBorder);
            var red = Import("btn_red", ButtonBorder);
            var orange = Import("btn_orange", ButtonBorder);
            var blue = Import("btn_blue", ButtonBorder);
            var close = Import("btn_close", Vector4.zero);

            var menu = Group(data, "mainMenu");
            var settings = Group(data, "menuSettings");
            var playing = Group(data, "playing");
            var paused = Group(data, "paused");
            var won = Group(data, "won");
            var lost = Group(data, "lost");
            var stuck = Group(data, "stuckDialog");
            var failed = Group(data, "failedDialog");

            RootButton(Child(menu, "016 PlayButton"), green);
            RootButton(Child(settings, "016 Panel/019 ReplayTutorial"), green);
            BodyButton(Child(paused, "013 Card/013 Body/013 Buttons/ResumeButton"), green);
            BodyButton(Child(paused, "013 Card/013 Body/013 Buttons/RestartButton"), orange);
            BodyButton(Child(paused, "013 Card/013 Body/013 Buttons/SelectButton"), blue);
            BodyButton(Child(won, "013 Card/013 Body/013 Buttons/NextButton"), green);
            BodyButton(Child(won, "013 Card/013 Body/013 Buttons/RestartButton"), orange);
            BodyButton(Child(won, "013 Card/013 Body/013 Buttons/SelectButton"), blue);
            BodyButton(Child(lost, "013 Card/013 Body/013 Buttons/RestartButton"), orange);
            BodyButton(Child(lost, "013 Card/013 Body/013 Buttons/SelectButton"), blue);
            BodyButton(Child(stuck, "024 Card/024 Undo"), green);
            BodyButton(Child(stuck, "024 Card/024 Restart"), red);
            BodyButton(Child(failed, "024 Card/024 Retry"), green);

            CloseButton(Child(won, "013 Card/023 Close"), close);
            CloseButton(Child(failed, "024 Card/024 Close"), close);
            CloseButton(Child(settings, "016 Panel/016 Close"), close);
            PauseClose(Child(paused, "013 Card/013 Close"), close);

            UndoIcon(Child(playing, "UndoButton"), Import("icon_undo", Vector4.zero));

            var tile = Import("toggle_tile_off", Vector4.zero);
            var soundOn = Import("toggle_sound_on", Vector4.zero);
            var soundOff = Import("ic_sound_off", Vector4.zero);
            var vibrateOn = Import("toggle_vibrate_on", Vector4.zero);
            var vibrateOff = Import("ic_vibrate_off", Vector4.zero);

            var toggles = Child(paused, "013 Card/013 Body/013 Toggles");
            // Bố cục Tạm dừng chỉ xếp một lần, cùng lúc thay công tắc cũ.
            bool firstTime = !IsNew(Child(toggles, "SoundToggle/Background").GetComponent<Image>());
            PauseToggle(Child(toggles, "SoundToggle"), tile, soundOn, soundOff);
            PauseToggle(Child(toggles, "HapticsToggle"), tile, vibrateOn, vibrateOff);
            MenuToggle(Child(settings, "016 Panel/016 SoundToggle"), -160, tile, soundOn, soundOff);
            MenuToggle(Child(settings, "016 Panel/016 HapticsToggle"), 160, tile, vibrateOn, vibrateOff);
            if (firstTime) { PauseLayout(Child(paused, "013 Card")); }

            Dim(paused);
            Dim(won);

            if (report.Length == 0)
            {
                Debug.Log("027: mọi object đã dùng bộ hình mới, không đổi gì.");
                return;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 027 · Apply Buttons · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n\n" + report);
            Debug.Log("027: đã thay bộ nút, nút X, công tắc; ghi thay đổi ở " + ReportPath);
        }

        private static bool IsNew(Image image) => image.sprite != null && AssetDatabase.GetAssetPath(image.sprite).StartsWith(Art, StringComparison.Ordinal);

        // Nút có lớp hình riêng (013 Body) dưới nút: vùng chạm giữ nguyên, chỉ lớp hình nới ra chứa bóng.
        private static void BodyButton(RectTransform button, Sprite sprite)
        {
            var body = Visual(button, "013 Body");
            var image = body.GetComponent<Image>();
            if (IsNew(image)) { return; }
            Sliced(image, sprite);
            body.anchorMin = Vector2.zero;
            body.anchorMax = Vector2.one;
            body.offsetMin = ShadowMin;
            body.offsetMax = ShadowMax;
            body.localScale = Vector3.one;
            Note(button, "013 Body · hình → " + sprite.name);
        }

        // Nút vẽ hình ngay trên chính nó: nới nút ra chứa bóng, nâng chữ lên giữa thân nút.
        private static void RootButton(RectTransform button, Sprite sprite)
        {
            var image = button.GetComponent<Image>();
            if (IsNew(image)) { return; }
            Sliced(image, sprite);
            button.offsetMin += ShadowMin;
            button.offsetMax += ShadowMax;
            foreach (RectTransform child in button)
            {
                child.offsetMin += new Vector2(0, -ShadowMin.y - ShadowMax.y);
            }

            Note(button, "Image, RectTransform · hình → " + sprite.name + ", nới " + ShadowMin + " " + ShadowMax);
        }

        private static void CloseButton(RectTransform button, Sprite sprite)
        {
            var image = button.GetComponent<Image>();
            if (IsNew(image)) { return; }
            Plain(image, sprite);
            Note(button, "Image · hình → " + sprite.name);
        }

        // Nút X của Tạm dừng đặt cùng chỗ, cùng cỡ với X của các hộp khác.
        private static void PauseClose(RectTransform button, Sprite sprite)
        {
            var body = Visual(button, "013 Body");
            var image = body.GetComponent<Image>();
            if (IsNew(image)) { return; }
            Place(button, Vector2.one, new Vector2(.5f, .5f), new Vector2(-8, -6), new Vector2(130, 130));
            // Ảnh trên chính nút chỉ còn nhận chạm.
            var own = button.GetComponent<Image>();
            own.sprite = sprite;
            own.color = new Color(1, 1, 1, 0);
            EditorUtility.SetDirty(own);
            Plain(image, sprite);
            body.anchorMin = Vector2.zero;
            body.anchorMax = Vector2.one;
            body.offsetMin = body.offsetMax = Vector2.zero;
            body.localScale = Vector3.one;
            Note(button, "RectTransform, hình · X đỏ ở góc (-8, -6) cỡ 130");
        }

        private static void UndoIcon(RectTransform button, Sprite sprite)
        {
            var image = Visual(button, "013 Icon").GetComponent<Image>();
            if (IsNew(image)) { return; }
            Plain(image, sprite);
            Note(button, "013 Icon · hình → " + sprite.name);
        }

        // Hình công tắc: ô TẮT luôn nằm dưới, ảnh BẬT (dấu tích của Toggle) che kín khi đang bật.
        private static bool ToggleArt(RectTransform toggle, Sprite tile, Sprite on, Sprite off)
        {
            var background = Child(toggle, "Background");
            var back = background.GetComponent<Image>();
            if (IsNew(back)) { return false; }
            Plain(back, tile);
            var icon = Child(background, "013 IconOff");
            Plain(icon.GetComponent<Image>(), off);
            icon.anchoredPosition = new Vector2(0, 5);
            icon.sizeDelta = new Vector2(115, 115);
            var check = Child(background, "Checkmark");
            Plain(check.GetComponent<Image>(), on);
            check.anchoredPosition = Vector2.zero;
            background.sizeDelta = check.sizeDelta = new Vector2(188, 188);
            var caption = Child(toggle, "013 Caption").GetComponent<TMP_Text>();
            caption.enableAutoSizing = false;
            caption.fontSize = 50;
            EditorUtility.SetDirty(caption);
            Note(toggle, "Background, 013 IconOff, Checkmark, 013 Caption · công tắc ô vuông, chữ 50");
            return true;
        }

        private static void PauseToggle(RectTransform toggle, Sprite tile, Sprite on, Sprite off)
        {
            if (!ToggleArt(toggle, tile, on, off)) { return; }
            Child(toggle, "Background").anchoredPosition = Vector2.zero;
            var bottom = new Vector2(.5f, 0);
            Place(Child(toggle, "013 Caption"), bottom, bottom, Vector2.zero, new Vector2(260, 60));
            var element = toggle.GetComponent<LayoutElement>();
            element.preferredWidth = 220;
            element.preferredHeight = element.minHeight = 244;
            EditorUtility.SetDirty(element);
        }

        private static void MenuToggle(RectTransform toggle, float x, Sprite tile, Sprite on, Sprite off)
        {
            if (!ToggleArt(toggle, tile, on, off)) { return; }
            toggle.anchoredPosition = new Vector2(x, -145);
            toggle.sizeDelta = new Vector2(240, 244);
            Child(toggle, "Background").anchoredPosition = new Vector2(0, -92);
            Place(Child(toggle, "013 Caption"), new Vector2(.5f, 0), new Vector2(.5f, .5f), new Vector2(0, 24), new Vector2(260, 60));
        }

        // Thẻ rộng bằng các hộp khác (780), ô công tắc rồi ba nút 640×130 cách đều.
        private static void PauseLayout(RectTransform card)
        {
            card.sizeDelta = new Vector2(780, 930);
            var body = Child(card, "013 Body");
            body.anchorMin = Vector2.zero;
            body.anchorMax = Vector2.one;
            body.offsetMin = new Vector2(60, 50);
            body.offsetMax = new Vector2(-60, -130);
            var stack = body.GetComponent<VerticalLayoutGroup>();
            stack.spacing = 28;

            var toggles = Child(body, "013 Toggles");
            var box = toggles.GetComponent<LayoutElement>();
            box.preferredHeight = box.minHeight = 280;
            var row = toggles.GetComponent<HorizontalLayoutGroup>();
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childForceExpandWidth = false;
            row.spacing = 80;

            var buttons = Child(body, "013 Buttons");
            var list = buttons.GetComponent<VerticalLayoutGroup>();
            list.spacing = 24;
            list.padding = new RectOffset(10, 10, 0, 0);
            foreach (Transform button in buttons)
            {
                var element = button.GetComponent<LayoutElement>();
                if (element == null) { continue; }
                element.preferredHeight = element.minHeight = 130;
                EditorUtility.SetDirty(element);
            }

            foreach (var changed in new Object[] { stack, box, row, list }) { EditorUtility.SetDirty(changed); }
            LayoutRebuilder.ForceRebuildLayoutImmediate(card);
            Note(card, "thẻ 780×930, ô công tắc cao 280, ba nút cao 130 cách 24");
        }

        private static void Dim(RectTransform root)
        {
            if (root.offsetMin == -DimOverflow && root.offsetMax == DimOverflow) { return; }
            root.offsetMin = -DimOverflow;
            root.offsetMax = DimOverflow;
            Note(root, "RectTransform · lớp tối phủ quá vùng an toàn");
        }

        // Một số nút để lớp hình trực tiếp dưới nút, không qua 013 ButtonVisual.
        private static RectTransform Visual(RectTransform button, string name)
        {
            var found = button.Find("013 ButtonVisual/" + name) as RectTransform;
            return found != null ? found : Child(button, name);
        }

        private static void Sliced(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 2;
            image.color = Color.white;
            image.preserveAspect = false;
            EditorUtility.SetDirty(image);
        }

        private static void Plain(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.color = Color.white;
            image.preserveAspect = true;
            EditorUtility.SetDirty(image);
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void Note(RectTransform rect, string change)
        {
            report.AppendLine(rect.parent.name + "/" + rect.name + " · " + change);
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

        private static Sprite Import(string name, Vector4 border)
        {
            var path = Art + name + ".png";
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
                importer.maxTextureSize = 512;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }

            return RequireAsset<Sprite>(path);
        }
    }
}
