"""Sinh mặt nạ bùn và ảnh xem thử: python tools/make-mud-art.py.

RGB tuyến tính: R = độ dày mảng, G = hạt mịn, B = độ ẩm trong lõi.
Nhập PNG trong Unity với sRGB tắt và Wrap Mode = Repeat.
"""

from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw


ROOT = Path(__file__).resolve().parents[1]
TEXTURE = ROOT / "Assets/_Project/Art/VFX/Mud/mud_splat.png"
PREVIEW = ROOT / "Logs/022-mud/preview.png"
SIZE = 512
BOUNDS = (0.95, -0.33, 0.35, 0.39)
DIRECTIONS = ((0, 1, 0), (0, 0, 1), (0.32, 0.848, 0.423))
PALETTE = (
    ("PINK", (255, 77, 145)), ("BLUE", (41, 150, 255)),
    ("YELLOW", (255, 204, 26)), ("GREEN", (64, 204, 99)),
    ("ORANGE", (255, 110, 26)), ("PURPLE", (166, 82, 237)),
)


def mix(a, b, t):
    return a + (b - a) * t


def smooth(low, high, value):
    t = np.clip((value - low) / (high - low), 0.0, 1.0)
    return t * t * (3.0 - 2.0 * t)


def sample(texture, u, v):
    """Bilinear kiểu Unity, lấy lại từ mép đối diện trong chế độ Repeat."""
    height, width = texture.shape[:2]
    x = (u % 1.0) * width - 0.5
    y = (v % 1.0) * height - 0.5
    ix = np.floor(x).astype(int)
    iy = np.floor(y).astype(int)
    tx, ty = (x - ix)[..., None], (y - iy)[..., None]
    bottom = mix(texture[iy % height, ix % width], texture[iy % height, (ix + 1) % width], tx)
    top = mix(texture[(iy + 1) % height, ix % width], texture[(iy + 1) % height, (ix + 1) % width], tx)
    return mix(bottom, top, ty)


def make_texture():
    rng = np.random.default_rng(2201)
    coords = (np.arange(SIZE) + 0.5) / SIZE
    u, v = np.meshgrid(coords, coords)
    thickness = np.zeros((SIZE, SIZE))

    def add_blob(cx, cy, rx, ry, peak):
        # Khoảng cách trên mặt phẳng tuần hoàn, kể cả cụm nằm vắt qua mép ảnh.
        dx = (u - cx + 0.5) % 1.0 - 0.5
        dy = (v - cy + 0.5) % 1.0 - 0.5
        angle = rng.uniform(0, 2 * np.pi)
        c, s = np.cos(angle), np.sin(angle)
        x, y = (dx * c + dy * s) / rx, (dy * c - dx * s) / ry
        theta = np.arctan2(y, x)
        roughness = 1 + 0.16 * np.cos(3 * theta + angle) + 0.10 * np.sin(7 * theta - angle)
        distance = np.hypot(x, y) / roughness
        profile = peak * (1 - smooth(0.12, 1.22, distance))
        np.maximum(thickness, profile, out=thickness)

    for row in range(3):
        for col in range(3):
            cx, cy = (np.array([col, row]) + rng.uniform(0.25, 0.75, 2)) / 3
            radius = rng.uniform(0.119, 0.172)
            add_blob(cx, cy, radius * 1.33, radius * 0.86, 1.0)
            for _ in range(5):
                angle = rng.uniform(0, 2 * np.pi)
                spread = radius * rng.uniform(0.75, 1.58)
                drop = rng.uniform(0.009, 0.038)
                add_blob(cx + spread * np.cos(angle), cy + spread * np.sin(angle),
                         drop * 1.22, drop, rng.uniform(0.74, 0.96))

    def noise(cells):
        return sample(rng.random((cells, cells, 1)), u, v)[..., 0]

    flecks = 0.58 * noise(88) + 0.28 * noise(172) + 0.14 * noise(271)
    moisture = 0.73 * noise(13) + 0.27 * noise(42)
    texture = np.stack((thickness, flecks, moisture), axis=-1)
    return np.rint(texture * 255).astype(np.uint8)


def srgb_to_linear(rgb):
    rgb = np.asarray(rgb) / 255
    return np.where(rgb <= 0.04045, rgb / 12.92, ((rgb + 0.055) / 1.055) ** 2.4)


def linear_to_byte(rgb):
    rgb = np.clip(rgb, 0, 1)
    srgb = np.where(rgb <= 0.0031308, rgb * 12.92, 1.055 * rgb ** (1 / 2.4) - 0.055)
    return np.rint(srgb * 255).astype(np.uint8)


def mud_overlay(texture, position, normal, seed, amount):
    """Cùng công thức với CarMudOverlay.shader; normal ở car/world trùng nhau trong mô hình này."""
    half_length, bottom, top, half_width = BOUNDS
    along = position[..., 0] / half_length
    height = np.clip((position[..., 1] - bottom) / (top - bottom), 0, 1)
    across = position[..., 2] / half_width
    sx, sy = seed
    weights = np.abs(normal) ** 4
    weights /= weights.sum(axis=-1, keepdims=True)
    ends = sample(texture, across * 0.61 + sx + 0.41, height * 0.68 + sy + 0.07)
    roof = sample(texture, along * 0.54 + sx, across * 0.48 + sy)
    sides = sample(texture, along * 0.88 + sx + 0.12, height * 0.69 + sy + 0.47)
    mud = ends * weights[..., :1] + roof * weights[..., 1:2] + sides * weights[..., 2:]
    thickness, grain, wetness = np.moveaxis(mud, -1, 0)
    thickness += (grain - 0.5) * 0.07
    top = smooth(0.28, 0.86, normal[..., 1])
    lower = 1 - smooth(0.13, 0.65, height)
    upper_side = smooth(0.60, 0.94, height)
    threshold = mix(0.40 - lower * 0.17 + upper_side * 0.18, 0.53, top)
    depth = thickness - mix(threshold, 1.06, 1 - amount)
    dy, dx = np.gradient(thickness)
    feather = np.clip((abs(dx) + abs(dy)) * 0.65, 0.013, 0.035)
    alpha = smooth(0, feather, depth) * 0.98

    wet = smooth(0.05, 0.25, depth) * mix(0.25, 0.83, wetness)
    brown = mix(srgb_to_linear((106, 69, 34)), srgb_to_linear((58, 36, 18)), wet[..., None])
    color = mix(srgb_to_linear((154, 114, 72)), brown, smooth(0.005, 0.055, depth)[..., None])
    shade = (0.78 + np.clip(normal[..., 1], 0, 1) * 0.22) * mix(0.86, 1.04, grain)
    return color * shade[..., None], alpha


def car_surface(width, height, direction):
    """Chiếu trực giao thân xe từ hai khối hộp, thêm bánh tròn để đọc dáng."""
    forward = np.asarray(direction, dtype=float)
    forward /= np.linalg.norm(forward)
    right = np.cross((0, 1, 0), forward) if forward[1] < 0.99 else np.array([1.0, 0.0, 0.0])
    right /= np.linalg.norm(right)
    up = np.cross(forward, right)
    x, y = np.meshgrid(np.arange(width) + 0.5 - width / 2, height / 2 - np.arange(height) - 0.5)
    view_span = 3.55 if abs(forward[0]) > 0.01 else 2.2
    points = (x[..., None] * right + y[..., None] * up) * (view_span / width)
    depth = np.full((height, width), -np.inf)
    surface = np.zeros((height, width), dtype=np.uint8)
    normal = np.broadcast_to((0.0, 1.0, 0.0), points.shape).copy()

    def draw_box(low, high, part):
        near, far = np.full(surface.shape, -np.inf), np.full(surface.shape, np.inf)
        axis_at_exit = np.zeros(surface.shape, dtype=int)
        hit = np.ones(surface.shape, dtype=bool)
        for axis in range(3):
            p, d = points[..., axis], forward[axis]
            if abs(d) < 1e-8:
                hit &= (p >= low[axis]) & (p <= high[axis])
                continue
            a, b = (low[axis] - p) / d, (high[axis] - p) / d
            exit_depth = np.maximum(a, b)
            axis_at_exit[exit_depth < far] = axis
            near = np.maximum(near, np.minimum(a, b))
            far = np.minimum(far, exit_depth)
        hit &= (near <= far) & (far > depth)
        axes = axis_at_exit[hit]
        depth[hit], surface[hit] = far[hit], part
        normal[hit] = np.eye(3)[axes] * np.sign(forward[axes, None])

    def draw_wheel(cx, cz):
        center = np.array([cx, -0.18, cz])
        radii = np.array([0.165, 0.15, 0.085])
        p, d = (points - center) / radii, forward / radii
        a, b = np.dot(d, d), p @ d
        discriminant = b * b - a * ((p * p).sum(axis=-1) - 1)
        far = (-b + np.sqrt(np.maximum(discriminant, 0))) / a
        hit = (discriminant >= 0) & (far > depth)
        depth[hit], surface[hit] = far[hit], 3
        n = (points[hit] + far[hit, None] * forward - center) / radii ** 2
        normal[hit] = n / np.linalg.norm(n, axis=-1, keepdims=True)

    draw_box((-0.95, -0.22, -0.36), (0.95, 0.13, 0.36), 1)
    draw_box((-0.57, 0.13, -0.27), (0.28, 0.35, 0.27), 2)
    for cx in (-0.62, 0.62):
        for cz in (-0.305, 0.305):
            draw_wheel(cx, cz)
    position = points + np.where(surface != 0, depth, 0)[..., None] * forward
    return position, normal, surface


def render(texture, view, rgb, seed, amount):
    position, normal, surface = view
    body = (surface == 1) | (surface == 2)
    shade = 0.70 + 0.30 * np.clip(normal[..., 1], 0, 1)
    base = srgb_to_linear(rgb) * shade[..., None]
    glass = (surface == 2) & (normal[..., 1] < 0.5)
    base[glass] = srgb_to_linear((56, 69, 82))
    base[surface == 3] = srgb_to_linear((35, 35, 44))
    base[surface == 0] = srgb_to_linear((242, 238, 231))
    color, alpha = mud_overlay(texture, position, normal, seed, amount)
    return Image.fromarray(linear_to_byte(mix(base, color, (alpha * body)[..., None]))), alpha[body]


def make_preview(texture):
    width, height, label_width = 244, 133, 80
    wash_width, wash_height = 145, 83
    chart = Image.new("RGB", (label_width + width * 3, 64 + height * len(PALETTE) + wash_height + 29), "#f2eee7")
    draw = ImageDraw.Draw(chart)
    ink = "#352a22"
    draw.text((15, 13), "SQUEAKY LANE / CAR MUD OVERLAY", fill=ink)
    draw.text((15, 31), "Procedural preview / 6 paint colors / 6 mud seeds", fill=ink)
    views = [car_surface(width, height, direction) for direction in DIRECTIONS]
    for col, label in enumerate(("TOP", "SIDE", "58 DEG CAMERA")):
        draw.text((label_width + width * col + width // 2, 56), label, anchor="mm", fill=ink)

    for row, (name, color) in enumerate(PALETTE):
        y = 64 + row * height
        seed = ((row * 0.618034 + 0.13) % 1, (row * 0.414214 + 0.29) % 1)
        draw.line((15, y, chart.width - 15, y), fill="#d6cfc4")
        draw.text((15, y + 32), name, fill=ink)
        for col, view in enumerate(views):
            tile, alpha = render(texture, view, color, seed, 1)
            chart.paste(tile, (label_width + width * col, y + 1))
            if col == 0:
                coverage = (alpha >= 0.5).mean()
                draw.text((15, y + 51), f"top {coverage:.0%}", fill=ink)

    y = 64 + height * len(PALETTE)
    draw.line((15, y, chart.width - 15, y), fill="#d6cfc4")
    draw.text((15, y + 30), "WASH", fill=ink)
    wash_view = car_surface(wash_width, wash_height, DIRECTIONS[2])
    for col, amount in enumerate((1, 0.75, 0.5, 0.25, 0)):
        x = label_width + wash_width * col
        tile, _ = render(texture, wash_view, PALETTE[0][1], (0.13, 0.29), amount)
        chart.paste(tile, (x, y + 1))
        draw.text((x + wash_width // 2, y + wash_height + 12), f"{amount:.0%}", anchor="mm", fill=ink)
    return chart


def main():
    pixels = make_texture()
    TEXTURE.parent.mkdir(parents=True, exist_ok=True)
    # PNG ghi hàng trên trước; shader dùng UV gốc dưới.
    Image.fromarray(pixels[::-1]).save(TEXTURE)
    PREVIEW.parent.mkdir(parents=True, exist_ok=True)
    make_preview(pixels.astype(float) / 255).save(PREVIEW)


if __name__ == "__main__":
    main()
