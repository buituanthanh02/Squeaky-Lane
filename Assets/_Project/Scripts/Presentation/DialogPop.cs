using UnityEngine;

namespace SqueakyLane.Presentation
{
    // 030: bảng vừa mở thì phóng từ nhỏ, vượt nhẹ rồi về đúng cỡ. Đồng hồ không scale vì bảng mở lúc game đứng.
    public sealed class DialogPop : MonoBehaviour
    {
        private const float Peak = .62f;
        private Vector3 rest;
        private float age, seconds, from, over;
        private bool playing;
        public bool Playing => playing;

        public void Play(float duration, float startScale, float overScale)
        {
            if (!playing) { rest = transform.localScale; }
            seconds = duration;
            from = startScale;
            over = overScale;
            age = 0;
            playing = duration > 0;
            Pose();
        }

        // Tỉ lệ theo tiến độ 0..1: lên đỉnh ở 62% thời gian rồi lắng về 1.
        public static float Scale(float t, float startScale, float overScale)
        {
            t = Mathf.Clamp01(t);
            if (t < Peak)
            {
                float u = t / Peak;
                return Mathf.Lerp(startScale, overScale, Ease.OutQuad(u));
            }

            return Mathf.Lerp(overScale, 1, Mathf.SmoothStep(0, 1, (t - Peak) / (1 - Peak)));
        }

        // 038: dừng giữa chừng và trả thẻ về cỡ thật (trước khi chạy hiệu ứng đóng).
        public void Stop() { Finish(); }

        public void Advance(float delta)
        {
            if (!playing) { return; }
            age += delta;
            if (age >= seconds)
            {
                Finish();
                return;
            }

            Pose();
        }

        private void Update() { Advance(Time.unscaledDeltaTime); }

        private void OnDisable() { Finish(); }

        private void Pose()
        {
            if (playing) { transform.localScale = rest * Scale(age / seconds, from, over); }
        }

        private void Finish()
        {
            if (!playing) { return; }
            playing = false;
            transform.localScale = rest;
        }
    }
}
