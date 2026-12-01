using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 036: đường cong chuyển động dùng chung cho UI và hiệu ứng. Đầu vào luôn được kẹp về 0..1.
    public static class Ease
    {
        // Đi nhanh lúc đầu rồi chậm dần khi tới đích.
        public static float OutQuad(float t)
        {
            float left = 1 - Mathf.Clamp01(t);
            return 1 - left * left;
        }

        // Như OutQuad nhưng hãm mạnh hơn ở cuối.
        public static float OutCubic(float t)
        {
            float left = 1 - Mathf.Clamp01(t);
            return 1 - left * left * left;
        }

        // Vọt quá đích một chút rồi lắng về 1. overshoot càng lớn càng vọt xa; 1.70158 là mức quen dùng.
        public static float OutBack(float t, float overshoot = 1.70158f)
        {
            float u = Mathf.Clamp01(t) - 1;
            return 1 + (overshoot + 1) * u * u * u + overshoot * u * u;
        }
    }
}
