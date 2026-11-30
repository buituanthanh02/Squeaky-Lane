"""Vẽ bộ nút 027-a. Bản duyệt: python tools/make-button-art.py [--out THƯ_MỤC]. Xuất vào game: thêm --game."""

import argparse
from math import cos, radians, sin
from pathlib import Path

from PIL import Image, ImageChops, ImageColor, ImageDraw, ImageFilter, ImageFont


ROOT = Path(__file__).resolve().parents[1]
FONT = ROOT / "Assets/_Project/Art/UI/Fonts/Baloo2-ExtraBold.ttf"
SCALE = 4
LANCZOS = Image.Resampling.LANCZOS
NEAREST = Image.Resampling.NEAREST
OUTLINE = "#693D2F"
CREAM = "#FFF9E4"
CREAM_SHADE = "#F2D09A"
ICON_OUTLINE = "#3B3059"
BLUE_PANEL = "#1A6CFF"
BLUE_INSET = "#1257D8"
PREVIEW_DIR = ROOT / "Logs/027-art"
GAME_DIR = ROOT / "Assets/_Project/Art/UI/Buttons"
# Người làm duyệt công tắc phương án A (ô vuông); thanh gạt chỉ còn trong bản nháp.
GAME_SPRITES = (
    "btn_green", "btn_red", "btn_orange", "btn_blue", "btn_close", "icon_undo",
    "toggle_tile_off", "toggle_sound_on", "toggle_vibrate_on", "ic_sound_off", "ic_vibrate_off",
    "toggle_music_on", "ic_music_off",
)
BUTTON_MARGINS = (16, 8, 16, 32)  # Trái, trên, phải, dưới (px ảnh nguồn).
SPRITE_BORDER = (112, 128, 112, 104)  # Trái, dưới, phải, trên (thứ tự Unity).
PREVIEW_PPU_MULTIPLIER = 2
COLORS = {
    "green": ("#72DA35", "#36A818"),
    "red": ("#FF5C50", "#D6252C"),
    "orange": ("#FFA22C", "#EE6410"),
    "blue": ("#45C6FF", "#0F86DE"),
    "off": ("#7D8FBE", "#566694"),
}


def scaled(values):
    return tuple(round(value * SCALE) for value in values)


def canvas(size, mode="RGBA"):
    return Image.new(mode, scaled(size))


def shrink(image):
    return image.resize((image.width // SCALE, image.height // SCALE), LANCZOS)


def rounded_mask(size, box, radius):
    mask = canvas(size, "L")
    x, y, right, bottom = scaled(box)
    ImageDraw.Draw(mask).rounded_rectangle(
        (x, y, right - 1, bottom - 1), radius=radius * SCALE, fill=255
    )
    return mask


def inset(box, amount):
    x, y, right, bottom = box
    return x + amount, y + amount, right - amount, bottom - amount


def paint(image, mask, color):
    layer = Image.new("RGBA", image.size, color)
    layer.putalpha(mask)
    image.alpha_composite(layer)


def gradient(image, mask, stops):
    stops = [(round(y * SCALE), ImageColor.getrgb(color) if isinstance(color, str) else color)
             for y, color in stops]
    first, last = stops[0], stops[-1]
    rows = [first[1]] * first[0]
    for (start, top), (end, bottom) in zip(stops, stops[1:]):
        for y in range(start, end):
            fraction = (y - start) / (end - start)
            rows.append(tuple(round(a + (b - a) * fraction) for a, b in zip(top, bottom)))
    rows.extend([last[1]] * (image.height - last[0]))
    strip = Image.new("RGB", (1, image.height))
    strip.putdata(rows)
    layer = strip.resize(image.size, NEAREST).convert("RGBA")
    layer.putalpha(mask)
    image.alpha_composite(layer)


def shifted(mask, dx, dy):
    result = Image.new("L", mask.size)
    result.paste(mask, scaled((dx, dy)))
    return result


def shadow(image, silhouette, drop, blur, opacity, trim=0):
    alpha = shifted(silhouette, 0, drop).filter(ImageFilter.GaussianBlur(blur * SCALE))
    alpha = alpha.point(lambda value: round(value * opacity))
    if trim:
        # Ép bóng tan dần ở đường cắt của PNG, kể cả đáy khi kéo 9 mảnh.
        ramp = trim * SCALE
        for length, size in ((image.width, (image.width, 1)), (image.height, (1, image.height))):
            edge = Image.new("L", size)
            edge.putdata([min(255, 255 * min(i, length - 1 - i) // ramp) for i in range(length)])
            alpha = ImageChops.multiply(alpha, edge.resize(image.size, NEAREST))
    paint(image, alpha, "#211933")


def framed_button(size, bounds, radius, colors, outer_edge, rim, ledge, *, recessed=False, toggle=False):
    image = canvas(size)
    silhouette = rounded_mask(size, bounds, radius)
    shadow(image, silhouette, drop=7, blur=8, opacity=0.36, trim=8)
    paint(image, silhouette, ICON_OUTLINE if toggle else OUTLINE)

    rim_box = inset(bounds, outer_edge)
    rim_top, rim_bottom = rim_box[1], rim_box[3]
    rim_mask = rounded_mask(size, rim_box, radius - outer_edge)
    rim_middle, rim_base = ("#F3DFB8", "#D3BB98") if toggle else ("#E9C289", "#C68147")
    gradient(image, rim_mask, ((rim_top, CREAM), (rim_top + rim * 0.75, "#F8E2B5"),
                               (rim_bottom - rim * 1.5, rim_middle), (rim_bottom, rim_base)))

    inner_edge = outer_edge + rim
    separator = rounded_mask(size, inset(bounds, inner_edge), radius - inner_edge)
    paint(image, separator, "#545370" if toggle else "#825641")
    face_box = inset(bounds, inner_edge + 2)
    face = rounded_mask(size, face_box, radius - inner_edge - 2)
    top, bottom = face_box[1], face_box[3]
    bevel_start = bottom - ledge
    dark = tuple(round(channel * 0.70) for channel in ImageColor.getrgb(colors[1]))
    gradient(image, face, (
        (top, colors[0]), (bevel_start - 4, colors[1]),
        (bevel_start + 3, dark), (bottom, dark),
    ))
    if recessed:
        # Viền bóng trong ở phía trên làm mặt tắt có vẻ chìm hơn mặt bật.
        inner_shadow = ImageChops.subtract(
            face, shifted(face, 0, 5).filter(ImageFilter.GaussianBlur(3 * SCALE))
        )
        paint(image, inner_shadow.point(lambda value: round(value * 0.48)), "#29395F")
    return image


def round_stroke(draw, path, width, fill):
    points = [scaled(point) for point in path]
    draw.line(points, width=round(width * SCALE), fill=fill, joint="curve")
    radius = width * SCALE / 2
    for x, y in (points[0], points[-1]):
        draw.ellipse((x - radius, y - radius, x + radius, y + radius), fill=fill)


def outlined_glyph(image, mask, outline_width, fill, shade, outline, drop=4):
    border = mask.filter(ImageFilter.MaxFilter(2 * outline_width * SCALE + 1))
    if drop:
        shadow(image, border, drop=drop, blur=2, opacity=0.48)
    paint(image, border, outline)
    # Chuyển màu nhẹ trên nét giúp trắng ngà cùng chất liệu với viền kem.
    top, bottom = mask.getbbox()[1::2]
    gradient(image, mask, ((top / SCALE, fill), (bottom / SCALE, shade)))


def close_button():
    size = 192, 192
    image = framed_button(size, (10, 5, 182, 174), 62, COLORS["red"], 4, 12, 13)
    mask = canvas(size, "L")
    draw = ImageDraw.Draw(mask)
    round_stroke(draw, [(72, 63), (120, 111)], 18, 255)
    round_stroke(draw, [(120, 63), (72, 111)], 18, 255)
    outlined_glyph(image, mask, 3, CREAM, "#F8E3BB", "#8E242B")
    return shrink(image)


def undo_icon():
    size = 256, 256
    image = canvas(size)
    mask = canvas(size, "L")
    draw = ImageDraw.Draw(mask)
    # Góc giảm trong hệ tọa độ ảnh: từ đáy vòng qua phải, qua đỉnh rồi sang trái.
    arc = [(139 + 66 * cos(radians(angle)), 126 + 66 * sin(radians(angle)))
           for angle in range(88, -153, -2)]
    round_stroke(draw, arc, 36, 255)
    # Đầu tên rộng, chĩa xuống-trái theo tiếp tuyến cuối cung.
    arrow = [(49, 62), (39, 139), (113, 118)]
    draw.polygon([scaled(point) for point in arrow], fill=255)
    round_stroke(draw, arrow + [arrow[0]], 9, 255)
    outlined_glyph(image, mask, 7, "#FFF5C8", "#EFB765", "#512F30", drop=6)
    return shrink(image)


def sound_mask(size):
    mask = canvas(size, "L")
    draw = ImageDraw.Draw(mask)
    draw.polygon([scaled(point) for point in
                  [(43, 75), (68, 75), (98, 49), (98, 143), (68, 117), (43, 117)]], fill=255)
    round_stroke(draw, [(98, 49), (98, 143)], 7, 255)
    for radius in (30, 53):
        wave = [(99 + radius * cos(radians(angle)), 96 + radius * sin(radians(angle)))
                for angle in range(-42, 43, 3)]
        round_stroke(draw, wave, 11, 255)
    return mask


def vibrate_mask(size):
    mask = rounded_mask(size, (67, 37, 125, 155), 12)
    draw = ImageDraw.Draw(mask)
    draw.rounded_rectangle(scaled((78, 52, 114, 129)), radius=4 * SCALE, fill=0)
    draw.rounded_rectangle(scaled((89, 136, 103, 142)), radius=3 * SCALE, fill=0)
    for sign in (-1, 1):
        wave = [(96 + sign * x, y) for x, y in [(50, 61), (43, 79), (49, 96), (43, 113), (50, 131)]]
        round_stroke(draw, wave, 10, 255)
    return mask


def music_mask(size):
    """032: hai nốt móc đơn nối nhau."""
    mask = canvas(size, "L")
    draw = ImageDraw.Draw(mask)
    for x, y in ((70, 134), (128, 120)):
        draw.ellipse(scaled((x - 22, y - 17, x + 20, y + 17)), fill=255)
    round_stroke(draw, [(86, 132), (86, 62)], 11, 255)
    round_stroke(draw, [(144, 118), (144, 48)], 11, 255)
    draw.polygon([scaled(point) for point in [(81, 54), (149, 38), (149, 66), (81, 82)]], fill=255)
    return mask


def setting_icon(mask, enabled):
    image = Image.new("RGBA", mask.size)
    fill, shade = (CREAM, CREAM_SHADE) if enabled else ("#BDCAE5", "#8697BF")
    outlined_glyph(image, mask, 4, fill, shade, ICON_OUTLINE)
    if not enabled:
        slash = Image.new("L", mask.size)
        round_stroke(ImageDraw.Draw(slash), [(43, 40), (149, 151)], 12, 255)
        outlined_glyph(image, slash, 3, "#FF6B64", "#F23942", "#671F35", drop=2)
    return shrink(image)


def toggle_tile(enabled):
    colors = COLORS["green" if enabled else "off"]
    return shrink(framed_button((288, 288), (14, 7, 274, 267), 64, colors,
                                4, 14, 17, recessed=not enabled, toggle=True))


def toggle_switch(enabled):
    size = 320, 160
    colors = COLORS["green" if enabled else "off"]
    image = framed_button(size, (12, 6, 308, 142), 68, colors, 4, 10, 12, recessed=True, toggle=True)
    x = 237 if enabled else 83
    knob_box = (x - 49, 25, x + 49, 123)
    knob = rounded_mask(size, knob_box, 49)
    shadow(image, knob, drop=4, blur=4, opacity=0.48)
    paint(image, knob, ICON_OUTLINE)
    face = rounded_mask(size, inset(knob_box, 3), 46)
    gradient(image, face, ((28, CREAM), (99, "#F3DFB8"), (120, "#D3BB98")))
    return shrink(image)


def toggle_on(tile, icon):
    # Công tắc BẬT gộp sẵn ô xanh và icon thành một ảnh: Toggle chỉ có một "dấu tích" để bật/tắt,
    # và ảnh này phải che kín ô TẮT cùng icon gạch chéo nằm bên dưới.
    image = tile.copy()
    paste_center(image, icon, 144, 137, (176, 176))
    return image


def nine_slice(sprite, size):
    left, bottom, right, top = SPRITE_BORDER
    width, height = size
    source_x = (0, left, sprite.width - right, sprite.width)
    source_y = (0, top, sprite.height - bottom, sprite.height)
    # Preview vẽ sẵn ở 2 px/đơn vị, bằng mật độ của sprite tại hệ số 2.
    target_x = (0, left, width - right, width)
    target_y = (0, top, height - bottom, height)
    image = Image.new("RGBA", size)
    for row in range(3):
        for column in range(3):
            patch = sprite.crop((source_x[column], source_y[row], source_x[column + 1], source_y[row + 1]))
            patch_width = target_x[column + 1] - target_x[column]
            patch_height = target_y[row + 1] - target_y[row]
            if patch.height != patch_height:
                patch = patch.resize((patch.width, patch_height), Image.Resampling.BILINEAR)
            if patch.width != patch_width:
                # Dải giữa đồng màu theo hàng. Giữ nguyên RGBA ở mép bóng bán trong suốt.
                patch = patch.resize((patch_width, patch.height), NEAREST)
            image.paste(patch, (target_x[column], target_y[row]))
    return image


def paste_center(image, sprite, x, y, size=None):
    if size is not None:
        sprite = sprite.resize(size, LANCZOS)
    image.alpha_composite(sprite, (round(x - sprite.width / 2), round(y - sprite.height / 2)))


def label(image, position, text, units, stroke):
    font = ImageFont.truetype(str(FONT), units * PREVIEW_PPU_MULTIPLIER)
    draw = ImageDraw.Draw(image)
    left, top, right, bottom = draw.textbbox((0, 0), text, font=font)
    x, y = position
    draw.text((x - (left + right) / 2, y - (top + bottom) / 2), text, font=font,
              fill="#FFFFFF", stroke_width=stroke, stroke_fill=ICON_OUTLINE)


def buttons_preview(sprites):
    image = Image.new("RGBA", (1632, 1920), BLUE_PANEL)
    left, top, right, bottom = BUTTON_MARGINS
    rows = [
        ("green", "Tiếp tục", 734, 130), ("red", "Chơi lại", 520, 148),
        ("blue", "Chọn màn", 620, 220), ("orange", "MÀN 5", 620, 130),
    ]
    y = 64
    for color, text, width, height in rows:
        body_width, body_height = width * PREVIEW_PPU_MULTIPLIER, height * PREVIEW_PPU_MULTIPLIER
        button = nine_slice(sprites[f"btn_{color}"], (body_width + left + right, body_height + top + bottom))
        image.alpha_composite(button, ((image.width - button.width) // 2, y))
        label(image, (image.width // 2, y + top + body_height // 2), text, 59, 7)
        y += button.height + 30

    paste_center(image, sprites["btn_close"], 658, 1728)
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle((856, 1598, 1116, 1858), radius=45, fill=BLUE_INSET)
    paste_center(image, sprites["icon_undo"], 986, 1728, (200, 200))
    return image.convert("RGB")


def toggles_preview(sprites):
    image = Image.new("RGBA", (1360, 920), BLUE_PANEL)
    draw = ImageDraw.Draw(image)
    for left, right in ((40, 660), (700, 1320)):
        draw.rounded_rectangle((left, 48, right, 872), radius=52, fill=BLUE_INSET)
    for y, text, icon, state in ((190, "Âm thanh", "sound", "on"), (553, "Rung", "vibrate", "off")):
        icon_name = f"ic_{icon}" + ("_off" if state == "off" else "")
        for x in (350, 1010):
            label(image, (x, y - 40), text, 48, 5)
        paste_center(image, sprites[f"toggle_tile_{state}"], 350, y + 151)
        paste_center(image, sprites[icon_name], 350, y + 142, (174, 174))
        paste_center(image, sprites[icon_name], 817, y + 151, (132, 132))
        paste_center(image, sprites[f"switch_{state}"], 1056, y + 151)
    return image.convert("RGB")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--out", type=Path, default=PREVIEW_DIR,
                        help="Thư mục xuất sprite. Ảnh duyệt luôn nằm ở Logs/027-art")
    parser.add_argument("--game", action="store_true",
                        help="Chỉ xuất các sprite game đang dùng vào Assets/_Project/Art/UI/Buttons")
    options = parser.parse_args()
    output = GAME_DIR if options.game else options.out
    output.mkdir(parents=True, exist_ok=True)

    size = 384, 320
    button_bounds = 16, 8, 368, 288
    sprites = {
        f"btn_{color}": shrink(framed_button(size, button_bounds, 80, COLORS[color], 5, 16, 18))
        for color in ("green", "red", "orange", "blue")
    }
    sprites.update(btn_close=close_button(), icon_undo=undo_icon())
    masks = (("sound", sound_mask((192, 192))), ("vibrate", vibrate_mask((192, 192))), ("music", music_mask((192, 192))))
    for name, mask in masks:
        sprites[f"ic_{name}"] = setting_icon(mask, True)
        sprites[f"ic_{name}_off"] = setting_icon(mask, False)
    for state, enabled in (("on", True), ("off", False)):
        sprites[f"toggle_tile_{state}"] = toggle_tile(enabled)
        sprites[f"switch_{state}"] = toggle_switch(enabled)

    for name in ("sound", "vibrate", "music"):
        sprites[f"toggle_{name}_on"] = toggle_on(sprites["toggle_tile_on"], sprites[f"ic_{name}"])

    for name, image in sprites.items():
        if not options.game or name in GAME_SPRITES:
            image.save(output / f"{name}.png")
    PREVIEW_DIR.mkdir(parents=True, exist_ok=True)
    buttons_preview(sprites).save(PREVIEW_DIR / "preview_buttons.png")
    toggles_preview(sprites).save(PREVIEW_DIR / "preview_toggles.png")


if __name__ == "__main__":
    main()
