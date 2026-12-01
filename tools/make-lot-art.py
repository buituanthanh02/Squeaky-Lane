"""036: ảnh gạch mặt bãi (mẫu 2B): ô cờ bo tròn mờ, tông tím xanh theo phố, vài cụm bọt xà phòng.

Chạy ở gốc repo:  python tools/make-lot-art.py [file_ra]
Ảnh phủ 4×4 ô bãi và lặp lại; hàng ô dưới cùng của ảnh ứng với v = 0 trong Unity. Mọi số đo tính theo cạnh một ô.
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image

CELL, SPAN = 256, 4
OUT = "Assets/_Project/Art/Mechanics/Lot/lot_tiles.png"

LIGHT, DARK, GROUT, FOAM = "#929BC6", "#878FBC", "#6B729F", "#D9E6FA"
HALF, RADIUS = .468, .15          # nửa cạnh viên gạch và bán kính bo góc
BEVEL_WIDTH, BEVEL = .05, .07     # mép trên sáng, mép dưới tối
RING = .016                       # bề dày viền bọt
# (cột, hàng tính từ dưới, u, v, bán kính)
BUBBLES = [
    (0, 0, .74, .27, .085), (0, 0, .60, .18, .045), (0, 0, .80, .45, .028),
    (2, 1, .26, .72, .070), (2, 1, .38, .82, .035),
    (3, 3, .72, .70, .060), (3, 3, .82, .58, .030),
    (1, 2, .24, .24, .050), (1, 2, .17, .37, .026),
]


def rgb(code):
    return np.array([int(code[i:i + 2], 16) / 255 for i in (1, 3, 5)])


def clamp(value):
    return np.clip(value, 0, 1)


def blend(base, colour, amount):
    return base + (colour - base) * amount[..., None]


def tile(column, row):
    steps = (np.arange(CELL) + .5) / CELL
    u, v = np.meshgrid(steps, steps)  # chỉ số hàng tăng theo v
    qx = np.abs(u - .5) - (HALF - RADIUS)
    qy = np.abs(v - .5) - (HALF - RADIUS)
    edge_distance = np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - RADIUS
    inside = clamp(.5 - edge_distance * CELL)

    face = np.ones((CELL, CELL, 3)) * rgb(LIGHT if (column + row) % 2 == 0 else DARK)
    edge = clamp(1 + edge_distance / BEVEL_WIDTH)
    up = v - .5
    shade = 1 + edge * edge * np.where(up > 0, BEVEL, -BEVEL) * clamp(np.abs(up) * 3)
    face = face * shade[..., None]

    for bubble_column, bubble_row, x, y, radius in BUBBLES:
        if (bubble_column, bubble_row) != (column, row):
            continue
        distance = np.hypot(u - x, v - y)
        fill = clamp((radius - distance) * CELL * .8)
        ring = fill * clamp((distance - (radius - RING)) * CELL * .8 + .5)
        spark = clamp((radius * .24 - np.hypot(u - x + radius * .35, v - y - radius * .38)) * CELL * .8)
        face = blend(face, rgb(FOAM), clamp(fill * .10 + ring * .34 + spark * .55))

    return clamp(blend(np.ones((CELL, CELL, 3)) * rgb(GROUT), face, inside))


def main():
    target = Path(sys.argv[1] if len(sys.argv) > 1 else OUT)
    rows = [np.hstack([tile(column, row) for column in range(SPAN)]) for row in range(SPAN)]
    # PNG lưu hàng trên cùng trước, nên lật lại để hàng 0 nằm dưới đáy ảnh.
    pixels = np.flipud(np.vstack(rows))
    target.parent.mkdir(parents=True, exist_ok=True)
    Image.fromarray(np.round(pixels * 255).astype(np.uint8), "RGB").save(target, optimize=True)
    print(f"{target} {CELL * SPAN}x{CELL * SPAN}")


if __name__ == "__main__":
    main()
