using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 028: phóng to bãi. Bãi lớn tự phóng sát viền chơi lúc đông xe rồi lùi dần về khung thường khi xe vơi.
    // Người chơi chụm hai ngón để phóng to/thu nhỏ và kéo hai ngón để dời; thu hết cỡ thì trả lại chế độ tự động.
    // Khung thường do BoardView.FitCamera đặt; lớp này chỉ phóng và dời quanh khung đó.
    public sealed class CameraZoom
    {
        private Camera camera;
        private Vector3 focus;
        private float baseSize = 1;
        private Vector2 baseOffset, viewport = Vector2.one, extent;
        private float velocity;
        private bool bound;

        public float Zoom { get; private set; } = 1;
        public float AutoTarget { get; private set; } = 1;
        public bool Manual { get; private set; }
        public Vector2 Pan { get; private set; }

        // Gọi sau mỗi lần FitCamera. `offset` là độ lệch tâm của khung thường (theo trục phải/trên của camera),
        // `boardHalf` là nửa bề rộng và nửa bề cao bãi cần xem được trên mặt phẳng camera.
        public void Bind(Camera target, Vector3 lookAt, float size, Vector2 offset, Vector2 playArea, Vector2 boardHalf)
        {
            camera = target;
            focus = lookAt;
            baseSize = Mathf.Max(.01f, size);
            baseOffset = offset;
            viewport = playArea;
            extent = boardHalf;
            bound = camera != null;
            Apply();
        }

        // Lượt mới: về khung tự động ngay, không trượt từ lượt trước.
        public void Reset(float autoZoom)
        {
            Manual = false;
            Pan = Vector2.zero;
            AutoTarget = Mathf.Max(1, autoZoom);
            Zoom = AutoTarget;
            velocity = 0;
            Apply();
        }

        public void Release()
        {
            bound = false;
            Manual = false;
            Zoom = AutoTarget = 1;
            Pan = Vector2.zero;
        }

        // `full` là mức phóng sát viền bãi; còn từ `returnShare` số xe trở xuống thì về khung thường.
        public static float AutoZoom(float full, int alive, int total, float returnShare)
        {
            if (full <= 1 || total <= 0) { return 1; }
            float share = Mathf.Clamp01((float)alive / total);
            return Mathf.Lerp(1, full, Mathf.InverseLerp(Mathf.Clamp(returnShare, 0, .99f), 1, share));
        }

        public void Follow(float autoZoom) { AutoTarget = Mathf.Max(1, autoZoom); }

        // `factor` là tỉ lệ khoảng cách hai ngón so với khung trước; `middle` và `moved` tính bằng pixel màn hình.
        public void Pinch(float factor, Vector2 middle, Vector2 moved, Vector2 screen, float maxZoom)
        {
            if (!bound || factor <= 0 || screen.y <= 0) { return; }
            float before = Zoom;
            Zoom = Mathf.Clamp(Zoom * factor, 1, Mathf.Max(1, maxZoom));
            Manual = true;
            velocity = 0;
            // Điểm nằm giữa hai ngón đứng yên dưới tay khi đổi cỡ, rồi bãi đi theo hai ngón.
            var fromCenter = middle - screen * .5f;
            float unitsBefore = 2 * baseSize / before / screen.y, unitsAfter = 2 * baseSize / Zoom / screen.y;
            var shift = baseOffset / before - baseOffset / Zoom;
            Pan += fromCenter * (unitsBefore - unitsAfter) - shift - moved * unitsAfter;
            Pan = Limit(Pan);
            Apply();
        }

        // Nhấc tay: nếu đã thu gần hết cỡ thì trả quyền cho chế độ tự động.
        public void EndPinch()
        {
            if (Manual && Zoom <= 1.04f)
            {
                Manual = false;
                Pan = Vector2.zero;
            }
        }

        public void Advance(float seconds, float smoothSeconds)
        {
            if (!bound) { return; }
            if (!Manual && !Mathf.Approximately(Zoom, AutoTarget))
            {
                Zoom = Mathf.SmoothDamp(Zoom, AutoTarget, ref velocity, Mathf.Max(.01f, smoothSeconds), Mathf.Infinity, Mathf.Min(seconds, .05f));
                if (Mathf.Abs(Zoom - AutoTarget) < .0005f) { Zoom = AutoTarget; velocity = 0; }
            }

            Apply();
        }

        // 042: một ngón kéo chỉ dời khi người chơi đã tự phóng to và còn phần bãi bị khuất.
        public bool CanPan
        {
            get
            {
                if (!bound || !Manual || Zoom <= 1.04f) { return false; }
                var room = Room();
                return room.x > .05f || room.y > .05f;
            }
        }

        public void Drag(Vector2 moved, Vector2 screen)
        {
            if (!CanPan || screen.y <= 0) { return; }
            Pan = Limit(Pan - moved * (2 * baseSize / Zoom / screen.y));
            Apply();
        }

        private Vector2 Room()
        {
            float size = baseSize / Zoom;
            float aspect = camera != null ? camera.aspect : 1;
            return new Vector2(Mathf.Max(0, extent.x - size * aspect * viewport.x), Mathf.Max(0, extent.y - size * viewport.y));
        }

        // Chỉ dời được trong phần bãi đang bị khuất.
        private Vector2 Limit(Vector2 pan)
        {
            var room = Room();
            return new Vector2(Mathf.Clamp(pan.x, -room.x, room.x), Mathf.Clamp(pan.y, -room.y, room.y));
        }

        private void Apply()
        {
            if (!bound || camera == null) { return; }
            Pan = Limit(Pan);
            camera.orthographicSize = baseSize / Zoom;
            var turn = camera.transform;
            turn.position = focus - turn.forward * 25 - turn.right * (baseOffset.x / Zoom - Pan.x) - turn.up * (baseOffset.y / Zoom - Pan.y);
        }
    }
}
