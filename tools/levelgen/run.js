'use strict';
// 029 — chạy gen.js cho nhiều màn song song.
//   node tools/levelgen/run.js <số-giây-mỗi-màn> <số-seed> [id,id,...]
const { spawn } = require('node:child_process');
const os = require('node:os');
const path = require('node:path');
const specs = require('./specs');

const seconds = Number(process.argv[2] || 120);
const seeds = Number(process.argv[3] || 2);
const only = process.argv[4] ? process.argv[4].split(',').map(Number) : null;
const jobs = [];
for (let seed = 1; seed <= seeds; seed++) {
  for (const spec of specs) if (!only || only.includes(spec.id)) jobs.push([spec.id, seed]);
}
// Chừa lõi cho Unity.
const workers = Math.max(1, os.cpus().length - 4);
console.log(`${jobs.length} việc, ${workers} luồng, ${seconds} s mỗi việc`);

function next() {
  const job = jobs.shift();
  if (!job) return;
  const child = spawn(process.execPath, [path.join(__dirname, 'gen.js'), String(job[0]), String(job[1]), String(seconds)], { stdio: 'inherit' });
  child.on('exit', next);
}
for (let i = 0; i < workers; i++) next();
