'use strict';
// 029 — ghép 25 màn (đặt tay + màn sinh tốt nhất trong Logs/029-levels), kiểm bằng luật prototype rồi ghi file.
//   node tools/levelgen/build.js          chỉ kiểm và in bảng
//   node tools/levelgen/build.js --write  ghi vào Resources/Levels và LevelDesign
const fs = require('node:fs');
const path = require('node:path');
const lib = require('./lib');
const { levels: handmade, lessons } = require('./handmade');
const specs = require('./specs');

const ROOT = path.resolve(__dirname, '../..');
const CANDIDATES = path.join(ROOT, 'Logs/029-levels');
const OUTPUTS = ['Assets/_Project/Resources/Levels', 'Assets/_Project/LevelDesign'].map((p) => path.join(ROOT, p));
const IDS = Array.from({ length: 25 }, (_, i) => 101 + i);

// Điểm phạt thấp nhất; bằng nhau thì màn khó lấy bản nhiều bẫy hơn, màn thường lấy bản ít thế hơn.
function best(id) {
  const files = fs.existsSync(CANDIDATES) ? fs.readdirSync(CANDIDATES).filter((f) => f.startsWith(`level_${id}_`)) : [];
  const spec = specs.find((s) => s.id === id);
  const found = files.map((f) => JSON.parse(fs.readFileSync(path.join(CANDIDATES, f), 'utf8')));
  found.sort((a, b) => (a.score.penalty - b.score.penalty)
    || (spec.difficulty === 'normal' ? a.score.states - b.score.states : b.score.trap - a.score.trap));
  return found.length ? found[0] : null;
}

function craneTarget(level) {
  const { L, start } = lib.compile(level);
  let target = -1, fewest = Infinity;
  for (let i = 0; i < level.cars.length; i++) {
    const state = { ...start, cars: start.cars.map((c, k) => (k === i ? { ...c, alive: false } : { ...c })) };
    const result = lib.CW.solve(L, state, lib.MAX_STATES);
    if (result.moves && result.moves.length < fewest) { fewest = result.moves.length; target = i; }
  }
  if (target < 0) throw new Error('Màn ' + level.id + ': không có xe nào cẩu được');
  return target;
}

// Đi đúng các bước dạy: bước chạy xe phải đi được và sau mỗi bước vẫn còn đường thắng.
function checkLesson(level) {
  if (!level.lesson) return;
  const { L, start } = lib.compile(level);
  let state = start;
  for (const [i, step] of level.lesson.steps.entries()) {
    const where = `màn ${level.id} bước ${i}`;
    if (step.action === 'win') break;
    if (step.action === 'move') state = lib.apply(L, state, ['move', step.car, step.sign]);
    else if (step.action === 'rotate') state = lib.apply(L, state, ['rot', step.car, 0]);
    else if (step.action === 'pylon') state = lib.apply(L, state, ['pyl', step.pylon, 0]);
    else if (step.action === 'crane') state = { ...state, cars: state.cars.map((c, k) => (k === step.car ? { ...c, alive: false } : c)) };
    else continue;
    if (!lib.winnable(L, state, lib.MAX_STATES).win) throw new Error(where + ': đi xong thì kẹt');
  }
}

function timeLimit(level) {
  const m = level.minMoves;
  const seconds = level.difficulty === 'super' ? 45 + 10 * m : level.difficulty === 'hard' ? 40 + 9 * m : 40 + 8 * m;
  return Math.round(seconds / 5) * 5;
}

const rows = [];
const built = [];
const missing = [];
for (const id of IDS) {
  let level = handmade.find((l) => l.id === id);
  let score = null;
  if (level) level = JSON.parse(JSON.stringify(level));
  else {
    const found = best(id);
    if (!found) { missing.push(id); continue; }
    level = found.level;
    score = found.score;
    const spec = specs.find((s) => s.id === id);
    level.name = spec.name;
    level.difficulty = spec.difficulty;
    if (lessons[id]) level.lesson = lessons[id](level, id === 107 ? craneTarget(level) : -1);
  }
  if (!lib.isValid(level)) throw new Error('Màn ' + id + ': bố cục sai');
  const solved = lib.solve(level, 60000);
  if (!solved.moves) throw new Error('Màn ' + id + ': không giải được');
  level.minMoves = solved.moves.length;
  level.timeLimit = timeLimit(level);
  checkLesson(level);
  const rate = lib.randomWinRate(level, lib.makeRng(id), 300, 45);
  const trap = score ? score.trap : lib.trapShare(level, solved.moves);
  built.push(level);
  rows.push({
    màn: id - 100, id, khó: level.difficulty, bãi: level.cols + 'x' + level.rows, xe: level.cars.length, nước: level.minMoves,
    'đi bừa %': Math.round(rate * 100), 'bẫy %': Math.round(trap * 100), thế: solved.explored, giây: level.timeLimit,
    phạt: score ? Number(score.penalty.toFixed(1)) : 'tay',
  });
}
console.table(rows);
if (missing.length) console.log('Còn thiếu: ' + missing.join(', '));

if (process.argv.includes('--write')) {
  if (missing.length) throw new Error('Thiếu màn, chưa ghi');
  for (const folder of OUTPUTS) {
    for (const level of built) {
      fs.writeFileSync(path.join(folder, `level_${level.id}.json`), JSON.stringify(lib.toUnity(level), null, 2) + '\n', 'utf8');
    }
    fs.writeFileSync(path.join(folder, 'level_order.json'), JSON.stringify({ ids: built.map((l) => l.id) }, null, 4) + '\n', 'utf8');
  }
  console.log('Đã ghi ' + built.length + ' màn.');
}
