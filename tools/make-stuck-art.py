"""Vẽ sprite và ảnh ghép cho phiếu 024-a. Chạy: python tools/make-stuck-art.py"""

from io import BytesIO
from pathlib import Path

from PIL import Image, ImageChops, ImageColor, ImageDraw, ImageFilter, ImageFont


ROOT = Path(__file__).resolve().parents[1]
UI = ROOT / "Assets/_Project/Art/UI"
PREVIEW = ROOT / "Logs/024-art"
FONT = UI / "Fonts/Baloo2-ExtraBold.ttf"
SCALE = 3
LANCZOS = Image.Resampling.LANCZOS


def pixels(values):
    return tuple(round(value * SCALE) for value in values)


def canvas(size, mode="RGBA"):
    return Image.new(mode, pixels(size))


def curve(start, *segments):
    points = [pixels(start)]
    for first, second, end in segments:
        for step in range(1, 33):
            t = step / 32
            u = 1 - t
            weights = (u ** 3, 3 * u * u * t, 3 * u * t * t, t ** 3)
            points.append(pixels(tuple(
                sum(weight * point[axis] for weight, point in zip(weights, (start, first, second, end)))
                for axis in range(2)
            )))
        start = end
    return points


def stroke(draw, path, color, width, closed=False):
    points = path + [path[0]] if closed else path
    draw.line(points, fill=color, width=width * SCALE, joint="curve")
    if not closed:
        radius = width * SCALE / 2
        for x, y in (path[0], path[-1]):
            draw.ellipse((x - radius, y - radius, x + radius, y + radius), fill=color)


def gradient(image, mask, colors):
    stops = [(position * SCALE, ImageColor.getrgb(color)) for position, color in colors]
    rows = []
    for y in range(image.height):
        position = min(stops[-1][0], max(stops[0][0], y))
        for (top, first), (bottom, last) in zip(stops, stops[1:]):
            if position <= bottom:
                mix = (position - top) / (bottom - top)
                rows.append(tuple(round(a + (b - a) * mix) for a, b in zip(first, last)))
                break
    strip = Image.new("RGB", (1, image.height))
    strip.putdata(rows)
    layer = strip.resize(image.size, Image.Resampling.NEAREST).convert("RGBA")
    layer.putalpha(mask)
    image.alpha_composite(layer)


def paint(image, mask, color):
    layer = Image.new("RGBA", image.size, color)
    layer.putalpha(mask)
    image.alpha_composite(layer)


def shape(image, path, colors, outline, width):
    mask = Image.new("L", image.size)
    ImageDraw.Draw(mask).polygon(path, fill=255)
    gradient(image, mask, colors)
    if width:
        stroke(ImageDraw.Draw(image), path, outline, width, closed=True)


def oval(draw, box, fill, outline=None, width=1):
    draw.ellipse(pixels(box), fill=fill, outline=outline, width=width * SCALE)


def centered_text(image, position, text, font_size, fill, outline, width, scale=1):
    font = ImageFont.truetype(str(FONT), font_size * scale)
    draw = ImageDraw.Draw(image)
    left, top, right, bottom = draw.textbbox((0, 0), text, font=font)
    x, y = position
    draw.text((x * scale - (left + right) / 2, y * scale - (top + bottom) / 2),
              text, font=font, fill=fill, stroke_width=width * scale, stroke_fill=outline)


def frame_mask(size, bounds, radius, trapezoid=False):
    mask = canvas(size, "L")
    draw = ImageDraw.Draw(mask)
    x, y, right, bottom = bounds
    # Coords phải/dưới là biên ngoài, sát pixel cuối phía trong.
    right -= 1 / SCALE
    bottom -= 1 / SCALE
    if not trapezoid:
        draw.rounded_rectangle(pixels((x, y, right, bottom)), radius=radius * SCALE, fill=255)
        return mask

    # Miệng trên rộng, đáy hẹp như dải tiêu đề hiện có.
    taper = 36
    path = curve(
        (x + radius, y), ((x + 130, y), (right - 130, y), (right - radius, y)),
        ((right - 6, y), (right + 5, y + 14), (right - 2, y + radius)),
        ((right - 14, bottom - 75), (right - taper + 5, bottom - 29), (right - taper - 2, bottom - 19)),
        ((right - taper - 10, bottom - 5), (right - taper - 22, bottom), (right - taper - radius, bottom)),
        ((right - 140, bottom), (x + 140, bottom), (x + taper + radius, bottom)),
        ((x + taper + 22, bottom), (x + taper + 10, bottom - 5), (x + taper + 2, bottom - 19)),
        ((x + taper - 5, bottom - 29), (x + 14, bottom - 75), (x + 2, y + radius)),
        ((x - 5, y + 14), (x + 6, y), (x + radius, y)),
    )
    draw.polygon(path, fill=255)
    return mask


def inset(bounds, sides):
    left, top, right, bottom = bounds
    a, b, c, d = sides
    return left + a, top + b, right - c, bottom - d


def drop_shadow(image, silhouette):
    shifted = Image.new("L", image.size)
    shifted.paste(silhouette, (0, 14 * SCALE))
    blurred = shifted.filter(ImageFilter.GaussianBlur(14 * SCALE))
    # Làm mờ phần đuôi sát mép ảnh để bóng không bị cắt thành đường cứng.
    width, height = image.size
    ramp = 7 * SCALE
    x_fade = Image.new("L", (width, 1))
    x_fade.putdata([min(255, 255 * min(x, width - 1 - x) // ramp) for x in range(width)])
    y_fade = Image.new("L", (1, height))
    y_fade.putdata([min(255, 89 * min(y, height - 1 - y, ramp) // ramp) for y in range(height)])
    alpha = ImageChops.multiply(blurred, x_fade.resize(image.size, Image.Resampling.NEAREST))
    alpha = ImageChops.multiply(alpha, y_fade.resize(image.size, Image.Resampling.NEAREST))
    paint(image, alpha, "#000000")


def recessed_face(image, mask, colors, shadow_color, light_color, strength):
    gradient(image, mask, colors)
    # Tịnh tiến mặt lõm xuống rồi làm mờ. Hiệu số với mặt gốc tạo bóng sát vành.
    shifted = Image.new("L", image.size)
    shifted.paste(mask, (0, 5 * SCALE))
    blurred = shifted.filter(ImageFilter.GaussianBlur(4 * SCALE))
    top_shadow = ImageChops.subtract(mask, blurred).point(lambda a: round(a * strength))
    paint(image, ImageChops.multiply(mask, top_shadow), shadow_color)
    shifted = Image.new("L", image.size)
    shifted.paste(mask, (0, -2 * SCALE))
    bottom_light = ImageChops.subtract(mask, shifted).point(lambda a: a // 2)
    paint(image, bottom_light, light_color)


def framed_panel(size, radius, header=False):
    image = canvas(size)
    width, height = size
    bounds = (16, 12, width - 16, height - 28)
    outer = frame_mask(size, bounds, radius, header)
    drop_shadow(image, outer)
    paint(image, outer, "#693D2F")
    # Viền nâu mỏng, khối kem tối ở dưới và lớp vát sáng ở mép trên.
    layers = (
        ((3, 3, 3, 3), radius - 3, ((12, "#FFF5DE"), (36, "#E6AC69"),
                                   (height - 68, "#E6AC69"), (height - 29, "#BF783F"))),
        ((4, 4, 4, 10), radius - 4, ((14, "#FFFCED"), (47, "#FFE6B5"),
                                    (height - 66, "#FFE6B5"), (height - 38, "#FFD08E"))),
        ((10, 10, 10, 14), radius - 10, ((20, "#EBC082"), (60, "#FFF3CB"),
                                        (height - 67, "#FFF3CB"), (height - 43, "#FFECBC"))),
    )
    for edges, corner, colors in layers:
        gradient(image, frame_mask(size, inset(bounds, edges), corner, header), colors)

    lip = frame_mask(size, inset(bounds, (15, 15, 15, 19)), radius - 15, header)
    paint(image, lip, "#A76A40")
    field = frame_mask(size, inset(bounds, (17, 17, 17, 21)), radius - 17, header)
    base = "#1156D6" if header else "#1A6CFF"
    colors = ((29, "#0F4DC7") if header else (29, "#1258E5"),
              (64, base), (height - 89, base),
              (height - 48, "#2466ED") if header else (height - 48, "#3185FF"))
    recessed_face(image, field, colors, "#092D87", "#71B8FF", .57)
    return image


def inset_panel():
    size = (128, 128)
    image = canvas(size)
    paint(image, frame_mask(size, (0, 0, 128, 128), 26), "#103CA1")
    field = frame_mask(size, (2, 2, 126, 126), 24)
    recessed_face(image, field, ((2, "#1049BC"), (34, "#1257D8"),
                                 (95, "#1257D8"), (126, "#1E68E4")),
                  "#08256F", "#6CA8FF", .75)
    return image


def soft_oval(image, box, color, blur):
    layer = Image.new("RGBA", image.size)
    oval(ImageDraw.Draw(layer), box, color)
    image.alpha_composite(layer.filter(ImageFilter.GaussianBlur(blur * SCALE)))


def wheel(draw, box):
    left, top, right, bottom = box
    oval(draw, box, "#2A223B", "#562641", 5)
    oval(draw, (left + 8, top + 8, right - 8, bottom - 8), "#53445D")
    oval(draw, (left + 16, top + 15, right - 14, bottom - 16), "#C1ADC8", "#302B46", 4)
    oval(draw, (left + 24, top + 25, right - 20, bottom - 25), "#84738E")


def tear(image, x, y, size):
    path = curve(
        (x, y), ((x + size * .1, y + size * .42), (x + size * .46, y + size * .58), (x + size * .46, y + size * .78)),
        ((x + size * .46, y + size * 1.26), (x - size * .48, y + size * 1.22), (x - size * .48, y + size * .81)),
        ((x - size * .48, y + size * .58), (x - size * .16, y + size * .29), (x, y)),
    )
    shape(image, path, ((y, "#E1FAFF"), (y + size * 1.14, "#52C8FF")), "#2276B6", 3)
    oval(ImageDraw.Draw(image), (x - .24 * size, y + .58 * size, x - .03 * size, y + .86 * size), "#F3FEFF")


def headlight(image, path, top, bottom, iris, eyebrow):
    shape(image, path, ((top, "#FFFDFB"), (bottom - 7, "#E5E9FF"), (bottom, "#89D8FF")), "#802B5C", 6)
    x, y = iris
    draw = ImageDraw.Draw(image)
    oval(draw, (x - 12, y - 15, x + 12, y + 15), "#553B71")
    oval(draw, (x - 7, y - 12, x + 9, y + 12), "#30253F")
    oval(draw, (x - 5, y - 10, x + 1, y - 4), "#FFFFFF")
    oval(draw, (x + 3, y + 4, x + 6, y + 7), "#BEDCFE")
    stroke(draw, eyebrow, "#9D2F68", 7)


def crying_car():
    image = canvas((640, 440))
    soft_oval(image, (84, 337, 543, 408), (21, 28, 81, 133), 17)
    puddle = curve(
        (88, 392), ((104, 381), (117, 381), (144, 380)),
        ((177, 378), (169, 361), (223, 362)), ((287, 362), (258, 378), (318, 380)),
        ((376, 379), (395, 388), (386, 401)), ((378, 413), (341, 415), (300, 412)),
        ((260, 410), (232, 423), (176, 420)), ((110, 421), (64, 410), (88, 392)),
    )
    shape(image, puddle, ((360, "#A6E9FF"), (419, "#58BFFB")), "#308BD0", 4)
    draw = ImageDraw.Draw(image)
    stroke(draw, curve((123, 398), ((148, 406), (175, 405), (200, 402))), "#D1F4FF", 4)
    stroke(draw, curve((291, 391), ((315, 389), (340, 391), (356, 395))), "#BAF0FF", 4)

    wheel(draw, (478, 248, 560, 361))
    wheel(draw, (139, 286, 221, 385))
    wheel(draw, (369, 299, 464, 395))
    body = curve(
        (77, 241), ((82, 204), (133, 191), (181, 176)),
        ((217, 160), (246, 117), (273, 94)), ((307, 61), (407, 58), (453, 81)),
        ((495, 99), (521, 129), (536, 173)), ((558, 185), (572, 206), (575, 230)),
        ((582, 257), (581, 289), (568, 305)), ((563, 289), (545, 282), (529, 286)),
        ((502, 291), (491, 310), (486, 332)), ((475, 339), (464, 342), (457, 344)),
        ((456, 317), (441, 296), (418, 296)), ((391, 294), (376, 321), (373, 350)),
        ((358, 366), (320, 374), (279, 372)), ((215, 372), (147, 362), (111, 347)),
        ((77, 333), (68, 302), (72, 274)), ((72, 261), (73, 249), (77, 241)),
    )
    shape(image, body, ((61, "#FFA9D3"), (154, "#FF7BB7"), (249, "#F75D9D"),
                        (325, "#CD367B"), (375, "#A72367")), "#642448", 7)

    front = curve(
        (79, 240), ((95, 213), (144, 196), (182, 181)),
        ((239, 183), (316, 191), (366, 205)), ((381, 217), (394, 235), (393, 249)),
        ((381, 277), (370, 304), (373, 348)), ((353, 368), (309, 371), (269, 369)),
        ((201, 368), (147, 359), (111, 344)), ((80, 331), (69, 289), (79, 240)),
    )
    shape(image, front, ((181, "#FFA5CC"), (247, "#FF80B8"), (302, "#F365A2"),
                         (373, "#D03C83")), "#AC366E", 4)
    shoulder = curve((393, 259), ((439, 253), (491, 224), (551, 205)))
    stroke(draw, shoulder, "#FE91C0", 6)
    stroke(draw, curve((550, 217), ((523, 228), (485, 243), (466, 254))), "#FFB5D3", 3)
    stroke(draw, curve((451, 197), ((458, 218), (459, 245), (455, 272))), "#B83A77", 4)
    stroke(draw, curve((465, 240), ((475, 237), (483, 234), (489, 231))), "#822658", 5)
    stroke(draw, curve((466, 238), ((475, 235), (483, 232), (489, 229))), "#FFBBD9", 2)

    # Kính chỉ có phản chiếu. Cặp đèn phía dưới mới đóng vai mắt.
    windshield = curve(
        (202, 172), ((223, 151), (252, 119), (279, 105)),
        ((310, 91), (371, 93), (407, 107)), ((391, 129), (375, 160), (363, 191)),
        ((313, 182), (240, 174), (202, 172)),
    )
    side_glass = curve(
        (380, 191), ((392, 160), (408, 129), (424, 112)),
        ((464, 120), (496, 143), (514, 173)), ((488, 186), (432, 199), (380, 191)),
    )
    shape(image, windshield, ((94, "#6393BA"), (132, "#405A83"), (195, "#283454")), "#72274F", 6)
    shape(image, side_glass, ((111, "#6382AF"), (165, "#3C507B"), (195, "#283454")), "#72274F", 6)
    stroke(draw, curve((223, 164), ((246, 140), (268, 119), (285, 117))), "#B3D9EE", 7)
    stroke(draw, curve((292, 116), ((313, 109), (330, 111), (346, 113))), "#7AA8CC", 5)
    stroke(draw, curve((269, 88), ((311, 65), (369, 69), (398, 75))), "#FFD6E5", 7)
    stroke(draw, curve((106, 229), ((130, 210), (154, 206), (175, 198))), "#FFD8EC", 7)
    stroke(draw, curve((196, 193), ((237, 193), (297, 201), (327, 207))), "#FFC6DF", 5)
    oval(draw, (365, 180, 399, 204), "#FD80B4", "#A93670", 4)

    bumper = curve((100, 328), ((153, 353), (290, 368), (346, 343)))
    stroke(draw, bumper, "#9F2865", 8)
    stroke(draw, curve((119, 335), ((176, 355), (276, 362), (310, 353))), "#FF96C6", 3)
    for box in ((119, 309, 147, 324), (153, 315, 168, 324), (484, 266, 519, 281), (504, 254, 517, 261)):
        oval(draw, box, "#964945")
    stroke(draw, curve((124, 314), ((129, 311), (134, 312), (139, 314))), "#C07060", 3)
    stroke(draw, curve((489, 274), ((495, 270), (502, 268), (511, 269))), "#C07060", 4)

    left_lamp = curve(
        (100, 264), ((109, 248), (128, 239), (149, 236)),
        ((162, 238), (172, 259), (166, 280)), ((156, 301), (131, 299), (112, 292)),
        ((101, 288), (97, 273), (100, 264)),
    )
    right_lamp = curve(
        (287, 249), ((311, 256), (330, 258), (348, 266)),
        ((366, 283), (347, 308), (329, 311)), ((303, 317), (276, 305), (271, 283)),
        ((269, 269), (279, 253), (287, 249)),
    )
    headlight(image, left_lamp, 236, 298, (140, 270),
              curve((100, 249), ((117, 245), (130, 225), (149, 216))))
    headlight(image, right_lamp, 249, 312, (309, 282),
              curve((280, 229), ((299, 232), (315, 249), (338, 251))))

    grille = curve(
        (179, 324), ((181, 308), (203, 296), (227, 298)),
        ((253, 299), (270, 315), (271, 336)), ((258, 333), (245, 324), (228, 322)),
        ((210, 319), (196, 327), (179, 324)),
    )
    shape(image, grille, ((297, "#69264E"), (338, "#47233F")), "#AE3A73", 5)
    stroke(draw, curve((190, 319), ((205, 308), (239, 307), (257, 326))), "#C36A97", 3)
    stroke(draw, curve((200, 315), ((213, 315), (231, 317), (242, 320))), "#864264", 2)

    # Nước bám vào đèn rồi rơi vào vũng, chừa khoảng hở để đọc được từng giọt.
    stroke(draw, curve((133, 291), ((138, 306), (128, 322), (119, 335))), "#3B9ED6", 10)
    stroke(draw, curve((133, 289), ((138, 306), (128, 321), (119, 335))), "#A9EEFF", 5)
    stroke(draw, curve((317, 306), ((310, 320), (321, 337), (323, 350))), "#3B9ED6", 11)
    stroke(draw, curve((317, 305), ((310, 320), (322, 337), (323, 350))), "#ACEFFF", 5)
    tear(image, 111, 343, 25)
    tear(image, 325, 356, 31)
    tear(image, 82, 362, 14)
    tear(image, 367, 368, 13)
    return image


def broken_heart():
    image = canvas((360, 320))
    soft_oval(image, (48, 260, 311, 297), (73, 20, 49, 110), 11)
    left = curve(
        (172, 78), ((144, 37), (92, 26), (58, 48)),
        ((24, 69), (16, 115), (31, 157)), ((52, 211), (112, 252), (165, 284)),
    )
    left += [pixels(point) for point in ((155, 244), (182, 219), (163, 173),
                                        (184, 144), (159, 115), (172, 78))]
    right = curve(
        (189, 78), ((216, 37), (267, 26), (304, 48)),
        ((337, 68), (345, 114), (327, 158)), ((307, 208), (250, 252), (184, 285)),
    )
    right += [pixels(point) for point in ((175, 249), (203, 223), (184, 176),
                                         (205, 142), (180, 111), (189, 78))]
    for half in (left, right):
        shape(image, half, ((36, "#FF9EA7"), (91, "#FF5B71"), (186, "#E82E51"),
                            (285, "#B51A40")), "#741E38", 7)
    draw = ImageDraw.Draw(image)
    stroke(draw, curve((44, 110), ((50, 77), (78, 57), (103, 58)),
                       ((112, 58), (120, 59), (128, 63))), "#FFD2D7", 8)
    stroke(draw, curve((221, 69), ((240, 53), (273, 53), (292, 65))), "#FFC0C9", 7)
    stroke(draw, curve((241, 237), ((272, 214), (300, 188), (309, 170))), "#F65C72", 5)
    centered_text(image, (178, 158), "-1", 155, "#FFF8ED", "#891633", 12, SCALE)
    centered_text(image, (178, 153), "-1", 155, "#FFFFFF", "#A51939", 8, SCALE)
    return image


def nine_slice(source, size, borders):
    left, right, top, bottom = borders
    width, height = size
    sx = (0, left, source.width - right, source.width)
    sy = (0, top, source.height - bottom, source.height)
    dx = (0, left, width - right, width)
    dy = (0, top, height - bottom, height)
    image = Image.new("RGBA", size)
    for row in range(3):
        for column in range(3):
            patch = source.crop((sx[column], sy[row], sx[column + 1], sy[row + 1]))
            target = (dx[column + 1] - dx[column], dy[row + 1] - dy[row])
            if patch.size != target:
                patch = patch.resize(target, LANCZOS)
            image.paste(patch, (dx[column], dy[row]))
    return image


def preview(sprites):
    image = Image.new("RGBA", (780, 1000), "#233953")
    back = nine_slice(sprites["panel_blue"], image.size, (88, 88, 84, 100))
    image.alpha_composite(back)
    header = nine_slice(sprites["panel_header"], (700, 224), (140, 140, 90, 100))
    image.alpha_composite(header, (40, 24))
    centered_text(image, (390, 125), "Kẹt xe rồi!", 76, "#FFFFFF", "#153889", 6)
    pocket = nine_slice(sprites["panel_inset"], (636, 414), (48, 48, 48, 48))
    image.alpha_composite(pocket, (72, 238))
    image.alpha_composite(sprites["car_cry"].resize((574, 395), LANCZOS), (103, 251))
    image.alpha_composite(sprites["heart_broken"].resize((120, 107), LANCZOS), (120, 660))
    centered_text(image, (429, 712), "Chơi lại sẽ mất 1 tim", 40, "#FFFFFF", "#163989", 3)
    draw = ImageDraw.Draw(image)
    for x, label, face, lip, ink in (
        (72, "Hoàn tác", "#66D45F", "#2E8C47", "#245840"),
        (400, "Chơi lại", "#FFC14E", "#CF7724", "#743D20"),
    ):
        draw.rounded_rectangle((x, 797, x + 308, 922), radius=35, fill="#54392F")
        draw.rounded_rectangle((x + 4, 798, x + 304, 916), radius=31, fill=lip)
        draw.rounded_rectangle((x + 7, 801, x + 301, 905), radius=28, fill=face, outline="#FFF0BC", width=4)
        centered_text(image, (x + 154, 854), label, 52, "#FFFFFF", ink, 4)
    return image


def save_png(image, path):
    path.parent.mkdir(parents=True, exist_ok=True)
    with BytesIO() as buffer:
        image.save(buffer, format="PNG", optimize=True)
        contents = buffer.getvalue()
    if not path.exists() or path.read_bytes() != contents:
        path.write_bytes(contents)


def main():
    art = {
        "car_cry": ("Stuck", (640, 440), crying_car()),
        "heart_broken": ("Stuck", (360, 320), broken_heart()),
        "panel_blue": ("Frames", (256, 256), framed_panel((256, 256), 56)),
        "panel_header": ("Frames", (640, 224), framed_panel((640, 224), 37, header=True)),
        "panel_inset": ("Frames", (128, 128), inset_panel()),
    }
    sprites = {}
    for name, (folder, size, drawing) in art.items():
        sprites[name] = drawing.resize(size, LANCZOS)
        save_png(sprites[name], UI / folder / (name + ".png"))
    sample = preview(sprites)
    save_png(sample, PREVIEW / "preview.png")
    save_png(sample.resize((312, 400), LANCZOS), PREVIEW / "preview-40.png")


if __name__ == "__main__":
    main()
