# 030-g: hình cho cú biến hình của nút màn (mẫu B, bọt xà phòng). Chạy: python -X utf8 tools/make-pop-art.py
# Hạt (bọt, sao) và quầng tối sinh bằng code; bóng bong bóng lấy từ Art/UI/Logo của dự án.
# Bóng trắng, quầng vàng và viền sáng cắt theo đúng dáng nút trong game: cần ảnh chụp Game view 1284x2778 ở
# Logs/030-nut/<m13|h14|s15>-<den|trang>.png (cùng một khung, lót nền đen rồi nền trắng ngay sau nút).
import os
import numpy as np
import cv2
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ART = os.path.join(ROOT, "Assets", "_Project", "Art", "UI")
OUT = os.path.join(ART, "Menu030")
SHOTS = os.path.join(ROOT, "Logs", "030-nut")

UNIT = 1.311554                 # 1 đơn vị Canvas = ngần này pixel ảnh chụp
BOX = (100, 1740, 1184, 2282)   # vùng cắt quanh nút
FLOOR = 2254                    # dưới mức này là thanh tab, không thuộc nút
PAD = 90
LOOKS = (("normal", "m13"), ("hard", "h14"), ("super", "s15"))


def read(path):
    return np.array(Image.open(path).convert("RGB"), np.float32) / 255.0


def save(name, rgb, alpha, size=None):
    rgba = np.dstack([np.broadcast_to(np.array(rgb, np.float32) / 255, alpha.shape + (3,)), alpha]).astype(np.float32)
    if size is not None:
        premul = rgba.copy()
        premul[..., :3] *= premul[..., 3:]
        premul = cv2.resize(premul, size, interpolation=cv2.INTER_AREA)
        premul[..., :3] = np.where(premul[..., 3:] > 0.004, premul[..., :3] / np.maximum(premul[..., 3:], 0.004),
                                   np.array(rgb, np.float32) / 255)
        rgba = premul
    Image.fromarray((np.clip(rgba, 0, 1) * 255 + 0.5).astype(np.uint8), "RGBA").save(os.path.join(OUT, name + ".png"))


def silhouette(shot):
    x0, y0, x1, y1 = BOX
    black = read(os.path.join(SHOTS, shot + "-den.png"))[y0:y1, x0:x1]
    white = read(os.path.join(SHOTS, shot + "-trang.png"))[y0:y1, x0:x1]
    mask = (np.clip(1 - (white - black).mean(2), 0, 1) > 0.55).astype(np.uint8)
    mask[FLOOR - y0:] = 0
    return cv2.copyMakeBorder(mask, PAD, PAD, PAD, PAD, cv2.BORDER_CONSTANT, value=0)


def disc(radius):
    return cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * radius + 1, 2 * radius + 1))


def buttons():
    for look, shot in LOOKS:
        mask = silhouette(shot)
        h, w = mask.shape
        size = (int(round(w / UNIT)), int(round(h / UNIT)))
        half = (size[0] // 2, size[1] // 2)
        save("menu_pop_white_" + look, (255, 255, 255), cv2.GaussianBlur(mask.astype(np.float32), (0, 0), 1.2), size)
        wide = cv2.GaussianBlur(cv2.dilate(mask, disc(24)).astype(np.float32), (0, 0), 20)
        save("menu_pop_halo_" + look, (255, 196, 70), np.clip(wide - mask, 0, 1) * 0.95, half)
        edge = cv2.dilate(mask, disc(9)).astype(np.float32) - cv2.erode(mask, disc(9)).astype(np.float32)
        save("menu_pop_rim_" + look, (255, 246, 190), np.clip(cv2.GaussianBlur(edge, (0, 0), 5) * 1.15, 0, 1) * 0.92, size)
        print(look, "cỡ trên Canvas", size)

    x0, y0, x1, y1 = BOX
    # Tâm nút ở (642; 2059,5) trên ảnh chụp.
    print("lệch tâm hình so với tâm nút (đơn vị Canvas, y lên trên):",
          round(((x0 + x1) / 2 - 642) / UNIT, 1), round((2059.5 - (y0 + y1) / 2) / UNIT, 1))


def shade():
    y, x = np.mgrid[-1:1:192j, -1:1:192j].astype(np.float32)
    a = np.clip((1 - np.sqrt(x * x + y * y)) * 1.9, 0, 1)
    save("menu_pop_shade", (46, 38, 122), a * a * (3 - 2 * a))


# ---------- bảng hạt 4 x 2 ô, mỗi ô 128 px, hình nằm trong 124 px giữa ô ----------
CELL, INNER = 128, 124


def foam(size):
    n = size * 3
    y, x = np.mgrid[-1:1:n * 1j, -1:1:n * 1j].astype(np.float32)
    r = np.sqrt(x * x + y * y)
    a = np.clip((0.96 - r) * 30, 0, 1)
    shade_amount = np.clip((r - 0.45) / 0.5, 0, 1) ** 1.6
    colour = np.ones((n, n, 3), np.float32)
    edge = np.array((104, 188, 248), np.float32) / 255
    colour += (edge - 1) * shade_amount[..., None]
    highlight = np.exp(-(((x + 0.36) / 0.16) ** 2 + ((y + 0.40) / 0.11) ** 2))
    colour = colour + (1 - colour) * highlight[..., None]
    premul = np.dstack([colour * a[..., None], a]).astype(np.float32)
    return cv2.resize(premul, (size, size), interpolation=cv2.INTER_AREA)


def bubble(name, size):
    rgba = np.array(Image.open(os.path.join(ART, "Logo", name)).convert("RGBA"), np.float32) / 255
    premul = rgba.copy()
    premul[..., :3] *= premul[..., 3:]
    side = max(premul.shape[:2])
    top, left = (side - premul.shape[0]) // 2, (side - premul.shape[1]) // 2
    premul = cv2.copyMakeBorder(premul, top, side - premul.shape[0] - top, left, side - premul.shape[1] - left,
                                cv2.BORDER_CONSTANT, value=0)
    premul = cv2.resize(premul, (size, size), interpolation=cv2.INTER_AREA)
    # Đậm thêm để đọc được trên nền đường nhạt (bản xem thử vẽ hai lần).
    return np.clip(premul + premul * 0.7 * (1 - premul[..., 3:]), 0, 1)


def star(rgb, size):
    n = size * 4
    y, x = np.mgrid[-1:1:n * 1j, -1:1:n * 1j].astype(np.float32)
    r = np.abs(x) ** 0.62 + np.abs(y) ** 0.62
    core = np.clip((0.98 - r) * 7, 0, 1)
    halo = np.exp(-(x * x + y * y) * 5.5) * 0.72
    a = cv2.resize(np.clip(core + halo, 0, 1), (size, size), interpolation=cv2.INTER_AREA)
    white = cv2.resize(np.clip((0.93 - r) * 5, 0, 1), (size, size), interpolation=cv2.INTER_AREA)
    colour = np.array(rgb, np.float32) / 255
    colour = colour + (1 - colour) * white[..., None]
    return np.dstack([colour * a[..., None], a]).astype(np.float32)


def bits():
    cells = [foam(INNER), bubble("deco_bubble_a.png", INNER), bubble("deco_bubble_b.png", INNER),
             star((158, 112, 255), INNER), star((255, 112, 190), INNER), star((255, 176, 30), INNER)]
    sheet = np.zeros((CELL * 2, CELL * 4, 4), np.float32)
    gap = (CELL - INNER) // 2
    for i, image in enumerate(cells):
        top, left = (i // 4) * CELL + gap, (i % 4) * CELL + gap
        sheet[top:top + INNER, left:left + INNER] = image
    alpha = sheet[..., 3:]
    straight = np.where(alpha > 0.004, sheet[..., :3] / np.maximum(alpha, 0.004), 1.0)
    rgba = np.dstack([straight, alpha[..., 0]])
    Image.fromarray((np.clip(rgba, 0, 1) * 255 + 0.5).astype(np.uint8), "RGBA").save(os.path.join(OUT, "menu_pop_bits.png"))


if __name__ == "__main__":
    buttons()
    shade()
    bits()
    print("xong:", OUT)
