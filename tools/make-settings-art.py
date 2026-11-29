"""029: khung và ô màu xanh đậm cho Cài đặt và bảng Tạm dừng (ba lớp sáng tối: dải đầu sáng, nền đậm, ô lõm đậm hơn).

Chạy ở gốc repo:  python tools/make-settings-art.py [thư_mục_ra]
Không truyền thư mục thì ghi vào Assets/_Project/Art/UI/Frames. Dùng lại hàm vẽ của tools/make-stuck-art.py nên
viền kem, độ bo và bóng đổ giống hệt các khung đang dùng; khung cũ không bị sửa.
"""
import runpy
import sys
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
art = runpy.run_path(str(ROOT / "tools/make-stuck-art.py"), run_name="uiart")
canvas, frame_mask, inset, drop_shadow = art["canvas"], art["frame_mask"], art["inset"], art["drop_shadow"]
paint, gradient, recessed_face, save_png = art["paint"], art["gradient"], art["recessed_face"], art["save_png"]
LANCZOS = art["LANCZOS"]
curve, stroke, shape = art["curve"], art["stroke"], art["shape"]

NAVY = {"top": "#16235F", "base": "#1B2A6D", "bottom": "#24388A", "shadow": "#080F3A", "light": "#5C77D8", "lip": "#A76A40"}
ROYAL = {"top": "#0A3FDD", "base": "#0B4CF3", "bottom": "#1F68FF", "shadow": "#06279A", "light": "#78B6FF", "lip": "#A76A40"}


def framed(size, radius, colour, header=False):
    """Khung viền kem như make-stuck-art.framed_panel, mặt trong tô theo bảng màu đưa vào."""
    image = canvas(size)
    width, height = size
    bounds = (16, 12, width - 16, height - 28)
    outer = frame_mask(size, bounds, radius, header)
    drop_shadow(image, outer)
    paint(image, outer, "#693D2F")
    layers = (
        ((3, 3, 3, 3), radius - 3, ((12, "#FFF5DE"), (36, "#E6AC69"), (height - 68, "#E6AC69"), (height - 29, "#BF783F"))),
        ((4, 4, 4, 10), radius - 4, ((14, "#FFFCED"), (47, "#FFE6B5"), (height - 66, "#FFE6B5"), (height - 38, "#FFD08E"))),
        ((10, 10, 10, 14), radius - 10, ((20, "#EBC082"), (60, "#FFF3CB"), (height - 67, "#FFF3CB"), (height - 43, "#FFECBC"))),
    )
    for edges, corner, colours in layers:
        gradient(image, frame_mask(size, inset(bounds, edges), corner, header), colours)

    paint(image, frame_mask(size, inset(bounds, (15, 15, 15, 19)), radius - 15, header), colour["lip"])
    field = frame_mask(size, inset(bounds, (17, 17, 17, 21)), radius - 17, header)
    recessed_face(image, field, ((29, colour["top"]), (64, colour["base"]), (height - 89, colour["base"]),
                                 (height - 48, colour["bottom"])), colour["shadow"], colour["light"], .62)
    return image


def deep_box():
    """Ô lõm trên nền đậm: mép trên tối đổ bóng vào trong, mép dưới có một vệt sáng mảnh."""
    size = (128, 128)
    image = canvas(size)
    paint(image, frame_mask(size, (0, 2, 128, 128), 30), "#33499C")
    paint(image, frame_mask(size, (0, 0, 128, 126), 30), "#0F1850")
    field = frame_mask(size, (2, 3, 126, 124), 28)
    recessed_face(image, field, ((3, "#111B55"), (30, "#152262"), (96, "#162363"), (124, "#192869")),
                  "#050A2C", "#3F55AA", .95)
    return image


def band():
    """Dải đầu trang: xanh sáng chuyển nhẹ từ trên xuống."""
    image = Image.new("RGB", (8, 256))
    top, bottom = (9, 52, 214), (12, 78, 248)
    for y in range(256):
        mix = y / 255
        colour = tuple(round(a + (b - a) * mix) for a, b in zip(top, bottom))
        for x in range(8):
            image.putpixel((x, y), colour)
    return image.convert("RGBA")


def shade():
    """Bóng mềm đổ từ đường kẻ xuống nền."""
    image = Image.new("RGBA", (8, 64))
    for y in range(64):
        alpha = round(120 * (1 - y / 63) ** 1.6)
        for x in range(8):
            image.putpixel((x, y), (4, 8, 34, alpha))
    return image


def guide_icon():
    """Quyển sách mở (nút Xem lại hướng dẫn): trang kem, viền xanh rêu đậm, bóng đổ nhẹ xuống dưới."""
    image = canvas((128, 128))
    ink = "#0C4A14"

    def page(side):
        def x(value):
            return 64 + side * value

        return curve((x(0), 34), ((x(14), 20), (x(36), 18), (x(52), 25)), ((x(52), 46), (x(52), 70), (x(52), 94)),
                     ((x(36), 89), (x(16), 91), (x(0), 104)), ((x(0), 80), (x(0), 58), (x(0), 34)))

    pages = (page(-1), page(1))
    for path in pages:
        lowered = [(px, py + 6 * art["SCALE"]) for px, py in path]
        shape(image, lowered, ((18, ink), (112, ink)), ink, 13)
    for path in pages:
        stroke(art["ImageDraw"].Draw(image), path, ink, 13, closed=True)
    for path in pages:
        shape(image, path, ((20, "#FFFDF4"), (70, "#FFF1D0"), (104, "#F2D49C")), ink, 4)
    draw = art["ImageDraw"].Draw(image)
    stroke(draw, curve((64, 36), ((64, 56), (64, 78), (64, 100))), ink, 5)
    for side in (-1, 1):
        for row in (45, 59, 73):
            stroke(draw, curve((64 + side * 13, row + 1), ((64 + side * 21, row - 3), (64 + side * 31, row - 4), (64 + side * 40, row - 2))),
                   "#4F8F3A", 5)
    return image


def main():
    out = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / "Assets/_Project/Art/UI/Frames"
    sprites = {
        "panel_navy": ((256, 256), framed((256, 256), 56, NAVY)),
        "panel_header_royal": ((640, 224), framed((640, 224), 37, ROYAL, header=True)),
        "panel_inset_navy": ((128, 128), deep_box()),
        "settings_band": ((8, 256), band()),
        "settings_shade": ((8, 64), shade()),
    }
    for name, (size, drawing) in sprites.items():
        save_png(drawing.resize(size, LANCZOS) if drawing.size != size else drawing, out / (name + ".png"))
        print(name, size)

    icons = out if len(sys.argv) > 1 else ROOT / "Assets/_Project/Art/UI/Buttons"
    save_png(guide_icon().resize((128, 128), LANCZOS), icons / "ic_guide.png")
    print("ic_guide (128, 128)")


if __name__ == "__main__":
    main()
