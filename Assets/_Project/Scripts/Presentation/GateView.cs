using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 030: cổng cọc chổi. Xe đi qua thì hai cọc ngả ra rồi bật lại, chổi quay. Chỉ là hình: không biết luật;
    // thời gian do ActionAnimator bơm nên tạm dừng thì cổng cũng đứng.
    public sealed class GateView : MonoBehaviour
    {
        private const float RiseSeconds = .08f, SpringDecay = 5.5f, SpringSpeed = 17, SettleSeconds = .75f, SpinTail = .35f;

        [SerializeField] private Transform leftPost = null, rightPost = null, leftBrush = null, rightBrush = null;

        private FeelConfig feel;
        private float age = -1, hold, spin;

        public bool IsActive => age >= 0;
        // Góc cọc đang ngả (độ); dương là ngả ra ngoài.
        public float Tilt { get; private set; }
        public bool IsConfigured => leftPost != null && rightPost != null && leftBrush != null && rightBrush != null;

        public Vector3 PostTop(bool right)
        {
            var post = right ? rightPost : leftPost;
            return post != null ? post.position + transform.up * .5f : transform.position;
        }

        public void Configure(Transform left, Transform right, Transform leftSpin, Transform rightSpin)
        {
            leftPost = left;
            rightPost = right;
            leftBrush = leftSpin;
            rightBrush = rightSpin;
        }

        public void Pass(float seconds, FeelConfig config)
        {
            if (config == null || !config.GatePassEnabled || !IsConfigured) { return; }
            feel = config;
            hold = Mathf.Max(.05f, seconds);
            age = 0;
            Apply();
        }

        public void Advance(float seconds)
        {
            if (age < 0 || !(seconds > 0)) { return; }
            age += seconds;
            if (age < hold + SpinTail) { spin = Mathf.Repeat(spin + feel.GateSpinDegrees * seconds, 360); }
            if (age >= hold + SettleSeconds)
            {
                Cancel();
                return;
            }

            Apply();
        }

        // Hết nhịp, Hoàn tác hoặc Chơi lại: cọc đứng thẳng, chổi về chỗ cũ.
        public void Cancel()
        {
            age = -1;
            spin = 0;
            Lean(0);
        }

        private void Apply()
        {
            float since = age - hold;
            float lean = since < 0 ? Mathf.SmoothStep(0, 1, age / RiseSeconds)
                : Mathf.Exp(-since * SpringDecay) * Mathf.Cos(since * SpringSpeed);
            Lean(feel.GatePostTilt * lean);
        }

        private void Lean(float degrees)
        {
            Tilt = degrees;
            if (leftPost != null) { leftPost.localRotation = Quaternion.Euler(0, 0, degrees); }
            if (rightPost != null) { rightPost.localRotation = Quaternion.Euler(0, 0, -degrees); }
            if (leftBrush != null) { leftBrush.localRotation = Quaternion.Euler(0, -spin, 0); }
            if (rightBrush != null) { rightBrush.localRotation = Quaternion.Euler(0, spin, 0); }
        }
    }
}
