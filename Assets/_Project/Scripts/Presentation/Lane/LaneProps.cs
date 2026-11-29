using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;

namespace SqueakyLane.Presentation
{
    // 029: xếp thật nhiều nhà, cây, đồ nhỏ quanh đường thành một mesh tấm hình quay về camera (một draw call).
    // Xếp trong toạ độ màn (u = x, v = z·sin góc nhìn) để hình không che đường, bãi hay thảm cổng rửa.
    // Xếp tất định theo màn: cùng một màn luôn ra cùng một phố.
    public static class LaneProps
    {
        public struct Placed { public int Prop; public float X, Foot; public Rect Screen; }

        private const float FarX = 7.5f, FarV = 12.5f, Margin = .1f;
        // Hầm rửa ở cổng nước có thảm dài ra ngoài bãi; vật không mọc đè lên đó.
        private const float WashReach = 2.35f, WashHalf = .75f;

        public static List<Placed> Layout(LevelDef level, LaneTheme theme, RoadRoute route)
        {
            var placed = new List<Placed>(128);
            var blocked = new List<Rect>(16);
            float sin = Mathf.Sin(theme.ViewTilt * Mathf.Deg2Rad);
            float edge = theme.RoadWidth * .5f + theme.CurbWidth + Margin;
            float ringX = route.HalfX + edge, ringV = (route.HalfZ + edge) * sin;
            blocked.Add(Rect.MinMaxRect(-ringX, -ringV, ringX, ringV));
            blocked.Add(Rect.MinMaxRect(-edge, 0, edge, 99));
            float x = level.Cols * .5f, z = level.Rows * .5f;
            foreach (var gate in level.Gates)
            {
                if (gate.Color != TileColor.Water) { continue; }
                bool flat = gate.Edge == GateEdge.Top || gate.Edge == GateEdge.Bottom;
                float along = flat ? gate.Index - (level.Cols - 1) * .5f : (level.Rows - 1) * .5f - gate.Index;
                float sign = gate.Edge == GateEdge.Top || gate.Edge == GateEdge.Right ? 1 : -1;
                float from = sign * (flat ? z : x), to = sign * ((flat ? z : x) + WashReach);
                float lo = Mathf.Min(from, to), hi = Mathf.Max(from, to);
                blocked.Add(flat ? Rect.MinMaxRect(along - WashHalf, lo * sin, along + WashHalf, hi * sin)
                    : Rect.MinMaxRect(lo, (along - WashHalf) * sin, hi, (along + WashHalf) * sin));
            }

            var random = new System.Random(level.Cols * 7919 + level.Rows * 613 + level.Gates.Count * 97 + level.Cars.Count * 31);
            var houses = Group(theme, PropGroup.House, random);
            var features = Group(theme, PropGroup.Feature, random);
            var trees = Group(theme, PropGroup.Tree, random);
            var small = Group(theme, PropGroup.Small, random);
            int nextHouse = 0, nextFeature = 0;

            // Dãy nhà sát đường phía trên, hai bên đường ra, rồi các dãy xa dần.
            float v = ringV;
            for (int row = 0; row < 4 && v < FarV; row++)
            {
                float tallest = 0;
                foreach (int side in new[] { -1, 1 })
                {
                    float at = edge + .04f + (row % 2) * .45f;
                    while (at < FarX && houses.Count > 0)
                    {
                        int pick = houses[nextHouse++ % houses.Count];
                        var prop = theme.Props[pick];
                        float height = prop.width * prop.aspect;
                        if (TryPlace(theme, placed, blocked, pick, side * (at + prop.width * .5f), v + .02f)) { tallest = Mathf.Max(tallest, height); }
                        at += prop.width + .5f;
                    }
                }

                v += Mathf.Max(1.2f, tallest * .82f) + .5f;
            }

            // Phía dưới: một điểm nhấn ngay giữa, rồi nhà và điểm nhấn xen kẽ; đỉnh hình không chạm đường.
            v = -ringV;
            for (int row = 0; row < 4 && v > -FarV; row++)
            {
                float tallest = 0;
                float at = 0;
                if (features.Count > 0)
                {
                    int pick = features[nextFeature++ % features.Count];
                    var prop = theme.Props[pick];
                    float height = prop.width * prop.aspect;
                    if (TryPlace(theme, placed, blocked, pick, (row % 2 == 0 ? 0 : .5f), v - height - .03f)) { tallest = height; }
                    at = prop.width * .5f + .75f;
                }

                foreach (int side in new[] { -1, 1 })
                {
                    float next = at;
                    for (int n = 0; next < FarX && houses.Count > 0; n++)
                    {
                        var from = n % 3 == 2 && features.Count > 0 ? features : houses;
                        int pick = from[(from == houses ? nextHouse++ : nextFeature++) % from.Count];
                        var prop = theme.Props[pick];
                        float height = prop.width * prop.aspect;
                        if (TryPlace(theme, placed, blocked, pick, side * (next + prop.width * .5f), v - height - .03f - (n % 2) * .25f)) { tallest = Mathf.Max(tallest, height); }
                        next += prop.width + .55f;
                    }
                }

                v -= Mathf.Max(1.2f, tallest) + .35f;
            }

            // Lấp chỗ trống: cây trước, đồ nhỏ sau, theo lưới lệch để sân đông mà không chồng chân vật.
            Fill(theme, placed, blocked, trees, random, ringV, .82f, .78f);
            Fill(theme, placed, blocked, small, random, ringV, .62f, .58f);
            // Vật xa vẽ trước.
            placed.Sort((p, q) => q.Foot.CompareTo(p.Foot));
            return placed;
        }

        private static List<int> Group(LaneTheme theme, PropGroup group, System.Random random)
        {
            var list = new List<int>();
            for (int i = 0; i < theme.Props.Length; i++) { if (theme.Props[i].group == group) { list.Add(i); } }
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int held = list[i]; list[i] = list[j]; list[j] = held;
            }

            return list;
        }

        private static void Fill(LaneTheme theme, List<Placed> placed, List<Rect> blocked, List<int> pool, System.Random random,
            float ringV, float stepX, float stepV)
        {
            if (pool.Count == 0) { return; }
            int next = 0, row = 0;
            // Đi từ sát đường ra xa để phần người chơi thấy được lấp trước.
            for (float away = 0; away < FarV; away += stepV, row++)
            {
                foreach (int up in new[] { 1, -1 })
                {
                    for (float x = -FarX + (row % 2) * stepX * .5f; x <= FarX; x += stepX)
                    {
                        int pick = pool[next % pool.Count];
                        var prop = theme.Props[pick];
                        float jitterX = (float)(random.NextDouble() - .5) * stepX * .45f;
                        float jitterV = (float)(random.NextDouble() - .5) * stepV * .45f;
                        float foot = up > 0 ? away + jitterV : -away - prop.width * prop.aspect + jitterV;
                        if (TryPlace(theme, placed, blocked, pick, x + jitterX, foot)) { next++; }
                    }
                }
            }
        }

        // `foot` là chân hình trong toạ độ màn. Hình không đè vùng cấm; chân hình (55% phía dưới) không chồng lên vật khác.
        private static bool TryPlace(LaneTheme theme, List<Placed> placed, List<Rect> blocked, int pick, float x, float foot)
        {
            var prop = theme.Props[pick];
            float width = prop.width, height = width * prop.aspect;
            var full = new Rect(x - width * .5f, foot, width, height);
            for (int i = 0; i < blocked.Count; i++) { if (full.Overlaps(blocked[i])) { return false; } }
            var ground = new Rect(x - width * .46f, foot, width * .92f, height * .55f);
            for (int i = 0; i < placed.Count; i++)
            {
                var other = placed[i].Screen;
                if (ground.Overlaps(new Rect(other.x + other.width * .04f, other.y, other.width * .92f, other.height * .55f))) { return false; }
            }

            placed.Add(new Placed { Prop = pick, X = x, Foot = foot, Screen = full });
            return true;
        }

        public static Mesh Build(LevelDef level, LaneTheme theme, RoadRoute route, float y)
        {
            var placed = Layout(level, theme, route);
            float tilt = theme.ViewTilt * Mathf.Deg2Rad, sin = Mathf.Sin(tilt);
            var up = new Vector3(0, Mathf.Cos(tilt), sin);
            var v = new List<Vector3>(placed.Count * 8);
            var uv = new List<Vector2>(placed.Count * 8);
            var c = new List<Color>(placed.Count * 8);
            var t = new List<int>(placed.Count * 12);
            // Màu đỉnh không tự đổi sang không gian Linear như màu material.
            var shade = QualitySettings.activeColorSpace == ColorSpace.Linear ? theme.Shadow.linear : theme.Shadow;
            shade.a = theme.ShadowAlpha;
            // Mọi bóng trước (nằm trên đất), rồi mọi hình từ xa tới gần.
            foreach (var item in placed)
            {
                var prop = theme.Props[item.Prop];
                float z = item.Foot / sin, w = prop.width * .56f, d = prop.width * .22f;
                Add(v, uv, c, t, new Vector3(item.X - w, y + .004f, z - d * .6f), new Vector3(0, 0, d * 1.6f / sin), w * 2, theme.ShadowUv, shade);
            }

            foreach (var item in placed)
            {
                var prop = theme.Props[item.Prop];
                var corner = new Vector3(item.X - prop.width * .5f, y + .006f, item.Foot / sin);
                Add(v, uv, c, t, corner, up * (prop.width * prop.aspect), prop.width, prop.uv, Color.white);
            }

            var mesh = new Mesh { name = "029 Vật trang trí" };
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            mesh.SetColors(c);
            mesh.SetTriangles(t, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void Add(List<Vector3> v, List<Vector2> uv, List<Color> c, List<int> t, Vector3 corner, Vector3 rise, float width, Rect cell, Color color)
        {
            int first = v.Count;
            var right = new Vector3(width, 0, 0);
            v.Add(corner); v.Add(corner + rise); v.Add(corner + rise + right); v.Add(corner + right);
            uv.Add(new Vector2(cell.xMin, cell.yMin)); uv.Add(new Vector2(cell.xMin, cell.yMax));
            uv.Add(new Vector2(cell.xMax, cell.yMax)); uv.Add(new Vector2(cell.xMax, cell.yMin));
            for (int i = 0; i < 4; i++) { c.Add(color); }
            t.Add(first); t.Add(first + 1); t.Add(first + 2); t.Add(first + 2); t.Add(first + 3); t.Add(first);
        }
    }
}
