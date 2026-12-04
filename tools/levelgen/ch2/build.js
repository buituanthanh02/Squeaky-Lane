'use strict';
// 041 — chọn bản tốt nhất của mỗi màn, giải lại bằng luật prototype (logic.js) rồi ghi file chương 2.
//   node tools/levelgen/ch2/build.js          chỉ kiểm và in bảng
//   node tools/levelgen/ch2/build.js --write  ghi vào Resources/Levels và LevelDesign
const fs = require('node:fs');
const path = require('node:path');
const lib = require('../lib');
const fast = require('./fast');
const gen = require('./gen');
const specs = require('./specs');

const ROOT = path.resolve(__dirname, '../../..');
const OUTPUTS = ['Assets/_Project/Resources/Levels', 'Assets/_Project/LevelDesign'].map((p) => path.join(ROOT, p));
const COUNT = 25;
const STAND_IN = { 20: 12, 25: 7 };
const borrowed = [];

function candidates(n) {
  return fs.readdirSync(gen.OUT).filter((f) => f.startsWith(`level_${200 + n}_`) && f.endsWith('.json'))
    .map((f) => JSON.parse(fs.readFileSync(path.join(gen.OUT, f), 'utf8')))
    .sort((a, b) => a.score.rank - b.score.rank);
}

function timeLimit(level) {
  const m = level.minMoves;
  const seconds = level.difficulty === 'super' ? 120 + 12 * m : level.difficulty === 'hard' ? 80 + 11 * m : 40 + 8 * m;
  return Math.round(seconds / 5) * 5;
}

const rows = [], built = [], missing = [];
for (let n = 1; n <= COUNT; n++) {
  const spec = specs.find((s) => s.n === n);
  // --tam: màn chưa sinh xong thì mượn bản hạng hai của một màn khó khác để người làm chơi trước.
  let found = candidates(n)[0];
  if (!found && process.argv.includes('--tam') && STAND_IN[n]) {
    found = candidates(STAND_IN[n])[1];
    borrowed.push(n);
  }
  if (!found) { missing.push(n); continue; }
  const level = found.level;
  Object.assign(level, { id: 200 + n, name: spec.name, difficulty: spec.difficulty });
  // Chỉ giữ cổng có ích: cổng màu không còn xe nào thì bỏ.
  level.gates = level.gates.filter((g) => g.color === 'water' || level.cars.some((c) => c.color === g.color));
  if (!lib.isValid(level)) throw new Error(`2-${n}: bố cục sai`);
  const solved = lib.solve(level, 300000);
  if (!solved.moves) throw new Error(`2-${n}: logic.js không giải được`);
  const L = fast.compile(level);
  const mine = fast.solve(L, L.start, 300000);
  if (!mine || mine.path.length !== solved.moves.length) throw new Error(`2-${n}: hai bộ luật lệch số nước`);
  level.minMoves = solved.moves.length;
  level.timeLimit = timeLimit(level);
  built.push(level);
  const info = gen.analyse(level, L, mine.path);
  const used = Object.entries(info.used).filter(([, v]) => v).map(([k, v]) => `${k}×${v}`).join(' ');
  const funnel = fast.funnel(L, L.start, 4, 200000);
  rows.push({
    màn: '2-' + n, khó: level.difficulty, bãi: level.cols + 'x' + level.rows, xe: level.cars.length, nước: level.minMoves,
    'ra ngay': found.score.open, phễu: funnel.widths.join('/') + (funnel.complete ? '' : '+'),
    'đi bừa %': Math.round(lib.randomWinRate(level, lib.makeRng(level.id), 100, 60) * 100),
    thế: solved.explored, giây: level.timeLimit, 'cơ chế dùng': used, phạt: Number(found.score.penalty.toFixed(1)),
  });
}
console.table(rows);
if (borrowed.length) console.log('Mượn tạm: ' + borrowed.map((n) => '2-' + n).join(', '));
if (missing.length) console.log('Còn thiếu: ' + missing.map((n) => '2-' + n).join(', '));

if (process.argv.includes('--write')) {
  // Từ vòng 2, bộ chương 2 được xếp tay bằng compose.js; ghi lại cả bộ từ Logs sẽ đè các màn người làm đã chơi và giữ.
  throw new Error('Đã khóa: dùng compose.js (xem phiếu 041).');
  if (missing.length) throw new Error('Thiếu màn, chưa ghi');
  for (const folder of OUTPUTS) {
    for (const level of built) fs.writeFileSync(path.join(folder, `level_${level.id}.json`), JSON.stringify(lib.toUnity(level), null, 2) + '\n', 'utf8');
  }
  fs.writeFileSync(path.join(OUTPUTS[0], 'chapter2_order.json'), JSON.stringify({ ids: built.map((l) => l.id) }, null, 4) + '\n', 'utf8');
  console.log('Đã ghi ' + built.length + ' màn.');
}
