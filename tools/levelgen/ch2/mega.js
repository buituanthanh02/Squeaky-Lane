'use strict';
// 041 — màn siêu khó bãi lớn (11×11, ~40 xe), cùng cơ chế sẵn có. Dựng NGƯỢC để chắc chắn giải được:
// đặt xe theo thứ tự "ra sau cùng trước", mỗi xe lúc đặt phải có đường ra thông tới cổng của nó
// (chỉ bị xe đặt SAU chắn, mà xe đặt sau sẽ ra trước). Rồi phát lại lời giải bằng luật nhanh để kiểm.
//   node tools/levelgen/ch2/mega.js            in bảng
//   node tools/levelgen/ch2/mega.js --write    ghi vào game (cuối level_order)
const fs = require('node:fs');
const path = require('node:path');
const lib = require('../lib');
const fast = require('./fast');

const ROOT = path.resolve(__dirname, '../../..');
const RUNTIME = path.join(ROOT, 'Assets/_Project/Resources/Levels');
const DESIGN = path.join(ROOT, 'Assets/_Project/LevelDesign');
const N = 11;
const COLORS = ['pink', 'blue', 'yellow', 'green', 'orange', 'purple'];

// kind: loại bãi. id/tên theo chặng cơ chế mà màn này đứng trước.
const MEGAS = [
  { id: 240, name: 'Không cơ chế · trước màn 1', cars: 46, mud: 0 },
  { id: 241, name: 'Nước · trước màn 3', cars: 46, mud: 8 },
];

function build(spec, seed) {
  const rng = lib.makeRng(seed);
  const int = (a, b) => a + Math.floor(rng() * (b - a + 1));
  const occ = Array.from({ length: N }, () => Array(N).fill(-1));
  const gates = new Map(); // 'l3' -> màu
  const lanes = new Map(); // khóa làn -> { waterEnd, colorEnd } cho làn có xe bùn
  const cars = [];
  const palette = COLORS.slice();

  const lane = (axis, r, c) => (axis === 'h' ? 'h' + r : 'v' + c);
  const ends = (axis, r, c) => (axis === 'h' ? ['l' + r, 'r' + r] : ['t' + c, 'b' + c]);
  const cellsOf = (axis, r, c, len) => Array.from({ length: len }, (_, k) => [r + (axis === 'v' ? k : 0), c + (axis === 'h' ? k : 0)]);
  const laneCells = (axis, r, c) => Array.from({ length: N }, (_, k) => (axis === 'h' ? [r, k] : [k, c]));
  // Ô từ xe tới mép theo hướng dir (-1 về đầu làn, +1 về cuối làn).
  const pathOf = (axis, r, c, len, dir) => {
    const out = [];
    if (axis === 'h') {
      if (dir < 0) for (let k = c - 1; k >= 0; k--) out.push([r, k]); else for (let k = c + len; k < N; k++) out.push([r, k]);
    } else if (dir < 0) for (let k = r - 1; k >= 0; k--) out.push([k, c]); else for (let k = r + len; k < N; k++) out.push([k, c]);
    return out;
  };
  const free = (cells) => cells.every(([r, c]) => occ[r][c] === -1);

  // Đề xuất một xe (chưa ghi): trả về cả cổng cần đăng ký để chọn được trong nhiều ứng viên.
  function propose(muddy) {
    const axis = rng() < 0.5 ? 'h' : 'v';
    const r = int(0, N - (axis === 'v' ? 2 : 1)), c = int(0, N - (axis === 'h' ? 2 : 1));
    const own = cellsOf(axis, r, c, 2);
    if (!free(own)) return null;
    const key = lane(axis, r, c), [startEnd, finishEnd] = ends(axis, r, c);
    const cfg = lanes.get(key);
    const dir = rng() < 0.5 ? -1 : 1;
    const endKey = dir < 0 ? startEnd : finishEnd;
    if (muddy) {
      // Xe bùn: cả làn phải trống, một đầu nước, đầu kia cổng màu; mỗi làn tối đa một xe bùn.
      if (cfg || gates.has(startEnd) || gates.has(finishEnd)) return null;
      if (!laneCells(axis, r, c).every(([rr, cc]) => occ[rr][cc] === -1 || own.some(([a, b]) => a === rr && b === cc))) return null;
      const waterEnd = dir < 0 ? finishEnd : startEnd;
      return { axis, r, c, dir, own, color: palette[int(0, palette.length - 1)], mud: 1, path: laneCells(axis, r, c), sets: [[waterEnd, 'water']], lane: { key, cfg: { waterEnd, colorEnd: endKey } }, endKey };
    }
    if (cfg && endKey === cfg.waterEnd) return null;
    const path = pathOf(axis, r, c, 2, dir);
    if (!free(path)) return null;
    let color = gates.get(endKey);
    if (color === 'water') return null;
    const sets = [];
    if (!color) { color = palette[int(0, palette.length - 1)]; }
    return { axis, r, c, dir, own, color, mud: 0, path, sets, endKey };
  }

  // Chọn ứng viên chắn được nhiều đường ra của xe đã đặt nhất (ưu tiên xe chưa bị chắn): bãi càng đặc, càng nhiều tầng phụ thuộc.
  const paths = [], onPath = [];
  const blockScore = (p) => {
    let score = 0;
    paths.forEach((cells, i) => {
      if (p.own.some(([a, b]) => cells.some(([x, y]) => x === a && y === b))) score += onPath[i] === 0 ? 3 : 1;
    });
    return score + rng() * 1.5;
  };
  function addOne(wantMud) {
    let top = null;
    for (let k = 0; k < 150; k++) {
      const p = propose(wantMud);
      if (!p) continue;
      const s = wantMud ? rng() : blockScore(p);
      if (!top || s > top.s) top = { p, s };
    }
    if (!top) return false;
    const p = top.p;
    gates.set(p.endKey, p.color);
    for (const [k, v] of p.sets) gates.set(k, v);
    if (p.lane) lanes.set(p.lane.key, p.lane.cfg);
    paths.forEach((cells, i) => { if (p.own.some(([a, b]) => cells.some(([x, y]) => x === a && y === b))) onPath[i]++; });
    p.own.forEach(([rr, cc]) => { occ[rr][cc] = cars.length; });
    paths.push(p.path);
    onPath.push(0);
    cars.push(p);
    return true;
  }

  let muddy = spec.mud;
  for (let attempts = 0; attempts < 4000 && cars.length < spec.cars; attempts++) {
    // Xe bùn đặt sớm (ra muộn) để còn làn trống.
    addOne(muddy > 0 && cars.length < 14 && rng() < 0.5) && cars[cars.length - 1].mud && muddy--;
  }
  const level = {
    cols: N, rows: N,
    gates: [...gates].map(([k, color]) => ({ side: k[0], i: Number(k.slice(1)), color })),
    cars: cars.map((c) => ({ axis: c.axis, r: c.r, c: c.c, color: c.color, len: 2, truck: false, mud: c.mud })),
    cones: [], muds: [], sprays: [], tables: [], paints: [], lights: [], splash: false, portals: [], pylons: [],
  };
  return { level, cars, rng };
}

// Số xe chắn đường (xe đặt sau nằm trên đường ra) → độ sâu phụ thuộc và số xe ra được ngay.
function analyse(level) {
  const n = level.cars.length, occ = Array.from({ length: N }, () => Array(N).fill(-1));
  level.cars.forEach((c, i) => { for (let k = 0; k < 2; k++) occ[c.r + (c.axis === 'v' ? k : 0)][c.c + (c.axis === 'h' ? k : 0)] = i; });
  const blockers = level.cars.map(() => new Set());
  level.cars.forEach((c, i) => {
    const cells = [];
    const lane = c.mud ? Array.from({ length: N }, (_, k) => (c.axis === 'h' ? [c.r, k] : [k, c.c])) : null;
    const g = level.gates.find((x) => x.color === c.color && ((c.axis === 'h' && (x.side === 'l' || x.side === 'r') && x.i === c.r) || (c.axis === 'v' && (x.side === 't' || x.side === 'b') && x.i === c.c)));
    if (lane) cells.push(...lane);
    else if (g) {
      const toStart = g.side === 'l' || g.side === 't';
      if (c.axis === 'h') { if (toStart) for (let k = 0; k < c.c; k++) cells.push([c.r, k]); else for (let k = c.c + 2; k < N; k++) cells.push([c.r, k]); }
      else if (toStart) for (let k = 0; k < c.r; k++) cells.push([k, c.c]); else for (let k = c.r + 2; k < N; k++) cells.push([k, c.c]);
    }
    for (const [r, cc] of cells) if (occ[r][cc] >= 0 && occ[r][cc] !== i) blockers[i].add(occ[r][cc]);
  });
  const depth = new Array(n).fill(0);
  for (let i = n - 1; i >= 0; i--) depth[i] = 1 + Math.max(0, ...[...blockers[i]].map((j) => depth[j]));
  return { depth: Math.max(...depth), free: blockers.filter((b) => !b.size).length, avgBlock: blockers.reduce((a, b) => a + b.size, 0) / n };
}

// Phát lại: xe đặt sau ra trước; mỗi xe phải ra được bằng đúng một nước.
function replay(level) {
  const L = fast.compile(level);
  let state = L.start;
  const path = [];
  for (let i = level.cars.length - 1; i >= 0; i--) {
    let done = false;
    for (const dir of [-1, 1]) {
      const m = [0, i, dir];
      const next = fast.apply(L, state, m);
      if (next && next.flags & 1) { state = next; path.push(m); done = true; break; }
    }
    if (!done) return null;
  }
  return path;
}

function best(spec) {
  let pick = null;
  for (let seed = 1; seed <= 60; seed++) {
    const { level } = build(spec, seed * 7919 + spec.id);
    if (level.cars.length < spec.cars - 8) continue;
    if (spec.mud && level.cars.filter((c) => c.mud).length < spec.mud) continue;
    const a = analyse(level);
    if (a.free > 20) continue;
    const score = a.depth * 3 + a.avgBlock * 4 - a.free;
    if (!pick || score > pick.score) pick = { level, a, score, seed };
  }
  if (!pick) throw new Error(spec.id + ': không dựng được');
  const path = replay(pick.level);
  if (!path) throw new Error(spec.id + ': phát lại lời giải thất bại');
  const level = pick.level;
  Object.assign(level, { id: spec.id, name: spec.name, difficulty: 'super', minMoves: path.length, timeLimit: Math.min(600, 120 + 12 * path.length) });
  return { level, path, ...pick.a, seed: pick.seed };
}

if (process.argv.includes("--debug")) { for (let s = 1; s <= 5; s++) { const { level } = build(MEGAS[0], s * 7919 + 240); console.log(level.cars.length, JSON.stringify(analyse(level))); } process.exit(0); }
const WRITE = process.argv.includes('--write');
const rows = [], made = [];
for (const spec of MEGAS) {
  const r = best(spec);
  made.push(r);
  const win = lib.randomWinRate(r.level, lib.makeRng(spec.id), 40, 160);
  rows.push({ id: spec.id, tên: spec.name, xe: r.level.cars.length, bùn: r.level.cars.filter((c) => c.mud).length, 'độ sâu': r.depth, 'ra ngay': r.free, 'chắn TB': Number(r.avgBlock.toFixed(2)), 'đi bừa %': Math.round(win * 100), seed: r.seed });
}
console.table(rows);
if (WRITE) {
  for (const r of made) {
    const json = JSON.stringify(lib.toUnity(r.level), null, 2) + '\n';
    for (const folder of [RUNTIME, DESIGN]) fs.writeFileSync(path.join(folder, `level_${r.level.id}.json`), json, 'utf8');
  }
  fs.writeFileSync(path.join(ROOT, 'Logs/041-levels/mega_solutions.json'), JSON.stringify(Object.fromEntries(made.map((r) => [r.level.id, r.path]))));
  const orderFile = path.join(RUNTIME, 'level_order.json');
  const order = JSON.parse(fs.readFileSync(orderFile, 'utf8'));
  for (const r of made) if (!order.ids.includes(r.level.id)) order.ids.push(r.level.id);
  for (const folder of [RUNTIME, DESIGN]) fs.writeFileSync(path.join(folder, 'level_order.json'), JSON.stringify(order, null, 4) + '\n', 'utf8');
  console.log('Đã ghi ' + made.length + ' màn; thứ tự có ' + order.ids.length + ' màn.');
}
