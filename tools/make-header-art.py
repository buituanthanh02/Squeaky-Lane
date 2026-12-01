"""036: hình header màn chơi (mẫu "khung kem như nút booster"): viên xu, đồng hồ, tên màn, nút cài đặt, sương đỉnh.

Chạy ở gốc repo:  python tools/make-header-art.py [thư_mục_ra]
Các viên dùng kiểu 9-slice; số đo viền cắt in ra cuối lượt chạy (đặt trong import của Unity).
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image

OUT = "Assets/_Project/Art/UI/Header"
CREAM, CREAM_LIP = "#FBE7CB", "#C58F57"
GLOSS = .24
# mặt viên: (màu trên, màu dưới)
ORANGE = ("#FFC445", "#FF8A1C")
PURPLE = ("#8F6BF0", "#5737B8")
RED = ("#FF6B6B", "#D92B3A")
TEAL = ("#35D6BE", "#0E9F92")
VIOLET = ("#B56BFF", "#7B2FD0")
# tên: (rộng, cao, bán kính, mặt, bề dày viền, bề dày đáy)
PILLS = {
    "hud_coin": (256, 112, 50, ORANGE, 10, 11),
    "hud_clock": (256, 124, 56, PURPLE, 10, 12),
    "hud_clock_low": (256, 124, 56, RED, 10, 12),
    "hud_level_normal": (256, 112, 50, TEAL, 10, 11),
    "hud_level_hard": (256, 112, 50, RED, 10, 11),
    "hud_level_super": (256, 112, 50, VIOLET, 10, 11),
    "hud_gear": (128, 134, 40, PURPLE, 9, 9),
}
FOG_COLOUR, FOG_ALPHA, FOG_SOLID = "#E6E0F6", .42, .38  # sương đặc tới 38% chiều cao rồi tan dần


def rgb(code):
    return np.array([int(code[i:i + 2], 16) / 255 for i in (1, 3, 5)])


def clamp(value):
    return np.clip(value, 0, 1)


def blend(base, colour, amount):
    return base + (colour - base) * amount[..., None]


def rounded(x, y, half_width, centre_y, half_height, radius):
    """Khoảng cách có dấu tới hình chữ nhật bo góc, tâm x = 0."""
    qx = np.abs(x) - (half_width - radius)
    qy = np.abs(y - centre_y) - (half_height - radius)
    return np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - radius


def pill(width, height, radius, face, rim, lip):
    x, y = np.meshgrid(np.arange(width) + .5 - width * .5, np.arange(height) + .5)  # y tính từ đáy ảnh
    outer = rounded(x, y, width * .5, height * .5, height * .5, radius)
    inner = rounded(x, y, width * .5, (height + lip) * .5, (height - lip) * .5, radius)
    rise = clamp((y - lip) / (height - lip))
    colour = blend(np.ones((height, width, 3)) * rgb(face[1]), rgb(face[0]), rise)
    shine = rounded(x, y, width * .5 - radius * .7, height - rim - height * .17, height * .11, height * .11)
    colour = blend(colour, np.ones(3), np.where(shine < 0, GLOSS, 0.0))
    # Viền kem ngoài mặt, dưới cùng là đáy kem sẫm cho viên nổi lên như nút booster.
    colour = blend(np.ones((height, width, 3)) * rgb(CREAM), colour, clamp(-inner - rim + .5))
    colour = blend(np.ones((height, width, 3)) * rgb(CREAM_LIP), colour, clamp(.5 - inner))
    return np.dstack([colour, clamp(.5 - outer)])


def fog():
    depth = 1 - np.arange(256) / 255  # hàng 0 là đáy ảnh; depth = 0 ở đỉnh
    fade = clamp((depth - FOG_SOLID) / (1 - FOG_SOLID))
    alpha = FOG_ALPHA * (1 - fade * fade * (3 - 2 * fade))
    pixels = np.ones((256, 4, 4))
    pixels[..., :3] = rgb(FOG_COLOUR)
    pixels[..., 3] = alpha[:, None]
    return pixels


def save(pixels, path):
    # PNG lưu hàng trên cùng trước.
    Image.fromarray(np.round(np.flipud(pixels) * 255).astype(np.uint8), "RGBA").save(path, optimize=True)


def main():
    folder = Path(sys.argv[1] if len(sys.argv) > 1 else OUT)
    folder.mkdir(parents=True, exist_ok=True)
    for name, spec in PILLS.items():
        save(pill(*spec), folder / f"{name}.png")
        width, height, radius = spec[:3]
        side, end = min(radius + 6, int(width * .48)), min(radius + 6, int(height * .48))
        print(f"{name}: {width}x{height}, viền cắt trái/phải {side}, trên/dưới {end}")
    save(fog(), folder / "hud_fog.png")
    print("hud_fog: 4x256")


if __name__ == "__main__":
    main()
