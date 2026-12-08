using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 042: giảm việc cho GPU để điện thoại đỡ nóng. Vẽ ở cạnh ngắn tối đa cho trước rồi để máy phóng lên,
    // và tắt HDR vì game không có hiệu ứng hậu kỳ nào dùng tới. Không sửa Project Settings.
    public static class RenderBudget
    {
        // Pixel đang vẽ trên pixel thật của màn: đổi milimét trên tay ra pixel phải nhân số này.
        public static float Scale { get; private set; } = 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetScale() => Scale = 1;

        public static Vector2Int Fit(int width, int height, int maxShortSide)
        {
            int shortSide = Mathf.Min(width, height);
            if (maxShortSide <= 0 || shortSide <= maxShortSide) { return new Vector2Int(width, height); }
            float k = (float)maxShortSide / shortSide;
            return new Vector2Int(Mathf.RoundToInt(width * k), Mathf.RoundToInt(height * k));
        }

        public static void Apply(Camera camera, int maxShortSide)
        {
            if (camera != null) { camera.allowHDR = false; }
            // Trong Editor cỡ khung hình do cửa sổ Game quyết định, đổi độ phân giải không có nghĩa.
            if (Application.isEditor) { return; }
            // Lấy cỡ thật của màn: nạp lại scene thì Screen đã là cỡ thu nhỏ rồi.
            int width = Display.main.systemWidth, height = Display.main.systemHeight;
            var fit = Fit(width, height, maxShortSide);
            if (fit.x == width) { return; }
            Screen.SetResolution(fit.x, fit.y, true);
            Scale = (float)fit.x / width;
        }
    }
}
