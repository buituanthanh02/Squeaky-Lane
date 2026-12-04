'use strict';
// 041 — luật bản gọn cho việc sinh màn chương 2 (nhanh hơn logic.js vài chục lần để dò bãi lớn).
// Chỉ có cơ chế chương 2 dùng: cổng màu, cổng nước, bùn, vũng bùn, bàn xoay, đèn, xe tải, cổng tường, trụ xoay.
// verify.js đối chiếu từng nước với docs/reference/prototype/src/logic.js; màn cuối cùng vẫn được logic.js giải lại.

const SIDE_CODE = { N: 0, W: 1, S: 2, E: 3 };
const EDGE = { t: 0, b: 1, l: 2, r: 3 };
// Mặt cổng của trụ sau q lần xoay: [lệch hàng, lệch cột, cạnh của ô đứng trước mặt].
const PYL = [
  [[-1, 0, 2], [1, 0, 0]],
  [[0, -1, 3], [0, 1, 1]],
  [[1, 0, 0], [-1, 0, 2]],
  [[0, 1, 1], [0, -1, 3]],
];

function compile(d) {
  const R = d.rows, C = d.cols, n = d.cars.length;
  const L = {
    R, C, n,
    len: d.cars.map((c) => c.len || 2),
    truck: d.cars.map((c) => !!c.truck),
    color: d.cars.map((c) => c.color),
    gate: new Array(2 * (R + C)).fill(null),
    mudAt: new Int8Array(R * C).fill(-1),
    tables: d.tables || [],
    lights: d.lights || [],
    muds: d.muds || [],
    pylons: (d.pylons || []).map((p) => ({ r: p.r, c: p.c, o: p.o === 'v' ? 1 : 0, to: p.to.map((f) => [f.r, f.c, SIDE_CODE[f.side]]) })),
    portals: (d.portals || []).map((p) => [[p.a.r, p.a.c, SIDE_CODE[p.a.side]], [p.b.r, p.b.c, SIDE_CODE[p.b.side]]]),
    start: null,
    occ: new Int8Array(R * C),
  };
  for (const g of d.gates) L.gate[gateIndex(L, EDGE[g.side], g.i)] = g.color;
  L.muds.forEach((m, i) => { L.mudAt[m.r * C + m.c] = i; });
  const s = { r: [], c: [], v: [], mud: [], alive: [], muds: (1 << L.muds.length) - 1, pyl: L.pylons.map((p) => p.o), moves: 0 };
  d.cars.forEach((car) => { s.r.push(car.r); s.c.push(car.c); s.v.push(car.axis === 'v' ? 1 : 0); s.mud.push(car.mud ? 1 : 0); s.alive.push(1); });
  L.start = s;
  return L;
}

function gateIndex(L, edge, i) { return edge === 0 ? i : edge === 1 ? L.C + i : edge === 2 ? 2 * L.C + i : 2 * L.C + L.R + i; }

const clone = (s) => ({ r: s.r.slice(), c: s.c.slice(), v: s.v.slice(), mud: s.mud.slice(), alive: s.alive.slice(), muds: s.muds, pyl: s.pyl.slice(), moves: s.moves });

function occupancy(L, s, skip) {
  const g = L.occ, C = L.C;
  g.fill(-1);
  for (const p of L.pylons) g[p.r * C + p.c] = -2;
  for (const l of L.lights) if ((s.moves + (l.phase || 0)) % 2 === 1) g[l.r * C + l.c] = -2;
  for (let i = 0; i < L.n; i++) {
    if (!s.alive[i] || i === skip) continue;
    const step = s.v[i] ? C : 1;
    let at = s.r[i] * C + s.c[i];
    for (let k = 0; k < L.len[i]; k++, at += step) g[at] = i;
  }
  return g;
}

function tile(L, s, i, r, c) {
  const m = L.mudAt[r * L.C + c];
  if (m >= 0 && (s.muds >> m) & 1) { s.muds &= ~(1 << m); s.mud[i] = 1; }
}

function tryPush(L, s, truck, dr, dc, first) {
  const occ = occupancy(L, s, -1).slice();
  const list = [first], seen = new Set(list);
  for (let n = 0; n < list.length; n++) {
    const j = list[n];
    for (let k = 0; k < L.len[j]; k++) {
      const r = s.r[j] + (s.v[j] ? k : 0) + dr, c = s.c[j] + (s.v[j] ? 0 : k) + dc;
      if (r < 0 || c < 0 || r >= L.R || c >= L.C) return null;
      const o = occ[r * L.C + c];
      if (o === -2 || o === truck) return null;
      if (o >= 0 && !seen.has(o)) { seen.add(o); list.push(o); }
    }
  }
  return list;
}

function linkOf(L, s, r, c, side) {
  for (const [a, b] of L.portals) {
    if (a[0] === r && a[1] === c && a[2] === side) return b;
    if (b[0] === r && b[1] === c && b[2] === side) return a;
  }
  for (let k = 0; k < L.pylons.length; k++) {
    const p = L.pylons[k], faces = PYL[s.pyl[k] & 3];
    for (let f = 0; f < 2; f++) {
      const fr = p.r + faces[f][0], fc = p.c + faces[f][1], fs = faces[f][2], to = p.to[f];
      if (fr === r && fc === c && fs === side) return to;
      if (to[0] === r && to[1] === c && to[2] === side) return [fr, fc, fs];
    }
  }
  return null;
}

// Trả null nếu không đi được; flags: 1 ra bãi · 2 đẩy · 4 dịch chuyển · 8 rửa nước · 16 vũng bùn · 32 dừng vì đèn đỏ.
function move(L, s0, i, sign) {
  if (!s0.alive[i]) return null;
  const s = clone(s0);
  const R = L.R, C = L.C, len = L.len[i];
  const occ = occupancy(L, s0, i).slice();
  let dir = sign, bounced = false, exited = false, steps = 0, tele = false, flags = 0;

  const portal = () => {
    const v = s.v[i];
    const hr = s.r[i] + (v && dir > 0 ? len - 1 : 0), hc = s.c[i] + (!v && dir > 0 ? len - 1 : 0);
    const side = v ? (dir > 0 ? 2 : 0) : (dir > 0 ? 3 : 1);
    const to = linkOf(L, s, hr, hc, side);
    if (!to) return 0;
    if (tele) return -1;
    const dr = to[2] === 0 ? 1 : to[2] === 2 ? -1 : 0, dc = to[2] === 1 ? 1 : to[2] === 3 ? -1 : 0;
    for (let k = 0; k < len; k++) {
      const r = to[0] + dr * k, c = to[1] + dc * k;
      if (r < 0 || c < 0 || r >= R || c >= C || occ[r * C + c] !== -1) return -1;
    }
    s.v[i] = dr ? 1 : 0;
    s.r[i] = to[0] + (dr < 0 ? dr * (len - 1) : 0);
    s.c[i] = to[1] + (dc < 0 ? dc * (len - 1) : 0);
    dir = dr + dc > 0 ? 1 : -1; tele = true; steps++; flags |= 4;
    const before = s.muds;
    for (let k = 0; k < len; k++) tile(L, s, i, to[0] + dr * k, to[1] + dc * k);
    if (s.muds !== before) flags |= 16;
    return 1;
  };

  for (let guard = 0; guard < 80; guard++) {
    const v = s.v[i];
    const nr = v ? (dir > 0 ? s.r[i] + len : s.r[i] - 1) : s.r[i];
    const nc = v ? s.c[i] : (dir > 0 ? s.c[i] + len : s.c[i] - 1);
    if (nr < 0 || nc < 0 || nr >= R || nc >= C) {
      const p = portal();
      if (p === 1) continue;
      if (p === -1) break;
      const edge = v ? (dir > 0 ? 1 : 0) : (dir > 0 ? 3 : 2);
      const color = L.gate[gateIndex(L, edge, v ? s.c[i] : s.r[i])];
      if (color === 'water' && !bounced) { s.mud[i] = 0; bounced = true; dir = -dir; flags |= 8; continue; }
      if (color && color === L.color[i] && !s.mud[i]) { s.alive[i] = 0; exited = true; flags |= 1; }
      break;
    }
    const o = occ[nr * C + nc];
    let pushed = false;
    if (o >= 0) {
      const dr = v ? dir : 0, dc = v ? 0 : dir;
      const list = L.truck[i] ? tryPush(L, s, i, dr, dc, o) : null;
      if (!list) break;
      pushed = true; flags |= 2;
      for (const j of list) {
        const oldR = s.r[j], oldC = s.c[j], vj = s.v[j], lj = L.len[j];
        s.r[j] += dr; s.c[j] += dc;
        for (let k = 0; k < lj; k++) {
          const r = s.r[j] + (vj ? k : 0), c = s.c[j] + (vj ? 0 : k);
          const had = vj ? c === oldC && r >= oldR && r < oldR + lj : r === oldR && c >= oldC && c < oldC + lj;
          if (!had) tile(L, s, j, r, c);
        }
      }
    }
    if (o === -2) {
      const isPylon = L.pylons.some((p) => p.r === nr && p.c === nc);
      if (isPylon) {
        const p = portal();
        if (p === 1) continue;
      } else flags |= 32;
      break;
    }
    if (v) s.r[i] += dir; else s.c[i] += dir;
    steps++;
    const before = s.muds;
    tile(L, s, i, nr, nc);
    if (s.muds !== before) flags |= 16;
    if (pushed) break;
  }
  if (!(steps > 0 || bounced || exited)) return null;
  s.moves++;
  s.flags = flags;
  return s;
}

function rotate(L, s0, i) {
  if (!s0.alive[i] || L.len[i] !== 2 || !L.tables.length) return null;
  const r = s0.r[i], c = s0.c[i], er = r + (s0.v[i] ? 1 : 0), ec = c + (s0.v[i] ? 0 : 1);
  const t = L.tables.find((x) => r >= x.r && c >= x.c && er <= x.r + 1 && ec <= x.c + 1);
  if (!t) return null;
  const r0 = t.r + (c - t.c), c0 = t.c + 1 - (r - t.r), r1 = t.r + (ec - t.c), c1 = t.c + 1 - (er - t.r);
  const occ = occupancy(L, s0, i);
  if (occ[r0 * L.C + c0] !== -1 || occ[r1 * L.C + c1] !== -1) return null;
  const s = clone(s0);
  s.r[i] = Math.min(r0, r1); s.c[i] = Math.min(c0, c1); s.v[i] ^= 1;
  s.moves++; s.flags = 0;
  return s;
}

function pylon(L, s0, k) {
  const s = clone(s0);
  s.pyl[k] = (s.pyl[k] + 1) & 3;
  s.moves++; s.flags = 0;
  return s;
}

const apply = (L, s, m) => (m[0] === 0 ? move(L, s, m[1], m[2]) : m[0] === 1 ? rotate(L, s, m[1]) : pylon(L, s, m[1]));

function* moves(L, s) {
  for (let i = 0; i < L.n; i++) {
    if (!s.alive[i]) continue;
    for (const sign of [1, -1]) { const next = move(L, s, i, sign); if (next) yield [[0, i, sign], next]; }
    if (L.tables.length) { const next = rotate(L, s, i); if (next) yield [[1, i, 0], next]; }
  }
  for (let k = 0; k < L.pylons.length; k++) yield [[2, k, 0], pylon(L, s, k)];
}

function key(L, s) {
  let k = '';
  for (let i = 0; i < L.n; i++) k += String.fromCharCode(s.alive[i] ? 1 + ((s.r[i] * L.C + s.c[i]) * 2 + s.v[i]) * 2 + s.mud[i] : 0);
  if (L.muds.length) k += String.fromCharCode(s.muds + 1);
  for (const p of s.pyl) k += p;
  if (L.lights.length) k += s.moves & 1;
  return k;
}

const left = (s) => { let n = 0; for (const a of s.alive) n += a; return n; };

// Có đường thắng không (ưu tiên thế còn ít xe, đào sâu trước). true / false / null khi hết ngân sách.
function winnable(L, start, max) {
  const seen = new Set([key(L, start)]), buckets = [];
  const push = (s) => { const a = left(s); (buckets[a] || (buckets[a] = [])).push(s); };
  push(start);
  for (;;) {
    let b = 0;
    while (b < buckets.length && !(buckets[b] && buckets[b].length)) b++;
    if (b >= buckets.length) return false;
    const s = buckets[b].pop();
    if (b === 0) return true;
    for (const [, next] of moves(L, s)) {
      const k = key(L, next);
      if (seen.has(k)) continue;
      seen.add(k); push(next);
      if (seen.size > max) return null;
    }
  }
}

// Đường ít nước nhất (BFS, cùng thứ tự sinh nước với solver C#). Trả { path, explored } hoặc null.
function solve(L, start, max) {
  const seen = new Set([key(L, start)]);
  const states = [start], parent = [-1], via = [null];
  for (let head = 0; head < states.length; head++) {
    const s = states[head];
    if (left(s) === 0) {
      const path = [];
      for (let i = head; parent[i] >= 0; i = parent[i]) path.push(via[i]);
      return { path: path.reverse(), explored: seen.size - 1 };
    }
    for (const [m, next] of moves(L, s)) {
      const k = key(L, next);
      if (seen.has(k)) continue;
      seen.add(k);
      if (seen.size - 1 > max) return null;
      states.push(next); parent.push(head); via.push(m);
    }
    states[head] = null;
  }
  return null;
}

// Độ "phễu": với k = 1..depth, có bao nhiêu TẬP xe khác nhau có thể là k xe ra đầu tiên. Ít = phải gỡ đúng thứ tự.
function funnel(L, start, depth, max) {
  const seen = new Set([key(L, start)]), queue = [start];
  const sets = Array.from({ length: depth + 1 }, () => new Set());
  for (let head = 0; head < queue.length; head++) {
    const s = queue[head];
    queue[head] = null;
    const out = L.n - left(s);
    if (out >= 1 && out <= depth) sets[out].add(s.alive.join(''));
    if (out >= depth) continue;
    for (const [, next] of moves(L, s)) {
      const k = key(L, next);
      if (seen.has(k)) continue;
      seen.add(k); queue.push(next);
      if (seen.size > max) return { widths: sets.slice(1).map((x) => x.size), complete: false };
    }
  }
  return { widths: sets.slice(1).map((x) => x.size), complete: true };
}

module.exports = { compile, move, rotate, pylon, apply, moves, key, left, winnable, solve, funnel };
