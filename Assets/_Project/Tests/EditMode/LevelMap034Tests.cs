using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;
using Object = UnityEngine.Object;

namespace SqueakyLane.Tests.EditMode
{
    // 034: trang Chọn màn là con đường 25 màn, chỉ ghi số, cuối đường khuất vào mây và xe đứng ở màn đang đứng.
    public sealed class LevelMap034Tests
    {
        [Test]
        public void LevelsClimbTheRoad_ShowOnlyNumbers_AndFadeIntoClouds()
        {
            InCopy((nav, copy) =>
            {
                var order = Order();
                var difficulties = new LevelDifficulty[order.Length];
                difficulties[9] = LevelDifficulty.Hard;
                difficulties[14] = LevelDifficulty.Super;
                var progress = new ProgressStore(new Memory());
                nav.Initialize(order, progress, true, difficulties);

                var map = copy.GetComponentInChildren<LevelMap>(true);
                Assert.That(map, Is.Not.Null, "thiếu trong scene hoặc asset");
                var nodes = new LevelNode[order.Length];
                for (int i = 0; i < order.Length; i++)
                {
                    var button = Level(copy, order[i]);
                    nodes[i] = button.GetComponent<LevelNode>();
                    Assert.That(nodes[i], Is.Not.Null, "thiếu trong scene hoặc asset");
                    Assert.That(button.interactable, Is.True, "mở mọi màn");
                    Assert.That(nodes[i].Number, Is.EqualTo((i + 1).ToString()), "chỉ ghi số, không ghi chữ Màn");
                    if (i > 0) { Assert.That(nodes[i].Rect.anchoredPosition.y, Is.GreaterThan(nodes[i - 1].Rect.anchoredPosition.y), "đi từ dưới lên"); }
                }

                Assert.That(nodes[0].transform.parent.GetComponent<GridLayoutGroup>(), Is.Null, "nút đặt theo đường, không theo lưới");
                var road = copy.GetComponentInChildren<LevelRoad>(true);
                Assert.That(road, Is.Not.Null, "thiếu trong scene hoặc asset");
                Assert.That(road.GetComponent<CanvasRenderer>(), Is.Not.Null, "không có CanvasRenderer thì mặt đường không hiện");
                Assert.That(nodes[9].Face.name, Is.EqualTo("levelbtn_hard"));
                Assert.That(nodes[14].Face.name, Is.EqualTo("levelbtn_super"));
                Assert.That(nodes[1].Face.name, Is.EqualTo("levelbtn_normal"));
                // Cuối đường khuất vào mây: mây nằm trên màn cuối, trùm qua đầu đường và quá đỉnh nội dung.
                var content = (RectTransform)nodes[0].transform.parent;
                var clouds = map.Clouds;
                var art = clouds.GetComponent<Image>();
                Assert.That(art.sprite, Is.Not.Null, "thiếu trong scene hoặc asset");
                Assert.That(art.sprite.name, Is.EqualTo("cloud_top"));
                Assert.That(art.type, Is.EqualTo(Image.Type.Sliced), "kéo cao chỉ giãn phần trắng, không méo mây");
                Assert.That(art.sprite.border.y, Is.GreaterThan(0));
                Assert.That(art.raycastTarget, Is.False, "mây không chặn vuốt và chạm");
                var last = nodes[order.Length - 1].Rect;
                float solid = clouds.anchoredPosition.y + 215;      // dưới mức này ảnh còn trong suốt từng chỗ
                Assert.That(clouds.anchoredPosition.y, Is.GreaterThan(last.anchoredPosition.y + last.sizeDelta.y * .5f), "mây không che màn cuối");
                Assert.That(road.Top, Is.GreaterThan(solid), "đầu đường nằm khuất trong mây");
                Assert.That(clouds.anchoredPosition.y + clouds.sizeDelta.y, Is.GreaterThan(content.sizeDelta.y), "cuộn hết cỡ vẫn là mây");
                Assert.That(clouds.GetSiblingIndex(), Is.GreaterThan(road.transform.GetSiblingIndex()), "mây vẽ đè lên đường");
                Assert.That(clouds.GetSiblingIndex(), Is.LessThan(nodes[order.Length - 1].transform.GetSiblingIndex()), "nút vẽ trên mây");
                // Khung cắt không dùng sprite bo góc "UIMask": nó để hở vài pixel ở hai mép màn hình.
                Assert.That(content.parent.GetComponent<Image>().sprite, Is.Null);
                foreach (var item in copy.GetComponentsInChildren<Transform>(true))
                {
                    Assert.That(item.name, Is.Not.EqualTo("034 Header").And.Not.EqualTo("034 HeaderTab"), "bỏ tiêu đề Chọn màn");
                }

                // Màn đang đứng to hơn và có xe bên cạnh, không tràn khỏi bề rộng màn hình hẹp nhất (966).
                Assert.That(map.Current, Is.Zero);
                Assert.That(nodes[0].Current, Is.True);
                Assert.That(nodes[0].Rect.sizeDelta.x, Is.GreaterThan(nodes[1].Rect.sizeDelta.x));
                Assert.That(map.Car.anchoredPosition.y, Is.EqualTo(nodes[0].Rect.anchoredPosition.y).Within(.5f));

                for (int i = 0; i < order.Length; i++)
                {
                    progress.CurrentLevel = order[i];
                    nav.RefreshLevels(progress, true);
                    Assert.That(map.Current, Is.EqualTo(i));
                    Assert.That(Mathf.Abs(map.Car.anchoredPosition.x) + map.Car.sizeDelta.x * .5f, Is.LessThanOrEqualTo(483), "xe trong màn hình, màn " + (i + 1));
                    Assert.That(Mathf.Abs(nodes[i].Rect.anchoredPosition.x) + nodes[i].Rect.sizeDelta.x * .5f, Is.LessThanOrEqualTo(483), "nút trong màn hình, màn " + (i + 1));
                    Assert.That(Mathf.Abs(map.Car.anchoredPosition.x - nodes[i].Rect.anchoredPosition.x),
                        Is.GreaterThan(nodes[i].Rect.sizeDelta.x * .5f + map.Car.sizeDelta.x * .25f), "xe đứng bên cạnh, không che số");
                }

                // Thắng màn cuối thì xe vẫn đứng cạnh màn đó, không chạy vào mây.
                progress.RecordWin(order[order.Length - 1], 3);
                nav.RefreshLevels(progress, true);
                Assert.That(map.Car.anchoredPosition.y, Is.EqualTo(last.anchoredPosition.y).Within(.5f));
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
                if (button.name == "Level " + id) { return button; }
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
