using System;
using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    // Việc dựng nút giao diện lúc chạy mà nhiều file cùng cần.
    internal static class UiNodes
    {
        // Trải kín cha; bleed > 0 thì chờm ra ngoài mỗi cạnh chừng đó đơn vị.
        public static void Stretch(RectTransform rect, float bleed = 0)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-bleed, -bleed);
            rect.offsetMax = new Vector2(bleed, bleed);
        }

        // Con mới trải kín cha, cùng layer, kèm các component yêu cầu.
        public static RectTransform FullArea(Transform parent, string name, params Type[] components)
        {
            var item = new GameObject(name, typeof(RectTransform));
            item.layer = parent.gameObject.layer;
            var rect = (RectTransform)item.transform;
            rect.SetParent(parent, false);
            Stretch(rect);
            foreach (var component in components)
            {
                item.AddComponent(component);
            }

            return rect;
        }

        // Ảnh trang trí: giữ tỉ lệ, không chặn chạm.
        public static Image Picture(Transform parent, string name, Sprite sprite)
        {
            var item = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            item.layer = parent.gameObject.layer;
            item.transform.SetParent(parent, false);
            var image = item.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            image.preserveAspect = true;
            return image;
        }
    }
}
