using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;

namespace SqueakyLane.Presentation
{
    // 029: mặt đất phẳng của phố một lối ra: sân, vỉa, đường, đảo bãi và mũi tên. Một mesh màu đỉnh, một material.
    public static class LaneGround
    {
        private const float FarX = 12, FarZ = 22, Layer = .0012f;
        private const int Segments = 8;

        private sealed class Builder
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<Color> C = new List<Color>();
            public readonly List<int> T = new List<int>();
            private readonly bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;

            // Đa giác lồi (hoặc hình quạt nhìn được từ điểm đầu); chiều đỉnh tự chỉnh để mặt hướng lên.
            public void Fan(IList<Vector2> points, float y, Color color)
            {
                int first = V.Count;
                var shade = linear ? color.linear : color;
                foreach (var p in points) { V.Add(new Vector3(p.x, y, p.y)); C.Add(shade); }
                for (int i = 1; i + 1 < points.Count; i++)
                {
                    var u = points[i] - points[0];
                    var w = points[i + 1] - points[0];
                    bool clockwise = u.x * w.y - u.y * w.x < 0;
                    T.Add(first);
                    T.Add(first + (clockwise ? i : i + 1));
                    T.Add(first + (clockwise ? i + 1 : i));
                }
            }

            public void Box(float x0, float z0, float x1, float z1, float y, Color color)
                => Fan(new[] { new Vector2(x0, z0), new Vector2(x0, z1), new Vector2(x1, z1), new Vector2(x1, z0) }, y, color);

            public void Rounded(float centreZ, float halfX, float halfZ, float radius, float y, Color color)
                => Rounded(0, centreZ, halfX, halfZ, radius, y, color);

            public void Rounded(float centreX, float centreZ, float halfX, float halfZ, float radius, float y, Color color)
            {
                float r = Mathf.Clamp(radius, .001f, Mathf.Min(halfX, halfZ));
                var points = new List<Vector2>(4 * (Segments + 1));
                for (int corner = 0; corner < 4; corner++)
                {
                    float sx = corner == 0 || corner == 3 ? 1 : -1, sz = corner < 2 ? 1 : -1;
                    var centre = new Vector2(centreX + sx * (halfX - r), centreZ + sz * (halfZ - r));
                    for (int s = 0; s <= Segments; s++)
                    {
                        float angle = (corner * 90 + 90f * s / Segments) * Mathf.Deg2Rad;
                        points.Add(centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r);
                    }
                }

                Fan(points, y, color);
            }

            // Góc lõm bo tròn chỗ đường ra gặp cạnh trên: phủ từ góc (x, z) tới cung tâm (x + side·f, z + f) bán kính `radius`.
            public void Fillet(int side, float x, float z, float f, float radius, float y, Color color)
            {
                var points = new List<Vector2>(Segments + 2) { new Vector2(side * (x - .02f), z - .02f) };
                var centre = new Vector2(x + f, z + f);
                for (int s = 0; s <= Segments; s++)
                {
                    float angle = (180 + 90f * s / Segments) * Mathf.Deg2Rad;
                    var p = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                    points.Add(new Vector2(side * p.x, p.y));
                }

                Fan(points, y, color);
            }
        }

        public static Mesh Build(LevelDef level, LaneTheme theme, RoadRoute route, float y)
        {
            var m = new Builder();
            float half = theme.RoadWidth * .5f, curb = theme.CurbWidth, face = theme.CurbFace;
            float outX = route.HalfX + half, outZ = route.HalfZ + half, inX = route.HalfX - half, inZ = route.HalfZ - half;
            float outR = route.Corner + half, inR = Mathf.Max(.12f, route.Corner - half);
            float fillet = Mathf.Max(curb + .05f, route.ExitRadius);

            m.Box(-FarX, -FarZ, FarX, FarZ, y, theme.Ground);
            m.Rounded(0, outX + curb, outZ + curb, outR + curb, y + Layer, theme.Curb);
            m.Box(-half - curb, route.HalfZ, half + curb, FarZ, y + Layer, theme.Curb);
            foreach (int side in new[] { -1, 1 }) { m.Fillet(side, half, outZ, fillet, fillet - curb, y + Layer * 1.5f, theme.Curb); }
            // Vỉa cao hơn đường: mép nhìn về phía người chơi lộ một dải sẫm.
            m.Rounded(0, outX, outZ, outR, y + Layer * 2, theme.CurbSide);
            m.Rounded(-face * .5f, outX, outZ - face * .5f, outR, y + Layer * 3, theme.Road);
            // Dải sẫm uốn theo góc lõm: cung màu mép vỉa trước, cung mặt đường đặt thấp hơn một bề dày vỉa.
            foreach (int side in new[] { -1, 1 })
            {
                m.Fillet(side, half, outZ, fillet, fillet, y + Layer * 4.3f, theme.CurbSide);
                m.Fillet(side, half, outZ - face, fillet, fillet, y + Layer * 4.6f, theme.Road);
            }
            // Đường ra vẽ sau góc lõm để mép góc không hằn vào lòng đường.
            m.Box(-half, route.HalfZ, half, FarZ, y + Layer * 4.8f, theme.Road);
            m.Rounded(-face, inX, inZ, inR, y + Layer * 5, theme.CurbSide);
            m.Rounded(0, inX, inZ, inR, y + Layer * 6, theme.Curb);
            m.Rounded(0, inX - curb, inZ - curb, inR - curb, y + Layer * 7, theme.Island);

            GatePads(m, level, theme, y + Layer * 7.5f);

            // Mũi tên theo đúng chiều xe chạy: hai nhánh từ dưới lên, đường ra vẽ một lần.
            float shared = route.Length - route.MergeLength;
            for (int side = -1; side <= 1; side += 2)
            {
                for (float d = theme.ArrowSpacing * .6f; d < shared - .2f; d += theme.ArrowSpacing) { Chevron(m, route, side, d, y + Layer * 8, theme.Arrow); }
            }

            for (float d = shared + theme.ArrowSpacing * .8f; d < route.Length; d += theme.ArrowSpacing) { Chevron(m, route, 1, d, y + Layer * 8, theme.Arrow); }

            var mesh = new Mesh { name = "029 Đường một lối ra" };
            mesh.SetVertices(m.V);
            mesh.SetColors(m.C);
            mesh.SetTriangles(m.T, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        // Ô màu giữa mép bãi và đường, trước mỗi cổng màu (cổng nước đã có hầm rửa).
        private static void GatePads(Builder m, LevelDef level, LaneTheme theme, float y)
        {
            float x = level.Cols * .5f, z = level.Rows * .5f;
            foreach (var gate in level.Gates)
            {
                if (gate.Color == TileColor.Water || (int)gate.Color >= theme.GatePadCount) { continue; }
                bool flat = gate.Edge == GateEdge.Top || gate.Edge == GateEdge.Bottom;
                float along = flat ? gate.Index - (level.Cols - 1) * .5f : (level.Rows - 1) * .5f - gate.Index;
                float sign = gate.Edge == GateEdge.Top || gate.Edge == GateEdge.Right ? 1 : -1;
                float across = sign * ((flat ? z : x) + .28f);
                float px = flat ? along : across, pz = flat ? across : along, hx = flat ? .4f : .25f, hz = flat ? .25f : .4f;
                var color = theme.GatePad((int)gate.Color);
                m.Rounded(px, pz - theme.CurbFace, hx, hz, .1f, y, color * .72f + new Color(0, 0, 0, .28f));
                m.Rounded(px, pz, hx, hz, .1f, y + Layer * .3f, color);
            }
        }

        private static void Chevron(Builder m, RoadRoute route, int side, float distance, float y, Color color)
        {
            var p = route.Point(side, distance, out var f);
            var across = new Vector2(-f.y, f.x);
            const float Back = .08f, Tip = .1f, Wide = .15f, Thick = .09f;
            foreach (float s in new[] { -1f, 1f })
            {
                var tail = p - f * Back + across * (s * Wide);
                var tip = p + f * Tip;
                m.Fan(new[] { tail, tail + f * Thick, tip + f * Thick * .5f, tip - f * Thick * .5f }, y, color);
            }
        }
    }
}
