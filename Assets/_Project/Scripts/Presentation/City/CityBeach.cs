using System.Collections.Generic;
using UnityEngine;
using SqueakyLane.Core.Model;

namespace SqueakyLane.Presentation
{
    // 028: khung cảnh phố biển theo tranh concept A (docs/handoff/028-a-theme-concept.md).
    // Cùng lưới đường với khu phố để xe ra cổng chạy như cũ; chỉ đổi nền, vật và bảng màu.
    public static partial class CityBuilder
    {
        // Bốn cụm sát bãi, cùng khóa và bề ngang xấp xỉ cụm phố để Layout dùng chung.
        private static Dictionary<string, Cluster> BeachClusters()
        {
            return new Dictionary<string, Cluster>
            {
                { "CityShops", IceCreamCorner() }, { "CityPark", SunBathing() },
                { "CitySideTree", PalmSide() }, { "CitySideFlowers", RockSide() }
            };
        }

        private static Cluster IceCreamCorner()
        {
            var c = new Cluster();
            Kiosk(c, -1.25f, .85f);
            Palm(c, .75f, 1.0f, 1.15f, -20);
            Palm(c, 1.95f, .55f, .9f, 35);
            foreach (float x in new[] { -1.75f, -1.25f, -.75f }) { Stool(c, x, .05f); }
            Tuft(c, -2.7f, .5f, 1); Tuft(c, .1f, .35f, .8f); Tuft(c, 2.75f, 1.35f, 1);
            Rock(c, -2.55f, 1.35f, .2f); Rock(c, 2.65f, .15f, .16f);
            return c;
        }

        private static Cluster SunBathing()
        {
            var c = new Cluster();
            Umbrella(c, -1.2f, -.75f, 1f, C.BeachMauve, C.BeachCream);
            Umbrella(c, .75f, -1.15f, .95f, C.BeachApricot, C.BeachCream);
            Lounger(c, -1.65f, -1.35f); Lounger(c, -.75f, -1.4f); Lounger(c, .3f, -1.8f); Lounger(c, 1.2f, -1.75f);
            Rock(c, 2.0f, -.45f, .24f); Rock(c, 2.28f, -.62f, .15f);
            Tuft(c, -2.4f, -.5f, 1); Tuft(c, -2.2f, -1.8f, .8f); Tuft(c, 1.9f, -2.0f, .9f); Tuft(c, -.15f, -.35f, .7f);
            Ball(c.Solid, new Vector3(-.15f, .13f, -1.85f), Vector3.one * .13f, C.BeachCream);
            Ball(c.Solid, new Vector3(-.15f, .2f, -1.89f), new Vector3(.09f, .08f, .09f), C.BeachApricot);
            return c;
        }

        private static Cluster PalmSide()
        {
            var c = new Cluster();
            Palm(c, 0, .1f, .72f, 60);
            Rock(c, -.1f, -.45f, .16f); Tuft(c, .22f, -.38f, .8f);
            return c;
        }

        private static Cluster RockSide()
        {
            var c = new Cluster();
            Rock(c, 0, .25f, .24f); Rock(c, .15f, .02f, .15f);
            Tuft(c, -.1f, -.3f, 1); Tuft(c, .18f, .5f, .8f);
            Starfish(c, 0, -.55f);
            return c;
        }

        private static void Kiosk(Cluster c, float x, float z)
        {
            Slab(c.Flat, x, z - .1f, 2.15f, 1.45f, .0085f, R(.35f), C.BeachCurb, .03f);
            Shadow(c.Flat, x, z, 1.75f, 1f, .2f, C.BeachSandShade);
            Block(c.Solid, x, z, 1.55f, .86f, 0, .58f, R(.16f), .05f, C.BeachApricot, C.BeachApricot);
            Box(c.Solid, x, .18f, z - .44f, 1.05f, .26f, .05f, C.Glass, .02f);
            Box(c.Solid, x, .14f, z - .49f, 1.2f, .05f, .12f, C.BeachCream, .02f);
            Block(c.Solid, x, z + .03f, 1.78f, 1.04f, .58f, .76f, R(.32f), .12f, C.BeachApricot, C.BeachApricot);
            Awning(c.Solid, x - .82f, x + .82f, z - .4f, .66f, z - .72f, .5f, C.BeachCream, C.BeachApricot, 7);
            // Cây kem trên nóc: ốc quế và ba viên.
            ConeShape(c.Solid, x, .76f, z + .05f, .2f, .3f, C.BeachWood);
            Ball(c.Solid, new Vector3(x, 1.05f, z + .05f), new Vector3(.24f, .16f, .22f), C.BeachCream);
            Ball(c.Solid, new Vector3(x - .02f, 1.2f, z + .05f), new Vector3(.17f, .13f, .16f), C.BeachCream);
            Ball(c.Solid, new Vector3(x, 1.32f, z + .05f), new Vector3(.09f, .1f, .09f), C.BeachCream);
        }

        // Thân cong ghép từ các đốt nhỏ dần, tán là sáu lá dẹt chúc xuống.
        private static void Palm(Cluster c, float x, float z, float s, float turn)
        {
            Shadow(c.Flat, x + .35f * s, z - .25f * s, 1.15f * s, .8f * s, .35f * s, C.BeachSandShade);
            float lean = Mathf.Cos(turn * Mathf.Deg2Rad) * .28f * s;
            float top = 0;
            var head = new Vector3(x, 0, z);
            for (int i = 0; i < 5; i++)
            {
                float t = i / 4f;
                float width = (.24f - .09f * t) * s, height = .24f * s;
                head = new Vector3(x + lean * t * t, top, z);
                Block(c.Solid, head.x, head.z, width, width, top, top + height, R(width * .5f), .03f, C.BeachWood, i % 2 == 0 ? C.BeachWoodDark : C.BeachWood);
                top += height * .92f;
            }

            var crown = new Vector3(head.x, top + .06f * s, head.z);
            for (int i = 0; i < 6; i++)
            {
                var leaf = new Mb();
                Ball(leaf, new Vector3(.34f * s, 0, 0), new Vector3(.38f * s, .05f * s, .14f * s), i % 2 == 0 ? C.BeachSage : C.BeachSageLight, 5, 10);
                var rotation = Quaternion.Euler(0, turn + i * 60, 0) * Quaternion.Euler(0, 0, -17);
                c.Solid.Append(leaf, Matrix4x4.TRS(crown, rotation, Vector3.one));
            }

            Ball(c.Solid, crown + new Vector3(-.07f * s, -.05f * s, -.08f * s), Vector3.one * .085f * s, C.BeachWoodDark, 5, 8);
            Ball(c.Solid, crown + new Vector3(.08f * s, -.06f * s, -.06f * s), Vector3.one * .08f * s, C.BeachWoodDark, 5, 8);
        }

        private static void Umbrella(Cluster c, float x, float z, float s, C first, C second)
        {
            Shadow(c.Flat, x + .25f, z - .2f, 1.35f * s, 1.05f * s, .5f * s, C.BeachSandShade);
            Block(c.Solid, x, z, .07f, .07f, 0, .78f * s, R(.035f), .01f, C.BeachWoodDark, C.BeachWoodDark);
            const int Slices = 10;
            var apex = new Vector3(x, .98f * s, z);
            for (int i = 0; i < Slices; i++)
            {
                float a = Mathf.PI * 2 * i / Slices, b = Mathf.PI * 2 * (i + 1) / Slices;
                var p = new Vector3(x + Mathf.Cos(a) * .72f * s, .68f * s, z + Mathf.Sin(a) * .72f * s);
                var q = new Vector3(x + Mathf.Cos(b) * .72f * s, .68f * s, z + Mathf.Sin(b) * .72f * s);
                var color = i % 2 == 0 ? first : second;
                var normal = Vector3.Cross(q - apex, p - apex).normalized;
                if (normal.y < 0) { normal = -normal; }
                c.Solid.Tri(c.Solid.Add(apex, normal, color), c.Solid.Add(q, normal, color), c.Solid.Add(p, normal, color));
                // Diềm tròn ở mép để dù trông phồng và mềm.
                var middle = (p + q) * .5f;
                Ball(c.Solid, middle, new Vector3(.12f * s, .045f * s, .12f * s), color, 4, 8);
            }

            Ball(c.Solid, apex + Vector3.up * .03f, Vector3.one * .06f * s, C.BeachWood, 4, 8);
        }

        private static void Lounger(Cluster c, float x, float z)
        {
            Shadow(c.Flat, x, z, .46f, .62f, .1f, C.BeachSandShade);
            Box(c.Solid, x, 0, z, .36f, .1f, .5f, C.BeachWood, .05f);
            Box(c.Solid, x, .1f, z - .04f, .38f, .08f, .4f, C.BeachCream, .05f);
            Box(c.Solid, x, .14f, z + .18f, .34f, .16f, .12f, C.BeachCream, .06f);
        }

        private static void Stool(Cluster c, float x, float z)
        {
            Shadow(c.Flat, x, z, .24f, .2f, .09f, C.BeachSandShade);
            Block(c.Solid, x, z, .08f, .08f, 0, .17f, R(.04f), .01f, C.BeachWoodDark, C.BeachWoodDark);
            Block(c.Solid, x, z, .27f, .27f, .17f, .24f, R(.135f), .03f, C.BeachCream, C.BeachCream);
        }

        private static void Rock(Cluster c, float x, float z, float size)
        {
            Shadow(c.Flat, x, z, size * 2.1f, size * 1.5f, size * .7f, C.BeachSandShade);
            Ball(c.Solid, new Vector3(x, size * .25f, z), new Vector3(size, size * .6f, size * .8f), C.BeachRock, 5, 9);
        }

        private static void Tuft(Cluster c, float x, float z, float s)
        {
            Slab(c.Flat, x + .06f, z - .05f, .24f * s, .16f * s, .010f, R(.07f * s), C.BeachSandShade);
            ConeShape(c.Solid, x, 0, z, .045f * s, .24f * s, C.BeachSage);
            ConeShape(c.Solid, x - .08f * s, 0, z + .02f, .04f * s, .17f * s, C.BeachSageLight);
            ConeShape(c.Solid, x + .08f * s, 0, z - .01f, .04f * s, .19f * s, C.BeachSageLight);
        }

        private static void Starfish(Cluster c, float x, float z)
        {
            for (int i = 0; i < 5; i++)
            {
                var arm = new Mb();
                Ball(arm, new Vector3(.08f, 0, 0), new Vector3(.1f, .028f, .038f), C.BeachApricot, 4, 8);
                c.Solid.Append(arm, Matrix4x4.TRS(new Vector3(x, .03f, z), Quaternion.Euler(0, i * 72 + 18, 0), Vector3.one));
            }
        }

        // Cảnh xa: mỗi ô trống một nhóm nhỏ chọn theo hạt giống cố định.
        private static void BeachScene(Cluster target, Rect cell, int seed, bool south)
        {
            var item = new Cluster();
            int kind = seed % 6;
            if (kind == 0) { Palm(item, -.35f, .1f, 1f, seed * 37 % 360); Palm(item, .45f, -.25f, .75f, seed * 71 % 360); Tuft(item, .1f, .4f, 1); }
            else if (kind == 1) { Umbrella(item, -.1f, .05f, .95f, seed % 2 == 0 ? C.BeachMauve : C.BeachApricot, C.BeachCream); Lounger(item, -.55f, -.45f); Lounger(item, .45f, -.45f); }
            else if (kind == 2) { Hut(item, seed); }
            else if (kind == 3) { Rock(item, -.35f, .15f, .3f); Rock(item, .05f, -.05f, .18f); Tuft(item, .45f, .2f, 1.1f); Starfish(item, .35f, -.35f); }
            else if (kind == 4) { Palm(item, .15f, .05f, 1.05f, seed * 53 % 360); Rock(item, -.5f, -.3f, .18f); Tuft(item, -.4f, .35f, .9f); }
            else { Tuft(item, -.35f, .2f, 1.1f); Tuft(item, .35f, -.15f, .85f); Starfish(item, 0, -.35f); Rock(item, .25f, .35f, .16f); }
            float scale = Mathf.Min(1.1f, cell.width / 1.9f, cell.height / 1.75f);
            var shift = new Vector3(cell.center.x + (seed % 5 - 2) * .05f, 0, cell.center.y + (seed % 3 - 1) * .06f);
            var matrix = Matrix4x4.TRS(shift, Quaternion.identity, new Vector3(scale, south ? Mathf.Min(.85f, scale) : scale, scale));
            target.Solid.Append(item.Solid, matrix);
            target.Flat.Append(item.Flat, Matrix4x4.TRS(shift, Quaternion.identity, new Vector3(scale, 1, scale)));
        }

        private static void BeachScatter(Cluster c, Rect area, int seed)
        {
            var at = area.center + new Vector2((seed % 5 - 2) * .06f, (seed % 7 - 3) * .045f);
            float s = Mathf.Min(area.width, area.height);
            if (seed % 3 == 0) { Palm(c, at.x, at.y, Mathf.Min(.7f, s * .65f), seed * 47 % 360); }
            else if (seed % 3 == 1) { Rock(c, at.x, at.y, s * .16f); }
            else { Tuft(c, at.x, at.y, s); }
        }

        private static void Hut(Cluster c, int seed)
        {
            C roof = seed % 2 == 0 ? C.BeachApricot : C.BeachMauve;
            Shadow(c.Flat, 0, .08f, 1.3f, .92f, .18f, C.BeachSandShade);
            Block(c.Solid, 0, .08f, 1.1f, .72f, 0, .48f, R(.12f), .04f, C.BeachCream, C.BeachCream);
            Block(c.Solid, 0, .09f, 1.32f, .92f, .48f, .68f, R(.3f), .13f, roof, roof);
            Box(c.Solid, -.25f, 0, -.29f, .22f, .3f, .05f, C.BeachWoodDark, .02f);
            Window(c.Solid, .24f, -.29f, .34f, .12f, .18f);
        }

        // Nền: cát chia ô bởi cùng lưới đường; cột bên phải và dải dưới cùng là biển, có viền bọt và cầu gỗ.
        private static Mb BuildBeachGround(LevelDef level)
        {
            var g = new Mb();
            float x = level.Cols * .5f, z = level.Rows * .5f;
            float ix = x + StreetInner, ox = ix + StreetWidth, iz = z + StreetInner, oz = iz + StreetWidth;
            Cap(g, Shape(0, 0, Far * 2, Far * 2, R(0), 0), 0, C.BeachRoad);
            var spanX = new[] { new Vector2(-Far, -ox), new Vector2(-ix, ix), new Vector2(ox, Far) };
            var spanZ = new[] { new Vector2(-Far, -oz), new Vector2(-iz, iz), new Vector2(oz, Far) };
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    float w = spanX[i].y - spanX[i].x, d = spanZ[j].y - spanZ[j].x;
                    float cx = (spanX[i].x + spanX[i].y) * .5f, cz = (spanZ[j].x + spanZ[j].y) * .5f;
                    bool centre = i == 1 && j == 1;
                    Slab(g, cx, cz, w, d, .004f, R(centre ? .46f : .5f), C.BeachCurb, .035f);
                    if (!centre) { Slab(g, cx, cz, w - .34f, d - .34f, .006f, R(.38f), C.BeachSand); }
                }
            }

            // Biển bên phải: một mép bọt rồi mặt nước.
            float shore = ox + .75f;
            Slab(g, (shore + Far) * .5f, 0, Far - shore, iz * 2 - .3f, .0075f, R(.7f), C.BeachFoam);
            Slab(g, (shore + .16f + Far) * .5f, 0, Far - shore - .16f, iz * 2 - .62f, .008f, R(.6f), C.BeachWater);
            // Biển phía dưới: các đĩa chồng khít nhau tạo mép lượn mềm; mặt nước chính phủ chờm lên chân sóng để không hở nền.
            float tide = oz + 3.2f;
            for (float at = -7.5f; at <= 7.5f; at += .5f) { Slab(g, at, -(tide + Wave(at)), 1.1f, .9f, .0075f, R(.45f), C.BeachFoam); }
            for (float at = -7.5f; at <= 7.5f; at += .5f) { Slab(g, at, -(tide + Wave(at) + .2f), 1.1f, .9f, .008f, R(.45f), C.BeachWater); }
            Slab(g, 0, -(tide + .35f + Far) * .5f, Far * 2, Far - tide - .35f, .0082f, R(.05f), C.BeachWater);
            // Cầu gỗ vươn ra nước, nằm ngoài làn đường bên phải.
            for (int plank = 0; plank < 7; plank++) { Slab(g, ox + .42f + plank * .19f, -.9f, .16f, .8f, .0095f, R(.04f), C.BeachWood, .015f); }
            float mx = (ix + ox) * .5f, mz = (iz + oz) * .5f;
            for (float t = -18; t <= 18; t += .82f)
            {
                if (Mathf.Abs(Mathf.Abs(t) - mx) > .75f) { Slab(g, t, mz, .4f, .075f, .002f, R(.035f), C.Dash); Slab(g, t, -mz, .4f, .075f, .002f, R(.035f), C.Dash); }
                if (Mathf.Abs(Mathf.Abs(t) - mz) > .75f) { Slab(g, mx, t, .075f, .4f, .002f, R(.035f), C.Dash); Slab(g, -mx, t, .075f, .4f, .002f, R(.035f), C.Dash); }
            }

            Seams(g, level, C.BeachSandShade);
            // Hạt cát sẫm lấm tấm.
            for (int i = 0; i < 90; i++)
            {
                float tx = Mathf.Repeat(i * 3.71f, 14) - 7, tz = Mathf.Repeat(i * 5.37f, 22) - 11;
                bool nearRoad = Mathf.Abs(Mathf.Abs(tx) - mx) < .85f || Mathf.Abs(Mathf.Abs(tz) - mz) < .85f;
                bool wet = tx > shore - .2f && Mathf.Abs(tz) < iz || tz < -(tide - .6f);
                if (!nearRoad && !wet && (Mathf.Abs(tx) > ox || Mathf.Abs(tz) > oz)) { Slab(g, tx, tz, .08f, .05f, .0065f, R(.025f), C.BeachSandShade); }
            }

            GateStrips(g, level);
            return g;
        }

        private static float Wave(float at) => Mathf.Sin(at * 1.7f) * .18f;

        // Cảnh xa không được mọc giữa biển.
        private static void ReserveSea(List<Rect> reserved, LevelDef level)
        {
            float x = level.Cols * .5f, z = level.Rows * .5f;
            float ox = x + StreetInner + StreetWidth, iz = z + StreetInner, oz = iz + StreetWidth;
            reserved.Add(Rect.MinMaxRect(ox + .6f, -iz, Far, iz));
            reserved.Add(Rect.MinMaxRect(-Far, -Far, Far, -(oz + 2.6f)));
        }
    }
}
