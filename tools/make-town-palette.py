# -*- coding: utf-8 -*-
"""Tạo bảng màu mới (57x1 px) cho phố 3D (phiếu 040-f), giữ nguyên city_palette.png cũ.

Ghi ra Assets/_Project/Art/Town/town_palette_rich.png khớp đúng 57 ô màu của CityMesh.Hex.
Sau khi chạy: trong Unity Refresh rồi kiểm tra Import Settings (Point, Clamp, sRGB,
No Mipmap, Compression None) và gán vào _MainTex của M_TownSolid.mat nếu muốn dùng bảng màu đậm ấm hơn.

    python tools/make-town-palette.py
"""
import struct
import sys
import zlib
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "Assets" / "_Project" / "Art" / "Town" / "town_palette_rich.png"

# Thứ tự 57 màu khớp tuyệt đối với enum CityBuilder.C trong CityMesh.cs.
BASE_PALETTE = [
    ("Grass", "A3C75F"), ("GrassShade", "8DB04E"), ("Tuft", "7FA845"), ("Road", "737C92"),
    ("Dash", "F6ECD6"), ("Line", "2E2F3A"), ("Walk", "EDD9C8"), ("WalkSeam", "D6BCA8"),
    ("WalkShade", "D9C2AF"), ("Sand", "F4D398"), ("Teal", "52C7C0"), ("TealWall", "8FDCD3"),
    ("TealDark", "3BAAA6"), ("Coral", "FF8F6C"), ("CoralWall", "FFB896"), ("CoralDark", "E9754F"),
    ("Yellow", "FFCB55"), ("YellowWall", "FFE08F"), ("YellowDark", "EFAE35"), ("White", "FFF8EC"),
    ("Wood", "D98A4B"), ("WoodDark", "A9622F"), ("Glass", "A6DDF2"), ("Gray", "C9C4CC"),
    ("GrayDark", "8E8A99"), ("Pot", "D9824F"), ("Leaf", "6FB83A"), ("LeafLight", "93D14A"),
    ("LeafDark", "4E9A33"), ("Pink", "FF7FA4"), ("Flower", "FFE066"), ("Soil", "8A5A3C"),
    ("GatePink", "E84A8C"), ("GateBlue", "2F8CF0"), ("GateYellow", "FFD23F"), ("GateGreen", "35B45A"),
    ("GateOrange", "FF8A26"), ("GatePurple", "9B4FE0"), ("Lilac", "B795E8"), ("LilacWall", "D5C0F5"),
    ("Sky", "6FB4F2"), ("SkyWall", "B4D9FA"), ("Stone", "CFC6BE"), ("BeachSand", "EAD9B6"),
    ("BeachSandShade", "D6C096"), ("BeachRoad", "667880"), ("BeachCurb", "DDD0C2"),
    ("BeachWater", "76B9B0"), ("BeachFoam", "E4F3EC"), ("BeachWood", "B98F70"),
    ("BeachWoodDark", "8E6A52"), ("BeachApricot", "D98C74"), ("BeachSage", "6F9682"),
    ("BeachSageLight", "8FB39A"), ("BeachMauve", "A9879F"), ("BeachCream", "F8EBD2"),
    ("BeachRock", "B9ACA0"),
]

# Các màu được chỉnh đậm ấm hơn cho phố (vẫn giữ độ bão hòa thấp hơn xe câu đố).
OVERRIDES = {
    "Line": "2B2438",           # viền tím-than ấm khớp viền xe
    "Walk": "F1DAC5",           # vỉa/lối đi kem đào ấm
    "Teal": "38BFB8",           # mái tiệm, dù xanh ngọc bớt bạc phấn
    "Coral": "F27A4E",          # mái nhà, cửa, dù cam đất ấm
    "CoralDark": "D45E38",      # ống khói, ghế cam đất sâu hơn
    "Yellow": "F5B83D",         # dù vàng mật ong không cháy trắng
    "YellowWall": "FBD274",     # tường tiệm vàng kem ấm
    "White": "FDF2DF",          # tường kem ấm để nắng-bóng tách rõ
    "Wood": "D6803E",           # ghế gỗ, thân cây ấm hơn
    "WoodDark": "9C5324",       # gỗ sẫm tách nét hơn
    "Glass": "4CB2E2",          # kính cửa sổ & nước đài phun xanh trong nổi trên tường sáng
    "GrayDark": "69647A",       # cột đèn, chân ghế rõ hơn
    "Pot": "D6713E",            # bồn hoa đất nung ấm
    "Leaf": "62B534",           # tán lá tươi chắc
    "LeafLight": "90D43E",      # chỏm lá đón nắng ấm
    "LeafDark": "3D8A2E",       # tầng thông dưới sâu xanh
    "Lilac": "A37CE0",          # mái nhà tím xa đỡ bạc
    "Sky": "56A2E6",            # mái nhà xanh trời phía nam rõ nét
    "Stone": "CCB8AC",          # bệ nhà & đài phun đá cát ấm, bớt xám xi-măng
    "BeachSageLight": "8BB982", # cỏ ô đất tươi hơn, bỏ sắc xám bạc mà vẫn dịu hơn xe xanh lá
}


def write_rgb_png(path: Path, pixels: list[tuple[int, int, int]]) -> None:
    """Ghi ảnh PNG RGB 8-bit kích thước len(pixels)x1 bằng thư viện chuẩn (không cần Pillow)."""
    width, height = len(pixels), 1

    def chunk(tag: bytes, data: bytes) -> bytes:
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data) & 0xFFFFFFFF)

    raw = bytearray([0])
    for r, g, b in pixels:
        raw.extend((r, g, b))
    ihdr = struct.pack(">IIBBBBB", width, height, 8, 2, 0, 0, 0)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", ihdr) + chunk(b"IDAT", zlib.compress(bytes(raw), 9)) + chunk(b"IEND", b"")
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_bytes(png)


def main() -> None:
    sys.stdout.reconfigure(encoding="utf-8")
    pixels = []
    changed = 0
    for idx, (name, old_hex) in enumerate(BASE_PALETTE):
        new_hex = OVERRIDES.get(name, old_hex)
        r, g, b = int(new_hex[0:2], 16), int(new_hex[2:4], 16), int(new_hex[4:6], 16)
        pixels.append((r, g, b))
        if new_hex != old_hex:
            changed += 1
            print(f"[{idx:2d}] {name:15s} #{old_hex} -> #{new_hex}")
    write_rgb_png(OUT, pixels)
    print(f"\nĐã ghi {OUT.relative_to(ROOT)} ({len(pixels)}x1 px, đổi {changed}/{len(pixels)} màu)")


if __name__ == "__main__":
    main()
