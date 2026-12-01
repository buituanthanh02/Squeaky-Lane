using UnityEngine;

namespace SqueakyLane.Presentation
{
    // Việc chung cho object Unity: hủy đúng cách trong và ngoài Play, bật tắt một nhóm UI.
    internal static class UnityObjects
    {
        // Hủy object cả trong Play lẫn ngoài Play (test EditMode, preview của Level Editor).
        public static void Release(Object value)
        {
            if (value == null) { return; }
            if (Application.isPlaying) { Object.Destroy(value); }
            else { Object.DestroyImmediate(value); }
        }

        // 036: hiện hẳn hoặc ẩn hẳn một CanvasGroup; khi ẩn thì không nhận chạm.
        public static void Show(CanvasGroup group, bool visible)
        {
            if (group == null) { return; }
            group.alpha = visible ? 1 : 0;
            group.interactable = group.blocksRaycasts = visible;
        }
    }
}
