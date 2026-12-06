using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;

namespace SqueakyLane.Presentation
{
    // 029: phố một lối ra dựng bằng khối 3D. Quanh đường chia thành vài ô đất cỏ rõ ràng, mỗi ô một ý
    // (một nhà, một tiệm, một góc công viên, quảng trường đài phun), ít vật để bãi xe vẫn là chỗ nổi nhất.
    // Chỉ là hình, không chạm luật.
    public static partial class CityBuilder
    {
        private const float LaneMargin = .1f;
        // Hở giữa mép đường và hàng ô đất đầu tiên: đủ để hầm rửa phía trên, phía dưới không đè lên ô.
        private const float LotGap = .55f;

        // Gom các vật đã đặt: không vật nào đè đường, bãi, thảm cổng rửa hay chân vật khác.
        private sealed class LaneSite
        {
            public readonly Mb Mesh = new Mb();
            private readonly List<Rect> blocked = new List<Rect>(12);
            private readonly List<Rect> taken = new List<Rect>(64);
            private readonly float sin, cos, outline, outlineMinSize;

            public LaneSite(float tilt, float outline, float outlineMinSize)
            {
                sin = Mathf.Sin(tilt * Mathf.Deg2Rad);
                cos = Mathf.Cos(tilt * Mathf.Deg2Rad);
                this.outline = outline;
                this.outlineMinSize = outlineMinSize;
            }

            // Vùng cấm tính theo toạ độ màn: u = x, v = z·sin + y·cos.
            public void Block(float x0, float z0, float x1, float z1)
                => blocked.Add(Rect.MinMaxRect(x0, z0 * sin, x1, z1 * sin));

            public bool Put(Cluster item, float x, float z, float scale = 1, float height = 1, float turn = 0)
            {
                var matrix = Matrix4x4.TRS(new Vector3(x, 0, z), Quaternion.Euler(0, turn, 0), new Vector3(scale, scale * height, scale));
                float minX = 1e5f, maxX = -1e5f, minZ = 1e5f, maxZ = -1e5f, minV = 1e5f, maxV = -1e5f;
                foreach (var vertex in item.Solid.V)
                {
                    var p = matrix.MultiplyPoint3x4(vertex);
                    float v = p.z * sin + p.y * cos;
                    minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x);
                    minZ = Mathf.Min(minZ, p.z); maxZ = Mathf.Max(maxZ, p.z);
                    minV = Mathf.Min(minV, v); maxV = Mathf.Max(maxV, v);
                }

                var seen = Rect.MinMaxRect(minX, minV, maxX, maxV);
                foreach (var area in blocked) { if (seen.Overlaps(area)) { return false; } }
                var foot = Rect.MinMaxRect(minX + .08f, minZ + .08f, maxX - .08f, maxZ - .08f);
                foreach (var other in taken) { if (foot.Overlaps(other)) { return false; } }
                taken.Add(foot);
                var placed = Matrix4x4.Translate(new Vector3(0, Ground, 0)) * matrix;
                Mesh.Append(item.Solid, placed);
                // 036: viền riêng từng vật (nhà, cây, dù, ghế); mảng lát sát đất (Pad, Lot) không viền.
                Mesh.AppendHull(item.Solid, placed, outline, outlineMinSize, new Vector3(0, sin, -cos));
                return true;
            }

            // Mảng lát sát đất (ô cỏ, lối đi): không đổ bóng, vật khác được đặt lên trên.
            public void Pad(float cx, float cz, float w, float d, float radius, C color, float y)
            {
                var area = Rect.MinMaxRect(cx - w * .5f, (cz - d * .5f) * sin, cx + w * .5f, (cz + d * .5f) * sin);
                foreach (var other in blocked) { if (area.Overlaps(other)) { return; } }
                Slab(Mesh, cx, cz, w, d, Ground + y, R(radius), color);
            }

            // Ô đất: viền vỉa kem, lòng cỏ.
            public void Lot(float cx, float cz, float w, float d, float radius = .34f)
            {
                Pad(cx, cz, w, d, radius, C.Walk, .005f);
                Pad(cx, cz, w - .22f, d - .22f, radius - .08f, C.BeachSageLight, .007f);
            }
        }

        public static Mesh BuildLane(LevelDef level, LaneTheme theme, RoadRoute route)
        {
            var site = new LaneSite(theme.ViewTilt, theme.SolidOutline, theme.SolidOutlineMinSize);
            float edge = theme.RoadWidth * .5f + theme.CurbWidth + LaneMargin;
            float ringX = route.HalfX + edge, ringZ = route.HalfZ + edge;
            site.Block(-ringX, -ringZ, ringX, ringZ);
            site.Block(-edge, 0, edge, 99);
            BlockWashPads(site, level);
            lowDetail = false;
            midDetail = true;
            try
            {
                LaneNorth(site, edge, ringX, ringZ);
                LaneSouth(site, ringX, ringZ);
                LaneSides(site, ringX, ringZ);
            }
            finally { midDetail = false; }

            return site.Mesh.ToMesh("CityStreets");
        }

        private static void BlockWashPads(LaneSite site, LevelDef level)
        {
            float x = level.Cols * .5f, z = level.Rows * .5f;
            foreach (var gate in level.Gates)
            {
                if (gate.Color != TileColor.Water) { continue; }
                bool flat = gate.Edge == GateEdge.Top || gate.Edge == GateEdge.Bottom;
                float along = flat ? gate.Index - (level.Cols - 1) * .5f : (level.Rows - 1) * .5f - gate.Index;
                float sign = gate.Edge == GateEdge.Top || gate.Edge == GateEdge.Right ? 1 : -1;
                float from = sign * (flat ? z : x), to = sign * ((flat ? z : x) + 1.9f);
                float low = Mathf.Min(from, to), high = Mathf.Max(from, to);
                if (flat) { site.Block(along - .75f, low, along + .75f, high); }
                else { site.Block(low, along - .75f, high, along + .75f); }
            }
        }

        // Phía trên: hai bên đường ra, mỗi bên ba ô. Ô gần (thấy rõ nhất): trái một nhà, phải một tiệm có dù.
        private static void LaneNorth(LaneSite site, float edge, float ringX, float ringZ)
        {
            float inner = edge + .15f, outer = Mathf.Max(inner + 2.7f, ringX - .08f);
            float width = outer - inner, mid = (inner + outer) * .5f;
            float near = ringZ + LotGap + 1.3f, far = near + 2.95f, last = far + 2.85f;
            foreach (int side in new[] { -1, 1 })
            {
                site.Put(Single(c => Lamp(c, 0, 0)), side * (edge + .2f), ringZ + .26f, 1.1f);
                site.Lot(side * mid, near, width, 2.6f);
                site.Lot(side * mid, far, width, 2.6f);
                site.Lot(side * mid, last, width, 2.4f);
            }

            // Ô gần bên trái: nhà mái dốc, cây, khóm hoa và lối đi.
            float home = -(outer - 1.08f);
            site.Pad(home + .22f, near - .94f, .4f, .6f, .12f, C.Walk, .009f);
            site.Put(Cottage(C.Coral, C.White), home, near - .08f, 1.1f, 1.04f, -20);
            site.Put(LaneTree(), -(inner + .55f), near + .45f, .98f);
            site.Put(FlowerClump(C.White), -(inner + .5f), near - .78f);

            // Ô gần bên phải: tiệm mái hiên sọc, một bàn dù.
            float store = inner + 1.02f;
            site.Pad(store - .12f, near - .94f, .4f, .6f, .12f, C.Walk, .009f);
            site.Put(Store(C.Teal, C.YellowWall), store, near - .06f, 1.08f, 1.02f, 20);
            site.Put(Single(c => Parasol(c, 0, 0, C.Coral)), outer - .55f, near - .52f, 1.18f);
            site.Put(Single(c => Pine(c, 0, 0, 1.05f)), outer - .52f, near + .62f);

            // Ô giữa: trái là góc công viên, phải là một nhà nữa.
            site.Put(LaneTree(), -(inner + .8f), far + .35f, 1.12f);
            site.Put(LaneTree(), -(outer - .72f), far + .5f, .86f);
            site.Put(Single(c => Bench(c, 0, 0)), -mid, far - .62f, 1.15f);
            site.Put(FlowerClump(C.Pink), -(outer - .55f), far - .68f);
            site.Put(Cottage(C.Lilac, C.White), outer - 1.1f, far + .15f, 1.05f, 1.05f, 18);
            site.Put(LaneTree(), inner + .6f, far + .45f, .9f);

            // Ô xa (nằm sau thanh trên): chỉ cây.
            foreach (int side in new[] { -1, 1 })
            {
                site.Put(Single(c => Pine(c, 0, 0, 1.15f)), side * (mid - .75f), last + .35f);
                site.Put(LaneTree(), side * (mid + .25f), last - .15f, 1f);
                site.Put(Single(c => Pine(c, 0, 0, .85f)), side * (mid + 1.05f), last + .45f);
            }
        }

        // Phía dưới: quảng trường đài phun ngay giữa, một ô cây và một ô dù hai bên; sau nút trợ giúp là hai nhà.
        private static void LaneSouth(LaneSite site, float ringX, float ringZ)
        {
            float near = -(ringZ + LotGap + 1.2f);
            site.Pad(0, near, 2.9f, 2.4f, 1.15f, C.Walk, .005f);
            site.Pad(0, near, 2.4f, 1.92f, .92f, C.BeachSageLight, .007f);
            site.Pad(0, near, 1.6f, 1.34f, .66f, C.Walk, .009f);
            site.Put(Single(c => Fountain(c, 0, 0)), 0, near + .05f, 1.28f);

            float inner = 1.68f, outer = Mathf.Max(inner + 1.9f, ringX - .08f), mid = (inner + outer) * .5f;
            foreach (int side in new[] { -1, 1 })
            {
                site.Put(Single(c => Bench(c, 0, 0)), side * 1.04f, near, .92f, 1.05f, side * 72);
                site.Lot(side * mid, near, outer - inner, 2.4f);
            }

            site.Put(LaneTree(), -mid - .22f, near + .3f, 1.05f);
            site.Put(FlowerClump(C.Pink), -mid + .5f, near - .66f);
            site.Put(Single(c => Parasol(c, 0, 0, C.Teal)), mid - .38f, near + .3f, 1.18f);
            site.Put(Single(c => Parasol(c, 0, 0, C.Yellow)), mid + .5f, near - .45f, 1.05f);

            float back = near - 2.85f;
            foreach (int side in new[] { -1, 1 }) { site.Lot(side * 2.45f, back, 2.5f, 2.5f); }
            site.Lot(0, back, 1.9f, 2.2f, .7f);
            // Nhà phía nam đứng trước camera: ép thấp để không che quảng trường.
            site.Put(Cottage(C.Sky, C.White), -2.45f, back, 1.05f, .85f, -14);
            site.Put(Store(C.Lilac, C.White), 2.45f, back, 1.02f, .85f, 14);
            site.Put(LaneTree(), 0, back + .1f, 1.1f, .9f);
        }

        // Hai mép ngoài chỉ lộ ra trên màn hình rộng (máy bảng): một hàng thông thưa, rẻ.
        private static void LaneSides(LaneSite site, float ringX, float ringZ)
        {
            for (int i = -3; i <= 3; i++)
            {
                foreach (int side in new[] { -1, 1 })
                {
                    float height = .9f + Mathf.Abs(i * 2 + side) % 3 * .18f;
                    site.Put(Single(c => Pine(c, 0, 0, height)), side * (ringX + 1.15f + Mathf.Abs(i + side) % 2 * .45f), i * 2.5f);
                }
            }
        }

        private static Cluster Single(System.Action<Cluster> build)
        {
            var cluster = new Cluster();
            build(cluster);
            return cluster;
        }

        private static Cluster LaneTree()
            => Single(c =>
            {
                Tree(c, 0, 0, 1, C.GrassShade);
                Bush(c.Solid, .3f, 0, -.34f, .11f, C.LeafLight);
            });

        private static Cluster FlowerClump(C bloom)
            => Single(c =>
            {
                Bush(c.Solid, 0, 0, .04f, .17f, C.Leaf);
                Blooms(c.Solid, 0, .2f, -.12f, .34f, bloom, 3);
            });

        // Nhà mái dốc: bệ đá, tường sáng, mái màu đậm viền kem, ống khói, cửa chính và cửa sổ cả mặt bên.
        private static Cluster Cottage(C roof, C wall)
            => Single(c =>
            {
                var m = c.Solid;
                Block(m, 0, 0, 1.4f, .96f, 0, .11f, R(.08f), .03f, C.Stone, C.Stone);
                Block(m, 0, 0, 1.3f, .86f, .09f, 1.04f, R(.07f), .02f, wall, wall);
                Gable(m, 1.54f, 1.02f, 1.01f, .38f, roof, wall);
                Box(m, .38f, 1.12f, .2f, .18f, .4f, .18f, C.CoralDark, .03f);
                Box(m, .38f, 1.51f, .2f, .25f, .07f, .24f, C.White, .02f);
                Door(m, -.32f, -.43f, roof);
                Window(m, .26f, -.445f, .44f, .32f, .34f);
                Box(m, .26f, .18f, -.5f, .52f, .1f, .12f, C.Pot, .03f);
                Blooms(m, .26f, .3f, -.52f, .36f, C.Pink, 3);
                SideWindows(m, .66f, .34f, .34f);
            });

        // Tiệm: đầu hồi quay ra trước có biển tròn, mái hiên sọc, hai ô kính.
        private static Cluster Store(C roof, C wall)
            => Single(c =>
            {
                var m = c.Solid;
                Block(m, 0, 0, 1.4f, .96f, 0, .11f, R(.08f), .03f, C.Stone, C.Stone);
                Block(m, 0, 0, 1.32f, .9f, .09f, 1.06f, R(.07f), .02f, wall, wall);
                var top = new Mb();
                Gable(top, 1.08f, 1.5f, 1.03f, .4f, roof, wall);
                m.Append(top, Matrix4x4.Rotate(Quaternion.Euler(0, 90, 0)));
                Ball(m, new Vector3(0, 1.17f, -.555f), new Vector3(.14f, .14f, .04f), C.White);
                Ball(m, new Vector3(0, 1.17f, -.59f), new Vector3(.08f, .08f, .025f), C.GatePink);
                Awning(m, -.68f, .68f, -.45f, .92f, -.65f, .78f, roof, C.White, 7);
                Window(m, -.32f, -.465f, .44f, .2f, .42f);
                Door(m, .34f, -.45f, roof);
                SideWindows(m, .67f, .34f, .34f);
                Bush(m, -.66f, 0, -.56f, .11f, C.LeafLight);
            });

        private static void Door(Mb m, float x, float z, C color)
        {
            Box(m, x, .09f, z - .005f, .34f, .6f, .05f, C.White, .02f);
            Box(m, x, .09f, z - .025f, .25f, .54f, .04f, color, .02f);
            Ball(m, new Vector3(x + .065f, .34f, z - .055f), Vector3.one * .028f, C.Flower, 4, 8);
            Box(m, x, 0, z - .13f, .4f, .07f, .18f, C.Stone, .025f);
        }

        // Cửa sổ hai mặt bên: nhà xoay chéo nên một mặt bên lộ ra, cho thấy khối.
        private static void SideWindows(Mb m, float halfWidth, float y, float height)
        {
            var pane = new Mb();
            Window(pane, 0, 0, .34f, y, height);
            foreach (int side in new[] { -1, 1 })
            {
                m.Append(pane, Matrix4x4.TRS(new Vector3(side * halfWidth, 0, 0), Quaternion.Euler(0, -side * 90, 0), Vector3.one));
            }
        }

        // Mái hai dốc, nóc chạy theo trục X; đầu hồi viền kem, lòng cùng màu tường.
        private static void Gable(Mb mb, float length, float depth, float y, float rise, C roof, C wall)
        {
            float x = length * .5f, z = depth * .5f, top = y + rise, t = .07f;
            Face4(mb, new Vector3(-x, y, -z), new Vector3(-x, top, 0), new Vector3(x, top, 0), new Vector3(x, y, -z), roof);
            Face4(mb, new Vector3(x, y, z), new Vector3(x, top, 0), new Vector3(-x, top, 0), new Vector3(-x, y, z), roof);
            // Diềm mái.
            Face4(mb, new Vector3(-x, y - t, -z), new Vector3(-x, y, -z), new Vector3(x, y, -z), new Vector3(x, y - t, -z), C.White);
            Face4(mb, new Vector3(x, y - t, z), new Vector3(x, y, z), new Vector3(-x, y, z), new Vector3(-x, y - t, z), C.White);
            foreach (int s in new[] { -1, 1 })
            {
                float end = s * x, face = s * (x + .006f);
                Face4(mb, new Vector3(end, y - t, -s * z), new Vector3(end, y, -s * z), new Vector3(end, y, s * z), new Vector3(end, y - t, s * z), C.White);
                Triangle(mb, new Vector3(end, y, -s * z), new Vector3(end, top, 0), new Vector3(end, y, s * z), C.White);
                Triangle(mb, new Vector3(face, y + .02f, -s * z * .74f), new Vector3(face, y + rise * .76f, 0), new Vector3(face, y + .02f, s * z * .74f), wall);
            }

            Box(mb, 0, top - .035f, 0, length + .06f, .07f, .11f, C.White, .03f);
        }

        private static void Triangle(Mb mb, Vector3 a, Vector3 b, Vector3 c, C color)
        {
            var n = Vector3.Cross(b - a, c - a);
            mb.Tri(mb.Add(a, n, color), mb.Add(b, n, color), mb.Add(c, n, color));
        }
    }
}
