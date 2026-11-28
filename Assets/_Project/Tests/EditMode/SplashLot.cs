using SqueakyLane.Core.Model;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Tests.EditMode
{
    // Bãi nhỏ dùng chung cho test: xe hồng dính bùn chạy sang phải sẽ lây bùn cho xe xanh và làm bãi kẹt.
    internal static class SplashLot
    {
        private const string Json = "{\"cols\":5,\"rows\":5,\"splash\":true,"
            + "\"gates\":[{\"side\":\"l\",\"i\":2,\"color\":\"pink\"},{\"side\":\"r\",\"i\":2,\"color\":\"water\"},{\"side\":\"t\",\"i\":3,\"color\":\"blue\"}],"
            + "\"cars\":[{\"axis\":\"h\",\"r\":2,\"c\":0,\"color\":\"pink\",\"len\":2,\"mud\":1},{\"axis\":\"v\",\"r\":1,\"c\":3,\"color\":\"blue\",\"len\":2}]}";

        public static SolverMove Trap => new SolverMove(SolverMoveKind.MoveCar, 0, 1);
        public static LevelDef Level => LevelJsonLoader.Load(Json, "bãi bùn lây");
    }
}
