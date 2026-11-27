using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    // 028: chuyển cử chỉ kéo ngang cho MenuPager. Nút bên dưới tự mất cú bấm vì uGUI hủy bấm khi cha nhận kéo.
    // Gắn cùng object với ScrollRect dọc (danh sách màn) thì kéo ngang tạm tắt cuộn, kéo dọc vẫn cuộn như cũ.
    public sealed class PagerDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private MenuPager pager = null;
        private ScrollRect scroll;
        private bool horizontal;
        private float scale = 1, speed;

        private void Awake() { scroll = GetComponent<ScrollRect>(); }

        public void OnBeginDrag(PointerEventData data)
        {
            var moved = data.position - data.pressPosition;
            horizontal = pager != null && Mathf.Abs(moved.x) > Mathf.Abs(moved.y);
            if (!horizontal) { return; }
            var canvas = GetComponentInParent<Canvas>();
            scale = canvas != null && canvas.scaleFactor > 0 ? canvas.scaleFactor : 1;
            speed = 0;
            if (scroll != null) { scroll.enabled = false; }
            pager.BeginDrag();
            pager.Drag(moved.x / scale);
        }

        public void OnDrag(PointerEventData data)
        {
            if (!horizontal) { return; }
            float step = data.delta.x / scale;
            // Làm mượt tốc độ qua vài khung để cú vuốt cuối quyết định, không phải một mẫu lẻ.
            speed = Mathf.Lerp(speed, step / Mathf.Max(.001f, Time.unscaledDeltaTime), .5f);
            pager.Drag(step);
        }

        public void OnEndDrag(PointerEventData data) { Finish(speed); }

        private void OnDisable() { Finish(0); }

        private void Finish(float velocity)
        {
            if (!horizontal) { return; }
            horizontal = false;
            if (scroll != null) { scroll.enabled = true; }
            pager.EndDrag(velocity);
        }
    }
}
