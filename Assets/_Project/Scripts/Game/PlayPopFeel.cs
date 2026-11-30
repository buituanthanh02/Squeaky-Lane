using System;
using UnityEngine;

namespace SqueakyLane.Game
{
    // 030-g: nhịp cú biến hình của nút màn (co, phồng, bọt trắng trùm, đổi nút, bọt vỡ, xu trồi lên).
    // Mọi mốc giây tính từ lúc nút bắt đầu co; chiều dài tính theo đơn vị Canvas. Nằm trong FeelConfig.
    [Serializable]
    public sealed class PlayPopFeel
    {
        [Header("Mốc chung")]
        [SerializeField, Range(0, 3), Tooltip("Trang chủ hiện ra rồi, nút giữ số màn cũ ngần này giây mới co.")] private float leadSeconds = .7f;
        [SerializeField, Range(.1f, 3), Tooltip("Lúc đổi sang nút mới, khi lớp trắng đang che kín.")] private float swapSeconds = .675f;
        [SerializeField, Range(.5f, 5), Tooltip("Lúc cả cú biến hình xong, hạt đã tắt hết.")] private float totalSeconds = 2.1f;
        [SerializeField, Tooltip("Cỡ nút theo thời gian.")] private AnimationCurve scale = Line(
            0, 1, .05f, .935f, .17f, .935f, .19f, .97f, .222f, 1.01f, .255f, 1.18f, .29f, 1.225f, .322f, 1.25f,
            .39f, 1.24f, .46f, 1.215f, .52f, 1.15f, .555f, 1.125f, .59f, 1.045f, .62f, 1);
        [SerializeField, Tooltip("Độ rõ của quầng vàng và viền sáng quanh nút cũ.")] private AnimationCurve glow = Line(.15f, 0, .255f, 1, .56f, 1, .645f, 0);
        [SerializeField, Tooltip("Độ đặc của lớp trắng phủ mặt nút.")] private AnimationCurve white = Line(
            .615f, 0, .64f, .55f, .66f, .92f, .675f, 1, .74f, .95f, .77f, .76f, .82f, .62f, .87f, .5f, .94f, .3f, .98f, .14f, 1.03f, 0);
        [SerializeField, Tooltip("Độ đậm quầng tối sau nút, để hạt sáng đọc được trên nền đường nhạt.")] private AnimationCurve shade = Line(.52f, 0, .68f, .68f, 1.2f, .58f, 1.8f, 0);

        [Header("Bọt xà phòng quanh mép nút")]
        [SerializeField, Range(0, 2), Tooltip("Bọt bắt đầu phồng ra.")] private float foamSeconds = .615f;
        [SerializeField, Range(0, 2), Tooltip("Bọt bắt đầu bay ra ngoài và tan thành bong bóng.")] private float foamBurstSeconds = .8f;
        [SerializeField, Range(.02f, .5f), Tooltip("Thời gian một cục bọt phồng đủ cỡ.")] private float foamGrowSeconds = .09f;
        [SerializeField, Range(10, 80), Tooltip("Khoảng cách hai cục bọt dọc mép nút. Nhỏ hơn thì bọt dày hơn.")] private float foamSpacing = 24;
        [SerializeField, Tooltip("Cỡ bọt nhỏ nhất và lớn nhất.")] private Vector2 foamSize = new Vector2(40, 85);
        [SerializeField, Tooltip("Quãng bay ra ngắn nhất và dài nhất.")] private Vector2 foamTravel = new Vector2(38, 164);
        [SerializeField, Tooltip("Thời gian sống khi đang bay, ngắn nhất và dài nhất.")] private Vector2 foamLife = new Vector2(.75f, 1.2f);
        [SerializeField, Range(0, 300), Tooltip("Bọt nổi lên thêm ngần này vào cuối đời.")] private float foamRise = 92;

        [Header("Sao lấp lánh")]
        [SerializeField, Range(0, 600)] private int starCount = 120;
        [SerializeField, Range(0, 2), Tooltip("Sao đầu tiên xuất hiện.")] private float starSeconds = .66f;
        [SerializeField, Tooltip("Mỗi sao trễ thêm một khoảng ngẫu nhiên trong này.")] private Vector2 starDelay = new Vector2(.04f, .19f);
        [SerializeField, Tooltip("Cỡ sao nhỏ nhất và lớn nhất.")] private Vector2 starSize = new Vector2(27, 79);
        [SerializeField, Tooltip("Quãng bay ra ngắn nhất và dài nhất.")] private Vector2 starTravel = new Vector2(38, 198);
        [SerializeField, Tooltip("Thời gian sống ngắn nhất và dài nhất.")] private Vector2 starLife = new Vector2(.72f, 1.18f);

        [Header("Xu trồi từ nút rồi bay lên ô xu")]
        [SerializeField, Range(0, 3), Tooltip("Xu đầu tiên trồi lên.")] private float coinSeconds = .8f;
        [SerializeField, Range(0, .2f), Tooltip("Hai xu trồi lên cách nhau.")] private float coinStep = .028f;
        [SerializeField, Range(.05f, 1), Tooltip("Một xu đi từ nút lên chùm.")] private float coinRiseSeconds = .34f;
        [SerializeField, Range(0, 4), Tooltip("Xu đầu tiên rời chùm bay lên ô xu.")] private float coinLeaveSeconds = 1.55f;
        [SerializeField, Range(0, .3f), Tooltip("Hai xu rời chùm cách nhau.")] private float coinLeaveStep = .065f;
        [SerializeField, Range(.1f, 2), Tooltip("Một xu bay từ chùm tới ô xu.")] private float coinFlySeconds = .5f;
        [SerializeField, Range(0, 600), Tooltip("Tâm chùm xu cao hơn tâm nút.")] private float coinHangHeight = 274;
        [SerializeField, Tooltip("Xu tản quanh tâm chùm, gần nhất và xa nhất.")] private Vector2 coinSpread = new Vector2(42, 156);
        [SerializeField, Range(.2f, 2), Tooltip("Cỡ xu so với cỡ xu bay thường.")] private float coinScale = .86f;

        public float LeadSeconds => leadSeconds;
        public float SwapSeconds => swapSeconds;
        public float TotalSeconds => totalSeconds;
        public AnimationCurve Scale => scale;
        public AnimationCurve Glow => glow;
        public AnimationCurve White => white;
        public AnimationCurve Shade => shade;
        public float FoamSeconds => foamSeconds;
        public float FoamBurstSeconds => foamBurstSeconds;
        public float FoamGrowSeconds => foamGrowSeconds;
        public float FoamSpacing => foamSpacing;
        public Vector2 FoamSize => foamSize;
        public Vector2 FoamTravel => foamTravel;
        public Vector2 FoamLife => foamLife;
        public float FoamRise => foamRise;
        public int StarCount => starCount;
        public float StarSeconds => starSeconds;
        public Vector2 StarDelay => starDelay;
        public Vector2 StarSize => starSize;
        public Vector2 StarTravel => starTravel;
        public Vector2 StarLife => starLife;
        public float CoinSeconds => coinSeconds;
        public float CoinStep => coinStep;
        public float CoinRiseSeconds => coinRiseSeconds;
        public float CoinLeaveSeconds => coinLeaveSeconds;
        public float CoinLeaveStep => coinLeaveStep;
        public float CoinFlySeconds => coinFlySeconds;
        public float CoinHangHeight => coinHangHeight;
        public Vector2 CoinSpread => coinSpread;
        public float CoinScale => coinScale;

        // Đường gấp khúc qua các cặp (giây, giá trị): đúng số đo, không tự bo cong làm lố qua đỉnh.
        private static AnimationCurve Line(params float[] pairs)
        {
            var keys = new Keyframe[pairs.Length / 2];
            for (int i = 0; i < keys.Length; i++)
            {
                float time = pairs[i * 2], value = pairs[i * 2 + 1];
                float before = i > 0 ? (value - pairs[i * 2 - 1]) / (time - pairs[i * 2 - 2]) : 0;
                float after = i < keys.Length - 1 ? (pairs[i * 2 + 3] - value) / (pairs[i * 2 + 2] - time) : 0;
                keys[i] = new Keyframe(time, value, before, after);
            }

            return new AnimationCurve(keys);
        }

        internal void Validate()
        {
            totalSeconds = Mathf.Max(totalSeconds, swapSeconds + .1f);
            foamSpacing = Mathf.Max(10, foamSpacing);
            foamGrowSeconds = Mathf.Max(.02f, foamGrowSeconds);
            coinRiseSeconds = Mathf.Max(.05f, coinRiseSeconds);
            coinFlySeconds = Mathf.Max(.1f, coinFlySeconds);
            foamLife = Vector2.Max(foamLife, new Vector2(.1f, .1f));
            starLife = Vector2.Max(starLife, new Vector2(.1f, .1f));
        }
    }
}
