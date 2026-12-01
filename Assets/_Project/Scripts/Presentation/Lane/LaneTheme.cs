using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 029: khu phố "một lối ra": số đo đường, bảng màu phẳng và material. Chỉ là hình.
    public sealed class LaneTheme : ScriptableObject
    {
        [Header("Đường (đơn vị ô)")]
        [SerializeField, Range(.4f, 1.5f), Tooltip("Từ mép bãi tới mép trong của đường; đủ chỗ cho dải màu trước cổng.")] private float roadGap = .55f;
        [SerializeField, Range(.5f, 1.2f), Tooltip("Bề rộng mặt đường.")] private float roadWidth = .72f;
        [SerializeField, Range(.05f, .4f), Tooltip("Bề rộng vỉa viền.")] private float curbWidth = .1f;
        [SerializeField, Range(.02f, .2f), Tooltip("Bề dày vỉa nhìn thấy ở mép dưới.")] private float curbFace = .06f;
        [SerializeField, Range(.2f, 1.2f), Tooltip("Bán kính cua ở bốn góc (tim đường).")] private float cornerRadius = .6f;
        [SerializeField, Range(.2f, 1), Tooltip("Bán kính cua từ cạnh trên vào đường ra.")] private float exitRadius = .45f;
        [SerializeField, Range(6, 30), Tooltip("Chiều dài đường ra tính từ cạnh trên; đủ để xe khuất màn hình.")] private float exitLength = 11;
        [SerializeField, Range(.6f, 1), Tooltip("Cỡ xe khi chạy trên đường so với trên bãi.")] private float roadCarScale = .8f;
        [SerializeField, Range(.6f, 3), Tooltip("Khoảng cách giữa hai mũi tên chỉ chiều.")] private float arrowSpacing = 1.35f;

        [Header("Màu phẳng (theo mẫu đã duyệt 029-f)")]
        [SerializeField] private Color ground = new Color32(170, 156, 194, 255);
        [SerializeField] private Color island = new Color32(203, 191, 211, 255);
        [SerializeField] private Color curb = new Color32(235, 211, 199, 255);
        [SerializeField] private Color curbSide = new Color32(194, 165, 165, 255);
        [SerializeField] private Color road = new Color32(89, 97, 135, 255);
        [SerializeField] private Color arrow = new Color32(150, 156, 188, 255);

        [SerializeField, Tooltip("Ô màu trước cổng, theo thứ tự màu xe: hồng, xanh dương, vàng, xanh lá, cam, tím.")]
        private Color[] gatePads =
        {
            new Color32(232, 74, 140, 255), new Color32(47, 140, 240, 255), new Color32(255, 210, 63, 255),
            new Color32(53, 180, 90, 255), new Color32(255, 138, 38, 255), new Color32(155, 79, 224, 255)
        };

        [Header("Phố 3D")]
        [SerializeField, Tooltip("Góc camera nhìn xuống; vật dựng theo góc này.")] private float viewTilt = 58;
        [SerializeField] private Material groundMaterial = null;

        [SerializeField] private Material solidMaterial = null;
        [SerializeField] private Material solidShadowMaterial = null;
        [SerializeField, Range(0, .06f), Tooltip("036: bề dày viền tối (màu Line của palette phố) quanh từng nhà, cây, đồ vật; đơn vị thế giới, 0,016 ≈ viền xe 1,0 ở màn 5×5; người làm chọn 0,008 (≈ 0,5). 0 = không viền.")]
        private float solidOutline = .008f;
        [SerializeField, Range(0, 1), Tooltip("036: chỉ viền khối có cạnh lớn nhất từ chừng này trở lên (đơn vị thế giới): bỏ cửa sổ, cửa, hoa, búi cỏ để giữ ngân sách tam giác.")]
        private float solidOutlineMinSize = .3f;

        public float RoadWidth => roadWidth;
        public float CurbWidth => curbWidth;
        public float CurbFace => curbFace;
        public float RoadCarScale => roadCarScale;
        public float ArrowSpacing => arrowSpacing;
        public Color Ground => ground;
        public Color Island => island;
        public Color Curb => curb;
        public Color CurbSide => curbSide;
        public Color Road => road;
        public Color Arrow => arrow;
        public int GatePadCount => gatePads != null ? gatePads.Length : 0;
        public Color GatePad(int color) => gatePads[color];
        public float ViewTilt => viewTilt;
        public Material GroundMaterial => groundMaterial;
        public bool Ready => groundMaterial != null && solidMaterial != null && solidShadowMaterial != null;
        public Material SolidMaterial => solidMaterial;
        public Material SolidShadowMaterial => solidShadowMaterial;
        public float SolidOutline => solidOutline;
        public float SolidOutlineMinSize => solidOutlineMinSize;
        // Từ mép bãi tới mép ngoài của vỉa quanh đường.
        public float Reach => roadGap + roadWidth + curbWidth;

        public RoadRoute Route(int cols, int rows)
            => new RoadRoute(cols * .5f, rows * .5f, roadGap + roadWidth * .5f, cornerRadius, exitRadius, exitLength);
    }
}
