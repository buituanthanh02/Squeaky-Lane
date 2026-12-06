'use strict';
// In bãi + kiểm lại lời giải bằng luật prototype (logic.js), độc lập với fast.js.
//   node tools/levelgen/ch2/show2.js 242      (đọc file màn trong Resources/Levels + Logs/041-levels/mega2_solutions.json)
const fs = require('node:fs');
const path = require('node:path');
const lib = require('../lib');
const ROOT = path.resolve(__dirname, '../../..');
const id = process.argv[2];
const d = JSON.parse(fs.readFileSync(path.join(ROOT, `Assets/_Project/Resources/Levels/level_${id}.json`), 'utf8'));
const sol = JSON.parse(fs.readFileSync(path.join(ROOT, 'Logs/041-levels/mega2_solutions.json'), 'utf8'))[id];
const g = Array.from({ length: d.rows }, () => Array(d.cols).fill(' .'));
const sym = (i) => (i < 26 ? String.fromCharCode(65 + i) : String.fromCharCode(97 + i - 26));
d.cars.forEach((c, i) => { for (let k = 0; k < c.len; k++) g[c.r + (c.axis === 'v' ? k : 0)][c.c + (c.axis === 'h' ? k : 0)] = ' ' + sym(i); });
d.lights.forEach((l) => { g[l.r][l.c] = ' *'; });
d.tables.forEach((t) => { for (let a = 0; a < 2; a++) for (let b = 0; b < 2; b++) if (g[t.r + a][t.c + b] === ' .') g[t.r + a][t.c + b] = ' ~'; });
console.log(g.map((r) => r.join('')).join('\n'));
console.log(d.cars.map((c, i) => sym(i) + ':' + c.color[0] + c.axis + (c.truck ? 'T' : '')).join(' '));
console.log('gates', d.gates.map((x) => x.side + x.i + '=' + x.color).join(' '));
console.log('portals', JSON.stringify(d.portals), 'tables', JSON.stringify(d.tables), 'lights', JSON.stringify(d.lights));
const { L, start } = lib.compile(d);
let st = start, ok = true;
for (const m of sol) {
  const kind = m[0] === 0 ? 'move' : m[0] === 1 ? 'rot' : 'pyl';
  try { st = lib.apply(L, st, [kind, m[1], m[2]]); } catch (e) { console.log('LỖI nước', JSON.stringify(m), e.message); ok = false; break; }
}
console.log('phát lại bằng logic.js:', ok && lib.CW.isWin(st) ? 'THẮNG sau ' + sol.length + ' nước' : 'KHÔNG thắng');
const extra = sol.filter((m) => m[0] !== 0 || false);
console.log('nước đặc biệt:', JSON.stringify(sol.filter((m) => m[0] !== 0)), ' xe tải/đẩy/dịch chuyển/đèn xem flags trong fast.js');
