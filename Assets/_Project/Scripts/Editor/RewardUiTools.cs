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
    // 023: dựng bảng Thắng kiểu nhận thưởng (chữ khen, sao, chồng xu, một nút Tiếp tục, dấu X) và ô tiền ở main menu.
    // Chạy lại được. Chạy sau '021 UI/Apply Layout'. Gán luôn tiếng xu vào SfxCatalog.
    public static class RewardUiTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string Art = UiArt + "/Reward/";
        private const string Pack = UiArt + "/Sprites/Pack/";
        private const float CardHeight = 1120;

        [MenuItem("Tools/Squeaky Lane/023 UI/Build Reward")]
        public static void Build()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var theme = RequireAsset<UiTheme>(UiThemePath);
            var data = new SerializedObject(nav);
            var won = (RectTransform)((CanvasGroup)data.FindProperty("won").objectReferenceValue).transform;
            var menu = (RectTransform)((CanvasGroup)data.FindProperty("mainMenu").objectReferenceValue).transform;
            var next = (Button)data.FindProperty("nextButton").objectReferenceValue;
            var wonText = (TMP_Text)data.FindProperty("wonText").objectReferenceValue;

            var coin = Import("coin", Vector4.zero);
            var pileArt = Import("coin_pile", Vector4.zero);
            var titleArt = Import("title_clean", Vector4.zero);
            var glowArt = Import("reward_glow", Vector4.zero);
            var holder = Import("coin_holder", new Vector4(70, 0, 70, 0));

            var card = Child(won, "013 Card");
            card.sizeDelta = new Vector2(card.sizeDelta.x, CardHeight);
            var header = Child(card, "013 Header/013 Title").GetComponent<TMP_Text>();
            header.text = "Màn 1";
            var body = Child(card, "013 Body");
            var buttons = Child(body, "013 Buttons");
            Hide(Child(buttons, "RestartButton"));
            Hide(Child(buttons, "SelectButton"));

            // Thân bảng xếp dọc: chữ khen, sao, phần thưởng, (huy hiệu kỷ lục chen vào), nút.
            var banner = Row(body, "023 Banner", 190);
            var bannerImage = Picture(banner, "Chữ khen", titleArt, new Vector2(700, 190));
            banner.SetSiblingIndex(0);
            wonText.transform.SetSiblingIndex(1);

            var reward = Row(body, "023 Reward", 390);
            reward.SetSiblingIndex(2);
            var glow = Picture(reward, "Quầng", glowArt, new Vector2(520, 520));
            glow.color = new Color(1, 1, 1, .55f);
            var pile = Picture(reward, "Chồng xu", pileArt, new Vector2(430, 340));
            pile.rectTransform.anchoredPosition = new Vector2(0, 14);
            var amount = Label(reward, "Số xu", "+20", theme, 96);
            amount.rectTransform.sizeDelta = new Vector2(300, 120);
            amount.rectTransform.anchoredPosition = new Vector2(120, -108);

            // Nút X góc phải trên của thẻ, cùng hành vi với Tiếp tục.
            var closeImage = Picture(card, "023 Close", RequireAsset<Sprite>(Pack + "ic_close.png"), new Vector2(150, 150));
            var closeRect = closeImage.rectTransform;
            closeRect.anchorMin = closeRect.anchorMax = Vector2.one;
            closeRect.anchoredPosition = new Vector2(-8, -6);
            var ignore = closeImage.GetComponent<LayoutElement>();
            if (ignore == null) { ignore = closeImage.gameObject.AddComponent<LayoutElement>(); }
            ignore.ignoreLayout = true;
            closeImage.raycastTarget = true;
            var close = closeImage.GetComponent<Button>();
            if (close == null) { close = closeImage.gameObject.AddComponent<Button>(); }
            close.targetGraphic = closeImage;
            closeRect.SetAsLastSibling();

            // Ô tiền ở main menu, giữa phía trên logo.
            var pill = Fresh(menu, "023 CoinPill");
            var pillImage = Component<Image>(pill);
            pillImage.sprite = holder;
            pillImage.type = Image.Type.Sliced;
            pillImage.raycastTarget = false;
            var top = new Vector2(.5f, 1);
            pill.anchorMin = pill.anchorMax = pill.pivot = top;
            pill.anchoredPosition = new Vector2(24, -196);
            pill.sizeDelta = new Vector2(300, 104);
            var icon = Picture(pill, "Xu", coin, new Vector2(132, 132));
            icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0, .5f);
            icon.rectTransform.anchoredPosition = new Vector2(10, 0);
            var total = Label(pill, "Số tiền", "0", theme, 62);
            total.color = new Color32(38, 33, 78, 255);
            total.fontSharedMaterial = total.font.material;
            Stretch(total.rectTransform, new Vector2(70, 4), new Vector2(-20, -4));
            var logo = menu.Find("021 Logo") as RectTransform;
            if (logo != null)
            {
                logo.anchoredPosition = new Vector2(0, -304);
                logo.sizeDelta = new Vector2(560, 415);
            }

            // Lớp vẽ xu bay: phủ menu, nằm trên cùng.
            var fly = Fresh(menu, "023 CoinFly");
            Stretch(fly, Vector2.zero, Vector2.zero);
            fly.SetAsLastSibling();

            var view = Component<RewardView>((RectTransform)nav.transform);
            var fields = new SerializedObject(view);
            fields.FindProperty("theme").objectReferenceValue = theme;
            var list = fields.FindProperty("continueButtons");
            list.arraySize = 2;
            list.GetArrayElementAtIndex(0).objectReferenceValue = next;
            list.GetArrayElementAtIndex(1).objectReferenceValue = close;
            fields.FindProperty("header").objectReferenceValue = header;
            fields.FindProperty("amount").objectReferenceValue = amount;
            fields.FindProperty("banner").objectReferenceValue = bannerImage.rectTransform;
            fields.FindProperty("pile").objectReferenceValue = pile.rectTransform;
            fields.FindProperty("glow").objectReferenceValue = glow.rectTransform;
            fields.FindProperty("totalLabel").objectReferenceValue = total;
            fields.FindProperty("totalIcon").objectReferenceValue = icon.rectTransform;
            fields.FindProperty("flyLayer").objectReferenceValue = fly;
            fields.FindProperty("coinSprite").objectReferenceValue = coin;
            fields.ApplyModifiedPropertiesWithoutUndo();
            data.Update();
            data.FindProperty("reward").objectReferenceValue = view;
            data.ApplyModifiedPropertiesWithoutUndo();

            var summary = card.GetComponent<ComboSummary>();
            if (summary != null)
            {
                var only = new SerializedObject(summary);
                only.FindProperty("recordOnly").boolValue = true;
                only.ApplyModifiedPropertiesWithoutUndo();
            }

            AssignSound();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText("docs/handoff/021-scene-changes.md", "\n## 023 · Build Reward · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                "\n\nWon/013 Card: cao " + CardHeight + "; thêm 023 Banner, 023 Reward, 023 Close; ẩn RestartButton, SelectButton; ComboSummary.recordOnly bật." +
                "\n016 MainMenu: thêm 023 CoinPill, 023 CoinFly; 021 Logo xuống -304, cỡ 560×415. UIRoot: thêm RewardView; NavigationView.reward gán.\n");
            Debug.Log("023: đã dựng bảng nhận thưởng và ô tiền.");
        }

        private static void AssignSound()
        {
            var catalog = RequireAsset<SfxCatalog>("Assets/_Project/Config/SfxCatalog.asset");
            var data = new SerializedObject(catalog);
            var entries = data.FindProperty("entries");
            SerializedProperty entry = null;
            for (int i = 0; i < entries.arraySize; i++)
            {
                if (entries.GetArrayElementAtIndex(i).FindPropertyRelative("cue").intValue == (int)SoundCue.Coin) { entry = entries.GetArrayElementAtIndex(i); }
            }

            if (entry == null)
            {
                entries.arraySize++;
                entry = entries.GetArrayElementAtIndex(entries.arraySize - 1);
                entry.FindPropertyRelative("cue").intValue = (int)SoundCue.Coin;
                entry.FindPropertyRelative("volume").floatValue = .55f;
                entry.FindPropertyRelative("pitchMin").floatValue = .96f;
                entry.FindPropertyRelative("pitchMax").floatValue = 1.08f;
                entry.FindPropertyRelative("cooldown").floatValue = .04f;
            }

            var clips = entry.FindPropertyRelative("clips");
            clips.arraySize = 1;
            clips.GetArrayElementAtIndex(0).objectReferenceValue = RequireAsset<AudioClip>("Assets/_Project/Audio/Sfx/sfx_coin.wav");
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssetIfDirty(catalog);
        }

        private static Sprite Import(string name, Vector4 border)
        {
            string path = Art + name + ".png";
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

        // Một hàng cao cố định trong thân bảng.
        private static RectTransform Row(RectTransform body, string name, float height)
        {
            var row = Fresh(body, name);
            var element = Component<LayoutElement>(row);
            element.minHeight = element.preferredHeight = height;
            row.sizeDelta = new Vector2(row.sizeDelta.x, height);
            return row;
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

        private static void Hide(RectTransform rect)
        {
            if (rect.gameObject.activeSelf) { rect.gameObject.SetActive(false); }
        }

        private static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = min;
            rect.offsetMax = max;
        }
    }
}
