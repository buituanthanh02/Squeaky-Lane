using System;
using System.IO;
using System.Text;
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
    // 029: đưa bộ hình đã DUYỆT (nháp của Codex ở Logs/029-art/ui) vào Assets và thay hình tạm.
    // Chạy sau '029 UI/Build Boosters'. Chạy lại được; chỉ đổi hình, không đụng bố cục trừ chỗ ghi trong báo cáo.
    public static class BoosterArtTools
    {
        private const string Draft = "Logs/029-art/ui/";
        private const string ButtonDraft = "Logs/029-art/button/";
        private const string Art = UiArt + "/Booster/";
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        // Đầu ngón trỏ ở (30, 17) tính từ góc trên trái của ảnh 384 px (phiếu 029-a).
        private static readonly Vector2 FingerTip = new Vector2(30f / 384, 1 - 17f / 384);

        private static readonly string[] Names =
        {
            "badge_hard", "badge_super", "cell_hard", "cell_super",
            "ic_boost_undo", "ic_boost_freeze", "ic_boost_crane", "ic_boost_solve", "slot_on", "slot_locked",
            "ic_lock", "lock_tag", "badge_count", "badge_plus", "hand", "banner_tip", "unlock_rays", "ribbon_hard", "ribbon_super",
        };

        [MenuItem("Tools/Squeaky Lane/029 UI/Apply Booster Art")]
        public static void Apply()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null || nav.Boosters == null) { throw new InvalidOperationException("Chạy '029 UI/Build Boosters' trước."); }

            EnsureFolder(UiArt + "/Booster");
            foreach (var name in Names)
            {
                var target = Art + name + ".png";
                if (File.Exists(target)) { continue; }
                if (!File.Exists(Draft + name + ".png")) { throw new InvalidOperationException("Thiếu hình nháp " + Draft + name + ".png"); }
                File.Copy(Draft + name + ".png", target);
            }

            AssetDatabase.Refresh();
            foreach (var name in Names) { Import(name); }

            var report = new StringBuilder();
            Dress(nav, Load, report);
            var theme = RequireAsset<UiTheme>(UiThemePath);
            var so = new SerializedObject(theme);
            var frames = so.FindProperty("tutorialTapFrames");
            frames.arraySize = 1;
            frames.GetArrayElementAtIndex(0).objectReferenceValue = Load("hand");
            so.FindProperty("tutorialDragHand").objectReferenceValue = Load("hand");
            so.FindProperty("tutorialTapPivot").vector2Value = FingerTip;
            so.FindProperty("tutorialDragPivot").vector2Value = FingerTip;
            so.FindProperty("tutorialTapSize").vector2Value = new Vector2(220, 220);
            so.FindProperty("tutorialDragSize").vector2Value = new Vector2(200, 200);
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 029 · Apply Booster Art · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n\n" + report
                + "UiTheme · bàn tay hướng dẫn đổi sang Art/UI/Booster/hand\n");
            Debug.Log("029: đã thay hình booster và độ khó.");
        }

        // Người làm cho sửa nút màn ngay (28/11), tách khỏi bộ hình booster còn chờ duyệt.
        // Hình ở Logs/029-art/button (phiếu 029-c; bản Siêu khó Claude dựng lại từ bản Khó) và huy hiệu của 029-a.
        [MenuItem("Tools/Squeaky Lane/029 UI/Apply Level Button Art")]
        public static void ApplyLevelButton()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null || nav.Difficulty == null) { throw new InvalidOperationException("Chạy '029 UI/Build Boosters' trước."); }

            EnsureFolder(UiArt + "/Booster");
            var names = new[] { "levelbtn_normal", "levelbtn_hard", "levelbtn_super", "badge_hard", "badge_super" };
            foreach (var name in names)
            {
                var source = (name.StartsWith("levelbtn_") ? ButtonDraft : Draft) + name + ".png";
                if (File.Exists(Art + name + ".png")) { continue; }
                if (!File.Exists(source)) { throw new InvalidOperationException("Thiếu hình nháp " + source); }
                File.Copy(source, Art + name + ".png");
            }

            AssetDatabase.Refresh();
            foreach (var name in names) { Import(name); }

            var view = new SerializedObject(nav.Difficulty);
            Set(view, "homeSprites", Load("levelbtn_normal"), Load("levelbtn_hard"), Load("levelbtn_super"));
            Set(view, "badges", Load("badge_hard"), Load("badge_super"));
            // Mặt nút của hình nằm cao hơn tâm ảnh (gờ đáy dày): chữ đặt theo mặt nút.
            view.FindProperty("normalLevelDrop").floatValue = 20;
            view.ApplyModifiedPropertiesWithoutUndo();

            var button = (Image)view.FindProperty("homeButton").objectReferenceValue;
            var report = new StringBuilder();
            Picture(button.transform, Load("levelbtn_normal"), report);
            Place((Component)view.FindProperty("homeLevel").objectReferenceValue, new Vector2(0, 32), report);
            Place((Component)view.FindProperty("homeName").objectReferenceValue, new Vector2(0, -40), report);
            Place((Component)view.FindProperty("homeBadge").objectReferenceValue, new Vector2(0, 146), report);

            if (report.Length == 0)
            {
                Debug.Log("029: nút màn đã đúng hình, không đổi gì.");
                return;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 029 · Apply Level Button Art · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n\n" + report);
            Debug.Log("029: đã thay hình nút màn.");
        }

        // Vệt lóa kéo ngang nút màn: một lớp phủ cùng hình nút, dùng shader UI Shine, nằm dưới chữ và huy hiệu.
        [MenuItem("Tools/Squeaky Lane/029 UI/Build Button Shine")]
        public static void BuildShine()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null || nav.Difficulty == null) { throw new InvalidOperationException("Chạy '029 UI/Build Boosters' trước."); }
            var view = new SerializedObject(nav.Difficulty);
            var button = (Image)view.FindProperty("homeButton").objectReferenceValue;
            if (button.transform.Find("029 Lóa") != null)
            {
                Debug.Log("029: nút màn đã có vệt lóa, không đổi gì.");
                return;
            }

            var shader = Shader.Find("SqueakyLane/UI Shine");
            if (shader == null) { throw new InvalidOperationException("Thiếu shader SqueakyLane/UI Shine"); }
            var materialPath = Art + "UiShine.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, materialPath);
            }

            var holder = new GameObject("029 Lóa", typeof(RectTransform), typeof(Image), typeof(ButtonShine));
            holder.layer = button.gameObject.layer;
            var area = (RectTransform)holder.transform;
            area.SetParent(button.transform, false);
            area.SetAsFirstSibling();
            area.anchorMin = Vector2.zero;
            area.anchorMax = Vector2.one;
            area.offsetMin = area.offsetMax = Vector2.zero;
            var overlay = holder.GetComponent<Image>();
            overlay.sprite = button.sprite;
            overlay.material = material;
            overlay.raycastTarget = false;
            overlay.enabled = false;

            var shine = new SerializedObject(holder.GetComponent<ButtonShine>());
            shine.FindProperty("source").objectReferenceValue = button;
            shine.FindProperty("overlay").objectReferenceValue = overlay;
            shine.FindProperty("feel").objectReferenceValue = RequireAsset<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
            shine.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 029 · Build Button Shine · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                + "\n\n016 PlayButton/029 Lóa (Image dùng material UiShine, ButtonShine): vệt lóa kéo ngang nút màn\n");
            Debug.Log("029: đã gắn vệt lóa cho nút màn.");
        }

        private static void Place(Component part, Vector2 position, StringBuilder report)
        {
            var rect = (RectTransform)part.transform;
            if (rect.anchoredPosition == position) { return; }
            report.AppendLine(rect.parent.name + "/" + rect.name + " · vị trí " + rect.anchoredPosition + " → " + position);
            rect.anchoredPosition = position;
            EditorUtility.SetDirty(rect);
        }

        // Thay hình trên các object đang mở. load cho phép dùng hình trong Assets (menu) hoặc hình nạp tạm (xem thử trong Play).
        public static void Dress(NavigationView nav, Func<string, Sprite> load, StringBuilder report)
        {
            var data = new SerializedObject(nav);
            var undo = (Button)data.FindProperty("undoButton").objectReferenceValue;
            var visual = undo.transform.Find("013 ButtonVisual");
            Picture(visual.Find("013 Body"), load("slot_on"), report);
            Picture(visual.Find("013 Icon"), load("ic_boost_undo"), report);
            Picture(visual.Find("013 Badge/013 Skin"), load("badge_count"), report);

            foreach (var slot in nav.Boosters.GetComponentsInChildren<BoosterSlot>(true))
            {
                var item = slot.transform.Find("013 ButtonVisual");
                string icon = "ic_boost_" + slot.Kind.ToString().ToLowerInvariant();
                var so = new SerializedObject(slot);
                so.FindProperty("openBody").objectReferenceValue = load("slot_on");
                so.FindProperty("lockedBody").objectReferenceValue = load("slot_locked");
                so.ApplyModifiedPropertiesWithoutUndo();
                Picture(item.Find("013 Body"), load("slot_on"), report);
                Picture(item.Find("013 Icon"), load(icon), report);
                Picture(item.Find("013 Badge/013 Skin"), load("badge_count"), report);
                Picture(item.Find("029 Lock/Icon"), load("ic_lock"), report);
                Picture(item.Find("029 Lock/Tag"), load("lock_tag"), report);
                Picture(item.Find("029 Plus"), load("badge_plus"), report);
                // Hình dấu + đã vẽ sẵn dấu, bỏ chữ tạm.
                var words = item.Find("029 Plus/Chữ");
                if (words != null) { Object.DestroyImmediate(words.gameObject); }
                var plus = (RectTransform)item.Find("029 Plus");
                plus.sizeDelta = new Vector2(80, 80);
            }

            var aim = nav.Boosters.transform.Find("029 Aim");
            Picture(aim, load("banner_tip"), report);

            var rays = nav.Dialogs.transform.Find("Unlock/Card/Inset/Tia").GetComponent<Image>();
            rays.sprite = load("unlock_rays");
            rays.enabled = true;
            EditorUtility.SetDirty(rays);

            var view = new SerializedObject(nav.Difficulty);
            Set(view, "badges", load("badge_hard"), load("badge_super"));
            var pill = (Image)view.FindProperty("hudPlate").objectReferenceValue;
            var normalPill = view.FindProperty("hudSprites").GetArrayElementAtIndex(0).objectReferenceValue as Sprite;
            Set(view, "hudSprites", normalPill != null ? normalPill : pill.sprite, load("cell_hard"), load("cell_super"));
            Set(view, "cellSprites", null, load("cell_hard"), load("cell_super"));
            Set(view, "ribbons", load("ribbon_hard"), load("ribbon_super"));
            view.ApplyModifiedPropertiesWithoutUndo();

            var ribbon = (Image)view.FindProperty("splashRibbon").objectReferenceValue;
            Picture(ribbon.transform, load("ribbon_hard"), report);
            ribbon.rectTransform.sizeDelta = new Vector2(900, 281);
        }

        private static void Set(SerializedObject so, string field, params Sprite[] sprites)
        {
            var list = so.FindProperty(field);
            list.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++) { list.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i]; }
        }

        private static void Picture(Transform item, Sprite sprite, StringBuilder report)
        {
            var image = item != null ? item.GetComponent<Image>() : null;
            if (image == null) { throw new InvalidOperationException("Thiếu object hình " + (item != null ? item.name : "null")); }
            if (image.sprite == sprite) { return; }
            image.sprite = sprite;
            image.type = sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            image.pixelsPerUnitMultiplier = sprite.border != Vector4.zero ? 2 : 1;
            image.color = Color.white;
            EditorUtility.SetDirty(image);
            report?.AppendLine(item.parent.name + "/" + item.name + " · hình → " + sprite.name);
        }

        public static Vector4 Border(string name)
        {
            if (name.StartsWith("cell_")) { return new Vector4(80, 88, 80, 72); }
            return name == "banner_tip" ? new Vector4(96, 96, 96, 96) : Vector4.zero;
        }

        private static Sprite Load(string name) => RequireAsset<Sprite>(Art + name + ".png");

        private static void Import(string name)
        {
            var importer = AssetImporter.GetAtPath(Art + name + ".png") as TextureImporter;
            if (importer == null) { throw new InvalidOperationException("Thiếu hình " + name); }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = Border(name);
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = name.StartsWith("ribbon_") || name == "unlock_rays" ? 1024 : 512;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }
    }
}
