'use strict';
// 029 — yêu cầu cho từng màn được máy sinh (màn dạy cơ chế đặt tay ở handmade.js).
// min = số nước ngắn nhất, win = tỉ lệ thắng khi đi bừa (thấp = nhiều bẫy), cars = số xe.
// Thang đo: Dễ 3–6 nước · Vừa 5–9 · Khó 8–13 · Siêu khó từ 11.
const EASY = { difficulty: 'normal', min: [3, 5], win: [0.4, 0.85] };
const MEDIUM = { difficulty: 'normal', min: [6, 8], win: [0.15, 0.6] };
const HARD = { difficulty: 'hard', min: [9, 12], win: [0, 0.2] };
const SUPER = { difficulty: 'super', min: [12, 17], win: [0, 0.1] };

module.exports = [
  // Hai màn học thứ tự (không tính giờ).
  { id: 102, name: 'Xe chắn xe', ...EASY, min: [3, 3], win: [0.6, 0.95], cols: 4, rows: 5, cars: [3, 3], colors: 3 },
  { id: 103, name: 'Chọn thứ tự', ...EASY, min: [4, 5], cols: 5, rows: 5, cars: [4, 4], colors: 3 },
  // Màn tặng booster: dễ vừa phải, chỉ dùng cơ chế đã học.
  { id: 105, name: 'Băng giá', ...EASY, min: [4, 6], cols: 5, rows: 5, cars: [4, 4], colors: 3, mud: 1, water: 1 },
  { id: 106, name: 'Vũng bùn', ...MEDIUM, min: [5, 7], cols: 5, rows: 5, cars: [5, 5], colors: 3, mud: 1, water: 2, puddle: 1 },
  { id: 107, name: 'Cẩu xe', ...MEDIUM, cols: 5, rows: 6, cars: [5, 6], colors: 4, mud: 1, water: 1 },
  { id: 109, name: 'Xoay và rửa', ...MEDIUM, cols: 5, rows: 5, cars: [5, 5], colors: 3, mud: 2, water: 2, table: 1 },
  { id: 110, name: 'Kẹt bùn', ...HARD, min: [8, 11], cols: 5, rows: 6, cars: [5, 6], colors: 4, mud: 2, water: 2, table: 1, puddle: 1 },
  { id: 111, name: 'Giải hộ', ...EASY, min: [4, 6], cols: 5, rows: 5, cars: [4, 5], colors: 3, table: 1 },
  { id: 113, name: 'Đèn và bàn xoay', ...MEDIUM, cols: 5, rows: 6, cars: [5, 6], colors: 4, light: 2, table: 1 },
  { id: 114, name: 'Chờ đèn', ...MEDIUM, cols: 5, rows: 6, cars: [5, 6], colors: 4, light: 2, mud: 2, water: 2 },
  { id: 115, name: 'Giờ cao điểm', ...SUPER, min: [11, 15], cols: 5, rows: 6, cars: [5, 7], colors: 4, light: 1, table: 1, mud: 2, water: 2 },
  { id: 117, name: 'Tải và bùn', ...MEDIUM, cols: 5, rows: 6, cars: [5, 6], colors: 4, truck: 1, mud: 2, water: 2 },
  { id: 118, name: 'Dồn toa', ...HARD, cols: 5, rows: 6, cars: [6, 6], colors: 4, truck: 1, table: 1 },
  { id: 120, name: 'Ngã tư lớn', ...SUPER, min: [11, 15], cols: 5, rows: 6, cars: [5, 7], colors: 4, truck: 1, light: 1, table: 1 },
  { id: 121, name: 'Đường tắt', ...EASY, min: [4, 6], cols: 5, rows: 5, cars: [4, 4], colors: 3, portal: 1 },
  { id: 123, name: 'Trụ và cổng', ...MEDIUM, cols: 5, rows: 6, cars: [4, 5], colors: 3, portal: 1, pylon: 1 },
  { id: 124, name: 'Mê cung nước', ...HARD, cols: 5, rows: 6, cars: [5, 6], colors: 4, portal: 1, table: 1, mud: 2, water: 2 },
  { id: 125, name: 'Đại tiệc rửa xe', ...SUPER, min: [13, 17], cols: 5, rows: 6, cars: [5, 7], colors: 4, truck: 1, light: 1, table: 1, mud: 1, water: 2 },
];
