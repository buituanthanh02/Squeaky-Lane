#!/usr/bin/env python3
"""034-e: ghép sáu khu bản đồ (Logs/034-agy/v2 hoặc v3) thành dải dọc, phai màu ở chỗ nối,
cắt thành các tấm texture và tách tâm đường theo từng hàng ảnh.

Dùng: python tools/stitch-saga-map.py [thư mục ảnh khu] [thư mục ra]
Ảnh khu theo thứ tự DƯỚI lên TRÊN: khu-1 ... khu-6 (tên cố định bên dưới).
Ra: saga_1.png (đáy) ... saga_N.png, saga_path.json, stitched-preview.png.
Khu lẻ uốn trái trước (x = 0.5 - A sin), khu chẵn uốn phải trước, A = 0.19 bề ngang.
"""
import json
import os
import sys

import numpy as np
from PIL import Image
from scipy import ndimage as ndi

SRC = sys.argv[1] if len(sys.argv) > 1 else "Logs/034-agy/v2"
OUT = sys.argv[2] if len(sys.argv) > 2 else "Logs/034-agy/v3/saga"
NAMES = ["khu-1-lang-rua-xe", "khu-2-pho-an-vat", "khu-3-duong-dua",
         "khu-4-cong-vien", "khu-5-nui-tuyet", "khu-6-bien-may"]
OVERLAP = 120          # số hàng chồng giữa hai khu
TILES = 3              # số tấm texture (mỗi tấm cao <= 2400 px)
AMPLITUDE = 0.19       # biên độ đường theo bề ngang (đúng khung đường đã đưa cho họa sĩ)
FIRST_FROM_BOTTOM = 420   # nút màn 1 cách đáy ảnh (px ảnh)
TOP_CLOUD = 520        # chừa phía trên cho mây (px ảnh)
STEP = 6               # khoảng cách mẫu tâm đường (px ảnh)


def load(name):
    return np.array(Image.open(os.path.join(SRC, name + ".png")).convert("RGB")).astype(np.float32)


def road_mask(a):
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    m = (abs(r - 249) < 9) & (abs(g - 241) < 10) & (abs(b - 224) < 14)
    m = ndi.binary_opening(m, iterations=2)
    lab, k = ndi.label(m)
    if k == 0:
        return m
    sizes = ndi.sum(m, lab, range(1, k + 1))
    return lab == (int(np.argmax(sizes)) + 1)


def centre(a, y0, y1):
    m = road_mask(a)[y0:y1]
    xs = np.where(m.any(axis=0))[0]
    return None if len(xs) == 0 else float(xs.mean())


def shift_x(a, dx):
    dx = int(round(dx))
    if dx == 0:
        return a
    o = np.roll(a, dx, axis=1)
    if dx > 0:
        o[:, :dx] = o[:, dx:dx + 1]
    else:
        o[:, dx:] = o[:, dx - 1:dx]
    return o


def noise(h, w, scale, seed):
    r = np.random.default_rng(seed).normal(size=(h, w)).astype(np.float32)
    r = ndi.gaussian_filter(r, scale)
    return r / (np.abs(r).max() + 1e-6)


zones = [load(n) for n in NAMES]
H, W, _ = zones[0].shape
shifts = [0.0]
for i in range(1, len(zones)):
    ca = centre(zones[i - 1], 6, 40)
    cb = centre(zones[i], H - 40, H - 6)
    d = 0.0 if (ca is None or cb is None) else ca - cb
    zones[i] = shift_x(zones[i], d)
    shifts.append(d)

total_h = H * len(zones) - OVERLAP * (len(zones) - 1)
canvas = np.zeros((total_h, W, 3), np.float32)
tops, y = [], total_h - H
for _ in zones:
    tops.append(y)
    y -= (H - OVERLAP)
canvas[tops[0]:tops[0] + H] = zones[0]
xs = np.arange(W)[None, :]
road_w = np.exp(-((xs - W * 0.5) / (W * 0.17)) ** 2)
for i in range(1, len(zones)):
    top, B = tops[i], zones[i]
    ov0 = top + H - OVERLAP
    t = np.linspace(1.0, 0.0, OVERLAP)[:, None]
    n = noise(OVERLAP, W, 24, 100 + i) * 0.42 + noise(OVERLAP, W, 8, 200 + i) * 0.14
    a = np.clip((t + n - 0.5) * 3.0 + 0.5, 0, 1)
    a_road = np.clip((t - 0.5) * 3.0 + 0.5, 0, 1)
    a = (a * (1 - road_w) + a_road * road_w)[..., None]
    canvas[top:top + H - OVERLAP] = B[:H - OVERLAP]
    canvas[ov0:ov0 + OVERLAP] = canvas[ov0:ov0 + OVERLAP] * (1 - a) + B[H - OVERLAP:] * a

# sương mỏng ở chỗ nối
img = Image.fromarray(np.clip(canvas, 0, 255).astype(np.uint8)).convert("RGBA")
for si in range(1, len(zones)):
    cy = tops[si] + H - OVERLAP // 2
    ys = np.arange(total_h)[:, None]
    prof = np.exp(-((ys - cy) / 85.0) ** 2)
    nz = 0.65 + 0.35 * (noise(total_h, W, 30, 300 + si) * 0.5 + 0.5)
    fog = prof * nz * (0.60 * (1 - road_w) + 0.12 * road_w)
    white = Image.new("RGBA", (W, total_h), (255, 252, 247, 255))
    white.putalpha(Image.fromarray((np.clip(fog, 0, 1) * 255).astype(np.uint8)))
    img = Image.alpha_composite(img, white)
final = img.convert("RGB")

os.makedirs(OUT, exist_ok=True)
final.save(os.path.join(OUT, "stitched.png"))
tile_h = -(-total_h // TILES)
tiles = []
for k in range(TILES):                      # k = 0 là tấm ĐÁY
    y1 = total_h - k * tile_h
    y0 = max(0, y1 - tile_h)
    tile = final.crop((0, y0, W, y1))
    name = "saga_%d.png" % (k + 1)
    tile.save(os.path.join(OUT, name))
    tiles.append({"name": name, "height": y1 - y0})

# tâm đường theo hàng: công thức (khu k, t từ đáy khu) + hiệu chỉnh bằng màu đường
arr = np.array(final).astype(np.float32)
mask = road_mask(arr)
analytic = np.zeros(total_h, np.float32)
bounds = [tops[i + 1] + H - OVERLAP // 2 for i in range(len(zones) - 1)]   # hàng giữa vùng chồng của khu i và i+1
for row in range(total_h):
    own = sum(1 for b in bounds if row < b)        # số ranh giới nằm dưới hàng này = chỉ số khu sở hữu
    t = (tops[own] + H - row) / float(H)           # 0 ở đáy khu, 1 ở đỉnh khu
    sign = -1.0 if own % 2 == 0 else 1.0           # khu lẻ (chỉ số chẵn) uốn trái trước
    analytic[row] = 0.5 + sign * AMPLITUDE * np.sin(2 * np.pi * t)
measured = np.full(total_h, np.nan, np.float32)
for row in range(total_h):
    xs_ = np.where(mask[row])[0]
    if len(xs_) > 40:
        c = xs_.mean() / W
        if abs(c - analytic[row]) < 0.06:
            measured[row] = c
combined = np.where(np.isnan(measured), analytic, 0.5 * measured + 0.5 * analytic)
combined = ndi.gaussian_filter1d(combined, 22)
dev = np.nanmax(np.abs(measured - analytic)) if np.isfinite(measured).any() else 0
print("so hang do duoc:", int(np.isfinite(measured).sum()), "/", total_h, "lech lon nhat so voi cong thuc: %.3f" % dev)

centre_top_to_bottom = [round(float(v), 5) for v in combined[::STEP]]
data = {
    "width": W,
    "height": total_h,
    "step": STEP,
    "firstFromBottom": FIRST_FROM_BOTTOM,
    "lastFromBottom": total_h - TOP_CLOUD,
    "tiles": tiles,
    "centreTopToBottom": centre_top_to_bottom,
}
with open(os.path.join(OUT, "saga_path.json"), "w", encoding="utf-8") as f:
    json.dump(data, f)
final.resize((W // 3, total_h // 3), Image.LANCZOS).save(os.path.join(OUT, "stitched-preview.png"))
print("canvas", W, total_h, "tiles", tiles, "dich cac khu", [round(s, 1) for s in shifts])
