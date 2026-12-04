'use strict';
// 041 vòng 2 — màn đệm theo góp ý của người làm: lời giải ngắn nhất phải ĐÚNG KỸ THUẬT cần tập, không chỉ đúng số nước.
const fast = require('./fast');

// Đọc lại lời giải: mỗi nước ai đi, ra/rửa/đẩy, và (nếu đỗ) dừng nhờ xe nào.
// depth = số bậc "cầu thang": đỗ tựa vào một xe mà chính xe đó cũng phải đỗ trước.
function trace(L, path) {
  const steps = [], depth = new Array(L.n).fill(0);
  let state = L.start, deepest = 0;
  for (const m of path) {
    const next = fast.apply(L, state, m);
    const f = next.flags, i = m[1];
    const step = { kind: m[0], car: i, exit: !!(f & 1), push: !!(f & 2), wash: !!(f & 8), stopper: -1 };
    if (m[0] === 0 && !(f & 7)) {
      const dir = f & 8 ? -m[2] : m[2];
      const v = next.v[i];
      const r = next.r[i] + (v ? (dir > 0 ? L.len[i] : -1) : 0), c = next.c[i] + (v ? 0 : (dir > 0 ? L.len[i] : -1));
      for (let j = 0; j < L.n; j++) {
        if (j === i || !next.alive[j]) continue;
        for (let k = 0; k < L.len[j]; k++) {
          if (next.r[j] + (next.v[j] ? k : 0) === r && next.c[j] + (next.v[j] ? 0 : k) === c) step.stopper = j;
        }
      }
      depth[i] = step.stopper >= 0 ? depth[step.stopper] + 1 : 1;
      deepest = Math.max(deepest, depth[i]);
    }
    steps.push(step);
    state = next;
  }
  return { steps, deepest };
}

const onTable = (level, car) => level.tables.some((t) => {
  const r2 = car.r + (car.axis === 'v' ? 1 : 0), c2 = car.c + (car.axis === 'h' ? 1 : 0);
  return car.len === 2 && car.r >= t.r && car.c >= t.c && r2 <= t.r + 1 && c2 <= t.c + 1;
});

// "Rửa trước": mọi lần rửa xảy ra khi bãi còn đông, và nước ra bãi hiển nhiên lúc đầu phải trả giá.
function washFirst({ L, path }) {
  const { steps } = trace(L, path);
  let exits = 0, late = 0;
  for (const s of steps) {
    if (s.wash && exits > 1) late++;
    if (s.exit) exits++;
  }
  // Đầu màn không xe nào ra được cũng đạt: người chơi buộc phải đi rửa thì mới mở được bãi.
  let trap = ![...fast.moves(L, L.start)].some(([, next]) => next.flags & 1);
  for (const [m, next] of fast.moves(L, L.start)) {
    if (!(next.flags & 1) || m[0] !== 0) continue;
    const after = fast.solve(L, next, 20000);
    // Đi nước đó rồi: hết đường thắng, hoặc phải đi thêm ít nhất 2 nước.
    if (!after || after.path.length + 1 >= path.length + 2) trap = true;
  }
  return late * 20 + (trap ? 0 : 30);
}

// "Xoay hai lần đổi làn": xe bẩn đứng sẵn trên bàn, xoay liền hai lần rồi mới đi rửa.
function laneShift({ level, L, path }) {
  const { steps } = trace(L, path);
  for (let k = 0; k + 1 < steps.length; k++) {
    const a = steps[k], b = steps[k + 1];
    if (a.kind !== 1 || b.kind !== 1 || a.car !== b.car) continue;
    if (!steps.slice(k + 2).some((s) => s.car === a.car && s.wash)) continue;
    return onTable(level, level.cars[a.car]) ? 0 : 12;
  }
  return 40;
}

const stairs = (steps) => ({ L, path }) => Math.max(0, steps - trace(L, path).deepest) * 20;

// Siêu khó quanh một bệ: xe tới bàn tự nhiên (nhiều nhất một nước đi trước khi xoay), công thức lặp cho từng xe.
function platform({ level, L, path }) {
  const { steps, deepest } = trace(L, path);
  const moved = new Array(L.n).fill(0), rotated = new Set();
  let penalty = 0;
  for (const s of steps) {
    if (s.kind === 0) moved[s.car]++;
    if (s.kind === 1 && !rotated.has(s.car)) {
      rotated.add(s.car);
      penalty += Math.max(0, moved[s.car] - 1) * 12;
    }
  }
  penalty += Math.max(0, 2 - rotated.size) * 20;
  penalty += Math.max(0, deepest - 3) * 12;
  if (!level.cars.some((c) => c.mud && onTable(level, c))) penalty += 8;
  return penalty;
}

module.exports = { trace, washFirst, laneShift, stairs, platform };
