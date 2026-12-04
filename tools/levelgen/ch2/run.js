'use strict';
// 041 — chạy gen.js song song.
//   node tools/levelgen/ch2/run.js <giây-màn-thường> <giây-màn-khó> <seed-đầu> <số-seed> [màn,màn,...]
const { spawn } = require('node:child_process');
const os = require('node:os');
const path = require('node:path');
const specs = require('./specs');

const [easySeconds, hardSeconds, firstSeed, seeds] = [2, 3, 4, 5].map((i) => Number(process.argv[i]));
const only = process.argv[6] ? process.argv[6].split(',').map(Number) : null;
const jobs = [];
for (let seed = firstSeed; seed < firstSeed + seeds; seed++) {
  for (const spec of specs) if (!only || only.includes(spec.n)) jobs.push([spec.n, seed, spec.widths || spec.long ? hardSeconds : easySeconds]);
}
// Mỗi luồng ăn vài trăm MB tới 1 GB: mặc định chỉ 3 để Unity còn RAM. Máy rảnh thì đặt LEVELGEN_WORKERS cao hơn.
const workers = Math.max(1, Math.min(os.cpus().length - 4, Number(process.env.LEVELGEN_WORKERS) || 3));
console.log(`${jobs.length} việc, ${workers} luồng`);

function next() {
  const job = jobs.shift();
  if (!job) return;
  const child = spawn(process.execPath, ['--max-old-space-size=1024', path.join(__dirname, 'gen.js'), ...job.map(String)], { stdio: 'inherit' });
  child.on('exit', next);
}
for (let i = 0; i < workers; i++) next();
