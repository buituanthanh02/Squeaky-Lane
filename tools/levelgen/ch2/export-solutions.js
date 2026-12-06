'use strict';
// 041 — chép lời giải đã kiểm của các màn rộng (id ≥ 240, dựng ngược) vào test C#, để Unity tự phát lại bằng luật thật của game.
//   node tools/levelgen/ch2/export-solutions.js
const fs = require('node:fs');
const path = require('node:path');
const ROOT = path.resolve(__dirname, '../../..');
const logs = path.join(ROOT, 'Logs/041-levels');
const all = {};
for (const f of ['mega_solutions.json', 'mega2_solutions.json']) if (fs.existsSync(path.join(logs, f))) Object.assign(all, JSON.parse(fs.readFileSync(path.join(logs, f), 'utf8')));
const order = JSON.parse(fs.readFileSync(path.join(ROOT, 'Assets/_Project/Resources/Levels/level_order.json'), 'utf8')).ids.filter((id) => id >= 240);
const rows = order.map((id) => {
  if (!all[id]) throw new Error('thiếu lời giải ' + id);
  return `            { ${id}, new[] { ${all[id].map((m) => `${m[0]},${m[1]},${m[2]}`).join(', ')} } },`;
});
const cs = `using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Core.Rules;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Tests.EditMode
{
    // 041: màn rộng (id 240+) quá lớn để bộ giải tìm; lời giải do công cụ dựng ngược (tools/levelgen/ch2) sinh và kiểm bằng luật prototype.
    // Test này phát lại đúng lời giải đó bằng luật C# thật: lệch luật giữa hai bên sẽ hiện ra ở đây. File này do export-solutions.js sinh, đừng sửa tay.
    public sealed class BigLevelSolutionTests
    {
        // Mỗi nước là bộ ba (kiểu: 0 chạy xe / 1 xoay bàn / 2 xoay trụ, chỉ số, chiều).
        private static readonly Dictionary<int, int[]> Solutions = new Dictionary<int, int[]>
        {
${rows.join('\n')}
        };

        private static IEnumerable<int> Ids() => Solutions.Keys;

        [TestCaseSource(nameof(Ids))]
        public void StoredSolution_WinsWithStatedMoves(int id)
        {
            var json = Resources.Load<TextAsset>("Levels/level_" + id).text;
            var level = LevelJsonLoader.Load(json, "level " + id, out var info);
            var flat = Solutions[id];
            Assert.That(flat.Length / 3, Is.EqualTo(info.MinMoves), "minMoves khác độ dài lời giải");
            var state = GameState.Initial(level);
            for (var i = 0; i < flat.Length; i += 3)
            {
                var move = new SolverMove((SolverMoveKind)flat[i], flat[i + 1], flat[i + 2]);
                var step = move.Apply(level, state);
                Assert.That(step.Moved, Is.True, "nước " + (i / 3 + 1) + " không đi được");
                state = step.State;
            }

            Assert.That(GameRules.IsWin(state), Is.True);
        }
    }
}
`;
fs.writeFileSync(path.join(ROOT, 'Assets/_Project/Tests/EditMode/BigLevelSolutionTests.cs'), cs, 'utf8');
console.log('Đã sinh BigLevelSolutionTests.cs cho', order.join(', '));
