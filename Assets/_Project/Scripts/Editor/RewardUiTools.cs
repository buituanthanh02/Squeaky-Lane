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
    // 023: dựng bảng Thắng kiểu nhận thưởng (chữ khen, sao, chồng xu, một nút Tiếp tục, dấu X)
    // và thanh trên main menu (ảnh đại diện, ô xu, ô mạng).
    // Chạy lại được. Chạy sau '021 UI/Apply Layout'. Gán luôn tiếng xu vào SfxCatalog.
    public static class RewardUiTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string Art = UiArt + "/Reward/";
        private const string Pack = UiArt + "/Sprites/Pack/";
        private const string ProfileArt = UiArt + "/Profile/";
        private const float CardWidth = 780;
        private const float CardHeight = 880;
        // Thân bảng bắt đầu ngay dưới dải tiêu đề, các hàng sát nhau cho gọn.
        private const float BodyTop = 92, BodyBottom = 54, RowSpacing = 12;
        private const float PillY = -196;
        private const float AvatarSize = 140;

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

            var coin = Import("coin_3d", Vector4.zero);
            var pileArt = Import("coin_pile_3d", Vector4.zero);
            var titleArt = Import("title_clean", Vector4.zero);
            var glowArt = Import("reward_glow", Vector4.zero);
            var holder = Import("coin_holder", new Vector4(70, 0, 70, 0));
            var podiumArt = Import("podium_blue", Vector4.zero);
            var frame = Import("avatar_frame", Vector4.zero, ProfileArt);
            var duck = Import("avatar_duck", Vector4.zero, ProfileArt);
            var heart = Import("heart_infinite_3d", Vector4.zero, ProfileArt);

            var card = Child(won, "013 Card");
            card.sizeDelta = new Vector2(CardWidth, CardHeight);
            var header = Child(card, "013 Header/013 Title").GetComponent<TMP_Text>();
            header.text = "Màn 1";
            var body = Child(card, "013 Body");
            var buttons = Child(body, "013 Buttons");
            body.offsetMin = new Vector2(body.offsetMin.x, BodyBottom);
            body.offsetMax = new Vector2(body.offsetMax.x, -BodyTop);
            var rows = body.GetComponent<VerticalLayoutGroup>();
            if (rows == null) { throw new InvalidOperationException("013 Body thiếu VerticalLayoutGroup."); }
            rows.spacing = RowSpacing;
            EditorUtility.SetDirty(rows);
            Hide(Child(buttons, "RestartButton"));
            Hide(Child(buttons, "SelectButton"));

            // Thân bảng xếp dọc theo mẫu: chữ khen to, "Phần thưởng:", chồng xu trên bệ, một nút lớn.
            var banner = Row(body, "023 Banner", 165);
            var bannerImage = Picture(banner, "Chữ khen", titleArt, new Vector2(680, 172));
            banner.SetSiblingIndex(0);

            var heading = Row(body, "025 RewardTitle", 62);
            var headingText = Label(heading, "Chữ", "Phần thưởng:", theme, 54);
            Stretch(headingText.rectTransform, Vector2.zero, Vector2.zero);
            heading.SetSiblingIndex(1);

            var reward = Row(body, "023 Reward", 330);
            reward.SetSiblingIndex(2);
            var glow = Picture(reward, "Quầng", glowArt, new Vector2(460, 460));
            glow.color = new Color(1, 1, 1, .55f);
            glow.transform.SetSiblingIndex(0);
            var podium = Picture(reward, "Bệ", podiumArt, new Vector2(520, 211));
            podium.rectTransform.anchoredPosition = new Vector2(0, -72);
            podium.transform.SetSiblingIndex(1);
            var pile = Picture(reward, "Chồng xu", pileArt, new Vector2(340, 268));
            pile.rectTransform.anchoredPosition = new Vector2(-4, 18);
            pile.transform.SetSiblingIndex(2);
            var amount = Label(reward, "Số xu", "20", theme, 112);
            amount.rectTransform.sizeDelta = new Vector2(240, 130);
            amount.rectTransform.anchoredPosition = new Vector2(112, -70);
            amount.transform.SetAsLastSibling();

            // Sao vẫn được ghi và hiện ở Chọn màn; bảng nhận thưởng không vẽ.
            Hide(wonText.rectTransform);
            // Một nút lớn, hẹp hơn thân bảng để chừa góc cho con dấu kỷ lục.
            var column = buttons.GetComponent<VerticalLayoutGroup>();
            if (column == null) { throw new InvalidOperationException("013 Buttons thiếu VerticalLayoutGroup."); }
            column.padding = new RectOffset(50, 50, 0, 0);
            var nextSize = next.GetComponent<LayoutElement>();
            nextSize.minHeight = nextSize.preferredHeight = 152;
            var nextText = next.GetComponentInChildren<TMP_Text>(true);
            nextText.enableAutoSizing = false;
            nextText.fontSize = 70;
            EditorUtility.SetDirty(column);
            EditorUtility.SetDirty(nextSize);
            EditorUtility.SetDirty(nextText);

            // Nút X góc phải trên của thẻ, cùng hành vi với Tiếp tục.
            var closeImage = Picture(card, "023 Close", RequireAsset<Sprite>(Pack + "ic_close.png"), new Vector2(130, 130));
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

            // Thanh trên cùng của main menu: ảnh đại diện, ô xu, ô mạng. Ảnh và mạng chỉ để xem, chưa bấm được.
            var avatar = Fresh(menu, "023 Avatar");
            AnchorTop(avatar, new Vector2(-380, PillY + (AvatarSize - 104) * .5f), new Vector2(AvatarSize, AvatarSize));
            Picture(avatar, "Ảnh", duck, new Vector2(AvatarSize - 20, AvatarSize - 20));
            Picture(avatar, "Khung", frame, new Vector2(AvatarSize, AvatarSize));

            var total = Pill(menu, "023 CoinPill", holder, -80, "Xu", coin, "Số tiền", "0", theme, 62, out var icon);
            // Chưa có luật mạng: bản đang phát triển luôn hiện vô hạn.
            Pill(menu, "023 LivesPill", holder, 300, "Tim", heart, "Số mạng", "Vô hạn", theme, 54, out _);

            // Nằm dưới trang Cài đặt, nếu không các ô này vẽ đè lên trang đó.
            var settings = Child(menu, "016 MenuSettings");
            foreach (var name in new[] { "023 Avatar", "023 CoinPill", "023 LivesPill" })
            {
                var item = Child(menu, name);
                int target = settings.GetSiblingIndex();
                if (item.GetSiblingIndex() > target) { item.SetSiblingIndex(target); }
            }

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
                only.FindProperty("compact").boolValue = true;
                only.ApplyModifiedPropertiesWithoutUndo();
            }

            AssignSound();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText("docs/handoff/021-scene-changes.md", "\n## 023 · Build Reward · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                "\n\nWon/013 Card: " + CardWidth + "×" + CardHeight + "; chữ khen to, Phần thưởng, bệ xu, nút Tiếp tục lớn, ẩn hàng sao; thêm 023 Banner, 023 Reward, 023 Close; ẩn RestartButton, SelectButton; ComboSummary.compact bật." +
                "\n016 MainMenu: 023 Avatar, 023 CoinPill, 023 LivesPill (dưới 016 MenuSettings), 023 CoinFly; 021 Logo xuống -304, cỡ 560×415. UIRoot: thêm RewardView; NavigationView.reward gán.\n");
            Debug.Log("023: đã dựng bảng nhận thưởng và thanh trên main menu.");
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

        // Một ô kem có biểu tượng nhô ra bên trái và chữ ở giữa.
        private static TMP_Text Pill(RectTransform menu, string name, Sprite holder, float x, string iconName, Sprite iconSprite,
            string labelName, string value, UiTheme theme, float size, out Image icon)
        {
            var pill = Fresh(menu, name);
            var image = Component<Image>(pill);
            image.sprite = holder;
            image.type = Image.Type.Sliced;
            image.raycastTarget = false;
            AnchorTop(pill, new Vector2(x, PillY), new Vector2(300, 104));
            icon = Picture(pill, iconName, iconSprite, new Vector2(132, 132));
            icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0, .5f);
            icon.rectTransform.anchoredPosition = new Vector2(10, 0);
            var label = Label(pill, labelName, value, theme, size);
            label.color = new Color32(38, 33, 78, 255);
            label.fontSharedMaterial = label.font.material;
            Stretch(label.rectTransform, new Vector2(70, 4), new Vector2(-20, -4));
            return label;
        }

        private static void AnchorTop(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, 1);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static Sprite Import(string name, Vector4 border, string folder = Art)
        {
            string path = folder + name + ".png";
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
