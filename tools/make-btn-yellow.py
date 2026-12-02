"""036: nút vàng cho nút xác nhận của bảng xem trước booster.

Đổi tông btn_green sang vàng (xoay màu, giữ độ sáng và viền kem) để nút xác nhận nổi hẳn lên khỏi nền tối,
giống nút vàng của game mẫu. Chạy: python tools/make-btn-yellow.py
Ảnh ra: Assets/_Project/Art/UI/Buttons/btn_yellow.png (Unity tự tạo .meta khi nhập; sao thiết lập cắt 9 mảnh từ btn_green).
"""
import colorsys
import os

from PIL import Image

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "_Project", "Art", "UI", "Buttons")
SOURCE = os.path.join(ROOT, "btn_green.png")
TARGET = os.path.join(ROOT, "btn_yellow.png")

# Xanh lá nằm quanh 100 độ; vàng tươi (như nút game mẫu) quanh 46 độ.
FROM_HUE = 100 / 360.0
TO_HUE = 47 / 360.0


def main():
    image = Image.open(SOURCE).convert("RGBA")
    pixels = image.load()
    for y in range(image.height):
        for x in range(image.width):
            r, g, b, a = pixels[x, y]
            if a == 0:
                continue
            h, s, v = colorsys.rgb_to_hsv(r / 255.0, g / 255.0, b / 255.0)
            # Chỉ đổi những điểm đang xanh lá và đủ rực; viền kem (ít bão hòa) giữ nguyên.
            if s > 0.18 and abs(h - FROM_HUE) < 0.12:
                h = TO_HUE + (h - FROM_HUE) * 0.5
                s = min(1.0, s * 0.92)
                v = min(1.0, v * 1.32 + 0.02)
                r2, g2, b2 = colorsys.hsv_to_rgb(h, s, v)
                pixels[x, y] = (int(r2 * 255), int(g2 * 255), int(b2 * 255), a)
    image.save(TARGET)
    print("ghi", TARGET)


if __name__ == "__main__":
    main()
