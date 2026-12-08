using UnityEngine;

namespace SqueakyLane.Game
{
    [CreateAssetMenu(menuName = "Squeaky Lane/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        [SerializeField, Min(0), Tooltip("Giây nền khi màn chưa ghi đè thời gian.")]
        private float baseSeconds = 20;
        [SerializeField, Min(0), Tooltip("Giây cộng cho mỗi nước tối ưu.")]
        private float secondsPerMove = 5;
        [SerializeField, Min(.001f), Tooltip("Số giây tối đa trừ mỗi tick; tránh mất giờ khi app vừa trở lại hoặc khựng lâu.")]
        private float maxTickSeconds = .25f;
        [SerializeField, Min(0), Tooltip("Giây phạt mỗi hoàn tác có hiệu lực.")]
        private float undoPenalty = 3;
        [SerializeField, Range(0, 1), Tooltip("Tỷ lệ giờ còn lại để đạt ba sao.")]
        private float star3Ratio = .5f;
        [SerializeField, Range(0, 1), Tooltip("Tỷ lệ giờ còn lại để đạt hai sao.")]
        private float star2Ratio = .2f;
        [SerializeField, Min(1), Tooltip("FPS mục tiêu, chỉ GameBootstrap áp dụng.")]
        private int targetFps = 60;
        [SerializeField, Min(0), Tooltip("042: cạnh ngắn tối đa (pixel) game vẽ trên điện thoại; màn nét hơn thì vẽ nhỏ rồi phóng lên cho đỡ nóng máy. 0 = đúng độ phân giải máy.")]
        private int renderShortSide = 810;
        public int RenderShortSide => renderShortSide;
        [SerializeField, Min(0), Tooltip("Số màn đầu bỏ đồng hồ và không giới hạn gợi ý.")]
        private int tutorialLevelsUntimed = 0;
        [SerializeField, Min(.1f), Tooltip("Ngân sách chung tìm gợi ý/kẹt mỗi frame, giới hạn mềm theo ms.")]
        private float searchMilliseconds = 2;
        [SerializeField, Min(1), Tooltip("Hết ngân sách trạng thái chỉ là chưa kết luận, không phải kẹt.")]
        private int searchMaxStates = 300000;
        [SerializeField, Tooltip("040: chạm vào xe, nếu hướng chạm bị chặn hoặc hướng kia ra cổng ngay thì xe tự đi hướng đó (chỉ khi vẫn còn đường thắng). Vuốt không bị đổi.")]
        private bool tapAssist = true;
        public bool TapAssist => tapAssist;
        [SerializeField, Range(1, 50), Tooltip("040: lúc chạm, bộ giải được nghĩ tối đa bấy nhiêu mili giây; quá hạn thì xe đi theo nửa đã chạm.")]
        private float tapAssistMilliseconds = 12;
        public float TapAssistMilliseconds => tapAssistMilliseconds;
        [SerializeField, Range(0, .6f), Tooltip("040: giữ yên tay trên xe bấy nhiêu giây thì xe chạy luôn, không đợi nhả. 0 = đợi nhả tay.")]
        private float tapHoldSeconds = .2f;
        public float TapHoldSeconds => tapHoldSeconds;
        [SerializeField, Min(1), Tooltip("Số nước tạm tính giờ cho màn 17–19 chưa biết tối ưu.")]
        private int unknownMinimumMoves = 20;
        [SerializeField, Range(.01f, .3f), Tooltip("Ngưỡng vuốt theo cạnh màn hình ngắn, dùng khi DPI không đáng tin.")]
        private float swipeShortSideRatio = .03f;
        [SerializeField, Range(.3f, .95f), Tooltip("030: vuốt được tính khi hướng vuốt khớp trục xe ít nhất bằng này (cos góc). 0,5 = lệch tối đa 60 độ.")]
        private float swipeAxisMinDot = .5f;
        [SerializeField, Range(0, .6f), Tooltip("030: chạm trượt cạnh xe trong khoảng này (ô, ngoài collider) thì vẫn bắt xe gần nhất. 0 = phải chạm trúng.")]
        private float nearCarCells = .35f;
        [SerializeField, Range(.005f, .2f), Tooltip("030: hai ngón phải tách hoặc chụm quá phần này của cạnh ngắn màn thì mới là phóng to.")]
        private float pinchStartRatio = .025f;
        [SerializeField, Range(.02f, 1), Tooltip("035: bước dạy phóng to qua khi người chơi đã đổi mức phóng ít nhất chừng này (1 = cỡ thường).")]
        private float tutorialPinchChange = .15f;
        public float TutorialPinchChange => tutorialPinchChange;
        [SerializeField, Min(9), Tooltip("Đường kính vùng chạm nút bàn xoay, mm; cần thử máy thật.")]
        private float tableTouchMillimeters = 9;
        [SerializeField, Tooltip("Mở mọi màn cho lead thử; tắt để màn kế chỉ mở sau khi thắng màn trước theo level_order.")]
        private bool unlockAll = true;
        [SerializeField, Range(0, 1), Tooltip("Tỷ lệ giờ còn lại để đổi màu đồng hồ và báo tiếng đếm ngược.")]
        private float lowTimeRatio = .2f;
        [SerializeField, Range(0, 1), Tooltip("024: hộp Kẹt xe, Hoàn tác mất bao nhiêu phần giờ đang còn (0,5 = một nửa).")]
        private float stuckUndoTimeFraction = .5f;
        public float StuckUndoTimeFraction => stuckUndoTimeFraction;
        [SerializeField, Min(-1), Tooltip("027: số lần hoàn tác mỗi lượt chơi, nút HUD và hộp Kẹt xe dùng chung; -1 = không giới hạn. Màn không tính giờ và bãi tập luôn không giới hạn.")]
        private int undosPerAttempt = 5;
        public int UndosPerAttempt => undosPerAttempt;
        [SerializeField, Min(0), Tooltip("023: số xu thưởng mỗi lần thắng màn thường (029: dùng mua booster).")]
        private int coinsPerWin = 20;
        [SerializeField, Min(0), Tooltip("029: xu thưởng khi thắng màn Khó.")]
        private int coinsPerHardWin = 30;
        [SerializeField, Min(0), Tooltip("029: xu thưởng khi thắng màn Siêu khó.")]
        private int coinsPerSuperWin = 40;
        public int CoinsFor(LevelDifficulty difficulty) =>
            difficulty == LevelDifficulty.Super ? coinsPerSuperWin : difficulty == LevelDifficulty.Hard ? coinsPerHardWin : coinsPerWin;

        [Header("039 — Tim")]
        [SerializeField, Min(1), Tooltip("Số tim tối đa.")]
        private int maxHearts = 5;
        [SerializeField, Min(1), Tooltip("Bao lâu hồi một tim, giây (900 = 15 phút).")]
        private int heartRegenSeconds = 900;
        [SerializeField, Min(0), Tooltip("Giá mua một tim (xu).")]
        private int heartPrice = 30;
        public int MaxHearts => Mathf.Max(1, maxHearts);
        public int HeartRegenSeconds => Mathf.Max(1, heartRegenSeconds);
        public int HeartPrice => Mathf.Max(0, heartPrice);

        [Header("029 — Booster")]
        [SerializeField, Min(1), Tooltip("Màn (đếm từ 1) mở khóa Đóng băng giờ.")]
        private int freezeUnlockLevel = 5;
        [SerializeField, Min(1), Tooltip("Màn mở khóa Xe cẩu.")]
        private int craneUnlockLevel = 7;
        [SerializeField, Min(1), Tooltip("Màn mở khóa Giải hộ.")]
        private int solveUnlockLevel = 11;
        [SerializeField, Min(0), Tooltip("Số lượt tặng khi mở khóa (bước dạy dùng một lượt).")]
        private int boosterGrant = 2;
        [SerializeField, Min(0), Tooltip("Giá mua một lượt Đóng băng giờ (xu).")]
        private int freezePrice = 40;
        [SerializeField, Min(0), Tooltip("Giá mua một lượt Xe cẩu (xu).")]
        private int cranePrice = 100;
        [SerializeField, Min(0), Tooltip("Giá mua một lượt Giải hộ (xu).")]
        private int solvePrice = 120;
        [SerializeField, Min(1), Tooltip("Số giây đồng hồ đứng yên khi đóng băng.")]
        private float freezeSeconds = 10;
        [SerializeField, Min(1), Tooltip("Số nước Giải hộ đi giúp.")]
        private int solveSteps = 3;
        [SerializeField, Min(.1f), Tooltip("Ngân sách mỗi frame khi booster đang tính (ms); người chơi đang chờ nên rộng hơn dò kẹt.")]
        private float boosterSearchMilliseconds = 8;
        public int BoosterGrant => boosterGrant;
        public float FreezeSeconds => freezeSeconds;
        public int SolveSteps => solveSteps;
        public float BoosterSearchMilliseconds => boosterSearchMilliseconds;

        public int BoosterUnlockLevel(BoosterKind kind)
        {
            switch (kind)
            {
                case BoosterKind.Freeze: return freezeUnlockLevel;
                case BoosterKind.Crane: return craneUnlockLevel;
                case BoosterKind.Solve: return solveUnlockLevel;
                default: return 1;
            }
        }

        public int BoosterPrice(BoosterKind kind)
        {
            switch (kind)
            {
                case BoosterKind.Freeze: return freezePrice;
                case BoosterKind.Crane: return cranePrice;
                case BoosterKind.Solve: return solvePrice;
                default: return 0;
            }
        }
        public float BaseSeconds => baseSeconds;
        public float SecondsPerMove => secondsPerMove;
        public float MaxTickSeconds => maxTickSeconds;
        public float UndoPenalty => undoPenalty;
        public float Star3Ratio => star3Ratio;
        public float Star2Ratio => star2Ratio;
        public int TargetFps => targetFps;
        public int TutorialLevelsUntimed => tutorialLevelsUntimed;
        public float SearchMilliseconds => searchMilliseconds;
        public int SearchMaxStates => searchMaxStates;
        public int UnknownMinimumMoves => unknownMinimumMoves;
        public float SwipeShortSideRatio => swipeShortSideRatio;
        public float SwipeAxisMinDot => swipeAxisMinDot;
        public float NearCarCells => nearCarCells;
        public float PinchStartRatio => pinchStartRatio;
        public float TableTouchMillimeters => tableTouchMillimeters;
        public bool UnlockAll => unlockAll;
        [SerializeField, Tooltip("028: hiện nút DEV (đo hiệu năng, nhảy màn, xem model). Tắt trước khi đưa bản cho người ngoài.")]
        private bool devTools = true;
        public bool DevTools => devTools;
        public float LowTimeRatio => lowTimeRatio;

        private void OnValidate()
        {
            baseSeconds = Clean(baseSeconds, 0, 20);
            secondsPerMove = Clean(secondsPerMove, 0, 5);
            maxTickSeconds = Clean(maxTickSeconds, .001f, .25f);
            undoPenalty = Clean(undoPenalty, 0, 3);
            star3Ratio = Mathf.Clamp01(Clean(star3Ratio, 0, .5f));
            star2Ratio = Mathf.Min(star3Ratio, Mathf.Clamp01(Clean(star2Ratio, 0, .2f)));
            targetFps = Mathf.Max(1, targetFps);
            renderShortSide = renderShortSide <= 0 ? 0 : Mathf.Max(540, renderShortSide);
            tutorialLevelsUntimed = Mathf.Max(0, tutorialLevelsUntimed);
            coinsPerWin = Mathf.Max(0, coinsPerWin);
            coinsPerHardWin = Mathf.Max(0, coinsPerHardWin);
            coinsPerSuperWin = Mathf.Max(0, coinsPerSuperWin);
            freezeUnlockLevel = Mathf.Max(1, freezeUnlockLevel);
            craneUnlockLevel = Mathf.Max(1, craneUnlockLevel);
            solveUnlockLevel = Mathf.Max(1, solveUnlockLevel);
            boosterGrant = Mathf.Max(0, boosterGrant);
            freezePrice = Mathf.Max(0, freezePrice);
            cranePrice = Mathf.Max(0, cranePrice);
            solvePrice = Mathf.Max(0, solvePrice);
            freezeSeconds = Clean(freezeSeconds, 1, 10);
            solveSteps = Mathf.Max(1, solveSteps);
            boosterSearchMilliseconds = Clean(boosterSearchMilliseconds, .1f, 8);
            undosPerAttempt = Mathf.Max(-1, undosPerAttempt);
            stuckUndoTimeFraction = Mathf.Clamp01(Clean(stuckUndoTimeFraction, 0, .5f));
            searchMilliseconds = Clean(searchMilliseconds, .1f, 2);
            searchMaxStates = Mathf.Max(1, searchMaxStates);
            unknownMinimumMoves = Mathf.Max(1, unknownMinimumMoves);
            swipeShortSideRatio = Mathf.Clamp(Clean(swipeShortSideRatio, .01f, .03f), .01f, .3f);
            swipeAxisMinDot = Mathf.Clamp(Clean(swipeAxisMinDot, .3f, .5f), .3f, .95f);
            nearCarCells = Mathf.Clamp(Clean(nearCarCells, 0, .35f), 0, .6f);
            pinchStartRatio = Mathf.Clamp(Clean(pinchStartRatio, .005f, .025f), .005f, .2f);
            tutorialPinchChange = Mathf.Clamp(Clean(tutorialPinchChange, .02f, .15f), .02f, 1);
            tableTouchMillimeters = Clean(tableTouchMillimeters, 9, 9);
            lowTimeRatio = Mathf.Clamp01(Clean(lowTimeRatio, 0, .2f));
        }

        internal static float Clean(float value, float minimum, float fallback) => float.IsNaN(value) || float.IsInfinity(value) ? fallback : Mathf.Max(minimum, value);
    }
}
