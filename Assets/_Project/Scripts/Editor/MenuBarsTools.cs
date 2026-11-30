using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.EditorTools
{
    // 030-h: gắn thanh trên "trạm rửa" và thanh tab "xanh biển" vào Play.unity (hình ở Art/UI/MenuBars030, dựng bằng
    // tools/make-menu-bars-art.py). Chạy sau '028 UI/Build Menu Pages'. Chạy lại được. Không tắt, không xóa object.
    public static class MenuBarsTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string FeelPath = "Assets/_Project/Config/FeelConfig.asset";
        private const string Art = "Assets/_Project/Art/UI/MenuBars030/bar_";
        private const string Fonts = "Assets/_Project/Art/UI/Fonts/";
        // Số đo theo ảnh màn 1284x2778: một đơn vị Canvas bằng ngần này pixel.
        private const float Unit = 1.311554f;
        // Mép trên của 016 MainMenu cao hơn vùng an toàn ngần này (đơn vị Canvas).
        private const float Bleed = 170;
        private const float SafeTop = 141;
        // Thanh tab: mép trên hình thanh (kể cả bóng) cách đáy vùng an toàn; vòm cao hơn mép đó.
        private const float BarAboveSafe = 258, BoxAboveBar = 120, TabSpacing = 326;
        private static readonly float[] Rises = { .45f, .6f, .72f, .84f, .92f, 1, 1.12f };
        private static readonly string[] Tabs = { "016 TabLevels", "016 TabHome", "016 TabSettings" };
        private static readonly string[] Icons = { "icon_map", "icon_wash", "icon_gear" };
        private static readonly Color32 Ink = new Color32(20, 36, 92, 255);
        private static readonly Color32 PillInk = new Color32(27, 42, 99, 255);

        [MenuItem("Tools/Squeaky Lane/030 UI/Apply Menu Bars")]
        public static void Apply()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (EditorApplication.isPlaying || scene.path != ScenePath || scene.isDirty)
            {
                throw new InvalidOperationException("Mở Play.unity, không Play và lưu scene trước khi chạy.");
            }

            var feel = AssetDatabase.LoadAssetAtPath<FeelConfig>(FeelPath);
            var canvas = GameObject.Find("Canvas");
            var menu = canvas != null ? (RectTransform)canvas.transform.Find("UIRoot/SafeArea/016 MainMenu") : null;
            if (feel == null || menu == null || menu.GetComponent<MenuPager>() == null)
            {
                throw new InvalidOperationException("Thiếu FeelConfig, 016 MainMenu hoặc MenuPager.");
            }

            TopRow(menu);
            TabBar(menu, feel);
            // Nút nhà cũ ở Chọn màn (đang tắt) còn trỏ ảnh thanh tab cũ: đổi sang biểu tượng mới.
            foreach (var image in canvas.GetComponentsInChildren<Image>(true))
            {
                if (image.name == "016 Icon" && image.transform.parent.name == "016 HomeButton") { Picture(image, Load("icon_wash", Vector4.zero)); }
            }

            EditorUtility.SetDirty(feel);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("030-h: thanh trên và thanh tab đã đổi hình; thêm TabBarView, TabPress, 030 TabBox, 030 Divider, 030 Sparkle.");
        }

        private static void TopRow(RectTransform menu)
        {
            var avatar = Child(menu, "023 Avatar");
            Place(avatar, new Vector2(-377.4f, -TopY(163)), new Vector2(151, 151));
            var frame = Child(avatar, "Khung");
            Place(frame, Vector2.zero, new Vector2(198.2f, 198.2f));
            Picture(frame.GetComponent<Image>(), Load("avatar", Vector4.zero));
            // Vịt cũ: hình mới đã có mặt xe, chỉ tắt component Image.
            var duck = Child(avatar, "Ảnh").GetComponent<Image>();
            duck.enabled = false;
            EditorUtility.SetDirty(duck);

            var pill = Load("pill", new Vector4(93, 0, 93, 0));
            var coins = Pill(menu, "023 CoinPill", -96.1f, 337, pill, "Xu", "Số tiền", 53);
            Pill(menu, "023 LivesPill", 295.8f, 353.9f, pill, "Tim", "Số mạng", 47);
            var sparkle = Item(coins, "030 Sparkle");
            Place(sparkle, new Vector2(130, 40), new Vector2(48.8f, 48.8f));
            Picture(Ensure<Image>(sparkle), Load("sparkle", Vector4.zero));
        }

        // Khoảng cách (đơn vị Canvas) từ mép trên của menu tới một hàng pixel trên ảnh đo.
        private static float TopY(float pixel) => Bleed + (pixel - SafeTop) / Unit;

        private static RectTransform Pill(RectTransform menu, string name, float x, float width, Sprite back, string iconName, string textName, float fontSize)
        {
            var pill = Child(menu, name);
            Place(pill, new Vector2(x, -TopY(174)), new Vector2(width, 135.7f));
            var image = pill.GetComponent<Image>();
            Picture(image, back);
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = Unit;
            Place(Child(pill, iconName), new Vector2(30.5f, .8f), new Vector2(119, 119));
            var words = Child(pill, textName);
            words.anchoredPosition = new Vector2(19.1f, -.8f);
            var text = words.GetComponent<TMP_Text>();
            text.fontSize = fontSize;
            text.color = PillInk;
            EditorUtility.SetDirty(text);
            return pill;
        }

        private static void TabBar(RectTransform menu, FeelConfig feel)
        {
            var bar = Child(menu, "016 NavBar");
            bar.sizeDelta = new Vector2(bar.sizeDelta.x, Bleed + BarAboveSafe / Unit);
            var back = bar.GetComponent<Image>();
            Picture(back, Load("tab_back", new Vector4(0, 0, 0, 360)));
            back.type = Image.Type.Sliced;
            back.pixelsPerUnitMultiplier = Unit;

            var lines = new Image[2];
            for (int i = 0; i < lines.Length; i++)
            {
                var line = Item(bar, "030 Divider " + (char)('A' + i));
                line.anchorMin = line.anchorMax = new Vector2(.5f, 1);
                line.pivot = new Vector2(.5f, 1);
                line.anchoredPosition = new Vector2((i - .5f) * TabSpacing, -53.4f);
                line.sizeDelta = new Vector2(12 / Unit, 380);
                lines[i] = Ensure<Image>(line);
                Picture(lines[i], Load("tab_divider", new Vector4(0, 0, 0, 12)));
                lines[i].type = Image.Type.Sliced;
                lines[i].pixelsPerUnitMultiplier = Unit;
                line.SetSiblingIndex(i);
            }

            var boxes = new Sprite[Rises.Length];
            for (int i = 0; i < boxes.Length; i++) { boxes[i] = Load("tab_box" + i, Vector4.zero); }
            var boxRect = Item(bar, "030 TabBox");
            boxRect.anchorMin = boxRect.anchorMax = new Vector2(.5f, 1);
            boxRect.pivot = new Vector2(.5f, 1);
            boxRect.anchoredPosition = new Vector2(0, BoxAboveBar / Unit);
            boxRect.sizeDelta = new Vector2(boxes[0].rect.width, boxes[0].rect.height) / Unit;
            var box = Ensure<Image>(boxRect);
            Picture(box, boxes[5]);
            boxRect.SetSiblingIndex(lines.Length);

            var view = Ensure<TabBarView>(bar);
            var icons = new RectTransform[Tabs.Length];
            var captions = new TMP_Text[Tabs.Length];
            var caption = CaptionMaterial();
            for (int i = 0; i < Tabs.Length; i++)
            {
                var tab = Child(bar, Tabs[i]);
                Place(tab, new Vector2((i - 1) * TabSpacing, -109), new Vector2(TabSpacing, 331));
                tab.anchorMin = tab.anchorMax = new Vector2(.5f, 1);
                tab.pivot = new Vector2(.5f, .5f);
                // Hình trong suốt chỉ để đón chạm.
                var hit = tab.GetComponent<Image>();
                hit.sprite = null;
                hit.type = Image.Type.Simple;
                hit.color = new Color(1, 1, 1, 0);
                hit.raycastTarget = true;
                EditorUtility.SetDirty(hit);

                icons[i] = Child(tab, "016 Icon");
                Place(icons[i], new Vector2(0, i == 1 ? 89 : -10), Vector2.one * (i == 1 ? 185 : 143));
                var picture = icons[i].GetComponent<Image>();
                Picture(picture, Load(Icons[i], Vector4.zero));
                picture.preserveAspect = true;

                var words = Child(tab, "016 Caption");
                Place(words, new Vector2(0, -39), new Vector2(TabSpacing, 70));
                captions[i] = words.GetComponent<TMP_Text>();
                captions[i].fontSharedMaterial = caption;
                captions[i].fontSize = 49;
                captions[i].color = Color.white;
                captions[i].alpha = i == 1 ? 1 : 0;
                EditorUtility.SetDirty(captions[i]);

                var press = Ensure<TabPress>(tab);
                var link = new SerializedObject(press);
                link.FindProperty("bar").objectReferenceValue = view;
                link.FindProperty("index").intValue = i;
                link.ApplyModifiedPropertiesWithoutUndo();
            }

            var data = new SerializedObject(view);
            data.FindProperty("feel").objectReferenceValue = feel;
            data.FindProperty("box").objectReferenceValue = box;
            Fill(data.FindProperty("boxSprites"), boxes);
            var rises = data.FindProperty("boxRises");
            rises.arraySize = Rises.Length;
            for (int i = 0; i < Rises.Length; i++) { rises.GetArrayElementAtIndex(i).floatValue = Rises[i]; }
            Fill(data.FindProperty("icons"), icons);
            Fill(data.FindProperty("captions"), captions);
            Fill(data.FindProperty("dividers"), lines);
            data.ApplyModifiedPropertiesWithoutUndo();

            var pager = new SerializedObject(menu.GetComponent<MenuPager>());
            pager.FindProperty("tabBar").objectReferenceValue = view;
            pager.ApplyModifiedPropertiesWithoutUndo();
        }

        // Chữ trắng viền xanh đậm có bóng đổ, bản sao của HudOutline.
        private static Material CaptionMaterial()
        {
            const string name = "TabCaption";
            var material = AssetDatabase.LoadAssetAtPath<Material>(Fonts + name + ".mat");
            if (material == null)
            {
                var source = AssetDatabase.LoadAssetAtPath<Material>(Fonts + "HudOutline.mat");
                if (source == null) { throw new InvalidOperationException("Thiếu material HudOutline."); }
                material = new Material(source) { name = name };
                AssetDatabase.CreateAsset(material, Fonts + name + ".mat");
            }

            // Màu [HDR] của TMP truyền thẳng vào shader nên dự án Linear phải đổi sang linear.
            Color ink = PlayerSettings.colorSpace == ColorSpace.Linear ? ((Color)Ink).linear : (Color)Ink;
            material.SetColor("_OutlineColor", ink);
            material.SetFloat("_OutlineWidth", .3f);
            material.SetFloat("_FaceDilate", .2f);
            material.EnableKeyword("UNDERLAY_ON");
            material.SetColor("_UnderlayColor", ink);
            material.SetFloat("_UnderlayOffsetX", 0);
            material.SetFloat("_UnderlayOffsetY", -.5f);
            material.SetFloat("_UnderlayDilate", .4f);
            material.SetFloat("_UnderlaySoftness", .02f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void Place(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            EditorUtility.SetDirty(rect);
        }

        private static void Picture(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.color = Color.white;
            EditorUtility.SetDirty(image);
        }

        private static T Ensure<T>(RectTransform rect) where T : Component
        {
            var found = rect.GetComponent<T>();
            return found != null ? found : rect.gameObject.AddComponent<T>();
        }

        private static RectTransform Child(Transform parent, string path)
        {
            var found = parent.Find(path) as RectTransform;
            if (found == null) { throw new InvalidOperationException("Thiếu " + parent.name + "/" + path); }
            return found;
        }

        // Object trang trí: có thì dùng lại, chưa có thì tạo; không đón chạm.
        private static RectTransform Item(RectTransform parent, string name)
        {
            var found = parent.Find(name) as RectTransform;
            if (found == null)
            {
                var item = new GameObject(name, typeof(RectTransform), typeof(Image));
                item.layer = parent.gameObject.layer;
                found = (RectTransform)item.transform;
                found.SetParent(parent, false);
                item.GetComponent<Image>().raycastTarget = false;
            }

            return found;
        }

        private static void Fill(SerializedProperty list, UnityEngine.Object[] values)
        {
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) { list.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; }
        }

        private static Sprite Load(string name, Vector4 border)
        {
            var path = Art + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu " + path + ": chạy python tools/make-menu-bars-art.py."); }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.spriteBorder = border;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
