"""036: khay đặt sau thanh booster (mẫu F1): tấm tím đậm bo hai góc trên, viền be, gờ tối bên trong.

Chạy ở gốc repo:  python tools/make-booster-tray.py [file_ra]
Ảnh dùng kiểu 9-slice, viền cắt trái 70, dưới 8, phải 70, trên 80 pixel (đặt trong import của Unity).
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image

SIZE, RADIUS = 256, 60
RIM, SHADE = 9, 5                 # bề dày viền be và gờ tối ngay dưới viền
FILL_ALPHA = .96
FILL_BOTTOM, FILL_TOP = "#2B2760", "#3E3880"
RIM_COLOUR, SHADE_COLOUR = "#F6DDB8", "#1E1B48"
OUT = "Assets/_Project/Art/UI/Booster/booster_tray.png"


def rgb(code):
    return np.array([int(code[i:i + 2], 16) / 255 for i in (1, 3, 5)])


def tray():
    steps = np.arange(SIZE) + .5
    x, y = np.meshgrid(steps, steps)  # y tính từ đáy ảnh
    corner_x = np.maximum(0, np.maximum(RADIUS - x, x - (SIZE - RADIUS)))
    corner_y = np.maximum(0, y - (SIZE - RADIUS))
    distance = np.hypot(corner_x, corner_y) - RADIUS
    # Ngoài vùng góc: khoảng cách tới mép trái, phải hoặc trên. Mép dưới nằm ngoài màn nên không viền.
    straight = (corner_x <= 0) & (corner_y <= 0)
    distance = np.where(straight, -np.minimum(np.minimum(x, SIZE - x), SIZE - y), distance)
    inward = -distance

    colour = rgb(FILL_BOTTOM) + (rgb(FILL_TOP) - rgb(FILL_BOTTOM)) * (y / SIZE)[..., None]
    alpha = np.full((SIZE, SIZE), FILL_ALPHA)
    shade = inward < RIM + SHADE
    colour[shade], alpha[shade] = rgb(SHADE_COLOUR), 1
    rim = inward < RIM
    colour[rim], alpha[rim] = rgb(RIM_COLOUR), 1
    alpha *= np.clip(.5 - distance, 0, 1)
    return np.dstack([colour, alpha])


def main():
    target = Path(sys.argv[1] if len(sys.argv) > 1 else OUT)
    pixels = np.flipud(tray())  # PNG lưu hàng trên cùng trước
    Image.fromarray(np.round(pixels * 255).astype(np.uint8), "RGBA").save(target, optimize=True)
    print(f"{target} {SIZE}x{SIZE}")


if __name__ == "__main__":
    main()
