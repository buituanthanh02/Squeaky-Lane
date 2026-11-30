# 030-h: hình hai thanh của trang chủ (thanh trên mẫu A, thanh tab mẫu 1 xanh biển; người làm chọn 30/11).
# Mọi hình tự vẽ bằng code; ảnh đại diện ghép từ các lớp xe trang chủ (Art/UI/Menu030).
# Chạy: python -X utf8 tools/make-menu-bars-art.py
# Kích thước theo ảnh màn 1284x2778 (1 đơn vị Canvas = 1,311554 px). Số in ra cuối được dùng trong MenuBarsTools.
import os, math
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ART = os.path.join(ROOT, "Assets", "_Project", "Art", "UI")
OUT = os.path.join(ART, "MenuBars030")
BOLD = os.path.join(ART, "Fonts", "Baloo2-ExtraBold.ttf")
SS = 3   # vẽ to gấp ba rồi thu nhỏ cho mép mịn


def rgb(code):
    code = code.lstrip("#")
    return np.array([int(code[i:i + 2], 16) for i in (0, 2, 4)], np.float32) / 255


class Layer:
    """Tấm vẽ nhân sẵn alpha; tọa độ đưa vào theo pixel thật, bên trong phóng SS lần."""

    def __init__(self, w, h, ss=SS):
        self.w, self.h, self.ss = w, h, ss
        self.px = np.zeros((h * ss, w * ss, 4), np.float32)

    # ----- mặt nạ -----
    def _mask(self, draw):
        im = Image.new("L", (self.w * self.ss, self.h * self.ss), 0)
        draw(ImageDraw.Draw(im), self.ss)
        return np.asarray(im, np.float32) / 255

    def rect(self, x0, y0, x1, y1, r=0):
        def draw(d, s):
            if x1 > x0 and y1 > y0:
                d.rounded_rectangle([x0 * s, y0 * s, x1 * s - 1, y1 * s - 1], radius=max(0, min(r, (x1 - x0) / 2, (y1 - y0) / 2)) * s, fill=255)
        return self._mask(draw)

    def ellipse(self, cx, cy, rx, ry=None):
        ry = rx if ry is None else ry
        return self._mask(lambda d, s: d.ellipse([(cx - rx) * s, (cy - ry) * s, (cx + rx) * s, (cy + ry) * s], fill=255))

    def poly(self, points, smooth=0):
        m = self._mask(lambda d, s: d.polygon([(x * s, y * s) for x, y in points], fill=255))
        return self.round_off(m, smooth) if smooth else m

    def line(self, points, width):
        def draw(d, s):
            d.line([(x * s, y * s) for x, y in points], fill=255, width=int(width * s), joint="curve")
            for x, y in (points[0], points[-1]):
                d.ellipse([(x - width / 2) * s, (y - width / 2) * s, (x + width / 2) * s, (y + width / 2) * s], fill=255)
        return self._mask(draw)

    def _kernel(self, r):
        k = max(1, int(round(r * self.ss)))
        return cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * k + 1, 2 * k + 1))

    def grow(self, mask, r):
        if r == 0:
            return mask
        return cv2.dilate(mask, self._kernel(r)) if r > 0 else cv2.erode(mask, self._kernel(-r), borderType=cv2.BORDER_REPLICATE)

    def round_off(self, mask, r):
        return np.clip((cv2.GaussianBlur(mask, (0, 0), r * self.ss) - 0.5) * (r * self.ss) * 1.6 + 0.5, 0, 1)

    def shift(self, mask, dx, dy):
        m = np.float32([[1, 0, dx * self.ss], [0, 1, dy * self.ss]])
        return cv2.warpAffine(mask, m, (mask.shape[1], mask.shape[0]), borderMode=cv2.BORDER_REPLICATE)

    def blur(self, mask, r):
        return cv2.GaussianBlur(mask, (0, 0), max(0.1, r * self.ss))

    # ----- tô -----
    def paint(self, mask, colour, alpha=1.0):
        if isinstance(colour, str):
            colour = rgb(colour)
        a = np.clip(mask * alpha, 0, 1)[..., None]
        src = np.dstack([np.broadcast_to(colour, mask.shape + (3,)) * a, a])
        self.px = src + self.px * (1 - a)

    def grad(self, mask, stops, alpha=1.0, axis="y", span=None):
        h, w = mask.shape
        n = h if axis == "y" else w
        if span is None:
            idx = np.nonzero(mask.max(1 if axis == "y" else 0) > 0.01)[0]
            if len(idx) == 0:
                return
            lo, hi = idx[0], idx[-1] + 1
        else:
            lo, hi = span[0] * self.ss, span[1] * self.ss
        t = np.clip((np.arange(n) - lo) / max(1, hi - lo), 0, 1)
        xs = [s[0] for s in stops]
        cols = np.stack([rgb(s[1]) for s in stops])
        line = np.stack([np.interp(t, xs, cols[:, c]) for c in range(3)], 1).astype(np.float32)
        img = line[:, None, :] if axis == "y" else line[None, :, :]
        self.paint(mask, np.broadcast_to(img, mask.shape + (3,)), alpha)

    def shadow(self, mask, dx=0, dy=8, soft=8, alpha=0.35, colour="#06113a"):
        self.paint(self.blur(self.shift(mask, dx, dy), soft), colour, alpha)

    def gloss(self, mask, depth=10, alpha=0.55, colour="#ffffff", soft=2):
        edge = np.clip(mask - self.shift(mask, 0, depth), 0, 1)
        self.paint(self.blur(edge, soft) * mask, colour, alpha)

    def shade_bottom(self, mask, depth=10, alpha=0.35, colour="#000000", soft=3):
        edge = np.clip(mask - self.shift(mask, 0, -depth), 0, 1)
        self.paint(self.blur(edge, soft) * mask, colour, alpha)

    def text(self, cx, cy, value, size, fill, stroke=0, stroke_colour="#000000", drop=0, anchor="mm", font=BOLD):
        s = self.ss
        face = ImageFont.truetype(font, int(size * s))

        def mask(extra, dy=0):
            return self._mask(lambda d, _: d.text((cx * s, (cy + dy) * s), value, font=face, fill=255, anchor=anchor,
                                                 stroke_width=int(extra * s), stroke_fill=255))
        if stroke:
            if drop:
                self.paint(mask(stroke, drop), stroke_colour)
            self.paint(mask(stroke), stroke_colour)
        self.paint(mask(0), fill)

    def image(self, source, cx, cy, width, height=None, alpha=1.0, clip=None):
        height = width * source.height / source.width if height is None else height
        s = self.ss
        small = source.convert("RGBa").resize((max(1, int(round(width * s))), max(1, int(round(height * s)))), Image.LANCZOS)
        a = np.asarray(small, np.float32) / 255
        stamp(self.px, a, int(round((cx - width / 2) * s)), int(round((cy - height / 2) * s)), alpha, clip)

    def out(self, scale=1.0):
        w, h = int(round(self.w * scale)), int(round(self.h * scale))
        return cv2.resize(self.px, (w, h), interpolation=cv2.INTER_AREA)


def stamp(canvas, premul, x, y, alpha=1.0, clip=None):
    H_, W_ = canvas.shape[:2]
    h, w = premul.shape[:2]
    x0, y0, x1, y1 = max(0, x), max(0, y), min(W_, x + w), min(H_, y + h)
    if x1 <= x0 or y1 <= y0:
        return
    src = premul[y0 - y:y1 - y, x0 - x:x1 - x] * alpha
    if clip is not None:
        src = src * clip[y0:y1, x0:x1][..., None]
    region = canvas[y0:y1, x0:x1]
    if canvas.shape[2] == 4:
        region[...] = src + region * (1 - src[..., 3:])
    else:
        region[...] = src[..., :3] + region * (1 - src[..., 3:])


def sparkle(L, x, y, r, colour="#ffffff", alpha=1.0):
    pts = []
    for k in range(8):
        a = math.pi / 4 * k - math.pi / 2
        d = r if k % 2 == 0 else r * 0.24
        pts.append((x + math.cos(a) * d, y + math.sin(a) * d))
    L.paint(L.blur(L.poly(pts), r * 0.14), colour, alpha * 0.8)
    L.paint(L.poly(pts), colour, alpha)


def foam(L, bubbles, outline="#4aa6dc"):
    union = np.zeros(L.px.shape[:2], np.float32)
    for x, y, r in bubbles:
        union = np.maximum(union, L.ellipse(x, y, r))
    L.shadow(union, 0, 5, 5, 0.25)
    L.paint(L.grow(union, 3.5), outline)
    for x, y, r in bubbles:
        m = L.ellipse(x, y, r)
        L.paint(L.grow(m, 1.2), "#a5d8f6")
        L.grad(m, ((0, "#ffffff"), (0.62, "#f4fbff"), (1, "#c3e6fb")))
        L.paint(L.ellipse(x - r * 0.32, y - r * 0.38, r * 0.22, r * 0.15), "#ffffff")


def car_face():
    """Ghép xe, tròng trắng và tròng đen đúng tọa độ tranh gốc 1080x1920 rồi cắt lấy khuôn mặt."""
    folder = os.path.join(ART, "Menu030")

    def load(name, size):
        return Image.open(os.path.join(folder, name + ".png")).convert("RGBA").resize(size, Image.LANCZOS)

    car, white, iris = load("menu_car", (628, 479)), load("menu_eye_white", (334, 152)), load("menu_eye_iris", (193, 118))
    canvas = Image.new("RGBA", (1080, 1920), (0, 0, 0, 0))
    canvas.alpha_composite(car, (227, 816))
    layer = Image.new("RGBA", (334, 152), (0, 0, 0, 0))
    layer.alpha_composite(iris, (93, 32))
    pixels = np.array(layer)
    pixels[..., 3] = pixels[..., 3].astype(int) * np.array(white)[..., 3] // 255
    canvas.alpha_composite(Image.fromarray(pixels), (437, 919))
    return canvas.crop((200, 780, 880, 1320)).crop((176, 18, 688, 530))


ROW, AV_X, AV = 130, 130, 198
FACE = None


# ====================================================================== THANH TRÊN
def avatar_a(L):
    x, y, h = AV_X, ROW, AV / 2
    outer = L.rect(x - h, y - h, x + h, y + h, 56)
    L.shadow(outer, 0, 10, 9, 0.35)
    L.paint(outer, "#0a5563")
    ring = L.grow(outer, -6)
    inner = L.grow(outer, -23)
    # Vành sọc như vòm trạm rửa: các nan xen kẽ xanh ngọc và kem quanh tâm.
    s = L.ss
    yy, xx = np.mgrid[0:L.px.shape[0], 0:L.px.shape[1]].astype(np.float32)
    ang = np.arctan2(yy / s - y, xx / s - x)
    stripes = (np.floor((ang + math.pi) / (math.pi / 7)) % 2).astype(np.float32)
    L.grad(ring, ((0, "#4fe0dc"), (1, "#12a8b4")))
    L.grad(ring * cv2.GaussianBlur(stripes, (0, 0), 0.8), ((0, "#fff9e6"), (1, "#ffdf9f")))
    L.gloss(ring, 9, 0.55)
    L.paint(L.grow(inner, 6), "#0a5563")
    L.grad(inner, ((0, "#d7f6ff"), (1, "#5fc4ee")))
    L.image(FACE, x - 2, y + 4, 168, clip=inner)
    L.shade_bottom(inner, 8, 0.18)
    foam(L, ((x - 82, y + 62, 24), (x - 52, y + 84, 19), (x - 94, y + 31, 15), (x - 24, y + 92, 12)))


# ====================================================================== ICON THANH TAB (khung 256)
INK = "#14245c"


def icon_base(L, mask, stops, outline=11):
    L.paint(L.grow(mask, outline), INK)
    L.grad(mask, stops)


def icon_map():
    L = Layer(256, 256, 3)
    panels = (((30, 62), (96, 38), (96, 196), (30, 220)), ((96, 38), (160, 64), (160, 222), (96, 196)),
              ((160, 64), (226, 40), (226, 198), (160, 222)))
    whole = np.zeros(L.px.shape[:2], np.float32)
    masks = [L.poly(p) for p in panels]
    for m in masks:
        whole = np.maximum(whole, m)
    whole = L.round_off(whole, 4)
    L.shadow(L.grow(whole, 11), 0, 9, 6, 0.35)
    L.paint(L.grow(whole, 11), INK)
    for m, stops in zip(masks, (((0, "#fff8e2"), (1, "#ffe2a8")), ((0, "#e9d3a4"), (1, "#d3ad6f")), ((0, "#fff8e2"), (1, "#ffe2a8")))):
        L.grad(m * whole, stops)
    green = L.ellipse(66, 178, 40, 30) * whole
    L.grad(green, ((0, "#8be36a"), (1, "#3fb84a")))
    L.grad(L.ellipse(200, 94, 40, 30) * whole, ((0, "#7fdcff"), (1, "#2ba6e8")))
    road = [(58, 192), (96, 168), (132, 188), (168, 166), (160, 128)]
    for a, b in zip(road, road[1:]):
        for k in range(3):
            t0, t1 = k / 3 + 0.04, k / 3 + 0.2
            L.paint(L.line([(a[0] + (b[0] - a[0]) * t0, a[1] + (b[1] - a[1]) * t0), (a[0] + (b[0] - a[0]) * t1, a[1] + (b[1] - a[1]) * t1)], 9), "#4b5686")
    # Ghim đỏ.
    pin = np.maximum(L.ellipse(150, 78, 42), L.poly(((113, 97), (187, 97), (150, 146))))
    pin = L.round_off(pin, 3)
    L.paint(L.grow(pin, 10), INK)
    L.grad(pin, ((0, "#ff7a8e"), (1, "#e2214c")))
    L.gloss(pin, 9, 0.6)
    L.paint(L.ellipse(150, 78, 18), INK, 0.35)
    L.paint(L.ellipse(150, 76, 16), "#ffffff")
    return L


def icon_wash():
    L = Layer(256, 256, 3)
    arch = np.clip(L.rect(26, 30, 230, 300, 100) * L.rect(0, 0, 256, 220), 0, 1)
    L.shadow(L.grow(arch, 11), 0, 9, 6, 0.35)
    L.paint(L.grow(arch, 11), INK)
    L.grad(arch, ((0, "#5ae6df"), (1, "#11a3b2")))
    s = L.ss
    yy, xx = np.mgrid[0:L.px.shape[0], 0:L.px.shape[1]].astype(np.float32)
    ang = np.arctan2(np.minimum(yy / s - 130, 0), xx / s - 128)
    stripe = ((np.floor((ang + math.pi) / (math.pi / 7)) % 2) * (yy / s < 130) + (np.floor(yy / s / 30) % 2) * (yy / s >= 130)).astype(np.float32)
    L.grad(arch * cv2.GaussianBlur(stripe, (0, 0), 0.8), ((0, "#fffaea"), (1, "#ffdc97")))
    L.gloss(arch, 10, 0.55)
    hole = np.clip(L.rect(58, 66, 198, 300, 68) * L.rect(0, 0, 256, 220), 0, 1)
    L.paint(L.grow(hole, 8) * L.rect(0, 0, 256, 220), INK)
    L.grad(hole, ((0, "#2b4aa8"), (1, "#5d86e0")))
    # Đầu xe hồng nhìn thẳng.
    cab = L.rect(84, 108, 172, 170, 30)
    body = L.rect(66, 150, 190, 208, 26)
    wheels = np.maximum(L.rect(76, 194, 102, 228, 9), L.rect(154, 194, 180, 228, 9))
    L.paint(L.grow(wheels, 5), INK)
    L.paint(wheels, "#35406b")
    car = L.round_off(np.maximum(cab, body), 3)
    L.paint(L.grow(car, 7), INK)
    L.grad(car, ((0, "#ff74b4"), (1, "#e32578")))
    L.gloss(car, 7, 0.55)
    glass = L.rect(94, 118, 162, 150, 17)
    L.paint(L.grow(glass, 4), INK)
    L.grad(glass, ((0, "#fff7e2"), (1, "#ffe9bb")))
    for ex in (113, 143):
        L.paint(L.ellipse(ex, 137, 9, 11), INK)
        L.paint(L.ellipse(ex - 3, 133, 3.2), "#ffffff")
    for hx in (88, 168):
        L.paint(L.ellipse(hx, 177, 13, 10), INK)
        L.grad(L.ellipse(hx, 177, 10, 7.5), ((0, "#ffffff"), (1, "#ffd76a")))
    L.paint(L.rect(109, 186, 147, 196, 5), INK)
    foam(L, ((44, 206, 21), (66, 220, 15), (212, 206, 21), (190, 220, 15)), INK)
    return L


def icon_gear():
    L = Layer(256, 256, 3)
    gear = L.ellipse(128, 130, 74)
    for k in range(8):
        a = math.pi / 4 * k - math.pi / 2
        c, s = math.cos(a), math.sin(a)
        tooth = [(128 + c * r - s * w, 130 + s * r + c * w) for r, w in ((60, -27), (104, -17), (104, 17), (60, 27))]
        gear = np.maximum(gear, L.poly(tooth))
    gear = L.round_off(gear, 5)
    L.shadow(L.grow(gear, 11), 0, 9, 6, 0.35)
    L.paint(L.grow(gear, 11), INK)
    L.grad(gear, ((0, "#ffe56e"), (0.55, "#ffbd24"), (1, "#ee8a00")))
    L.gloss(gear, 11, 0.7)
    L.shade_bottom(gear, 11, 0.35, "#a94f00")
    ring = L.ellipse(128, 130, 40)
    L.paint(L.grow(ring, 8), "#b76200")
    L.grad(ring, ((0, "#d9efff"), (1, "#7fc0f2")))
    hole = L.ellipse(128, 130, 19)
    L.paint(L.grow(hole, 6), INK)
    L.grad(hole, ((0, "#1c3a8c"), (1, "#3c62c4")))
    L.paint(L.ellipse(106, 108, 10, 7), "#ffffff", 0.9)
    return L


def straight(premul):
    a = premul[..., 3:]
    return np.dstack([np.where(a > 1e-4, premul[..., :3] / np.maximum(a, 1e-4), 0), a[..., 0]])


# ====================================================================== XUẤT
def save_premul(premul, name):
    out = (np.clip(straight(premul), 0, 1) * 255 + 0.5).astype(np.uint8)
    Image.fromarray(out, "RGBA").save(os.path.join(OUT, name + ".png"))


def avatar():
    side = 260
    L = Layer(side, side)
    avatar_a(L)
    save_premul(L.out(), "bar_avatar")


PAD = 32


def pill():
    """Ô xu và ô mạng cắt 9 mảnh theo chiều ngang: thân cao 114, chừa 32 px quanh cho bóng."""
    width, height = 194, 114 + PAD * 2
    L = Layer(width, height)
    body = L.rect(PAD, PAD, width - PAD, PAD + 114, 57)
    L.shadow(body, 0, 10, 9, 0.32)
    L.paint(body, "#0a5563")
    ring = L.grow(body, -6)
    L.grad(ring, ((0, "#58e3de"), (1, "#10a0ae")))
    L.gloss(ring, 7, 0.6)
    face = L.grow(body, -17)
    L.paint(L.grow(face, 3), "#0c7380")
    L.grad(face, ((0, "#fffef8"), (0.6, "#fff3d6"), (1, "#ffe3ab")))
    L.shade_bottom(face, 8, 0.14, "#a35b10")
    save_premul(L.out(), "bar_pill")
    L = Layer(64, 64)
    sparkle(L, 32, 32, 24)
    save_premul(L.out(), "bar_sparkle")


# Thanh tab: trong khung vẽ, mép trên thanh ở hàng BAR, màu chuyển hết ở BAR + DEPTH (đáy màn mẫu).
BAR, DEPTH, TALL, HALF = 150, 330, 570, 205
SHADOW_TOP = 30


def tab_layer(width, rise=None):
    """rise = None: chỉ thanh; có số: thanh liền với hộp tab đang chọn nhô lên theo mức đó."""
    L = Layer(width, TALL, 2)
    box_x = width / 2
    shape = L.rect(-60, BAR, width + 60, TALL + 80)
    if rise is not None:
        top = BAR - 104 * rise
        shape = np.maximum(shape, L.rect(box_x - HALF, top, box_x + HALF, TALL + 80, 66))
        # Bo chỗ hộp nối vào thanh để viền chạy liền một đường.
        k = L._kernel(30)
        shape = np.maximum(shape, cv2.erode(cv2.dilate(shape, k), k, borderType=cv2.BORDER_REPLICATE))
    L.shadow(shape, 0, -9, 13, 0.34)
    L.paint(shape, "#0b2766")
    rim = L.grow(shape, -6)
    L.grad(rim, ((0, "#fffaf0"), (1, "#ffe0ae")), span=(BAR - 104, BAR + 40))
    lip = L.grow(shape, -21)
    L.paint(lip, "#b97c4c")
    inner = L.grow(shape, -26)
    L.grad(inner, ((0, "#2178f6"), (0.45, "#1560e4"), (1, "#0c3fae")), span=(BAR, BAR + DEPTH))
    if rise is None:
        return L
    chosen = inner * L.blur(L.rect(box_x - HALF + 24, top, box_x + HALF - 24, TALL + 80, 44), 1)
    # Mảng sáng trong hộp tan dần xuống dưới để hộp liền với thanh, không có đáy.
    fade = np.clip((BAR + DEPTH - 120 - np.arange(L.px.shape[0]) / L.ss) / 150, 0, 1).astype(np.float32)[:, None]
    L.grad(chosen * fade, ((0, "#71d3ff"), (0.35, "#3aa4ff"), (1, "#1b6ced")), span=(top + 26, BAR + DEPTH - 60))
    L.gloss(chosen, 12, 0.55 * min(1, rise), soft=3)
    return L


def difference(merged, base):
    """Lớp phủ sao cho đặt lên trên thanh thì ra đúng hình thanh liền vòm: chỗ giống thanh thì trong suốt."""
    ma, ba = merged[..., 3], base[..., 3]
    same = np.abs(merged - base).max(2) < 1.5 / 255
    free = np.clip(1 - (1 - ma) / np.maximum(1 - ba, 1e-3), 0, 1)
    alpha = np.where(ba > 0.985, 1.0, free)
    alpha = np.where(same, 0.0, alpha)
    colour = np.clip(merged[..., :3] - base[..., :3] * (1 - alpha)[..., None], 0, alpha[..., None])
    return np.dstack([colour, alpha]).astype(np.float32)


RISES = (0.45, 0.6, 0.72, 0.84, 0.92, 1.0, 1.12)


def tabs():
    width = 640
    base = tab_layer(width).out()
    layers = [difference(tab_layer(width, rise).out(), base) for rise in RISES]
    used = np.zeros(base.shape[:2], bool)
    for layer in layers:
        used |= layer[..., 3] > 0.004
    rows, cols = np.nonzero(used)
    half = int(max(width / 2 - cols.min(), cols.max() + 1 - width / 2)) + 2
    half = min(half, width // 2)
    top = max(0, rows.min() - 2)
    left, right = width // 2 - half, width // 2 + half
    for i, layer in enumerate(layers):
        save_premul(layer[top:TALL, left:right], "bar_tab_box%d" % i)
    # Thanh: phần trang trí đầy đủ rồi vài hàng màu đặc để kéo giãn xuống đáy.
    save_premul(tab_layer(64).out()[BAR - SHADOW_TOP:BAR + DEPTH + 8, 24:40], "bar_tab_back")
    L = Layer(12, 64)
    L.paint(L.rect(2, 0, 8, 80, 3), "#0a3794")
    L.paint(L.rect(8, 0, 12, 80, 2), "#4d9bff", 0.8)
    save_premul(L.out(), "bar_tab_divider")
    print("hop: co", (right - left, TALL - top), "- mep tren cach mep tren thanh", BAR - top, "px")
    print("thanh: co", (16, SHADOW_TOP + DEPTH + 8), "- vien cat tren", SHADOW_TOP + DEPTH)


def tab_icons():
    for name, draw in (("map", icon_map), ("wash", icon_wash), ("gear", icon_gear)):
        L = draw()
        # Bóng mềm dưới chân biểu tượng nằm luôn trong hình.
        shadow = Layer(256, 256, L.ss)
        shadow.paint(shadow.blur(shadow.ellipse(128, 232, 84, 13), 5), "#041237", 0.30)
        L.px = L.px + shadow.px * (1 - L.px[..., 3:])
        save_premul(L.out(), "bar_icon_" + name)


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    FACE = car_face()
    avatar()
    pill()
    tabs()
    tab_icons()
    print("xong:", OUT)
