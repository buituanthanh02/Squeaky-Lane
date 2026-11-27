#!/usr/bin/env python3
"""Vẽ pháo giấy màn thắng. Chạy: python tools/make-confetti-art.py"""

import math
import random
from pathlib import Path

from PIL import Image, ImageChops, ImageColor, ImageDraw, ImageOps


ROOT = Path(__file__).resolve().parents[1]
OUTPUT = ROOT / "Assets/_Project/Art/UI/Confetti"
PREVIEW = ROOT / "Logs/022-confetti/preview.png"
SCALE = 4
LANCZOS = Image.Resampling.LANCZOS
INDIGO = "#26214E"
TEAL = "#35C6C0"
PINK = "#F2578A"
CREAM = "#FFF3D7"
BRIGHT = "#FFFFFF"
SHADE = "#CCCCCC"


def canvas(width, height):
    return Image.new("RGBA", (width * SCALE, height * SCALE))


def pixel(point):
    return tuple(round(value * SCALE) for value in point)


def polygon(draw, points, color):
    draw.polygon([pixel(point) for point in points], fill=color)


def stroke(draw, points, color, width):
    draw.line([pixel(point) for point in points], fill=color,
              width=round(width * SCALE), joint="curve")


def bezier(start, control_a, control_b, end):
    points = []
    for step in range(25):
        t = step / 24
        u = 1 - t
        points.append(tuple(u**3 * a + 3 * u**2 * t * b + 3 * u * t**2 * c + t**3 * d
                            for a, b, c, d in zip(start, control_a, control_b, end)))
    return points


def rectangle():
    art = canvas(48, 72)
    draw = ImageDraw.Draw(art)
    top = bezier((8, 9), (19, 13), (29, 10), (37, 7))
    right = bezier((37, 7), (31, 25), (35, 48), (41, 57))
    bottom = bezier((41, 57), (32, 63), (22, 66), (12, 65))
    left = bezier((12, 65), (6, 48), (6, 30), (8, 9))
    polygon(draw, top + right + bottom + left, BRIGHT)
    fold = bezier((28, 10), (22, 30), (25, 52), (32, 62))
    polygon(draw, top[18:] + right + bottom[:9] + fold[::-1], SHADE)
    return art


def strip():
    art = canvas(40, 128)
    draw = ImageDraw.Draw(art)
    vertices = []
    for step in range(121):
        t = step / 120
        angle = math.tau * t + 0.45
        center_x = 20 + 4 * math.sin(math.tau * t - 0.7)
        y = 10 + 108 * t
        half_width = 2 + 8 * abs(math.cos(angle))
        slant = 3.5 * math.sin(angle)
        left = (center_x - half_width, y - slant)
        right = (center_x + half_width, y + slant)
        vertices.append((left, right))

    # Đổi độ sáng theo mặt đang quay về phía người xem.
    for index, ((left, right), (next_left, next_right)) in enumerate(zip(vertices, vertices[1:])):
        facing = math.cos(math.tau * (index + 0.5) / 120 + 0.45)
        tone = round(228 + (27 if facing > 0 else 24) * facing)
        polygon(draw, [left, right, next_right, next_left], (tone, tone, tone))
    return art


def curl():
    art = canvas(64, 144)
    draw = ImageDraw.Draw(art)
    samples = []
    for step in range(151):
        t = step / 150
        angle = math.tau * 2.45 * t - 0.7
        depth = math.cos(angle)
        x = 32 + (20 - 4 * t) * math.sin(angle)
        y = 18 + 108 * t + 8 * depth
        half_width = (5.6 - 1.9 * t) * (0.76 + 0.24 * abs(depth))
        samples.append(((x, y - half_width), (x, y + half_width), depth))

    # Vẽ nửa vòng xa trước, để mặt gần che đúng ở chỗ giấy chồng nhau.
    sections = sorted(zip(samples, samples[1:]), key=lambda pair: pair[0][2] + pair[1][2])
    for (top, bottom, depth), (next_top, next_bottom, next_depth) in sections:
        tone = round(229 + 25 * (depth + next_depth) / 2)
        polygon(draw, [top, bottom, next_bottom, next_top], (tone, tone, tone))
    return art


def circle():
    art = canvas(48, 48)
    draw = ImageDraw.Draw(art)
    box = (*pixel((7, 7)), *pixel((41, 41)))
    draw.ellipse(box, fill=BRIGHT)
    edge = [(24 + 17 * math.cos(math.radians(angle)), 24 + 17 * math.sin(math.radians(angle)))
            for angle in range(25, 96)]
    fold = bezier(edge[-1], (28, 35), (36, 36), edge[0])
    polygon(draw, edge + fold, SHADE)
    return art


def triangle():
    art = canvas(56, 56)
    draw = ImageDraw.Draw(art)
    top, right, left = (23, 8), (48, 43), (8, 47)
    polygon(draw, [top, right, left], BRIGHT)
    polygon(draw, [top, right, (31, 45)], SHADE)
    return art


def star():
    art = canvas(64, 64)
    draw = ImageDraw.Draw(art)
    center = (32, 33)
    tips = []
    for index in range(10):
        angle = math.pi * (index / 5 - 0.5)
        radius = 25 if index % 2 == 0 else 11.5
        tips.append((center[0] + radius * math.cos(angle), center[1] + radius * math.sin(angle)))
    polygon(draw, tips, BRIGHT)
    for index in (0, 2, 4, 6, 8):
        polygon(draw, [center, tips[index], tips[index + 1]], SHADE)
    return art


def popper():
    art = canvas(256, 256)
    draw = ImageDraw.Draw(art)
    angle = math.radians(-48)
    cos_angle, sin_angle = math.cos(angle), math.sin(angle)

    def project(points):
        return [(126 + x * cos_angle - y * sin_angle, 130 + x * sin_angle + y * cos_angle)
                for x, y in points]

    def rim(x_radius, y_radius):
        return project([(63 + x_radius * math.cos(math.tau * i / 96),
                         y_radius * math.sin(math.tau * i / 96)) for i in range(96)])

    body = project(
        bezier((-101, -9), (-61, -20), (12, -38), (63, -49))
        + [(63, 49)]
        + bezier((63, 49), (12, 38), (-61, 20), (-101, 9))
        + bezier((-101, 9), (-113, 7), (-113, -7), (-101, -9))
    )
    polygon(draw, body, TEAL)
    mask = art.getchannel("A")

    wrapper = canvas(256, 256)
    wrapper_draw = ImageDraw.Draw(wrapper)
    for x in (-88, -39, 10, 59):
        polygon(wrapper_draw, project([(x + 18, -57), (x + 40, -57),
                                       (x - 1, 57), (x - 23, 57)]), PINK)
    polygon(wrapper_draw, project([(-112, -8), (70, -43), (70, -24), (-108, -3)]),
            (255, 255, 255, 90))
    polygon(wrapper_draw, project([(-110, 3), (70, 27), (70, 53), (-110, 15)]),
            (38, 33, 78, 60))
    wrapper.putalpha(ImageChops.multiply(wrapper.getchannel("A"), mask))
    art.alpha_composite(wrapper)
    stroke(draw, body + body[:1], INDIGO, 5.5)

    # Miệng elip có gờ sáng và lòng tối để đọc rõ hướng bắn.
    polygon(draw, rim(21, 52), INDIGO)
    polygon(draw, rim(16, 46), CREAM)
    polygon(draw, rim(11, 40), INDIGO)
    polygon(draw, project(bezier((62, -35), (53, -24), (52, 24), (62, 35))
                          + bezier((62, 35), (57, 14), (57, -14), (62, -35))), "#75538D")
    return art


def finish(art):
    image = art.resize((art.width // SCALE, art.height // SCALE), LANCZOS)
    # Unity lọc ảnh ở kích thước nhỏ. Giữ 4 px alpha bằng 0 cả sau lấy mẫu.
    pad = 4
    image.paste((0, 0, 0, 0), (0, 0, image.width, pad))
    image.paste((0, 0, 0, 0), (0, image.height - pad, image.width, image.height))
    image.paste((0, 0, 0, 0), (0, pad, pad, image.height - pad))
    image.paste((0, 0, 0, 0), (image.width - pad, pad, image.width, image.height - pad))
    return image


def preview(papers, tube):
    art = Image.new("RGBA", (720, 560), "#0B0A14")
    rng = random.Random(22)
    colors = [PINK, TEAL, "#FFDA64", "#B695FF", "#74D6FF", "#FF9C5C"]
    positions = [
        (135, 408), (163, 363), (105, 328), (192, 302), (237, 331), (129, 268),
        (198, 237), (98, 198), (156, 154), (224, 171), (289, 127), (247, 80),
        (325, 65), (319, 190), (368, 134), (85, 111), (183, 91), (276, 222),
    ]
    for side in range(2):
        for index, (x, y) in enumerate(positions):
            if side:
                x, y = art.width - x + rng.randint(-12, 12), y + rng.randint(-20, 20)
            paper = papers[(index + side * 3) % len(papers)]
            tint = colors[(index + index // len(papers) + side) % len(colors)]
            color = Image.new("RGB", paper.size, ImageColor.getrgb(tint))
            tinted = ImageChops.multiply(paper.convert("RGB"), color).convert("RGBA")
            tinted.putalpha(paper.getchannel("A"))
            tinted = tinted.crop(tinted.getbbox())
            height = rng.randint(30, 50)
            width = max(1, round(tinted.width * height / tinted.height))
            sample = tinted.resize((width, height), LANCZOS)
            sample = sample.rotate(rng.randint(-50, 50), Image.Resampling.BICUBIC, expand=True)
            art.alpha_composite(sample, (x - sample.width // 2, y - sample.height // 2))

    tube = tube.resize((146, 146), LANCZOS)
    art.alpha_composite(tube, (26, 408))
    art.alpha_composite(ImageOps.mirror(tube), (art.width - 26 - tube.width, 408))
    return art


def main():
    drawings = {
        "conf_rect": rectangle,
        "conf_strip": strip,
        "conf_curl": curl,
        "conf_circle": circle,
        "conf_triangle": triangle,
        "conf_star": star,
        "popper": popper,
    }
    images = {name: finish(draw()) for name, draw in drawings.items()}
    OUTPUT.mkdir(parents=True, exist_ok=True)
    for name, image in images.items():
        image.save(OUTPUT / f"{name}.png", optimize=True)

    PREVIEW.parent.mkdir(parents=True, exist_ok=True)
    papers = [image for name, image in images.items() if name.startswith("conf_")]
    preview(papers, images["popper"]).save(PREVIEW, optimize=True)


if __name__ == "__main__":
    main()
