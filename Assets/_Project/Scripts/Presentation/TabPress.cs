using UnityEngine;
using UnityEngine.EventSystems;

namespace SqueakyLane.Presentation
{
    // 030-h: giữ một tab thì biểu tượng lún; nhả, kéo ra ngoài hoặc tab bị tắt thì phục hồi.
    public sealed class TabPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private TabBarView bar = null;
        [SerializeField, Tooltip("Thứ tự trang của tab này.")] private int index = 0;

        public void OnPointerDown(PointerEventData data) { Set(true); }
        public void OnPointerUp(PointerEventData data) { Set(false); }
        public void OnPointerExit(PointerEventData data) { Set(false); }
        private void OnDisable() { Set(false); }

        private void Set(bool down)
        {
            if (bar != null) { bar.Press(index, down); }
        }
    }
}
