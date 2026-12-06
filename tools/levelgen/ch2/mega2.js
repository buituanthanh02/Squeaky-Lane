'use strict';
// 041 — màn khó kết chặng 11×11 cho từng cơ chế (bàn xoay · đèn · xe tải · cổng tường).
// Dựng NGƯỢC như mega.js (xe đặt sau ra trước, mỗi xe lúc đặt có đường ra thông), nhưng thêm "gadget":
// một cụm xe + vật cố định (bàn, đèn, cổng tường) mà CẦN cơ chế mới ra được. Mỗi gadget được kiểm riêng bằng BFS vét cạn:
//   có cơ chế → giải được; bỏ cơ chế → vô nghiệm. Gadget đặt trước (ra sau cùng), xe thường đặt vòng quanh rồi che đường chúng.
// Cuối cùng phát lại lời giải bằng fast.js (khớp logic.js) để chắc chắn giải được.
//   node tools/levelgen/ch2/mega2.js            in bảng
//   node tools/levelgen/ch2/mega2.js --write    ghi file màn
const fs = require('node:fs');
const path = require('node:path');
const lib = require('../lib');
const fast = require('./fast');

const ROOT = path.resolve(__dirname, '../../..');
const RUNTIME = path.join(ROOT, 'Assets/_Project/Resources/Levels');
const DESIGN = path.join(ROOT, 'Assets/_Project/LevelDesign');
const N = 11;
const ALL = ['pink', 'blue', 'yellow', 'green', 'orange', 'purple'];

const SPECS = [
  { id: 242, name: 'Bãi xoay lớn', kind: 'table', cars: 40, gadgets: 4, special: 'orange', specialAxis: 'v' },
  { id: 243, name: 'Bãi đèn lớn', kind: 'light', cars: 38, gadgets: 3, special: 'orange', specialAxis: 'v' },
  { id: 244, name: 'Bãi tải lớn', kind: 'truck', cars: 40, gadgets: 4, special: 'purple' },
  { id: 245, name: 'Bãi cổng lớn', kind: 'portal', cars: 40, gadgets: 3, special: 'orange', specialAxis: 'v' },
];

// ---------- đối xứng (8 phép) cho một mảnh gadget ----------
const DIR = { t: [-1, 0], b: [1, 0], l: [0, -1], r: [0, 1] };
const FACE = { N: [-1, 0], S: [1, 0], W: [0, -1], E: [0, 1] };
const sideOf = (v) => (v[0] < 0 ? 't' : v[0] > 0 ? 'b' : v[1] < 0 ? 'l' : 'r');
const faceOf = (v) => (v[0] < 0 ? 'N' : v[0] > 0 ? 'S' : v[1] < 0 ? 'W' : 'E');
function sym(frag, k) {
  const T = k & 4, FR = k & 1, FC = k & 2;
  const pt = (r, c) => { if (T) [r, c] = [c, r]; return [FR ? N - 1 - r : r, FC ? N - 1 - c : c]; };
  const vec = (v) => { let [a, b] = v; if (T) [a, b] = [b, a]; return [FR ? -a : a, FC ? -b : b]; };
  const cars = frag.cars.map((c) => {
    const cells = [];
    for (let i = 0; i < c.len; i++) cells.push(pt(c.r + (c.axis === 'v' ? i : 0), c.c + (c.axis === 'h' ? i : 0)));
    const r = Math.min(...cells.map((x) => x[0])), cc = Math.min(...cells.map((x) => x[1]));
    return { ...c, r, c: cc, axis: cells[0][0] !== cells[cells.length - 1][0] ? 'v' : 'h' };
  });
  const gates = frag.gates.map((g) => {
    const cell = g.side === 't' ? [0, g.i] : g.side === 'b' ? [N - 1, g.i] : g.side === 'l' ? [g.i, 0] : [g.i, N - 1];
    const [r, c] = pt(cell[0], cell[1]);
    const side = sideOf(vec(DIR[g.side]));
    return { side, i: side === 't' || side === 'b' ? c : r, color: g.color };
  });
  const face = (f) => { const [r, c] = pt(f.r, f.c); return { r, c, side: faceOf(vec(FACE[f.side])) }; };
  return {
    cars, gates,
    tables: frag.tables.map((t) => { const a = pt(t.r, t.c), b = pt(t.r + 1, t.c + 1); return { r: Math.min(a[0], b[0]), c: Math.min(a[1], b[1]) }; }),
    lights: frag.lights.map((l) => { const [r, c] = pt(l.r, l.c); return { r, c, phase: l.phase || 0 }; }),
    portals: frag.portals.map((p) => ({ a: face(p.a), b: face(p.b) })),
  };
}

// ---------- gadget (hướng chuẩn, rồi đối xứng ngẫu nhiên) ----------
// Xe quay: nằm sẵn trên bàn xoay, màu chỉ có cổng đứng nên phải xoay mới ra (cổng ngay cột sau khi xoay).
function gadgetTable(rng, int, spec) {
  const tr = int(1, 7), tc = int(0, 8);
  const top = rng() < 0.5;
  const row = tr + (top ? 0 : 1), col = top ? tc + 1 : tc;
  const up = rng() < 0.5;
  return {
    cars: [{ axis: 'h', r: row, c: tc, color: spec.special, len: 2, truck: false, mud: 0 }],
    gates: [{ side: up ? 't' : 'b', i: col, color: spec.special }],
    tables: [{ r: tr, c: tc }], lights: [], portals: [],
    mech: 'tables',
  };
}
// Xe tải: xe Q (màu riêng, chỉ có cổng ở hàng bên dưới) đỗ ngay dưới đầu xe tải đứng; phải húc Q xuống một hàng mới ra.
function gadgetTruck(rng, int, spec) {
  const r = int(3, 8), c = int(0, 8);
  const gateSide = rng() < 0.5 ? 'r' : 'l';
  const truckColor = ALL.filter((x) => x !== spec.special)[int(0, 4)];
  return {
    cars: [
      { axis: 'v', r: r - 3, c, color: truckColor, len: 3, truck: true, mud: 0 },
      { axis: 'h', r, c, color: spec.special, len: 2, truck: false, mud: 0 },
    ],
    gates: [{ side: gateSide, i: r + 1, color: spec.special }, { side: rng() < 0.5 ? 't' : 'b', i: c, color: truckColor }],
    tables: [], lights: [], portals: [],
    mech: 'truck',
  };
}
// Cổng tường: xe nằm ngang trượt ra mép phải hàng r, chui cổng tường, ra ở mép trên cột c rồi chạy xuống tới cổng đáy.
function gadgetPortal(rng, int, spec) {
  const r = int(2, 8), c = int(1, 9), x = int(0, 6);
  return {
    cars: [{ axis: 'h', r, c: x, color: spec.special, len: 2, truck: false, mud: 0 }],
    gates: [{ side: 'b', i: c, color: spec.special }],
    tables: [], lights: [],
    portals: [{ a: { r, c: N - 1, side: 'E' }, b: { r: 0, c, side: 'N' } }],
    mech: 'portals',
  };
}
// Đèn: (a) gadget thuần đèn do lightgad.js tìm (bỏ đèn là vô nghiệm), nếu có kho; (b) không có thì "đèn làm cọc cho bàn xoay":
// xe trượt ngang, đèn đỏ ở ô ngay sau bàn xoay làm xe dừng đúng trên bàn rồi mới xoay ra cổng đứng. Bỏ đèn: xe trượt qua bàn tới tường.
let LIGHT_POOL;
function lightPool() {
  if (LIGHT_POOL !== undefined) return LIGHT_POOL;
  const dir = path.join(ROOT, 'Logs/041-levels');
  LIGHT_POOL = [];
  if (fs.existsSync(dir)) for (const f of fs.readdirSync(dir)) if (/^light_gadgets.*\.json$/.test(f)) LIGHT_POOL.push(...JSON.parse(fs.readFileSync(path.join(dir, f), 'utf8')));
  return LIGHT_POOL;
}
function gadgetLight(rng, int, spec) {
  const pool = spec.pure === false ? [] : lightPool();
  if (pool.length) {
    const g = pool[int(0, pool.length - 1)].lv;
    return { cars: g.cars.map((c) => ({ ...c })), gates: g.gates.map((x) => ({ ...x })), tables: [], lights: g.lights.map((l) => ({ ...l })), portals: [], mech: 'lights' };
  }
  const tr = int(1, 7), tc = int(2, 7), top = rng() < 0.5;
  const row = tr + (top ? 0 : 1), col = top ? tc + 1 : tc;
  const x = int(0, tc - 2);
  return {
    cars: [{ axis: 'h', r: row, c: x, color: spec.special, len: 2, truck: false, mud: 0 }],
    gates: [{ side: rng() < 0.5 ? 't' : 'b', i: col, color: spec.special }],
    tables: [{ r: tr, c: tc }], lights: [{ r: row, c: tc + 2, phase: 0 }], portals: [],
    mech: ['lights', 'tables'],
  };
}
const MAKERS = { table: gadgetTable, truck: gadgetTruck, portal: gadgetPortal, light: gadgetLight };

// ---------- bãi và kiểm tra ----------
const baseLevel = () => ({ cols: N, rows: N, gates: [], cars: [], cones: [], muds: [], sprays: [], tables: [], paints: [], lights: [], splash: false, portals: [], pylons: [] });
const cellsOfCar = (c) => Array.from({ length: c.len || 2 }, (_, k) => [c.r + (c.axis === 'v' ? k : 0), c.c + (c.axis === 'h' ? k : 0)]);

function stripMech(level, mech) {
  const l = JSON.parse(JSON.stringify(level));
  if (mech === 'tables') l.tables = [];
  else if (mech === 'lights') l.lights = [];
  else if (mech === 'portals') l.portals = [];
  else if (mech === 'truck') l.cars.forEach((c) => { c.truck = false; });
  return l;
}

// Phát lại các lệnh trong `script` trên state; trả state mới hoặc null nếu một nước hỏng.
function run(L, state, script) {
  let s = state;
  for (const m of script) { s = fast.apply(L, s, m); if (!s) return null; }
  return s;
}

// Thử đặt gadget; trả { cars, script } hoặc null.
function tryGadget(world, frag) {
  const level = { ...baseLevel(), gates: world.gates.map((g) => ({ ...g })), cars: world.cars.map((c) => ({ ...c })), tables: [...world.tables], lights: world.lights.map((l) => ({ ...l })), portals: [...world.portals] };
  // ô bị chiếm
  const used = new Set();
  const take = (r, c) => used.add(r + ',' + c);
  world.cars.forEach((c) => cellsOfCar(c).forEach(([r, cc]) => take(r, cc)));
  world.lights.forEach((l) => take(l.r, l.c));
  for (const c of frag.cars) if (cellsOfCar(c).some(([r, cc]) => used.has(r + ',' + cc))) return null;
  for (const l of frag.lights) if (used.has(l.r + ',' + l.c)) return null;
  // cổng
  for (const g of frag.gates) {
    const ex = level.gates.find((x) => x.side === g.side && x.i === g.i);
    if (ex && ex.color !== g.color) return null;
    if (!ex) level.gates.push({ ...g });
  }
  const unit0 = level.cars.length;
  level.cars.push(...frag.cars.map((c) => ({ ...c })));
  level.tables.push(...frag.tables); level.lights.push(...frag.lights.map((l) => ({ ...l }))); level.portals.push(...frag.portals);
  if (!lib.isValid(level)) return null;
  // giải riêng gadget (chỉ xe của nó) → lời giải
  const iso = { ...level, cars: level.cars.slice(unit0) };
  const A = fast.compile(iso);
  const sol = fast.solve(A, A.start, 30000);
  if (!sol || sol.path.length > 12) return null;
  // bỏ cơ chế → vô nghiệm (vét cạn)
  for (const mech of [].concat(frag.mech)) {
    const B = fast.compile(stripMech(iso, mech));
    if (fast.winnable(B, B.start, 300000) !== false) return null;
  }
  // chạy trên bãi có các xe đặt trước: lời giải phải ra đúng và không xê dịch xe khác
  const idx = (m) => (m[0] === 2 ? m : [m[0], m[1] + unit0, m[2]]);
  const script = sol.path.map(idx);
  const C = fast.compile(level);
  const end = run(C, C.start, script);
  if (!end) return null;
  for (let i = 0; i < level.cars.length; i++) {
    if (i >= unit0) { if (end.alive[i]) return null; } else if (!end.alive[i] || end.r[i] !== C.start.r[i] || end.c[i] !== C.start.c[i] || end.v[i] !== C.start.v[i]) return null;
  }
  return { level, script, count: frag.cars.length, light: frag.lights.length > 0, len: script.length };
}

function build(spec, seed) {
  const rng = lib.makeRng(seed);
  const int = (a, b) => a + Math.floor(rng() * (b - a + 1));
  const world = baseLevel();
  const units = []; // { first, count, script|null (xe thường) , light }
  const dedicated = spec.kind === 'truck' ? new Set([spec.special]) : new Set();
  const classAxis = spec.specialAxis && spec.kind !== 'truck' ? { [spec.special]: spec.specialAxis } : {};

  // 1) gadget
  let placed = 0;
  for (let k = 0; k < 400 && placed < spec.gadgets; k++) {
    const raw = MAKERS[spec.kind](rng, int, spec);
    const frag = sym(raw, int(0, 7));
    frag.mech = raw.mech;
    // màu "đặc biệt" của bàn xoay/cổng tường phải cùng một trục cổng ở mọi gadget: chỉ nhận phép đối xứng không chuyển vị
    // (specialAxis 'v': cổng ở t/b)
    if (spec.specialAxis && spec.kind !== 'truck' && frag.gates.some((g) => g.color === spec.special && ((spec.specialAxis === 'v') !== (g.side === 't' || g.side === 'b')))) continue;
    const r = tryGadget(world, frag);
    if (!r) continue;
    world.gates = r.level.gates; world.cars = r.level.cars; world.tables = r.level.tables; world.lights = r.level.lights; world.portals = r.level.portals;
    units.push({ first: world.cars.length - r.count, count: r.count, script: r.script, light: r.light, lightFrag: frag.lights.length });
    placed++;
  }
  if (placed < spec.gadgets) return null;
  const fixed = new Set();
  world.tables.forEach((t) => { for (let a = 0; a < 2; a++) for (let b = 0; b < 2; b++) fixed.add((t.r + a) + ',' + (t.c + b)); });
  const lightCells = new Set(world.lights.map((l) => l.r + ',' + l.c));
  const tableCells = new Set(fixed);
  const reservedSlots = new Set();
  for (const p of world.portals) for (const f of [p.a, p.b]) {
    reservedSlots.add(f.side === 'N' ? 't' + f.c : f.side === 'S' ? 'b' + f.c : f.side === 'W' ? 'l' + f.r : 'r' + f.r);
  }
  // các màu của gadget → khóa cổng
  const gateMap = new Map(world.gates.map((g) => [g.side + g.i, g.color]));

  // 2) xe thường
  const occ = Array.from({ length: N }, () => Array(N).fill(-1));
  world.cars.forEach((c, i) => cellsOfCar(c).forEach(([r, cc]) => { occ[r][cc] = i; }));
  const free = (cells) => cells.every(([r, c]) => occ[r][c] === -1 && !lightCells.has(r + ',' + c));
  const paths = [], onPath = [];
  // đường ra của xe gadget (để xe thường ưu tiên chắn): lấy gần đúng theo hàng/cột của xe tới cổng cùng màu
  const palette = ALL.filter((c) => !dedicated.has(c));
  const ends = (axis, r, c) => (axis === 'h' ? ['l' + r, 'r' + r] : ['t' + c, 'b' + c]);
  const pathOf = (axis, r, c, len, dir) => {
    const out = [];
    if (axis === 'h') { if (dir < 0) for (let k = c - 1; k >= 0; k--) out.push([r, k]); else for (let k = c + len; k < N; k++) out.push([r, k]); }
    else if (dir < 0) for (let k = r - 1; k >= 0; k--) out.push([k, c]); else for (let k = r + len; k < N; k++) out.push([k, c]);
    return out;
  };
  world.cars.forEach((c) => {
    const cells = [];
    if (c.axis === 'h') for (let k = 0; k < N; k++) cells.push([c.r, k]); else for (let k = 0; k < N; k++) cells.push([k, c.c]);
    paths.push(cells.filter(([r, cc]) => !cellsOfCar(c).some(([a, b]) => a === r && b === cc))); onPath.push(0);
  });
  const fillers = [];
  const blockScore = (p) => {
    let score = 0;
    paths.forEach((cells, i) => { if (p.own.some(([a, b]) => cells.some(([x, y]) => x === a && y === b))) score += onPath[i] === 0 ? 3 : 1; });
    return score + rng() * 1.5;
  };
  const onTable = (cells) => cells.filter(([r, c]) => tableCells.has(r + ',' + c)).length;
  function propose() {
    const axis = rng() < 0.5 ? 'h' : 'v';
    const r = int(0, N - (axis === 'v' ? 2 : 1)), c = int(0, N - (axis === 'h' ? 2 : 1));
    const own = [[r, c], [r + (axis === 'v' ? 1 : 0), c + (axis === 'h' ? 1 : 0)]];
    if (!free(own)) return null;
    const ot = onTable(own);
    if (ot === 1) return null;
    const dir = rng() < 0.5 ? -1 : 1;
    const [startEnd, finishEnd] = ends(axis, r, c);
    const endKey = dir < 0 ? startEnd : finishEnd;
    if (reservedSlots.has(endKey)) return null;
    const path = pathOf(axis, r, c, 2, dir);
    if (!free(path)) return null;
    let color = gateMap.get(endKey);
    if (color) {
      if (dedicated.has(color)) return null;
      if (classAxis[color] && classAxis[color] !== axis) return null;
    } else {
      const options = palette.filter((x) => !classAxis[x] || classAxis[x] === axis);
      color = options[int(0, options.length - 1)];
    }
    if (classAxis[color] && classAxis[color] !== axis) return null;
    return { axis, r, c, dir, own, color, path, endKey };
  }
  for (let attempts = 0; attempts < 4000 && fillers.length < spec.cars - world.cars.length + fillers.length && world.cars.length + fillers.length < spec.cars; attempts++) {
    let top = null;
    for (let k = 0; k < 150; k++) {
      const p = propose();
      if (!p) continue;
      const s = blockScore(p);
      if (!top || s > top.s) top = { p, s };
    }
    if (!top) break;
    const p = top.p;
    gateMap.set(p.endKey, p.color);
    paths.forEach((cells, i) => { if (p.own.some(([a, b]) => cells.some(([x, y]) => x === a && y === b))) onPath[i]++; });
    const idx = world.cars.length + fillers.length;
    p.own.forEach(([rr, cc]) => { occ[rr][cc] = idx; });
    paths.push(p.path); onPath.push(0);
    fillers.push(p);
  }
  const cars = [...world.cars, ...fillers.map((p) => ({ axis: p.axis, r: p.r, c: p.c, color: p.color, len: 2, truck: false, mud: 0 }))];
  const gates = [...gateMap].map(([k, color]) => ({ side: k[0], i: Number(k.slice(1)), color }));
  const level = { ...baseLevel(), gates, cars, tables: world.tables, lights: world.lights, portals: world.portals };
  return { level, units, fillers: fillers.length };
}

// Phát lại: xe thường ra trước (đặt sau), rồi gadget theo thứ tự ngược lúc đặt. Đèn: chọn pha theo số nước đã đi.
function replay(built, spec) {
  const { level, units } = built;
  const nGadgetCars = units.reduce((a, u) => a + u.count, 0);
  const nFillers = level.cars.length - nGadgetCars;
  // số nước trước khi chạy từng gadget: nước của xe thường + của các gadget đặt sau nó
  let before = nFillers;
  const parity = new Array(units.length).fill(0);
  for (let u = units.length - 1; u >= 0; u--) { parity[u] = before & 1; before += units[u].script.length; }
  // pha đèn: hiệu lực = (pha + nước đã đi) % 2 khớp pha lúc giải riêng (0 hoặc pha gốc)
  const lv = JSON.parse(JSON.stringify(level));
  let li = 0;
  units.forEach((u, k) => { for (let j = 0; j < u.lightFrag; j++) { const l = lv.lights[li]; l.phase = ((l.phase || 0) + parity[k]) & 1; li++; } });
  const L = fast.compile(lv);
  let state = L.start;
  const path = [];
  for (let i = level.cars.length - 1; i >= nGadgetCars; i--) {
    let done = false;
    for (const dir of [-1, 1]) {
      const m = [0, i, dir];
      const next = fast.apply(L, state, m);
      if (next && next.flags & 1) { state = next; path.push(m); done = true; break; }
    }
    if (!done) return null;
  }
  for (let u = units.length - 1; u >= 0; u--) {
    for (const m of units[u].script) {
      const next = fast.apply(L, state, m);
      if (!next) return null;
      state = next; path.push(m);
    }
    for (let i = units[u].first; i < units[u].first + units[u].count; i++) if (state.alive[i]) return null;
  }
  return { path, level: lv, noMech: fast.left(state) };
}

function analyse(level, built) {
  const n = level.cars.length;
  const occ = Array.from({ length: N }, () => Array(N).fill(-1));
  level.cars.forEach((c, i) => cellsOfCar(c).forEach(([r, cc]) => { occ[r][cc] = i; }));
  const blockers = level.cars.map(() => new Set());
  level.cars.forEach((c, i) => {
    const cells = [];
    if (c.truck || level.tables.length || level.portals.length) { /* gần đúng: cả làn */ }
    if (c.axis === 'h') for (let k = 0; k < N; k++) cells.push([c.r, k]); else for (let k = 0; k < N; k++) cells.push([k, c.c]);
    // chỉ phía cổng của nó khi biết cổng
    const g = level.gates.find((x) => x.color === c.color && ((c.axis === 'h' && (x.side === 'l' || x.side === 'r') && x.i === c.r) || (c.axis === 'v' && (x.side === 't' || x.side === 'b') && x.i === c.c)));
    let use = cells;
    if (g) {
      const toStart = g.side === 'l' || g.side === 't';
      use = cells.filter(([r, cc]) => (c.axis === 'h' ? (toStart ? cc < c.c : cc >= c.c + 2) : (toStart ? r < c.r : r >= c.r + 2)));
    }
    for (const [r, cc] of use) if (occ[r][cc] >= 0 && occ[r][cc] !== i) blockers[i].add(occ[r][cc]);
  });
  const depth = new Array(n).fill(0);
  // xe thường (chỉ số lớn) ra trước → độ sâu tính từ cuối
  for (let i = n - 1; i >= 0; i--) depth[i] = 1 + Math.max(0, ...[...blockers[i]].filter((j) => j > i).map((j) => depth[j]));
  return { depth: Math.max(...depth), free: blockers.filter((b) => !b.size).length, avgBlock: blockers.reduce((a, b) => a + b.size, 0) / n };
}

function best(spec) {
  let pick = null;
  const T0 = Date.now();
  for (let seed = 1; seed <= 400 && Date.now() - T0 < 100000; seed++) {
    const built = build(spec, seed * 7919 + spec.id);
    if (!built) continue;
    if (built.level.cars.length < spec.cars - 6) continue;
    const a = analyse(built.level, built);
    if (a.free > 22) continue;
    const score = a.depth * 3 + a.avgBlock * 4 - a.free;
    if (pick && score <= pick.score) continue;
    const rep = replay(built, spec);
    if (!rep) continue;
    pick = { built, rep, a, score, seed };
  }
  if (!pick) throw new Error(spec.id + ': không dựng được');
  const level = pick.rep.level;
  Object.assign(level, { id: spec.id, name: spec.name, difficulty: 'super', minMoves: pick.rep.path.length, timeLimit: Math.min(600, 120 + 12 * pick.rep.path.length) });
  return { level, path: pick.rep.path, ...pick.a, seed: pick.seed, units: pick.built.units };
}

if (require.main === module) {
  const only = process.argv.filter((x) => /^\d+$/.test(x)).map(Number);
  const WRITE = process.argv.includes('--write');
  const rows = [], made = [];
  for (const spec of SPECS) {
    if (only.length && !only.includes(spec.id)) continue;
    const r = best(spec);
    made.push(r);
    const win = lib.randomWinRate(r.level, lib.makeRng(spec.id), 40, 160);
    rows.push({ id: spec.id, tên: spec.name, xe: r.level.cars.length, 'nước': r.level.minMoves, 'độ sâu': r.depth, 'ra ngay': r.free, 'chắn TB': Number(r.avgBlock.toFixed(2)), 'đi bừa %': Math.round(win * 100), seed: r.seed });
  }
  console.table(rows);
  if (WRITE) {
    for (const r of made) {
      const json = JSON.stringify(lib.toUnity(r.level), null, 2) + '\n';
      for (const folder of [RUNTIME, DESIGN]) fs.writeFileSync(path.join(folder, `level_${r.level.id}.json`), json, 'utf8');
    }
    const file = path.join(ROOT, 'Logs/041-levels/mega2_solutions.json');
    const old = fs.existsSync(file) ? JSON.parse(fs.readFileSync(file, 'utf8')) : {};
    for (const r of made) old[r.level.id] = r.path;
    fs.writeFileSync(file, JSON.stringify(old));
    console.log('Đã ghi ' + made.length + ' màn.');
  }
}
module.exports = { build, replay, best, SPECS };
