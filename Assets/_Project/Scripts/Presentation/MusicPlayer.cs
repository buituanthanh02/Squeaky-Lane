using UnityEngine;
using UnityEngine.Serialization;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 032: nhạc nền lặp suốt game, một AudioSource riêng để công tắc Nhạc không đụng tới tiếng hiệu ứng.
    public sealed class MusicPlayer : MonoBehaviour
    {
        private const float DuckAttackSeconds = .15f;
        private const float RushRampPerSecond = .25f;
        [SerializeField, FormerlySerializedAs("loop"), Tooltip("Nhạc ở menu; trống thì menu im.")] private AudioClip menuTrack = null;
        [SerializeField, Tooltip("042: nhạc trong màn; trống thì dùng nhạc menu.")] private AudioClip gameTrack = null;
        private FeelConfig feel;
        private ProgressStore progress;
        private AudioSource source;
        private float duckLeft, level = 1;
        private bool inMenu = true, rush;

        public bool IsPlaying => source != null && source.isPlaying;
        public float Volume => source != null ? source.volume : 0;
        public float Pitch => source != null ? source.pitch : 1;
        public AudioClip Clip => source != null ? source.clip : null;
        private AudioClip Track => !inMenu && gameTrack != null ? gameTrack : menuTrack;

        public void Configure(FeelConfig settings, ProgressStore store)
        {
            feel = settings;
            progress = store;
            Refresh();
        }

        // Gọi lại sau khi người chơi gạt công tắc. Tắt thì tạm dừng, bật lại hát tiếp từ chỗ cũ.
        public void Refresh()
        {
            if (Track == null || progress == null)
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
                source.clip = Track;
            }

            source.volume = feel.MusicVolume * level;
            if (!source.isPlaying) { source.Play(); }
        }

        // 042: đổi bài khi qua lại giữa menu và màn chơi; đang tắt nhạc thì chỉ đổi bài, không tự phát.
        public void InMenu(bool value)
        {
            if (inMenu == value) { return; }
            inMenu = value;
            if (source == null || source.clip == Track) { return; }
            bool playing = source.isPlaying;
            source.clip = Track;
            if (playing) { source.Play(); }
        }

        // 042: sắp hết giờ thì nhạc nhanh lên dần, hết thì chậm lại như cũ.
        public void Rush(bool value) { rush = value; }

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
            source.pitch = Mathf.MoveTowards(source.pitch, rush ? feel.MusicRushPitch : 1, seconds * RushRampPerSecond);
        }
    }
}
