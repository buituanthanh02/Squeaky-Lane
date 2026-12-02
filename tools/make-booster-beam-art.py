"""036-b: ba hình phát sáng cho tia Đóng băng (đầu tia, đốm đuôi, vòng nổ), vẽ bằng gradient.
Chạy: python tools/make-booster-beam-art.py [thư mục ra]  (mặc định Assets/_Project/Art/UI/BoosterBeam).
Sau khi chạy lại, mở Unity để import; kiểu Sprite, không mipmap đã đặt sẵn trong .meta. RGB ở vùng trong suốt giữ màu quầng (không đen) để lọc song tuyến không ra viền tối.
"""
import os, sys
import numpy as np
from PIL import Image

OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), "..", "Assets", "_Project", "Art", "UI", "BoosterBeam")
os.makedirs(OUT, exist_ok=True)

WHITE = np.array([232, 252, 255], float)   # #E8FCFF lõi tuyết
MID = np.array([132, 211, 239], float)     # #84D3EF băng vừa
DEEP = np.array([46, 148, 212], float)     # #2E94D4 băng đậm


def smooth(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def ramp(t):
    """t 0..1: trắng → xanh vừa → xanh đậm."""
    t = np.clip(t, 0, 1)[..., None]
    first = WHITE + (MID - WHITE) * smooth(0, .5, t)
    return first + (DEEP - MID) * smooth(.5, 1, t)


def grid(size):
    c = (np.arange(size) + .5) / size * 2 - 1
    x, y = np.meshgrid(c, c)
    return x, y


def save(name, rgb, alpha):
    img = np.dstack([np.clip(rgb, 0, 255), np.clip(alpha, 0, 1)[..., None] * 255]).astype(np.uint8)
    Image.fromarray(img, "RGBA").save(os.path.join(OUT, name))


def orb(size=128):
    x, y = grid(size)
    d = np.sqrt(x * x + y * y)
    core = 1 - smooth(.10, .24, d)                       # lõi đặc, trắng nóng
    halo = np.exp(-(d / .42) ** 2) * .95 + np.exp(-(d / .8) ** 2) * .25
    halo *= 1 - smooth(.72, 1.0, d)                      # alpha mép = 0
    alpha = np.maximum(core, halo)
    rgb = ramp(smooth(.08, .95, d))
    rgb = rgb * (1 - core[..., None]) + WHITE * core[..., None]
    save("beam_orb.png", rgb, alpha)


def star(size=128):
    x, y = grid(size)
    ax, ay = np.abs(x) / .78, np.abs(y) / 1.0            # cánh dọc dài hơn cánh ngang
    spike = np.clip(1 - (ax ** .62 + ay ** .62), 0, 1) ** 1.15
    d = np.sqrt(x * x + y * y)
    glow = np.exp(-(d / .30) ** 2) * .9
    alpha = np.maximum(spike, glow) * (1 - smooth(.8, 1.0, d))
    rgb = ramp(smooth(.0, .8, d) * .75)
    core = 1 - smooth(.06, .2, d)
    rgb = rgb * (1 - core[..., None]) + WHITE * core[..., None]
    save("beam_star.png", rgb, np.maximum(alpha, core))


def ring(size=256):
    x, y = grid(size)
    d = np.sqrt(x * x + y * y)
    line = np.exp(-((d - .74) / .045) ** 2)              # vòng mỏng, dày ~6% ảnh
    haze = (1 - smooth(.0, .74, d)) * 0.0 + smooth(.0, .74, d) * (1 - smooth(.74, .86, d)) * .22
    alpha = np.maximum(line, haze) * (1 - smooth(.88, 1.0, d))
    rgb = ramp(smooth(.5, .95, d))
    inner = line * (1 - smooth(.74, .80, d))
    rgb = rgb * (1 - inner[..., None] * .8) + WHITE * (inner[..., None] * .8)
    save("beam_ring.png", rgb, alpha)


def preview():
    names = ["beam_orb.png", "beam_star.png", "beam_ring.png"]
    backs = [(169, 155, 195), (108, 63, 224)]
    sizes = [(50, 50), (128, 128), (256, 256)]
    sheet = Image.new("RGB", (3 * 300, 2 * 300), (0, 0, 0))
    for r, back in enumerate(backs):
        for c, name in enumerate(names):
            tile = Image.new("RGB", (300, 300), back)
            img = Image.open(os.path.join(OUT, name))
            big = img.resize(sizes[1] if c < 2 else sizes[2], Image.LANCZOS)
            tile.paste(big, ((300 - big.width) // 2, (300 - big.height) // 2), big)
            small = img.resize(sizes[0], Image.LANCZOS)
            tile.paste(small, (8, 8), small)               # cỡ thật ~50 px ở góc
            sheet.paste(tile, (c * 300, r * 300))
    sheet.save(os.path.join(OUT, "preview.png"))


if __name__ == "__main__":
    orb()
    star()
    ring()
    preview()
    total = sum(os.path.getsize(os.path.join(OUT, n)) for n in ["beam_orb.png", "beam_star.png", "beam_ring.png"])
    print("xong", OUT, total, "byte")
