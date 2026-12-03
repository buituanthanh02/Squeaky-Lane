#!/usr/bin/env python3
"""034-e: làm liền mối nối bản đồ bằng tranh của Antigravity (script chỉ cắt và dán, không vẽ).

  python tools/seam-saga-map.py cut     xếp khít sáu khu + đỉnh mây, cắt cửa sổ 848x1264 quanh mỗi mối
  python tools/seam-saga-map.py paste   dán dải giữa của tranh đã vẽ liền (seam-N-out.png), phủ dải mây
                                        cloud-band.png (tranh Antigravity, nền xanh lá) lên mọi mối, xuất ảnh xem
  python tools/seam-saga-map.py export <thư mục>   saga_1..4.png + saga_path.json cho trang Chọn màn
Mối 1 là khu 1-2 (dưới cùng), mối 6 là khu 6 - đỉnh mây. Mọi thứ nằm trong Logs/034-agy/v4.
"""
import json
import os
import sys

import numpy as np
from PIL import Image
from scipy import ndimage as ndi

SRC = "Logs/034-agy/v4"
OUT = os.path.join(SRC, "seams")
NAMES = ["khu-1-lang-rua-xe", "khu-2-pho-an-vat", "khu-3-duong-dua",
         "khu-4-cong-vien", "khu-5-nui-tuyet", "khu-6-bien-may"]
CAP = "dinh-may"
CAP_TRIM = 340      # cắt đáy đỉnh mây tới chỗ mặt đường hẹp gần bằng đường các khu
WINDOW = 1264       # cửa sổ đưa cho họa sĩ (bằng khổ một khu)
BAND = 250          # nửa chiều cao dải được thay bằng tranh mới
FEATHER = 90        # hai mép dải phai dần vào tranh gốc
CLOUD_SQUASH = 0.62 # ép dải mây thấp lại để không che mất xe gần mép khu
ROAD_CLEAR = 85     # nửa bề ngang chừa trống quanh tâm đường
ROAD_FADE = 120     # mây dày dần ra hai bên trong khoảng này
ROAD_HAZE = 0.12    # độ đục còn lại trên mặt đường
TILE_MAX = 2400     # chiều cao tối đa một tấm texture
STEP = 6            # khoảng cách mẫu tâm đường (px ảnh)
FIRST_FROM_BOTTOM = 420    # nút màn 1 cách đáy ảnh
LAST_FROM_BOTTOM = 7360    # nút màn cuối: ngay dưới dải mây của đỉnh
SOFT = 48           # nửa chiều cao vùng làm mềm vết cắt trước khi đưa cho họa sĩ


def load(path):
    return np.array(Image.open(path).convert("RGB")).astype(np.float32)


def draft():
    """Xếp khít (không chồng) từ trên xuống; trả về ảnh và hàng của từng mối, mối 1 ở dưới cùng."""
    cap = load(os.path.join(SRC, CAP + ".png"))[:-CAP_TRIM]
    parts = [cap] + [load(os.path.join(SRC, n + ".png")) for n in reversed(NAMES)]
    edges = np.cumsum([p.shape[0] for p in parts])[:-1]
    return np.concatenate(parts, axis=0), [int(e) for e in reversed(edges)]


def save(a, path):
    Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(path)


def soften(canvas, y):
    """Pha mỗi hàng quanh mối với hàng đối xứng: vết cắt sắc thì họa sĩ giữ nguyên nó (đã thấy ở mối 1)."""
    soft = canvas.copy()
    for d in range(-SOFT, SOFT):
        w = 0.5 * (1.0 - abs(d + 0.5) / SOFT)
        soft[y + d] = canvas[y + d] * (1 - w) + canvas[y - 1 - d] * w
    return soft


def cloud_layer(width):
    """Tách dải mây Antigravity vẽ trên nền xanh lá; trả về (màu, độ đục) đã co theo bề ngang bản đồ."""
    a = load(os.path.join(OUT, "cloud-band.png"))
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    top = np.maximum(r, b)
    key = float(np.median((g - top)[:80]))                  # độ xanh thật của nền (không đúng #00FF00 tuyệt đối)
    alpha = np.clip((1.0 - np.clip(g - top, 0, key) / key - 0.08) / 0.88, 0, 1)
    rgb = np.dstack([r, np.minimum(g, top + 6), b])          # khử ám xanh ở viền
    rows = np.where((alpha > 0.08).mean(axis=1) > 0.02)[0]
    rgba = np.dstack([rgb, alpha * 255])[rows[0]:rows[-1] + 1]
    img = Image.fromarray(np.clip(rgba, 0, 255).astype(np.uint8), "RGBA")
    w = int(width * 1.06)
    img = img.resize((w, int(img.height * w / img.width * CLOUD_SQUASH)), Image.LANCZOS)
    img = img.crop(((w - width) // 2, 0, (w - width) // 2 + width, img.height))
    x = np.array(img).astype(np.float32)
    return x[..., :3], x[..., 3:] / 255.0


def road_centre(canvas, y):
    """Tâm mặt đường màu kem ở hàng y (đoạn liền rộng nhất), không thấy thì lấy giữa ảnh."""
    best_w, best_c = 0, canvas.shape[1] / 2.0
    ref = np.array([248, 240, 222], np.float32)
    for row in range(y - 20, y + 21, 10):
        m = (np.abs(canvas[row] - ref) < (14, 16, 22)).all(axis=1)
        edges = np.flatnonzero(np.diff(np.r_[0, m.astype(np.int8), 0]))
        for x0, x1 in zip(edges[::2], edges[1::2]):
            if 80 < x1 - x0 < 320 and x1 - x0 > best_w:
                best_w, best_c = x1 - x0, (x0 + x1) / 2.0
    return best_c


def cut():
    canvas, joins = draft()
    os.makedirs(OUT, exist_ok=True)
    for i, y in enumerate(joins, 1):
        piece = soften(canvas, y)
        save(piece[y - WINDOW // 2:y + WINDOW // 2], os.path.join(OUT, "seam-%d-in.png" % i))
    print("cao", canvas.shape[0], "moi noi", joins)


def compose():
    """Trả về (bản chưa phủ mây, bản đã phủ mây, các mối đã dán)."""
    canvas, joins = draft()
    for y in joins:
        canvas = soften(canvas, y)
    done = []
    for i, y in enumerate(joins, 1):
        path = os.path.join(OUT, "seam-%d-out.png" % i)
        if not os.path.exists(path):
            continue
        new = np.array(Image.open(path).convert("RGB").resize((canvas.shape[1], WINDOW), Image.LANCZOS)).astype(np.float32)
        y0, y1 = y - BAND, y + BAND
        piece = new[WINDOW // 2 - BAND:WINDOW // 2 + BAND]
        old = canvas[y0:y1].copy()
        # bù lệch màu chung giữa tranh mới và tranh gốc, đo ở hai mép dải
        edge = np.r_[0:FEATHER, 2 * BAND - FEATHER:2 * BAND]
        piece = piece + np.median((old[edge] - piece[edge]).reshape(-1, 3), axis=0)
        d = np.minimum(np.arange(2 * BAND), np.arange(2 * BAND)[::-1])
        a = np.clip(d / float(FEATHER), 0, 1)
        a = (a * a * (3 - 2 * a))[:, None, None]
        canvas[y0:y1] = old * (1 - a) + piece * a
        done.append(i)
    plain = canvas.copy()
    if os.path.exists(os.path.join(OUT, "cloud-band.png")):
        rgb, alpha = cloud_layer(canvas.shape[1])
        h = rgb.shape[0]
        for i, y in enumerate(joins):
            c, m = (rgb, alpha) if i % 2 == 0 else (rgb[:, ::-1], alpha[:, ::-1])   # lật xen kẽ cho đỡ lặp
            y0 = y - h // 2
            # chừa mặt đường: mây chỉ phủ hai bên, trên đường còn một lớp rất mỏng
            cx = road_centre(canvas, y)
            side = np.clip((np.abs(np.arange(canvas.shape[1]) - cx) - ROAD_CLEAR) / ROAD_FADE, 0, 1)
            side = side * side * (3 - 2 * side)
            m = m * (ROAD_HAZE + (1 - ROAD_HAZE) * side)[None, :, None]
            print("moi", i + 1, "tam duong", round(cx))
            canvas[y0:y0 + h] = canvas[y0:y0 + h] * (1 - m) + c * m
        print("dai may cao", h)
    return plain, canvas, done


def paste():
    plain, canvas, done = compose()
    save(canvas, os.path.join(OUT, "gop.png"))
    small = Image.open(os.path.join(OUT, "gop.png"))
    small = small.resize((small.width // 2, small.height // 2), Image.LANCZOS)
    col = -(-small.height // 3)
    sheet = Image.new("RGB", (small.width * 3 + 32, col), (40, 40, 40))
    for c in range(3):      # đọc trái sang phải, trong mỗi cột đi từ dưới lên
        y1 = small.height - c * col
        p = small.crop((0, max(0, y1 - col), small.width, y1))
        sheet.paste(p, (c * (small.width + 16), col - p.height))
    sheet.save(os.path.join(OUT, "gop-3cot.png"))
    print("da dan moi", done, "->", os.path.join(OUT, "gop.png"))


def road_path(plain):
    """Dò tâm mặt đường từ đáy lên: mỗi hàng lấy đoạn màu đường gần tâm hàng trước nhất."""
    h, w, _ = plain.shape
    r, g, b = plain[..., 0], plain[..., 1], plain[..., 2]
    mask = (r > 235) & (g > 226) & (b > 196) & (b < 242) & (r - b > 8) & (r - b < 52)
    found = np.full(h, np.nan, np.float32)
    prev, prev_row = w / 2.0, h - 1
    for row in range(h - 1, -1, -1):
        edges = np.flatnonzero(np.diff(np.r_[0, mask[row].astype(np.int8), 0]))
        reach = min(24 + 1.1 * (prev_row - row), 90)
        best = None
        for x0, x1 in zip(edges[::2], edges[1::2]):
            c = (x0 + x1) / 2.0
            if 110 < x1 - x0 < 290 and abs(c - prev) <= reach and (best is None or abs(c - prev) < abs(best - prev)):
                best = c
        if best is not None:
            found[row] = best
            prev, prev_row = best, row
    ok = np.flatnonzero(~np.isnan(found))
    filled = np.interp(np.arange(h), ok, found[ok])
    return ndi.gaussian_filter1d(filled, 24), len(ok)


def export(target):
    plain, canvas, done = compose()
    assert done == [1, 2, 3, 4, 5, 6], "thiếu tranh mối nối: %s" % done
    h, w, _ = canvas.shape
    centre, good = road_path(plain)
    os.makedirs(target, exist_ok=True)
    final = Image.fromarray(np.clip(canvas, 0, 255).astype(np.uint8))
    count = -(-h // TILE_MAX)
    tile_h = -(-h // count)
    tiles = []
    for k in range(count):                      # k = 0 là tấm ĐÁY
        y1 = h - k * tile_h
        y0 = max(0, y1 - tile_h)
        name = "saga_%d.png" % (k + 1)
        final.crop((0, y0, w, y1)).save(os.path.join(target, name))
        tiles.append({"name": name, "height": y1 - y0})
    data = {"width": w, "height": h, "step": STEP, "firstFromBottom": FIRST_FROM_BOTTOM,
            "lastFromBottom": LAST_FROM_BOTTOM, "tiles": tiles,
            "centreTopToBottom": [round(float(v) / w, 5) for v in centre[::STEP]]}
    with open(os.path.join(target, "saga_path.json"), "w", encoding="utf-8") as f:
        json.dump(data, f)
    # ảnh soát: vẽ tâm đường dò được lên bản gộp (chỉ để kiểm, không đưa vào game)
    check = np.array(final).copy()
    for row in range(h - LAST_FROM_BOTTOM, h - FIRST_FROM_BOTTOM):
        x = int(round(centre[row]))
        check[row, max(0, x - 4):x + 5] = (230, 30, 60)
    Image.fromarray(check).resize((w // 3, h // 3), Image.LANCZOS).save(os.path.join(OUT, "tam-duong.png"))
    print("cao", h, "tam", count, [t["height"] for t in tiles], "hang do duoc", good, "/", h)


if __name__ == "__main__":
    if sys.argv[1] == "export":
        export(sys.argv[2])
    else:
        {"cut": cut, "paste": paste}[sys.argv[1]]()
