"""036: atlas hiệu ứng rửa xe ở hầm cổng nước: bọt, bong bóng, tia nước, giọt, hơi, ánh lấp lánh, sao, vòng sáng.

Chạy ở gốc repo:  python tools/make-wash-art.py [ảnh_ra]
Lưới 4 × 2 ô 128 px; thứ tự ô phải khớp enum WashSprite (Presentation/Wash/WashSpriteBatch.cs).
Mỗi hình vẽ trong 112 px giữa ô, chừa viền 8 px để mipmap không lem sang ô bên.
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT = "Assets/_Project/Art/VFX/Wash/wash_atlas.png"
ORDER = ["foam", "bubble", "streak", "drop", "mist", "glint", "star", "ring"]
CELL, DRAW = 128, 112
SPRITES = {}


def grid(size):
    v = (np.arange(size) + .5) / size * 2 - 1
    x, y = np.meshgrid(v, -v)  # y hướng lên
    return x, y


def clamp(a):
    return np.clip(a, 0, 1)


def smooth(a, b, x):
    t = clamp((x - a) / (b - a))
    return t * t * (3 - 2 * t)


def rgb(code):
    return np.array([int(code[i:i + 2], 16) / 255 for i in (1, 3, 5)])


def save(name, colour, alpha):
    data = np.dstack([clamp(colour), clamp(alpha)])
    SPRITES[name] = Image.fromarray(np.round(data * 255).astype(np.uint8), "RGBA")


def flat(size, code):
    return np.ones((size, size, 3)) * rgb(code)


def mix(base, code, amount):
    return base + (rgb(code) - base) * clamp(amount)[..., None]


# Bọt xà phòng đặc: trắng, đáy ngả xanh, viền xanh nhạt, một chấm bóng.
S = 128
x, y = grid(S)
r = np.hypot(x, y)
colour = flat(S, "#FFFFFF")
colour = mix(colour, "#BFE3FF", smooth(.15, -.85, y) * .85)
colour = mix(colour, "#8CC4F2", smooth(.70, .93, r) * .8)
colour = mix(colour, "#FFFFFF", smooth(.26, .16, np.hypot(x + .34, y - .38)))
save("foam", colour, smooth(.97, .90, r))

# Bong bóng trong: vành mỏng, ánh hồng xanh.
colour = flat(S, "#CDEFFF")
colour = mix(colour, "#F7C8FF", smooth(-.2, .9, x - y) * .7)
colour = mix(colour, "#FFFFFF", smooth(.22, .08, np.hypot(x + .36, y - .40)))
alpha = smooth(.52, .88, r) * smooth(.96, .90, r) * .95 + smooth(.96, .90, r) * .12
alpha = np.maximum(alpha, smooth(.22, .08, np.hypot(x + .36, y - .40)))
save("bubble", colour, alpha)

# Tia nước: giọt kéo dài, đầu đậm đuôi mờ (đầu hướng +x).
x, y = grid(S)
half = .05 + .17 * smooth(-1, .75, x)
body = smooth(1.0, .45, np.abs(y) / half) * smooth(-1.0, -.35, x) * smooth(.98, .74, x)
colour = flat(S, "#BDEBFF")
colour = mix(colour, "#FFFFFF", smooth(.9, .2, np.abs(y) / half))
save("streak", colour, body)

# Giọt nước tròn.
r = np.hypot(x, y)
colour = mix(flat(S, "#7FD0FF"), "#FFFFFF", smooth(.5, .15, np.hypot(x + .25, y - .28)))
save("drop", colour, smooth(.9, .75, r))

# Hơi nước: đám mờ mềm.
save("mist", flat(S, "#EAF8FF"), smooth(1.0, 0.0, r) ** 1.6)

# Ánh lấp lánh bốn cánh.
arm = np.maximum(smooth(1, 0, np.abs(x) ** .55 + np.abs(y) ** .55), 0)
core = smooth(.42, 0, r) ** 1.4
glow = smooth(.95, 0, r) ** 2.4 * .45
colour = mix(flat(S, "#FFF3B0"), "#FFFFFF", core * 1.4)
save("glint", colour, clamp(arm * 2.2 + core + glow))

# Sao hoạt hình vàng viền cam (vẽ lớn rồi thu nhỏ cho mịn).
BIG = 512


def star_mask(outer, inner):
    img = Image.new("L", (BIG, BIG), 0)
    pts = []
    for i in range(10):
        a = np.pi / 2 + i * np.pi / 5
        rad = (outer if i % 2 == 0 else inner) * BIG / 2
        pts.append((BIG / 2 + rad * np.cos(a), BIG / 2 - rad * np.sin(a) + BIG * .02))
    ImageDraw.Draw(img).polygon(pts, fill=255)
    return img


def over(base, code, mask):
    top = Image.new("RGBA", (BIG, BIG), tuple(int(c * 255) for c in rgb(code)) + (255,))
    base.paste(top, (0, 0), mask)


outline = star_mask(.86, .44).filter(ImageFilter.MaxFilter(31)).filter(ImageFilter.GaussianBlur(5)).point(lambda v: 255 if v > 110 else 0)
star = Image.new("RGBA", (BIG, BIG), (0, 0, 0, 0))
over(star, "#E8791A", outline)
over(star, "#FFD83D", star_mask(.84, .43))
over(star, "#FFF29A", star_mask(.50, .26))
SPRITES["star"] = star.resize((S, S), Image.LANCZOS)

# Vòng sáng lan ra.
S = 256
x, y = grid(S)
r = np.hypot(x, y)
ring = np.exp(-((r - .78) / .075) ** 2) * smooth(1.0, .93, r)
save("ring", flat(S, "#FFFFFF"), ring)


def main():
    out = Path(sys.argv[1] if len(sys.argv) > 1 else OUT)
    out.parent.mkdir(parents=True, exist_ok=True)
    atlas = Image.new("RGBA", (CELL * 4, CELL * 2), (255, 255, 255, 0))
    for index, name in enumerate(ORDER):
        sprite = SPRITES[name].resize((DRAW, DRAW), Image.LANCZOS)
        pad = (CELL - DRAW) // 2
        atlas.paste(sprite, (index % 4 * CELL + pad, index // 4 * CELL + pad))
    atlas.save(out, optimize=True)
    print("ok", out, atlas.size)


if __name__ == "__main__":
    main()
