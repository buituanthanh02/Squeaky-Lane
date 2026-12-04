'use strict';
// 041 vòng 2 — xếp bộ chương 2: ghi 5 màn đệm mới, sửa 217 và 220, viết thứ tự. Không đụng các màn còn lại.
//   node tools/levelgen/ch2/compose.js          chỉ kiểm và in bảng
//   node tools/levelgen/ch2/compose.js --write
const fs = require('node:fs');
const path = require('node:path');
const lib = require('../lib');
const fast = require('./fast');
const gen = require('./gen');
const specs = require('./specs');
const { trace } = require('./lessons');

const ROOT = path.resolve(__dirname, '../../..');
const RUNTIME = path.join(ROOT, 'Assets/_Project/Resources/Levels');
const DESIGN = path.join(ROOT, 'Assets/_Project/LevelDesign');
const WRITE = process.argv.includes('--write');

// Mỗi chặng: rất dễ → tăng dần → màn nền có công thức → màn khó.
const ORDER = [
  201, 202, 203, 204, 226, // nước: tới "rửa trước đã"
  205, 206, 227, 220, 212, // bàn xoay: đổi làn, bến (220), khó (212)
  209, 210, 211, 231, // đèn: làm cọc, xoay đổi đèn, đỗ đúng nhịp, khó (231)
  213, 214, 228, 215, 229, 217, // xe tải: bậc thang, khó (217)
  230, // siêu khó trên bến xoay
  216, 218, 222, 223, // cổng dịch chuyển, khó (223)
];

const read = (id) => JSON.parse(fs.readFileSync(path.join(RUNTIME, `level_${id}.json`), 'utf8'));
const seconds = (level) => {
  const m = level.minMoves;
  return Math.round((level.difficulty === 'super' ? 120 + 12 * m : level.difficulty === 'hard' ? 80 + 11 * m : 40 + 8 * m) / 5) * 5;
};

function check(level) {
  if (!lib.isValid(level)) throw new Error(level.id + ': bố cục sai');
  const solved = lib.solve(level, 300000);
  if (!solved.moves) throw new Error(level.id + ': logic.js không giải được');
  const L = fast.compile(level);
  const mine = fast.solve(L, L.start, 300000);
  if (!mine || mine.path.length !== solved.moves.length) throw new Error(level.id + ': hai bộ luật lệch');
  return { L, path: mine.path, explored: solved.explored };
}

function fresh(id) {
  const spec = specs.find((s) => 200 + s.n === id);
  const files = fs.readdirSync(gen.OUT).filter((f) => f.startsWith(`level_${id}_`) && f.endsWith('.json'));
  const found = files.map((f) => JSON.parse(fs.readFileSync(path.join(gen.OUT, f), 'utf8'))).sort((a, b) => a.score.penalty - b.score.penalty || b.score.length - a.score.length)[0];
  if (!found) return null;
  const level = found.level;
  Object.assign(level, { id, name: spec.name, difficulty: spec.difficulty });
  level.gates = level.gates.filter((g) => g.color === 'water' || level.cars.some((c) => c.color === g.color));
  level.minMoves = lib.solve(level, 300000).moves.length;
  level.timeLimit = seconds(level);
  return { level: lib.toUnity(level), penalty: found.score.penalty };
}

const out = new Map(), rows = [], missing = [];
for (const [index, id] of ORDER.entries()) {
  let level, penalty = '';
  if (id >= 226) {
    const made = fresh(id);
    if (!made) { missing.push(id); continue; }
    ({ level, penalty } = made);
    penalty = Number(penalty.toFixed(1));
    out.set(id, level);
  } else {
    level = read(id);
    if (id === 217 && level.tables.length) {
      // Lời giải không dùng bàn xoay: bỏ để người chơi khỏi tưởng phải dùng.
      const before = level.minMoves;
      level.tables = [];
      if (check(level).path.length !== before) throw new Error('217: bỏ bàn làm đổi số nước');
      out.set(id, level);
    }
    if (id === 220 && level.difficulty !== 'normal') {
      // Người làm chơi thấy đây là màn nền tốt, không phải siêu khó.
      Object.assign(level, { name: 'Bến xoay', difficulty: 'normal' });
      out.set(id, level);
    }
  }
  const { L, path: route, explored } = check(level);
  if (level.minMoves !== route.length) throw new Error(id + ': minMoves sai');
  const info = gen.analyse(level, L, route);
  rows.push({
    màn: '2-' + (index + 1), id, tên: level.name, khó: level.difficulty, bãi: level.cols + 'x' + level.rows, xe: level.cars.length,
    nước: route.length, bậc: trace(L, route).deepest, 'đi bừa %': Math.round(lib.randomWinRate(level, lib.makeRng(id), 100, 60) * 100),
    thế: explored, 'cơ chế dùng': Object.entries(info.used).filter(([, v]) => v).map(([k, v]) => `${k}×${v}`).join(' '), phạt: penalty,
  });
}
console.table(rows);
if (missing.length) console.log('Còn thiếu: ' + missing.join(', '));
if (WRITE) {
  if (missing.length) throw new Error('Thiếu màn, chưa ghi');
  for (const [id, level] of out) {
    for (const folder of [RUNTIME, DESIGN]) fs.writeFileSync(path.join(folder, `level_${id}.json`), JSON.stringify(level, null, 2) + '\n', 'utf8');
  }
  fs.writeFileSync(path.join(RUNTIME, 'chapter2_order.json'), JSON.stringify({ ids: ORDER }, null, 4) + '\n', 'utf8');
  console.log(`Đã ghi ${out.size} màn và thứ tự ${ORDER.length} màn.`);
}
