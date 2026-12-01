using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;

namespace SqueakyLane.Presentation
{
    // 029: hàng xe đã ra khỏi bãi, nối đuôi nhau trên đường một lối ra. Chỉ là hình: luật đã coi xe rời bãi,
    // nên lớp này không chặn lượt chạm. Xe sau không vượt, không lùi, chờ khi xe trước chưa đủ xa.
    public sealed class RoadTraffic
    {
        public struct Rider
        {
            public int Car, Side;
            public float Distance, Travelled, Moved, Length;
            // 036: thời gian của nhịp đầu đã dùng để chạy trong bãi, nhịp đó chỉ đi phần còn lại.
            public float Spent;
            public Vector2 Offset;
            public TileColor Color;
            public bool Done;
        }

        private readonly List<Rider> riders = new List<Rider>(32);
        private RoadRoute route;

        public int Count => riders.Count;
        public Rider this[int index] => riders[index];

        public void Reset(RoadRoute road)
        {
            route = road;
            riders.Clear();
        }

        public void Clear() => riders.Clear();

        public bool Contains(int car)
        {
            for (int i = 0; i < riders.Count; i++) { if (riders[i].Car == car) { return true; } }
            return false;
        }

        // `point` là chỗ xe đang đứng sau khi cua ra đường; lệch so với tim đường thì được kéo dần về.
        public void Join(int car, int side, Vector2 point, float length, TileColor color, float spent = 0)
        {
            if (route == null) { return; }
            Remove(car);
            float distance = route.Nearest(side, point);
            riders.Add(new Rider
            {
                Car = car, Side = side, Distance = distance, Length = length, Color = color, Spent = spent,
                Offset = point - route.Point(side, distance, out _)
            });
        }

        private void Remove(int car)
        {
            for (int i = riders.Count - 1; i >= 0; i--) { if (riders[i].Car == car) { riders.RemoveAt(i); } }
        }

        // Chạy một nhịp: xe gần cuối đường đi trước, xe sau giữ khoảng cách (nửa thân hai xe nhân `scale` cộng `clearance`).
        public void Advance(float seconds, float speed, float clearance, float scale)
        {
            // Xe đã đi hết ở nhịp trước được bỏ ra sau khi người vẽ đã ẩn nó.
            for (int i = riders.Count - 1; i >= 0; i--) { if (riders[i].Done) { riders.RemoveAt(i); } }
            // Sắp chèn tại chỗ (ít xe, không cấp phát): quãng đường còn lại tăng dần.
            for (int i = 1; i < riders.Count; i++)
            {
                var moving = riders[i];
                int at = i - 1;
                while (at >= 0 && riders[at].Distance < moving.Distance) { riders[at + 1] = riders[at]; at--; }
                riders[at + 1] = moving;
            }

            for (int i = 0; i < riders.Count; i++)
            {
                var rider = riders[i];
                float left = route.Length - rider.Distance;
                float target = left - speed * Mathf.Max(0, seconds - rider.Spent);
                rider.Spent = Mathf.Max(0, rider.Spent - seconds);
                for (int j = 0; j < i; j++)
                {
                    var leader = riders[j];
                    float ahead = route.Length - leader.Distance;
                    float gap = (rider.Length + leader.Length) * .5f * scale + clearance;
                    // Khác nhánh thì chỉ phải nhường ở đoạn hai nhánh nhập vào nhau.
                    if (leader.Done || leader.Side != rider.Side && ahead > route.MergeLength + gap) { continue; }
                    if (target < ahead + gap) { target = Mathf.Min(left, ahead + gap); }
                }

                rider.Moved = left - target;
                rider.Travelled += rider.Moved;
                rider.Distance = route.Length - Mathf.Max(0, target);
                rider.Done = target <= 0;
                riders[i] = rider;
            }
        }

        // Vị trí hiện tại trên mặt phẳng (x, z) và hướng chạy.
        public Vector2 Position(in Rider rider, float fadeCells, out Vector2 heading)
        {
            var p = route.Point(rider.Side, rider.Distance, out heading);
            return p + rider.Offset * (1 - Mathf.Clamp01(rider.Travelled / Mathf.Max(.01f, fadeCells)));
        }
    }
}
