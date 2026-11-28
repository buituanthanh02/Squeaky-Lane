'use strict';
// 029 — sinh một màn theo yêu cầu trong specs.js bằng leo đồi: đổi một chỗ, giữ nếu điểm không tệ đi.
//   node tools/levelgen/gen.js <id> <seed> <số-giây> [thư-mục-ra]
const fs = require('node:fs');
const path = require('node:path');
const lib = require('./lib');
const specs = require('./specs');

const COLORS = ['pink', 'blue', 'yellow', 'green', 'orange', 'purple'];
const SIDES = ['t', 'b', 'l', 'r'];

const id = Number(process.argv[2]);
const seed = Number(process.argv[3] || 1);
const seconds = Number(process.argv[4] || 120);
const outDir = process.argv[5] || path.resolve(__dirname, '../../Logs/029-levels');
const spec = specs.find((s) => s.id === id);
if (!spec) throw new Error('Không có yêu cầu cho màn ' + id);

const rng = lib.makeRng(seed * 7919 + id);
const int = (a, b) => a + Math.floor(rng() * (b - a + 1));
const pick = (items) => items[Math.floor(rng() * items.length)];
const clone = (value) => JSON.parse(JSON.stringify(value));
const palette = COLORS.slice().sort(() => rng() - 0.5).slice(0, spec.colors);

function randomCar(level, truck, color) {
  const len = truck ? 3 : 2;
  const axis = rng() < 0.5 ? 'h' : 'v';
  return {
    axis, len, truck, color: color || pick(palette), mud: 0,
    r: int(0, level.rows - (axis === 'v' ? len : 1)),
    c: int(0, level.cols - (axis === 'h' ? len : 1)),
  };
}

function interiorCell(level) {
  return { r: int(1, level.rows - 2), c: int(1, level.cols - 2) };
}

function borderFace(level) {
  const side = pick(['N', 'S', 'W', 'E']);
  if (side === 'N') return { r: 0, c: int(0, level.cols - 1), side };
  if (side === 'S') return { r: level.rows - 1, c: int(0, level.cols - 1), side };
  if (side === 'W') return { r: int(0, level.rows - 1), c: 0, side };
  return { r: int(0, level.rows - 1), c: level.cols - 1, side };
}

// Cổng ở đầu làn của xe (hoặc làn vuông góc khi có bàn xoay/cổng tường để đổi hướng).
function gateFor(level, car) {
  const turn = (level.tables.length || level.portals.length || level.pylons.length) && rng() < 0.35;
  const horizontal = (car.axis === 'h') !== Boolean(turn);
  const side = horizontal ? pick(['l', 'r']) : pick(['t', 'b']);
  const lane = turn ? int(0, (horizontal ? level.rows : level.cols) - 1) : horizontal ? car.r : car.c;
  return { side, i: lane, color: car.color };
}

function randomGate(level, color) {
  const side = pick(SIDES);
  return { side, i: int(0, (side === 'l' || side === 'r' ? level.rows : level.cols) - 1), color };
}

function addGate(level, gate) {
  level.gates = level.gates.filter((g) => !(g.side === gate.side && g.i === gate.i));
  level.gates.push(gate);
}

// Bãi trống chỉ có cơ chế; thử lại tới khi các cơ chế không đè lên nhau.
function emptyLot() {
  for (;;) {
    const level = {
      id: spec.id, name: spec.name, difficulty: spec.difficulty, cols: spec.cols, rows: spec.rows,
      gates: [], cars: [], cones: [], muds: [], sprays: [], tables: [], paints: [], lights: [], splash: false, portals: [], pylons: [],
    };
    for (let n = 0; n < (spec.table || 0); n++) level.tables.push({ r: int(1, level.rows - 3), c: int(1, level.cols - 3) });
    for (let n = 0; n < (spec.light || 0); n++) level.lights.push({ ...interiorCell(level), phase: int(0, 1) });
    for (let n = 0; n < (spec.puddle || 0); n++) level.muds.push(interiorCell(level));
    for (let n = 0; n < (spec.portal || 0); n++) level.portals.push({ a: borderFace(level), b: borderFace(level) });
    for (let n = 0; n < (spec.pylon || 0); n++) level.pylons.push({ ...interiorCell(level), o: rng() < 0.5 ? 'h' : 'v', fixed: false, to: [borderFace(level), borderFace(level)] });
    if (lib.isValid(level)) return level;
  }
}

function randomLevel() {
  const level = emptyLot();
  const count = int(spec.cars[0], spec.cars[1]);
  for (let tries = 0; tries < 600 && level.cars.length < count; tries++) {
    const car = randomCar(level, level.cars.length < (spec.truck || 0));
    level.cars.push(car);
    if (!lib.isValid(level)) level.cars.pop();
  }
  for (let n = 0; n < (spec.mud || 0) && n < level.cars.length; n++) level.cars[level.cars.length - 1 - n].mud = 1;
  for (const car of level.cars) if (!level.gates.some((g) => g.color === car.color) || rng() < 0.5) addGate(level, gateFor(level, car));
  for (let n = 0; n < (spec.water || 0) && level.cars.length; n++) addGate(level, { ...gateFor(level, pick(level.cars)), color: 'water' });
  return level;
}

function mutate(source) {
  const level = clone(source);
  const kinds = ['car', 'car', 'car', 'color', 'gate', 'gate', 'gateMove', 'mech', 'mech'];
  // Số xe là một khoảng: cho phép thêm bớt để leo từ bãi thưa (giải được) lên bãi đông.
  if (spec.cars[0] < spec.cars[1]) kinds.push('add', 'add', 'drop');
  const kind = pick(kinds);
  if (kind === 'add') {
    if (level.cars.length >= spec.cars[1]) return mutate(source);
    const car = randomCar(level, false);
    level.cars.push(car);
    addGate(level, gateFor(level, car));
  } else if (kind === 'drop') {
    if (level.cars.length <= spec.cars[0]) return mutate(source);
    const open = level.cars.map((c, i) => i).filter((i) => !level.cars[i].truck && !level.cars[i].mud);
    if (!open.length) return mutate(source);
    level.cars.splice(pick(open), 1);
  } else if (kind === 'car') {
    const i = int(0, level.cars.length - 1);
    const old = level.cars[i];
    const next = randomCar(level, old.truck, old.color);
    next.mud = old.mud;
    level.cars[i] = next;
    if (rng() < 0.4) addGate(level, gateFor(level, next));
  } else if (kind === 'color') {
    const car = pick(level.cars);
    car.color = pick(palette);
    if (!level.gates.some((g) => g.color === car.color)) addGate(level, gateFor(level, car));
    if (spec.mud && rng() < 0.4) { const other = pick(level.cars); const mud = car.mud; car.mud = other.mud; other.mud = mud; }
  } else if (kind === 'gate') {
    const car = pick(level.cars);
    addGate(level, gateFor(level, car));
    if (level.gates.length > level.cars.length + (spec.water || 0)) level.gates.splice(int(0, level.gates.length - 1), 1);
  } else if (kind === 'gateMove') {
    const g = int(0, level.gates.length - 1);
    const color = level.gates[g].color;
    level.gates.splice(g, 1);
    if (rng() < 0.7) addGate(level, randomGate(level, color));
  } else {
    const options = [];
    for (const t of level.tables) options.push(() => { t.r = int(1, level.rows - 3); t.c = int(1, level.cols - 3); });
    for (const l of level.lights) options.push(() => { Object.assign(l, interiorCell(level), { phase: int(0, 1) }); });
    for (const m of level.muds) options.push(() => Object.assign(m, interiorCell(level)));
    for (const p of level.portals) options.push(() => { p[rng() < 0.5 ? 'a' : 'b'] = borderFace(level); });
    for (const p of level.pylons) options.push(() => {
      if (rng() < 0.4) Object.assign(p, interiorCell(level));
      else p.to[int(0, 1)] = borderFace(level);
    });
    if (!options.length) return mutate(source);
    pick(options)();
  }
  return level;
}

// Mọi cơ chế và màu đã hứa phải còn trên bãi.
function complete(level) {
  const waters = level.gates.filter((g) => g.color === 'water').length;
  if (waters < Math.min(1, spec.water || 0) || waters > (spec.water || 0)) return false;
  if (level.cars.filter((c) => c.mud).length !== (spec.mud || 0)) return false;
  if (level.cars.length < spec.cars[0]) return false;
  return level.cars.every((car) => level.gates.some((g) => g.color === car.color));
}

// Bỏ cơ chế đi mà lời giải không đổi độ dài thì cơ chế chỉ để trang trí.
function decorative(level, length) {
  const tests = [];
  if (spec.table) tests.push((v) => { v.tables = []; });
  if (spec.light) tests.push((v) => { v.lights = []; });
  if (spec.puddle) tests.push((v) => { v.muds = []; });
  if (spec.portal) tests.push((v) => { v.portals = []; });
  if (spec.pylon) tests.push((v) => { v.pylons = []; });
  if (spec.truck) tests.push((v) => { v.cars.forEach((c) => { c.truck = false; }); });
  let count = 0;
  for (const strip of tests) {
    const variant = clone(level);
    strip(variant);
    const result = lib.solve(variant, 30000);
    if (result.moves && result.moves.length === length) count++;
  }
  return count;
}

function freeExits(level) {
  const { L, start } = lib.compile(level);
  let count = 0;
  for (let i = 0; i < level.cars.length; i++) {
    for (const sign of [1, -1]) {
      const result = lib.CW.move(L, start, i, sign);
      if (result && result.moved && result.exited) { count++; break; }
    }
  }
  return count;
}

const middle = (spec.min[0] + spec.min[1]) / 2;

// Điểm phạt: 0 là đạt hết. Kiểm rẻ trước, kiểm đắt chỉ chạy cho bố cục đã gần đúng.
function evaluate(level) {
  if (!lib.isValid(level) || !complete(level)) return null;
  // Tìm nhanh một đường thắng trước: bãi vô nghiệm chiếm đa số và BFS vét chúng rất lâu.
  const { L, start } = lib.compile(level);
  if (!lib.winnable(L, start, 6000).win) return null;
  const solved = lib.solve(level);
  if (!solved.moves) return null;
  const length = solved.moves.length;
  let penalty = length < spec.min[0] ? (spec.min[0] - length) * 20 : length > spec.min[1] ? (length - spec.min[1]) * 10 : 0;
  penalty += Math.abs(length - middle) * 0.5;
  if (penalty > 45) return { penalty: penalty + 200, length };
  const exits = freeExits(level);
  const allowed = spec.difficulty === 'normal' ? 2 : 1;
  penalty += Math.max(0, exits - allowed) * 8;
  const unused = level.gates.filter((g) => g.color !== 'water' && !level.cars.some((c) => c.color === g.color)).length;
  penalty += unused * 6 + Math.max(0, level.gates.length - level.cars.length - (spec.water || 0)) * 2;
  const win = lib.randomWinRate(level, lib.makeRng(id), 80, 45);
  if (win > spec.win[1]) penalty += (win - spec.win[1]) * 80;
  if (win < spec.win[0]) penalty += (spec.win[0] - win) * 80;
  if (spec.difficulty !== 'normal') penalty += win * 20;
  if (penalty > 30) return { penalty: penalty + 50, length, win };
  const idle = decorative(level, length);
  penalty += idle * 25;
  return { penalty, length, win, idle, exits, states: solved.explored, moves: solved.moves };
}

fs.mkdirSync(outDir, { recursive: true });
const file = path.join(outDir, `level_${id}_s${seed}.json`);
const deadline = Date.now() + seconds * 1000;
let best = null, current = null, stale = 0, tried = 0;
while (Date.now() < deadline) {
  const candidate = current && stale < 500 ? mutate(current.level) : randomLevel();
  if (!current || stale >= 500) { current = null; stale = 0; }
  tried++;
  const score = evaluate(candidate);
  stale++;
  if (!score) continue;
  if (!current || score.penalty <= current.score.penalty) {
    if (current && score.penalty < current.score.penalty - 0.01) stale = 0;
    current = { level: candidate, score };
  }
  if (score.moves && (!best || score.penalty < best.score.penalty)) {
    best = { level: candidate, score };
    const trap = lib.trapShare(candidate, score.moves);
    best.score.trap = trap;
    fs.writeFileSync(file, JSON.stringify({ level: best.level, score: { ...best.score, tried, seed } }));
    // Đạt đủ: không đi tìm thêm.
    if (score.idle === 0 && score.penalty <= (spec.difficulty === 'normal' ? 3 : 6) && Date.now() > deadline - seconds * 700) break;
  }
}
if (best) {
  const s = best.score;
  console.log(`màn ${id} seed ${seed}: phạt ${s.penalty.toFixed(1)} · ${s.length} nước · đi bừa ${(s.win * 100).toFixed(0)}% · bẫy ${(s.trap * 100).toFixed(0)}% · ${s.states} thế · thử ${tried}`);
} else console.log(`màn ${id} seed ${seed}: không tìm được (thử ${tried})`);
