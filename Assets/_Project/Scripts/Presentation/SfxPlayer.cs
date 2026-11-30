using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;
namespace SqueakyLane.Presentation
{
    // Phát tiếng hiệu ứng bằng một pool AudioSource. Mỗi loại tiếng chỉ giữ một bản đang kêu:
    // phát lại (hoặc hết kênh) thì bản cũ tắt dần trong SfxFadeSeconds, không chồng lên nhau và không cắt cụt.
    public sealed class SfxPlayer : MonoBehaviour
    {
        [SerializeField] private SfxCatalog catalog;
        private FeelConfig feel;
        private ProgressStore progress;
        private AudioSource[] voices;
        private SoundCue[] voiceCue;
        private float[] remaining, fadeRate, nextCue;
        public void Configure(FeelConfig settings, ProgressStore store)
        {
            feel = settings; progress = store;
            if (voices != null) return;
            // Nạp các tiếng cần khớp chuyển động khi dựng GameRoot, trước lượt chạm đầu.
            Preload(SoundCue.Move);
            Preload(SoundCue.Exit);
            Preload(SoundCue.StopCar);
            Preload(SoundCue.StopWall);
            Preload(SoundCue.Won);
            int count = settings.SfxVoices;
            voices = new AudioSource[count]; voiceCue = new SoundCue[count]; remaining = new float[count]; fadeRate = new float[count];
            nextCue = new float[System.Enum.GetValues(typeof(SoundCue)).Length];
            for (int i = 0; i < voices.Length; i++)
            { var go = new GameObject("SFX voice " + i); go.transform.SetParent(transform, false); var voice = go.AddComponent<AudioSource>(); voice.playOnAwake = false; voice.spatialBlend = 0; voices[i] = voice; }
        }
        private void Preload(SoundCue cue)
        {
            if (!Application.isPlaying || catalog == null) { return; }
            var entry = catalog.Find(cue);
            if (entry == null || entry.clips == null) { return; }
            foreach (var clip in entry.clips)
            {
                if (clip != null && clip.loadState == AudioDataLoadState.Unloaded)
                {
                    clip.LoadAudioData();
                }
            }
        }
        // pitchScale > 1 nâng cao độ (lớp combo); nhân với khoảng ngẫu nhiên của catalog.
        // step >= 0: phát đúng clip thứ đó trong danh sách (tiếng leo thang) và không bỏ vì cooldown.
        public void Play(SoundCue cue, float pitchScale = 1f, float volumeScale = 1f, int step = -1)
        {
            if (voices == null || catalog == null || !progress.SoundEnabled || feel.SfxVolume <= 0) return;
            var entry = catalog.Find(cue); int index = (int)cue;
            // Dòng không có clip (vd tiếng bước đã bỏ) nghĩa là cố ý im lặng.
            if (entry == null || entry.clips == null || entry.clips.Length == 0 || (step < 0 && Time.unscaledTime < nextCue[index])) return;
            var clip = entry.clips[step < 0 ? Random.Range(0, entry.clips.Length) : Mathf.Min(step, entry.clips.Length - 1)]; if (clip == null) return;
            nextCue[index] = Time.unscaledTime + entry.cooldown;
            for (int i = 0; i < voices.Length; i++) { if (remaining[i] > 0 && fadeRate[i] <= 0 && voiceCue[i] == cue) { Fade(i); } }
            int slot = FreeSlot();
            var voice = voices[slot]; voice.Stop(); voice.clip = clip; voice.volume = Mathf.Clamp01(entry.volume * feel.SfxVolume * volumeScale);
            voice.pitch = Mathf.Clamp(Random.Range(entry.pitchMin, entry.pitchMax) * pitchScale, .5f, 3f); voice.Play();
            voiceCue[slot] = cue; fadeRate[slot] = 0; remaining[slot] = clip.length / voice.pitch;
        }
        // 033: tiếng ra cổng leo theo số xe đã ra trong màn; clip cuối danh sách dành cho xe cuối cùng.
        // Ra dồn dập (combo) thì chồng thêm lớp bong bóng; xe cuối đã đủ dày nên không chồng.
        public void PlayExit(int number, bool last, int combo)
        {
            if (feel == null || catalog == null) return;
            var entry = catalog.Find(SoundCue.Exit);
            if (entry == null || entry.clips == null || entry.clips.Length == 0) return;
            Play(SoundCue.Exit, 1, 1, ExitStep(number, last, entry.clips.Length));
            if (last || combo < ProgressStore.MinCombo) return;
            Play(combo >= feel.ComboBigFrom ? SoundCue.ComboBig : SoundCue.ComboUp, feel.ComboLayerPitch(combo), feel.ComboLayerGain(combo));
        }
        // Vị trí clip: xe thứ `number` (từ 1) đi lên từng bậc rồi dừng ở bậc áp chót; xe cuối lấy clip cuối.
        public static int ExitStep(int number, bool last, int clips) => last ? clips - 1 : Mathf.Clamp(number - 1, 0, Mathf.Max(0, clips - 2));
        public AudioClip LiveClip(SoundCue cue)
        {
            if (voices != null) for (int i = 0; i < voices.Length; i++) if (remaining[i] > 0 && fadeRate[i] <= 0 && voiceCue[i] == cue) return voices[i].clip;
            return null;
        }
        public float LiveVolume(SoundCue cue)
        {
            if (voices != null) for (int i = 0; i < voices.Length; i++) if (remaining[i] > 0 && fadeRate[i] <= 0 && voiceCue[i] == cue) return voices[i].volume;
            return 0;
        }
        // Giọng rảnh; nếu hết thì giọng đang tắt dần nhỏ nhất; cuối cùng là giọng sắp kêu xong.
        private int FreeSlot()
        {
            int best = 0; float score = float.MaxValue;
            for (int i = 0; i < voices.Length; i++)
            {
                if (remaining[i] <= 0) { return i; }
                float value = fadeRate[i] > 0 ? voices[i].volume : 10 + remaining[i];
                if (value < score) { score = value; best = i; }
            }
            return best;
        }
        private void Fade(int i)
        {
            if (feel.SfxFadeSeconds <= 0) { Release(i); return; }
            fadeRate[i] = Mathf.Max(.001f, voices[i].volume) / feel.SfxFadeSeconds;
        }
        private void Release(int i)
        {
            voices[i].Stop(); voices[i].clip = null; remaining[i] = 0; fadeRate[i] = 0;
        }
        private void Update() { Advance(Time.unscaledDeltaTime); }
        // Tách khỏi Update để test được; không cấp phát.
        public void Advance(float seconds)
        {
            if (voices == null || seconds <= 0) return;
            for (int i = 0; i < voices.Length; i++)
            {
                if (remaining[i] <= 0) continue;
                remaining[i] -= seconds;
                if (fadeRate[i] > 0) { voices[i].volume = Mathf.MoveTowards(voices[i].volume, 0, fadeRate[i] * seconds); }
                if (remaining[i] <= 0 || (fadeRate[i] > 0 && voices[i].volume <= 0)) { Release(i); }
            }
        }
        // Số bản đang kêu (không tính bản đang tắt dần) của một loại tiếng, và số bản đang tắt dần.
        public int LiveVoices(SoundCue cue)
        {
            int count = 0;
            if (voices != null) for (int i = 0; i < voices.Length; i++) if (remaining[i] > 0 && fadeRate[i] <= 0 && voiceCue[i] == cue) count++;
            return count;
        }
        public int FadingVoices
        {
            get { int count = 0; if (voices != null) for (int i = 0; i < voices.Length; i++) if (remaining[i] > 0 && fadeRate[i] > 0) count++; return count; }
        }
        public void StopAll() { if (voices != null) for (int i = 0; i < voices.Length; i++) Release(i); }
        public void PlayEvent(MoveEventKind kind, StopReason? reason)
        {
            switch (kind)
            {
                case MoveEventKind.Step: Play(SoundCue.Step); break;
                case MoveEventKind.Stop: Play(reason == StopReason.Car ? SoundCue.StopCar : SoundCue.StopWall); break;
                case MoveEventKind.Exit: Play(SoundCue.Exit, step: 0); break; case MoveEventKind.Water: Play(SoundCue.Water); break;
                case MoveEventKind.Mud: Play(SoundCue.Mud); break; case MoveEventKind.Spray: Play(SoundCue.Spray); break;
                case MoveEventKind.Paint: Play(SoundCue.Paint); break; case MoveEventKind.Splash: Play(SoundCue.Splash); break;
                case MoveEventKind.Push: Play(SoundCue.Push); break; case MoveEventKind.Tele: Play(SoundCue.Tele); break;
                case MoveEventKind.Rotate: Play(SoundCue.Rotate); break; case MoveEventKind.Pyl: Play(SoundCue.Pylon); break;
            }
        }
        private void OnDisable() { StopAll(); }
    }
}
