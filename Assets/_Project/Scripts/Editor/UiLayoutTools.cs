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
    // 021: xếp lại HUD trong bãi, bảng Tạm dừng/Thắng/Thua, hộp Cài đặt và main menu trên Play.unity.
    // Chỉ dùng sprite có sẵn trong Art/UI. Chạy lại được. Chạy lại menu 016 hoặc 019 thì chạy lại menu này.
    // Không đổi sprite của các nút đã có hình riêng (nút xanh/cam, nút đóng, icon hoàn tác), chỉ đổi chỗ.
    public static class UiLayoutTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string Pack = UiArt + "/Sprites/Pack/";
        private const string Library = UiArt + "/Library/";
        private const string MenuArt = UiArt + "/Menu/menu_wash_exit.png";
        private const string LogoArt = UiArt + "/Logo/logo_full.png";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        private static readonly Color32 Ink = new Color32(38, 33, 78, 255);
        // Project dùng không gian màu Linear nên nền tối cần alpha cao.
        private static readonly Color32 Shade = new Color32(10, 16, 48, 226);
        private static readonly Vector2 SettingsSize = new Vector2(780, 640);
        private static readonly Color32 Box = new Color32(88, 110, 190, 255);
        private static readonly Color32 HeroFloor = new Color32(165, 182, 218, 255);
        private static StringBuilder report;

        [MenuItem("Tools/Squeaky Lane/021 UI/Apply Layout")]
        public static void Apply()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            var keep = KeepLayout.Capture(scene);
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var theme = RequireAsset<UiTheme>(UiThemePath);
            var data = new SerializedObject(nav);
            report = new StringBuilder("\n## 021 · Apply Layout · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n\n");

            ThemeValues(theme);
            Hud(data, theme);
            Dialog(Group(data, "paused"), true);
            Dialog(Group(data, "won"), false);
            Dialog(Group(data, "lost"), false);
            SettingsPage(data, theme);
            LevelSelect(Group(data, "levelSelect"));
            MainMenu(data);
            data.ApplyModifiedPropertiesWithoutUndo();

            keep.Restore();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, report.ToString());
            Debug.Log("021: đã xếp lại bố cục UI; ghi thay đổi ở " + ReportPath);
        }

        private static void ThemeValues(UiTheme theme)
        {
            var data = new SerializedObject(theme);
            SetObject(data, "clockNormal", Load(Pack + "bg_coin_holder.png"));
            SetObject(data, "clockLow", Load(Pack + "Gameplay_holder_superhard.png"));
            SetObject(data, "hintOn", Load(Library + "bg_popup_blue.png"));
            SetObject(data, "hintOff", Load(Pack + "Btn_square_grey_v1.png"));
            data.FindProperty("clockTextNormal").colorValue = Ink;
            data.FindProperty("clockTextLow").colorValue = Color.white;
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(theme);
            AssetDatabase.SaveAssetIfDirty(theme);
            report.AppendLine("UiTheme · clockNormal/clockLow/hintOn/hintOff · sprite mới; clockTextNormal → indigo");
        }

        // Hàng trên: đồng hồ bên trái (chỗ của tiền ở game mẫu), bánh răng bên phải, tên màn ở giữa thấp hơn một hàng.
        // Hàng dưới: hai booster vuông viền kem, số lượt ở góc dưới phải, không nhãn chữ.
        private static void Hud(SerializedObject data, UiTheme theme)
        {
            var playing = Group(data, "playing");
            var blue = Load(Library + "bg_popup_blue.png");

            var clock = Child(playing, "013 ClockPill");
            Place(clock, new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -36), new Vector2(300, 108));
            var clockText = Child(clock, "ClockText").GetComponent<TMP_Text>();
            Stretch(clockText.rectTransform, new Vector2(78, 6), new Vector2(-14, -6));
            clockText.color = Ink;
            // Chữ tối trên pill sáng dùng material gốc của font (không viền).
            clockText.fontSharedMaterial = clockText.font.material;
            var fill = Child(clock, "ClockFill").GetComponent<Image>();
            fill.sprite = Load(Pack + "bg_coin_holder.png");
            fill.type = Image.Type.Sliced;
            var icon = Fresh(clock, "021 ClockIcon", Load(Pack + "ic_clock.png"), Color.white);
            icon.preserveAspect = true;
            Place(icon.rectTransform, new Vector2(0, .5f), new Vector2(.5f, .5f), new Vector2(32, 4), new Vector2(112, 134));

            var moves = Child(playing, "013 MovesPill");
            Place(moves, new Vector2(0, 1), new Vector2(0, 1), new Vector2(78, -154), new Vector2(210, 58));

            var level = Child(playing, "013 LevelPill");
            Place(level, new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -128), new Vector2(360, 122));
            var levelSkin = Child(level, "013 Skin").GetComponent<Image>();
            levelSkin.sprite = Load(Library + "bg_header_blue.png");
            levelSkin.type = Image.Type.Simple;
            Stretch(levelSkin.rectTransform, Vector2.zero, Vector2.zero);
            var title = Child(level, "LevelTitle").GetComponent<TMP_Text>();
            title.fontSize = 56;
            title.enableAutoSizing = false;

            var gear = Child(playing, "PauseButton");
            Place(gear, Vector2.one, Vector2.one, new Vector2(-40, -36), new Vector2(124, 124));
            var gearBody = Child(gear, "013 ButtonVisual/013 Body").GetComponent<Image>();
            Square(gearBody, blue, 4.2f);
            var gearIcon = Child(gear, "013 ButtonVisual/013 Icon");
            Place(gearIcon, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(82, 82));

            Booster(Child(playing, "UndoButton"), -130, blue, 112);
            Booster(Child(playing, "HintButton"), 130, blue, 116);

            Child(playing, "013 MessageBubble").anchoredPosition = new Vector2(0, -278);
            var combo = playing.Find("018 Combo") as RectTransform;
            if (combo != null) { combo.anchoredPosition = new Vector2(0, -480); }
        }

        private static void Booster(RectTransform button, float x, Sprite blue, float iconSize)
        {
            Place(button, new Vector2(.5f, 0), new Vector2(.5f, .5f), new Vector2(x, 142), new Vector2(188, 188));
            Square(Child(button, "013 ButtonVisual/013 Body").GetComponent<Image>(), blue, 3.4f);
            var icon = Child(button, "013 ButtonVisual/013 Icon");
            Place(icon, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(0, 6), new Vector2(iconSize, iconSize));
            Hide(Child(button, "013 ButtonVisual/013 LabelPill"));
            Hide(Child(button, "013 ButtonVisual/Text (TMP)"));
            var badge = Child(button, "013 ButtonVisual/013 Badge");
            Place(badge, new Vector2(1, 0), new Vector2(.5f, .5f), new Vector2(-12, 22), new Vector2(badge.sizeDelta.x > 100 ? 104 : 74, 68));
        }

        // Khung xanh viền kem + dải tiêu đề. Tạm dừng thêm: công tắc nằm trong một ô riêng phía trên các nút.
        private static void Dialog(RectTransform root, bool settings)
        {
            var card = Child(root, "013 Card");
            var frame = Child(card, "013 Frame").GetComponent<Image>();
            frame.sprite = Load(Library + "bg_popup_blue.png");
            var header = Child(card, "013 Header/013 Skin").GetComponent<Image>();
            header.sprite = Load(Library + "bg_header_blue.png");
            report.AppendLine(root.name + "/013 Card · Frame, Header · khung xanh viền kem");
            if (!settings) { return; }
            var body = Child(card, "013 Body");
            var toggles = Child(body, "013 Toggles");
            toggles.SetAsFirstSibling();
            var box = toggles.GetComponent<Image>();
            if (box == null) { box = toggles.gameObject.AddComponent<Image>(); }
            box.sprite = Load(Pack + "bg_holder_info.png");
            box.type = Image.Type.Sliced;
            box.pixelsPerUnitMultiplier = 2.2f;
            box.color = Box;
            box.raycastTarget = false;
            report.AppendLine("Paused/013 Toggles · thứ tự, Image · lên trên các nút, thêm ô nền");
        }

        // Chỉ dựng lại hộp Cài đặt của main menu, không động tới chỗ khác.
        [MenuItem("Tools/Squeaky Lane/023 UI/Settings Popup")]
        public static void ApplySettingsPopup()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            var keep = KeepLayout.Capture(scene);
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var data = new SerializedObject(nav);
            report = new StringBuilder("\n## 023 · Settings Popup · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n\n");
            SettingsPage(data, RequireAsset<UiTheme>(UiThemePath));
            data.ApplyModifiedPropertiesWithoutUndo();
            keep.Restore();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, report.ToString());
            Debug.Log("023: Cài đặt ở menu là hộp thoại nhỏ.");
        }

        // Cài đặt ở menu là hộp thoại nhỏ giữa màn (ít mục nên không cần cả trang): dải tiêu đề, X góc phải,
        // ô công tắc, nút Xem lại hướng dẫn. Đóng bằng X hoặc chạm ra ngoài.
        private static void SettingsPage(SerializedObject data, UiTheme theme)
        {
            var settings = Group(data, "menuSettings");
            var dim = Child(settings, "016 Dim");
            var dimImage = dim.GetComponent<Image>();
            dimImage.color = Shade;
            dimImage.raycastTarget = true;
            var dimButton = dim.GetComponent<Button>();
            if (dimButton == null) { throw new InvalidOperationException("016 Dim thiếu Button."); }
            dimButton.enabled = true;
            dimButton.transition = Selectable.Transition.None;

            var closes = data.FindProperty("menuSettingsCloseButtons");
            bool listed = false;
            for (int i = 0; i < closes.arraySize; i++) { listed |= closes.GetArrayElementAtIndex(i).objectReferenceValue == dimButton; }
            if (!listed)
            {
                closes.arraySize++;
                closes.GetArrayElementAtIndex(closes.arraySize - 1).objectReferenceValue = dimButton;
            }

            var panel = Child(settings, "016 Panel");
            var middle = new Vector2(.5f, .5f);
            Place(panel, middle, middle, Vector2.zero, SettingsSize);
            // Cùng khung với các hộp thoại khác.
            var frame = Child(Group(data, "won"), "013 Card/013 Frame").GetComponent<Image>();
            var panelImage = panel.GetComponent<Image>();
            panelImage.sprite = frame.sprite;
            panelImage.type = frame.type;
            panelImage.pixelsPerUnitMultiplier = frame.pixelsPerUnitMultiplier;
            panelImage.color = Color.white;
            panelImage.raycastTarget = true;

            var top = new Vector2(.5f, 1);
            var tab = Fresh(panel, "021 HeaderTab", Load(Library + "bg_header_blue.png"), Color.white);
            Place(tab.rectTransform, top, top, new Vector2(0, 100), new Vector2(560, 180));
            tab.transform.SetAsFirstSibling();
            Place(Child(panel, "016 Header"), top, top, new Vector2(0, 62), new Vector2(480, 100));
            var close = Child(panel, "016 Close");
            Place(close, Vector2.one, middle, new Vector2(-8, -6), new Vector2(130, 130));
            var closeImage = close.GetComponent<Image>();
            closeImage.sprite = Load(Pack + "ic_close.png");
            closeImage.preserveAspect = true;

            var box = Fresh(panel, "021 ToggleBox", Load(Pack + "bg_holder_info.png"), Box);
            box.type = Image.Type.Sliced;
            box.pixelsPerUnitMultiplier = 2;
            Place(box.rectTransform, top, top, new Vector2(0, -122), new Vector2(660, 290));
            box.transform.SetSiblingIndex(1);

            var toggle = theme.MenuSettingsToggleSize;
            Place(Child(panel, "016 SoundToggle"), top, top, new Vector2(-160, -176), toggle);
            Place(Child(panel, "016 HapticsToggle"), top, top, new Vector2(160, -176), toggle);
            Place(Child(panel, "019 ReplayTutorial"), top, top, new Vector2(0, -448), new Vector2(600, 140));
        }

        // Công tắc âm/rung chỉ còn ở Cài đặt và Tạm dừng; danh sách màn dùng phần trống.
        private static void LevelSelect(RectTransform root)
        {
            Hide(Child(root, "SoundToggle"));
            Hide(Child(root, "HapticsToggle"));
            var scroll = Child(root, "LevelScroll");
            scroll.anchorMin = new Vector2(scroll.anchorMin.x, .035f);
            var blue = Load(Library + "bg_popup_blue.png");
            scroll.GetComponent<Image>().sprite = blue;
            var ribbon = Child(root, "016 Ribbon").GetComponent<Image>();
            ribbon.sprite = Load(Library + "bg_header_blue.png");
            ribbon.type = Image.Type.Simple;
        }

        // Main menu: logo thay chữ tên game; tranh xe ra khỏi trạm rửa nếu đã có.
        private static void MainMenu(SerializedObject data)
        {
            var menu = Group(data, "mainMenu");
            var floor = Child(menu, "016 HeroFloor");
            var title = floor.Find("016 Title") ?? menu.Find("016 Title");
            var subtitle = floor.Find("016 Subtitle") ?? menu.Find("016 Subtitle");
            if (title != null) { Hide((RectTransform)title); }
            if (subtitle != null) { Hide((RectTransform)subtitle); }

            var art = AssetImporter.GetAtPath(MenuArt) as TextureImporter;
            if (art != null)
            {
                if (art.textureType != TextureImporterType.Sprite || art.mipmapEnabled || art.maxTextureSize != 2048 || art.spriteImportMode != SpriteImportMode.Single)
                {
                    art.textureType = TextureImporterType.Sprite;
                    art.spriteImportMode = SpriteImportMode.Single;
                    art.mipmapEnabled = false;
                    art.maxTextureSize = 2048;
                    art.SaveAndReimport();
                }

                var sprite = Load(MenuArt);
                var levelSelect = Group(data, "levelSelect");
                foreach (var hero in new[] { Child(floor, "016 Hero"), Child(levelSelect, "016 Backdrop/016 HeroFloor/016 Hero") })
                {
                    hero.GetComponent<Image>().sprite = sprite;
                    // Màn hình cao hơn tranh: phần dư phía dưới tô đúng màu sân của tranh mới.
                    hero.parent.GetComponent<Image>().color = HeroFloor;
                    report.AppendLine(hero.name + " · Image.sprite, màu sân · → " + sprite.name);
                }
            }
            else
            {
                report.AppendLine("Chưa có " + MenuArt + "; giữ tranh cũ");
            }

            var logo = Fresh(menu, "021 Logo", Load(LogoArt), Color.white);
            logo.preserveAspect = true;
            var top = new Vector2(.5f, 1);
            // Gốc menu tràn 170 đơn vị lên trên safe area nên cộng thêm để logo nằm trong vùng an toàn.
            // Giữ logo trên vùng trời của tranh, không đè lên vòm và nóc xe.
            Place(logo.rectTransform, top, top, new Vector2(0, -236), new Vector2(620, 460));
            logo.transform.SetSiblingIndex(floor.GetSiblingIndex() + 1);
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
            // Một số nút để phần nhìn trực tiếp dưới nút, không qua 013 ButtonVisual.
            if (found == null && path.StartsWith("013 ButtonVisual/")) { found = parent.Find(path.Substring("013 ButtonVisual/".Length)) as RectTransform; }
            if (found == null) { throw new InvalidOperationException("Thiếu " + parent.name + "/" + path); }
            return found;
        }

        // Image con do menu này tạo: có rồi thì dùng lại.
        private static Image Fresh(RectTransform parent, string name, Sprite sprite, Color color)
        {
            var found = parent.Find(name);
            Image image;
            if (found != null)
            {
                image = found.GetComponent<Image>();
            }
            else
            {
                var item = new GameObject(name, typeof(RectTransform));
                item.layer = parent.gameObject.layer;
                item.transform.SetParent(parent, false);
                image = item.AddComponent<Image>();
                report.AppendLine(parent.name + "/" + name + " · GameObject · tạo mới");
            }

            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static void Square(Image image, Sprite sprite, float multiplier)
        {
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = multiplier;
            image.color = Color.white;
            var rect = image.rectTransform;
            Stretch(rect, Vector2.zero, Vector2.zero);
            rect.localScale = Vector3.one;
        }

        private static void Hide(RectTransform rect)
        {
            if (!rect.gameObject.activeSelf) { return; }
            rect.gameObject.SetActive(false);
            report.AppendLine(rect.parent.name + "/" + rect.name + " · active · bật → tắt");
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            report.AppendLine(rect.parent.name + "/" + rect.name + " · RectTransform · neo " + anchor + " vị trí " + position + " cỡ " + size);
        }

        private static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = min;
            rect.offsetMax = max;
        }

        private static void SetObject(SerializedObject data, string field, Object value)
        {
            data.FindProperty(field).objectReferenceValue = value;
        }

        private static Sprite Load(string path)
        {
            return RequireAsset<Sprite>(path);
        }
    }
}
