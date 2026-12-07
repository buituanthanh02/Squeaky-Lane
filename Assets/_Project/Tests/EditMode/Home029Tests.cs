using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;
using Object = UnityEngine.Object;

namespace SqueakyLane.Tests.EditMode
{
    // 029: băng tan khi lượt kết thúc, vệt lóa trên nút màn và chọn màn đưa lên trang chủ.
    public sealed class Home029Tests
    {
        [Test]
        public void Timer_ThawMeltsTheIce_WithoutTouchingTheClock()
        {
            var timer = new LevelTimer(60, 3, .5f, .2f);
            timer.Tick(.2f);
            Assert.That(timer.Freeze(10), Is.True);
            timer.Paused = true;
            timer.Tick(.2f);
            Assert.That(timer.FreezeRemaining, Is.EqualTo(10), "tạm dừng thì băng đứng, lượt còn chơi thì băng còn");
            float before = timer.Remaining;
            timer.Thaw();
            Assert.That(timer.IsFrozen, Is.False);
            Assert.That(timer.Remaining, Is.EqualTo(before));
        }

        [Test]
        public void Shine_SweepsOncePerPeriod_InsideTheButtonShape()
        {
            InCopy((nav, copy) =>
            {
                var shine = copy.GetComponentInChildren<ButtonShine>(true);
                Assert.That(shine, Is.Not.Null, "thiếu trong scene hoặc asset");
                var button = shine.transform.parent.GetComponent<Image>();
                Assert.That(shine.transform.parent.name, Is.EqualTo("PlayButton"));
                Assert.That(shine.transform.GetSiblingIndex(), Is.Zero, "chữ và huy hiệu vẽ trên vệt");
                var overlay = shine.GetComponent<Image>();
                Assert.That(overlay.material.shader.name, Is.EqualTo("SqueakyLane/UI Shine"), "cắt theo alpha mềm của hình nút");
                Assert.That(overlay.raycastTarget, Is.False);

                var feel = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
                shine.Advance(.001f);
                Assert.That(shine.Sweeping, Is.True);
                Assert.That(shine.Center, Is.LessThan(0), "bắt đầu ngoài mép trái");
                float left = shine.Center;
                shine.Advance(feel.ShineSweepSeconds * .5f);
                Assert.That(shine.Center, Is.GreaterThan(left), "kéo từ trái sang phải");
                shine.Advance(feel.ShineSweepSeconds);
                Assert.That(shine.Sweeping, Is.False, "nghỉ giữa hai lần lóa");
                shine.Advance(feel.ShinePeriodSeconds - feel.ShineSweepSeconds * 1.5f + .01f);
                Assert.That(shine.Sweeping, Is.True);

                var sprites = new SerializedObject(nav.Difficulty).FindProperty("homeSprites");
                button.sprite = (Sprite)sprites.GetArrayElementAtIndex(2).objectReferenceValue;
                shine.Advance(.01f);
                Assert.That(overlay.sprite, Is.SameAs(button.sprite), "đổi độ khó thì hình cắt đổi theo");
            });
        }

        [Test]
        public void PickingALevel_PutsItOnTheHomeButton_AndPlaysItOnlyWhenPressed()
        {
            InCopy((nav, copy) =>
            {
                var order = Order();
                var difficulties = new LevelDifficulty[order.Length];
                difficulties[9] = LevelDifficulty.Hard;
                var progress = new ProgressStore(new Memory());
                nav.Initialize(order, progress, true, difficulties);
                var asked = new List<(NavigationAction action, int index)>();
                nav.Navigate += (action, index) => asked.Add((action, index));
                var view = new SerializedObject(nav.Difficulty);
                var button = (Image)view.FindProperty("homeButton").objectReferenceValue;
                var hard = view.FindProperty("homeSprites").GetArrayElementAtIndex(1).objectReferenceValue;
                Assert.That(nav.HomeLevelIndex, Is.Zero);

                Level(copy, order[9]).onClick.Invoke();
                Assert.That(asked, Is.Empty, "chọn màn chưa vào chơi");
                Assert.That(nav.HomeLevelIndex, Is.EqualTo(9));
                Assert.That(button.sprite, Is.SameAs(hard), "nút trang chủ mang hình của màn khó");
                Assert.That(nav.MainMenuOpen, Is.True);

                button.GetComponent<Button>().onClick.Invoke();
                Assert.That(asked, Is.EqualTo(new[] { (NavigationAction.SelectLevel, 9) }));

                // Về trang chủ giữa chừng vẫn giữ màn đã chọn.
                nav.RefreshLevels(progress, true);
                Assert.That(nav.HomeLevelIndex, Is.EqualTo(9));
                Assert.That(progress.CurrentLevel, Is.EqualTo(order[9]));

                // 034 (người làm báo 30/11): đã đi tới màn 14, quay lại chơi màn 1 rồi thắng thì đứng ở màn 2.
                for (int i = 0; i < 13; i++) { progress.RecordWin(order[i], 3); }
                Level(copy, order[0]).onClick.Invoke();
                Assert.That(nav.HomeLevelIndex, Is.Zero);
                progress.CurrentLevel = order[ProgressStore.NextIndex(0, order.Length)];
                nav.ShowScreen(ScreenState.Won);
                nav.RefreshLevels(progress, true);
                Assert.That(nav.HomeLevelIndex, Is.EqualTo(1));
            });
        }

        [Test]
        public void PickingALockedLevel_DoesNothing()
        {
            InCopy((nav, copy) =>
            {
                var order = Order();
                nav.Initialize(order, new ProgressStore(new Memory()), false);
                Assert.That(Level(copy, order[5]).interactable, Is.False);
                Level(copy, order[5]).onClick.Invoke();
                Assert.That(nav.HomeLevelIndex, Is.Zero);
                Assert.That(nav.Pager, Is.Not.Null);
            });
        }

        private static int[] Order()
        {
            var order = new int[25];
            for (int i = 0; i < order.Length; i++) { order[i] = 101 + i; }
            return order;
        }

        private static Button Level(GameObject copy, int id)
        {
            foreach (var button in copy.GetComponentsInChildren<Button>(true))
            {
                if (button.name == "LevelButton_" + id) { return button; }
            }

            Assert.Fail("không thấy nút màn " + id);
            return null;
        }

        // Chạy trên bản sao cả Canvas để không xê dịch scene thật.
        private static void InCopy(Action<NavigationView, GameObject> check)
        {
            const string path = "Assets/_Project/Scenes/Play.unity";
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
            bool opened = !scene.isLoaded;
            if (opened) { scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive); }
            GameObject copy = null;
            try
            {
                NavigationView nav = null;
                foreach (var item in scene.GetRootGameObjects()) { nav = nav != null ? nav : item.GetComponentInChildren<NavigationView>(true); }
                Assert.That(nav, Is.Not.Null);
                copy = Object.Instantiate(nav.transform.root.gameObject);
                check(copy.GetComponentInChildren<NavigationView>(true), copy);
            }
            finally
            {
                if (copy != null) { Object.DestroyImmediate(copy); }
                if (opened) { EditorSceneManager.CloseScene(scene, true); }
            }
        }

        private sealed class Memory : IProgressStorage
        {
            private readonly Dictionary<string, int> values = new Dictionary<string, int>();
            public int GetInt(string key, int fallback) => values.TryGetValue(key, out int value) ? value : fallback;
            public void SetInt(string key, int value) => values[key] = value;
            public void Save() { }
        }
    }
}
