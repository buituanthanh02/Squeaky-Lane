using System;
using UnityEngine;

namespace SqueakyLane.Game
{
    // 036: số cảm giác của màn rửa ở hầm cổng nước (nước, bọt, sao, vệt sáng, nảy). Thời lượng xe đi nằm ở FeelConfig.
    [Serializable]
    public sealed class WashShowSettings
    {
        [Tooltip("Bật nước, bọt, sao và vệt sáng ở hầm rửa.")] public bool enabled = true;
        [Tooltip("Material atlas hiệu ứng (Art/VFX/Wash/M_WashSprite). Trống thì không vẽ hiệu ứng.")] public Material spriteMaterial;
        [Tooltip("Material cộng sáng cho vòng sáng và ánh lấp lánh (M_WashGlow).")] public Material glowMaterial;
        [Tooltip("Material vệt sáng quét qua sơn xe (M_CarShine). Trống thì không quét.")] public Material shineMaterial;
        [Range(128, 1024), Tooltip("Số hình hiệu ứng tối đa cùng lúc; hết chỗ thì bỏ hình mới.")] public int capacity = 900;
        [Range(0, 2), Tooltip("Độ dày nước phun (1 = như mẫu đã chọn).")] public float waterDensity = 1;
        [Range(0, 160), Tooltip("Số cụm bọt tối đa trên một xe.")] public int foamCount = 80;
        [Tooltip("Cỡ cụm bọt nhỏ nhất và lớn nhất, ô.")] public Vector2 foamSize = new Vector2(.19f, .34f);
        [Range(0, .3f), Tooltip("Chừa quanh mắt xe để mắt ló ra khỏi bọt, ô.")] public float eyeClearance = .1f;
        [Range(0, 40), Tooltip("Bong bóng bay lên mỗi giây khi đang rửa.")] public float bubblesPerSecond = 12;
        [Range(0, 32), Tooltip("Số sao nổ khi xe sạch.")] public int starCount = 12;
        [Range(0, 32), Tooltip("Số ánh lấp lánh trên thân khi xe sạch.")] public int glintCount = 11;
        [Range(0, 6), Tooltip("Đường kính cuối của vòng sáng, ô.")] public float ringSize = 3.7f;
        [Range(0, 1), Tooltip("Độ cao xe nảy khi sạch, ô.")] public float hopHeight = .34f;
        [Range(.05f, 1.5f), Tooltip("Thời gian nảy, giây.")] public float hopSeconds = .42f;
        [Range(.05f, 1.5f), Tooltip("Thời gian vệt sáng quét hết thân xe, giây.")] public float shineSeconds = .44f;

        public bool Ready => enabled && spriteMaterial != null && glowMaterial != null;

        public void Validate()
        {
            capacity = Mathf.Clamp(capacity, 128, 1024);
            waterDensity = Limit(waterDensity, 0, 2, 1);
            foamCount = Mathf.Clamp(foamCount, 0, 160);
            foamSize.x = Limit(foamSize.x, .05f, 1, .19f);
            foamSize.y = Limit(foamSize.y, foamSize.x, 1, Mathf.Max(foamSize.x, .34f));
            eyeClearance = Limit(eyeClearance, 0, .3f, .1f);
            bubblesPerSecond = Limit(bubblesPerSecond, 0, 40, 12);
            starCount = Mathf.Clamp(starCount, 0, 32);
            glintCount = Mathf.Clamp(glintCount, 0, 32);
            ringSize = Limit(ringSize, 0, 6, 3.7f);
            hopHeight = Limit(hopHeight, 0, 1, .34f);
            hopSeconds = Limit(hopSeconds, .05f, 1.5f, .42f);
            shineSeconds = Limit(shineSeconds, .05f, 1.5f, .44f);
        }

        private static float Limit(float value, float min, float max, float fallback) =>
            float.IsNaN(value) || float.IsInfinity(value) ? fallback : Mathf.Clamp(value, min, max);
    }
}
