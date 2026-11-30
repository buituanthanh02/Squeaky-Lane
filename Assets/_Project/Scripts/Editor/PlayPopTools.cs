using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.EditorTools
{
    // 030-g: gắn cú biến hình của nút màn vào Play.unity (hình ở Art/UI/Menu030, dựng bằng tools/make-pop-art.py).
    // Chạy sau '030 UI/Apply Menu Motion'. Chạy lại được: object đã có thì chỉ gán lại. Không tắt, không xóa object.
    public static class PlayPopTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string FeelPath = "Assets/_Project/Config/FeelConfig.asset";
        private const string Art = "Assets/_Project/Art/UI/Menu030/menu_pop_";
        private static readonly string[] Looks = { "normal", "hard", "super" };
        // Hình nút cắt cùng một khung nên chung cỡ và cùng lệch lên so với tâm nút (số do make-pop-art.py in ra).
        private static readonly Vector2 ButtonArtSize = new Vector2(964, 550), ButtonArtPlace = new Vector2(0, 37);
        private static readonly Vector2 ShadeSize = new Vector2(1128, 686), ShadePlace = new Vector2(0, 15);

        [MenuItem("Tools/Squeaky Lane/030 UI/Apply Button Morph")]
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
            if (feel == null || menu == null) { throw new InvalidOperationException("Thiếu FeelConfig hoặc 016 MainMenu."); }
            var play = menu.Find("016 PlayButton") as RectTransform;
            var behind = menu.Find("030 PlayBackFx") as RectTransform;
            if (play == null || behind == null || play.GetComponent<PlayButtonPop>() == null)
            {
                throw new InvalidOperationException("Chạy '030 UI/Apply Menu Motion' trước.");
            }

            var halos = Sprites("halo_");
            var rims = Sprites("rim_");
            var whites = Sprites("white_");
            var shadeSprite = ImportSprite(Art + "shade");
            var bits = ImportBits(Art + "bits");

            var shade = Picture(behind, "030 Shade", shadeSprite, ShadeSize, ShadePlace);
            shade.transform.SetAsFirstSibling();
            var halo = Picture(behind, "030 Glow", halos[0], ButtonArtSize, ButtonArtPlace);
            // Tia sáng của bản trước không dùng nữa: bỏ hình để khỏi vào bản build, object giữ nguyên.
            var rays = behind.Find("030 Rays");
            if (rays != null)
            {
                var image = rays.GetComponent<Image>();
                image.sprite = null;
                image.enabled = false;
                EditorUtility.SetDirty(image);
            }

            var rim = Picture(play, "030 Rim", rims[0], ButtonArtSize, ButtonArtPlace);
            var white = Picture(play, "030 Flash", whites[0], ButtonArtSize, ButtonArtPlace);
            rim.transform.SetAsLastSibling();
            white.transform.SetAsLastSibling();

            var burstRect = Child(menu, "030 Burst");
            burstRect.anchorMin = play.anchorMin;
            burstRect.anchorMax = play.anchorMax;
            burstRect.pivot = play.pivot;
            burstRect.anchoredPosition = play.anchoredPosition;
            burstRect.sizeDelta = play.sizeDelta;
            // Nằm trên thanh tab, dưới lớp xu bay.
            var coins = menu.Find("023 CoinFly");
            if (coins != null && burstRect.GetSiblingIndex() > coins.GetSiblingIndex()) { burstRect.SetSiblingIndex(coins.GetSiblingIndex()); }
            var burst = burstRect.GetComponent<PlayBurstGraphic>();
            if (burst == null) { burst = burstRect.gameObject.AddComponent<PlayBurstGraphic>(); }
            burst.raycastTarget = false;
            var data = new SerializedObject(burst);
            data.FindProperty("bits").objectReferenceValue = bits;
            data.ApplyModifiedPropertiesWithoutUndo();

            data = new SerializedObject(play.GetComponent<PlayButtonPop>());
            data.FindProperty("feel").objectReferenceValue = feel;
            data.FindProperty("buttonVisual").objectReferenceValue = play;
            data.FindProperty("halo").objectReferenceValue = halo;
            data.FindProperty("rim").objectReferenceValue = rim;
            data.FindProperty("white").objectReferenceValue = white;
            data.FindProperty("shade").objectReferenceValue = shade;
            data.FindProperty("burst").objectReferenceValue = burst;
            Fill(data.FindProperty("haloSprites"), halos);
            Fill(data.FindProperty("rimSprites"), rims);
            Fill(data.FindProperty("whiteSprites"), whites);
            data.ApplyModifiedPropertiesWithoutUndo();

            AddToHomePage(menu.GetComponent<MenuPager>(), burstRect);
            EditorUtility.SetDirty(feel);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("030-g: thêm 030 Shade, 030 Rim, 030 Burst; đổi hình 030 Glow, 030 Flash; bỏ hình 030 Rays; gán PlayButtonPop.");
        }

        private static RectTransform Child(RectTransform parent, string name)
        {
            var found = parent.Find(name) as RectTransform;
            if (found == null)
            {
                var item = new GameObject(name, typeof(RectTransform));
                item.layer = parent.gameObject.layer;
                found = (RectTransform)item.transform;
                found.SetParent(parent, false);
            }

            return found;
        }

        // Lớp hình quanh nút: đặt theo tâm cha, ẩn sẵn, không đón chạm.
        private static Image Picture(RectTransform parent, string name, Sprite sprite, Vector2 size, Vector2 place)
        {
            var rect = Child(parent, name);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = place;
            rect.sizeDelta = size;
            var image = rect.GetComponent<Image>();
            if (image == null) { image = rect.gameObject.AddComponent<Image>(); }
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.raycastTarget = false;
            image.color = new Color(1, 1, 1, 0);
            image.enabled = false;
            EditorUtility.SetDirty(image);
            return image;
        }

        private static void Fill(SerializedProperty list, Sprite[] sprites)
        {
            list.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++) { list.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i]; }
        }

        // Lưới bọt phải trượt cùng trang chủ.
        private static void AddToHomePage(MenuPager pager, RectTransform item)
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
        }

        private static Sprite[] Sprites(string kind)
        {
            var result = new Sprite[Looks.Length];
            for (int i = 0; i < Looks.Length; i++) { result[i] = ImportSprite(Art + kind + Looks[i]); }
            return result;
        }

        private static Sprite ImportSprite(string pathWithoutExtension)
        {
            var importer = Importer(pathWithoutExtension);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(pathWithoutExtension + ".png");
        }

        private static Texture2D ImportBits(string pathWithoutExtension)
        {
            var importer = Importer(pathWithoutExtension);
            importer.textureType = TextureImporterType.Default;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(pathWithoutExtension + ".png");
        }

        private static TextureImporter Importer(string pathWithoutExtension)
        {
            var importer = AssetImporter.GetAtPath(pathWithoutExtension + ".png") as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu hình " + pathWithoutExtension + ".png"); }
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            return importer;
        }
    }
}
