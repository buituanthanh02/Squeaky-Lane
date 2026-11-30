using System;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Presentation;

namespace SqueakyLane.EditorTools
{
    // 030: dựng chuyển động trang chủ theo hướng dẫn phiếu 030-b: tách xe khỏi tranh, mắt, bong bóng, logo trôi,
    // cú phồng của nút màn. Chạy lại được: object đã có thì chỉ gán lại. Chỉ tắt component Image cũ, không tắt object.
    public static class MenuMotionTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string Art = "Assets/_Project/Art/UI/Menu030/";
        private const string Logo = "Assets/_Project/Art/UI/Logo/";
        // Tọa độ trong tranh gốc 1080×1920, gốc trái trên.
        private const float ArtWidth = 1080, ArtHeight = 1920;

        [MenuItem("Tools/Squeaky Lane/030 UI/Apply Menu Motion")]
        public static void Apply()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (EditorApplication.isPlaying || scene.path != ScenePath || scene.isDirty)
            {
                throw new InvalidOperationException("Mở Play.unity, không Play và lưu scene trước khi chạy.");
            }

            Import();
            var navigation = UnityEngine.Object.FindObjectOfType<NavigationView>(true);
            var canvas = GameObject.Find("Canvas");
            var menu = canvas != null ? (RectTransform)canvas.transform.Find("UIRoot/SafeArea/016 MainMenu") : null;
            if (navigation == null || menu == null) { throw new InvalidOperationException("Thiếu NavigationView hoặc 016 MainMenu."); }
            var hero = Child(menu, "016 HeroFloor/016 Hero");
            var logo = Child(menu, "021 Logo");
            var play = Child(menu, "016 PlayButton");

            var background = Picture(hero, "030 Extended Background", Load(Art + "menu_bg_extended"));
            Place(background.rectTransform, 0, -112, ArtWidth, ArtHeight + 112);
            var shadow = Picture(hero, "030 Shadow", Load(Art + "menu_car_shadow"));
            Place(shadow.rectTransform, 168, 1215, 746, 126);
            var car = Group(hero, "030 CarMotion");
            var body = Picture(car, "030 Car", Load(Art + "menu_car"));
            Place(body.rectTransform, 227, 816, 628, 479);
            var glass = Picture(car, "030 GlassMask", Load(Art + "menu_eye_white"));
            Place(glass.rectTransform, 437, 919, 334, 152);
            var mask = glass.GetComponent<Mask>();
            if (mask == null) { mask = glass.gameObject.AddComponent<Mask>(); }
            mask.showMaskGraphic = false;
            var iris = Picture(glass.rectTransform, "030 Iris", Load(Art + "menu_eye_iris"));
            Anchor(iris.rectTransform, 93, 32, 193, 118, 334, 152);
            var lid = Picture(glass.rectTransform, "030 Lid", Load(Art + "menu_eye_lid_closed"));
            Anchor(lid.rectTransform, 0, 0, 334, 152, 334, 152);
            lid.type = Image.Type.Filled;
            lid.fillMethod = Image.FillMethod.Vertical;
            lid.fillOrigin = (int)Image.OriginVertical.Top;
            lid.fillAmount = 0;

            var bubbleRoot = Group(hero, "030 Bubbles");
            var places = new[]
            {
                new Vector4(94, 997, 54, .05f), new Vector4(948, 1147, 52, .37f), new Vector4(45, 835, 43, .63f),
                new Vector4(948, 762, 47, .14f), new Vector4(885, 600, 37, .81f)
            };
            var bubbles = new Image[places.Length];
            for (int i = 0; i < places.Length; i++)
            {
                bubbles[i] = Picture(bubbleRoot, "030 Bubble " + (char)('A' + i), Load(Logo + (i % 2 == 0 ? "deco_bubble_a" : "deco_bubble_b")));
                Place(bubbles[i].rectTransform, places[i].x, places[i].y, places[i].z, places[i].z);
            }

            var logoMotion = Picture(logo, "030 LogoMotion", Load(Logo + "logo_full"));
            Stretch(logoMotion.rectTransform);
            logoMotion.preserveAspect = true;
            Hide(hero.GetComponent<Image>());
            Hide(logo.GetComponent<Image>());

            // Nút phồng quanh tâm: đổi pivot mà giữ nguyên chỗ.
            var centre = new Vector2(.5f, .5f);
            play.anchoredPosition += Vector2.Scale(centre - play.pivot, play.rect.size);
            play.pivot = centre;
            var behind = Group(menu, "030 PlayBackFx");
            behind.anchorMin = play.anchorMin;
            behind.anchorMax = play.anchorMax;
            behind.pivot = play.pivot;
            behind.anchoredPosition = play.anchoredPosition;
            behind.sizeDelta = play.sizeDelta;
            // Chạy lại menu thì lớp này đã nằm trước nút; chỉ dời khi đang nằm đè lên nút.
            if (behind.GetSiblingIndex() > play.GetSiblingIndex()) { behind.SetSiblingIndex(play.GetSiblingIndex()); }
            var rays = Effect(behind, "030 Rays", Load(Art + "menu_pop_rays"), new Vector2(846.29f, 510.83f));
            var glow = Effect(behind, "030 Glow", Load(Art + "menu_pop_glow"), new Vector2(899.66f, 489.48f));
            var flash = Picture(play, "030 Flash", Load(Art + "menu_pop_flash_normal"));
            Stretch(flash.rectTransform);
            flash.transform.SetAsLastSibling();
            flash.enabled = false;

            var idle = menu.GetComponent<MenuIdleView>();
            if (idle == null) { idle = menu.gameObject.AddComponent<MenuIdleView>(); }
            var data = new SerializedObject(idle);
            data.FindProperty("menuVisibility").objectReferenceValue = menu.GetComponent<CanvasGroup>();
            data.FindProperty("car").objectReferenceValue = car;
            data.FindProperty("iris").objectReferenceValue = iris.rectTransform;
            data.FindProperty("lid").objectReferenceValue = lid;
            data.FindProperty("logo").objectReferenceValue = logoMotion.rectTransform;
            var list = data.FindProperty("bubbles");
            list.arraySize = bubbles.Length;
            for (int i = 0; i < bubbles.Length; i++)
            {
                list.GetArrayElementAtIndex(i).FindPropertyRelative("Image").objectReferenceValue = bubbles[i];
                list.GetArrayElementAtIndex(i).FindPropertyRelative("Phase").floatValue = places[i].w;
            }

            data.ApplyModifiedPropertiesWithoutUndo();

            var pop = play.GetComponent<PlayButtonPop>();
            if (pop == null) { pop = play.gameObject.AddComponent<PlayButtonPop>(); }
            data = new SerializedObject(pop);
            data.FindProperty("buttonVisual").objectReferenceValue = play;
            data.FindProperty("glow").objectReferenceValue = glow;
            data.FindProperty("flash").objectReferenceValue = flash;
            data.FindProperty("rays").objectReferenceValue = rays;
            data.ApplyModifiedPropertiesWithoutUndo();

            data = new SerializedObject(navigation);
            data.FindProperty("menuIdle").objectReferenceValue = idle;
            data.FindProperty("playPop").objectReferenceValue = pop;
            data.FindProperty("playPopFlash").objectReferenceValue = flash;
            var flashes = data.FindProperty("playPopFlashes");
            var names = new[] { "menu_pop_flash_normal", "menu_pop_flash_hard", "menu_pop_flash_super" };
            flashes.arraySize = names.Length;
            for (int i = 0; i < names.Length; i++) { flashes.GetArrayElementAtIndex(i).objectReferenceValue = Load(Art + names[i]); }
            data.ApplyModifiedPropertiesWithoutUndo();

            var report = new StringBuilder("030 trang chủ: thêm lớp xe, mắt, bong bóng dưới 016 Hero; 030 LogoMotion; 030 PlayBackFx; 030 Flash; ");
            report.Append("MenuIdleView, PlayButtonPop; tắt component Image của 016 Hero và 021 Logo. ");
            AddToHomePage(menu.GetComponent<MenuPager>(), behind, report);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log(report.ToString());
        }

        // Lớp hiệu ứng sau nút phải trượt cùng trang chủ.
        private static void AddToHomePage(MenuPager pager, RectTransform item, StringBuilder report)
        {
            if (pager == null) { return; }
            var data = new SerializedObject(pager);
            var items = data.FindProperty("pages").GetArrayElementAtIndex(MenuPager.Home).FindPropertyRelative("items");
            for (int i = 0; i < items.arraySize; i++)
            {
                if (items.GetArrayElementAtIndex(i).objectReferenceValue == item) { return; }
            }

            items.arraySize++;
            items.GetArrayElementAtIndex(items.arraySize - 1).objectReferenceValue = item;
            data.ApplyModifiedPropertiesWithoutUndo();
            report.Append("MenuPager trang chủ thêm 030 PlayBackFx.");
        }

        private static RectTransform Child(Transform parent, string path)
        {
            var found = parent.Find(path) as RectTransform;
            if (found == null) { throw new InvalidOperationException("Không thấy " + path); }
            return found;
        }

        private static RectTransform Group(RectTransform parent, string name)
        {
            var found = parent.Find(name) as RectTransform;
            if (found == null)
            {
                var item = new GameObject(name, typeof(RectTransform));
                item.layer = parent.gameObject.layer;
                found = (RectTransform)item.transform;
                found.SetParent(parent, false);
                Stretch(found);
            }

            return found;
        }

        private static Image Picture(RectTransform parent, string name, Sprite sprite)
        {
            var rect = Group(parent, name);
            var image = rect.GetComponent<Image>();
            if (image == null) { image = rect.gameObject.AddComponent<Image>(); }
            image.sprite = sprite;
            image.raycastTarget = false;
            EditorUtility.SetDirty(image);
            return image;
        }

        private static Image Effect(RectTransform parent, string name, Sprite sprite, Vector2 size)
        {
            var image = Picture(parent, name, sprite);
            var rect = image.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            image.color = new Color(1, 1, 1, 0);
            image.enabled = false;
            return image;
        }

        private static void Place(RectTransform rect, float x, float y, float width, float height) =>
            Anchor(rect, x, y, width, height, ArtWidth, ArtHeight);

        private static void Anchor(RectTransform rect, float x, float y, float width, float height, float spaceWidth, float spaceHeight)
        {
            rect.anchorMin = new Vector2(x / spaceWidth, 1 - (y + height) / spaceHeight);
            rect.anchorMax = new Vector2((x + width) / spaceWidth, 1 - y / spaceHeight);
            rect.pivot = new Vector2(.5f, .5f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void Hide(Image image)
        {
            if (image == null) { return; }
            image.enabled = false;
            EditorUtility.SetDirty(image);
        }

        private static Sprite Load(string pathWithoutExtension)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(pathWithoutExtension + ".png");
            if (sprite == null) { throw new InvalidOperationException("Thiếu sprite " + pathWithoutExtension); }
            return sprite;
        }

        private static void Import()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Art.TrimEnd('/') }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.maxTextureSize = path.Contains("menu_bg") ? 2048 : path.Contains("menu_eye") ? 512 : 1024;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
        }
    }
}
