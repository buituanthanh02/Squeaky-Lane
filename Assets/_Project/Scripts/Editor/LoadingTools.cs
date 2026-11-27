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
    // 028: dựng màn đang tải trên cùng Canvas, dùng lại tranh menu, logo và hình nút xanh. Chạy lại được: đã có thì giữ nguyên.
    public static class LoadingTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        private const string Root = "028 Loading";

        [MenuItem("Tools/Squeaky Lane/028 UI/Build Loading")]
        public static void Build()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var theme = RequireAsset<UiTheme>(UiThemePath);
            var data = new SerializedObject(nav);
            var menu = (RectTransform)((CanvasGroup)data.FindProperty("mainMenu").objectReferenceValue).transform;
            var fade = (Image)data.FindProperty("fadeOverlay").objectReferenceValue;
            var canvas = (RectTransform)fade.transform.parent;
            if (canvas.Find(Root) != null)
            {
                Debug.Log("028: màn đang tải đã có, không đổi gì.");
                return;
            }

            var art = Sprite(menu, "016 HeroFloor/016 Hero");
            var logo = Sprite(menu, "021 Logo");
            var frame = RequireAsset<Sprite>(UiArt + "/Reward/coin_holder.png");
            var green = RequireAsset<Sprite>(ButtonArtTools.Art + "btn_green.png");
            var glow = RequireAsset<Sprite>(UiArt + "/Reward/reward_glow.png");

            var root = Make(canvas, Root);
            Stretch(root, Vector2.zero, Vector2.zero);
            root.SetAsLastSibling();
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0;
            group.interactable = group.blocksRaycasts = false;

            // Nền màu trời phía sau tranh để khung nào cũng kín.
            var sky = Picture(root, "Nền", null, Vector2.zero);
            Stretch(sky.rectTransform, Vector2.zero, Vector2.zero);
            sky.color = new Color32(66, 160, 232, 255);
            sky.raycastTarget = true;
            var hero = Picture(root, "Tranh", art, Vector2.zero);
            Stretch(hero.rectTransform, Vector2.zero, Vector2.zero);
            var fit = hero.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = art.rect.width / art.rect.height;

            var burst = Picture(root, "Quầng", glow, new Vector2(900, 900));
            burst.color = new Color(1, 1, 1, .45f);
            Top(burst.rectTransform, -520);
            var title = Picture(root, "Logo", logo, new Vector2(700, 520));
            Top(title.rectTransform, -520);

            var bar = Picture(root, "Thanh", frame, new Vector2(720, 100));
            bar.type = Image.Type.Sliced;
            bar.preserveAspect = false;
            Bottom(bar.rectTransform, 330);
            var well = Make(bar.rectTransform, "Lòng");
            Stretch(well, new Vector2(18, 14), new Vector2(-18, -14));
            var fill = Picture(well, "Ruột", green, Vector2.zero);
            fill.type = Image.Type.Sliced;
            fill.pixelsPerUnitMultiplier = 3.2f;
            fill.preserveAspect = false;
            Stretch(fill.rectTransform, Vector2.zero, Vector2.zero);

            var label = Make(root, "Chữ").gameObject.AddComponent<TextMeshProUGUI>();
            label.font = theme.TitleFont;
            label.fontSharedMaterial = theme.HudOutline;
            label.text = "Đang tải...";
            label.fontSize = 60;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            label.rectTransform.sizeDelta = new Vector2(700, 90);
            Bottom(label.rectTransform, 220);

            var view = root.gameObject.AddComponent<LoadingView>();
            var fields = new SerializedObject(view);
            fields.FindProperty("group").objectReferenceValue = group;
            fields.FindProperty("fill").objectReferenceValue = fill.rectTransform;
            fields.FindProperty("spinner").objectReferenceValue = burst.rectTransform;
            fields.ApplyModifiedPropertiesWithoutUndo();
            data.FindProperty("loading").objectReferenceValue = view;
            data.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 028 · Build Loading · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                "\n\nCanvas/028 Loading (trên cùng, ẩn sẵn): Nền, Tranh, Quầng, Logo, Thanh/Lòng/Ruột, Chữ; LoadingView; NavigationView.loading gán.\n");
            Debug.Log("028: đã dựng màn đang tải.");
        }

        private static Sprite Sprite(RectTransform parent, string path)
        {
            var found = parent.Find(path);
            var image = found != null ? found.GetComponent<Image>() : null;
            if (image == null || image.sprite == null) { throw new InvalidOperationException("Thiếu hình ở " + parent.name + "/" + path); }
            return image.sprite;
        }

        private static RectTransform Make(RectTransform parent, string name)
        {
            var item = new GameObject(name, typeof(RectTransform));
            item.layer = parent.gameObject.layer;
            item.transform.SetParent(parent, false);
            return (RectTransform)item.transform;
        }

        private static Image Picture(RectTransform parent, string name, Sprite sprite, Vector2 size)
        {
            var rect = Make(parent, name);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = sprite != null;
            image.raycastTarget = false;
            rect.sizeDelta = size;
            return image;
        }

        private static void Top(RectTransform rect, float y)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1);
            rect.anchoredPosition = new Vector2(0, y);
        }

        private static void Bottom(RectTransform rect, float y)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, 0);
            rect.anchoredPosition = new Vector2(0, y);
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
