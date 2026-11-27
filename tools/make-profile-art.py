"""Vẽ bộ hình hồ sơ và bản xem thử. Chạy: python tools/make-profile-art.py"""

from io import BytesIO
from pathlib import Path

from PIL import Image, ImageChops, ImageColor, ImageDraw, ImageFilter, ImageFont


ROOT = Path(__file__).resolve().parents[1]
UI = ROOT / "Assets/_Project/Art/UI"
OUTPUT = UI / "Profile"
PREVIEW = ROOT / "Logs/023-profile"
FONT = UI / "Fonts/Baloo2-ExtraBold.ttf"
SCALE = 3
LANCZOS = Image.Resampling.LANCZOS
BROWN = "#713510"
HOLE = (27, 27, 229, 229)
PORTRAIT = (23, 23, 233, 233)


def pixels(values):
    return tuple(round(value * SCALE) for value in values)


def canvas(size, mode="RGBA"):
    return Image.new(mode, (size * SCALE, size * SCALE))


def rounded(draw, box, radius, fill):
    draw.rounded_rectangle(pixels(box), radius=radius * SCALE, fill=fill)


def oval(draw, box, fill):
    draw.ellipse(pixels(box), fill=fill)


def curve(start, *segments):
    points = [pixels(start)]
    for control_a, control_b, end in segments:
        for step in range(1, 25):
            t = step / 24
            u = 1 - t
            point = tuple(
                u ** 3 * a + 3 * u * u * t * b + 3 * u * t * t * c + t ** 3 * d
                for a, b, c, d in zip(start, control_a, control_b, end)
            )
            points.append(pixels(point))
        start = end
    return points


def stroke(draw, path, fill, width, closed=False):
    points = path + [path[0]] if closed else path
    draw.line(points, fill=fill, width=width * SCALE, joint="curve")
    if not closed:
        radius = width * SCALE / 2
        for x, y in (path[0], path[-1]):
            draw.ellipse((x - radius, y - radius, x + radius, y + radius), fill=fill)


def gradient(image, mask, top, bottom, colors):
    stops = [(position, ImageColor.getrgb(color)) for position, color in colors]
    rows = []
    for y in range(image.height):
        t = min(1, max(0, (y / SCALE - top) / (bottom - top)))
        for (left, first), (right, last) in zip(stops, stops[1:]):
            if t <= right:
                weight = (t - left) / (right - left)
                rows.append(tuple(round(a + (b - a) * weight) for a, b in zip(first, last)))
                break
    strip = Image.new("RGB", (1, image.height))
    strip.putdata(rows)
    layer = strip.resize(image.size, Image.Resampling.NEAREST).convert("RGBA")
    layer.putalpha(mask)
    image.alpha_composite(layer)


def shape(image, path, top, bottom, colors, outline, width):
    mask = Image.new("L", image.size)
    ImageDraw.Draw(mask).polygon(path, fill=255)
    gradient(image, mask, top, bottom, colors)
    stroke(ImageDraw.Draw(image), path, outline, width, closed=True)


def soft_shadow(image, box, color, blur):
    layer = Image.new("RGBA", image.size)
    oval(ImageDraw.Draw(layer), box, color)
    image.alpha_composite(layer.filter(ImageFilter.GaussianBlur(blur * SCALE)))


def avatar_frame():
    image = canvas(256)
    shadow = canvas(256)
    rounded(ImageDraw.Draw(shadow), (10, 13, 246, 250), 46, (60, 31, 18, 130))
    image.alpha_composite(shadow.filter(ImageFilter.GaussianBlur(3 * SCALE)))
    draw = ImageDraw.Draw(image)
    rounded(draw, (7, 5, 249, 247), 47, BROWN)
    rounded(draw, (12, 10, 244, 242), 42, "#D99738")
    mask = canvas(256, "L")
    rounded(ImageDraw.Draw(mask), (15, 12, 241, 237), 39, 255)
    gradient(image, mask, 12, 237,
             ((0, "#FFFEF0"), (.46, "#FFF2C7"), (1, "#EFBF6C")))
    rounded(draw, (23, 23, 233, 233), 33, "#A36129")
    rounded(draw, (25, 25, 231, 231), 31, "#82431E")
    stroke(draw, curve((24, 43), ((31, 27), (44, 18), (61, 18)),
                       ((87, 18), (115, 18), (138, 18))), "#FFFFFF", 3)

    # Khoét cả lớp bóng để lòng khung có alpha bằng 0.
    hole = canvas(256, "L")
    rounded(ImageDraw.Draw(hole), HOLE, 29, 255)
    image.putalpha(ImageChops.subtract(image.getchannel("A"), hole))
    return image


def bubble(image, x, y, radius):
    draw = ImageDraw.Draw(image)
    oval(draw, (x - radius, y - radius, x + radius, y + radius), "#4CA9CF")
    oval(draw, (x - radius + 2, y - radius + 2, x + radius - 2, y + radius - 2), "#BAF0FF")
    draw.arc(pixels((x - radius + 3, y - radius + 3, x + radius - 3, y + radius - 3)),
             195, 292, fill="#FFFFFF", width=2 * SCALE)


def avatar_duck():
    image = canvas(256)
    crop = canvas(256, "L")
    rounded(ImageDraw.Draw(crop), PORTRAIT, 33, 255)
    gradient(image, crop, 25, 232, ((0, "#D2F5FF"), (.55, "#8ADDFA"), (1, "#55B9E8")))
    bubble(image, 59, 87, 15)
    bubble(image, 42, 119, 7)
    bubble(image, 210, 165, 11)
    bubble(image, 219, 137, 6)
    soft_shadow(image, (44, 192, 210, 220), (30, 112, 157, 120), 5)

    # Một đường bao cho cả thân và đầu để dáng vịt đọc được ở cỡ nhỏ.
    body = curve(
        (48, 146), ((60, 161), (78, 161), (95, 153)),
        ((111, 145), (104, 130), (105, 116)),
        ((106, 88), (128, 72), (151, 75)),
        ((178, 75), (196, 94), (195, 119)),
        ((195, 136), (187, 149), (177, 157)),
        ((194, 165), (196, 188), (175, 203)),
        ((158, 215), (108, 218), (75, 202)),
        ((49, 190), (36, 164), (48, 146)),
    )
    shape(image, body, 78, 211, ((0, "#FFF9A1"), (.42, "#FFE455"),
                                (.72, "#FFCE32"), (1, "#F2A421")), BROWN, 5)
    draw = ImageDraw.Draw(image)
    wing = curve(
        (80, 171), ((93, 164), (106, 171), (118, 168)),
        ((127, 165), (140, 157), (146, 166)),
        ((155, 180), (137, 197), (115, 197)),
        ((99, 197), (85, 188), (80, 179)),
        ((78, 176), (78, 173), (80, 171)),
    )
    shape(image, wing, 164, 198, ((0, "#FFE565"), (1, "#FFC238")), "#D88A22", 3)
    stroke(draw, curve((60, 168), ((64, 174), (69, 178), (74, 180))), "#FFF8AF", 4)

    bill = curve(
        (182, 124), ((189, 122), (191, 127), (203, 128)),
        ((213, 128), (222, 127), (222, 135)),
        ((222, 145), (211, 150), (199, 149)),
        ((186, 149), (175, 143), (176, 134)),
        ((177, 129), (179, 126), (182, 124)),
    )
    shape(image, bill, 124, 149, ((0, "#FFB340"), (.55, "#FF9631"), (1, "#EF6D1D")),
          BROWN, 4)
    stroke(draw, curve((186, 137), ((194, 141), (207, 141), (215, 136))), "#A54A20", 2)
    oval(draw, (153, 108, 167, 126), "#4D2D24")
    oval(draw, (156, 110, 161, 115), "#FFFFFF")
    oval(draw, (148, 130, 164, 136), "#FFB23D")

    crown = curve(
        (104, 99), ((101, 76), (113, 58), (137, 53)),
        ((164, 47), (190, 61), (191, 89)),
        ((161, 95), (133, 100), (104, 99)),
    )
    shape(image, crown, 52, 101, ((0, "#8BECE0"), (.48, "#35C6C0"), (1, "#199BA6")),
          "#145565", 5)
    stroke(draw, curve((133, 93), ((132, 75), (141, 61), (151, 53))), "#239DA7", 3)
    stroke(draw, curve((111, 83), ((115, 73), (122, 66), (131, 63))), "#B8FFF0", 4)
    oval(draw, (136, 48, 151, 56), "#145565")
    oval(draw, (139, 49, 148, 54), "#68E3D1")
    brim = curve(
        (111, 96), ((131, 94), (155, 85), (180, 84)),
        ((195, 83), (213, 87), (214, 94)),
        ((215, 101), (202, 105), (189, 104)),
        ((174, 101), (153, 102), (132, 105)),
        ((124, 106), (116, 103), (111, 96)),
    )
    shape(image, brim, 84, 105, ((0, "#68E4D9"), (.48, "#35C6C0"), (1, "#138C99")),
          "#145565", 4)
    image.putalpha(crop)
    return image


def heart_infinite():
    image = canvas(192)
    soft_shadow(image, (22, 143, 171, 178), (87, 26, 52, 112), 7)
    heart = curve(
        (96, 56), ((75, 25), (43, 18), (23, 35)),
        ((-4, 59), (12, 95), (31, 116)),
        ((50, 137), (72, 155), (89, 169)),
        ((94, 174), (98, 174), (103, 169)),
        ((120, 155), (142, 137), (161, 116)),
        ((180, 95), (196, 59), (169, 35)),
        ((149, 18), (117, 25), (96, 56)),
    )
    shape(image, heart, 26, 173,
          ((0, "#FF9BB0"), (.25, "#FF617F"), (.60, "#EF365D"), (1, "#CA194B")),
          "#74223C", 6)
    draw = ImageDraw.Draw(image)
    stroke(draw, curve((25, 68), ((28, 54), (40, 44), (52, 44)),
                       ((57, 43), (61, 44), (64, 45))), "#FFD0D7", 6)
    stroke(draw, curve((112, 151), ((132, 135), (152, 114), (163, 96))), "#FF6785", 3)

    # Hai vòng liền nhau, dùng nét tự vẽ để giữ độ dày của ký hiệu khi thu nhỏ.
    infinity = curve(
        (96, 101), ((81, 81), (77, 75), (65, 75)),
        ((36, 75), (36, 127), (65, 127)),
        ((79, 127), (86, 112), (96, 101)),
        ((111, 81), (115, 75), (127, 75)),
        ((156, 75), (156, 127), (127, 127)),
        ((113, 127), (106, 112), (96, 101)),
    )
    offset = [(x, y + 2 * SCALE) for x, y in infinity]
    stroke(draw, offset, "#A21E46", 18)
    stroke(draw, infinity, "#FFFFFF", 12)
    return image


def save_png(image, path):
    with BytesIO() as buffer:
        image.save(buffer, format="PNG", optimize=True)
        contents = buffer.getvalue()
    if not path.exists() or path.read_bytes() != contents:
        path.write_bytes(contents)


def write_preview(sprites):
    image = Image.new("RGBA", (1650, 370), "#4DB2FF")
    draw = ImageDraw.Draw(image)
    portrait_origin = (35, 35)
    for name in ("avatar_duck", "avatar_frame"):
        image.alpha_composite(sprites[name].resize((300, 300), LANCZOS), portrait_origin)

    reward = UI / "Reward"
    with Image.open(reward / "coin_holder.png") as source:
        holder = source.convert("RGBA").resize((615, 228), LANCZOS)
    with Image.open(reward / "coin.png") as source:
        coin = source.convert("RGBA").resize((210, 210), LANCZOS)
    image.alpha_composite(holder, (365, 71))
    image.alpha_composite(holder, (1000, 71))
    image.alpha_composite(coin, (377, 80))
    image.alpha_composite(sprites["heart_infinite"].resize((275, 275), LANCZOS), (996, 47))
    font = ImageFont.truetype(str(FONT), 102)
    draw.text((742, 185), "0", font=font, anchor="mm", fill=BROWN)
    draw.text((1420, 185), "Vô hạn", font=font, anchor="mm", fill=BROWN)

    PREVIEW.mkdir(parents=True, exist_ok=True)
    image = image.convert("RGB")
    save_png(image, PREVIEW / "preview.png")
    save_png(image.resize((660, 148), LANCZOS), PREVIEW / "preview-40.png")


def main():
    sprites = {}
    for render in (avatar_frame, avatar_duck, heart_infinite):
        image = render()
        size = image.width // SCALE
        sprites[render.__name__] = image.resize((size, size), LANCZOS)

    OUTPUT.mkdir(parents=True, exist_ok=True)
    for name, image in sprites.items():
        save_png(image, OUTPUT / f"{name}.png")
    write_preview(sprites)


if __name__ == "__main__":
    main()
