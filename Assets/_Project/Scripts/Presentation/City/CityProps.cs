using UnityEngine;

namespace SqueakyLane.Presentation
{
    // Các vật trong khu phố: cửa hàng, công viên, nhà, cây, đài phun, ghế, đèn.
    public static partial class CityBuilder
    {
        private static void Bush(Mb mb, float x, float y, float z, float s, C color)
        {
            Ball(mb, new Vector3(x, y + s * .55f, z), new Vector3(s, s * .75f, s * .85f), color);
            Ball(mb, new Vector3(x - s * .7f, y + s * .4f, z + s * .1f), Vector3.one * s * .6f, color);
            Ball(mb, new Vector3(x + s * .7f, y + s * .4f, z - s * .05f), Vector3.one * s * .65f, C.LeafLight);
        }
        private static void Blooms(Mb mb, float x, float y, float z, float spread, C color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float t = count > 1 ? i / (count - 1f) - .5f : 0;
                var at = new Vector3(x + t * spread, y + (i % 2) * .025f, z + (i % 3 - 1) * .035f);
                Ball(mb, at, new Vector3(.08f, .055f, .075f), color, 5, 10);
                Ball(mb, at + new Vector3(0, .052f, -.01f), new Vector3(.028f, .018f, .028f), C.Flower, 3, 8);
            }
        }
        private static void Tree(Cluster c, float x, float z, float s, C shade, float tall = 0)
        {
            float v = tall > 0 ? tall : s; // v: cỡ theo chiều cao, tách khỏi bề ngang để cây dải dưới to mà không cao
            Slab(c.Flat, x + .18f * s, z - .14f * s, .95f * s, .75f * s, .010f, R(.37f * s), shade);
            Slab(c.Flat, x, z, .46f * s, .38f * s, .012f, R(.19f * s), C.Soil, .02f);
            Block(c.Solid, x, z, .17f * s, .17f * s, 0, .45f * v, R(.085f * s), .03f, C.Wood, C.Wood);
            Ball(c.Solid, new Vector3(x, .68f * v, z), new Vector3(.4f * s, .33f * v, .38f * s), C.Leaf, 9, 16);
            var puffs = new[]
            {
                new Vector4(-.28f, .64f, -.12f, .22f), new Vector4(.29f, .66f, -.08f, .22f), new Vector4(-.18f, .7f, .23f, .21f),
                new Vector4(.2f, .72f, .21f, .2f), new Vector4(0, .62f, -.27f, .2f)
            };
            foreach (var p in puffs) { Ball(c.Solid, new Vector3(x + p.x * s, p.y * v, z + p.z * s), new Vector3(p.w * s, p.w * v, p.w * s), C.Leaf); }
            Ball(c.Solid, new Vector3(x - .08f * s, .93f * v, z + .02f * s), new Vector3(.22f * s, .13f * v, .2f * s), C.LeafLight);
            Ball(c.Solid, new Vector3(x - .27f * s, .82f * v, z - .1f * s), new Vector3(.13f * s, .09f * v, .12f * s), C.LeafLight);
        }
        private static void Table(Cluster c, float x, float z)
        {
            Shadow(c.Flat, x, z, .3f, .24f, .12f, C.WalkShade);
            Block(c.Solid, x, z, .07f, .07f, 0, .19f, R(.035f), .01f, C.WoodDark, C.WoodDark);
            Block(c.Solid, x, z, .34f, .34f, .19f, .25f, R(.17f), .025f, C.White, C.White);
            foreach (float side in new[] { -1f, 1f })
            {
                Box(c.Solid, x + side * .26f, 0, z, .15f, .13f, .17f, C.CoralDark, .06f);
                Box(c.Solid, x + side * .34f, .06f, z, .05f, .23f, .17f, C.CoralDark, .025f);
            }
        }
        private static void Window(Mb mb, float x, float z, float w, float y0, float h)
        {
            Box(mb, x, y0 - .025f, z, w + .06f, h + .05f, .045f, C.White, .018f);
            Box(mb, x, y0, z - .018f, w, h, .03f, C.Glass, .012f);
            Box(mb, x, y0, z - .036f, .022f, h, .012f, C.White, .005f);
        }

        private static void Fountain(Cluster c, float x, float z)
        {
            Shadow(c.Flat, x, z, .92f, .8f, .4f, C.WalkShade);
            Block(c.Solid, x, z, .92f, .82f, 0, .17f, R(.41f), .05f, C.Stone, C.White);
            // 036: vành quanh mặt nước xanh đậm (thay màu Line gần đen, nặng hơn hẳn viền phố 0,5).
            Slab(c.Solid, x, z, .72f, .62f, .172f, R(.31f), C.Glass, .02f, C.GateBlue);
            Block(c.Solid, x, z, .15f, .15f, .17f, .44f, R(.075f), .02f, C.Stone, C.Stone);
            Block(c.Solid, x, z, .46f, .42f, .42f, .52f, R(.21f), .04f, C.Stone, C.White);
            Slab(c.Solid, x, z, .32f, .28f, .522f, R(.14f), C.Glass);
            Block(c.Solid, x, z, .08f, .08f, .52f, .68f, R(.04f), .015f, C.Stone, C.Stone);
            Ball(c.Solid, new Vector3(x, .74f, z), new Vector3(.09f, .12f, .09f), C.Glass);
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI / 4;
                Ball(c.Solid, new Vector3(x + Mathf.Cos(angle) * .27f, .4f, z + Mathf.Sin(angle) * .25f), new Vector3(.035f, .065f, .035f), C.Glass, 5, 8);
            }
        }
        private static void Pine(Cluster c, float x, float z, float height)
        {
            Shadow(c.Flat, x, z, height * .6f, height * .45f, height * .22f, C.GrassShade);
            Block(c.Solid, x, z, height * .13f, height * .13f, 0, height * .25f, R(height * .065f), .015f, C.WoodDark, C.WoodDark);
            ConeShape(c.Solid, x, height * .18f, z, height * .34f, height * .42f, C.LeafDark);
            ConeShape(c.Solid, x, height * .42f, z, height * .27f, height * .37f, C.Leaf);
            ConeShape(c.Solid, x, height * .66f, z, height * .19f, height * .34f, C.LeafLight);
        }
        private static void Lamp(Cluster c, float x, float z)
        {
            Shadow(c.Flat, x, z, .2f, .14f, .07f, C.GrassShade);
            Block(c.Solid, x, z, .13f, .13f, 0, .07f, R(.065f), .02f, C.GrayDark, C.GrayDark);
            Block(c.Solid, x, z, .05f, .05f, .07f, .68f, R(.025f), .008f, C.GrayDark, C.GrayDark);
            Ball(c.Solid, new Vector3(x, .76f, z), Vector3.one * .1f, C.Flower);
            Block(c.Solid, x, z, .22f, .22f, .83f, .88f, R(.11f), .025f, C.GrayDark, C.GrayDark);
        }

        private static void Parasol(Cluster c, float x, float z, C color)
        {
            Table(c, x, z);
            Block(c.Solid, x, z, .045f, .045f, .25f, .6f, R(.022f), .008f, C.White, C.White);
            ConeShape(c.Solid, x, .55f, z, .36f, .2f, color);
            Ball(c.Solid, new Vector3(x, .76f, z), Vector3.one * .04f, C.White, 4, 8);
        }
        private static void Bench(Cluster c, float x, float z)
        {
            Shadow(c.Flat, x, z, .66f, .3f, .08f, C.GrassShade);
            foreach (float side in new[] { -.25f, .25f }) { Box(c.Solid, x + side, 0, z, .05f, .13f, .24f, C.GrayDark, .015f); }
            for (int i = 0; i < 3; i++) { Box(c.Solid, x, .13f, z - .08f + i * .085f, .66f, .035f, .07f, C.Wood, .015f); }
            Box(c.Solid, x, .21f, z - .13f, .66f, .07f, .04f, C.Wood, .015f);
            Box(c.Solid, x, .31f, z - .14f, .66f, .06f, .035f, C.WoodDark, .012f);
        }

        // Nền theo kích thước màn: đường là lớp đáy, 9 ô phố bo góc đặt lên trên nên giao lộ tự bo, đường chạy ra khỏi khung.
    }
}
