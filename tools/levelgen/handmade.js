'use strict';
// 029 — màn đặt tay: màn đầu và các màn giới thiệu cơ chế (rất dễ), kèm lời dạy ngay trên màn.
// Màn do máy sinh chỉ lấy lời dạy ở `lessons` bên dưới.
const car = (axis, r, c, color, extra = {}) => ({ axis, r, c, color, len: 2, truck: false, mud: 0, ...extra });
const gate = (side, i, color) => ({ side, i, color });
const move = (car, sign, text, focus, input) => ({ action: 'move', text, car, sign, ...(input ? { input } : {}), focus });
const next = (text, focus) => ({ action: 'next', text, focus });
const win = (text, focus) => ({ action: 'win', text, ...(focus ? { focus } : {}) });
const lesson = (key, order, teaches, steps) => ({ key, order, teaches, steps });
const base = (id, name, cols, rows) => ({ id, name, difficulty: 'normal', cols, rows, gates: [], cars: [] });

const levels = [
  {
    ...base(101, 'Chạm cho xe chạy', 5, 5),
    gates: [gate('l', 3, 'green'), gate('b', 3, 'yellow')],
    cars: [car('h', 3, 1, 'green'), car('v', 1, 3, 'yellow')],
    lesson: lesson('l101', 1, ['always'], [
      move(0, 1, 'Chạm đầu nào, xe chạy về đầu đó', ['car:0'], 'tap'),
      move(1, -1, 'Hoặc vuốt xe theo hướng muốn đi', ['car:1'], 'swipe'),
      next('Xe chỉ ra được cổng cùng màu', ['car:0', 'car:1', 'gate:l,3', 'gate:b,3']),
      win('Đưa hết xe ra cổng là thắng!'),
    ]),
  },
  {
    // Cổng nước rửa rồi đẩy xe ngược lại; xe xanh đang chắn lối về cổng hồng nên phải dọn.
    ...base(104, 'Bồn rửa đầu tiên', 5, 5),
    gates: [gate('l', 2, 'pink'), gate('r', 2, 'water'), gate('t', 0, 'blue')],
    cars: [car('h', 2, 1, 'pink', { mud: 1 }), car('v', 1, 0, 'blue')],
    lesson: lesson('l104', 4, ['mud', 'water'], [
      next('Từ màn này có đồng hồ. Hết giờ là thua', ['clock']),
      next('Xe dính bùn không ra được cổng màu', ['car:0', 'gate:l,2']),
      move(0, 1, 'Chạy vào cổng nước để rửa', ['car:0', 'gate:r,2']),
      move(1, -1, 'Cho xe xanh tránh đường', ['car:1', 'gate:t,0']),
      win('Sạch rồi: ra cổng cùng màu', ['car:0', 'gate:l,2']),
    ]),
  },
  {
    ...base(108, 'Bàn xoay', 5, 5),
    gates: [gate('t', 3, 'yellow'), gate('l', 0, 'blue')],
    cars: [car('h', 2, 2, 'yellow'), car('h', 0, 2, 'blue')],
    tables: [{ r: 2, c: 2 }],
    lesson: lesson('l108', 8, ['table'], [
      { action: 'rotate', text: 'Xe nằm trọn trên bàn: bấm nút xoay', car: 0, focus: ['table:0'] },
      win('Xoay xong, cho xe ra cổng', ['car:0', 'gate:t,3']),
    ]),
  },
  {
    ...base(112, 'Đèn giao thông', 5, 5),
    gates: [gate('r', 1, 'blue'), gate('t', 0, 'green')],
    cars: [car('h', 1, 0, 'blue'), car('v', 3, 0, 'green')],
    lights: [{ r: 1, c: 2, phase: 1 }],
    lesson: lesson('l112', 12, ['light'], [
      next('Đèn đỏ chặn đường, đèn xanh cho qua', ['car:0', 'cell:1,2']),
      move(1, -1, 'Mỗi lượt đi, đèn đổi màu', ['car:1', 'cell:1,2']),
      win('Đèn xanh rồi: cho xe qua', ['car:0', 'cell:1,2']),
    ]),
  },
  {
    ...base(116, 'Xe tải húc', 5, 5),
    gates: [gate('r', 2, 'blue'), gate('t', 4, 'pink')],
    cars: [car('h', 2, 0, 'blue', { len: 3, truck: true }), car('v', 1, 3, 'pink')],
    lesson: lesson('l116', 16, ['truck'], [
      move(0, 1, 'Xe tải đẩy xe phía trước đi 1 ô', ['car:0', 'car:1']),
      win('Giờ cho cả hai xe ra cổng', ['car:1', 'gate:t,4']),
    ]),
  },
  {
    ...base(119, 'Cổng trên tường', 5, 5),
    gates: [gate('l', 3, 'blue'), gate('b', 2, 'pink')],
    cars: [car('h', 1, 1, 'blue'), car('v', 2, 2, 'pink')],
    portals: [{ a: { r: 1, c: 0, side: 'W' }, b: { r: 3, c: 4, side: 'E' } }],
    lesson: lesson('l119', 19, ['portal'], [
      next('Hai cổng cùng màu trên tường thông với nhau', ['cell:1,0', 'cell:3,4']),
      move(1, 1, 'Dọn đường ở hàng cổng bên kia', ['car:1', 'gate:b,2']),
      move(0, -1, 'Chui vào cổng này, trồi ra ở cổng kia', ['car:0', 'cell:1,0', 'cell:3,4']),
    ]),
  },
  {
    ...base(122, 'Trụ xoay', 5, 5),
    gates: [gate('t', 3, 'pink')],
    cars: [car('h', 1, 0, 'pink')],
    pylons: [{ r: 1, c: 2, o: 'h', fixed: false, to: [{ r: 4, c: 3, side: 'S' }, { r: 4, c: 0, side: 'S' }] }],
    lesson: lesson('l122', 22, ['pylon'], [
      { action: 'pylon', text: 'Chạm trụ để xoay cổng dịch chuyển', pylon: 0, focus: ['pylon:0'] },
      win('Cổng quay về phía xe: chạy vào!', ['car:0', 'pylon:0']),
    ]),
  },
];

// extra: vật bị booster tác động cũng được khoét sáng (đóng băng → đồng hồ) để người mới thấy nút và kết quả liên quan nhau.
const booster = (kind, text, extra = []) => ({ action: 'booster', booster: kind, text, focus: ['booster:' + kind, ...extra] });

// Lời dạy gắn vào màn do máy sinh; nhận màn (và xe cần cẩu) để chỉ đúng chỗ.
const lessons = {
  102: () => lesson('l102', 2, ['always'], [
    next('Đi nhầm? Bấm Hoàn tác để lùi một nước', ['undo']),
    { action: 'pinch', text: 'Dùng 2 ngón để phóng to, thu nhỏ' },
    win('Chọn thứ tự cho khéo'),
  ]),
  105: () => lesson('l105', 5, ['booster'], [
    booster('freeze', 'Chạm để đóng băng đồng hồ', ['clock']),
    win('Đồng hồ đứng yên 10 giây. Dọn bãi thôi!', ['clock']),
  ]),
  106: (level) => lesson('l106', 6, ['puddle'], [
    next('Vũng bùn làm bẩn xe chạy qua', ['cell:' + level.muds[0].r + ',' + level.muds[0].c]),
    win('Bẩn thì phải rửa mới ra được'),
  ]),
  107: (level, target) => lesson('l107', 7, ['booster'], [
    booster('crane', 'Chạm vào Xe cẩu'),
    { action: 'crane', text: 'Chọn chiếc xe này để cẩu đi', car: target, focus: ['car:' + target] },
  ]),
  111: () => lesson('l111', 11, ['booster'], [
    booster('solve', 'Bí quá? Để máy đi giúp 3 nước'),
  ]),
};

module.exports = { levels, lessons };
