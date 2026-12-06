'use strict';
// 041 — tìm "gadget đèn": cụm vài xe trên bãi 11×11 mà CÓ đèn thì giải được, BỎ đèn (ô trống) thì không giải được (BFS vét cạn).
//   node tools/levelgen/ch2/lightgad.js [số-thử] [seed]
const fs = require('node:fs');
const path = require('node:path');
const lib = require('../lib');
const fast = require('./fast');
const N = 11;
const tries = Number(process.argv[2] || 20000), seed0 = Number(process.argv[3] || 1);
const rng = lib.makeRng(seed0);
const int = (a, b) => a + Math.floor(rng() * (b - a + 1));
const COL = ['pink', 'blue', 'yellow', 'green'];

function candidate() {
  const W = int(5, 6), r0 = int(0, N - W), c0 = int(0, N - W);
  const n = int(6, 9);
  const occ = new Set();
  const cars = [];
  for (let k = 0; k < 60 && cars.length < n; k++) {
    const axis = rng() < 0.5 ? 'h' : 'v';
    const r = r0 + int(0, W - (axis === 'v' ? 2 : 1)), c = c0 + int(0, W - (axis === 'h' ? 2 : 1));
    const cells = [[r, c], [r + (axis === 'v' ? 1 : 0), c + (axis === 'h' ? 1 : 0)]];
    if (cells.some(([a, b]) => occ.has(a + ',' + b))) continue;
    cells.forEach(([a, b]) => occ.add(a + ',' + b));
    cars.push({ axis, r, c, color: COL[int(0, 3)], len: 2, truck: false, mud: 0 });
  }
  let lr, lc;
  for (let k = 0; k < 30; k++) { lr = r0 + int(0, W - 1); lc = c0 + int(0, W - 1); if (!occ.has(lr + ',' + lc)) break; }
  if (occ.has(lr + ',' + lc)) return null;
  // cổng: mỗi xe một cổng đúng màu ở một đầu làn của nó (đầu nào cũng được)
  const gates = new Map();
  for (const car of cars) {
    const dir = rng() < 0.5;
    const key = car.axis === 'h' ? (dir ? 'l' + car.r : 'r' + car.r) : (dir ? 't' + car.c : 'b' + car.c);
    if (gates.has(key)) { if (gates.get(key) !== car.color) return null; } else gates.set(key, car.color);
  }
  return {
    cols: N, rows: N, cars,
    gates: [...gates].map(([k, color]) => ({ side: k[0], i: Number(k.slice(1)), color })),
    cones: [], muds: [], sprays: [], tables: [], paints: [], lights: [{ r: lr, c: lc, phase: int(0, 1) }], splash: false, portals: [], pylons: [],
  };
}

let found = 0, t0 = Date.now(), tested = 0;
const out = [];
for (let t = 0; t < tries; t++) {
  const lv = candidate();
  if (!lv) continue;
  const A = fast.compile(lv);
  const a = fast.solve(A, A.start, 20000);
  if (!a || a.path.length > 14) continue;
  // bỏ đèn
  const lv2 = JSON.parse(JSON.stringify(lv)); lv2.lights = [];
  const B = fast.compile(lv2);
  const b = fast.solve(B, B.start, 60000);
  tested++;
  if (b) continue;
  // b == null: hết ngân sách hoặc vô nghiệm — chỉ nhận khi vét cạn thật: dùng winnable
  const w = fast.winnable(B, B.start, 200000);
  if (w !== false) continue;
  found++;
  out.push({ lv, solution: a.path });
  console.log('found', found, 'cars', lv.cars.length, 'moves', a.path.length, 'trial', t);
  if (found >= 4) break;
}
console.log('tested', tested, 'found', found, 'ms', Date.now() - t0);
fs.writeFileSync(path.resolve(__dirname, '../../../Logs/041-levels/light_gadgets_' + seed0 + '.json'), JSON.stringify(out));
