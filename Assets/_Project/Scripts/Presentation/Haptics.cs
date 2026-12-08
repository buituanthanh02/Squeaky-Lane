using UnityEngine;
using SqueakyLane.Game;
namespace SqueakyLane.Presentation
{
    // Xếp theo độ mạnh tăng dần: nhịp mạnh hơn được chen vào khoảng giãn của nhịp yếu hơn.
    public enum HapticKind { Tap, Bump, Crash, Blocked, Result }

    // Giãn hai nhịp rung; tách riêng để test được không cần điện thoại.
    public struct HapticThrottle
    {
        private float next;
        private HapticKind last;

        public bool Allow(HapticKind kind, float now, float gap)
        {
            if (now < next && kind <= last) { return false; }
            next = now + gap;
            last = kind;
            return true;
        }
    }

    public sealed class Haptics : MonoBehaviour
    {
        private FeelConfig feel;
        private ProgressStore progress;
        private HapticThrottle throttle;
        public void Configure(FeelConfig settings, ProgressStore store) { feel = settings; progress = store; }

        public void Pulse(HapticKind kind)
        {
            if (feel == null || progress == null || !progress.HapticsEnabled) return;
            if (!throttle.Allow(kind, Time.unscaledTime, feel.HapticGapSeconds)) return;
            Vibrate(kind);
        }

        // 042: xu về ô cách nhau ~55 ms, ngắn hơn khoảng giãn chung; mỗi đồng vẫn phải có một nhịp nhẹ.
        public void Tick()
        {
            if (feel == null || progress == null || !progress.HapticsEnabled) return;
            Vibrate(HapticKind.Tap);
        }

        // Nhịp (ms) và biên độ của từng mức, dạng chuỗi "nghỉ, rung, nghỉ, rung…".
        public static void Pattern(FeelConfig feel, HapticKind kind, out long[] timings, out int[] amplitudes)
        {
            if (kind == HapticKind.Blocked)
            {
                timings = new long[] { 0, feel.HapticCrashMs, feel.HapticBlockedPauseMs, feel.HapticCrashMs };
                amplitudes = new[] { 0, feel.HapticCrashAmplitude, 0, feel.HapticCrashAmplitude };
                return;
            }

            int ms = kind == HapticKind.Tap ? feel.HapticTapMs : kind == HapticKind.Bump ? feel.HapticBumpMs
                : kind == HapticKind.Crash ? feel.HapticCrashMs : feel.ResultVibrationMs;
            int amplitude = kind == HapticKind.Tap ? feel.HapticTapAmplitude : kind == HapticKind.Bump ? feel.HapticBumpAmplitude
                : feel.HapticCrashAmplitude;
            timings = new long[] { 0, ms };
            amplitudes = new[] { 0, amplitude };
        }

        private void Vibrate(HapticKind kind)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Pattern(feel, kind, out long[] timings, out int[] amplitudes);
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                if (vibrator == null || !vibrator.Call<bool>("hasVibrator")) return;
                using var version = new AndroidJavaClass("android.os.Build$VERSION");
                if (version.GetStatic<int>("SDK_INT") >= 26)
                {
                    using var effects = new AndroidJavaClass("android.os.VibrationEffect");
                    using var effect = effects.CallStatic<AndroidJavaObject>("createWaveform", timings, amplitudes, -1);
                    vibrator.Call("vibrate", effect);
                }
                else vibrator.Call("vibrate", timings, -1);
            }
            catch (AndroidJavaException)
            {
                // Dự phòng cũng giúp Unity nhận biết tính năng rung và thêm quyền VIBRATE vào manifest sinh khi build.
                Handheld.Vibrate();
            }
#endif
        }
    }
}
