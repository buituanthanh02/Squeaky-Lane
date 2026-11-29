# -*- coding: utf-8 -*-
"""Gộp hình vật trang trí của phố một lối ra (029-g) thành một atlas cho game.

Đọc Logs/029-08-town/props.json và props/*.png, ghi Assets/_Project/Art/Town/town_atlas.png + town_atlas.json.
Sau đó trong Unity chạy menu Tools/Squeaky Lane/029 Art/Build Lane Town.

    python tools/make-town-atlas.py
"""
import json
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from scipy import ndimage

ROOT = Path(__file__).resolve().parent.parent
SOURCE = ROOT / "Logs" / "029-08-town"
TARGET = ROOT / "Assets" / "_Project" / "Art" / "Town"
SIZE, PAD = 2048, 6
# Bề ngang tối đa trong atlas theo nhóm (đủ nét ở cỡ hiện trên điện thoại).
LIMIT = {"house": 340, "feature": 380, "tree": 150, "small": 120}
GROUP = {"house": "House", "feature": "Feature", "tree": "Tree", "small": "Small"}


def load(entry, scale):
    image = Image.open(SOURCE / entry["file"]).convert("RGBA")
    alpha = np.array(image.getchannel("A"))
    if alpha.min() > 8:
        raise SystemExit(f"{entry['name']}: hình không có nền trong suốt")
    box = image.getchannel("A").point(lambda a: 255 if a > 8 else 0).getbbox()
    image = image.crop(box)
    width = min(image.width, round(LIMIT[entry["group"]] * scale))
    image = image.convert("RGBa").resize((width, max(1, round(image.height * width / image.width))), Image.LANCZOS).convert("RGBA")
    # Màu của điểm trong suốt lấy từ điểm đục gần nhất để mép không viền tối khi lọc.
    data = np.array(image)
    solid = data[:, :, 3] > 24
    nearest = ndimage.distance_transform_edt(~solid, return_distances=False, return_indices=True)
    data[:, :, :3] = np.where(solid[:, :, None], data[:, :, :3], data[nearest[0], nearest[1], :3])
    return Image.fromarray(data)


def shadow():
    image = Image.new("L", (128, 64), 0)
    ImageDraw.Draw(image).ellipse((18, 12, 110, 52), fill=255)
    alpha = image.filter(ImageFilter.GaussianBlur(7))
    white = Image.new("RGBA", image.size, (255, 255, 255, 0))
    white.putalpha(alpha)
    return white


def pack(items):
    """Xếp theo hàng, vật cao trước. Trả về vị trí từng vật hoặc None nếu không vừa."""
    places, x, y, row = {}, PAD, PAD, 0
    for name, image in sorted(items, key=lambda item: (-item[1].height, item[0])):
        if x + image.width + PAD > SIZE:
            x, y, row = PAD, y + row + PAD, 0
        if y + image.height + PAD > SIZE:
            return None
        places[name] = (x, y)
        x += image.width + PAD
        row = max(row, image.height)
    return places


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    entries = json.loads((SOURCE / "props.json").read_text(encoding="utf-8"))
    scale = 1.0
    while True:
        items = [(e["name"], load(e, scale)) for e in entries] + [("_shadow", shadow())]
        places = pack(items)
        if places:
            break
        scale *= 0.92
    atlas = Image.new("RGBA", (SIZE, SIZE))
    sizes = {}
    for name, image in items:
        atlas.paste(image, places[name])
        sizes[name] = image.size

    def cell(name):
        (x, y), (w, h) = places[name], sizes[name]
        # Gốc UV của Unity ở góc dưới trái.
        return {"x": x / SIZE, "y": 1 - (y + h) / SIZE, "w": w / SIZE, "h": h / SIZE}

    props = []
    for e in entries:
        w, h = sizes[e["name"]]
        props.append({"name": e["name"], "group": GROUP[e["group"]], "width": e["width_cells"], "aspect": h / w, **cell(e["name"])})
    TARGET.mkdir(parents=True, exist_ok=True)
    atlas.save(TARGET / "town_atlas.png", optimize=True)
    (TARGET / "town_atlas.json").write_text(
        json.dumps({"shadow": cell("_shadow"), "props": props}, ensure_ascii=False, indent=1), encoding="utf-8")
    print(f"{len(props)} vật, tỉ lệ {scale:.2f}, atlas {SIZE}x{SIZE}")


if __name__ == "__main__":
    main()
