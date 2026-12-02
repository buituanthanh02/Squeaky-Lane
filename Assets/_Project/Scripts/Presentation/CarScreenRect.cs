using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 036: hình chữ nhật trên màn hình (pixel) bao quanh một xe, tính từ 8 góc hộp va chạm.
    // Dùng chung cho khung sáng của hướng dẫn và của booster. Không cấp phát.
    public static class CarScreenRect
    {
        public static Rect Of(BoardView board, Camera camera, int car) => Of(board.Car(car).GetComponent<BoxCollider>(), camera);

        public static Rect Of(BoxCollider box, Camera camera)
        {
            var half = box.size * .5f;
            var first = (Vector2)camera.WorldToScreenPoint(box.transform.TransformPoint(box.center));
            float minX = first.x, maxX = first.x, minY = first.y, maxY = first.y;
            for (int i = 0; i < 8; i++)
            {
                var corner = box.center + Vector3.Scale(half, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var point = camera.WorldToScreenPoint(box.transform.TransformPoint(corner));
                minX = Mathf.Min(minX, point.x);
                maxX = Mathf.Max(maxX, point.x);
                minY = Mathf.Min(minY, point.y);
                maxY = Mathf.Max(maxY, point.y);
            }

            return Rect.MinMaxRect(minX, minY, maxX, maxY);
        }
    }
}
