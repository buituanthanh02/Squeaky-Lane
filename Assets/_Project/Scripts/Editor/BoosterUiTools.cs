using System;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;
using static SqueakyLane.EditorTools.EditorAssets;
using Object = UnityEngine.Object;

namespace SqueakyLane.EditorTools
{
    // 029: dựng bốn ô booster, hộp "Tính năng mới" và "Mua 1 lượt", băng chọn xe, lớp băng giá,
    // băng chữ độ khó và nút màn theo độ khó ở trang chủ. Hình ở bước này là hình tạm lấy từ bộ đang có.
    // Chạy lại được: cái đã có thì giữ nguyên (chỉ gán lại tham chiếu). Chạy sau mọi menu dựng UI cũ.
    public static class BoosterUiTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        private const string Pack = UiArt + "/Sprites/Pack/";
        private const float SlotSpacing = 224, SlotHeight = 142;

        private static StringBuilder report;

        [MenuItem("Tools/Squeaky Lane/029 UI/Build Boosters")]
        public static void Build()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var data = new SerializedObject(nav);
            report = new StringBuilder();

            var playing = Group(data, "playing");
            var hud = BuildSlots(data, playing);
            var dialogs = BuildDialogs(data, playing);
            var difficulty = BuildDifficulty(data, playing);

            data.FindProperty("boosterHud").objectReferenceValue = hud;
            data.FindProperty("boosterDialogs").objectReferenceValue = dialogs;
            data.FindProperty("difficultyView").objectReferenceValue = difficulty;
            data.ApplyModifiedPropertiesWithoutUndo();

            if (report.Length == 0)
            {
                Debug.Log("029: giao diện booster đã có, không đổi gì.");
                return;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 029 · Build Boosters · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n\n" + report);
            Debug.Log("029: đã dựng giao diện booster; ghi thay đổi ở " + ReportPath);
        }

        private static BoosterHud BuildSlots(SerializedObject data, RectTransform playing)
        {
            var undo = (RectTransform)((Button)data.FindProperty("undoButton").objectReferenceValue).transform;
            var solve = playing.Find("029 Solve") as RectTransform;
            if (solve == null)
            {
                solve = Child(playing, "HintButton");
                solve.name = "029 Solve";
                undo.anchoredPosition = new Vector2(-1.5f * SlotSpacing, SlotHeight);
                solve.anchoredPosition = new Vector2(1.5f * SlotSpacing, SlotHeight);
                Note(undo, "dời sang ô thứ nhất " + undo.anchoredPosition);
                Note(solve, "đổi tên từ HintButton, dời sang ô thứ tư " + solve.anchoredPosition);
            }

            var freeze = Slot(playing, solve, "029 Freeze", -.5f);
            var crane = Slot(playing, solve, "029 Crane", .5f);
            var slots = new[]
            {
                Wire(freeze, BoosterKind.Freeze, Pack + "ic_clock.png"),
                Wire(crane, BoosterKind.Crane, Pack + "ic_settings.png"),
                Wire(solve, BoosterKind.Solve, null),
            };

            var hud = playing.GetComponent<BoosterHud>();
            if (hud == null)
            {
                hud = playing.gameObject.AddComponent<BoosterHud>();
                Note(playing, "thêm component BoosterHud");
            }

            var so = new SerializedObject(hud);
            var list = so.FindProperty("slots");
            list.arraySize = slots.Length;
            for (int i = 0; i < slots.Length; i++) { list.GetArrayElementAtIndex(i).objectReferenceValue = slots[i]; }
            BuildAim(data, playing, so);
            BuildFrost(playing, so);
            so.ApplyModifiedPropertiesWithoutUndo();
            return hud;
        }

        private static RectTransform Slot(RectTransform playing, RectTransform source, string name, float place)
        {
            var found = playing.Find(name) as RectTransform;
            if (found != null) { return found; }
            found = Copy(source, playing, name);
            found.SetSiblingIndex(source.GetSiblingIndex());
            found.anchoredPosition = new Vector2(place * SlotSpacing, SlotHeight);
            Note(found, "ô mới (nhân từ 029 Solve) " + found.anchoredPosition);
            return found;
        }

        private static BoosterSlot Wire(RectTransform item, BoosterKind kind, string iconPath)
        {
            var existing = item.GetComponent<BoosterSlot>();
            // Ô nhân bản mang theo component và khóa của ô gốc: gán lại theo con của chính nó.
            var visual = Child(item, "013 ButtonVisual");
            var body = Child(visual, "013 Body").GetComponent<Image>();
            var icon = Child(visual, "013 Icon").GetComponent<Image>();
            var badge = Child(visual, "013 Badge");
            if (iconPath != null && existing == null)
            {
                icon.sprite = RequireAsset<Sprite>(iconPath);
                icon.preserveAspect = true;
            }

            var lockRoot = visual.Find("029 Lock") as RectTransform;
            if (lockRoot == null)
            {
                lockRoot = Empty(visual, "029 Lock");
                Stretch(lockRoot, 0);
                Picture(lockRoot, "Icon", RequireAsset<Sprite>(Pack + "ic_locked.png"), new Vector2(0, 22), new Vector2(96, 96));
                var tag = Picture(lockRoot, "Tag", RequireAsset<Sprite>(Pack + "bg_info_holder_purple.png"), Vector2.zero, new Vector2(164, 58));
                tag.anchorMin = tag.anchorMax = new Vector2(.5f, 0);
                tag.anchoredPosition = new Vector2(0, 14);
                var template = item.parent.Find("013 MovesPill/MovesText").GetComponent<TMP_Text>();
                var words = Words(template, tag, "Chữ", "Màn 5", 34);
                Stretch(words.rectTransform, 0);
                lockRoot.gameObject.SetActive(false);
                Note(lockRoot, "ổ khóa + thẻ màn mở khóa");
            }

            var plus = visual.Find("029 Plus") as RectTransform;
            if (plus == null)
            {
                plus = Picture(visual, "029 Plus", RequireAsset<Sprite>(ButtonArtTools.Art + "btn_green.png"), Vector2.zero, new Vector2(88, 80));
                plus.anchorMin = plus.anchorMax = new Vector2(1, 0);
                plus.anchoredPosition = new Vector2(-12, 22);
                plus.GetComponent<Image>().pixelsPerUnitMultiplier = 5;
                var template = badge.Find("013 BadgeText").GetComponent<TMP_Text>();
                var words = Words(template, plus, "Chữ", "+", 56);
                Stretch(words.rectTransform, 0);
                plus.gameObject.SetActive(false);
                Note(plus, "dấu + khi hết lượt");
            }

            var slot = existing != null ? existing : item.gameObject.AddComponent<BoosterSlot>();
            var so = new SerializedObject(slot);
            so.FindProperty("kind").enumValueIndex = (int)kind;
            so.FindProperty("button").objectReferenceValue = item.GetComponent<Button>();
            so.FindProperty("body").objectReferenceValue = body;
            so.FindProperty("icon").objectReferenceValue = icon;
            so.FindProperty("badge").objectReferenceValue = badge.gameObject;
            so.FindProperty("badgeText").objectReferenceValue = badge.Find("013 BadgeText").GetComponent<TMP_Text>();
            so.FindProperty("plus").objectReferenceValue = plus.gameObject;
            so.FindProperty("lockRoot").objectReferenceValue = lockRoot.gameObject;
            so.FindProperty("lockText").objectReferenceValue = lockRoot.Find("Tag/Chữ").GetComponent<TMP_Text>();
            if (so.FindProperty("openBody").objectReferenceValue == null)
            {
                so.FindProperty("openBody").objectReferenceValue = body.sprite;
                so.FindProperty("lockedBody").objectReferenceValue = body.sprite;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            return slot;
        }

        // Băng "chạm vào xe cần cẩu" nằm ở chỗ bong bóng thông báo, kèm nút X để thôi.
        private static void BuildAim(SerializedObject data, RectTransform playing, SerializedObject hud)
        {
            var aim = playing.Find("029 Aim") as RectTransform;
            if (aim == null)
            {
                var bubble = Child(playing, "013 MessageBubble");
                aim = Picture(playing, "029 Aim", bubble.Find("013 Skin").GetComponent<Image>().sprite, Vector2.zero, new Vector2(820, 130));
                aim.anchorMin = aim.anchorMax = new Vector2(.5f, 1);
                aim.anchoredPosition = new Vector2(0, -300);
                aim.GetComponent<Image>().raycastTarget = true;
                var words = Words(bubble.Find("MessageText").GetComponent<TMP_Text>(), aim, "Chữ", "Chạm vào xe cần cẩu", 46);
                Stretch(words.rectTransform, 0);
                words.rectTransform.offsetMax = new Vector2(-90, 0);
                var close = Copy(Child(Group(data, "confirmDialog"), "028 Card/028 Close"), aim, "Thôi");
                close.anchorMin = close.anchorMax = new Vector2(1, .5f);
                close.anchoredPosition = new Vector2(-24, 0);
                close.sizeDelta = new Vector2(100, 100);
                var group = aim.gameObject.AddComponent<CanvasGroup>();
                group.alpha = 0;
                group.interactable = group.blocksRaycasts = false;
                Note(aim, "băng chọn xe cho Xe cẩu");
            }

            hud.FindProperty("aim").objectReferenceValue = aim.GetComponent<CanvasGroup>();
            hud.FindProperty("aimText").objectReferenceValue = aim.Find("Chữ").GetComponent<TMP_Text>();
            hud.FindProperty("aimCancel").objectReferenceValue = aim.Find("Thôi").GetComponent<Button>();
        }

        // Lớp phủ xanh băng trên HUD, số giây còn lại đứng dưới đồng hồ.
        private static void BuildFrost(RectTransform playing, SerializedObject hud)
        {
            var frost = playing.Find("029 Frost") as RectTransform;
            if (frost == null)
            {
                frost = Empty(playing, "029 Frost");
                Stretch(frost, 0);
                // Vẽ trên cùng của HUD: lớp băng mỏng phủ cả nút, không chặn chạm.
                frost.SetAsLastSibling();
                var tint = Empty(frost, "Phủ băng");
                Stretch(tint, -400);
                var image = tint.gameObject.AddComponent<Image>();
                image.color = new Color(.62f, .88f, 1f, .14f);
                image.raycastTarget = false;
                var template = playing.Find("013 LevelPill/LevelTitle").GetComponent<TMP_Text>();
                var seconds = Words(template, frost, "Giây", "10s", 70);
                var rect = seconds.rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
                rect.pivot = new Vector2(0, 1);
                rect.anchoredPosition = new Vector2(80, -232);
                rect.sizeDelta = new Vector2(150, 80);
                seconds.color = new Color(.55f, .9f, 1f);
                var group = frost.gameObject.AddComponent<CanvasGroup>();
                group.alpha = 0;
                group.interactable = group.blocksRaycasts = false;
                Note(frost, "lớp phủ băng và số giây đóng băng");
            }

            hud.FindProperty("frost").objectReferenceValue = frost.GetComponent<CanvasGroup>();
            // Đã dựng lớp băng đầy đủ (029 Apply Frost Art) thì chữ đếm do FrostView giữ.
            var simple = frost.Find("Giây");
            hud.FindProperty("frostText").objectReferenceValue = simple != null ? simple.GetComponent<TMP_Text>() : null;
        }

        // Hai hộp nhân từ hộp "Rời màn?" để cùng khung, nút và chữ.
        private static BoosterDialogs BuildDialogs(SerializedObject data, RectTransform playing)
        {
            var safe = (RectTransform)playing.parent;
            var root = safe.Find("029 Booster Dialogs") as RectTransform;
            if (root == null)
            {
                root = Empty(safe, "029 Booster Dialogs");
                Stretch(root, 0);
                // Ngay trên HUD và dưới hộp Tạm dừng để Tạm dừng che được.
                root.SetSiblingIndex(playing.GetSiblingIndex() + 1);
                Note(root, "gốc hai hộp booster");
            }

            var confirm = Group(data, "confirmDialog");
            var unlock = root.Find("Unlock") as RectTransform;
            if (unlock == null)
            {
                unlock = Copy(confirm, root, "Unlock");
                var card = Child(unlock, "028 Card");
                card.name = "Card";
                Say(Child(card, "Header/Title"), "Tính năng mới!");
                var inset = Child(card, "Inset");
                var icon = Child(inset, "Mất tim");
                icon.name = "Icon";
                icon.sizeDelta = new Vector2(320, 320);
                icon.anchoredPosition = new Vector2(0, 100);
                icon.GetComponent<Image>().preserveAspect = true;
                var rays = Picture(inset, "Tia", null, icon.anchoredPosition, new Vector2(580, 580));
                rays.anchorMin = icon.anchorMin;
                rays.anchorMax = icon.anchorMax;
                rays.anchoredPosition = icon.anchoredPosition;
                rays.SetSiblingIndex(0);
                rays.GetComponent<Image>().enabled = false;
                var title = Child(inset, "Cảnh báo");
                title.name = "Tên";
                title.anchoredPosition = new Vector2(0, -130);
                title.sizeDelta = new Vector2(620, 90);
                var text = Copy(title, inset, "Mô tả");
                text.anchoredPosition = new Vector2(0, -225);
                text.GetComponent<TMP_Text>().fontSize = 44;
                Say(title, "Đóng băng giờ");
                Say(text, "Đồng hồ đứng yên 10 giây.");
                var next = Child(card, "028 Stay");
                next.name = "Tiếp tục";
                Say((RectTransform)next.GetComponentInChildren<TMP_Text>(true).transform, "Tiếp tục");
                Object.DestroyImmediate(Child(card, "028 Leave").gameObject);
                Object.DestroyImmediate(Child(card, "028 Close").gameObject);
                card.sizeDelta -= new Vector2(0, 170);
                Hidden(unlock);
                Note(unlock, "hộp Tính năng mới");
            }

            var buy = root.Find("Buy") as RectTransform;
            if (buy == null)
            {
                buy = Copy(confirm, root, "Buy");
                var card = Child(buy, "028 Card");
                card.name = "Card";
                Say(Child(card, "Header/Title"), "Hết lượt!");
                var inset = Child(card, "Inset");
                var icon = Child(inset, "Mất tim");
                icon.name = "Icon";
                icon.sizeDelta = new Vector2(280, 280);
                icon.anchoredPosition = new Vector2(0, 40);
                icon.GetComponent<Image>().preserveAspect = true;
                var title = Child(inset, "Cảnh báo");
                title.name = "Tên";
                title.anchoredPosition = new Vector2(0, -140);
                title.sizeDelta = new Vector2(620, 80);
                var text = Copy(title, inset, "Mô tả");
                text.anchoredPosition = new Vector2(0, -225);
                text.sizeDelta = new Vector2(620, 80);
                var label = text.GetComponent<TMP_Text>();
                label.fontSize = 40;
                label.enableAutoSizing = false;
                Say(title, "Xe cẩu");
                Say(text, "Chọn một xe, cẩu nhấc ra khỏi bãi.");
                var coins = Copy(Child(Group(data, "mainMenu"), "023 CoinPill"), inset, "Xu");
                coins.anchorMin = coins.anchorMax = new Vector2(.5f, 1);
                coins.anchoredPosition = new Vector2(0, -75);
                var accept = Child(card, "028 Stay");
                accept.name = "Mua";
                Say((RectTransform)accept.GetComponentInChildren<TMP_Text>(true).transform, "Mua  40");
                var coin = Picture(accept, "Đồng xu", coins.Find("Xu").GetComponent<Image>().sprite, Vector2.zero, new Vector2(96, 96));
                coin.anchorMin = coin.anchorMax = new Vector2(1, .5f);
                coin.anchoredPosition = new Vector2(-92, 0);
                coin.GetComponent<Image>().preserveAspect = true;
                Object.DestroyImmediate(Child(card, "028 Leave").gameObject);
                Child(card, "028 Close").name = "Đóng";
                card.sizeDelta -= new Vector2(0, 170);
                Hidden(buy);
                Note(buy, "hộp Mua 1 lượt");
            }

            var dialogs = root.GetComponent<BoosterDialogs>();
            if (dialogs == null) { dialogs = root.gameObject.AddComponent<BoosterDialogs>(); }
            var so = new SerializedObject(dialogs);
            so.FindProperty("unlock").objectReferenceValue = unlock.GetComponent<CanvasGroup>();
            so.FindProperty("unlockName").objectReferenceValue = Child(unlock, "Card/Inset/Tên").GetComponent<TMP_Text>();
            so.FindProperty("unlockText").objectReferenceValue = Child(unlock, "Card/Inset/Mô tả").GetComponent<TMP_Text>();
            so.FindProperty("unlockIcon").objectReferenceValue = Child(unlock, "Card/Inset/Icon").GetComponent<Image>();
            so.FindProperty("unlockRays").objectReferenceValue = Child(unlock, "Card/Inset/Tia");
            so.FindProperty("unlockPop").objectReferenceValue = Child(unlock, "Card/Inset/Icon");
            so.FindProperty("unlockButton").objectReferenceValue = Child(unlock, "Card/Tiếp tục").GetComponent<Button>();
            so.FindProperty("buy").objectReferenceValue = buy.GetComponent<CanvasGroup>();
            so.FindProperty("buyName").objectReferenceValue = Child(buy, "Card/Inset/Tên").GetComponent<TMP_Text>();
            so.FindProperty("buyText").objectReferenceValue = Child(buy, "Card/Inset/Mô tả").GetComponent<TMP_Text>();
            so.FindProperty("buyPrice").objectReferenceValue = Child(buy, "Card/Mua").GetComponentInChildren<TMP_Text>(true);
            so.FindProperty("buyCoins").objectReferenceValue = Child(buy, "Card/Inset/Xu/Số tiền").GetComponent<TMP_Text>();
            so.FindProperty("buyIcon").objectReferenceValue = Child(buy, "Card/Inset/Icon").GetComponent<Image>();
            so.FindProperty("buyButton").objectReferenceValue = Child(buy, "Card/Mua").GetComponent<Button>();
            so.FindProperty("buyClose").objectReferenceValue = Child(buy, "Card/Đóng").GetComponent<Button>();
            so.ApplyModifiedPropertiesWithoutUndo();
            return dialogs;
        }

        private static DifficultyView BuildDifficulty(SerializedObject data, RectTransform playing)
        {
            var safe = (RectTransform)playing.parent;
            var menu = Group(data, "mainMenu");
            var root = safe.Find("029 Difficulty") as RectTransform;
            if (root == null)
            {
                root = Empty(safe, "029 Difficulty");
                Stretch(root, 0);
                root.SetSiblingIndex(playing.GetSiblingIndex() + 1);
                var splash = Empty(root, "Splash");
                Stretch(splash, 0);
                var dim = Empty(splash, "Tối");
                Stretch(dim, -400);
                dim.gameObject.AddComponent<Image>().color = new Color(.04f, .02f, .12f, .6f);
                var card = Empty(splash, "Card");
                card.sizeDelta = new Vector2(900, 520);
                Picture(card, "Ruy băng", RequireAsset<Sprite>(ButtonArtTools.Art + "btn_red.png"), new Vector2(0, -60), new Vector2(880, 270));
                Picture(card, "Huy hiệu", null, new Vector2(0, 170), new Vector2(260, 260)).GetComponent<Image>().preserveAspect = true;
                var template = playing.Find("013 LevelPill/LevelTitle").GetComponent<TMP_Text>();
                var words = Words(template, card, "Chữ", "MÀN KHÓ", 96);
                words.rectTransform.anchoredPosition = new Vector2(0, -55);
                words.rectTransform.sizeDelta = new Vector2(820, 160);
                var group = splash.gameObject.AddComponent<CanvasGroup>();
                group.alpha = 0;
                group.interactable = group.blocksRaycasts = false;
                Note(root, "băng chữ độ khó khi vào màn");
            }

            var play = BuildLevelButton(menu);

            var view = root.GetComponent<DifficultyView>();
            if (view == null) { view = root.gameObject.AddComponent<DifficultyView>(); }
            var so = new SerializedObject(view);
            so.FindProperty("homeButton").objectReferenceValue = play.GetComponent<Image>();
            so.FindProperty("homeLevel").objectReferenceValue = play.Find("016 PlayLabel").GetComponent<TMP_Text>();
            so.FindProperty("homeName").objectReferenceValue = play.Find("029 Độ khó").GetComponent<TMP_Text>();
            so.FindProperty("homeBadge").objectReferenceValue = play.Find("029 Huy hiệu").GetComponent<Image>();
            var pill = playing.Find("013 LevelPill/013 Skin").GetComponent<Image>();
            so.FindProperty("hudPlate").objectReferenceValue = pill;
            Defaults(so, "homeSprites", Button("btn_green"), Button("btn_red"), Button("btn_orange"));
            Defaults(so, "hudSprites", pill.sprite, Button("btn_red"), Button("btn_orange"));
            Defaults(so, "cellSprites", null, Button("btn_red"), Button("btn_orange"));
            Defaults(so, "ribbons", Button("btn_red"), Button("btn_orange"));
            so.FindProperty("splash").objectReferenceValue = root.Find("Splash").GetComponent<CanvasGroup>();
            so.FindProperty("splashRibbon").objectReferenceValue = root.Find("Splash/Card/Ruy băng").GetComponent<Image>();
            so.FindProperty("splashBadge").objectReferenceValue = root.Find("Splash/Card/Huy hiệu").GetComponent<Image>();
            so.FindProperty("splashText").objectReferenceValue = root.Find("Splash/Card/Chữ").GetComponent<TMP_Text>();
            so.FindProperty("splashCard").objectReferenceValue = (RectTransform)root.Find("Splash/Card");
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        // Trang chủ chỉ có một nút vào màn: chính 016 PlayButton, to hơn, ghi số màn và độ khó.
        // Chạy một lần (nhận biết bằng dòng "029 Độ khó"); khay số màn của bản dựng trước được gỡ.
        private static RectTransform BuildLevelButton(RectTransform menu)
        {
            var play = Child(menu, "016 PlayButton");
            if (play.Find("029 Độ khó") != null) { return play; }
            play.anchoredPosition = new Vector2(play.anchoredPosition.x, 640);
            play.sizeDelta = new Vector2(600, 280);
            var level = Child(play, "016 PlayLabel");
            level.anchorMin = level.anchorMax = new Vector2(.5f, .5f);
            level.anchoredPosition = new Vector2(0, 34);
            level.sizeDelta = new Vector2(520, 120);
            var words = level.GetComponent<TMP_Text>();
            words.text = "MÀN 1";
            words.enableAutoSizing = false;
            words.fontSize = 100;
            var name = Words(words, play, "029 Độ khó", "", 48);
            name.rectTransform.anchoredPosition = new Vector2(0, -56);
            name.rectTransform.sizeDelta = new Vector2(520, 60);
            var badge = Picture(play, "029 Huy hiệu", null, new Vector2(0, 140), new Vector2(156, 156));
            badge.GetComponent<Image>().preserveAspect = true;
            badge.GetComponent<Image>().enabled = false;
            Note(play, "thành nút màn duy nhất: " + play.anchoredPosition + " cỡ " + play.sizeDelta + "; thêm dòng độ khó và huy hiệu");

            var tray = menu.Find("029 Tray") as RectTransform;
            if (tray != null)
            {
                LeaveHomePage(menu, tray);
                Note(tray, "gỡ khay số màn (người làm yêu cầu trang chủ chỉ có một nút)");
                Object.DestroyImmediate(tray.gameObject);
            }

            return play;
        }

        // Gỡ khỏi danh sách phần tử của trang chủ trước khi hủy, để menu ba trang không giữ tham chiếu rỗng.
        private static void LeaveHomePage(RectTransform menu, RectTransform item)
        {
            var pager = menu.GetComponent<MenuPager>();
            if (pager == null) { return; }
            var so = new SerializedObject(pager);
            var items = so.FindProperty("pages").GetArrayElementAtIndex(MenuPager.Home).FindPropertyRelative("items");
            for (int i = items.arraySize - 1; i >= 0; i--)
            {
                var element = items.GetArrayElementAtIndex(i);
                if (element.objectReferenceValue != item) { continue; }
                element.objectReferenceValue = null;
                items.DeleteArrayElementAtIndex(i);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Sprite Button(string name) => RequireAsset<Sprite>(ButtonArtTools.Art + name + ".png");

        // Mảng hình chỉ điền khi còn trống: hình đã thay bằng tay hoặc bằng menu khác được giữ.
        private static void Defaults(SerializedObject so, string field, params Sprite[] sprites)
        {
            var list = so.FindProperty(field);
            if (list.arraySize > 0) { return; }
            list.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++) { list.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i]; }
        }

        private static RectTransform Empty(Transform parent, string name)
        {
            var item = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            item.gameObject.layer = parent.gameObject.layer;
            item.SetParent(parent, false);
            return item;
        }

        private static RectTransform Picture(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
        {
            var item = Empty(parent, name);
            item.anchoredPosition = position;
            item.sizeDelta = size;
            var image = item.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            if (sprite != null && sprite.border != Vector4.zero)
            {
                image.type = Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = 2;
            }

            return item;
        }

        // Nhân một chữ đã có để giữ font, viền và màu.
        private static TMP_Text Words(TMP_Text template, Transform parent, string name, string value, float size)
        {
            var copy = (RectTransform)Object.Instantiate(template.gameObject, parent, false).transform;
            copy.name = name;
            copy.gameObject.SetActive(true);
            copy.anchorMin = copy.anchorMax = copy.pivot = new Vector2(.5f, .5f);
            copy.anchoredPosition = Vector2.zero;
            var text = copy.GetComponent<TMP_Text>();
            text.text = value;
            text.enableAutoSizing = false;
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            return text;
        }

        private static void Say(RectTransform item, string value)
        {
            var label = item.GetComponent<TMP_Text>();
            label.text = value;
            EditorUtility.SetDirty(label);
        }

        private static void Hidden(RectTransform item)
        {
            var group = item.GetComponent<CanvasGroup>();
            group.alpha = 0;
            group.interactable = group.blocksRaycasts = false;
        }

        private static void Stretch(RectTransform item, float inset)
        {
            item.anchorMin = Vector2.zero;
            item.anchorMax = Vector2.one;
            item.offsetMin = new Vector2(inset, inset);
            item.offsetMax = new Vector2(-inset, -inset);
        }

        private static RectTransform Copy(RectTransform source, Transform parent, string name)
        {
            var copy = (RectTransform)Object.Instantiate(source.gameObject, parent, false).transform;
            copy.name = name;
            return copy;
        }

        private static void Note(RectTransform rect, string change)
        {
            report.AppendLine(rect.parent.name + "/" + rect.name + " · " + change);
        }

        private static RectTransform Group(SerializedObject data, string field)
        {
            var value = data.FindProperty(field).objectReferenceValue as Component;
            if (value == null) { throw new InvalidOperationException("NavigationView thiếu " + field); }
            return (RectTransform)value.transform;
        }

        private static RectTransform Child(Transform parent, string path)
        {
            var found = parent.Find(path) as RectTransform;
            if (found == null) { throw new InvalidOperationException("Thiếu " + parent.name + "/" + path); }
            return found;
        }
    }
}
