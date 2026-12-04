'use strict';
// 041 — đối chiếu fast.js với luật prototype (logic.js) trên bãi ngẫu nhiên đi ngẫu nhiên.
//   node tools/levelgen/ch2/verify.js [số-bãi]
const lib = require('../lib');
const fast = require('./fast');
const gen = require('./gen');

const runs = Number(process.argv[2] || 3000);
const rng = lib.makeRng(41);
let compared = 0, boards = 0;

for (let n = 0; n < runs; n++) {
  const spec = {
    cols: 5 + (n % 3), rows: 5 + ((n >> 2) % 3), cars: [4, 9], colors: 4,
    table: n % 3 === 0 ? 1 : 0, light: n % 4 === 0 ? 2 : 0, puddle: n % 5 === 0 ? 2 : 0,
    truck: n % 2, portal: n % 3 === 1 ? 1 : 0, pylon: n % 4 === 1 ? 1 : 0, mud: 2, water: 2,
  };
  const level = gen.randomLevel(spec, rng);
  if (!lib.isValid(level)) continue;
  boards++;
  const L = fast.compile(level);
  const reference = lib.compile(level);
  let a = L.start, b = reference.start;
  for (let step = 0; step < 60; step++) {
    const mine = [...fast.moves(L, a)];
    const theirs = [...lib.CW.nextMoves(reference.L, b)];
    const names = ['move', 'rot', 'pyl'];
    const left = mine.map(([m, s]) => describe(names[m[0]], m[1], m[2], s.r, s.c, s.v, s.mud, s.alive, s.pyl));
    const right = theirs.map(({ m, st }) => describe(m[0], m[1], m[2], st.cars.map((c) => c.r), st.cars.map((c) => c.c),
      st.cars.map((c) => (c.axis === 'v' ? 1 : 0)), st.cars.map((c) => (c.mud ? 1 : 0)), st.cars.map((c) => (c.alive ? 1 : 0)), st.pyl));
    if (left.join('\n') !== right.join('\n')) {
      console.log(JSON.stringify(level));
      console.log('fast:\n' + left.join('\n') + '\nlogic:\n' + right.join('\n'));
      process.exit(1);
    }
    compared += left.length;
    if (!mine.length) break;
    const pick = Math.floor(rng() * mine.length);
    a = mine[pick][1]; b = theirs[pick].st;
  }
}

function describe(kind, index, sign, r, c, v, mud, alive, pyl) {
  const cars = alive.map((x, i) => (x ? `${r[i]},${c[i]},${v[i]},${mud[i]}` : '-')).join(';');
  return `${kind} ${index} ${sign} | ${cars} | ${pyl.join('')}`;
}

console.log(`Khớp ${compared} nước trên ${boards} bãi.`);
