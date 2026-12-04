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
  for (const spec of specs) if (!only || only.includes(spec.n)) jobs.push([spec.n, seed, spec.widths ? hardSeconds : easySeconds]);
}
// Chừa lõi cho Unity.
const workers = Math.max(1, os.cpus().length - 4);
console.log(`${jobs.length} việc, ${workers} luồng`);

function next() {
  const job = jobs.shift();
  if (!job) return;
  const child = spawn(process.execPath, ['--max-old-space-size=1024', path.join(__dirname, 'gen.js'), ...job.map(String)], { stdio: 'inherit' });
  child.on('exit', next);
}
for (let i = 0; i < workers; i++) next();
