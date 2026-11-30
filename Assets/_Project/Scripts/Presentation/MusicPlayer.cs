using UnityEngine;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 032: nhạc nền lặp suốt game, một AudioSource riêng để công tắc Nhạc không đụng tới tiếng hiệu ứng.
    public sealed class MusicPlayer : MonoBehaviour
    {
        private const float DuckAttackSeconds = .15f;
        [SerializeField, Tooltip("Đoạn nhạc lặp (tools/make-music.py); trống thì game không có nhạc.")] private AudioClip loop = null;
        private FeelConfig feel;
        private ProgressStore progress;
        private AudioSource source;
        private float duckLeft, level = 1;

        public bool IsPlaying => source != null && source.isPlaying;
        public float Volume => source != null ? source.volume : 0;

        public void Configure(FeelConfig settings, ProgressStore store)
        {
            feel = settings;
            progress = store;
            Refresh();
        }

        // Gọi lại sau khi người chơi gạt công tắc. Tắt thì tạm dừng, bật lại hát tiếp từ chỗ cũ.
        public void Refresh()
        {
            if (loop == null || progress == null)
            {
                return;
            }

            if (!progress.MusicEnabled || feel.MusicVolume <= 0)
            {
                if (source != null) { source.Pause(); }
                return;
            }

            if (source == null)
            {
                var host = new GameObject("Music");
                host.transform.SetParent(transform, false);
                source = host.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.spatialBlend = 0;
                source.priority = 0;
                source.clip = loop;
            }

            source.volume = feel.MusicVolume * level;
            if (!source.isPlaying) { source.Play(); }
        }

        // 033: hạ nhạc một lúc để tiếng xe cuối nổi lên.
        public void Duck()
        {
            if (feel != null) { duckLeft = feel.MusicDuckSeconds; }
        }

        private void Update() { Advance(Time.unscaledDeltaTime); }

        // Tách khỏi Update để test được; không cấp phát.
        public void Advance(float seconds)
        {
            if (source == null || feel == null || seconds <= 0)
            {
                return;
            }

            duckLeft = Mathf.Max(0, duckLeft - seconds);
            bool ducked = duckLeft > 0;
            float fade = ducked ? DuckAttackSeconds : feel.MusicDuckRelease;
            level = Mathf.MoveTowards(level, ducked ? feel.MusicDuckLevel : 1, seconds / fade);
            source.volume = feel.MusicVolume * level;
        }
    }
}
