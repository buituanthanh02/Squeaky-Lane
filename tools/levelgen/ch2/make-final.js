'use strict';
// 041 vòng 8 — chọn bản tốt nhất của màn 233, 234 (màn 26, 27 của dãy), giải lại bằng logic.js, in bãi, ghi file.
//   node tools/levelgen/ch2/make-final.js [--write]
const fs = require('node:fs');
const path = require('node:path');
const lib = require('../lib');
const fast = require('./fast');
const gen = require('./gen');
const specs = require('./specs');
const ROOT = path.resolve(__dirname, '../../..');
const FOLDERS = ['Assets/_Project/Resources/Levels', 'Assets/_Project/LevelDesign'].map((p) => path.join(ROOT, p));
for (const id of [233, 234]) {
  const spec = specs.find((s) => 200 + s.n === id);
  const files = fs.readdirSync(gen.OUT).filter((f) => f.startsWith(`level_${id}_`));
  const found = files.map((f) => JSON.parse(fs.readFileSync(path.join(gen.OUT, f), 'utf8'))).sort((a, b) => a.score.penalty - b.score.penalty)[0];
  const level = found.level;
  Object.assign(level, { id, name: spec.name, difficulty: spec.difficulty });
  level.gates = level.gates.filter((g) => g.color === 'water' || level.cars.some((c) => c.color === g.color));
  if (!lib.isValid(level)) throw new Error(id + ': bố cục sai');
  const solved = lib.solve(level, 300000);
  if (!solved.moves) throw new Error(id + ': logic.js không giải được');
  const L = fast.compile(level);
  const mine = fast.solve(L, L.start, 300000);
  if (!mine || mine.path.length !== solved.moves.length) throw new Error(id + ': hai bộ luật lệch');
  level.minMoves = solved.moves.length;
  level.timeLimit = Math.round((level.difficulty === 'super' ? 120 + 12 * level.minMoves : 80 + 11 * level.minMoves) / 5) * 5;
  const info = gen.analyse(level, L, mine.path);
  const g = Array.from({ length: level.rows }, () => Array(level.cols).fill(' .'));
  level.cars.forEach((c, i) => { for (let k = 0; k < c.len; k++) g[c.r + (c.axis === 'v' ? k : 0)][c.c + (c.axis === 'h' ? k : 0)] = ' ' + String.fromCharCode(65 + i); });
  level.lights.forEach((l) => { g[l.r][l.c] = ' *'; });
  level.tables.forEach((t) => { for (let a = 0; a < 2; a++) for (let b = 0; b < 2; b++) if (g[t.r + a][t.c + b] === ' .') g[t.r + a][t.c + b] = ' ~'; });
  console.log(`== ${id} ${level.name} ${level.cols}x${level.rows} ${level.cars.length} xe ${level.minMoves} nước, phạt ${found.score.penalty}, đi bừa ${Math.round(lib.randomWinRate(level, lib.makeRng(id), 100, 60) * 100)}%`);
  console.log(g.map((r) => r.join('')).join('\n'));
  console.log(level.cars.map((c, i) => String.fromCharCode(65 + i) + ':' + c.color + c.axis + (c.truck ? 'T' : '') + (c.mud ? 'M' : '')).join(' '));
  console.log('gates', level.gates.map((x) => x.side + x.i + '=' + x.color).join(' '), '| portals', JSON.stringify(level.portals));
  console.log('cơ chế dùng', JSON.stringify(info.used));
  if (process.argv.includes('--write')) for (const f of FOLDERS) fs.writeFileSync(path.join(f, `level_${id}.json`), JSON.stringify(lib.toUnity(level), null, 2) + '\n', 'utf8');
}
