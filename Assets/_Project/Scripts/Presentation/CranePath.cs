using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 036-d: đường xe cẩu chạy, toạ độ theo BoardView (đơn vị ô, mặt đất y = 0).
    // Tham số `s` tăng dần theo chiều RA khỏi bãi (xuôi chiều xe chạy, lên lối ra phía trên); xe cẩu lái vào thì đi ngược lại (s giảm dần).
    // Điểm dừng StopS là điểm trên đường quanh bãi gần xe cần gắp nhất. Màn không có đường quanh bãi: đường thẳng dự phòng từ cạnh trên.
    public sealed class CranePath
    {
        private readonly RoadRoute road;
        private readonly int side;
        private readonly float lineX;

        public float Length { get; }
        public float StopS { get; }

        private CranePath(RoadRoute road, int side, float stop, float lineX, float length)
        {
            this.road = road;
            this.side = side;
            this.lineX = lineX;
            StopS = stop;
            Length = length;
        }

        public static CranePath For(BoardView board, Vector3 car)
        {
            var road = board.Road;
            if (road == null)
            {
                float edge = (board.Level.Rows - 1) * .5f + .5f;
                float lineStop = edge + 1f;
                return new CranePath(null, 1, lineStop, car.x, lineStop + 12f);
            }

            var target = new Vector2(car.x, car.z);
            // Mặc định nhánh cùng phía với xe; nhánh bên kia chỉ thắng khi thật sự gần hơn (xe nằm giữa bãi thì hai nhánh bằng nhau).
            int preferred = RoadRoute.SideOf(car.x);
            float stop = road.Nearest(preferred, target);
            float gap = (road.Point(preferred, stop, out _) - target).sqrMagnitude;
            int other = -preferred;
            float otherStop = road.Nearest(other, target);
            float otherGap = (road.Point(other, otherStop, out _) - target).sqrMagnitude;
            if (otherGap < gap - .0001f)
            {
                return new CranePath(road, other, otherStop, 0, road.Length);
            }

            return new CranePath(road, preferred, stop, 0, road.Length);
        }

        // heading = hướng chạy khi s tăng (hệ x, z).
        public Vector3 Point(float s, out Vector2 heading)
        {
            if (road == null)
            {
                heading = Vector2.up;
                return new Vector3(lineX, 0, s);
            }

            var p = road.Point(side, s, out heading);
            return new Vector3(p.x, 0, p.y);
        }

        // s đầu tiên tính từ điểm dừng trở ra mà xe cẩu (cao ~1,5 ô kể cả xe bị cẩu) đã nằm ngoài khung hình.
        // Xe cẩu bắt đầu và kết thúc ở đây thay vì chạy hết đường ra (dài hơn 11 ô nằm ngoài màn).
        public float OffscreenS(Camera camera, Transform space)
        {
            if (camera == null || space == null)
            {
                return Length;
            }

            for (float s = StopS + 2f; s < Length; s += .5f)
            {
                var view = camera.WorldToViewportPoint(space.TransformPoint(Point(s, out _) + new Vector3(0, 1.5f, 0)));
                if (view.y > 1.18f || view.y < -.18f || view.x < -.18f || view.x > 1.18f)
                {
                    return s;
                }
            }

            return Length;
        }
    }
}
