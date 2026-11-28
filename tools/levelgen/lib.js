'use strict';
// 029 — việc chung của bộ sinh màn: đổi định dạng Unity sang luật prototype (logic.js), giải và chấm điểm.
const path = require('node:path');
const CW = require(path.resolve(__dirname, '../../docs/reference/prototype/src/logic.js'));

const MAX_STATES = 25000;

const cellTuple = ({ r, c }) => [r, c];
const faceTuple = ({ r, c, side }) => [r, c, side];
const list = (value) => value || [];

function toPrototype(data) {
  return {
    name: data.name, cols: data.cols, rows: data.rows,
    gates: list(data.gates).map(({ side, i, color }) => ({ side, i, color })),
    cars: data.cars.map(({ axis, r, c, color, len, truck, mud }) => ({ axis, r, c, color, len: len || 2, truck: !!truck, mud: mud || 0 })),
    cones: list(data.cones).map(cellTuple), muds: list(data.muds).map(cellTuple),
    sprays: list(data.sprays).map(cellTuple), tables: list(data.tables).map(cellTuple),
    paints: list(data.paints), lights: list(data.lights).map(({ r, c, phase }) => ({ r, c, phase: phase || 0 })),
    barriers: [], switches: [], splash: !!data.splash,
    portals: list(data.portals).map((p) => [faceTuple(p.a), faceTuple(p.b)]),
    pylons: list(data.pylons).map((p) => ({ r: p.r, c: p.c, o: p.o, fixed: !!p.fixed, to: p.to.map(faceTuple) })),
  };
}

// Kiểm bố cục giống LevelDefBuilder: xe trong bãi, không chồng nhau hay đè vật tường, không nằm nửa trên bàn xoay.
function isValid(data) {
  const { cols, rows } = data;
  const used = new Set();
  const take = (r, c) => {
    if (r < 0 || c < 0 || r >= rows || c >= cols) return false;
    const key = r + ',' + c;
    if (used.has(key)) return false;
    used.add(key);
    return true;
  };
  for (const car of data.cars) {
    const len = car.len || 2;
    let onTable = 0;
    for (let k = 0; k < len; k++) {
      const r = car.axis === 'h' ? car.r : car.r + k, c = car.axis === 'h' ? car.c + k : car.c;
      if (!take(r, c)) return false;
      if (list(data.tables).some((t) => r >= t.r && r <= t.r + 1 && c >= t.c && c <= t.c + 1)) onTable++;
    }
    if (onTable !== 0 && onTable !== len) return false;
  }
  for (const p of list(data.pylons)) if (!take(p.r, p.c)) return false;
  for (const p of list(data.cones)) if (!take(p.r, p.c)) return false;
  for (const p of list(data.lights)) if (!take(p.r, p.c)) return false;
  for (const p of list(data.muds)) if (!take(p.r, p.c)) return false;
  for (const t of list(data.tables)) {
    if (t.r < 0 || t.c < 0 || t.r > rows - 2 || t.c > cols - 2) return false;
    const covers = (p) => p.r >= t.r && p.r <= t.r + 1 && p.c >= t.c && p.c <= t.c + 1;
    if ([...list(data.pylons), ...list(data.lights), ...list(data.muds), ...list(data.cones)].some(covers)) return false;
  }
  const gates = new Set();
  for (const g of list(data.gates)) {
    const max = g.side === 'l' || g.side === 'r' ? rows : cols;
    const key = g.side + g.i;
    if (g.i < 0 || g.i >= max || gates.has(key)) return false;
    gates.add(key);
  }
  const faces = new Set();
  const edgeSide = { l: 'W', r: 'E', t: 'N', b: 'S' };
  for (const g of list(data.gates)) {
    const r = g.side === 't' ? 0 : g.side === 'b' ? rows - 1 : g.i;
    const c = g.side === 'l' ? 0 : g.side === 'r' ? cols - 1 : g.i;
    faces.add(r + ',' + c + ',' + edgeSide[g.side]);
  }
  const all = [...list(data.portals).flatMap((p) => [p.a, p.b]), ...list(data.pylons).flatMap((p) => p.to)];
  for (const f of all) {
    const key = f.r + ',' + f.c + ',' + f.side;
    if (faces.has(key) || f.r < 0 || f.c < 0 || f.r >= rows || f.c >= cols) return false;
    if (list(data.pylons).some((p) => p.r === f.r && p.c === f.c)) return false;
    faces.add(key);
  }
  return true;
}

function compile(data) {
  const L = CW.compile(toPrototype(data));
  return { L, start: CW.initState(L) };
}

function solve(data, maxStates = MAX_STATES) {
  const { L, start } = compile(data);
  return CW.solve(L, start, maxStates);
}

function winnable(L, state, maxStates = 20000) {
  const search = CW.winSearch(L, state, maxStates);
  let step = search.next();
  while (!step.done) step = search.next();
  return step.value;
}

// Bộ sinh số có seed (mulberry32) để chạy lại ra cùng màn.
function makeRng(seed) {
  let a = seed >>> 0;
  return () => {
    a |= 0; a = (a + 0x6D2B79F5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

// Tỉ lệ thắng khi đi bừa: càng thấp càng nhiều bẫy. Đi bừa dừng khi hết nước hoặc quá `limit` nước.
function randomWinRate(data, rng, runs = 200, limit = 40) {
  const { L, start } = compile(data);
  let wins = 0;
  for (let run = 0; run < runs; run++) {
    let state = start;
    for (let n = 0; n < limit; n++) {
      if (CW.isWin(state)) break;
      const moves = [...CW.nextMoves(L, state)];
      if (!moves.length) break;
      state = moves[Math.floor(rng() * moves.length)].st;
    }
    if (CW.isWin(state)) wins++;
  }
  return wins / runs;
}

// Trên đường ngắn nhất: trung bình bao nhiêu phần nước đi khác dẫn vào thế không còn thắng được.
function trapShare(data, moves) {
  const { L, start } = compile(data);
  let state = start, total = 0, bad = 0;
  for (const m of moves) {
    for (const next of CW.nextMoves(L, state)) {
      total++;
      const result = winnable(L, next.st, 6000);
      if (!result.win && result.exhausted) bad++;
    }
    state = apply(L, state, m);
  }
  return total ? bad / total : 0;
}

function apply(L, state, [kind, index, sign]) {
  const result = kind === 'move' ? CW.move(L, state, index, sign) : kind === 'rot' ? CW.rotate(L, state, index) : CW.rotatePylon(L, state, index);
  if (!result || !result.moved) throw new Error('Nước không hợp lệ ' + kind + ' ' + index + ' ' + sign);
  return result.state;
}

// Thứ tự khóa cố định giống các level_NN.json đang có.
function toUnity(data) {
  return {
    id: data.id, name: data.name, difficulty: data.difficulty || 'normal',
    cols: data.cols, rows: data.rows,
    gates: list(data.gates).map(({ side, i, color }) => ({ side, i, color })),
    cars: data.cars.map((c) => ({ axis: c.axis, r: c.r, c: c.c, color: c.color, len: c.len || 2, truck: !!c.truck, mud: c.mud || 0 })),
    cones: list(data.cones), muds: list(data.muds), sprays: list(data.sprays), tables: list(data.tables),
    paints: list(data.paints), lights: list(data.lights).map((l) => ({ r: l.r, c: l.c, phase: l.phase || 0 })),
    barriers: [], splash: !!data.splash, portals: list(data.portals), pylons: list(data.pylons), switches: [],
    timeLimit: data.timeLimit, minMoves: data.minMoves, solveExhausted: true,
    ...(data.lesson ? { lesson: data.lesson } : {}),
  };
}

module.exports = { CW, MAX_STATES, toPrototype, isValid, compile, solve, winnable, makeRng, randomWinRate, trapShare, apply, toUnity };
