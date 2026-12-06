'use strict';
// 041 — yêu cầu cho 25 màn chương 2 (id 201–225, hiện trong game là 2-1 … 2-25).
//
// cars      số xe [ít, nhiều]            moves   số nước ngắn nhất [ít, nhiều]
// open      tối đa số xe ra được ngay ở thế đầu
// widths    tối đa số TẬP xe có thể là 1, 2, 3, 4 xe ra đầu tiên (nhỏ = ít cách giải, phải gỡ đúng thứ tự)
// outside   xe ra ở nửa sau phải nằm sâu hơn xe ra ở nửa đầu ít nhất bấy nhiêu ô (khai thông từ ngoài vào)
// extra     số nước KHÔNG đưa xe ra (đỗ, rửa, chỉnh) ít nhất
// states    bộ giải phải duyệt ít nhất chừng này thế: ít hơn thì đi bừa cũng ra
// late      cơ chế "kết" (đẩy / xoay / dịch chuyển) chỉ được dùng lần đầu sau khi đã có bấy nhiêu xe ra
// need      lời giải ngắn nhất phải dùng ít nhất: rotate, push, tele, wash, red (bị đèn đỏ chặn), pyl, puddle
const easy = (o) => ({ difficulty: 'normal', open: 3, ...o });
const medium = (o) => ({ difficulty: 'normal', open: 2, widths: [3, 5, 8, 12], extra: 3, states: 600, ...o });
const hard = (o) => ({ difficulty: 'hard', open: 1, widths: [2, 3, 4, 6], outside: 0.35, extra: 5, states: 2500, ...o });
const superHard = (o) => ({ difficulty: 'super', open: 1, widths: [2, 3, 4, 6], outside: 0.45, extra: 8, states: 12000, ...o });

const lessons = require('./lessons');

module.exports = [
  // Chặng A — nền: vật chặn, thứ tự, nước và bùn.
  easy({ n: 1, name: 'Lấy xe làm cọc', cols: 5, rows: 5, cars: [3, 3], colors: 3, moves: [3, 4], open: 1 }),
  easy({ n: 2, name: 'Ai đi trước', cols: 5, rows: 5, cars: [4, 5], colors: 3, moves: [5, 6], open: 1 }),
  easy({ n: 3, name: 'Rửa rồi mới về', cols: 5, rows: 5, cars: [3, 4], colors: 3, moves: [4, 6], mud: 1, water: 1, need: { wash: 1 } }),
  easy({ n: 4, name: 'Xe hứng bùn', cols: 5, rows: 5, cars: [4, 4], colors: 3, moves: [4, 6], water: 1, puddle: 1, need: { puddle: 1, wash: 1 } }),
  easy({ n: 5, name: 'Xoay một cái', cols: 5, rows: 5, cars: [3, 4], colors: 3, moves: [4, 6], table: 1, need: { rotate: 1 } }),
  medium({ n: 6, name: 'Xoay để đi rửa', cols: 5, rows: 6, cars: [5, 6], colors: 4, moves: [7, 9], table: 1, mud: 1, water: 1, need: { rotate: 1, wash: 1 } }),
  hard({ n: 7, name: 'Bóc vỏ hành', cols: 6, rows: 6, cars: [8, 9], colors: 5, moves: [10, 15] }),

  // Chặng B — đèn: mọi thao tác đều là một lượt, nên cơ chế này mở cơ chế kia.
  easy({ n: 8, name: 'Thở một chút', cols: 5, rows: 5, cars: [4, 5], colors: 4, moves: [4, 5], mud: 1, water: 1 }),
  easy({ n: 9, name: 'Đèn làm cọc', cols: 5, rows: 5, cars: [3, 4], colors: 3, moves: [4, 6], light: 1, need: { red: 1 } }),
  easy({ n: 10, name: 'Xoay đổi đèn', cols: 5, rows: 5, cars: [3, 4], colors: 3, moves: [5, 7], light: 1, table: 1, need: { rotate: 1 } }),
  medium({ n: 11, name: 'Đỗ đúng nhịp', cols: 5, rows: 6, cars: [5, 6], colors: 4, moves: [7, 10], light: 2, table: 1, need: { rotate: 1, red: 1 } }),
  hard({ n: 12, name: 'Mở cửa ngoài', cols: 6, rows: 6, cars: [8, 10], colors: 5, moves: [12, 18], table: 1, mud: 2, water: 2, late: 1, need: { rotate: 1, wash: 1 } }),

  // Chặng C — xe tải: chỉ đẩy được khi phía sau đã trống.
  easy({ n: 13, name: 'Cú húc đầu tiên', cols: 5, rows: 5, cars: [3, 4], colors: 3, moves: [4, 6], truck: 1, need: { push: 1 } }),
  easy({ n: 14, name: 'Húc lên bàn xoay', cols: 5, rows: 5, cars: [4, 4], colors: 3, moves: [5, 7], truck: 1, table: 1, need: { push: 1, rotate: 1 } }),
  medium({ n: 15, name: 'Có chỗ mới đẩy', cols: 6, rows: 6, cars: [6, 7], colors: 4, moves: [8, 11], truck: 1, mud: 1, water: 1, late: 1, need: { push: 1 } }),
  easy({ n: 16, name: 'Đi cửa sau', cols: 5, rows: 5, cars: [3, 4], colors: 3, moves: [4, 6], portal: 1, need: { tele: 1 } }),
  hard({ n: 17, name: 'Bãi tải chật', cols: 6, rows: 7, cars: [10, 11], colors: 5, moves: [14, 22], truck: 1, table: 1, late: 2, need: { push: 1 } }),

  // Chặng D — cổng tường, trụ xoay và hai màn đỉnh.
  easy({ n: 18, name: 'Dọn cửa ra', cols: 5, rows: 6, cars: [4, 5], colors: 4, moves: [5, 7], portal: 1, mud: 1, water: 1, need: { tele: 1 } }),
  easy({ n: 19, name: 'Chọn cửa', cols: 5, rows: 5, cars: [3, 4], colors: 3, moves: [4, 6], pylon: 1, need: { pyl: 1, tele: 1 } }),
  superHard({ n: 20, name: 'Kẹt giờ tan tầm', from: 12, cols: 6, rows: 7, cars: [11, 12], colors: 6, moves: [16, 28], truck: 1, table: 1, mud: 2, water: 2, late: 3, need: { push: 1, rotate: 1 } }),
  easy({ n: 21, name: 'Xả hơi', cols: 5, rows: 5, cars: [4, 5], colors: 4, moves: [4, 6], truck: 1, need: { push: 1 } }),
  medium({ n: 22, name: 'Hai đường vòng', cols: 6, rows: 6, cars: [6, 7], colors: 4, moves: [8, 11], portal: 1, table: 1, mud: 1, water: 1, need: { tele: 1, rotate: 1 } }),
  hard({ n: 23, name: 'Cổng bị chiếm', cols: 6, rows: 7, cars: [9, 11], colors: 5, moves: [13, 20], portal: 1, light: 1, late: 2, need: { tele: 1 } }),
  easy({ n: 24, name: 'Lấy đà', cols: 5, rows: 6, cars: [5, 5], colors: 4, moves: [5, 7], table: 1, light: 1, need: { rotate: 1 } }),
  superHard({ n: 25, name: 'Đại bãi', from: 20, cols: 7, rows: 7, cars: [13, 14], colors: 6, moves: [24, 44], truck: 1, table: 1, max: 280000, mud: 2, water: 2, late: 3, need: { push: 1, rotate: 1 } }),

  // Vòng 2 (04/12): màn đệm theo góp ý. Số 26–30 là mã file (id 226–230), vị trí trong game do compose.js xếp.
  easy({ n: 26, name: 'Rửa trước đã', cols: 5, rows: 5, cars: [5, 6], colors: 3, moves: [7, 10], mud: 2, water: 2, need: { wash: 2 }, check: lessons.washFirst }),
  easy({ n: 27, name: 'Xoay hai lần', cols: 5, rows: 5, cars: [3, 4], colors: 3, moves: [5, 8], table: 1, mud: 1, water: 1, open: 2, need: { rotate: 2, wash: 1 }, check: lessons.laneShift }),
  easy({ n: 28, name: 'Hai bậc thang', cols: 5, rows: 6, cars: [5, 5], colors: 4, moves: [7, 9], truck: 1, open: 2, need: { push: 1 }, check: lessons.stairs(2) }),
  easy({ n: 29, name: 'Ba bậc thang', long: true, cols: 6, rows: 6, cars: [6, 7], colors: 4, moves: [9, 13], truck: 1, open: 1, need: { push: 1 }, check: lessons.stairs(3) }),
  // Siêu khó: bỏ xe tải (5 lượt sinh không ra cú húc nào), ghép đèn quanh bệ của 220.
  superHard({ n: 30, name: 'Bến xoay trung tâm', base: 220, lockTable: true, outside: 0, states: 8000, extra: 7, cols: 6, rows: 7, cars: [10, 11], colors: 5, moves: [20, 34], light: 1, table: 1, mud: 2, water: 1, open: 2, widths: [2, 3, 5, 7], max: 200000, need: { rotate: 3, wash: 2, red: 1 }, check: lessons.platform }),
  // Chặng đèn cần một màn khó trước khi sang xe tải. Không bàn xoay.
  hard({ n: 31, name: 'Nhịp đèn', long: true, cols: 6, rows: 6, cars: [7, 8], colors: 5, moves: [11, 18], light: 2, mud: 1, water: 1, open: 2, widths: [2, 3, 5, 8], outside: 0, extra: 4, need: { red: 2, wash: 1 } }),

  // Vòng 8 (07/12): màn 26, 27 của dãy — khó hơn nhưng bãi vừa (7×7), mỗi màn chỉ 2 cơ chế, không bùn/nước cho đỡ rối.
  hard({ n: 33, name: 'Đèn trên bệ xoay', cols: 6, rows: 7, cars: [9, 11], colors: 5, moves: [14, 22], light: 1, table: 1, open: 1, widths: [2, 3, 5, 8], outside: 0, extra: 5, states: 3000, need: { rotate: 1, red: 1 } }),
  superHard({ n: 34, name: 'Húc qua cổng', cols: 6, rows: 7, cars: [10, 12], colors: 6, moves: [16, 26], truck: 1, portal: 1, late: 2, states: 5000, extra: 5, outside: 0.2, need: { push: 1, tele: 1 } }),
];
