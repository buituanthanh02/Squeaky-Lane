using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.EditorTools
{
    // 026: bố cục nằm trong scene và thuộc về người chỉnh bằng mắt. Menu dựng UI chỉ được TẠO cái còn thiếu:
    // nhớ mọi phần tử đang có trước khi chạy, chạy xong thì trả lại đúng như cũ (vị trí, cỡ, xoay, bật/tắt,
    // thứ tự lớp, hình, màu, chữ, thông số Layout). Muốn menu dựng lại đè lên thì tick "Tools/Squeaky Lane/UI/Cho menu ghi đè bố cục".
    public sealed class KeepLayout
    {
        private const string PreferenceKey = "SqueakyLane.UiMayOverwrite";
        private const string MenuPath = "Tools/Squeaky Lane/UI/Cho menu ghi đè bố cục";

        private readonly IReadOnlyList<GameObject> roots;
        // Nhận lại theo chính object đó; object bị menu xóa rồi tạo lại thì nhận theo đường dẫn.
        private readonly Dictionary<int, Saved> byObject = new Dictionary<int, Saved>();
        private readonly Dictionary<string, Saved> byPath = new Dictionary<string, Saved>();

        public static bool MayOverwrite
        {
            get => EditorPrefs.GetBool(PreferenceKey, false);
            set => EditorPrefs.SetBool(PreferenceKey, value);
        }

        [MenuItem(MenuPath)]
        private static void Toggle()
        {
            MayOverwrite = !MayOverwrite;
            Debug.Log(MayOverwrite ? "Menu dựng UI SẼ ghi đè bố cục chỉnh tay." : "Menu dựng UI giữ nguyên bố cục đang có.");
        }

        [MenuItem(MenuPath, true)]
        private static bool ToggleState()
        {
            Menu.SetChecked(MenuPath, MayOverwrite);
            return true;
        }

        private KeepLayout(IReadOnlyList<GameObject> roots)
        {
            this.roots = roots;
            if (MayOverwrite) { return; }
            Visit((path, item) => byPath[path] = byObject[item.GetInstanceID()] = new Saved(item));
        }

        public static KeepLayout Capture(UnityEngine.SceneManagement.Scene scene) => new KeepLayout(scene.GetRootGameObjects());

        public static KeepLayout Capture(params GameObject[] roots) => new KeepLayout(roots);

        // Gọi ngay trước khi lưu scene. Trả về số phần tử đã có từ trước và được giữ nguyên.
        public int Restore()
        {
            int kept = 0;
            var matched = new List<(RectTransform item, Saved state)>();
            var changed = new HashSet<Transform>(); // cha có con mới: để thứ tự do menu xếp
            Visit((path, item) =>
            {
                if (byObject.TryGetValue(item.GetInstanceID(), out var state) || byPath.TryGetValue(path, out state) && state.Source == null)
                {
                    state.Apply(item);
                    matched.Add((item, state));
                    kept++;
                }
                else if (item.parent != null) { changed.Add(item.parent); }
            });
            // Trả thứ tự lớp (cái nào vẽ trên cái nào) cho những cha không có con mới.
            matched.Sort((a, b) => a.state.Order.CompareTo(b.state.Order));
            foreach (var (item, state) in matched)
            {
                if (item.parent != null && !changed.Contains(item.parent)) { item.SetSiblingIndex(state.Order); }
            }

            if (kept > 0) { Debug.Log("Giữ nguyên bố cục của " + kept + " phần tử UI đã có (chỉ cái mới tạo nhận số của menu)."); }
            return kept;
        }

        // Duyệt mọi RectTransform; khóa là đường dẫn, kèm thứ tự khi trùng tên (object bị xóa rồi tạo lại vẫn khớp).
        private void Visit(System.Action<string, RectTransform> visit)
        {
            var count = new Dictionary<string, int>();
            foreach (var root in roots)
            {
                if (root != null) { Walk(root.transform, string.Empty, count, visit); }
            }
        }

        private static void Walk(Transform item, string parent, Dictionary<string, int> count, System.Action<string, RectTransform> visit)
        {
            string path = parent + "/" + item.name;
            count.TryGetValue(path, out int index);
            count[path] = index + 1;
            path += "#" + index;
            if (item is RectTransform rect) { visit(path, rect); }
            for (int i = 0; i < item.childCount; i++) { Walk(item.GetChild(i), path, count, visit); }
        }

        private sealed class Saved
        {
            private readonly bool active;
            private readonly Vector2 anchorMin, anchorMax, pivot, position, size;
            private readonly Vector3 scale;
            private readonly Quaternion rotation;
            private readonly Picture picture;
            private readonly Words words;
            private readonly Element element;
            private readonly Group group;

            public int Order { get; }
            public RectTransform Source { get; }

            public Saved(RectTransform rect)
            {
                Source = rect;
                Order = rect.GetSiblingIndex();
                active = rect.gameObject.activeSelf;
                anchorMin = rect.anchorMin;
                anchorMax = rect.anchorMax;
                pivot = rect.pivot;
                position = rect.anchoredPosition;
                size = rect.sizeDelta;
                scale = rect.localScale;
                rotation = rect.localRotation;
                if (rect.TryGetComponent(out Image image)) { picture = new Picture(image); }
                if (rect.TryGetComponent(out TMP_Text text)) { words = new Words(text); }
                if (rect.TryGetComponent(out LayoutElement layout)) { element = new Element(layout); }
                if (rect.TryGetComponent(out HorizontalOrVerticalLayoutGroup list)) { group = new Group(list); }
            }

            public void Apply(RectTransform rect)
            {
                if (rect.gameObject.activeSelf != active) { rect.gameObject.SetActive(active); }
                rect.anchorMin = anchorMin;
                rect.anchorMax = anchorMax;
                rect.pivot = pivot;
                rect.sizeDelta = size;
                rect.anchoredPosition = position;
                rect.localScale = scale;
                rect.localRotation = rotation;
                if (picture != null && rect.TryGetComponent(out Image image)) { picture.Apply(image); }
                if (words != null && rect.TryGetComponent(out TMP_Text text)) { words.Apply(text); }
                if (element != null && rect.TryGetComponent(out LayoutElement layout)) { element.Apply(layout); }
                if (group != null && rect.TryGetComponent(out HorizontalOrVerticalLayoutGroup list)) { group.Apply(list); }
                EditorUtility.SetDirty(rect);
            }
        }

        private sealed class Picture
        {
            private readonly Sprite sprite;
            private readonly Color color;
            private readonly Image.Type type;
            private readonly float density;
            private readonly bool enabled, aspect;

            public Picture(Image image)
            {
                sprite = image.sprite;
                color = image.color;
                type = image.type;
                density = image.pixelsPerUnitMultiplier;
                enabled = image.enabled;
                aspect = image.preserveAspect;
            }

            public void Apply(Image image)
            {
                image.sprite = sprite;
                image.color = color;
                image.type = type;
                image.pixelsPerUnitMultiplier = density;
                image.enabled = enabled;
                image.preserveAspect = aspect;
                EditorUtility.SetDirty(image);
            }
        }

        private sealed class Words
        {
            private readonly string value;
            private readonly float fontSize;
            private readonly bool auto;
            private readonly Color color;
            private readonly Material material;

            public Words(TMP_Text text)
            {
                value = text.text;
                fontSize = text.fontSize;
                auto = text.enableAutoSizing;
                color = text.color;
                material = text.fontSharedMaterial;
            }

            public void Apply(TMP_Text text)
            {
                text.text = value;
                text.enableAutoSizing = auto;
                text.fontSize = fontSize;
                text.color = color;
                if (material != null) { text.fontSharedMaterial = material; }
                EditorUtility.SetDirty(text);
            }
        }

        private sealed class Element
        {
            private readonly float minWidth, minHeight, width, height;
            private readonly bool ignore;

            public Element(LayoutElement item)
            {
                minWidth = item.minWidth;
                minHeight = item.minHeight;
                width = item.preferredWidth;
                height = item.preferredHeight;
                ignore = item.ignoreLayout;
            }

            public void Apply(LayoutElement item)
            {
                item.minWidth = minWidth;
                item.minHeight = minHeight;
                item.preferredWidth = width;
                item.preferredHeight = height;
                item.ignoreLayout = ignore;
                EditorUtility.SetDirty(item);
            }
        }

        private sealed class Group
        {
            private readonly float spacing;
            private readonly int left, right, top, bottom;
            private readonly TextAnchor alignment;

            public Group(HorizontalOrVerticalLayoutGroup item)
            {
                spacing = item.spacing;
                left = item.padding.left;
                right = item.padding.right;
                top = item.padding.top;
                bottom = item.padding.bottom;
                alignment = item.childAlignment;
            }

            public void Apply(HorizontalOrVerticalLayoutGroup item)
            {
                item.spacing = spacing;
                item.padding = new RectOffset(left, right, top, bottom);
                item.childAlignment = alignment;
                EditorUtility.SetDirty(item);
            }
        }
    }
}
