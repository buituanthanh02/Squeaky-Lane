'use strict';
// 041 — sinh một màn chương 2 bằng leo đồi.
//   node tools/levelgen/ch2/gen.js <số-màn> <seed> <số-giây>
const fs = require('node:fs');
const path = require('node:path');
const lib = require('../lib');
const fast = require('./fast');
const specs = require('./specs');

const COLORS = ['pink', 'blue', 'yellow', 'green', 'orange', 'purple'];
const SIDES = ['t', 'b', 'l', 'r'];
// Ngân sách bộ giải: đủ nhỏ để Giải hộ / dò kẹt trong game (searchMaxStates 300000) còn kết luận được.
const MAX_STATES = 160000;
const OUT = path.resolve(__dirname, '../../../Logs/041-levels');

function tools(spec, rng) {
  const int = (a, b) => a + Math.floor(rng() * (b - a + 1));
  const pick = (items) => items[Math.floor(rng() * items.length)];
  const palette = COLORS.slice().sort(() => rng() - 0.5).slice(0, spec.colors);
  return { int, pick, palette };
}

function randomCar(level, t, rng, truck, color) {
  const len = truck ? 3 : 2;
  const axis = rng() < 0.5 ? 'h' : 'v';
  return {
    axis, len, truck, color: color || t.pick(t.palette), mud: 0,
    r: t.int(0, level.rows - (axis === 'v' ? len : 1)),
    c: t.int(0, level.cols - (axis === 'h' ? len : 1)),
  };
}

const interior = (level, t) => ({ r: t.int(1, level.rows - 2), c: t.int(1, level.cols - 2) });

function borderFace(level, t) {
  const side = t.pick(['N', 'S', 'W', 'E']);
  if (side === 'N') return { r: 0, c: t.int(0, level.cols - 1), side };
  if (side === 'S') return { r: level.rows - 1, c: t.int(0, level.cols - 1), side };
  if (side === 'W') return { r: t.int(0, level.rows - 1), c: 0, side };
  return { r: t.int(0, level.rows - 1), c: level.cols - 1, side };
}

// Cổng ở đầu làn của xe; có cơ chế đổi hướng thì đôi khi đặt ở làn vuông góc.
function gateFor(level, car, t, rng) {
  const turn = (level.tables.length || level.portals.length || level.pylons.length) && rng() < 0.4;
  const horizontal = (car.axis === 'h') !== Boolean(turn);
  const side = horizontal ? t.pick(['l', 'r']) : t.pick(['t', 'b']);
  const lane = turn ? t.int(0, (horizontal ? level.rows : level.cols) - 1) : horizontal ? car.r : car.c;
  return { side, i: lane, color: car.color };
}

function addGate(level, gate) {
  level.gates = level.gates.filter((g) => !(g.side === gate.side && g.i === gate.i));
  level.gates.push(gate);
}

function emptyLot(spec, t, rng) {
  for (let tries = 0; ; tries++) {
    const level = {
      id: 200 + (spec.n || 0), name: spec.name || '', difficulty: spec.difficulty || 'normal', cols: spec.cols, rows: spec.rows,
      gates: [], cars: [], cones: [], muds: [], sprays: [], tables: [], paints: [], lights: [], splash: false, portals: [], pylons: [],
    };
    for (let n = 0; n < (spec.table || 0); n++) level.tables.push({ r: t.int(1, level.rows - 3), c: t.int(1, level.cols - 3) });
    for (let n = 0; n < (spec.light || 0); n++) level.lights.push({ ...interior(level, t), phase: t.int(0, 1) });
    for (let n = 0; n < (spec.puddle || 0); n++) level.muds.push(interior(level, t));
    for (let n = 0; n < (spec.portal || 0); n++) level.portals.push({ a: borderFace(level, t), b: borderFace(level, t) });
    for (let n = 0; n < (spec.pylon || 0); n++) level.pylons.push({ ...interior(level, t), o: rng() < 0.5 ? 'h' : 'v', fixed: false, to: [borderFace(level, t), borderFace(level, t)] });
    if (lib.isValid(level) || tries > 200) return level;
  }
}

function addCar(level, t, rng, truck) {
  for (let tries = 0; tries < 60; tries++) {
    const car = randomCar(level, t, rng, truck);
    level.cars.push(car);
    if (lib.isValid(level)) {
      if (!level.gates.some((g) => g.color === car.color) || rng() < 0.4) addGate(level, gateFor(level, car, t, rng));
      return true;
    }
    level.cars.pop();
  }
  return false;
}

// Dùng chung với verify.js: bãi ngẫu nhiên đầy đủ cơ chế theo yêu cầu.
function randomLevel(spec, rng, count) {
  const t = tools(spec, rng);
  const level = emptyLot(spec, t, rng);
  const target = count || t.int(spec.cars[0], spec.cars[1]);
  for (let n = 0; n < target; n++) addCar(level, t, rng, n < (spec.truck || 0));
  for (let n = 0; n < (spec.mud || 0) && n < level.cars.length; n++) level.cars[level.cars.length - 1 - n].mud = 1;
  for (let n = 0; n < (spec.water || 0) && level.cars.length; n++) addGate(level, { ...gateFor(level, t.pick(level.cars), t, rng), color: 'water' });
  return level;
}

// Đặt một xe vuông góc chắn lối ra của xe đã có: đây là cách bãi lớn lớn dần theo hướng "gỡ từ ngoài vào".
function addBlocker(level, t, rng) {
  const target = t.pick(level.cars);
  const gates = level.gates.filter((g) => g.color === target.color
    && ((target.axis === 'h') ? (g.side === 'l' || g.side === 'r') && g.i === target.r : (g.side === 't' || g.side === 'b') && g.i === target.c));
  const side = gates.length ? t.pick(gates).side : t.pick(target.axis === 'h' ? ['l', 'r'] : ['t', 'b']);
  const cells = [];
  if (side === 'l') for (let c = 0; c < target.c; c++) cells.push({ r: target.r, c });
  if (side === 'r') for (let c = target.c + target.len; c < level.cols; c++) cells.push({ r: target.r, c });
  if (side === 't') for (let r = 0; r < target.r; r++) cells.push({ r, c: target.c });
  if (side === 'b') for (let r = target.r + target.len; r < level.rows; r++) cells.push({ r, c: target.c });
  if (!cells.length) return false;
  for (let tries = 0; tries < 12; tries++) {
    const cell = t.pick(cells), offset = t.int(0, 1);
    const axis = target.axis === 'h' ? 'v' : 'h';
    const car = { axis, len: 2, truck: false, color: t.pick(t.palette), mud: 0, r: cell.r - (axis === 'v' ? offset : 0), c: cell.c - (axis === 'h' ? offset : 0) };
    level.cars.push(car);
    if (lib.isValid(level)) {
      if (!level.gates.some((g) => g.color === car.color) || rng() < 0.6) addGate(level, gateFor(level, car, t, rng));
      return true;
    }
    level.cars.pop();
  }
  return false;
}

function mutate(source, spec, t, rng) {
  const level = JSON.parse(JSON.stringify(source));
  const kinds = ['car', 'car', 'car', 'nudge', 'nudge', 'color', 'gate', 'gate', 'gateMove', 'mech', 'mech', 'mud'];
  if (level.cars.length < spec.cars[1]) kinds.push('add', 'add', 'block', 'block', 'block', 'block');
  if (level.cars.length > spec.cars[0]) kinds.push('drop');
  const kind = t.pick(kinds);
  if (kind === 'add') {
    if (!addCar(level, t, rng, level.cars.filter((c) => c.truck).length < (spec.truck || 0))) return null;
  } else if (kind === 'block') {
    if (!addBlocker(level, t, rng)) return null;
  } else if (kind === 'drop') {
    const open = level.cars.map((c, i) => i).filter((i) => !level.cars[i].truck && !level.cars[i].mud);
    if (!open.length) return null;
    level.cars.splice(t.pick(open), 1);
  } else if (kind === 'car') {
    const i = t.int(0, level.cars.length - 1);
    const old = level.cars[i];
    const next = randomCar(level, t, rng, old.truck, old.color);
    next.mud = old.mud;
    level.cars[i] = next;
    if (rng() < 0.4) addGate(level, gateFor(level, next, t, rng));
  } else if (kind === 'nudge') {
    const car = t.pick(level.cars);
    const d = rng() < 0.5 ? -1 : 1;
    if (rng() < 0.5) car.r += d; else car.c += d;
  } else if (kind === 'color') {
    const car = t.pick(level.cars);
    car.color = t.pick(t.palette);
    if (!level.gates.some((g) => g.color === car.color)) addGate(level, gateFor(level, car, t, rng));
  } else if (kind === 'mud') {
    if (!spec.mud) return null;
    const a = t.pick(level.cars), b = t.pick(level.cars);
    const mud = a.mud; a.mud = b.mud; b.mud = mud;
  } else if (kind === 'gate') {
    const car = t.pick(level.cars);
    addGate(level, gateFor(level, car, t, rng));
  } else if (kind === 'gateMove') {
    if (!level.gates.length) return null;
    const g = t.int(0, level.gates.length - 1);
    const color = level.gates[g].color;
    level.gates.splice(g, 1);
    if (rng() < 0.6) {
      const side = t.pick(SIDES);
      addGate(level, { side, i: t.int(0, (side === 'l' || side === 'r' ? level.rows : level.cols) - 1), color });
    }
  } else {
    const options = [];
    if (!spec.lockTable) for (const x of level.tables) options.push(() => { x.r = t.int(1, level.rows - 3); x.c = t.int(1, level.cols - 3); });
    for (const x of level.lights) options.push(() => Object.assign(x, interior(level, t), { phase: t.int(0, 1) }));
    for (const x of level.muds) options.push(() => Object.assign(x, interior(level, t)));
    for (const x of level.portals) options.push(() => { x[rng() < 0.5 ? 'a' : 'b'] = borderFace(level, t); });
    for (const x of level.pylons) options.push(() => {
      if (rng() < 0.4) Object.assign(x, interior(level, t));
      else x.to[t.int(0, 1)] = borderFace(level, t);
    });
    if (!options.length) return null;
    t.pick(options)();
  }
  // Bỏ cổng màu thừa: màu không còn xe nào.
  level.gates = level.gates.filter((g) => g.color === 'water' || level.cars.some((c) => c.color === g.color));
  return level;
}

function complete(level, spec) {
  const waters = level.gates.filter((g) => g.color === 'water').length;
  if (waters < Math.min(1, spec.water || 0) || waters > (spec.water || 0)) return false;
  if (level.cars.filter((c) => c.mud).length !== (spec.mud || 0)) return false;
  if (level.cars.filter((c) => c.truck).length !== (spec.truck || 0)) return false;
  return level.cars.every((car) => level.gates.some((g) => g.color === car.color));
}

// Số ô từ xe tới mép bãi gần nhất, tính theo ô GẦN TÂM nhất của xe (0 = nằm hẳn trên vành ngoài).
function depthOf(level, car) {
  let deepest = 0;
  for (let k = 0; k < car.len; k++) {
    const r = car.r + (car.axis === 'v' ? k : 0), c = car.c + (car.axis === 'h' ? k : 0);
    deepest = Math.max(deepest, Math.min(r, c, level.rows - 1 - r, level.cols - 1 - c));
  }
  return deepest;
}

// Đi lại lời giải: đếm cơ chế được dùng, thứ tự xe ra và lúc cơ chế "kết" xuất hiện lần đầu.
function analyse(level, L, route) {
  const used = { rotate: 0, push: 0, tele: 0, wash: 0, red: 0, pyl: 0, puddle: 0 };
  const order = [];
  let state = L.start, first = null;
  for (const m of route) {
    const next = fast.apply(L, state, m);
    const f = next.flags;
    if (m[0] === 1) used.rotate++;
    if (m[0] === 2) used.pyl++;
    if (f & 2) used.push++;
    if (f & 4) used.tele++;
    if (f & 8) used.wash++;
    if (f & 16) used.puddle++;
    if (f & 32) used.red++;
    if (first === null && (m[0] !== 0 || f & 6)) first = order.length;
    if (f & 1) order.push(m[1]);
    state = next;
  }
  const depths = order.map((i) => depthOf(level, level.cars[i]));
  const half = Math.floor(depths.length / 2);
  const mean = (a) => (a.length ? a.reduce((x, y) => x + y, 0) / a.length : 0);
  return { used, order, first: first === null ? order.length : first, outside: mean(depths.slice(half)) - mean(depths.slice(0, half)) };
}

function openExits(L) {
  const set = new Set();
  for (const [m, next] of fast.moves(L, L.start)) if (next.flags & 1) set.add(m[1]);
  return set.size;
}

// Bỏ từng cơ chế đi mà lời giải không đổi độ dài thì cơ chế chỉ để trang trí.
function idle(level, spec, length) {
  const strips = [];
  if (spec.table) strips.push((v) => { v.tables = []; });
  if (spec.light) strips.push((v) => { v.lights = []; });
  if (spec.puddle) strips.push((v) => { v.muds = []; });
  if (spec.portal) strips.push((v) => { v.portals = []; });
  if (spec.pylon) strips.push((v) => { v.pylons = []; });
  if (spec.truck) strips.push((v) => { v.cars.forEach((c) => { c.truck = false; }); });
  let count = 0;
  for (const strip of strips) {
    const variant = JSON.parse(JSON.stringify(level));
    strip(variant);
    const L = fast.compile(variant);
    const result = fast.solve(L, L.start, 40000);
    if (result && result.path.length === length) count++;
  }
  return count;
}

// Điểm phạt: 0 là đạt hết yêu cầu. Kiểm rẻ trước, kiểm đắt sau.
function evaluate(level, spec, limit) {
  if (!lib.isValid(level) || !complete(level, spec)) return null;
  const L = fast.compile(level);
  if (fast.winnable(L, L.start, 8000) !== true) return null;
  let penalty = Math.max(0, spec.cars[0] - level.cars.length) * 40;
  const open = openExits(L);
  penalty += Math.max(0, open - spec.open) * 9;
  penalty += Math.max(0, level.gates.length - level.cars.length - (spec.water || 0)) * 3;
  if (penalty > limit) return { penalty, partial: true };
  let widths = [];
  if (spec.widths) {
    const result = fast.funnel(L, L.start, 4, spec.max || 90000);
    if (!result.complete) return null;
    widths = result.widths;
    widths.forEach((w, k) => { if (k < level.cars.length - 1) penalty += Math.min(30, Math.max(0, w - spec.widths[k]) * 4); });
  }
  if (penalty > limit) return { penalty, partial: true };
  const solved = fast.solve(L, L.start, spec.max || MAX_STATES);
  if (!solved) return null;
  const length = solved.path.length;
  penalty += length < spec.moves[0] ? (spec.moves[0] - length) * 8 : length > spec.moves[1] ? (length - spec.moves[1]) * 8 : 0;
  const info = analyse(level, L, solved.path);
  if (spec.extra) penalty += Math.max(0, spec.extra - (length - level.cars.length)) * 7;
  if (spec.states) penalty += Math.max(0, 1 - solved.explored / spec.states) * 18;
  for (const [name, count] of Object.entries(spec.need || {})) penalty += Math.max(0, count - info.used[name]) * 15;
  if (spec.outside) penalty += Math.max(0, spec.outside - info.outside) * 20;
  if (spec.late) penalty += Math.max(0, spec.late - info.first) * 6;
  // Kiểm kỹ thuật (đắt) chỉ khi các yêu cầu rẻ đã gần đạt.
  if (spec.check) penalty += penalty < 30 ? spec.check({ level, L, path: solved.path }) : 40;
  // Màn khó: càng sâu và càng hẹp càng tốt, kể cả khi đã đạt ngưỡng.
  const tie = spec.widths ? widths.reduce((a, b) => a + b, 0) * 0.05 - length * 0.04 : level.cars.length * 0.1 + length * 0.05;
  if (penalty > limit) return { penalty, partial: true };
  const unused = penalty < 40 ? idle(level, spec, length) : 3;
  penalty += unused * 14;
  return { penalty, rank: penalty + tie, length, open, widths, states: solved.explored, idle: unused, ...info };
}

// Lõi cho bãi lớn: lấy màn tốt nhất của một màn khó nhỏ hơn, nới bãi và thêm cơ chế còn thiếu.
function expand(spec, t, rng) {
  let level;
  if (spec.base) {
    // Lõi là một màn đã có trong game (bệ người làm đã chơi và khen).
    level = JSON.parse(fs.readFileSync(path.resolve(__dirname, `../../../Assets/_Project/Resources/Levels/level_${spec.base}.json`), 'utf8'));
  } else {
    const files = fs.existsSync(OUT) ? fs.readdirSync(OUT).filter((f) => f.startsWith(`level_${200 + spec.from}_`)) : [];
    if (!files.length) return null;
    const found = files.map((f) => JSON.parse(fs.readFileSync(path.join(OUT, f), 'utf8'))).sort((a, b) => a.score.rank - b.score.rank);
    level = JSON.parse(JSON.stringify(found[t.int(0, Math.min(2, found.length - 1))].level));
  }
  const dr = t.int(0, spec.rows - level.rows), dc = t.int(0, spec.cols - level.cols);
  const move = (x) => { x.r += dr; x.c += dc; };
  level.cars.forEach(move); level.tables.forEach(move); level.lights.forEach(move); level.muds.forEach(move); level.pylons.forEach(move);
  for (const g of level.gates) g.i += (g.side === 'l' || g.side === 'r') ? dr : dc;
  level.rows = spec.rows; level.cols = spec.cols;
  level.id = 200 + spec.n; level.name = spec.name; level.difficulty = spec.difficulty;
  const lot = emptyLot(spec, t, rng);
  for (let tries = 0; tries < 50 && level.lights.length < (spec.light || 0); tries++) {
    level.lights.push({ ...interior(level, t), phase: t.int(0, 1) });
    if (!lib.isValid(level)) level.lights.pop();
  }
  while (level.tables.length < (spec.table || 0)) level.tables.push(lot.tables[level.tables.length]);
  while (level.cars.filter((c) => c.truck).length < (spec.truck || 0)) if (!addCar(level, t, rng, true)) return null;
  const muddy = () => level.cars.filter((c) => c.mud).length;
  for (const car of level.cars) if (muddy() < (spec.mud || 0) && !car.truck) car.mud = 1;
  if (spec.water && !level.gates.some((g) => g.color === 'water')) addGate(level, { ...gateFor(level, t.pick(level.cars), t, rng), color: 'water' });
  return level;
}

function search(spec, seed, seconds) {
  const rng = lib.makeRng(seed * 7919 + spec.n * 131);
  const file = path.join(OUT, `level_${200 + spec.n}_s${seed}.json`);
  const deadline = Date.now() + seconds * 1000;
  const t = tools(spec, rng);
  let current = null, best = null, stale = 0, tried = 0, solvedAt = 0;
  while (Date.now() < deadline) {
    if (!current || stale > 2500) {
      const level = ((spec.from || spec.base) && expand(spec, t, rng))
        || randomLevel(spec, rng, Math.min(spec.cars[0], Math.max(spec.truck || 0, spec.cars[0] > 7 ? 4 : 3)));
      if (!level) continue;
      const score = evaluate(level, spec, Infinity);
      tried++;
      if (!score) continue;
      current = { level, score };
      stale = 0;
    }
    let candidate = mutate(current.level, spec, t, rng);
    if (candidate && rng() < 0.35) candidate = mutate(candidate, spec, t, rng);
    stale++;
    tried++;
    if (!candidate) continue;
    const score = evaluate(candidate, spec, current.score.penalty + 1);
    if (!score || score.partial || score.rank > current.score.rank + 0.001) continue;
    if (score.rank < current.score.rank - 0.01) stale = 0;
    current = { level: candidate, score };
    if (!best || score.rank < best.score.rank) {
      best = current;
      solvedAt = Math.round((seconds * 1000 - (deadline - Date.now())) / 1000);
      fs.writeFileSync(file, JSON.stringify({ level: best.level, score: { ...best.score, tried, seed, at: solvedAt } }));
      // Màn dễ đạt đủ thì dừng; màn khó dùng hết thời gian để siết thêm.
      if (spec.difficulty === 'normal' && !spec.widths && best.score.penalty === 0) break;
    }
  }
  if (!best) { console.log(`2-${spec.n} seed ${seed}: không tìm được (thử ${tried})`); return; }
  const s = best.score;
  console.log(`2-${spec.n} seed ${seed}: phạt ${s.penalty.toFixed(1)} · ${best.level.cars.length} xe · ${s.length} nước · ra ngay ${s.open} · phễu ${s.widths.join('/')} · ngoài→trong ${s.outside.toFixed(2)} · ${s.states} thế`);
}

module.exports = { randomLevel, evaluate, analyse, depthOf, MAX_STATES, OUT };

if (require.main === module) {
  const spec = specs.find((s) => s.n === Number(process.argv[2]));
  if (!spec) throw new Error('Không có yêu cầu cho màn ' + process.argv[2]);
  fs.mkdirSync(OUT, { recursive: true });
  search(spec, Number(process.argv[3] || 1), Number(process.argv[4] || 120));
}
