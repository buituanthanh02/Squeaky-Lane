using System.Collections.Generic;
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
            { 241, new[] { 0,37,-1, 0,36,-1, 0,35,-1, 0,34,1, 0,33,1, 0,32,-1, 0,31,1, 0,30,-1, 0,29,1, 0,28,1, 0,27,-1, 0,26,-1, 0,25,1, 0,24,-1, 0,23,-1, 0,22,-1, 0,21,-1, 0,20,1, 0,19,-1, 0,18,-1, 0,17,-1, 0,16,-1, 0,15,-1, 0,14,-1, 0,13,1, 0,12,1, 0,11,1, 0,10,-1, 0,9,1, 0,8,1, 0,7,-1, 0,6,1, 0,5,1, 0,4,-1, 0,3,-1, 0,2,-1, 0,1,1, 0,0,1 } },
            { 242, new[] { 0,39,1, 0,38,1, 0,37,1, 0,36,-1, 0,35,-1, 0,34,1, 0,33,-1, 0,32,-1, 0,31,-1, 0,30,-1, 0,29,-1, 0,28,-1, 0,27,1, 0,26,-1, 0,25,-1, 0,24,-1, 0,23,-1, 0,22,1, 0,21,-1, 0,20,-1, 0,19,-1, 0,18,1, 0,17,-1, 0,16,-1, 0,15,-1, 0,14,-1, 0,13,1, 0,12,1, 0,11,-1, 0,10,1, 0,9,1, 0,8,1, 0,7,1, 0,6,1, 0,5,-1, 0,4,1, 1,3,0, 1,3,0, 1,3,0, 0,3,-1, 1,2,0, 1,2,0, 1,2,0, 0,2,-1, 1,1,0, 1,1,0, 1,1,0, 0,1,-1, 1,0,0, 0,0,-1 } },
            { 243, new[] { 0,37,1, 0,36,-1, 0,35,-1, 0,34,-1, 0,33,-1, 0,32,1, 0,31,1, 0,30,-1, 0,29,-1, 0,28,1, 0,27,-1, 0,26,-1, 0,25,1, 0,24,1, 0,23,1, 0,22,-1, 0,21,1, 0,20,1, 0,19,1, 0,18,1, 0,17,1, 0,16,1, 0,15,-1, 0,14,-1, 0,13,1, 0,12,-1, 0,11,-1, 0,10,-1, 0,9,-1, 0,8,1, 0,7,-1, 0,6,-1, 0,5,1, 0,4,-1, 0,3,1, 0,2,-1, 0,2,1, 1,2,0, 1,2,0, 1,2,0, 0,2,-1, 0,1,-1, 0,1,1, 0,1,1, 0,1,-1, 1,1,0, 0,1,-1, 0,0,-1, 0,0,1, 0,0,1, 0,0,-1, 1,0,0, 1,0,0, 1,0,0, 0,0,-1 } },
            { 244, new[] { 0,39,1, 0,38,-1, 0,37,1, 0,36,-1, 0,35,-1, 0,34,1, 0,33,-1, 0,32,-1, 0,31,1, 0,30,1, 0,29,-1, 0,28,-1, 0,27,1, 0,26,1, 0,25,-1, 0,24,-1, 0,23,1, 0,22,1, 0,21,-1, 0,20,-1, 0,19,-1, 0,18,-1, 0,17,-1, 0,16,-1, 0,15,-1, 0,14,-1, 0,13,-1, 0,12,-1, 0,11,-1, 0,10,-1, 0,9,1, 0,8,1, 0,6,-1, 0,6,1, 0,7,1, 0,4,1, 0,4,-1, 0,5,1, 0,2,-1, 0,2,1, 0,3,1, 0,0,1, 0,1,1, 0,0,1 } },
            { 245, new[] { 0,39,-1, 0,38,-1, 0,37,-1, 0,36,-1, 0,35,1, 0,34,1, 0,33,-1, 0,32,1, 0,31,-1, 0,30,1, 0,29,-1, 0,28,-1, 0,27,-1, 0,26,-1, 0,25,-1, 0,24,1, 0,23,1, 0,22,-1, 0,21,-1, 0,20,-1, 0,19,1, 0,18,1, 0,17,1, 0,16,1, 0,15,-1, 0,14,-1, 0,13,-1, 0,12,-1, 0,11,-1, 0,10,-1, 0,9,1, 0,8,-1, 0,7,1, 0,6,1, 0,5,-1, 0,4,1, 0,3,1, 0,2,1, 0,1,1, 0,0,1 } },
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
