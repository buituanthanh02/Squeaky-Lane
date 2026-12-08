using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 018: kỷ lục combo theo màn, chữ Combo lúc chơi và bảng kết quả (thường / kỷ lục mới).
    public sealed class Combo018Tests
    {
        private sealed class Memory : IProgressStorage
        {
            public readonly Dictionary<string, int> Values = new Dictionary<string, int>();
            public int GetInt(string key, int fallback) => Values.TryGetValue(key, out int value) ? value : fallback;
            public void SetInt(string key, int value) { Values[key] = value; }
            public void Save() { }
        }

        private readonly List<GameObject> objects = new List<GameObject>();
        private UiTheme theme;
        private FeelConfig feel;

        [SetUp]
        public void Setup()
        {
            theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
            feel = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
        }

        [TearDown]
        public void Cleanup()
        {
            foreach (var item in objects) { Object.DestroyImmediate(item); }
            objects.Clear();
        }

        [Test]
        public void RecordIsPerLevelAndOnlyBeatenByABiggerCombo()
        {
            var store = new ProgressStore(new Memory());
            Assert.That(store.RecordCombo(3, 1), Is.False, "1 xe chưa phải combo");
            Assert.That(store.BestCombo(3), Is.Zero);
            Assert.That(store.RecordCombo(3, 3), Is.True);
            Assert.That(store.RecordCombo(3, 3), Is.False, "bằng kỷ lục không tính là mới");
            Assert.That(store.RecordCombo(3, 2), Is.False);
            Assert.That(store.BestCombo(3), Is.EqualTo(3));
            Assert.That(store.BestCombo(5), Is.Zero, "màn khác có kỷ lục riêng");
            Assert.That(store.RecordCombo(3, 4), Is.True);
        }

        [Test]
        public void ArtAndSoundsAreAssigned()
        {
            Assert.That(theme.ComboWord, Is.Not.Null);
            for (int i = 0; i < 10; i++) { Assert.That(theme.ComboDigit(i), Is.Not.Null, "chữ số " + i); }
            var catalog = AssetDatabase.LoadAssetAtPath<SfxCatalog>("Assets/_Project/Config/SfxCatalog.asset");
            Assert.That(catalog.Find(SoundCue.RecordWhoosh), Is.Not.Null);
            Assert.That(catalog.Find(SoundCue.RecordSlam), Is.Not.Null);
            Assert.That(feel.RecordPulseSeconds, Is.GreaterThanOrEqualTo(.4f), "không chớp gắt");
        }

        [Test]
        public void PopupShowsFromTwoKeepsBestAndFadesAfterTheWindow()
        {
            var combo = Make<ComboFeedback>("combo");
            Set(combo, "theme", theme);
            Set(combo, "popupAnchor", (RectTransform)combo.transform);
            combo.Initialize(null, feel, null);
            combo.RegisterExit(1);
            Assert.That(combo.Showing, Is.Zero);
            combo.RegisterExit(2);
            combo.RegisterExit(12);
            combo.Advance(feel.ComboPopSeconds);
            Assert.That(combo.Showing, Is.EqualTo(12));
            combo.RegisterExit(1);
            Assert.That(combo.Best, Is.EqualTo(12), "chuỗi mới ngắn hơn không hạ combo cao nhất");
            combo.Advance(feel.ComboWindowSeconds + feel.ComboFadeSeconds + .01f);
            Assert.That(combo.Showing, Is.Zero);
            var store = new ProgressStore(new Memory());
            combo.FinishAttempt(store, 7, false);
            Assert.That(store.BestCombo(7), Is.Zero, "thua thì không ghi kỷ lục");
            combo.FinishAttempt(store, 7, true);
            Assert.That(store.BestCombo(7), Is.EqualTo(12));
            combo.BeginAttempt();
            Assert.That(combo.Best, Is.Zero);
        }

        [Test]
        public void ExitSoundClimbsWithTheNumberOfCarsOut_AndEndsOnTheLastCar()
        {
            Assert.That(new[] { 1, 2, 3, 4, 5, 6 }.Select(n => SfxPlayer.ExitStep(n, false, 5)), Is.EqualTo(new[] { 0, 1, 2, 3, 3, 3 }));
            Assert.That(SfxPlayer.ExitStep(1, true, 5), Is.EqualTo(4), "màn một xe: xe đó là xe cuối");
            Assert.That(SfxPlayer.ExitStep(3, false, 1), Is.Zero, "catalog chỉ có một clip vẫn phát được");

            var catalog = AssetDatabase.LoadAssetAtPath<SfxCatalog>("Assets/_Project/Config/SfxCatalog.asset");
            var entry = catalog.Find(SoundCue.Exit);
            Assert.That(entry.clips.Select(clip => clip.name), Is.EqualTo(new[] { "sfx_exit_1", "sfx_exit_2", "sfx_exit_3", "sfx_exit_4", "sfx_exit_last" }), "thiếu trong scene hoặc asset");
            Assert.That(new[] { entry.pitchMin, entry.pitchMax }, Is.EqualTo(new[] { 1f, 1f }), "giai điệu không xê dịch cao độ");

            var player = Player("sfx", catalog);
            player.PlayExit(1, false, 1);
            Assert.That(player.LiveClip(SoundCue.Exit), Is.SameAs(entry.clips[0]));
            Assert.That(player.LiveVoices(SoundCue.ComboUp) + player.LiveVoices(SoundCue.ComboBig), Is.Zero, "xe đầu chưa có lớp combo");
            // Bậc kế phát ngay dù chưa hết cooldown, bậc cũ tắt dần.
            player.PlayExit(2, false, 2);
            Assert.That(player.LiveClip(SoundCue.Exit), Is.SameAs(entry.clips[1]));
            Assert.That(player.LiveVoices(SoundCue.Exit), Is.EqualTo(1));
            Assert.That(player.LiveVoices(SoundCue.ComboUp), Is.EqualTo(1));

            var last = Player("sfx2", catalog);
            last.PlayExit(5, true, feel.ComboBigFrom);
            Assert.That(last.LiveClip(SoundCue.Exit), Is.SameAs(entry.clips[4]));
            Assert.That(last.LiveVoices(SoundCue.ComboUp) + last.LiveVoices(SoundCue.ComboBig), Is.Zero, "xe cuối không chồng lớp");
        }

        [Test]
        public void ComboLayerGrowsWithTheChain()
        {
            for (int combo = 2; combo <= 8; combo++)
            {
                Assert.That(feel.ComboLayerGain(combo), Is.GreaterThanOrEqualTo(feel.ComboLayerGain(combo - 1)));
            }

            var catalog = AssetDatabase.LoadAssetAtPath<SfxCatalog>("Assets/_Project/Config/SfxCatalog.asset");
            var small = Player("sfx", catalog);
            small.PlayExit(2, false, 2);
            var big = Player("sfx2", catalog);
            big.PlayExit(4, false, feel.ComboBigFrom + 3);
            Assert.That(big.LiveVoices(SoundCue.ComboBig), Is.EqualTo(1));
            Assert.That(big.LiveVolume(SoundCue.ComboBig), Is.GreaterThan(small.LiveVolume(SoundCue.ComboUp)));
        }

        [Test]
        public void MusicDucksForTheLastCarThenComesBack()
        {
            var music = Make<MusicPlayer>("music");
            var clip = AudioClip.Create("loop", 4410, 1, 44100, false);
            try
            {
                Set(music, "menuTrack", clip);
                music.Configure(feel, new ProgressStore(new Memory()));
                Assert.That(music.Volume, Is.EqualTo(feel.MusicVolume).Within(.001f));
                music.Duck();
                music.Advance(.3f);
                Assert.That(music.Volume, Is.EqualTo(feel.MusicVolume * feel.MusicDuckLevel).Within(.001f));
                music.Advance(feel.MusicDuckSeconds);
                music.Advance(feel.MusicDuckRelease);
                Assert.That(music.Volume, Is.EqualTo(feel.MusicVolume).Within(.001f));
            }
            finally
            {
                Object.DestroyImmediate(clip);
            }
        }

        [Test]
        public void MusicSwapsBetweenMenuAndLevel_AndSpeedsUpOnlyWhileRushing()
        {
            var music = Make<MusicPlayer>("music");
            var menu = AudioClip.Create("menu", 4410, 1, 44100, false);
            var game = AudioClip.Create("game", 4410, 1, 44100, false);
            try
            {
                Set(music, "menuTrack", menu);
                Set(music, "gameTrack", game);
                music.Configure(feel, new ProgressStore(new Memory()));
                Assert.That(music.Clip, Is.SameAs(menu));
                music.InMenu(false);
                Assert.That(music.Clip, Is.SameAs(game));
                music.Rush(true);
                music.Advance(2);
                Assert.That(music.Pitch, Is.EqualTo(feel.MusicRushPitch).Within(.001f));
                music.Rush(false);
                music.Advance(2);
                Assert.That(music.Pitch, Is.EqualTo(1).Within(.001f));
                music.InMenu(true);
                Assert.That(music.Clip, Is.SameAs(menu));
            }
            finally
            {
                Object.DestroyImmediate(menu);
                Object.DestroyImmediate(game);
            }
        }

        private SfxPlayer Player(string name, SfxCatalog catalog)
        {
            var player = Make<SfxPlayer>(name);
            Set(player, "catalog", catalog);
            player.Configure(feel, new ProgressStore(new Memory()));
            return player;
        }

        private T Make<T>(string name) where T : Component
        {
            var item = new GameObject(name, typeof(RectTransform));
            objects.Add(item);
            var existing = item.GetComponent<T>();
            return existing != null ? existing : item.AddComponent<T>();
        }

        private static void Set(object target, string field, object value)
        {
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }
    }
}
