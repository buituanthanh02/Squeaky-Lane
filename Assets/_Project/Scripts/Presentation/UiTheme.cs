using TMPro;
using UnityEngine;

namespace SqueakyLane.Presentation
{
    [CreateAssetMenu(menuName = "Squeaky Lane/UI Theme")]
    public sealed class UiTheme : ScriptableObject
    {
        internal const float DefaultTableBadgeRatio = .49f;
        internal const float DefaultTableBadgeLaneOffset = .65f;
        internal const float DefaultTableBadgeCarGap = .04f;

        [Header("013 · Sprite và font tạo sẵn bằng menu Editor")]
        [SerializeField] private Sprite primaryButton = null, regularButton = null, dangerButton = null, panel = null, clockTrack = null, clockFill = null, toggleBox = null, toggleCheck = null;
        [SerializeField] private TMP_FontAsset titleFont = null, bodyFont = null;
        [SerializeField] private TMP_SpriteAsset icons = null;
        [Header("013 S3 · bộ sprite UI lọc từ Sand Puzzle Clone (Art/UI/Sprites/Pack, menu 'S3 Import UI Pack'); Image đổi sprite lúc chạy để đổi trạng thái")]
        [SerializeField, Tooltip("Pill đồng hồ: bình thường và sắp hết giờ (đỏ). Cùng cỡ để đổi sprite không nhảy bố cục.")] private Sprite clockNormal = null, clockLow = null;
        [SerializeField, Tooltip("Nút Gợi ý và huy hiệu số lượt: còn lượt / hết lượt.")] private Sprite hintOn = null, hintOff = null, badgeOn = null, badgeOff = null;
        [SerializeField] private Material hudOutline = null, hudSmall = null, cardText = null;
        [SerializeField, Tooltip("Viền chữ HUD/nút: indigo đậm hợp nền tím.")] private Color pillOutline = Hex("24104F");
        [SerializeField, Range(0, 1), Tooltip("Độ tối lớp nền sau hộp thoại.")] private float dimAlpha = .6f;
        [SerializeField, Range(.1f, .5f), Tooltip("Khung hộp thoại: pixel mockup trên mỗi pixel sprite; nhỏ hơn = viền khung mảnh hơn.")] private float frameScale = .2f;
        [SerializeField, Range(160, 280), Tooltip("Bề ngang thẻ hộp thoại theo pixel mockup 300 px.")] private float cardWidth = 236;
        [SerializeField, Range(.5f, 1), Tooltip("Nút bị khóa (vd Hoàn tác khi chưa có nước) chỉ tối nhẹ.")] private float disabledTint = .78f;
        [SerializeField, Range(.8f, 1)] private float pressScale = .94f;
        [SerializeField, Tooltip("Đơn vị Canvas trên một pixel mockup; menu lấy referenceResolution.x / 300.")] private float hudUnit = 3.6f;
        [SerializeField, Range(48, 90), Tooltip("Cỡ nút booster theo mockup 300 px, được nhân HudUnit.")] private float boosterSize = 66;
        [SerializeField, Tooltip("Vị trí hai booster: X cách tâm, Y cách đáy safe area, theo mockup 300 px.")] private Vector2 boosterPosition = new Vector2(50, 44);
        [SerializeField, Range(20, 40), Tooltip("Cỡ icon trong booster theo mockup 300 px.")] private float boosterIconSize = 30;
        [SerializeField, Range(1, 6), Tooltip("Giữ thông báo rồi mờ bằng unscaled time.")] private float messageHoldSeconds = 2;
        [SerializeField, Range(.1f, 2), Tooltip("Thời gian mờ dần của thông báo.")] private float messageFadeSeconds = .4f;
        [SerializeField, Range(0, .5f), Tooltip("Độ dày viền chữ HudOutline (tiêu đề, nút, giờ) và HudSmall (nhãn nhỏ).")] private float hudOutlineWidth = .2f, hudSmallOutlineWidth = .12f;
        [SerializeField, Range(0, .4f), Tooltip("Làm đậm nét chữ (TMP Face Dilate). Baloo 2 mảnh hơn viền nên cần dilate để chữ không bị rỗng; trên .3 các lỗ chữ bắt đầu bít.")] private float hudOutlineDilate = .25f, hudSmallDilate = .1f;
        [Header("Bảng màu Claude")]
        [SerializeField] private Color text = Hex("10315A"), secondaryText = Hex("2C5D8A"), primaryText = Hex("5A3B00");
        [SerializeField] private Color panelColor = Color.white, normalButton = Color.white, primaryColor = Color.white;
        [SerializeField] private Color clockColor = Hex("3FA9F5"), lowClock = Hex("E53935"), shade = new Color(20f / 255, 20f / 255, 40f / 255, .42f);
        [SerializeField] private Color skyTop = Hex("8FD3FA"), skyMiddle = Hex("C6EBFF"), skyBottom = Hex("E4F6FF"), cameraBackground = Hex("BFE6FB");
        [SerializeField] private Color grass = Hex("5C9C56"), pavement = Hex("9AA3AE");
        [Header("013 V2 · S1: nền sáng và vignette")]
        [SerializeField, Tooltip("Màu cỏ phía xa; grass là màu phía gần.")] private Color grassFar = Hex("86C876");
        [SerializeField, Tooltip("Navy ở mép màn; tâm ảnh trong suốt.")] private Color vignette = new Color(10f / 255, 30f / 255, 68f / 255, .38f);
        [SerializeField, Range(0, .9f), Tooltip("Bán kính phần tâm không có vignette, theo nửa màn.")] private float vignetteInnerRadius = .55f;
        [SerializeField, Range(.1f, 3), Tooltip("Cỏ kéo dư ngoài bốn góc camera, đơn vị ô bãi.")] private float groundOverscan = 1;
        [SerializeField, Range(0, 1), Tooltip("Menu S1 áp số này vào CameraConfig.padding; runtime vẫn đọc CameraConfig.")] private float cameraPadding = .1f;
        [Header("Cỡ theo Canvas 1080×1920; 1920px tương đương màn dọc tham chiếu")]
        [SerializeField, Range(48, 220), Tooltip("Chiều cao tối thiểu nút theo Canvas; chọn112 để còn ~48px ở màn nhỏ.")] private float buttonHeight = 112;
        [SerializeField, Range(20, 70)] private float bodyFontSize = 38;
        [SerializeField, Range(32, 110)] private float titleFontSize = 64;
        [SerializeField, Range(.5f, 1)] private float pressedTint = .85f;
        [SerializeField, Range(1, 6), Tooltip("Độ dịch nhãn xuống khi nhấn, pixel tham chiếu.")] private float pressOffset = 3;
        [SerializeField, Tooltip("Lề thẻ hộp thoại trong panel toàn màn; không đổi root hay vùng chặn chạm.")] private Vector2 dialogInset = new Vector2(.04f, .08f);
        [SerializeField] private Vector2 levelCellSize = new Vector2(280, 180), levelSpacing = new Vector2(24, 24);
        [SerializeField, Range(2, 5)] private int levelColumns = 3;
        [Header("Cảnh quanh bãi; model đã chuẩn hóa, material asset chung")]
        [SerializeField] private GameObject environmentPrefab = null;
        [SerializeField] private Material groundMaterial = null;
        [SerializeField] private GameObject[] propPrefabs = System.Array.Empty<GameObject>();
        [SerializeField, Range(2, 8)] private float groundMargin = 5;
        [SerializeField, Range(.2f, 1)] private float pavementWidth = .7f;
        [SerializeField, Range(1.1f, 3), Tooltip("Giữ trống ít nhất1 ô quanh mép bãi.")] private float propGap = 1.5f;
        [SerializeField, Range(0, 12)] private int propCount = 8;
        [SerializeField, Range(1.5f, 4)] private float propSpacing = 2.8f;
        [SerializeField, Tooltip("Bỏ số trên xe; không bỏ nhãn cặp portal vì còn giúp đọc luật.")] private bool hideCarNumbers = true;
        [SerializeField] private bool gateStrips = true;
        [SerializeField, Range(.05f, .6f)] private float gateStripDepth = .3f;
        [SerializeField, Range(0, 2)] private float lightIntensity = 1.1f;
        [SerializeField] private Vector3 lightAngles = new Vector3(50, -30, 0);
        [SerializeField] private Color ambient = Hex("4A5568");
        [Header("013 S4 · bóng giả và khay; asset do menu tạo, không material runtime")]
        [SerializeField] private GameObject contactShadowPrefab = null, parkedCarPrefab = null;
        [SerializeField] private GameObject[] southPropPrefabs = System.Array.Empty<GameObject>();
        [SerializeField] private bool trayEnabled = false, southPropsEnabled = false;
        [SerializeField, Range(0, .5f)] private float contactShadowAlpha = .28f;
        [SerializeField, Range(.3f, 3)] private float contactShadowFalloff = .8f;
        [SerializeField, Range(.002f, .03f)] private float contactShadowLift = .008f;
        [SerializeField, Tooltip("Lệch bóng trên trục X/Z của bãi, không quay theo thân xe. Preset hướng đèn50/−30 đi về −X/+Z.")] private Vector2 contactShadowOffset = new Vector2(-.12f, .1f);
        [SerializeField, Range(.5f, 1.2f)] private float carShadowWidth = .9f, carShadowLengthRatio = .95f;
        [SerializeField, Range(.05f, .6f)] private float trayThickness = .25f;
        [SerializeField] private Color pavementSide = Hex("7E8B9A"), pavementHighlight = new Color(1, 1, 1, .6f);
        [SerializeField, Range(.01f, .12f)] private float pavementHighlightWidth = .035f;
        [SerializeField, Range(0, 1.2f), Tooltip("015: bán kính bo góc khay bãi, ô (0 = góc vuông như 013).")] private float trayCornerRadius = .45f;
        [SerializeField, Range(.2f, 2)] private float groundShadowSpread = 1;
        [Header("016 · Phố quanh trạm rửa: 2 phố ngang + 2 phố dọc chạy ra ngoài màn hình")]
        [SerializeField, Tooltip("Bật phố quanh bãi; xe ra cổng chạy lên phố (FeelConfig 016).")] private bool streetsEnabled = false;
        [SerializeField, Range(.7f, 4), Tooltip("Khoảng từ mép bãi tới mép trong của phố, ô (vỉa hè khay rộng Pavement Width). Càng xa thì bãi càng nhỏ trên màn dọc.")] private float streetInner = .8f;
        [SerializeField, Range(.6f, 2), Tooltip("Bề rộng mặt đường, ô.")] private float streetWidth = .95f;
        [SerializeField, Range(0, 1), Tooltip("Phần bề rộng phố hai bên mà camera giữ trong khung (1 = thấy trọn, nhỏ hơn = bãi to hơn).")] private float streetVisible = .9f;
        [SerializeField, Range(10, 80), Tooltip("Chiều dài mỗi phố tính từ tâm bãi ra mỗi phía, ô (đủ ra khỏi màn hình).")] private float streetLength = 40;
        [SerializeField, Tooltip("Material mặt đường (U dọc đường theo ô, V ngang đường 0..1).")] private Material roadMaterial = null;
        [Header("016 · Cảnh báo kẹt xe: viền đỏ nhấp nháy quanh màn hình")]
        [SerializeField] private Color stuckEdgeColor = Hex("FF2740");
        [SerializeField, Range(40, 320), Tooltip("Bề rộng viền, đơn vị Canvas (màn rộng ~980). Đổi xong chạy lại menu Build Stuck Edge.")] private float stuckEdgeWidth = 150;
        [SerializeField, Range(.5f, 2), Tooltip("Một nhịp sáng–mờ, giây (không dưới 0,5 để tránh nháy gắt).")] private float stuckPulseSeconds = .9f;
        [SerializeField, Range(0, 1)] private float stuckAlphaMin = .2f, stuckAlphaMax = 1;
        [Header("018 · Combo và kỷ lục (hình Codex vẽ ở Art/UI/Combo; menu 018 UI/Build Combo gán)")]
        [SerializeField] private Sprite comboWord = null;
        [SerializeField, Tooltip("Đúng 10 hình, theo thứ tự 0–9, cùng chiều cao.")] private Sprite[] comboDigits = new Sprite[0];
        [SerializeField] private Sprite recordBadge = null, comboBurst = null, comboSpark = null, comboRing = null;
        [SerializeField] private Color comboBurstColor = new Color(1, .9f, .45f, .85f), recordFlashColor = new Color(1, .93f, .55f, 1);
        [SerializeField, Range(0, 40), Tooltip("Hai chữ số chồng mép nhau bao nhiêu pixel của hình gốc (hình có đệm hai bên).")] private float comboDigitOverlap = 16;
        [SerializeField, Range(-40, 40), Tooltip("Hạ chữ Combo bao nhiêu pixel hình gốc để chân chữ ngang chân số.")] private float comboWordDrop = 5;
        [SerializeField, Range(1, 4), Tooltip("Cỡ quầng sáng theo chiều cao chữ số.")] private float comboBurstScale = 1.9f;
        [SerializeField, Range(60, 400)] private float popupDigitHeight = 175;
        [Header("016 · Khu phố hoạt hình sinh theo màn (khi bật thì thay nền, phố và props cũ; tạo asset bằng menu 016 Toy → City Setup)")]
        [SerializeField] private bool cityEnabled = false;
        [SerializeField, Tooltip("Unlit + palette cho nền/đường.")] private Material cityGroundMaterial = null;
        [SerializeField, Tooltip("Toy Lit có viền cho vật gần bãi.")] private Material cityPropMaterial = null;
        [SerializeField, Tooltip("Cảnh xa; đổi sang M_CityToyPlain để bỏ viền nếu máy yếu. Trống = dùng material vật gần.")] private Material cityFillMaterial = null;
        [SerializeField] private Color cityGrass = Hex("A3C75F"), cityLot = Hex("737CA3"), cityLotLines = Hex("98A0C4"), cityLotCurb = Hex("E4E0F2");
        [SerializeField, Range(.1f, .5f), Tooltip("Độ cao tối đa props dải dưới; S4 giữ ≤0,5 ô.")] private float southPropHeight = .45f;
        [SerializeField, Tooltip("Cỡ lớn nhất của Garage/Office; số khởi điểm chờ vòng ảnh S4.")] private Vector2 buildingSizes = new Vector2(2.8f, 2);
        [SerializeField, Tooltip("Cỡ lớn nhất của cây nhỏ/lớn; số khởi điểm chờ vòng ảnh S4.")] private Vector2 treeSizes = new Vector2(1.1f, 1.5f);
        [SerializeField, Range(.5f, 3)] private float sceneryLightSize = 1.2f;
        [SerializeField, Range(2, 6)] private float sceneryRoadSize = 3.8f;
        [Header("016 · Nút bàn xoay")]
        [SerializeField] private Sprite tableRotateBadge = null;
        [SerializeField, Range(.2f, .8f), Tooltip("Đường kính huy hiệu theo đường kính vùng chạm của bàn xoay.")] private float tableBadgeRatio = DefaultTableBadgeRatio;
        [SerializeField, Range(.5f, .9f), Tooltip("Khoảng từ tâm bàn đến huy hiệu, tính theo ô và hướng về làn đối diện xe.")] private float tableBadgeLaneOffset = DefaultTableBadgeLaneOffset;
        [SerializeField, Range(0, .2f), Tooltip("Khoảng hở tối thiểu giữa huy hiệu và hình chiếu của xe, theo đường kính vùng chạm.")] private float tableBadgeCarGap = DefaultTableBadgeCarGap;
        [Header("016 · Hộp Cài đặt trên Trang chủ (đơn vị Canvas)")]
        [SerializeField] private Vector2 menuSettingsSize = new Vector2(760, 520);
        [SerializeField, Min(0)] private float menuSettingsHeaderInset = 88;
        [SerializeField] private Vector2 menuSettingsCloseInset = new Vector2(65, 65);
        [SerializeField, Min(1)] private float menuSettingsCloseSize = 94;
        [SerializeField] private Vector2 menuSettingsTogglePosition = new Vector2(155, -55);
        [SerializeField] private Vector2 menuSettingsToggleSize = new Vector2(240, 184);
        [SerializeField, Min(1)] private float menuSettingsToggleIconSize = 132;
        [SerializeField, Min(1)] private float menuSettingsToggleFontSize = 44;

        public Sprite PrimaryButton => primaryButton;
        public Sprite RegularButton => regularButton;
        public Sprite DangerButton => dangerButton;
        public Sprite Panel => panel;
        public Sprite ClockTrack => clockTrack;
        public Sprite ClockFill => clockFill;
        public Sprite ToggleBox => toggleBox;
        public Sprite ToggleCheck => toggleCheck;
        public TMP_FontAsset TitleFont => titleFont;
        public TMP_FontAsset BodyFont => bodyFont;
        public TMP_SpriteAsset Icons => icons;
        public Sprite ClockNormal => clockNormal;
        public Sprite ClockLow => clockLow;
        public Sprite HintOn => hintOn;
        public Sprite HintOff => hintOff;
        public Sprite BadgeOn => badgeOn;
        public Sprite BadgeOff => badgeOff;
        public Material HudOutline => hudOutline;
        public Material HudSmall => hudSmall;
        public Material CardText => cardText;
        public Color PillOutline => pillOutline;
        public float DimAlpha => dimAlpha;
        public float FrameScale => frameScale;
        public float CardWidth => cardWidth;
        public float DisabledTint => disabledTint;
        public float PressScale => pressScale;
        public float HudUnit => hudUnit;
        public float BoosterSize => boosterSize;
        public Vector2 BoosterPosition => boosterPosition;
        public float BoosterIconSize => boosterIconSize;
        public float MessageHoldSeconds => messageHoldSeconds;
        public float MessageFadeSeconds => messageFadeSeconds;
        public float HudOutlineWidth => hudOutlineWidth;
        public float HudSmallOutlineWidth => hudSmallOutlineWidth;
        public float HudOutlineDilate => hudOutlineDilate;
        public float HudSmallDilate => hudSmallDilate;
        public bool HasHudSkin => hudOutline != null && hudSmall != null && cardText != null;
        public Color Text => text;
        public Color SecondaryText => secondaryText;
        public Color PrimaryText => primaryText;
        public Color PanelColor => panelColor;
        public Color NormalButton => normalButton;
        public Color PrimaryColor => primaryColor;
        [Header("019 · Hướng dẫn (đơn vị theo Canvas 1080×1920, thời gian không scale)")]
        [SerializeField, Tooltip("Màu lớp tối quanh vùng sáng.")] private Color tutorialDim = new Color(.03f, .05f, .16f, .72f);
        [SerializeField] private Color tutorialRing = new Color(1, .85f, .24f, 1);
        [SerializeField, Range(0, 24)] private float tutorialRingWidth = 8;
        [SerializeField, Range(.4f, 3)] private float tutorialRingPulseSeconds = 1.1f;
        [SerializeField, Range(0, 1)] private float tutorialRingAlphaMin = .45f;
        [SerializeField, Range(0, 60), Tooltip("Lề vùng sáng quanh vật được dạy.")] private float tutorialHolePadding = 10;
        [SerializeField, Range(0, 120)] private float tutorialCornerRadius = 36;
        [SerializeField, Range(.05f, 1)] private float tutorialFadeSeconds = .2f;
        [SerializeField, Range(0, 2), Tooltip("Bước giải thích bỏ qua cú chạm trong khoảng này.")] private float tutorialTapDelay = .45f;
        [SerializeField, Tooltip("Hai chỗ đặt dòng chữ (tỉ lệ chiều cao màn): trên, dưới. Chọn chỗ che vùng sáng ít hơn.")] private Vector2 tutorialBubbleHeights = new Vector2(.74f, .245f);
        [SerializeField, Range(.1f, 1)] private float tutorialNudgeSeconds = .4f;
        [SerializeField, Range(0, 80)] private float tutorialNudgeDistance = 26;
        [SerializeField, Tooltip("Khung hình bàn tay ấn xuống (finger1–7 của bộ Sand Puzzle Clone).")] private Sprite[] tutorialTapFrames = System.Array.Empty<Sprite>();
        [SerializeField, Tooltip("Bàn tay kéo (ic_finger).")] private Sprite tutorialDragHand = null;
        [SerializeField, Tooltip("Đầu ngón trỏ trong ảnh (0–1).")] private Vector2 tutorialTapPivot = new Vector2(.09f, .73f), tutorialDragPivot = new Vector2(.18f, .89f);
        [SerializeField] private Vector2 tutorialTapSize = new Vector2(220, 220), tutorialDragSize = new Vector2(160, 180);
        [SerializeField, Range(.6f, 3)] private float tutorialTapPeriod = 1.2f;
        [SerializeField, Range(0, 150)] private float tutorialTapApproach = 36;
        [SerializeField, Range(1, 4)] private float tutorialDragPeriod = 2;
        [SerializeField, Range(1, 8), Tooltip("Gợi ý trong màn chơi hiện bàn tay trong bấy nhiêu giây.")] private float tutorialHintSeconds = 5;
        public Color TutorialDim => tutorialDim;
        public Color TutorialRing => tutorialRing;
        public float TutorialRingWidth => tutorialRingWidth;
        public float TutorialRingPulseSeconds => Mathf.Max(.4f, tutorialRingPulseSeconds);
        public float TutorialRingAlphaMin => tutorialRingAlphaMin;
        public float TutorialHolePadding => tutorialHolePadding;
        public float TutorialCornerRadius => tutorialCornerRadius;
        public float TutorialFadeSeconds => Mathf.Max(.05f, tutorialFadeSeconds);
        public float TutorialTapDelay => tutorialTapDelay;
        public Vector2 TutorialBubbleHeights => tutorialBubbleHeights;
        public float TutorialNudgeSeconds => Mathf.Max(.1f, tutorialNudgeSeconds);
        public float TutorialNudgeDistance => tutorialNudgeDistance;
        public Sprite[] TutorialTapFrames => tutorialTapFrames;
        public Sprite TutorialDragHand => tutorialDragHand;
        public Vector2 TutorialTapPivot => tutorialTapPivot;
        public Vector2 TutorialDragPivot => tutorialDragPivot;
        public Vector2 TutorialTapSize => tutorialTapSize;
        public Vector2 TutorialDragSize => tutorialDragSize;
        public float TutorialTapPeriod => Mathf.Max(.6f, tutorialTapPeriod);
        public float TutorialTapApproach => tutorialTapApproach;
        public float TutorialDragPeriod => Mathf.Max(1, tutorialDragPeriod);
        public float TutorialHintSeconds => Mathf.Max(1, tutorialHintSeconds);
        [Header("020 · Chữ khen khi xe sạch ra cổng (đơn vị Canvas)")]
        [SerializeField, Range(40, 150)] private float praiseFontSize = 92;
        [SerializeField, Tooltip("Màu chữ chuyển từ trên xuống dưới; viền lấy HudOutline.")] private Color praiseTop = Color.white, praiseBottom = new Color(1, .79f, .16f, 1);
        [SerializeField, Range(0, 300), Tooltip("Chữ bay lên bao xa trong thời gian tồn tại.")] private float praiseRise = 130;
        [SerializeField, Range(0, 20), Tooltip("Chữ nghiêng so le trái/phải.")] private float praiseTilt = 7;
        [SerializeField, Range(0, 150)] private float praiseSparkSize = 72;
        [SerializeField] private Color praiseSparkColor = new Color(1, .93f, .45f, 1);
        public float PraiseFontSize => praiseFontSize;
        public Color PraiseTop => praiseTop;
        public Color PraiseBottom => praiseBottom;
        public float PraiseRise => praiseRise;
        public float PraiseTilt => praiseTilt;
        public float PraiseSparkSize => praiseSparkSize;
        public Color PraiseSparkColor => praiseSparkColor;
        [Header("021 · Màn thắng: logo (menu '021 UI/Setup Win Logo' gán hình) và pháo 029")]
        [SerializeField, Tooltip("logo_layout.json: vị trí từng mảnh logo. Trống thì thắng mở bảng như cũ.")] private TextAsset winLogoLayout = null;
        [SerializeField] private Sprite[] winLogoSprites = new Sprite[0];
        [SerializeField, Tooltip("Project dùng không gian màu Linear nên alpha phải rất cao mới ra gần đen.")] private Color winDimColor = new Color(.07f, .031f, .173f, .975f);
        [SerializeField, Range(0, 1), Tooltip("Độ tối còn lại phía sau bảng Thắng.")] private float winBackdropAlpha = .92f;
        [SerializeField, Range(.4f, 1), Tooltip("Bề ngang logo so với bề ngang màn.")] private float winLogoWidth = .86f;
        [SerializeField, Range(-.3f, .3f), Tooltip("Tâm logo cao hơn giữa màn bao nhiêu (tỉ lệ chiều cao).")] private float winLogoLift = .08f;
        [SerializeField] private Color[] winConfettiColors = { new Color(.91f, .29f, .55f), new Color(.21f, .76f, 1), new Color(1, .82f, .25f), new Color(.39f, .8f, .25f), new Color(1, .59f, .16f), new Color(.57f, .3f, 1) };
        [SerializeField, Range(40, 240), Tooltip("Số mảnh giấy đợt đầu; đợt sau bằng nửa đợt trước.")] private int winSliverCount = 180;
        [SerializeField, Range(.3f, 1.3f), Tooltip("Mảnh bay cao nhất tới bao nhiêu phần chiều cao màn.")] private float winConfettiRise = 1.05f;
        [SerializeField, Range(50, 900), Tooltip("Tốc độ rơi cuối của mảnh giấy.")] private float winConfettiFall = 290;
        [SerializeField, Range(10, 90), Tooltip("Chiều dài mảnh giấy.")] private float winConfettiSize = 34;
        [SerializeField, Range(3, 40), Tooltip("Bề ngang mảnh giấy.")] private float winSliverWidth = 10;
        [SerializeField, Range(0, 16), Tooltip("Số dải sáng đợt đầu; đợt sau bằng nửa đợt trước.")] private int winStreamerCount = 10;
        [SerializeField, Range(4, 40), Tooltip("Bề dày lõi dải sáng ở đầu.")] private float winStreamerWidth = 13;
        [SerializeField] private Color[] winStreamerColors = { new Color(.16f, .92f, .76f), new Color(1, .84f, .2f), new Color(.65f, .92f, .24f), new Color(1, .36f, .63f), new Color(.27f, .78f, 1) };
        [Header("021 · Bố cục HUD (menu '021 UI/Apply Layout' dựng)")]
        [SerializeField, Tooltip("Màu chữ đồng hồ trên pill thường và pill sắp hết giờ.")] private Color clockTextNormal = Color.white, clockTextLow = Color.white;
        public Color ClockTextNormal => clockTextNormal;
        public Color ClockTextLow => clockTextLow;
        [Header("023 · Bảng nhận thưởng và xu bay")]
        [SerializeField, Range(.1f, 1)] private float rewardBannerSeconds = .26f;
        [SerializeField, Range(0, 180), Tooltip("Quầng sáng sau chồng xu xoay bao nhiêu độ mỗi giây.")] private float rewardGlowDegrees = 28;
        [SerializeField, Range(.2f, 2), Tooltip("Một xu bay từ giữa màn tới ô tiền.")] private float coinFlySeconds = .75f;
        [SerializeField, Range(0, .3f)] private float coinFlyStagger = .055f;
        [SerializeField, Range(40, 220)] private float coinFlySize = 104;
        [SerializeField, Range(0, 500), Tooltip("Xu nổ tung ra bao xa trước khi bay về.")] private float coinBurstRadius = 260;
        public float RewardBannerSeconds => rewardBannerSeconds;
        public float RewardGlowDegrees => rewardGlowDegrees;
        public float CoinFlySeconds => coinFlySeconds;
        public float CoinFlyStagger => coinFlyStagger;
        public float CoinFlySize => coinFlySize;
        public float CoinBurstRadius => coinBurstRadius;
        public bool HasWinShow =>winLogoLayout != null && winLogoSprites != null && winLogoSprites.Length > 0;
        public TextAsset WinLogoLayout => winLogoLayout;
        public Sprite WinLogoSprite(string spriteName)
        {
            for (int i = 0; winLogoSprites != null && i < winLogoSprites.Length; i++)
            {
                if (winLogoSprites[i] != null && winLogoSprites[i].name == spriteName) { return winLogoSprites[i]; }
            }

            return null;
        }

        public int WinSliverCount => winSliverCount;
        public int WinStreamerCount => winStreamerCount;
        public float WinStreamerWidth => winStreamerWidth;
        public float WinSliverWidth => winSliverWidth;
        public Color WinConfettiColor(int index) => winConfettiColors != null && winConfettiColors.Length > 0 ? winConfettiColors[index % winConfettiColors.Length] : Color.white;
        public Color WinStreamerColor(int index) => winStreamerColors != null && winStreamerColors.Length > 0 ? winStreamerColors[index % winStreamerColors.Length] : Color.white;
        public float WinConfettiRise => winConfettiRise;
        public float WinConfettiFall => winConfettiFall;
        public float WinConfettiSize => winConfettiSize;
        public Color WinDimColor => winDimColor;
        public float WinBackdropAlpha => winBackdropAlpha;
        public float WinLogoWidth => winLogoWidth;
        public float WinLogoLift => winLogoLift;
        public Color ClockColor => clockColor;
        public Color LowClock => lowClock;
        public Color Shade => shade;
        public Color SkyTop => skyTop;
        public Color SkyMiddle => skyMiddle;
        public Color SkyBottom => skyBottom;
        public Color CameraBackground => cameraBackground;
        public Color Grass => grass;
        public Color GrassFar => grassFar;
        public Color Vignette => vignette;
        public float VignetteInnerRadius => vignetteInnerRadius;
        public float GroundOverscan => groundOverscan;
        public float CameraPadding => cameraPadding;
        public Color Pavement => pavement;
        public float ButtonHeight => buttonHeight;
        public float BodyFontSize => bodyFontSize;
        public float TitleFontSize => titleFontSize;
        public float PressedTint => pressedTint;
        public float PressOffset => pressOffset;
        [System.Serializable]
        public struct PressedSprite
        {
            public Sprite normal;
            public Sprite down;
        }
        [SerializeField, Tooltip("030: hình nút lúc đang giữ (mặt lõm vào viền), ghép theo hình thường.")] private PressedSprite[] pressedSprites = new PressedSprite[0];
        [SerializeField, Range(0, 24), Tooltip("030: chữ lún theo mặt nút khi đang giữ, đơn vị Canvas.")] private float pressedLabelDrop = 8;
        [SerializeField, Range(0, 1), Tooltip("030: bảng mở trong bao lâu, giây. 0 = hiện ngay.")] private float dialogPopSeconds = .22f;
        [SerializeField, Range(.5f, 1), Tooltip("030: cỡ lúc bắt đầu mở bảng.")] private float dialogPopFrom = .85f;
        [SerializeField, Range(1, 1.3f), Tooltip("030: cỡ vượt đỉnh khi mở bảng.")] private float dialogPopOver = 1.05f;
        public float PressedLabelDrop => pressedLabelDrop;
        public float DialogPopSeconds => dialogPopSeconds;
        public float DialogPopFrom => dialogPopFrom;
        public float DialogPopOver => dialogPopOver;
        public Sprite Pressed(Sprite normal)
        {
            if (normal == null || pressedSprites == null) { return null; }
            foreach (var pair in pressedSprites)
            {
                if (pair.normal == normal) { return pair.down; }
            }
            return null;
        }
        public Vector2 DialogInset => dialogInset;
        public Vector2 LevelCellSize => levelCellSize;
        public Vector2 LevelSpacing => levelSpacing;
        public int LevelColumns => levelColumns;
        public GameObject EnvironmentPrefab => environmentPrefab;
        public Material GroundMaterial => groundMaterial;
        public GameObject[] PropPrefabs => propPrefabs;
        public float GroundMargin => groundMargin;
        public float PavementWidth => pavementWidth;
        public float PropGap => propGap;
        public int PropCount => propCount;
        public float PropSpacing => propSpacing;
        public bool HideCarNumbers => hideCarNumbers;
        public bool GateStrips => gateStrips;
        public float GateStripDepth => gateStripDepth;
        public float LightIntensity => lightIntensity;
        public Vector3 LightAngles => lightAngles;
        public Color Ambient => ambient;
        public GameObject ContactShadowPrefab => contactShadowPrefab;
        [SerializeField, Tooltip("028: material bóng đổ đúng dáng (menu '028 Art/Setup Shadows'); trống thì chỉ còn bóng mờ dưới gầm.")] private Material planarShadowMaterial = null;
        public Material PlanarShadowMaterial => planarShadowMaterial;
        [SerializeField, Tooltip("030: viền xe (menu '030 Art/Setup Car Outline'); trống thì xe không có viền.")] private CarOutlineStyle carOutline = null;
        public CarOutlineStyle CarOutline => carOutline;
        public GameObject ParkedCarPrefab => parkedCarPrefab;
        public GameObject[] SouthPropPrefabs => southPropPrefabs;
        public bool TrayEnabled => trayEnabled;
        public bool SouthPropsEnabled => southPropsEnabled;
        public float ContactShadowAlpha => contactShadowAlpha;
        public float ContactShadowFalloff => contactShadowFalloff;
        public float ContactShadowLift => contactShadowLift;
        public Vector2 ContactShadowOffset => contactShadowOffset;
        public float CarShadowWidth => carShadowWidth;
        public float CarShadowLengthRatio => carShadowLengthRatio;
        public float TrayThickness => trayThickness;
        public Color PavementSide => pavementSide;
        public Color PavementHighlight => pavementHighlight;
        public float PavementHighlightWidth => pavementHighlightWidth;
        public float TrayCornerRadius => trayCornerRadius;
        public float GroundShadowSpread => groundShadowSpread;
        public Color StuckEdgeColor => stuckEdgeColor;
        public float StuckEdgeWidth => Mathf.Max(1, stuckEdgeWidth);
        public float StuckPulseSeconds => Mathf.Max(.5f, stuckPulseSeconds);
        public float StuckAlphaMin => stuckAlphaMin;
        public float StuckAlphaMax => stuckAlphaMax;
        public Sprite ComboWord => comboWord;
        public Sprite ComboDigit(int value) => comboDigits != null && value >= 0 && value < comboDigits.Length ? comboDigits[value] : null;
        public Sprite RecordBadge => recordBadge;
        public Sprite ComboBurst => comboBurst;
        public Sprite ComboSpark => comboSpark;
        public Sprite ComboRing => comboRing;
        public Color ComboBurstColor => comboBurstColor;
        public Color RecordFlashColor => recordFlashColor;
        public float ComboDigitOverlap => comboDigitOverlap;
        public float ComboWordDrop => comboWordDrop;
        public float ComboBurstScale => comboBurstScale;
        public float PopupDigitHeight => popupDigitHeight;
        [SerializeField, Tooltip("028: khung cảnh quanh bãi khi mở game. Bảng DEV đổi tạm được để so sánh.")] private SceneStyle sceneStyle = SceneStyle.Town;
        [SerializeField, Tooltip("028: màu nền ngoài khung của theme biển.")] private Color beachSand = new Color32(234, 217, 182, 255);
        public SceneStyle SceneStyle => sceneStyle;
        [SerializeField, Tooltip("029: số đo, màu và vật trang trí của phố một lối ra (Scene Style = Lane).")] private LaneTheme laneTheme = null;
        public LaneTheme Lane => laneTheme;
        public Color BeachSand => beachSand;
        public bool CityEnabled => cityEnabled && cityGroundMaterial != null && cityPropMaterial != null;
        public Material CityGroundMaterial => cityGroundMaterial;
        public Material CityPropMaterial => cityPropMaterial;
        public Material CityFillMaterial => cityFillMaterial != null ? cityFillMaterial : cityPropMaterial;
        public Color CityGrass => cityGrass;
        public Color CityLot => cityLot;
        public Color CityLotLines => cityLotLines;
        public Color CityLotCurb => cityLotCurb;
        public bool StreetsEnabled => CityEnabled || streetsEnabled && roadMaterial != null;
        public float StreetInner => streetInner;
        public float StreetWidth => streetWidth;
        public float StreetVisible => streetVisible;
        public float StreetLength => streetLength;
        public Material RoadMaterial => roadMaterial;
        public float SouthPropHeight => southPropHeight;
        public Vector2 BuildingSizes => buildingSizes;
        public Vector2 TreeSizes => treeSizes;
        public float SceneryLightSize => sceneryLightSize;
        public float SceneryRoadSize => sceneryRoadSize;
        public Sprite TableRotateBadge => tableRotateBadge;
        public float TableBadgeRatio => tableBadgeRatio;
        public float TableBadgeLaneOffset => tableBadgeLaneOffset;
        public float TableBadgeCarGap => tableBadgeCarGap;
        public Vector2 MenuSettingsSize => menuSettingsSize;
        public float MenuSettingsHeaderInset => menuSettingsHeaderInset;
        public Vector2 MenuSettingsCloseInset => menuSettingsCloseInset;
        public float MenuSettingsCloseSize => menuSettingsCloseSize;
        public Vector2 MenuSettingsTogglePosition => menuSettingsTogglePosition;
        public Vector2 MenuSettingsToggleSize => menuSettingsToggleSize;
        public float MenuSettingsToggleIconSize => menuSettingsToggleIconSize;
        public float MenuSettingsToggleFontSize => menuSettingsToggleFontSize;
        public string Stars(int count)
        {
            count = Mathf.Clamp(count, 0, 3);
            // Không dùng thuộc tính tint=: TMP 3.0.7 coi nó là tag sai và vẽ sprite "?" mặc định thay cho sao. Sprite UiIcons giữ nguyên màu gốc.
            string full = "<sprite name=star_full>", empty = "<sprite name=star_empty>";
            return (count > 0 ? full : empty) + (count > 1 ? full : empty) + (count > 2 ? full : empty);
        }
        private static Color Hex(string rgb)
        {
            ColorUtility.TryParseHtmlString("#" + rgb, out var color);
            return color;
        }
        private void OnValidate()
        {
            buttonHeight = Clean(buttonHeight, 48, 220, 112);
            bodyFontSize = Clean(bodyFontSize, 20, 70, 38);
            titleFontSize = Clean(titleFontSize, 32, 110, 64);
            pressedTint = Clean(pressedTint, .5f, 1, .85f);
            pressOffset = Clean(pressOffset, 1, 6, 3);
            pressScale = Clean(pressScale, .8f, 1, .94f);
            hudUnit = Clean(hudUnit, .1f, 12, 3.6f);
            boosterSize = Clean(boosterSize, 48, 90, 66);
            boosterPosition.x = Clean(boosterPosition.x, 30, 75, 50);
            boosterPosition.y = Clean(boosterPosition.y, 25, 60, 44);
            boosterIconSize = Clean(boosterIconSize, 20, 40, 30);
            disabledTint = Clean(disabledTint, .5f, 1, .78f);
            dimAlpha = Clean(dimAlpha, 0, 1, .6f);
            frameScale = Clean(frameScale, .1f, .5f, .2f);
            cardWidth = Clean(cardWidth, 160, 280, 236);
            messageHoldSeconds = Clean(messageHoldSeconds, 1, 6, 2);
            messageFadeSeconds = Clean(messageFadeSeconds, .1f, 2, .4f);
            hudOutlineWidth = Clean(hudOutlineWidth, 0, .5f, .2f);
            hudOutlineDilate = Clean(hudOutlineDilate, 0, .4f, .25f);
            hudSmallDilate = Clean(hudSmallDilate, 0, .4f, .1f);
            hudSmallOutlineWidth = Clean(hudSmallOutlineWidth, 0, .5f, .12f);
            groundMargin = Clean(groundMargin, 2, 8, 5);
            vignetteInnerRadius = Clean(vignetteInnerRadius, 0, .9f, .55f);
            groundOverscan = Clean(groundOverscan, .1f, 3, 1);
            cameraPadding = Clean(cameraPadding, 0, 1, .1f);
            pavementWidth = Clean(pavementWidth, .2f, 1, .7f);
            propGap = Clean(propGap, 1.1f, 3, 1.5f);
            propCount = Mathf.Clamp(propCount, 0, 12);
            propSpacing = Clean(propSpacing, 1.5f, 4, 2.8f);
            gateStripDepth = Clean(gateStripDepth, .05f, .6f, .3f);
            lightIntensity = Clean(lightIntensity, 0, 2, 1.1f);
            contactShadowAlpha = Clean(contactShadowAlpha, 0, .5f, .28f);
            contactShadowFalloff = Clean(contactShadowFalloff, .3f, 3, .8f);
            contactShadowLift = Clean(contactShadowLift, .002f, .03f, .008f);
            contactShadowOffset.x = Clean(contactShadowOffset.x, -.3f, .3f, -.12f);
            contactShadowOffset.y = Clean(contactShadowOffset.y, -.3f, .3f, .1f);
            carShadowWidth = Clean(carShadowWidth, .5f, 1.2f, .9f);
            carShadowLengthRatio = Clean(carShadowLengthRatio, .5f, 1.2f, .95f);
            trayThickness = Clean(trayThickness, .05f, .6f, .25f);
            pavementHighlightWidth = Clean(pavementHighlightWidth, .01f, .12f, .035f);
            trayCornerRadius = Clean(trayCornerRadius, 0, 1.2f, .45f);
            groundShadowSpread = Clean(groundShadowSpread, .2f, 2, 1);
            southPropHeight = Clean(southPropHeight, .1f, .5f, .45f);
            buildingSizes.x = Clean(buildingSizes.x, 1, 5, 2.8f);
            buildingSizes.y = Clean(buildingSizes.y, 1, 5, 2);
            treeSizes.x = Clean(treeSizes.x, .5f, 3, 1.1f);
            treeSizes.y = Clean(treeSizes.y, .5f, 3, 1.5f);
            sceneryLightSize = Clean(sceneryLightSize, .5f, 3, 1.2f);
            sceneryRoadSize = Clean(sceneryRoadSize, 2, 6, 3.8f);
            tableBadgeRatio = Clean(tableBadgeRatio, .2f, .8f, DefaultTableBadgeRatio);
            tableBadgeLaneOffset = Clean(tableBadgeLaneOffset, .5f, .9f, DefaultTableBadgeLaneOffset);
            tableBadgeCarGap = Clean(tableBadgeCarGap, 0, .2f, DefaultTableBadgeCarGap);
            dialogInset.x = Clean(dialogInset.x, 0, .2f, .04f);
            dialogInset.y = Clean(dialogInset.y, 0, .2f, .08f);
            levelCellSize.x = Clean(levelCellSize.x, 160, 400, 280);
            levelCellSize.y = Clean(levelCellSize.y, 112, 300, 180);
            levelSpacing.x = Clean(levelSpacing.x, 0, 60, 24);
            levelSpacing.y = Clean(levelSpacing.y, 0, 60, 24);
            levelColumns = Mathf.Clamp(levelColumns, 2, 5);
        }
        private static float Clean(float value, float min, float max, float fallback)
        {
            return float.IsNaN(value) || float.IsInfinity(value) ? fallback : Mathf.Clamp(value, min, max);
        }
    }
}
