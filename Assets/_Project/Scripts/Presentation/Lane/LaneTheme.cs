using System;
using UnityEngine;

namespace SqueakyLane.Presentation
{
    public enum PropGroup { House, Feature, Tree, Small }

    // 029: khu phố "một lối ra": số đo đường, bảng màu phẳng và atlas hình vật trang trí. Chỉ là hình.
    // Tạo/cập nhật bằng menu `029 Art/Build Lane Town` (đọc Art/Town/town_atlas.json).
    public sealed class LaneTheme : ScriptableObject
    {
        [Serializable]
        public struct Prop
        {
            public string name;
            public PropGroup group;
            [Tooltip("Ô hình trong atlas (0–1).")] public Rect uv;
            [Tooltip("Bề ngang trong game, ô.")] public float width;
            [Tooltip("Cao chia ngang của hình.")] public float aspect;
        }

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

        [Header("Vật trang trí")]
        [SerializeField, Tooltip("Góc camera nhìn xuống; tấm hình dựng quay đúng về camera.")] private float viewTilt = 58;
        [SerializeField, Range(0, 1), Tooltip("Độ đậm bóng tiếp xúc dưới vật.")] private float shadowAlpha = .32f;
        [SerializeField] private Color shadow = new Color32(84, 64, 104, 255);
        [SerializeField] private Rect shadowUv = new Rect(0, 0, 0, 0);
        [SerializeField] private Material groundMaterial = null;
        [SerializeField] private Material propMaterial = null;
        [SerializeField] private Prop[] props = new Prop[0];

        [Header("Bản thử phố 3D (menu 029 Art/Build Lane 3D)")]
        [SerializeField] private Material solidMaterial = null;
        [SerializeField] private Material solidShadowMaterial = null;

        public float RoadGap => roadGap;
        public float RoadWidth => roadWidth;
        public float CurbWidth => curbWidth;
        public float CurbFace => curbFace;
        public float CornerRadius => cornerRadius;
        public float ExitRadius => exitRadius;
        public float ExitLength => exitLength;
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
        public float ShadowAlpha => shadowAlpha;
        public Color Shadow => shadow;
        public Rect ShadowUv => shadowUv;
        public Material GroundMaterial => groundMaterial;
        public Material PropMaterial => propMaterial;
        public Prop[] Props => props;
        public bool Ready => groundMaterial != null && propMaterial != null && props != null && props.Length > 0;
        public Material SolidMaterial => solidMaterial;
        public Material SolidShadowMaterial => solidShadowMaterial;
        public bool Ready3D => Ready && solidMaterial != null && solidShadowMaterial != null;
        // Từ mép bãi tới mép ngoài của vỉa quanh đường.
        public float Reach => roadGap + roadWidth + curbWidth;

        public RoadRoute Route(int cols, int rows)
            => new RoadRoute(cols * .5f, rows * .5f, roadGap + roadWidth * .5f, cornerRadius, exitRadius, exitLength);
    }
}
