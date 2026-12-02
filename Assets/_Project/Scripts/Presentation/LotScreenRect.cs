using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 036: hình chữ nhật trên màn hình (pixel) bao trọn mặt bãi (lưới ô), để khoét vùng sáng "đoạn chơi" khi xem trước Hoàn tác.
    public static class LotScreenRect
    {
        public static Rect Of(BoardView board, Camera camera)
        {
            var level = board.Level;
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                var local = board.Cell((i & 1) == 0 ? -.5f : level.Rows - .5f, (i & 2) == 0 ? -.5f : level.Cols - .5f, LotSurfaceView.Top);
                var point = camera.WorldToScreenPoint(board.transform.TransformPoint(local));
                minX = Mathf.Min(minX, point.x);
                maxX = Mathf.Max(maxX, point.x);
                minY = Mathf.Min(minY, point.y);
                maxY = Mathf.Max(maxY, point.y);
            }

            return Rect.MinMaxRect(minX, minY, maxX, maxY);
        }
    }
}
