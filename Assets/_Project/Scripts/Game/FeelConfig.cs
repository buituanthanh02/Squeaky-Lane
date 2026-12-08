using UnityEngine;
using UnityEngine.Serialization;
namespace SqueakyLane.Game
{
    [CreateAssetMenu(menuName = "Squeaky Lane/Feel Config")]
    public sealed class FeelConfig : ScriptableObject
    {
        [SerializeField, Min(.01f), Tooltip("Thời gian trượt một ô; số tạm để chơi khối.")] private float stepSeconds = .1f;
        [SerializeField, Min(.01f), Tooltip("Thời gian xe chui vào/ra cổng nước. Lượt ra cổng màu dùng Gate Pass Seconds.")] private float exitSeconds = .25f;
        [SerializeField, Min(.01f), Tooltip("Thời gian xoay bàn hoặc trụ.")] private float rotateSeconds = .25f;
        [SerializeField, Min(.01f), Tooltip("Thời gian biến mất/hiện qua portal.")] private float teleSeconds = .2f;
        [SerializeField, Min(.01f), Tooltip("Thời gian nảy nhẹ lúc dừng.")] private float bumpSeconds = .08f;
        [SerializeField, Range(0, .2f), Tooltip("Độ nảy theo ô, không ảnh hưởng luật.")] private float bumpDistance = .04f;
        [SerializeField, Min(0), Tooltip("Độ chui vào cổng nước theo ô; số tạm cho khối.")] private float waterDipCells = .6f;
        [SerializeField, Range(.1f, 1), Tooltip("Thu nhỏ giữa lúc xoay để hình không quệt xe cạnh bàn; số tạm.")] private float rotateMidScale = .65f;
        [SerializeField, Min(0), Tooltip("Chờ thêm sau khi xe cuối ra hết và phát chúc mừng; 0 là mở bảng ngay khi hoạt hình xong.")] private float winDialogDelaySeconds = 0;
        [SerializeField, Range(0, 3), Tooltip("024: phát hiện kẹt xe và xe đã dừng, chờ bao lâu (giây) rồi mở hộp Kẹt xe.")] private float stuckDialogDelaySeconds = .45f;
        public float StuckDialogDelaySeconds => stuckDialogDelaySeconds;
        [SerializeField, Range(0, 1.5f), Tooltip("038: hết giờ rồi bao lâu mới mở bảng, giây (đồng hồ phồng, xe giật).")] private float timeUpLeadSeconds = .45f;
        [SerializeField, Range(1, 1.8f), Tooltip("038: đồng hồ phồng tới cỡ nào lúc hết giờ.")] private float timeUpClockPeak = 1.3f;
        [SerializeField, Range(0, 2), Tooltip("038: độ rung camera lúc hết giờ hoặc kẹt xe (nhân với độ rung chung). 0 = không rung.")] private float loseCameraShake = .6f;
        [SerializeField, Range(0, .6f), Tooltip("038: màn đang tải mờ vào trong bao lâu, giây.")] private float loadingFadeInSeconds = .15f;
        [SerializeField, Range(0, .5f), Tooltip("038: chơi lại thì xe cũ co lại trong bao lâu, giây. 0 = biến mất ngay.")] private float boardOutSeconds = .15f;
        [SerializeField, Range(0, .6f), Tooltip("038: một xe nảy vào bãi trong bao lâu, giây. 0 = hiện ngay.")] private float boardInSeconds = .24f;
        [SerializeField, Range(0, .6f), Tooltip("038: xe đầu và xe cuối nảy vào cách nhau bao lâu, giây.")] private float boardInSpread = .18f;
        public float TimeUpLeadSeconds => timeUpLeadSeconds;
        [SerializeField, Range(.5f, 5), Tooltip("042: kẹt xe hoặc hết giờ thì chiếu sáng lý do thua bao lâu trước khi mở bảng, giây (lần đầu gặp thì đợi chạm).")] private float loseFocusSeconds = 1.8f;
        [SerializeField, Range(0, 6), Tooltip("042: ở màn gặp kẹt xe đầu tiên, lời giải thích hiện tối đa mấy lần; màn khác chỉ còn xe nháy đỏ.")] private int stuckTipRepeats = 3;
        public int StuckTipRepeats => stuckTipRepeats; public float LoseFocusSeconds => loseFocusSeconds;
        public float TimeUpClockPeak => timeUpClockPeak;
        public float LoseCameraShake => loseCameraShake;
        public float LoadingFadeInSeconds => loadingFadeInSeconds;

        [Header("039 · Ô xu (trái) và ô tim (phải) trên các bảng")]
        [SerializeField, Tooltip("Chỗ đặt so với giữa mép trên vùng an toàn.")] private Vector2 heartPillPosition = new Vector2(260, -20);
        [SerializeField] private Vector2 coinPillPosition = new Vector2(-260, -20);
        [SerializeField, Range(0, .2f), Tooltip("Tim đập khi đang hỏi.")] private float heartPulseScale = .1f;
        [SerializeField, Range(0, 2), Tooltip("Chờ sau khi hộp mở rồi mới trừ, giây.")] private float heartLossDelay = .55f;
        [SerializeField, Range(.1f, 3), Tooltip("Cú trừ tim kéo dài, giây.")] private float heartLossSeconds = 1.1f;
        [SerializeField, Range(0, 1), Tooltip("Tim phồng lúc bị trừ.")] private float heartLossPunch = .45f;
        [SerializeField, Range(0, 60), Tooltip("Tim rung ngang lúc bị trừ.")] private float heartLossShake = 16;
        [SerializeField, Range(0, 400), Tooltip("Chữ -1 rơi xuống bao xa.")] private float heartLossFall = 150;
        public Vector2 HeartPillPosition => heartPillPosition;
        public Vector2 CoinPillPosition => coinPillPosition;
        public float HeartPulseScale => heartPulseScale;
        public float HeartLossDelay => heartLossDelay;
        public float HeartLossSeconds => heartLossSeconds;
        public float HeartLossPunch => heartLossPunch;
        public float HeartLossShake => heartLossShake;
        public float HeartLossFall => heartLossFall;
        [SerializeField, Range(0, 2), Tooltip("Hộp mua tim đứng lại thêm sau khi +1, giây.")] private float heartBoughtHold = .3f;
        public float HeartBoughtHold => heartBoughtHold;
        public float BoardOutSeconds => boardOutSeconds;
        public float BoardInSeconds => boardInSeconds;
        public float BoardInSpread => boardInSpread;
        [SerializeField, Range(0, 1), Tooltip("Âm lượng SFX chung.")] private float sfxVolume = .7f;
        [SerializeField, Range(0, 1), Tooltip("032: âm lượng nhạc nền; 0 là không phát.")] private float musicVolume = .35f;
        public float MusicVolume => musicVolume;
        [SerializeField, Range(0, 1), Tooltip("033: khi xe cuối ra cổng, nhạc hạ còn bấy nhiêu phần.")] private float musicDuckLevel = .3f;
        [SerializeField, Range(0, 5), Tooltip("033: giữ nhạc nhỏ bao lâu (giây) tính từ lúc xe cuối ra cổng.")] private float musicDuckSeconds = 1.4f;
        [SerializeField, Range(.05f, 3), Tooltip("033: thời gian nhạc to trở lại (giây).")] private float musicDuckRelease = .5f;
        public float MusicDuckLevel => musicDuckLevel;
        public float MusicDuckSeconds => musicDuckSeconds;
        public float MusicDuckRelease => musicDuckRelease;
        [SerializeField, Range(1, 1.4f), Tooltip("042: nhạc trong màn nhanh tới mức này khi sắp hết giờ (1 = không đổi).")] private float musicRushPitch = 1.12f;
        [SerializeField, Range(0, 60), Tooltip("042: còn ngần này giây thì nhạc bắt đầu nhanh lên.")] private float musicRushSeconds = 10;
        public float MusicRushPitch => musicRushPitch;
        public float MusicRushSeconds => musicRushSeconds;
        [SerializeField, Range(1, 16), Tooltip("Số tiếng tối đa cùng lúc, cấp phát pool một lần.")] private int sfxVoices = 8;
        [SerializeField, Range(0, .2f), Tooltip("Tắt dần tiếng cũ khi cùng loại phát lại hoặc hết kênh, giây (0 = cắt ngay).")] private float sfxFadeSeconds = .05f;
        [SerializeField, Min(.05f), Tooltip("Khoảng cách tối thiểu giữa hai nhịp rung.")] private float hapticGapSeconds = .12f;
        [SerializeField, Min(1), Tooltip("Độ dài rung thắng/thua, ms.")] private int resultVibrationMs = 90;
        [Header("030 — Rung theo mức (số khởi điểm, chỉnh trên máy thật)")]
        [SerializeField, Min(1), Tooltip("Nhẹ: chạm xe, bàn xoay, trụ xoay, hoàn tác, booster. ms.")] private int hapticTapMs = 14;
        [SerializeField, Range(1, 255), Tooltip("Biên độ rung nhẹ (Android 26 trở lên).")] private int hapticTapAmplitude = 90;
        [SerializeField, Min(1), FormerlySerializedAs("shortVibrationMs"), Tooltip("Vừa: xe dừng hoặc ra cổng. ms.")] private int hapticBumpMs = 24;
        [SerializeField, Range(1, 255), FormerlySerializedAs("vibrationAmplitude"), Tooltip("Biên độ rung vừa.")] private int hapticBumpAmplitude = 150;
        [SerializeField, Min(1), Tooltip("Mạnh: đâm sau quãng dài, hoặc mỗi nhịp khi bị chặn. ms.")] private int hapticCrashMs = 40;
        [SerializeField, Range(1, 255), Tooltip("Biên độ rung mạnh, cũng dùng cho thắng/thua.")] private int hapticCrashAmplitude = 230;
        [SerializeField, Min(1), Tooltip("Xe trượt từ ngần này ô rồi dừng thì rung mạnh.")] private int hapticCrashCells = 2;
        [SerializeField, Min(1), Tooltip("Khoảng nghỉ giữa hai nhịp rung khi bị chặn, ms.")] private int hapticBlockedPauseMs = 45;
        [Header("042 — Sắp hết giờ và xu về ô")]
        [SerializeField, Range(1, 1.4f), Tooltip("Mỗi giây đếm ngược, ô đồng hồ phồng tới cỡ này (1 = không phồng).")] private float lowTimePulseScale = 1.14f;
        [SerializeField, Range(.1f, .9f), Tooltip("Một nhịp phồng của đồng hồ, giây.")] private float lowTimePulseSeconds = .35f;
        [SerializeField, Range(0, 60), Tooltip("Viền đỏ chỉ chớp trong ngần này giây cuối (0 = tắt viền).")] private int lowTimeEdgeSeconds = 10;
        [SerializeField, Range(0, 1), Tooltip("Độ đậm viền đỏ lúc vừa chớp.")] private float lowTimeEdgeAlpha = .55f;
        [SerializeField, Range(.1f, 1), Tooltip("Viền đỏ tan hết sau ngần này giây.")] private float lowTimeEdgeFade = .9f;
        [SerializeField, Range(0, 10), Tooltip("Rung nhẹ mỗi giây trong ngần này giây cuối (0 = không rung).")] private int lowTimeHapticSeconds = 3;
        [SerializeField, Range(0, 1), Tooltip("Xu bay về ô: 0 = mỗi đồng một nhịp rung; lớn hơn thì thưa ra (giây).")] private float coinHapticGapSeconds = 0;
        public float LowTimePulseScale => lowTimePulseScale; public float LowTimePulseSeconds => lowTimePulseSeconds;
        public int LowTimeEdgeSeconds => lowTimeEdgeSeconds; public float LowTimeEdgeAlpha => lowTimeEdgeAlpha;
        public float LowTimeEdgeFade => lowTimeEdgeFade; public int LowTimeHapticSeconds => lowTimeHapticSeconds;
        public float CoinHapticGapSeconds => coinHapticGapSeconds;
        [SerializeField, Range(0, .1f), Tooltip("Mỗi đồng xu về sau cao hơn đồng trước ngần này (0 = cùng cao độ).")] private float coinPitchStep = .035f;
        [SerializeField, Range(1, 1.6f), Tooltip("Mấy giây cuối (đúng lúc có rung) tiếng đếm ngược cao lên ngần này lần.")] private float lowTimeLastPitch = 1.25f;
        public float CoinPitchStep => coinPitchStep; public float LowTimeLastPitch => lowTimeLastPitch;
        [Header("030 — Cổng cọc chổi")]
        [SerializeField, Tooltip("Xe ra cổng thì cọc ngả và chổi quay. Tắt thì cổng đứng yên.")] private bool gatePassEnabled = true;
        [SerializeField, Range(0, 60), Tooltip("Cọc ngả ra ngoài bao nhiêu độ lúc xe qua.")] private float gatePostTilt = 34;
        [SerializeField, Range(.1f, 1.5f), Tooltip("Cọc giữ thế ngả ít nhất bấy nhiêu giây (xe dài thì lâu hơn).")] private float gateHoldSeconds = .45f;
        [SerializeField, Range(0, 2000), Tooltip("Tốc độ chổi quay lúc xe qua, độ/giây.")] private float gateSpinDegrees = 900;
        [SerializeField, Range(0, 12), Tooltip("Số bọt trắng tóe từ mỗi cọc; 0 là tắt.")] private int gateFoamCount = 4;
        public bool GatePassEnabled => gatePassEnabled;
        public float GatePostTilt => gatePostTilt;
        public float GateHoldSeconds => gateHoldSeconds;
        public float GateSpinDegrees => gateSpinDegrees;
        public int GateFoamCount => gateFoamCount;

        [Header("030 — Xe phản hồi khi chạm")]
        [SerializeField, Tooltip("Chạm xe thì nhún, hiện viền sáng, mắt nhìn theo ngón.")] private bool touchFeedbackEnabled = true;
        [SerializeField, Range(.05f, .6f), Tooltip("Nhịp nhún khi ngón chạm xe, giây.")] private float touchPressSeconds = .22f;
        [SerializeField, Range(0, .2f), Tooltip("Co chiều dài lúc nhún.")] private float touchSquashLength = .07f;
        [SerializeField, Range(0, .2f), Tooltip("Hạ chiều cao lúc nhún.")] private float touchSquashHeight = .08f;
        [SerializeField, Range(0, .2f), Tooltip("Phình ngang lúc nhún.")] private float touchSquashWidth = .09f;
        [SerializeField, Range(0, .3f), Tooltip("Xe nhích theo ngón tối đa, ô.")] private float touchLeanCells = .12f;
        [SerializeField, Range(0, 10), Tooltip("Độ rộng vòng sáng quanh xe đang chạm, pixel trên 1080 dòng, tính cả viền thường. 0 = không hiện.")] private float touchOutlineWidth = 5.6f;
        [SerializeField, Tooltip("Màu viền xe đang chạm.")] private Color touchOutlineColor = Color.white;
        [SerializeField, Range(0, .5f), Tooltip("Viền sáng giữ thêm sau khi nhả hoặc ra lệnh, giây.")] private float touchOutlineHoldSeconds = .12f;
        [Header("040 — Cảnh báo sau Hoàn tác")]
        [SerializeField, Tooltip("Màu viền xe được cảnh báo.")] private Color undoWarnColor = new Color(1, .18f, .16f, 1);
        [SerializeField, Range(0, 10), Tooltip("Độ rộng viền cảnh báo, pixel trên 1080 dòng.")] private float undoWarnWidth = 4;
        [SerializeField, Range(0, 6), Tooltip("Viền nhấp nháy bao lâu, giây. 0 = không nhấp nháy.")] private float undoWarnSeconds = 3;
        [SerializeField, Range(.1f, 1), Tooltip("Một nhịp sáng rồi tắt, giây.")] private float undoWarnBlinkSeconds = .4f;
        [SerializeField, Range(0, 8), Tooltip("Dòng chữ cảnh báo đứng bao lâu trước khi mờ, giây.")] private float undoWarnTextSeconds = 3;
        [SerializeField, Range(1, 2), Tooltip("Chữ cảnh báo to gấp mấy lần chữ thông báo thường.")] private float undoWarnTextScale = 1.4f;
        public float UndoWarnTextScale => undoWarnTextScale;
        public float UndoWarnTextSeconds => undoWarnTextSeconds;
        public Color UndoWarnColor => undoWarnColor; public float UndoWarnWidth => undoWarnWidth;
        public float UndoWarnSeconds => undoWarnSeconds; public float UndoWarnBlinkSeconds => Mathf.Max(.1f, undoWarnBlinkSeconds);
        [Header("012 — Thân và bánh (số khởi điểm Claude)")]
        [SerializeField, Tooltip("Bật nhún/chúi/rướn thân xe.")] private bool bodyEnabled = true;
        [SerializeField, Tooltip("Bật quay bánh theo quãng đường trượt.")] private bool wheelsEnabled = true;
        [SerializeField, Tooltip("Bật lún/rũ bùn; cú giật khi bị va thuộc nhóm thân xe.")] private bool mudBodyEnabled = true;
        [SerializeField, Range(-15, 0), Tooltip("Độ ngóc mũi lúc khởi hành, độ.")] private float launchPitch = -5;
        [SerializeField, Range(.01f, .5f), Tooltip("Nhịp khởi hành, giây.")] private float launchSeconds = .08f;
        [SerializeField, Range(0, 20), Tooltip("Độ chúi mũi khi phanh/va, độ.")] private float brakePitch = 8;
        [SerializeField, Range(0, 10), Tooltip("Độ bật ngược sau khi chúi, độ.")] private float brakeRebound = 3;
        [SerializeField, Range(.05f, 1), Tooltip("Tổng nhịp phanh và bật lại, giây.")] private float brakeSeconds = .22f;
        [SerializeField, Range(.5f, 1), Tooltip("Ép chiều dài khi phanh.")] private float brakeLength = .90f;
        [SerializeField, Range(1, 1.5f), Tooltip("Phình ngang khi phanh để đọc được ở góc nhìn từ trên xuống.")] private float brakeWidth = 1.06f;
        [SerializeField, Range(1, 1.5f), Tooltip("Nở chiều cao khi phanh.")] private float brakeHeight = 1.04f;
        [SerializeField, Range(.01f, .5f), Tooltip("Nhịp ép thân khi phanh, giây.")] private float squashSeconds = .10f;
        [SerializeField, Range(1, 1.5f), Tooltip("Kéo dài theo thân khi ra cổng.")] private float exitStretch = 1.10f;
        [SerializeField, Range(-15, 0), Tooltip("Độ ngóc mũi khi ra cổng, độ.")] private float exitPitch = -4;
        [SerializeField, Range(0, .2f), Tooltip("Hạ thân khi lội bùn, ô.")] private float mudSink = .03f;
        [SerializeField, Range(.5f, 1), Tooltip("Ép chiều cao lúc lội bùn.")] private float mudHeight = .97f;
        [SerializeField, Range(.01f, 1), Tooltip("Nhịp lội bùn, giây.")] private float mudSeconds = .12f;
        [SerializeField, Range(0, 20), Tooltip("Biên độ rũ bùn quanh trục thân, độ.")] private float washRoll = 6;
        [SerializeField, Range(1, 6), Tooltip("Số nhịp rũ bùn.")] private int washCycles = 3;
        [SerializeField, Range(.05f, 1), Tooltip("Tổng nhịp rũ bùn, giây.")] private float washSeconds = .35f;
        [SerializeField, Range(.01f, 1), Tooltip("Thời gian lớp bùn mờ dần, giây.")] private float mudFadeSeconds = .2f;
        [SerializeField, Range(0, .2f), Tooltip("Giật xe đứng yên bị đụng theo hướng va, ô.")] private float hitDistance = .08f;
        [SerializeField, Range(.01f, .5f), Tooltip("Nhịp xe bị đụng, giây.")] private float hitSeconds = .12f;
        [Header("012 — Hạt và camera")]
        [SerializeField, Tooltip("Bật hạt ở cổng nước/vòi xịt.")] private bool waterParticlesEnabled = true;
        [SerializeField, Tooltip("Bật bọt và lấp lánh khi ra cổng màu.")] private bool gateParticlesEnabled = true;
        [SerializeField, Tooltip("Bật bụi va.")] private bool impactParticlesEnabled = true;
        [SerializeField, Tooltip("Bật pháo giấy khi thắng.")] private bool confettiEnabled = true;
        [SerializeField, Tooltip("Bật rung camera lúc va; không đổi camera config.")] private bool shakeEnabled = true;
        [SerializeField, Range(0, .15f), Tooltip("Biên độ rung camera, đơn vị thế giới.")] private float shakeDistance = .04f;
        [SerializeField, Range(.01f, .5f), Tooltip("Nhịp rung camera, giây.")] private float shakeSeconds = .1f;
        [SerializeField, Range(1, 12), Tooltip("Số dao động trong nhịp rung camera.")] private int shakeCycles = 3;
        [SerializeField, Range(1, 160), Tooltip("Trần hạt sống chung cho cả bãi.")] private int maxLiveParticles = 120;
        [SerializeField, Range(0, 4), Tooltip("Độ cao phát pháo giấy trên bãi, ô.")] private float confettiHeight = 3;
        [SerializeField, Range(0, 2), Tooltip("Nửa góc nón phun; tỉ lệ vận tốc ngang / vận tốc lên.")] private float particleSpread = 1.2f;
        [SerializeField, Range(0, 2), Tooltip("Độ tản nguồn pháo giấy theo kích thước bãi.")] private float confettiSpread = .4f;
        [SerializeField, Range(0, 1), Tooltip("Tỉ lệ hạt nước màu xanh, còn lại trắng.")] private float waterTintRatio = .65f;
        [SerializeField, Range(0, 1), Tooltip("Tỉ lệ tia nước, còn lại hơi nước.")] private float waterJetRatio = .7f;
        [SerializeField, Tooltip("Màu nước và hơi trắng theo phiếu012.")] private Color waterColor = new Color32(79, 195, 247, 255);
        [SerializeField, Tooltip("Màu hơi nước và sao.")] private Color sparkleColor = Color.white;
        [SerializeField, Tooltip("Màu bụi khi va.")] private Color impactColor = new Color32(217, 212, 199, 255);
        [SerializeField, Tooltip("Material bùn alpha tạo sẵn bằng Core Feel; không tạo material khi Play.")] private Material mudFadeMaterial = null;
        [SerializeField, Tooltip("14 hạt/0.4s: nước + hơi.")] private ParticleFeel water = new ParticleFeel(14, .4f, .25f, 1.8f, .2f);
        [SerializeField, Tooltip("12 bọt/0.5s theo màu xe.")] private ParticleFeel bubbles = new ParticleFeel(12, .5f, .34f, 1.2f, .1f);
        [SerializeField, Tooltip("6 sao/0.5s.")] private ParticleFeel sparkles = new ParticleFeel(6, .5f, .4f, 1.4f, .1f);
        [SerializeField, Tooltip("6 bụi/0.25s.")] private ParticleFeel impact = new ParticleFeel(6, .25f, .30f, .7f, .2f);
        [SerializeField, Tooltip("30 pháo giấy/1s, 6 màu xe.")] private ParticleFeel confetti = new ParticleFeel(30, 1, .25f, 1.5f, 1);
        [Header("012 gói B — Ra cổng được rửa")]
        [SerializeField, Range(.1f, 1.5f), Tooltip("Thời gian xe lướt xuyên cổng, nhanh dần. Chỉ dùng cho sự kiện Exit; nhịp chui cổng nước vẫn theo Exit Seconds.")] private float gatePassSeconds = .5f;
        [SerializeField, Range(.05f, .6f), Tooltip("Phần cuối của lượt ra cổng dùng để thu nhỏ xe; trước đó xe giữ nguyên cỡ.")] private float gateTailRatio = .25f;
        [SerializeField, Tooltip("Bật chữ khen khi xe ra cổng (hình dáng chỉnh ở UiTheme 020).")] private bool popupTextEnabled = true;
        [SerializeField, Range(.3f, 3), Tooltip("Thời gian chữ khen tồn tại, giây.")] private float popupSeconds = 1.35f;
        [SerializeField, Range(.3f, 5), Tooltip("Hai xe ra cổng cách nhau không quá số giây này thì tính là chuỗi liên tiếp.")] private float comboWindowSeconds = 3;
        [SerializeField, Range(2, 13), Tooltip("Từ xe thứ này trong chuỗi trở đi lớp tiếng combo không to thêm.")] private int comboLoudSteps = 8;
        [SerializeField, Range(2, 13), Tooltip("Từ combo này lớp tiếng đổi sang bản lớn (có tiếng trầm và chuông).")] private int comboBigFrom = 4;
        [SerializeField, Range(0, 2), Tooltip("Hệ số âm lượng lớp tiếng combo ở combo 2.")] private float comboLayerGainMin = .6f;
        [SerializeField, Range(0, 2), Tooltip("Hệ số âm lượng lớp tiếng combo khi đã to hết cỡ.")] private float comboLayerGainMax = 1.2f;
        [SerializeField, Range(0, .15f), Tooltip("Mỗi bậc combo lớp tiếng cao thêm bao nhiêu (1 = gấp đôi tần số).")] private float comboLayerPitchStep = .035f;
        [Header("018 — Chữ Combo lúc chơi và bảng kỷ lục")]
        [SerializeField, Range(.05f, 1), Tooltip("Thời gian chữ Combo bật ra.")] private float comboPopSeconds = .28f;
        [SerializeField, Range(1, 2), Tooltip("Cỡ vọt quá lúc bật.")] private float comboPunchScale = 1.35f;
        [SerializeField, Range(.05f, 2), Tooltip("Thời gian mờ đi khi hết chuỗi.")] private float comboFadeSeconds = .3f;
        [SerializeField, Range(0, 360), Tooltip("Quầng sáng sau số xoay bao nhiêu độ mỗi giây.")] private float comboBurstDegrees = 40;
        [SerializeField, Range(0, 3), Tooltip("Hộp kết quả hiện bao lâu thì huy hiệu kỷ lục bắt đầu đóng xuống.")] private float recordIntroSeconds = .55f;
        [SerializeField, Range(.05f, 1), Tooltip("Thời gian huy hiệu rơi xuống (tiếng whoosh).")] private float recordWhooshSeconds = .26f;
        [SerializeField, Range(.1f, 2), Tooltip("Thời gian vòng xung và rung sau cú đập.")] private float recordImpactSeconds = .55f;
        [SerializeField, Range(0, 1500), Tooltip("Huy hiệu rơi từ cao bao nhiêu, đơn vị Canvas.")] private float recordDropDistance = 260;
        [SerializeField, Range(1, 5), Tooltip("Cỡ huy hiệu lúc bắt đầu rơi.")] private float recordSlamScale = 3.2f;
        [SerializeField, Range(-45, 45), Tooltip("Độ nghiêng khi huy hiệu đã đóng xuống.")] private float recordTiltDegrees = -10;
        [SerializeField, Range(0, 80), Tooltip("Biên độ rung giao diện khi đóng huy hiệu, đơn vị Canvas.")] private float recordShakeDistance = 34;
        [SerializeField, Range(0, 6), Tooltip("Rung camera bãi khi đóng huy hiệu, gấp mấy lần rung va nhẹ.")] private float recordCameraShake = 2.6f;
        [SerializeField, Range(.4f, 3), Tooltip("Một nhịp chớp của huy hiệu (không dưới 0,4 giây để khỏi gắt).")] private float recordPulseSeconds = .7f;
        [SerializeField, Range(0, .3f), Tooltip("Huy hiệu phập phồng thêm bao nhiêu.")] private float recordPulseScale = .04f;
        [Header("012 gói C — Va có lực")]
        [SerializeField, Range(2, 8), Tooltip("Xe trượt từ ngần này ô trở lên thì va mạnh nhất.")] private int impactFullCells = 5;
        [SerializeField, Range(1, 3), Tooltip("Hệ số khuếch đại va ở mức mạnh nhất; xe bị chặn ngay hoặc trượt ít có hệ số 1.")] private float impactMaxScale = 1.8f;
        [SerializeField, Range(1, 8), Tooltip("Chỉ rung camera khi xe trượt ít nhất ngần này ô trước khi va.")] private int shakeMinCells = 2;
        [SerializeField, Range(0, 12), Tooltip("Số tia sao ở đầu xe khi va nhẹ nhất.")] private int impactSparksMin = 2;
        [SerializeField, Range(0, 12), Tooltip("Số tia sao ở đầu xe khi va mạnh nhất.")] private int impactSparksMax = 7;
        [Header("014 — Xe chạy: bứt tốc, lắc khi đâm, vệt bánh, đèn (số khởi điểm Claude)")]
        [SerializeField, Range(0, 4), Tooltip("Số ô xe cần để tăng tốc từ đứng yên lên tốc độ tối đa (1/Step Seconds ô/giây). 0 = trượt đều như cũ. Mỗi lượt chạy chậm hơn đúng Accel Cells × Step Seconds giây.")] private float accelCells = .6f;
        [SerializeField, Tooltip("Bật lắc lư thân khi đâm/bị đụng.")] private bool crashWobbleEnabled = true;
        [SerializeField, Range(0, 20), Tooltip("Biên độ lắc nghiêng quanh trục thân khi đâm, độ (nhân hệ số va theo số ô đã trượt).")] private float crashWobbleDegrees = 8;
        [SerializeField, Range(0, 1), Tooltip("Lắc đầu (quay quanh trục đứng) bằng tỉ lệ này của độ nghiêng; nhìn từ trên xuống dễ thấy hơn nghiêng.")] private float crashWobbleYawRatio = .8f;
        [SerializeField, Range(.1f, 1.5f), Tooltip("Tổng thời gian lắc tắt dần, giây.")] private float crashWobbleSeconds = .5f;
        [SerializeField, Range(.5f, 6), Tooltip("Số nhịp lắc trong thời gian lắc.")] private float crashWobbleCycles = 2.5f;
        [SerializeField, Range(0, 1), Tooltip("Xe đứng yên bị đụng lắc bằng tỉ lệ này của xe đâm.")] private float hitWobbleRatio = .6f;
        [SerializeField, Tooltip("Bật vệt khói/bánh sau xe.")] private bool trailEnabled = true;
        [SerializeField, Tooltip("Material vệt bánh tạo sẵn (Art/VFX/Materials/M_TireTrail); trống = không có vệt.")] private Material tireTrailMaterial = null;
        [SerializeField, Range(.1f, 2), Tooltip("Vệt tồn tại bao lâu rồi mờ hết, giây.")] private float trailSeconds = .6f;
        [SerializeField, Range(.05f, .8f), Tooltip("Bề rộng vệt, ô.")] private float trailWidth = .4f;
        [SerializeField, Range(0, 1), Tooltip("Độ đục đầu vệt (sát xe); đuôi về 0.")] private float trailAlpha = .8f;
        [SerializeField, Tooltip("Bật tia đèn ở đầu đang chạy (trắng khi tới, đỏ khi lùi).")] private bool headlightsEnabled = true;
        [SerializeField, Tooltip("Prefab tia đèn trước (Prefabs/VFX/HeadlightBeams); +X là hướng chiếu, gốc ở đáy tia.")] private GameObject headlightPrefab = null;
        [SerializeField, Tooltip("Prefab tia đèn khi lùi (Prefabs/VFX/TaillightBeams).")] private GameObject taillightPrefab = null;
        [SerializeField, Range(1, 40), Tooltip("Tốc độ tia đèn dài ra/thu lại theo tốc độ xe, đơn vị tỉ lệ/giây.")] private float lightResponse = 10;
        [SerializeField, Range(0, .1f), Tooltip("Nâng vệt và tia đèn khỏi mặt bãi để không z-fight, ô.")] private float roadFxLift = .015f;
        [Header("014 — Bùn kiểu D: cục bùn trên nóc, giọt rơi, vệt bùn (người làm chốt 26/11)")]
        [SerializeField, Tooltip("Prefab cục bùn khối (Prefabs/VFX/MudBlob), thay tấm bùn phẳng của prefab xe; trống = giữ tấm cũ.")] private GameObject mudBlobPrefab = null;
        [SerializeField, Tooltip("Material vệt bánh khi xe dính bùn (Art/VFX/Materials/M_MudTrail); trống = vệt trắng như thường.")] private Material mudTrailMaterial = null;
        [SerializeField, Tooltip("Các kiểu vẩy bùn (Prefabs/VFX/MudSplat_N), mỗi xe lấy theo chỉ số xe; có thì dùng thay cho Mud Blob Prefab.")] private GameObject[] mudSplatPrefabs = System.Array.Empty<GameObject>();
        private const float DefaultMudSplatScale = 1.5f;
        [SerializeField, Tooltip("022: material lớp bùn phủ sát thân xe (Art/VFX/Mud). Có thì thay cho cục bùn khối; trống = kiểu cũ.")] private Material mudOverlayMaterial = null;
        public Material MudOverlayMaterial => mudOverlayMaterial;
        [SerializeField, Range(.5f, 2.5f), Tooltip("Phóng to vẩy bùn trên mui (giữ nguyên bố cục); to hơn thì dễ thấy trên điện thoại, nhưng giọt chảy sẽ thòng ra ngoài thân.")] private float mudSplatScale = DefaultMudSplatScale;
        [Header("014 — Trạm rửa: xe bò chậm qua ô vòi xịt, chổi quay, xịt bọt")]
        [SerializeField, Range(0, 1.5f), Tooltip("Thời gian xe bò qua ô vòi xịt khi đang dính bùn, giây (bình thường 1 ô mất Step Seconds). 0 = tắt, chạy thường.")] private float washCrawlSeconds = .7f;
        [SerializeField, Range(0, 1), Tooltip("Bùn bắt đầu trôi sau bao nhiêu giây kể từ lúc xe vào ô rửa (chổi cần chạm xe trước).")] private float washMudDelaySeconds = .2f;
        [SerializeField, Range(.05f, 1), Tooltip("Bùn trôi hết trong bao nhiêu giây ở trạm rửa (cổng nước/lúc khác vẫn theo Mud Fade Seconds).")] private float washMudFadeSeconds = .4f;
        [SerializeField, Range(0, 1440), Tooltip("Tốc độ quay chổi lăn khi đang rửa, độ/giây.")] private float washRollerSpinDegrees = 720;
        [Header("028 — Mái trạm rửa: lúc trống chỉ rỉ ít bong bóng, có xe mới bùng mưa bong bóng")]
        [SerializeField, Range(0, 10), Tooltip("Số bong bóng mỗi giây khi trạm đang trống.")] private float washIdleBubbleRate = .8f;
        [SerializeField, Range(.1f, 1.5f), Tooltip("Cỡ bong bóng lúc trống, so với cỡ trong prefab.")] private float washIdleBubbleSize = .45f;
        [SerializeField, Range(0, 60), Tooltip("Số bong bóng mỗi giây khi xe đang trong trạm.")] private float washRainBubbleRate = 26;
        [SerializeField, Range(.1f, 2), Tooltip("Cỡ bong bóng lúc rửa, so với cỡ trong prefab.")] private float washRainBubbleSize = 1.05f;
        [SerializeField, Range(0, 30), Tooltip("Số bong bóng bật ra ngay khi xe vào trạm.")] private int washRainBurst = 10;
        [SerializeField, Range(0, 2), Tooltip("Mưa bong bóng còn kéo dài bao lâu sau khi xe rửa xong, giây.")] private float washRainTailSeconds = .5f;
        [Header("028 — Màn đang tải (mở game, vào màn, về menu); Chơi lại chỉ chớp đen")]
        [SerializeField, Range(0, 3), Tooltip("Thời gian màn đang tải khi mở game, giây. 0 = không hiện.")] private float startLoadingSeconds = 1.4f;
        [SerializeField, Range(0, 3), Tooltip("Thời gian màn đang tải khi vào màn hoặc về menu, giây. 0 = chỉ chớp đen như cũ.")] private float loadingSeconds = .85f;
        [SerializeField, Range(0, 1), Tooltip("Thời gian màn đang tải mờ đi, giây.")] private float loadingFadeSeconds = .22f;
        [Header("029 — Booster")]
        [SerializeField, Range(0, 1), Tooltip("Giải hộ: nghỉ giữa hai nước máy đi, giây (để người chơi kịp thấy).")] private float solveStepPauseSeconds = .18f;
        // 036-d: xe cẩu lái vào theo đường quanh bãi (đổi tên hai ô cũ: "chạy vào" thành lái vào, "đưa xe ra" thành chở ra).
        [SerializeField, Range(.45f, 3), FormerlySerializedAs("craneEnterSeconds"), Tooltip("Xe cẩu: lái vào từ lối ra phía trên tới điểm đường gần xe, tối đa bao nhiêu giây (đường ngắn thì nhanh hơn, theo tốc độ ô/giây bên dưới).")] private float craneDriveInSeconds = 2.8f;
        [SerializeField, Range(2, 30), Tooltip("Xe cẩu: tốc độ lái vào và chở ra, ô/giây (đường dài thì bị giới hạn bởi số giây tối đa).")] private float craneDriveCellsPerSecond = 7;
        [SerializeField, Range(.05f, 2), Tooltip("Xe cẩu: cần vươn tới trên đầu xe cần gắp, giây.")] private float craneReachSeconds = .45f;
        [SerializeField, Range(.05f, 2), Tooltip("Xe cẩu: thả đầu gắp xuống xe, giây.")] private float craneLowerSeconds = .3f;
        [SerializeField, Range(.05f, 2), Tooltip("Xe cẩu: càng kẹp lại, xe nhún, giây.")] private float craneGripSeconds = .18f;
        [SerializeField, Range(.05f, 2), Tooltip("Xe cẩu: nhấc xe lên, giây.")] private float craneLiftSeconds = .34f;
        [SerializeField, Range(.05f, 2), Tooltip("Xe cẩu: thu cần, đưa xe bị cẩu về trên đầu xe cẩu, giây.")] private float craneRetractSeconds = .4f;
        [SerializeField, Range(.1f, 2), Tooltip("Xe cẩu: quay đầu tại chỗ nửa vòng để chạy ra, giây.")] private float craneTurnSeconds = .5f;
        [SerializeField, Range(.45f, 3), FormerlySerializedAs("craneCarrySeconds"), Tooltip("Xe cẩu: chở xe ra khuất màn, tối đa bao nhiêu giây.")] private float craneDriveOutSeconds = 2.8f;
        [SerializeField, Range(0, 3), Tooltip("Xe cẩu: đáy xe được nhấc cao bao nhiêu ô.")] private float craneLiftCells = .95f;
        [SerializeField, Range(0, 30), Tooltip("Xe cẩu: xe đung đưa khi được đưa đi, độ.")] private float craneSwayDegrees = 8;
        [SerializeField, Range(.4f, 1), Tooltip("Xe cẩu: cỡ cả xe cẩu so với bản gốc (dài 1,75 ô); đường quanh bãi chỉ rộng ~0,7 ô nên cần thu nhỏ.")] private float craneTruckScale = .8f;
        [SerializeField, Range(0, 2), Tooltip("Xe cẩu: xe bị cẩu nằm lệch khỏi tâm xe cẩu về phía bãi bao nhiêu ô (để cần không xuyên qua xe).")] private float craneCarrySideCells = .8f;
        [SerializeField, Range(1.4f, 3), Tooltip("Xe cẩu: độ cao đầu gắp lúc chở xe (đáy xe cao hơn thân xe cẩu).")] private float craneCarryHeight = 2.05f;
        public float SolveStepPauseSeconds => solveStepPauseSeconds;
        public float CraneDriveInSeconds => craneDriveInSeconds;
        public float CraneDriveCellsPerSecond => craneDriveCellsPerSecond;
        public float CraneReachSeconds => craneReachSeconds;
        public float CraneLowerSeconds => craneLowerSeconds;
        public float CraneGripSeconds => craneGripSeconds;
        public float CraneLiftSeconds => craneLiftSeconds;
        public float CraneRetractSeconds => craneRetractSeconds;
        public float CraneTurnSeconds => craneTurnSeconds;
        public float CraneDriveOutSeconds => craneDriveOutSeconds;
        public float CraneLiftCells => craneLiftCells;
        public float CraneSwayDegrees => craneSwayDegrees;
        public float CraneTruckScale => craneTruckScale;
        public float CraneCarrySideCells => craneCarrySideCells;
        public float CraneCarryHeight => craneCarryHeight;

        // 036-e: Hoàn tác tua ngược.
        [SerializeField, Range(.1f, 1.5f), Tooltip("Hoàn tác: xe chạy lùi về chỗ cũ trong bao lâu, giây.")] private float undoRewindSeconds = .45f;
        [SerializeField, Range(0, .3f), Tooltip("Hoàn tác: tới nơi thì trườn quá đà bao nhiêu ô rồi về lại (0 = không nhún).")] private float undoLandBump = .08f;
        [SerializeField, Range(0, 2), Tooltip("Hoàn tác: số giây bị trừ bay từ xe lên đồng hồ trong bao lâu, giây (0 = không hiện).")] private float undoPenaltySeconds = .8f;
        [SerializeField, Range(.5f, 3), Tooltip("Hoàn tác: cỡ chữ số giây bị trừ so với chữ đồng hồ.")] private float undoPenaltyScale = 1.25f;
        [SerializeField, Tooltip("Hoàn tác: màu số giây bị trừ.")] private Color undoPenaltyColor = new Color(1f, .42f, .36f, 1);
        public float UndoRewindSeconds => undoRewindSeconds;
        public float UndoLandBump => undoLandBump;
        public float UndoPenaltySeconds => undoPenaltySeconds;
        public float UndoPenaltyScale => undoPenaltyScale;
        public Color UndoPenaltyColor => undoPenaltyColor;

        [Header("029 — Vệt lóa kéo ngang nút màn ở trang chủ")]
        [SerializeField, Range(.5f, 10), Tooltip("Hai lần lóa cách nhau, giây.")] private float shinePeriodSeconds = 3.3f;
        [SerializeField, Range(.1f, 3), Tooltip("Một vệt đi hết nút trong bao lâu, giây.")] private float shineSweepSeconds = .8f;
        [SerializeField, Range(.05f, 1), Tooltip("Bề rộng vệt so với bề ngang nút.")] private float shineWidth = .34f;
        [SerializeField, Range(0, 1), Tooltip("Độ đậm ở giữa vệt.")] private float shineAlpha = .55f;
        [SerializeField, Range(-60, 60), Tooltip("Độ nghiêng của vệt, độ.")] private float shineTilt = -22;
        public float ShinePeriodSeconds => shinePeriodSeconds;
        public float ShineSweepSeconds => shineSweepSeconds;
        public float ShineWidth => shineWidth;
        public float ShineAlpha => shineAlpha;
        public float ShineTilt => shineTilt;

        [Header("030 — Thanh tab ở menu")]
        [SerializeField, Range(0, .9f), Tooltip("Hộp chọn lún bớt khi đang ở giữa hai tab.")] private float tabDip = .55f;
        [SerializeField, Range(.05f, .6f), Tooltip("Thời gian cú nảy khi hộp tới tab mới, giây.")] private float tabPopSeconds = .18f;
        [SerializeField, Range(0, .3f), Tooltip("Hộp nhô lố thêm lúc nảy.")] private float tabPopRise = .12f;
        [SerializeField, Range(0, .4f), Tooltip("Biểu tượng phóng lố thêm lúc nảy.")] private float tabIconPop = .12f;
        [SerializeField, Range(.7f, 1), Tooltip("Cỡ biểu tượng khi đang giữ tab.")] private float tabPressScale = .88f;
        public float TabDip => tabDip;
        public float TabPopSeconds => tabPopSeconds;
        public float TabPopRise => tabPopRise;
        public float TabIconPop => tabIconPop;
        public float TabPressScale => tabPressScale;

        [Header("030 — Nút màn biến hình sau khi thắng")]
        [SerializeField] private PlayPopFeel playPop = new PlayPopFeel();
        public PlayPopFeel PlayPop => playPop;

        [Header("029 — Đóng băng giờ")]
        [SerializeField, Range(.05f, 2), Tooltip("Lớp băng hiện lên và tan đi, giây.")] private float frostFadeSeconds = .35f;
        [SerializeField, Range(.05f, 3), Tooltip("Tinh thể ở bốn góc mọc ra, giây.")] private float frostGrowSeconds = .6f;
        [SerializeField, Range(0, 1), Tooltip("Cỡ tinh thể góc lúc bắt đầu mọc (1 = cỡ đầy đủ).")] private float frostCornerStartScale = .45f;
        [SerializeField, Range(0, 80), Tooltip("Số bông và đốm tuyết trôi cùng lúc.")] private int frostFlakeCount = 34;
        [SerializeField, Tooltip("Cỡ bông tuyết nhỏ nhất và lớn nhất (đơn vị canvas 1080×1920).")] private Vector2 frostFlakeSize = new Vector2(30, 96);
        [SerializeField, Tooltip("Tốc độ rơi chậm nhất và nhanh nhất (đơn vị canvas mỗi giây).")] private Vector2 frostFlakeFall = new Vector2(55, 150);
        [SerializeField, Range(0, 200), Tooltip("Bông tuyết lắc ngang xa nhất (đơn vị canvas).")] private float frostFlakeSway = 46;
        [SerializeField, Range(0, 180), Tooltip("Tốc độ xoay lớn nhất của bông tuyết, độ mỗi giây.")] private float frostFlakeSpin = 45;
        [SerializeField, Range(0, 1), Tooltip("Độ đậm của bông tuyết ở giữa màn hình (để bãi xe vẫn đọc rõ).")] private float frostCenterAlpha = .55f;
        public float FrostFadeSeconds => frostFadeSeconds;
        public float FrostGrowSeconds => frostGrowSeconds;
        public float FrostCornerStartScale => frostCornerStartScale;
        public int FrostFlakeCount => frostFlakeCount;
        public Vector2 FrostFlakeSize => frostFlakeSize;
        public Vector2 FrostFlakeFall => frostFlakeFall;
        public float FrostFlakeSway => frostFlakeSway;
        public float FrostFlakeSpin => frostFlakeSpin;
        public float FrostCenterAlpha => frostCenterAlpha;

        [Header("036 — Tia sáng từ nút Đóng băng lên đồng hồ")]
        [SerializeField, Range(.1f, 1.2f), Tooltip("Đầu tia bay từ nút tới đồng hồ, giây.")] private float beamSeconds = .4f;
        [SerializeField, Range(0, 400), Tooltip("Đường bay cong ra bao xa khỏi đường thẳng (đơn vị canvas); 0 là bay thẳng.")] private float beamArc = 130;
        [SerializeField, Range(.01f, .1f), Tooltip("Mỗi đốm đuôi chậm hơn đốm trước bao lâu, giây.")] private float beamTrailSpacing = .03f;
        [SerializeField, Tooltip("Cỡ đầu tia và cỡ đốm đuôi đầu tiên (đơn vị canvas); đuôi nhỏ dần.")] private Vector2 beamSize = new Vector2(96, 56);
        [SerializeField, Range(.05f, 1), Tooltip("Vòng sáng nổ ra ở đồng hồ khi tia tới, giây.")] private float beamFlashSeconds = .35f;
        [SerializeField, Range(60, 600), Tooltip("Cỡ vòng sáng ở đồng hồ lúc nổ to nhất (đơn vị canvas).")] private float beamFlashSize = 300;
        [SerializeField, Range(1, 2), Tooltip("Số lượt trên ô booster phồng lên bao nhiêu lần khi vừa bị trừ.")] private float badgePopScale = 1.45f;
        [SerializeField, Range(.05f, 1), Tooltip("Thời gian số lượt phồng rồi lắng lại, giây.")] private float badgePopSeconds = .3f;
        [Header("040 — Đóng băng chọn trước: nạp vào nút rồi mới bắn")]
        [SerializeField, Range(80, 600), Tooltip("Cỡ biểu tượng khi hiện giữa màn (đơn vị canvas).")] private float loadSize = 280;
        [SerializeField, Range(.05f, 1), Tooltip("Thời gian biểu tượng bung ra, giây.")] private float loadPopSeconds = .25f;
        [SerializeField, Range(.2f, 3), Tooltip("Thời gian bay kiểu bóng xì hơi, giây.")] private float loadFlightSeconds = 1.35f;
        [SerializeField, Range(.1f, 1.5f), Tooltip("Thời gian bị hút méo vào nút, giây.")] private float loadSuckSeconds = .55f;
        [SerializeField, Range(0, 500), Tooltip("Vòng lượn rộng bao nhiêu (đơn vị canvas).")] private float loadRadius = 220;
        [SerializeField, Range(0, 5), Tooltip("Số vòng lượn.")] private float loadLoops = 1;
        [SerializeField, Range(0, .6f), Tooltip("Nút phồng thêm bao nhiêu khi nạp xong.")] private float loadPunchScale = .25f;
        [SerializeField, Range(.05f, .8f), Tooltip("Thời gian nút phồng rồi lắng, giây.")] private float loadPunchSeconds = .25f;
        [SerializeField, Range(0, 3), Tooltip("Biểu tượng đứng yên giữa nền tối bao lâu trước khi bay, giây.")] private float loadHoldSeconds = 1f;
        [SerializeField, Range(.05f, 1), Tooltip("Nền tối và vầng sao tan hết trong bao lâu rồi mới bay, giây.")] private float loadDimFadeSeconds = .3f;
        [SerializeField, Range(0, 1), Tooltip("Độ tối của nền.")] private float loadDimAlpha = .86f;
        [SerializeField, Tooltip("Quầng sáng, tia và ngôi sao của vầng sao sau lưng biểu tượng.")] private Sprite loadHaloGlow = null, loadHaloRays = null, loadHaloStar = null;
        [SerializeField, Range(0, 20), Tooltip("Số ngôi sao trên vầng.")] private int loadStarCount = 10;
        [SerializeField, Range(50, 500), Tooltip("Bán kính vầng sao (đơn vị canvas).")] private float loadStarRadius = 230;
        public float LoadHoldSeconds => loadHoldSeconds;
        public float LoadDimFadeSeconds => loadDimFadeSeconds;
        public float LoadDimAlpha => loadDimAlpha;
        public Sprite LoadHaloGlow => loadHaloGlow;
        public Sprite LoadHaloRays => loadHaloRays;
        public Sprite LoadHaloStar => loadHaloStar;
        public int LoadStarCount => loadStarCount;
        public float LoadStarRadius => loadStarRadius;
        public float LoadSize => loadSize;
        public float LoadPopSeconds => loadPopSeconds;
        public float LoadFlightSeconds => loadFlightSeconds;
        public float LoadSuckSeconds => loadSuckSeconds;
        public float LoadRadius => loadRadius;
        public float LoadLoops => loadLoops;
        public float LoadPunchScale => loadPunchScale;
        public float LoadPunchSeconds => loadPunchSeconds;
        [Header("040 — Pháo hoa tuyết (ảnh do Antigravity tạo); để trống thì dùng tia sáng cũ")]
        [SerializeField, Tooltip("Quả cầu tuyết bay lên.")] private Sprite fireworkBall = null;
        [SerializeField, Tooltip("Cú chớp nổ quanh đồng hồ.")] private Sprite fireworkFlash = null;
        [SerializeField, Tooltip("Các hạt tuyết, tinh thể bung ra khi nổ.")] private Sprite[] fireworkBits = System.Array.Empty<Sprite>();
        [SerializeField, Range(60, 500), Tooltip("Cỡ quả cầu (đơn vị canvas).")] private float fireworkBallSize = 170;
        [SerializeField, Range(100, 1000), Tooltip("Cỡ cú chớp lúc to nhất; chỉ quanh đồng hồ.")] private float fireworkFlashSize = 520;
        [SerializeField, Range(0, 60), Tooltip("Số hạt bung ra.")] private int fireworkBitCount = 22;
        [SerializeField, Tooltip("Cỡ hạt nhỏ nhất và lớn nhất.")] private Vector2 fireworkBitSize = new Vector2(34, 92);
        [SerializeField, Range(50, 600), Tooltip("Hạt bung xa nhất bao nhiêu (đơn vị canvas).")] private float fireworkSpread = 290;
        [SerializeField, Range(0, 300), Tooltip("Hạt rơi thêm xuống trong lúc tan.")] private float fireworkFall = 90;
        [SerializeField, Range(.2f, 2), Tooltip("Hạt bay và tan trong bao lâu, giây.")] private float fireworkSeconds = .9f;
        public Sprite FireworkBall => fireworkBall;
        public Sprite FireworkFlash => fireworkFlash;
        public Sprite[] FireworkBits => fireworkBits;
        public float FireworkBallSize => fireworkBallSize;
        public float FireworkFlashSize => fireworkFlashSize;
        public int FireworkBitCount => fireworkBitCount;
        public Vector2 FireworkBitSize => fireworkBitSize;
        public float FireworkSpread => fireworkSpread;
        public float FireworkFall => fireworkFall;
        public float FireworkSeconds => fireworkSeconds;

        [Header("040 Gậy phép Giải hộ")]
        [SerializeField, Tooltip("Cây gậy (sao ở góc trên phải). Trống thì xe chạy ngay.")] private Sprite wandSprite = null;
        [SerializeField, Tooltip("Cú bụp ở đầu gậy.")] private Sprite wandPopSprite = null;
        [SerializeField, Range(80, 600), Tooltip("Cỡ gậy (đơn vị canvas).")] private float wandSize = 300;
        [SerializeField, Range(100, 1000), Tooltip("Cỡ cú bụp lúc to nhất.")] private float wandPopSize = 560;
        [SerializeField, Range(.1f, 1.5f), Tooltip("Bay từ ô booster lên giữa bãi, giây.")] private float wandFlySeconds = .45f;
        [SerializeField, Range(.2f, 2), Tooltip("Gậy lượn hết một vòng tròn, giây.")] private float wandLoopSeconds = .75f;
        [SerializeField, Range(50, 450), Tooltip("Bán kính vòng lượn (đơn vị canvas).")] private float wandLoopRadius = 230;
        [SerializeField, Range(.08f, .8f), Tooltip("Gõ gậy xuống, giây.")] private float wandStrikeSeconds = .22f;
        [SerializeField, Tooltip("Dải cầu vồng (dọc ảnh = bảy màu). Trống thì không có dải.")] private Sprite wandTrailSprite = null;
        [SerializeField, Range(20, 200), Tooltip("Bề rộng dải cầu vồng (đơn vị canvas).")] private float wandTrailWidth = 80;
        [SerializeField, Range(.1f, 2), Tooltip("Mỗi đoạn dải mờ hết sau bao lâu, giây.")] private float wandTrailSeconds = .8f;
        [SerializeField, Range(.1f, 1.5f), Tooltip("Cú bụp nở rồi tan, giây.")] private float wandPopSeconds = .5f;
        public Sprite WandSprite => wandSprite;
        public Sprite WandPopSprite => wandPopSprite;
        public float WandSize => wandSize;
        public float WandPopSize => wandPopSize;
        public float WandFlySeconds => wandFlySeconds;
        public float WandLoopSeconds => wandLoopSeconds;
        public float WandLoopRadius => wandLoopRadius;
        public float WandStrikeSeconds => wandStrikeSeconds;
        public Sprite WandTrailSprite => wandTrailSprite;
        public float WandTrailWidth => wandTrailWidth;
        public float WandTrailSeconds => wandTrailSeconds;
        public float WandPopSeconds => wandPopSeconds;
        public float BeamSeconds => beamSeconds;
        public float BeamArc => beamArc;
        public float BeamTrailSpacing => beamTrailSpacing;
        public Vector2 BeamSize => beamSize;
        public float BeamFlashSeconds => beamFlashSeconds;
        public float BeamFlashSize => beamFlashSize;
        public float BadgePopScale => badgePopScale;
        public float BadgePopSeconds => badgePopSeconds;

        [Header("036 — Khung sáng chọn xe của booster (Xe cẩu, Giải hộ)")]
        [SerializeField, Range(0, 80), Tooltip("Lề khung sáng quanh xe (pixel màn hình canvas). Hướng dẫn dùng 10; ở đây rộng hơn để dễ nhìn.")] private float aimHolePadding = 24;
        [SerializeField, Range(0, 40), Tooltip("Độ dày viền sáng quanh khung (hướng dẫn dùng 8).")] private float aimRingWidth = 14;
        [SerializeField, Range(0, 120), Tooltip("Bo góc khung sáng.")] private float aimCornerRadius = 40;
        [SerializeField, Range(.05f, 1), Tooltip("Lớp tối và khung hiện lên, giây.")] private float aimFadeSeconds = .2f;
        [SerializeField, Range(.4f, 3), Tooltip("Viền sáng nhấp nháy một nhịp, giây.")] private float aimPulseSeconds = 1.1f;
        [SerializeField, Range(0, 1), Tooltip("Độ đậm thấp nhất của viền khi nhấp nháy.")] private float aimRingAlphaMin = .5f;
        [SerializeField, Range(0, 1), Tooltip("Giải hộ: xe sắp đi hiện viền chạm bao lâu trước mỗi nước, giây (0 = tắt).")] private float solveFocusSeconds = .3f;
        [SerializeField, Range(0, 1), Tooltip("Độ đậm của lớp tối phủ ngoài khung sáng (xem trước booster, chọn xe cẩu, giải hộ). Game mẫu tối khoảng 0,8.")] private float aimShadeAlpha = .82f;
        public float AimShadeAlpha => aimShadeAlpha;
        public float AimHolePadding => aimHolePadding;
        public float AimRingWidth => aimRingWidth;
        public float AimCornerRadius => aimCornerRadius;
        public float AimFadeSeconds => Mathf.Max(.05f, aimFadeSeconds);
        public float AimPulseSeconds => Mathf.Max(.4f, aimPulseSeconds);
        public float AimRingAlphaMin => aimRingAlphaMin;
        public float SolveFocusSeconds => solveFocusSeconds;

        [Header("036 — Xem trước Hoàn tác (bản sao xe mờ ở chỗ cũ)")]
        [SerializeField, Tooltip("Material của bản sao (Sprites/Default, trong suốt, không đổ bóng). Trống thì không hiện bản sao.")] private Material undoGhostMaterial = null;
        [SerializeField, Range(.05f, 1), Tooltip("Độ đậm của bản sao xe (0,05 gần như vô hình, 1 đặc).")] private float undoGhostAlpha = .5f;
        public Material UndoGhostMaterial => undoGhostMaterial;
        public float UndoGhostAlpha => undoGhostAlpha;
        [SerializeField, Tooltip("Màu hologram của bóng xe (xanh băng). Vạch quét, nhiễu, giật ngang chỉnh trên material hologram.")] private Color undoHologramColor = new Color(.45f, .95f, 1f, 1);
        [SerializeField, Range(0, 1), Tooltip("Pha màu hologram vào màu xe: 0 = giữ màu xe, 1 = hoàn toàn màu hologram.")] private float undoHologramMix = .4f;
        public Color UndoHologramColor => undoHologramColor;
        public float UndoHologramMix => undoHologramMix;

        [Header("036 — Bảng xem trước booster (Đóng băng, Giải hộ, Hoàn tác)")]
        [SerializeField, Tooltip("Màu tiêu đề bảng xem trước của Đóng băng (băng xanh, cùng tông tia sáng).")] private Color previewFreezeColor = new Color(.44f, .91f, 1f, 1);
        [SerializeField, Tooltip("Màu tiêu đề bảng xem trước của Giải hộ (tím, cùng tông biểu tượng).")] private Color previewSolveColor = new Color(.84f, .61f, 1f, 1);
        [SerializeField, Tooltip("Màu tiêu đề bảng xem trước của Hoàn tác (cam).")] private Color previewUndoColor = new Color(1f, .76f, .28f, 1);
        [SerializeField, Range(1, 1.4f), Tooltip("Ô booster đang được xem trước phình lên bao nhiêu lần so với các ô khác (1 = không phình).")] private float previewSlotScale = 1.14f;
        public float PreviewSlotScale => previewSlotScale;

        public Color PreviewTitleColor(BoosterKind kind)
        {
            switch (kind)
            {
                case BoosterKind.Freeze: return previewFreezeColor;
                case BoosterKind.Solve: return previewSolveColor;
                default: return previewUndoColor;
            }
        }

        [Header("029 — Mắt trên kính xe (xe quay mặt về người chơi)")]
        [SerializeField, Tooltip("Tắt thì xe trong bãi không có mắt.")] private bool carEyesEnabled = true;
        [SerializeField, Tooltip("Material mắt (Art/Cars/Eyes), do menu 029 Art/Apply Car Eyes tạo và gán.")] private Material carEyesMaterial = null;
        public bool CarEyesEnabled => carEyesEnabled;
        [SerializeField, Tooltip("030: mắt hiện theo hướng đầu xe. x là bắt đầu hiện, y là hiện rõ (1 quay về người chơi, 0 nằm ngang, -1 quay đi). Đặt (0,6; 0,92) để chỉ xe quay về người chơi có mắt như trước.")] private Vector2 eyeFacing = new Vector2(-.55f, -.15f);
        public Vector2 EyeFacing => eyeFacing;
        public Material CarEyesMaterial => carEyesMaterial;
        [SerializeField, Tooltip("Đứng yên: mỗi lần liếc cách nhau ngắn nhất và lâu nhất, giây.")] private Vector2 eyeLookInterval = new Vector2(.7f, 2.2f);
        [SerializeField, Range(.02f, 1), Tooltip("Thời gian đưa tròng sang hướng mới, giây.")] private float eyeLookSeconds = .12f;
        [SerializeField, Tooltip("Hai lần chớp cách nhau ngắn nhất và lâu nhất, giây.")] private Vector2 eyeBlinkInterval = new Vector2(2f, 4.5f);
        [SerializeField, Range(.05f, 1), Tooltip("Một lần chớp (nhắm rồi mở), giây.")] private float eyeBlinkSeconds = .18f;
        [SerializeField, Range(.02f, 1), Tooltip("Thời gian sụp mí khi xe bắt đầu chạy và mở lại khi dừng, giây.")] private float eyeSquintSeconds = .1f;
        [SerializeField, Range(0, 1), Tooltip("Xe dừng rồi vẫn nheo thêm bấy nhiêu giây.")] private float eyeSquintHoldSeconds = .22f;
        public Vector2 EyeLookInterval => eyeLookInterval;
        public float EyeLookSeconds => eyeLookSeconds;
        public Vector2 EyeBlinkInterval => eyeBlinkInterval;
        public float EyeBlinkSeconds => eyeBlinkSeconds;
        public float EyeSquintSeconds => eyeSquintSeconds;
        public float EyeSquintHoldSeconds => eyeSquintHoldSeconds;

        [Header("028 — Cú nổ ra cổng")]
        [SerializeField, Range(0, 1), Tooltip("Pha trắng vào màu bong bóng ra cổng để không chìm vào thẻ cổng cùng màu.")] private float exitBubbleWhiten = .55f;
        [SerializeField, Range(1, 4), Tooltip("Hạt ra cổng tỏa ngang rộng gấp mấy lần hạt thường.")] private float exitSpread = 2.4f;
        [SerializeField, Range(0, 1.5f), Tooltip("Cao độ phát hạt ra cổng so với mặt xe, ô (trên thanh cổng).")] private float exitLift = .45f;
        [SerializeField, Range(1, 3), Tooltip("Phóng to hạt ra cổng.")] private float exitScale = 1.45f;
        [SerializeField, Range(.5f, 3), Tooltip("Chữ khen đặt lùi vào trong bãi bấy nhiêu ô tính từ cổng, để không đè lên cú nổ.")] private float praiseInset = 1.9f;
        public float PraiseInset => praiseInset;
        [SerializeField, Range(0, 1), Tooltip("Hạt ra cổng sinh rải trong bán kính này (ô) để thành cú tóe chứ không dồn một cục.")] private float exitJitter = .45f;
        public float ExitJitter => exitJitter;
        public float ExitBubbleWhiten => exitBubbleWhiten;
        public float ExitSpread => exitSpread;
        public float ExitLift => exitLift;
        public float ExitScale => exitScale;
        public float StartLoadingSeconds => startLoadingSeconds;
        public float LoadingSeconds => loadingSeconds;
        public float LoadingFadeSeconds => loadingFadeSeconds;
        public float WashIdleBubbleRate => washIdleBubbleRate;
        public float WashIdleBubbleSize => washIdleBubbleSize;
        public float WashRainBubbleRate => washRainBubbleRate;
        public float WashRainBubbleSize => washRainBubbleSize;
        public int WashRainBurst => washRainBurst;
        public float WashRainTailSeconds => washRainTailSeconds;
        [Header("015 — Cổng rửa: xe chạy xuyên qua hầm cổng nước rồi lùi vào bãi (lùi = bứt tốc từ chỗ đứng yên theo Accel Cells)")]
        [SerializeField, Range(.6f, 3), Tooltip("Đầu xe tiến qua mép bãi bao nhiêu ô khi vào hầm; 1,35 thì cả xe còn trong màn hình. Lùi ra đúng quãng đó.")] private float washGateReachCells = 1.35f;
        [SerializeField, Range(.2f, 3), Tooltip("Thời gian xe bò từ mép bãi xuyên qua hầm ra thảm, giây (chổi quay + xịt bọt trong lúc này).")] private float washGateCrawlSeconds = 1.5f;
        [SerializeField, Range(0, 1.5f), Tooltip("036: xe lùi ra sạch rồi khựng lại khoe (sao nổ, vệt sáng, nảy), giây.")] private float washGateShineSeconds = .45f;
        [SerializeField, Range(0, 2), Tooltip("036: ở hầm rửa, bùn bắt đầu đổi sau từng ấy giây (lúc bọt đã phủ).")] private float washGateMudDelaySeconds = .8f;
        [SerializeField, Range(.05f, 2), Tooltip("036: ở hầm rửa, bùn mờ hết trong từng ấy giây.")] private float washGateMudFadeSeconds = .25f;
        [SerializeField, Tooltip("036: nước, bọt, sao và vệt sáng ở hầm rửa.")] private WashShowSettings washShow = new WashShowSettings();
        [SerializeField, Range(0, 1), Tooltip("Xe đứng lại trên thảm ngoài hầm trước khi lùi, giây.")] private float washGatePauseSeconds = .15f;
        [Header("016 — Xe ra cổng chạy theo phố tới lối ra gần nhất (khi UiTheme bật phố)")]
        [SerializeField, Tooltip("Tắt = xe ra cổng lướt thẳng rồi thu nhỏ như 012.")] private bool streetExitEnabled = true;
        [SerializeField, Range(.1f, 1), Tooltip("Thời gian rẽ 90° từ làn cổng sang phố, giây.")] private float streetTurnSeconds = .22f;
        [SerializeField, Range(.2f, 1.5f), Tooltip("Bán kính cua khi rẽ lên phố, ô.")] private float streetTurnRadius = .5f;
        [SerializeField, Range(3, 30), Tooltip("Quãng chạy trên phố trước khi biến mất, ô (đủ khuất màn hình).")] private float streetRunCells = 12;
        [SerializeField, Range(.2f, 2), Tooltip("Thời gian chạy hết quãng phố (đều), giây; 12 ô / 0,9 s ≈ tốc độ tối đa.")] private float streetRunSeconds = .9f;
        [Header("029 — Xe nối đuôi trên đường một lối ra")]
        [SerializeField, Range(2, 14), Tooltip("Tốc độ xe qua cổng, qua cua và trên đường, ô/giây.")] private float roadSpeedCells = 8;
        [SerializeField, Range(0, 1.5f), Tooltip("Khoảng hở tối thiểu giữa đuôi xe trước và đầu xe sau, ô.")] private float roadClearanceCells = .28f;
        [SerializeField, Range(.1f, 3), Tooltip("Quãng để xe vừa rời cổng nhập hẳn vào tim đường, ô.")] private float roadMergeCells = .9f;
        [SerializeField, Range(1, 4), Tooltip("Đã thắng thì xe còn trên đường chạy nhanh gấp bấy nhiêu để sớm ăn mừng; 1 = giữ nguyên tốc độ.")] private float roadWinHurry = 1;
        [SerializeField, Range(0, .5f), Tooltip("Thời gian hãm từ tốc độ trong bãi xuống tốc độ đường khi xe qua cổng, giây.")] private float gateBrakeSeconds = .1f;
        [SerializeField, Tooltip("Bật giọt bùn rơi sau đuôi mỗi ô xe bẩn chạy qua, và bùn bắn khi lội vũng bùn.")] private bool mudDripsEnabled = true;
        [SerializeField, Tooltip("Giọt bùn mỗi ô xe bẩn chạy: 1 giọt/0,45s, rơi nhanh.")] private ParticleFeel mudDrip = new ParticleFeel(2, .5f, .2f, .5f, 1.2f);
        [SerializeField, Tooltip("Bùn bắn khi xe lội vào vũng bùn.")] private ParticleFeel mudSplash = new ParticleFeel(8, .4f, .16f, 1.6f, 1.2f);

        public bool BodyEnabled => bodyEnabled;
        public bool WheelsEnabled => wheelsEnabled;
        public bool MudBodyEnabled => mudBodyEnabled;
        public float LaunchPitch => launchPitch;
        public float LaunchSeconds => launchSeconds;
        public float BrakePitch => brakePitch;
        public float BrakeRebound => brakeRebound;
        public float BrakeSeconds => brakeSeconds;
        public float BrakeLength => brakeLength;
        public float BrakeWidth => brakeWidth;
        public float BrakeHeight => brakeHeight;
        public float SquashSeconds => squashSeconds;
        public float ExitStretch => exitStretch;
        public float ExitPitch => exitPitch;
        public float MudSink => mudSink;
        public float MudHeight => mudHeight;
        public float MudSeconds => mudSeconds;
        public float WashRoll => washRoll;
        public int WashCycles => washCycles;
        public float WashSeconds => washSeconds;
        public float MudFadeSeconds => mudFadeSeconds;
        public float HitDistance => hitDistance;
        public float HitSeconds => hitSeconds;
        public bool WaterParticlesEnabled => waterParticlesEnabled;
        public bool GateParticlesEnabled => gateParticlesEnabled;
        public bool ImpactParticlesEnabled => impactParticlesEnabled;
        public bool ConfettiEnabled => confettiEnabled;
        public bool ShakeEnabled => shakeEnabled;
        public float ShakeDistance => shakeDistance;
        public float ShakeSeconds => shakeSeconds;
        public int ShakeCycles => shakeCycles;
        public int MaxLiveParticles => maxLiveParticles;
        public float ConfettiHeight => confettiHeight;
        public float ParticleSpread => particleSpread;
        public float ConfettiSpread => confettiSpread;
        public float WaterTintRatio => waterTintRatio;
        public float WaterJetRatio => waterJetRatio;
        public Color WaterColor => waterColor;
        public Color SparkleColor => sparkleColor;
        public Color ImpactColor => impactColor;
        public Material MudFadeMaterial => mudFadeMaterial;
        public ParticleFeel Water => water;
        public ParticleFeel Bubbles => bubbles;
        public ParticleFeel Sparkles => sparkles;
        public ParticleFeel Impact => impact;
        public ParticleFeel Confetti => confetti;
        public float GatePassSeconds => gatePassSeconds;
        public float GateTailRatio => gateTailRatio;
        public bool PopupTextEnabled => popupTextEnabled;
        public float PopupSeconds => popupSeconds;
        public float ComboWindowSeconds => comboWindowSeconds;
        public float ComboPopSeconds => comboPopSeconds;
        public float ComboPunchScale => comboPunchScale;
        public float ComboFadeSeconds => comboFadeSeconds;
        public float ComboBurstDegrees => comboBurstDegrees;
        public float RecordIntroSeconds => recordIntroSeconds;
        public float RecordWhooshSeconds => recordWhooshSeconds;
        public float RecordImpactSeconds => recordImpactSeconds;
        public float RecordDropDistance => recordDropDistance;
        public float RecordTiltDegrees => recordTiltDegrees;
        public float RecordCameraShake => recordCameraShake;
        public float RecordSlamScale => recordSlamScale;
        public float RecordShakeDistance => recordShakeDistance;
        public float RecordPulseSeconds => recordPulseSeconds;
        public float RecordPulseScale => recordPulseScale;
        public int ImpactFullCells => impactFullCells;
        public float ImpactMaxScale => impactMaxScale;
        public int ShakeMinCells => shakeMinCells;
        public int ImpactSparksMin => impactSparksMin;
        public int ImpactSparksMax => impactSparksMax;
        public float AccelCells => accelCells;
        public bool CrashWobbleEnabled => crashWobbleEnabled;
        public float CrashWobbleDegrees => crashWobbleDegrees;
        public float CrashWobbleYawRatio => crashWobbleYawRatio;
        public float HitWobbleRatio => hitWobbleRatio;
        public bool TrailEnabled => trailEnabled;
        public Material TireTrailMaterial => tireTrailMaterial;
        public float TrailSeconds => trailSeconds;
        public float TrailWidth => trailWidth;
        public float TrailAlpha => trailAlpha;
        public bool HeadlightsEnabled => headlightsEnabled;
        public GameObject HeadlightPrefab => headlightPrefab;
        public GameObject TaillightPrefab => taillightPrefab;
        public float LightResponse => lightResponse;
        public float RoadFxLift => roadFxLift;
        public GameObject MudBlobPrefab => mudBlobPrefab;
        public Material MudTrailMaterial => mudTrailMaterial;
        public GameObject[] MudSplatPrefabs => mudSplatPrefabs;
        public float MudSplatScale => mudSplatScale;
        public float WashCrawlSeconds => washCrawlSeconds;
        public float WashMudDelaySeconds => washMudDelaySeconds;
        public float WashMudFadeSeconds => washMudFadeSeconds;
        public float WashRollerSpinDegrees => washRollerSpinDegrees;
        public float WashGateReachCells => washGateReachCells;
        public float WashGateShineSeconds => washGateShineSeconds;
        public float WashGateMudDelaySeconds => washGateMudDelaySeconds;
        public float WashGateMudFadeSeconds => washGateMudFadeSeconds;
        public WashShowSettings WashShow => washShow;
        public bool StreetExitEnabled => streetExitEnabled;
        public float StreetTurnSeconds => streetTurnSeconds;
        public float StreetTurnRadius => streetTurnRadius;
        public float StreetRunCells => streetRunCells;
        public float StreetRunSeconds => streetRunSeconds;
        public float RoadSpeedCells => roadSpeedCells;
        public float RoadClearanceCells => roadClearanceCells;
        public float RoadMergeCells => roadMergeCells;
        public float RoadWinHurry => roadWinHurry;
        public float GateBrakeSeconds => gateBrakeSeconds;
        public float WashGateCrawlSeconds => washGateCrawlSeconds;
        public float WashGatePauseSeconds => washGatePauseSeconds;
        public bool MudDripsEnabled => mudDripsEnabled;
        public ParticleFeel MudDrip => mudDrip;
        public ParticleFeel MudSplash => mudSplash;

        // 014: thời điểm xe tới mốc `cells` ô kể từ lúc đứng yên. Gia tốc đều tới tốc độ tối đa v = 1/stepSeconds
        // sau accelCells ô, rồi chạy đều. Đoạn tăng tốc: s = v²t²/(4a) => t = 2·√(s·a)/v; sau đó t = (s + a)/v.
        // Với accelCells = 0 thì t = s·stepSeconds, đúng nhịp trượt đều cũ.
        public float TimeToCell(float cells)
        {
            if (cells <= 0) { return 0; }
            float a = accelCells;
            return cells <= a ? 2 * Mathf.Sqrt(cells * a) * stepSeconds : (cells + a) * stepSeconds;
        }

        // Thời lượng trượt ô thứ `index` (0 = ô đầu tiên của lượt chạy).
        public float StepDuration(int index)
        {
            int k = Mathf.Max(0, index);
            return Mathf.Max(.01f, TimeToCell(k + 1) - TimeToCell(k));
        }

        // 015: thời lượng đi đoạn [from, to] ô trên cùng đường cong bứt tốc (from = số ô đã đi từ lúc đứng yên).
        // Dùng khi xe lùi khỏi thảm cổng rửa: đoạn lùi và các ô lùi tiếp theo nối liền một đường cong, không nhảy tốc.
        public float SpanDuration(float from, float to)
        {
            return Mathf.Max(.01f, TimeToCell(Mathf.Max(0, to)) - TimeToCell(Mathf.Max(0, from)));
        }

        // Nghịch đảo TimeToCell: số ô đã đi sau `seconds` giây kể từ lúc đứng yên. Dùng để vị trí trong từng ô
        // cũng theo đường cong (tốc độ tăng liên tục), không chạy đều trong ô rồi nhảy tốc ở ranh giới ô.
        public float CellsAtTime(float seconds)
        {
            if (seconds <= 0) { return 0; }
            float a = accelCells;
            if (a <= 0) { return seconds / stepSeconds; }
            float half = seconds / (2 * stepSeconds);
            return seconds <= 2 * a * stepSeconds ? half * half / a : seconds / stepSeconds - a;
        }

        // Hệ số lắc chuẩn hóa (-1..1) tại `elapsed` giây sau va: sin tắt dần theo bình phương, về 0 đúng lúc hết giờ.
        public float CrashWobble(float elapsed)
        {
            if (elapsed < 0 || elapsed >= crashWobbleSeconds) { return 0; }
            float t = elapsed / crashWobbleSeconds;
            return Mathf.Sin(t * crashWobbleCycles * 2 * Mathf.PI) * (1 - t) * (1 - t);
        }

        // Hệ số va theo số ô xe trượt trước khi dừng: 0 ô (bị chặn ngay) và 1 ô = 1, đủ ImpactFullCells ô = ImpactMaxScale.
        public float ImpactPower(int slideCells)
        {
            return Mathf.Clamp01((slideCells - 1) / Mathf.Max(1f, impactFullCells - 1f));
        }
        public float ImpactScale(int slideCells) { return Mathf.Lerp(1, impactMaxScale, ImpactPower(slideCells)); }

        public int ComboBigFrom => comboBigFrom;
        // Lớp tiếng chỉ có từ combo 2: to và cao dần cùng chuỗi.
        public float ComboLayerGain(int combo) => Mathf.Lerp(comboLayerGainMin, comboLayerGainMax, Mathf.InverseLerp(2, comboLoudSteps, combo));
        public float ComboLayerPitch(int combo) => 1 + comboLayerPitchStep * (Mathf.Clamp(combo, 2, comboLoudSteps) - 2);

        public float StepSeconds => stepSeconds; public float ExitSeconds => exitSeconds;
        public float RotateSeconds => rotateSeconds; public float TeleSeconds => teleSeconds;
        public float BumpSeconds => bumpSeconds; public float BumpDistance => bumpDistance;
        public float WaterDipCells => waterDipCells; public float RotateMidScale => rotateMidScale;
        public float SfxVolume => sfxVolume;
        public float WinDialogDelaySeconds => winDialogDelaySeconds;
        public float SfxFadeSeconds => sfxFadeSeconds;
        public int SfxVoices => sfxVoices; public float HapticGapSeconds => hapticGapSeconds;
        public int ResultVibrationMs => resultVibrationMs;
        public int HapticTapMs => hapticTapMs; public int HapticTapAmplitude => hapticTapAmplitude;
        public int HapticBumpMs => hapticBumpMs; public int HapticBumpAmplitude => hapticBumpAmplitude;
        public int HapticCrashMs => hapticCrashMs; public int HapticCrashAmplitude => hapticCrashAmplitude;
        public int HapticCrashCells => hapticCrashCells; public int HapticBlockedPauseMs => hapticBlockedPauseMs;
        public bool TouchFeedbackEnabled => touchFeedbackEnabled; public float TouchPressSeconds => touchPressSeconds;
        public float TouchSquashLength => touchSquashLength; public float TouchSquashHeight => touchSquashHeight;
        public float TouchSquashWidth => touchSquashWidth; public float TouchLeanCells => touchLeanCells;
        public float TouchOutlineWidth => touchOutlineWidth; public Color TouchOutlineColor => touchOutlineColor;
        public float TouchOutlineHoldSeconds => touchOutlineHoldSeconds;
        private void OnValidate()
        {
            playPop.Validate();
            stepSeconds = GameConfig.Clean(stepSeconds, .01f, .1f); exitSeconds = GameConfig.Clean(exitSeconds, .01f, .25f);
            rotateSeconds = GameConfig.Clean(rotateSeconds, .01f, .25f); teleSeconds = GameConfig.Clean(teleSeconds, .01f, .2f);
            bumpSeconds = GameConfig.Clean(bumpSeconds, .01f, .08f); bumpDistance = Mathf.Clamp(GameConfig.Clean(bumpDistance, 0, .04f), 0, .2f);
            waterDipCells = GameConfig.Clean(waterDipCells, 0, .6f); rotateMidScale = Mathf.Clamp(GameConfig.Clean(rotateMidScale, .1f, .65f), .1f, 1);
            sfxVolume = Mathf.Clamp01(GameConfig.Clean(sfxVolume, 0, .7f));
            musicVolume = Mathf.Clamp01(GameConfig.Clean(musicVolume, 0, .35f));
            musicDuckLevel = Mathf.Clamp01(GameConfig.Clean(musicDuckLevel, 0, .3f));
            musicDuckSeconds = GameConfig.Clean(musicDuckSeconds, 0, 1.4f); musicDuckRelease = GameConfig.Clean(musicDuckRelease, .05f, .5f);
            musicRushPitch = Mathf.Clamp(GameConfig.Clean(musicRushPitch, 1, 1.12f), 1, 1.4f); musicRushSeconds = GameConfig.Clean(musicRushSeconds, 0, 10);
            winDialogDelaySeconds = GameConfig.Clean(winDialogDelaySeconds, 0, 0);
            sfxVoices = Mathf.Clamp(sfxVoices, 1, 16); sfxFadeSeconds = Limit(sfxFadeSeconds, 0, .2f, .05f); hapticGapSeconds = GameConfig.Clean(hapticGapSeconds, .05f, .12f);
            resultVibrationMs = Mathf.Max(1, resultVibrationMs);
            hapticTapMs = Mathf.Max(1, hapticTapMs); hapticTapAmplitude = Mathf.Clamp(hapticTapAmplitude, 1, 255);
            hapticBumpMs = Mathf.Max(1, hapticBumpMs); hapticBumpAmplitude = Mathf.Clamp(hapticBumpAmplitude, 1, 255);
            hapticCrashMs = Mathf.Max(1, hapticCrashMs); hapticCrashAmplitude = Mathf.Clamp(hapticCrashAmplitude, 1, 255);
            hapticCrashCells = Mathf.Max(1, hapticCrashCells); hapticBlockedPauseMs = Mathf.Max(1, hapticBlockedPauseMs);
            touchPressSeconds = Limit(touchPressSeconds, .05f, .6f, .22f);
            touchSquashLength = Limit(touchSquashLength, 0, .2f, .07f); touchSquashHeight = Limit(touchSquashHeight, 0, .2f, .08f);
            touchSquashWidth = Limit(touchSquashWidth, 0, .2f, .09f); touchLeanCells = Limit(touchLeanCells, 0, .3f, .12f);
            touchOutlineWidth = Limit(touchOutlineWidth, 0, 10, 5.6f); touchOutlineHoldSeconds = Limit(touchOutlineHoldSeconds, 0, .5f, .12f);
            launchPitch = Limit(launchPitch, -15, 0, -5);
            launchSeconds = Limit(launchSeconds, .01f, .5f, .08f);
            brakePitch = Limit(brakePitch, 0, 20, 8);
            brakeRebound = Limit(brakeRebound, 0, 10, 3);
            brakeSeconds = Limit(brakeSeconds, .05f, 1, .22f);
            brakeLength = Limit(brakeLength, .5f, 1, .90f);
            brakeWidth = Limit(brakeWidth, 1, 1.5f, 1.06f);
            brakeHeight = Limit(brakeHeight, 1, 1.5f, 1.04f);
            squashSeconds = Limit(squashSeconds, .01f, .5f, .10f);
            exitStretch = Limit(exitStretch, 1, 1.5f, 1.10f);
            exitPitch = Limit(exitPitch, -15, 0, -4);
            mudSink = Limit(mudSink, 0, .2f, .03f);
            mudHeight = Limit(mudHeight, .5f, 1, .97f);
            mudSeconds = Limit(mudSeconds, .01f, 1, .12f);
            washRoll = Limit(washRoll, 0, 20, 6);
            washCycles = Mathf.Clamp(washCycles, 1, 6);
            washSeconds = Limit(washSeconds, .05f, 1, .35f);
            mudFadeSeconds = Limit(mudFadeSeconds, .01f, 1, .2f);
            hitDistance = Limit(hitDistance, 0, .2f, .08f);
            hitSeconds = Limit(hitSeconds, .01f, .5f, .12f);
            shakeDistance = Limit(shakeDistance, 0, .15f, .04f);
            shakeSeconds = Limit(shakeSeconds, .01f, .5f, .1f);
            shakeCycles = Mathf.Clamp(shakeCycles, 1, 12);
            maxLiveParticles = Mathf.Clamp(maxLiveParticles, 1, 160);
            confettiHeight = Limit(confettiHeight, 0, 4, 3);
            particleSpread = Limit(particleSpread, 0, 2, 1.2f);
            confettiSpread = Limit(confettiSpread, 0, 2, .4f);
            waterTintRatio = Limit(waterTintRatio, 0, 1, .65f);
            waterJetRatio = Limit(waterJetRatio, 0, 1, .7f);
            gatePassSeconds = Limit(gatePassSeconds, .1f, 1.5f, .5f);
            gateTailRatio = Limit(gateTailRatio, .05f, .6f, .25f);
            popupSeconds = Limit(popupSeconds, .3f, 3, 1.35f);
            comboWindowSeconds = Limit(comboWindowSeconds, .3f, 5, 3);
            comboPopSeconds = Limit(comboPopSeconds, .05f, 1, .28f);
            comboPunchScale = Limit(comboPunchScale, 1, 2, 1.35f);
            comboFadeSeconds = Limit(comboFadeSeconds, .05f, 2, .3f);
            comboBurstDegrees = Limit(comboBurstDegrees, 0, 360, 40);
            recordIntroSeconds = Limit(recordIntroSeconds, 0, 3, .55f);
            recordWhooshSeconds = Limit(recordWhooshSeconds, .05f, 1, .26f);
            recordImpactSeconds = Limit(recordImpactSeconds, .1f, 2, .55f);
            recordDropDistance = Limit(recordDropDistance, 0, 1500, 260);
            recordSlamScale = Limit(recordSlamScale, 1, 5, 3.2f);
            recordTiltDegrees = Limit(recordTiltDegrees, -45, 45, -10);
            recordShakeDistance = Limit(recordShakeDistance, 0, 80, 34);
            recordCameraShake = Limit(recordCameraShake, 0, 6, 2.6f);
            recordPulseSeconds = Limit(recordPulseSeconds, .4f, 3, .7f);
            recordPulseScale = Limit(recordPulseScale, 0, .3f, .04f);
            comboLoudSteps = Mathf.Clamp(comboLoudSteps, 2, 13);
            comboBigFrom = Mathf.Clamp(comboBigFrom, 2, 13);
            comboLayerGainMin = Limit(comboLayerGainMin, 0, 2, .6f);
            comboLayerGainMax = Limit(comboLayerGainMax, comboLayerGainMin, 2, 1.2f);
            comboLayerPitchStep = Limit(comboLayerPitchStep, 0, .15f, .035f);
            impactFullCells = Mathf.Clamp(impactFullCells, 2, 8);
            impactMaxScale = Limit(impactMaxScale, 1, 3, 1.8f);
            shakeMinCells = Mathf.Clamp(shakeMinCells, 1, 8);
            impactSparksMin = Mathf.Clamp(impactSparksMin, 0, 12);
            impactSparksMax = Mathf.Clamp(impactSparksMax, impactSparksMin, 12);
            accelCells = Limit(accelCells, 0, 4, .6f);
            crashWobbleDegrees = Limit(crashWobbleDegrees, 0, 20, 8);
            crashWobbleYawRatio = Limit(crashWobbleYawRatio, 0, 1, .8f);
            crashWobbleSeconds = Limit(crashWobbleSeconds, .1f, 1.5f, .5f);
            crashWobbleCycles = Limit(crashWobbleCycles, .5f, 6, 2.5f);
            hitWobbleRatio = Limit(hitWobbleRatio, 0, 1, .6f);
            trailSeconds = Limit(trailSeconds, .1f, 2, .6f);
            trailWidth = Limit(trailWidth, .05f, .8f, .4f);
            trailAlpha = Limit(trailAlpha, 0, 1, .8f);
            lightResponse = Limit(lightResponse, 1, 40, 10);
            roadFxLift = Limit(roadFxLift, 0, .1f, .015f);
            water.Validate();
            bubbles.Validate();
            sparkles.Validate();
            impact.Validate();
            confetti.Validate();
            mudSplatScale = Limit(mudSplatScale, .5f, 2.5f, DefaultMudSplatScale);
            washCrawlSeconds = Limit(washCrawlSeconds, 0, 1.5f, .7f);
            washMudDelaySeconds = Limit(washMudDelaySeconds, 0, 1, .2f);
            washMudFadeSeconds = Limit(washMudFadeSeconds, .05f, 1, .4f);
            washRollerSpinDegrees = Limit(washRollerSpinDegrees, 0, 1440, 720);
            exitBubbleWhiten = Limit(exitBubbleWhiten, 0, 1, .55f);
            exitSpread = Limit(exitSpread, 1, 4, 2.4f);
            exitLift = Limit(exitLift, 0, 1.5f, .45f);
            exitScale = Limit(exitScale, 1, 3, 1.45f);
            praiseInset = Limit(praiseInset, .5f, 3, 1.9f);
            exitJitter = Limit(exitJitter, 0, 1, .45f);
            startLoadingSeconds = Limit(startLoadingSeconds, 0, 3, 1.4f);
            loadingSeconds = Limit(loadingSeconds, 0, 3, .85f);
            loadingFadeSeconds = Limit(loadingFadeSeconds, 0, 1, .22f);
            washIdleBubbleRate = Limit(washIdleBubbleRate, 0, 10, .8f);
            washIdleBubbleSize = Limit(washIdleBubbleSize, .1f, 1.5f, .45f);
            washRainBubbleRate = Limit(washRainBubbleRate, 0, 60, 26);
            washRainBubbleSize = Limit(washRainBubbleSize, .1f, 2, 1.05f);
            washRainBurst = Mathf.Clamp(washRainBurst, 0, 30);
            washRainTailSeconds = Limit(washRainTailSeconds, 0, 2, .5f);
            washGateReachCells = Limit(washGateReachCells, .6f, 3, 1.35f);
            washGateShineSeconds = Limit(washGateShineSeconds, 0, 1.5f, .45f);
            washGateMudDelaySeconds = Limit(washGateMudDelaySeconds, 0, 2, .8f);
            washGateMudFadeSeconds = Limit(washGateMudFadeSeconds, .05f, 2, .25f);
            if (washShow == null) { washShow = new WashShowSettings(); }
            washShow.Validate();
            streetTurnSeconds = Limit(streetTurnSeconds, .1f, 1, .22f);
            streetTurnRadius = Limit(streetTurnRadius, .2f, 1.5f, .5f);
            streetRunCells = Limit(streetRunCells, 3, 30, 12);
            streetRunSeconds = Limit(streetRunSeconds, .2f, 2, .9f);
            roadSpeedCells = Limit(roadSpeedCells, 2, 14, 8);
            roadClearanceCells = Limit(roadClearanceCells, 0, 1.5f, .28f);
            roadMergeCells = Limit(roadMergeCells, .1f, 3, .9f);
            roadWinHurry = Limit(roadWinHurry, 1, 4, 1);
            gateBrakeSeconds = Limit(gateBrakeSeconds, 0, .5f, .1f);
            washGateCrawlSeconds = Limit(washGateCrawlSeconds, .2f, 3, 1.5f);
            washGatePauseSeconds = Limit(washGatePauseSeconds, 0, 1, .15f);
            mudDrip.Validate();
            mudSplash.Validate();
            winShowDelaySeconds = Limit(winShowDelaySeconds, 0, 2, .25f);
            winShowSeconds = Limit(winShowSeconds, 1, 6, 2.5f);
            winShowSkipAfter = Limit(winShowSkipAfter, 0, 2, .4f);
            winShowFadeSeconds = Limit(winShowFadeSeconds, 0, 1, .25f);
        }

        private static float Limit(float value, float min, float max, float fallback)
        {
            return Mathf.Clamp(GameConfig.Clean(value, min, fallback), min, max);
        }

        [Header("021 — Màn thắng: logo và pháo (giây tính từ lúc lớp phủ bắt đầu)")]
        [SerializeField, Range(0, 2), Tooltip("Chờ sau khi xe cuối đi khuất rồi mới phủ tối và bắn pháo.")] private float winShowDelaySeconds = .25f;
        [SerializeField, Range(1, 6), Tooltip("Hết ngần này thì mở bảng thắng.")] private float winShowSeconds = 2.5f;
        [SerializeField, Range(0, 2), Tooltip("Trước mốc này chạm không bỏ qua.")] private float winShowSkipAfter = .4f;
        [SerializeField, Range(0, 1)] private float winShowFadeSeconds = .25f;
        [SerializeField, Range(0, 1)] private float winDimStart = 0;
        [SerializeField, Range(.05f, 1.5f)] private float winDimSeconds = .15f;
        [SerializeField, Range(0, 2)] private float winBackStart = .22f;
        [SerializeField, Range(.05f, 1)] private float winBackSeconds = .28f;
        [SerializeField, Range(0, 2)] private float winLetterStart = .34f;
        [SerializeField, Range(.02f, .3f), Tooltip("Cách nhau giữa hai chữ rời.")] private float winLetterStep = .08f;
        [SerializeField, Range(.05f, .8f)] private float winLetterSeconds = .22f;
        [SerializeField, Range(.05f, .8f)] private float winWordSeconds = .22f;
        [SerializeField, Range(0, 3), Tooltip("Đợt pháo đầu tiên. Tiếng thắng nổ ở 0,15 s và 0,67 s, 1,40 s.")] private float winConfettiStart = .08f;
        [SerializeField, Range(.1f, 1), Tooltip("Cách nhau giữa hai đợt pháo.")] private float winConfettiStep = .63f;
        [SerializeField, Range(1, 4), Tooltip("Số đợt pháo.")] private int winConfettiVolleys = 3;
        public float WinShowDelaySeconds => winShowDelaySeconds;
        public float WinShowSeconds => winShowSeconds;
        public float WinShowSkipAfter => winShowSkipAfter;
        public float WinShowFadeSeconds => winShowFadeSeconds;
        public float WinDimStart => winDimStart;
        public float WinDimSeconds => winDimSeconds;
        public float WinBackStart => winBackStart;
        public float WinBackSeconds => winBackSeconds;
        public float WinLetterStart => winLetterStart;
        public float WinLetterStep => winLetterStep;
        public float WinLetterSeconds => winLetterSeconds;
        public float WinWordSeconds => winWordSeconds;
        public float WinConfettiStart => winConfettiStart;
        public float WinConfettiStep => winConfettiStep;
        public int WinConfettiVolleys => winConfettiVolleys;

        [System.Serializable]
        public sealed class ParticleFeel
        {
            [SerializeField, Range(0, 60), Tooltip("Số hạt yêu cầu mỗi lần; còn chịu trần chung.")] private int count;
            [SerializeField, Range(.01f, 3), Tooltip("Tuổi thọ hạt, giây.")] private float lifetime;
            [SerializeField, Range(.01f, 1), Tooltip("Cỡ hạt theo ô.")] private float size;
            [SerializeField, Range(0, 5), Tooltip("Vận tốc phát, ô/giây.")] private float speed;
            [SerializeField, Range(0, 2), Tooltip("Tỉ lệ trọng lực.")] private float gravity;
            public int Count => count;
            public float Lifetime => lifetime;
            public float Size => size;
            public float Speed => speed;
            public float Gravity => gravity;
            public ParticleFeel(int particles, float seconds, float cells, float velocity, float fall)
            {
                count = particles;
                lifetime = seconds;
                size = cells;
                speed = velocity;
                gravity = fall;
            }
            internal void Validate()
            {
                count = Mathf.Clamp(count, 0, 60);
                lifetime = Limit(lifetime, .01f, 3, .4f);
                size = Limit(size, .01f, 1, .15f);
                speed = Limit(speed, 0, 5, 1);
                gravity = Limit(gravity, 0, 2, .2f);
            }
        }
    }
}
