"""Vẽ bộ sprite thưởng và ảnh xem thử. Chạy: python tools/make-reward-art.py"""

import math
from io import BytesIO
from pathlib import Path

from PIL import Image, ImageColor, ImageDraw, ImageFilter, ImageFont


ROOT = Path(__file__).resolve().parents[1]
UI = ROOT / "Assets/_Project/Art/UI"
OUTPUT = UI / "Reward"
PREVIEW = ROOT / "Logs/023-reward/preview.png"
FONT = UI / "Fonts/Baloo2-ExtraBold.ttf"
SCALE = 3
LANCZOS = Image.Resampling.LANCZOS
BROWN = "#713510"
CREAM = "#FFF8D7"


def canvas(width, height, mode="RGBA"):
    return Image.new(mode, (width * SCALE, height * SCALE))


def pixels(values):
    return tuple(round(value * SCALE) for value in values)


def ellipse(draw, box, color, outline=None, width=1):
    draw.ellipse(pixels(box), fill=color, outline=outline, width=width * SCALE)


def arc(draw, box, start, end, color, width):
    draw.arc(pixels(box), start, end, fill=color, width=width * SCALE)


def gradient(image, mask, top, bottom, colors):
    start, end = pixels((top, bottom))
    stops = [(position, ImageColor.getrgb(color)) for position, color in colors]
    rows = []
    for y in range(image.height):
        progress = min(1, max(0, (y - start) / (end - start)))
        for (left, first), (right, last) in zip(stops, stops[1:]):
            if progress <= right:
                weight = (progress - left) / (right - left)
                rows.append(tuple(round(a + (b - a) * weight) for a, b in zip(first, last)))
                break
    strip = Image.new("RGB", (1, image.height))
    strip.putdata(rows)
    layer = strip.resize(image.size, Image.Resampling.NEAREST).convert("RGBA")
    layer.putalpha(mask)
    image.alpha_composite(layer)


def drop_points(x, y):
    # Đường cong Bézier đối xứng, đầu giọt thuôn và đáy tròn.
    segments = (
        ((0, -32), (9, -19), (26, -2), (26, 10)),
        ((26, 10), (26, 42), (-26, 42), (-26, 10)),
        ((-26, 10), (-26, -2), (-9, -19), (0, -32)),
    )
    points = []
    for segment in segments:
        for step in range(24):
            t = step / 24
            u = 1 - t
            weights = (u ** 3, 3 * u * u * t, 3 * u * t * t, t ** 3)
            dx = sum(point[0] * weight for point, weight in zip(segment, weights))
            dy = sum(point[1] * weight for point, weight in zip(segment, weights))
            points.append(pixels((x + dx, y + dy)))
    return points


def coin_face():
    image = canvas(192, 192)
    draw = ImageDraw.Draw(image)
    ellipse(draw, (7, 7, 185, 185), "#FFAC24", BROWN, 6)
    mask = canvas(192, 192, "L")
    ellipse(ImageDraw.Draw(mask), (13, 13, 179, 179), 255)
    gradient(image, mask, 13, 179, ((0, "#FFF3A1"), (.42, "#FFD447"), (1, "#E78913")))
    ellipse(draw, (28, 28, 164, 164), "#E8891F", "#AD5815", 3)
    mask = canvas(192, 192, "L")
    ellipse(ImageDraw.Draw(mask), (33, 34, 159, 158), 255)
    gradient(image, mask, 34, 158, ((0, "#FFE487"), (.48, "#FFC751"), (1, "#FFAA23")))
    arc(draw, (17, 17, 175, 175), 206, 304, "#FFFBD0", 5)
    arc(draw, (18, 18, 174, 174), 30, 140, "#B95A12", 4)
    arc(draw, (34, 34, 158, 158), 37, 140, "#FFE47D", 3)
    draw.polygon(drop_points(96, 97), fill="#A44A14")
    draw.polygon(drop_points(96, 92), fill="#D97918")
    mask = canvas(192, 192, "L")
    ImageDraw.Draw(mask).polygon(drop_points(96, 89), fill=255)
    gradient(image, mask, 57, 124, ((0, "#FFF6AC"), (.5, "#FFDA58"), (1, "#F39A23")))
    ellipse(draw, (81, 88, 89, 103), "#FFF7B9")
    return image


def tile_coin(face, diameter, squash, turn):
    # Ép mặt tròn theo chiều dọc, vẽ cạnh dày ở dưới rồi mới xoay đồng xu.
    height = diameter * squash
    depth = max(7, diameter * .065)
    margin = 5
    tile = canvas(diameter + 2 * margin, math.ceil(height + depth) + 2 * margin)
    draw = ImageDraw.Draw(tile)
    ellipse(draw, (margin + 1, margin + depth, margin + diameter - 1,
                   margin + height + depth), "#C56813", BROWN, 3)
    arc(draw, (margin + 4, margin + depth, margin + diameter - 4,
               margin + height + depth - 3), 32, 146, "#F3A62E", 3)
    for fraction in (.22, .35, .5, .65, .78):
        bend = math.sqrt(1 - (2 * fraction - 1) ** 2)
        x = margin + fraction * diameter
        y = margin + height * (.5 + .5 * bend)
        draw.line(pixels((x, y, x, y + depth - 2)), fill="#A54D13", width=2 * SCALE)
    face = face.crop(pixels((7, 7, 186, 186))).resize(pixels((diameter, height)), LANCZOS)
    tile.alpha_composite(face, pixels((margin, margin)))
    return tile.rotate(turn, resample=Image.Resampling.BICUBIC, expand=True)


def shadow(image, box, blur, color):
    layer = Image.new("RGBA", image.size)
    ellipse(ImageDraw.Draw(layer), box, color)
    image.alpha_composite(layer.filter(ImageFilter.GaussianBlur(blur * SCALE)))


def coin_pile(face):
    image = canvas(560, 440)
    shadow(image, (68, 348, 492, 404), 10, (8, 23, 66, 168))
    draw = ImageDraw.Draw(image)
    ellipse(draw, (56, 261, 504, 394), "#102653", "#0C1940", 5)
    ellipse(draw, (60, 255, 500, 379), "#233D7C")
    ellipse(draw, (56, 240, 504, 367), "#294681", "#102653", 5)
    mask = canvas(560, 440, "L")
    ellipse(ImageDraw.Draw(mask), (62, 245, 498, 359), 255)
    gradient(image, mask, 245, 359, ((0, "#355FA2"), (.57, "#244783"), (1, "#192E63")))
    arc(draw, (62, 246, 498, 358), 24, 157, "#619DD0", 3)
    shadow(image, (105, 276, 467, 337), 7, (8, 16, 52, 177))

    # Bảy đồng xu, vẽ từ xa tới gần để mặt và cạnh từng đồng vẫn đọc được.
    layout = (
        (189, 177, 139, .89, 17), (350, 193, 126, .62, -25),
        (238, 279, 167, .44, -4), (239, 255, 164, .44, 3),
        (236, 230, 163, .50, -5), (367, 285, 139, .45, 9),
        (379, 247, 148, .71, -27),
    )
    for x, y, diameter, squash, turn in layout:
        coin = tile_coin(face, diameter, squash, turn)
        image.alpha_composite(coin, (x * SCALE - coin.width // 2, y * SCALE - coin.height // 2))
    return image


def sparkle(draw, x, y, radius):
    points = ((0, -1), (.23, -.26), (.83, 0), (.23, .24), (0, 1),
              (-.23, .24), (-.83, 0), (-.23, -.26))
    for scale, color in ((1.18, BROWN), (1, "#FFF8C4"), (.56, "#FFFFFF")):
        draw.polygon([pixels((x + dx * radius * scale, y + dy * radius * scale))
                      for dx, dy in points], fill=color)


def title_clean():
    image = canvas(950, 232)
    face = ImageFont.truetype(str(FONT), 136 * SCALE)
    label = "SẠCH BÓNG!"
    center = image.width // 2

    def arched_text(stroke, down=0):
        mask = Image.new("L", image.size)
        ImageDraw.Draw(mask).text((center, (180 + down) * SCALE), label, font=face,
                                  anchor="ms", fill=255, stroke_width=stroke * SCALE)
        warped = Image.new("L", image.size)
        left, top, right, bottom = mask.getbbox()
        # Dời cột theo parabol để giữ kerning và cả các dấu tiếng Việt.
        for x in range(left, right):
            offset = round(-20 * SCALE * (1 - ((x - center) / (380 * SCALE)) ** 2))
            warped.paste(mask.crop((x, top, x + 1, bottom)), (x, top + offset))
        return warped

    for stroke, down, color in ((13, 8, "#502617"), (13, 0, BROWN), (8, 0, "#FFFFFF"),
                                (2, 0, "#D56914")):
        layer = Image.new("RGBA", image.size, color)
        layer.putalpha(arched_text(stroke, down))
        image.alpha_composite(layer)
    gradient(image, arched_text(0), 58, 168,
             ((0, "#FFF38D"), (.48, "#FFD340"), (.73, "#FFB027"), (1, "#EF7617")))
    draw = ImageDraw.Draw(image)
    sparkle(draw, 45, 113, 23)
    sparkle(draw, 904, 91, 27)
    return image


def reward_glow():
    size = 512
    alpha = []
    for y in range(size):
        for x in range(size):
            dx = (x + .5) / (size / 2) - 1
            dy = (y + .5) / (size / 2) - 1
            radius = math.hypot(dx, dy)
            angle = math.atan2(dy, dx)
            ray = (.5 + .5 * math.cos(12 * angle)) ** 5
            halo = .58 * math.exp(-7 * radius * radius)
            falloff = max(0, 1 - radius * radius) ** 2
            center = 1 - math.exp(-28 * radius * radius)
            alpha.append(round(255 * (halo + .64 * ray * center) * falloff))
    mask = Image.new("L", (size, size))
    mask.putdata(alpha)
    image = Image.new("RGBA", mask.size, "white")
    image.putalpha(mask)
    return image


def coin_holder():
    image = canvas(280, 104)
    draw = ImageDraw.Draw(image)
    for inset, color in ((4, BROWN), (9, "#DEA23D"), (13, "#FFF0B8"), (16, CREAM)):
        draw.rounded_rectangle(pixels((inset, inset, 279 - inset, 103 - inset)),
                               radius=(52 - inset) * SCALE, fill=color)
    mask = canvas(280, 104, "L")
    ImageDraw.Draw(mask).rounded_rectangle(pixels((17, 17, 262, 86)), radius=35 * SCALE, fill=255)
    gradient(image, mask, 17, 86, ((0, "#FFFCEB"), (.55, "#FFF7DA"), (1, "#F8E5AD")))
    return image


def downsample(image):
    return image.resize((image.width // SCALE, image.height // SCALE), LANCZOS)


def save_png(image, path):
    with BytesIO() as buffer:
        image.save(buffer, format="PNG", optimize=True)
        contents = buffer.getvalue()
    # Chạy lại cùng kết quả thì giữ timestamp để Unity khỏi import lại.
    if not path.exists() or path.read_bytes() != contents:
        path.write_bytes(contents)


def write_preview(sprites):
    image = Image.new("RGBA", (720, 720), "#1748A6")
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle((44, 24, 675, 695), radius=52, fill="#113984")
    draw.rounded_rectangle((44, 24, 675, 680), radius=52, fill="#1A6CFF", outline=CREAM, width=5)
    glow = sprites["reward_glow"].resize((483, 483), LANCZOS)
    tinted = Image.new("RGBA", glow.size, "#C7EDFF")
    tinted.putalpha(glow.getchannel("A"))
    image.alpha_composite(tinted, (119, 80))
    for name, size, xy in (("title_clean", (570, 139), (75, 55)),
                           ("coin_pile", (476, 374), (122, 118)),
                           ("coin_holder", (224, 83), (248, 461)),
                           ("coin", (58, 58), (264, 473))):
        image.alpha_composite(sprites[name].resize(size, LANCZOS), xy)
    draw.text((376, 518), "+20", font=ImageFont.truetype(str(FONT), 53), anchor="ms", fill=BROWN)
    draw.rounded_rectangle((227, 562, 492, 639), radius=32, fill="#247B48")
    draw.rounded_rectangle((227, 559, 492, 631), radius=32, fill="#5BCD6D", outline=CREAM, width=3)
    draw.text((360, 608), "Tiếp tục", font=ImageFont.truetype(str(FONT), 36), anchor="ms",
              fill="#FFFFFF", stroke_width=1, stroke_fill="#266743")
    PREVIEW.parent.mkdir(parents=True, exist_ok=True)
    save_png(image.convert("RGB"), PREVIEW)


def main():
    face = coin_face()
    sprites = {"coin": downsample(face), "coin_pile": downsample(coin_pile(face)),
               "title_clean": downsample(title_clean()), "reward_glow": reward_glow(),
               "coin_holder": downsample(coin_holder())}
    OUTPUT.mkdir(parents=True, exist_ok=True)
    for name, sprite in sprites.items():
        save_png(sprite, OUTPUT / f"{name}.png")
    write_preview(sprites)


if __name__ == "__main__":
    main()
