"""034: vẽ dải mây cuối đường của trang Chọn màn.

Chạy ở gốc repo:  python -X utf8 tools/make-level-clouds.py
Ảnh 1024x720: mép dưới bồng bềnh trong suốt, phần trên cùng trắng đặc để Image kiểu Sliced kéo cao tùy ý
(viền dưới = BORDER). Nhiều lớp cụm mây, lớp thấp đè lên lớp cao.
"""
import random
from pathlib import Path

import cv2
import numpy as np
from PIL import Image

OUT = Path("Assets/_Project/Art/UI/LevelMap/cloud_top.png")
W, H, BORDER = 1024, 720, 660
SS = 2                                   # vẽ gấp đôi rồi thu nhỏ cho mép mịn

# (độ cao đáy cụm tính từ đỉnh ảnh, cỡ, màu đỉnh, màu đáy), vẽ từ sau ra trước
ROWS = (
    (205, .80, "#FFFFFF", "#F4F9FF"),
    (290, .92, "#FFFFFF", "#EBF3FF"),
    (380, 1.00, "#FFFFFF", "#E0ECFF"),
    (462, 1.08, "#FFFFFF", "#D3E3FD"),
    (566, 1.14, "#FFFFFF", "#C4D8FA"),
)


def rgb(code):
    return np.array([int(code[i:i + 2], 16) for i in (1, 3, 5)], np.float32) / 255


def clump(cx, base, size, rnd):
    """Một cụm mây: vài khối tròn chung đáy phẳng, khối giữa cao nhất."""
    big = rnd.uniform(78, 96) * size
    circles = [(cx, base - big * .62, big)]
    for side in (-1, 1):
        r = big * rnd.uniform(.62, .76)
        circles.append((cx + side * big * rnd.uniform(.82, .98), base - r * .56, r))
        small = big * rnd.uniform(.38, .48)
        circles.append((cx + side * big * rnd.uniform(1.42, 1.62), base - small * .5, small))
    return circles, big


def main():
    rnd = random.Random(34)
    h, w = H * SS, W * SS
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32) / SS
    colour = np.ones((h, w, 3), np.float32)
    alpha = np.zeros((h, w), np.float32)

    def over(paint, cover):
        nonlocal colour, alpha
        total = cover + alpha * (1 - cover)
        safe = np.maximum(total, 1e-5)[..., None]
        colour = (paint * cover[..., None] + colour * (alpha * (1 - cover))[..., None]) / safe
        alpha = total

    for index, (base, size, top, low) in enumerate(ROWS):
        x = -90 + (index % 2) * 105 + rnd.uniform(-30, 30)
        while x < W + 150:
            lift = rnd.uniform(-22, 22)
            circles, big = clump(x, base + lift, size, rnd)
            mask = np.zeros((h, w), np.float32)
            for cx, cy, r in circles:
                mask = np.maximum(mask, np.clip((r - np.hypot(xx - cx, yy - cy)) * SS / 1.6 + .5, 0, 1))
            # Đáy phẳng bo nhẹ; lớp trước cùng giữ đáy tròn cho mép dưới bồng bềnh.
            if index < len(ROWS) - 1:
                mask *= np.clip((base + lift + 16 - yy) / 22, 0, 1)
            # Bóng mềm hắt lên lớp phía sau và quầng mờ dưới đáy.
            shadow = cv2.GaussianBlur(mask, (0, 0), 11 * SS)
            shifted = np.roll(shadow, 12 * SS, axis=0)
            shifted[:12 * SS] = 0
            over(np.broadcast_to(rgb("#8FB0EC"), (h, w, 3)).copy(), shifted * .26)
            t = np.clip((yy - (base + lift - big * 1.45)) / (big * 1.55), 0, 1) ** 1.7
            paint = rgb(top) * (1 - t)[..., None] + rgb(low) * t[..., None]
            # Viền sáng mép trên cho từng cụm có khối.
            rim = np.clip(mask - np.roll(mask, 9 * SS, axis=0), 0, 1)
            paint = paint + (1 - paint) * cv2.GaussianBlur(rim, (0, 0), 2.5 * SS)[..., None]
            over(paint.astype(np.float32), mask)
            x += big * rnd.uniform(1.75, 2.15)
    # Lấp kín khe phía sau mọi cụm để mặt đường không lộ qua; trên cùng chuyển dần sang trắng.
    t = np.clip((yy - 60) / 440, 0, 1)[..., None]
    fill = rgb('#FFFFFF') * (1 - t) + rgb('#D9E7FF') * t
    cover = np.clip((505 - yy) / 46, 0, 1)
    total = alpha + cover * (1 - alpha)
    colour = (colour * alpha[..., None] + fill * (cover * (1 - alpha))[..., None]) / np.maximum(total, 1e-5)[..., None]
    alpha = total

    out = np.dstack([np.clip(colour, 0, 1), np.clip(alpha, 0, 1)])
    # Hàng trên cùng trắng đặc tuyệt đối để phần kéo giãn không lộ vân.
    out[:(H - BORDER) * SS] = 1
    image = Image.fromarray((out * 255 + .5).astype(np.uint8), "RGBA").resize((W, H), Image.LANCZOS)
    OUT.parent.mkdir(parents=True, exist_ok=True)
    image.save(OUT)
    sky = Image.new("RGBA", (W, H + 260), (88, 118, 172, 255))
    sky.alpha_composite(image, (0, 0))
    Path("Logs/034-may").mkdir(parents=True, exist_ok=True)
    sky.convert("RGB").save("Logs/034-may/may-xem.png")
    print(OUT, image.size, "viền dưới", BORDER)


if __name__ == "__main__":
    main()
