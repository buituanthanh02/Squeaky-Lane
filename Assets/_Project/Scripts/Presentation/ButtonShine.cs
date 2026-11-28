using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;
using SqueakyLane.Game;
using static SqueakyLane.Presentation.UnityObjects;

namespace SqueakyLane.Presentation
{
    // 029: thỉnh thoảng một vệt sáng nghiêng kéo ngang nút. Lớp phủ dùng chính hình của nút nên đổi hình theo
    // độ khó thì vệt cắt theo hình mới. Nhịp và độ đậm nằm trong FeelConfig.
    public sealed class ButtonShine : MonoBehaviour
    {
        private static readonly int CenterId = Shader.PropertyToID("_Center"), WidthId = Shader.PropertyToID("_Width"),
            SlantId = Shader.PropertyToID("_Slant"), StrengthId = Shader.PropertyToID("_Strength"), RectId = Shader.PropertyToID("_UVRect");

        [SerializeField, Tooltip("Hình của nút.")] private Image source = null;
        [SerializeField, Tooltip("Lớp phủ vệt sáng (material UI Shine), con của nút.")] private Image overlay = null;
        [SerializeField] private FeelConfig feel = null;

        private Material material;
        private float age;

        public bool Sweeping => overlay != null && overlay.enabled;
        // Vị trí vệt theo bề ngang nút (0 = mép trái, 1 = mép phải).
        public float Center { get; private set; }

        private void OnEnable()
        {
            age = 0;
            Advance(0);
        }

        private void OnDestroy()
        {
            Release(material);
        }

        private void Update()
        {
            Advance(Time.unscaledDeltaTime);
        }

        public void Advance(float seconds)
        {
            if (source == null || overlay == null || overlay.material == null || feel == null)
            {
                return;
            }

            // Bản sao material riêng: không ghi số lúc chạy vào asset dùng chung.
            if (material == null)
            {
                material = new Material(overlay.material) { hideFlags = HideFlags.DontSave };
                overlay.material = material;
            }

            if (overlay.sprite != source.sprite)
            {
                overlay.sprite = source.sprite;
            }

            age = Mathf.Repeat(age + seconds, Mathf.Max(.1f, feel.ShinePeriodSeconds));
            float t = age / Mathf.Max(.01f, feel.ShineSweepSeconds);
            overlay.enabled = t < 1 && overlay.sprite != null;
            if (!overlay.enabled)
            {
                return;
            }

            var area = overlay.rectTransform.rect;
            // Độ nghiêng quy về bề ngang: đi hết chiều cao nút thì vệt lệch ngang bấy nhiêu phần bề ngang.
            float slant = Mathf.Tan(feel.ShineTilt * Mathf.Deg2Rad) * area.height / Mathf.Max(1, area.width);
            float margin = (feel.ShineWidth + Mathf.Abs(slant)) * .5f;
            Center = Mathf.Lerp(-margin, 1 + margin, t);
            material.SetFloat(CenterId, Center);
            material.SetFloat(WidthId, feel.ShineWidth);
            material.SetFloat(SlantId, slant);
            material.SetFloat(StrengthId, feel.ShineAlpha);
            material.SetVector(RectId, DataUtility.GetOuterUV(overlay.sprite));
        }
    }
}
