# -*- coding: utf-8 -*-
# 040: tô lại ảnh màu ba model xe cẩu (người làm tạo bằng Tripo) theo bảng màu xe tải của game.
# Không đổi model: đọc FBX để biết mỗi điểm ảnh nằm ở đâu trên xe, phân vùng theo màu gốc + vị trí, rồi lấy màu từ
# dải gradient của Art/Cars/Truck/truck_*.png (thân, kính, viền sáng, lốp). Chạy từ gốc dự án: python tools/make-crane-paint.py
import struct, zlib
import numpy as np
from PIL import Image
from scipy import ndimage

CRANE = 'Assets/_Project/Art/Cars/Crane/'
TRUCK = 'Assets/_Project/Art/Cars/Truck/'


def fbx_arrays(path):
    data = open(path, 'rb').read()
    version = struct.unpack_from('<I', data, 23)[0]
    out = {}

    def walk(pos, end):
        head = 25 if version >= 7500 else 13
        while pos < end:
            stop, _, _ = struct.unpack_from('<QQQ' if version >= 7500 else '<III', data, pos)
            if stop == 0:
                break
            size = data[pos + head - 1]
            name = data[pos + head:pos + head + size].decode()
            p = pos + head + size
            if name in ('PolygonVertexIndex', 'Vertices', 'UV', 'UVIndex'):
                kind = chr(data[p])
                count, packed, length = struct.unpack_from('<III', data, p + 1)
                raw = data[p + 13:p + 13 + length]
                if packed:
                    raw = zlib.decompress(raw)
                out[name] = np.array(struct.unpack('<%d%s' % (count, kind), raw))
            # bỏ qua phần thuộc tính để tới các nút con
            props = struct.unpack_from('<QQQ' if version >= 7500 else '<III', data, pos)[2]
            walk(p + props, stop)
            pos = stop

    walk(27, len(data))
    return out


def mesh(path):
    a = fbx_arrays(path)
    verts = a['Vertices'].reshape(-1, 3)
    uvs = a['UV'].reshape(-1, 2)
    tris, tri_uv, face = [], [], []
    for corner, index in enumerate(a['PolygonVertexIndex']):
        face.append((index if index >= 0 else -index - 1, a['UVIndex'][corner]))
        if index < 0:
            for k in range(1, len(face) - 1):
                tris.append([face[0][0], face[k][0], face[k + 1][0]])
                tri_uv.append([face[0][1], face[k][1], face[k + 1][1]])
            face = []
    return verts[np.array(tris)], uvs[np.array(tri_uv)]


def positions(path, size):
    """Toạ độ 3D của từng điểm ảnh trên ảnh màu."""
    tri, uv = mesh(path)
    pos = np.zeros((size, size, 3))
    covered = np.zeros((size, size), bool)
    for p, t in zip(tri, uv):
        xy = np.stack([t[:, 0] * size - .5, (1 - t[:, 1]) * size - .5], 1)
        x0, y0 = np.maximum(np.floor(xy.min(0)).astype(int) - 1, 0)
        x1, y1 = np.minimum(np.ceil(xy.max(0)).astype(int) + 1, size - 1)
        m = np.array([xy[1] - xy[0], xy[2] - xy[0]]).T
        if x1 < x0 or y1 < y0 or abs(np.linalg.det(m)) < 1e-9:
            continue
        gx, gy = np.meshgrid(np.arange(x0, x1 + 1), np.arange(y0, y1 + 1))
        w = np.linalg.solve(m, np.stack([gx.ravel() - xy[0, 0], gy.ravel() - xy[0, 1]]))
        inside = (w[0] >= -.05) & (w[1] >= -.05) & (w.sum(0) <= 1.05)
        px, py = gx.ravel()[inside], gy.ravel()[inside]
        pos[py, px] = p[0] + np.outer(w[0, inside], p[1] - p[0]) + np.outer(w[1, inside], p[2] - p[0])
        covered[py, px] = True
    # Mép đảo UV: lấy theo điểm gần nhất để không hở màu khi lọc ảnh.
    near = ndimage.distance_transform_edt(~covered, return_distances=False, return_indices=True)
    return pos[near[0], near[1]], tri


def ramp(name, row, t):
    """Màu trên một dải của ảnh xe tải; t = 0 tối, 1 sáng."""
    img = np.asarray(Image.open(TRUCK + name + '.png').convert('RGB'))
    line = img[int((row + .5) * img.shape[0] / 8)]
    return line[np.clip((t * (len(line) - 1)).astype(int), 0, len(line) - 1)]


def classes(path):
    rgb = np.asarray(Image.open(path).convert('RGB'))
    hsv = np.asarray(Image.fromarray(rgb).convert('HSV')).astype(float) / 255
    h, s, v = hsv[..., 0] * 360, hsv[..., 1], hsv[..., 2]
    out = np.zeros(v.shape, np.uint8)                  # 0 thân
    out[(s < .8) & (v >= .55)] = 1                     # mảng sáng
    out[v < .45] = 2                                   # tối (lốp, đệm)
    out[(h > 160) & (h < 215) & (s > .5) & (v >= .4)] = 3  # đèn xanh
    return ndimage.median_filter(out, 5)


def load(model):
    texture = CRANE + model + '_mau.jpg'
    kind = classes(texture)
    pos, tri = positions(CRANE + model + '.fbx', kind.shape[0])
    height = tri[..., 2].max()
    # Cao hơn thì sáng hơn, như dải màu của xe tải.
    return kind, pos, np.clip(pos[..., 2] / height, 0, 1), texture


def hue(path):
    return np.asarray(Image.open(path).convert('RGB').convert('HSV'))[..., 0].astype(float) * 360 / 255


def save(model, layers):
    size = layers[0][0].shape[0]
    out = np.zeros((size, size, 3), np.uint8)
    for mask, name, row, t in layers:
        out[mask] = ramp(name, row, np.broadcast_to(t, mask.shape)[mask])
    Image.fromarray(out).save(CRANE + model + '_son.png')
    print(model + '_son.png', size)


BODY, ACCENT, GLASS, WHITE, TYRE, RED = ('truck_yellow', 0), ('truck_orange', 0), ('truck_blue', 4), ('truck_blue', 5), ('truck_blue', 7), ('truck_blue', 2)


def truck():
    kind, pos, up, _ = load('xe_cau_than')
    x, front, h = pos[..., 0], -pos[..., 1], pos[..., 2]    # FBX: mũi xe ở -Y, Z là chiều cao
    body, light, dark, lamp = kind == 0, kind == 1, kind == 2, kind == 3
    box = (front < -.05) & (h > .365)                       # khối chân cần trên thùng
    bumper = (np.abs(front) > .43) & (h < .22)
    glass = light & (h > .37) & (h < .6) & (front > -.01)
    hub = light & (np.minimum(np.hypot(front - .235, h - .112), np.hypot(front + .235, h - .112)) < .075) & (np.abs(x) > .2)
    lamps = light & (np.abs(front) > .43) & (h < .3)
    plate = light & (front < -.05) & (h > .27) & (h <= .365)
    rest = light & ~(glass | hub | lamps | plate)
    save('xe_cau_than', [
        (body, *BODY, .52 + .36 * up), (body & (box | bumper), *ACCENT, .62 + .25 * up),
        (rest, *BODY, .72 + .2 * up), (glass, *GLASS, np.clip(.5 + (h - .37) * 1.8, 0, 1)),
        (hub | lamps, *WHITE, .8), (plate, *WHITE, .45),
        (dark, *TYRE, .35), (lamp, *RED, .9)])


def part(model):
    kind, pos, up, texture = load(model)
    dark = kind == 2
    knob = (kind == 0) & (ndimage.median_filter(hue(texture), 5) < 29)
    save(model, [(~dark, *BODY, .52 + .36 * up), (knob, *ACCENT, .7), (dark, *TYRE, .35)])


if __name__ == '__main__':
    truck()
    part('gau_than')
    part('gau_cang')
