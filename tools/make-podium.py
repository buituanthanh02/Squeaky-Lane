# 025: bệ tròn xanh đặt chồng xu trên bảng nhận thưởng (khối trụ dẹt, mờ lì, bóng mềm). Chạy lại cho cùng byte.
#   python tools/make-podium.py
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageFilter

OUT = Path(__file__).resolve().parents[1] / "Assets/_Project/Art/UI/Reward/podium_blue.png"
W, H, K = 640, 260, 4  # cỡ xuất và hệ số vẽ lớn rồi thu để mép mượt


def box(cx, cy, rx, ry):
    return [(cx - rx) * K, (cy - ry) * K, (cx + rx) * K, (cy + ry) * K]


def mask(draw_fn):
    m = Image.new("L", (W * K, H * K), 0)
    draw_fn(ImageDraw.Draw(m))
    return m


def gradient(top, bottom, y0, y1):
    g = Image.new("RGBA", (1, H * K))
    for y in range(H * K):
        t = min(1.0, max(0.0, (y / K - y0) / (y1 - y0)))
        g.putpixel((0, y), tuple(round(a + (b - a) * t) for a, b in zip(top, bottom)) + (255,))
    return g.resize((W * K, H * K))


def paint(canvas, colour, m):
    layer = colour.copy()
    layer.putalpha(ImageChops.multiply(layer.getchannel("A"), m))
    canvas.alpha_composite(layer)


def main():
    cx, top, rx, ry, depth = W / 2, 96, 286, 74, 52
    canvas = Image.new("RGBA", (W * K, H * K), (0, 0, 0, 0))

    shadow = mask(lambda d: d.ellipse(box(cx, top + depth + 16, rx + 6, ry), fill=120))
    shadow = shadow.filter(ImageFilter.GaussianBlur(14 * K))
    paint(canvas, Image.new("RGBA", canvas.size, (6, 22, 84, 255)), shadow)

    def side(d):
        d.ellipse(box(cx, top + depth, rx, ry), fill=255)
        d.rectangle([(cx - rx) * K, top * K, (cx + rx) * K, (top + depth) * K], fill=255)

    paint(canvas, gradient((24, 92, 214), (11, 49, 138), top + 30, top + depth + ry), mask(side))
    # Mặt bệ: vành sáng ngoài, lòng đậm hơn một chút.
    paint(canvas, gradient((112, 184, 255), (63, 142, 250), top - ry, top + ry),
          mask(lambda d: d.ellipse(box(cx, top, rx, ry), fill=255)))
    paint(canvas, gradient((23, 92, 216), (45, 123, 240), top - ry, top + ry),
          mask(lambda d: d.ellipse(box(cx, top + 2, rx - 14, ry - 8), fill=255)))

    OUT.parent.mkdir(parents=True, exist_ok=True)
    canvas.resize((W, H), Image.LANCZOS).save(OUT, optimize=True)
    print(OUT, OUT.stat().st_size, "bytes")


if __name__ == "__main__":
    main()
