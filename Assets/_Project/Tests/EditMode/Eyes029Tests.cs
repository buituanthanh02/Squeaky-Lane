using System;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;
using SqueakyLane.Presentation;
using Object = UnityEngine.Object;

namespace SqueakyLane.Tests.EditMode
{
    // 029: mắt trên kính xe trong bãi và lớp đóng băng giờ.
    public sealed class Eyes029Tests
    {
        private static readonly TileColor[] Colors =
            { TileColor.Pink, TileColor.Blue, TileColor.Yellow, TileColor.Green, TileColor.Orange, TileColor.Purple };

        private static CarCatalog Catalog => AssetDatabase.LoadAssetAtPath<CarCatalog>("Assets/_Project/Config/CarCatalog.asset");
        private static FeelConfig Feel => AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
        private static VisualPalette Palette => AssetDatabase.LoadAssetAtPath<VisualPalette>("Assets/_Project/Config/VisualPalette.asset");

        [Test]
        public void EveryCarAndTruck_HasEyeShapeAndLidColor()
        {
            Assert.That(Feel.CarEyesEnabled, Is.True);
            var material = Feel.CarEyesMaterial;
            Assert.That(material, Is.Not.Null, "thiếu trong scene hoặc asset");
            Assert.That(material.shader.name, Is.EqualTo("SqueakyLane/Car Eyes"));
            foreach (var slot in new[] { "_White", "_Mask", "_Iris", "_LidOpen", "_LidSquint", "_LidLower", "_LidClosed" })
            {
                Assert.That(material.GetTexture(slot), Is.Not.Null, slot);
            }

            foreach (var color in Colors)
            {
                var entry = Catalog.Find(color);
                foreach (var truck in new[] { false, true })
                {
                    string name = color + (truck ? " tải" : "");
                    Assert.That(entry.Eyes(truck), Is.Not.Null, name);
                    Assert.That((truck ? entry.truckGlass : entry.carGlass).IsSet, Is.True, name);
                    Assert.That(entry.Lid(truck).a, Is.EqualTo(1), name);
                }
            }
        }

        // 036: lưới mắt ép đỉnh gãy bậc (cong hơn 80 mm giữa ba đỉnh liền nhau) làm mép mắt răng cưa.
        [Test]
        public void EyeShapes_BendSmoothlyAcrossTheVisiblePart([Values(false, true)] bool truck)
        {
            const int columns = 25, rows = 15;
            foreach (var color in Colors)
            {
                var entry = Catalog.Find(color);
                var glass = truck ? entry.truckGlass : entry.carGlass;
                var slope = glass.bottom - glass.top;
                var normal = new Vector3(-slope.y, slope.x, 0).normalized;
                var car = Object.Instantiate(Catalog.Prefab(color, truck));
                try
                {
                    var body = Array.Find(car.GetComponentsInChildren<MeshFilter>(true), part => part.name == "body").transform;
                    var vertices = entry.Eyes(truck).vertices;
                    Assert.That(vertices.Length, Is.EqualTo(columns * rows));
                    Func<int, int, float> height = (row, column) => Vector3.Dot(
                        car.transform.InverseTransformPoint(body.TransformPoint(vertices[row * columns + column])) - glass.top, normal);
                    float worst = 0;
                    // Bỏ hàng và cột ngoài rìa: phần hình trong suốt.
                    for (int row = 2; row < rows - 2; row++)
                    {
                        for (int column = 2; column < columns - 2; column++)
                        {
                            float here = 2 * height(row, column);
                            worst = Mathf.Max(worst, Mathf.Abs(height(row, column - 1) - here + height(row, column + 1)),
                                Mathf.Abs(height(row - 1, column) - here + height(row + 1, column)));
                        }
                    }

                    Assert.That(worst, Is.LessThan(.03f), color + (truck ? " tải" : ""));
                }
                finally
                {
                    Object.DestroyImmediate(car);
                }
            }
        }

        [Test]
        public void Eyes_SitOnTheBodyOnce_AndAreRebuiltWhenTheCarIsRepainted([Values(false, true)] bool truck)
        {
            WithCar(truck, TileColor.Pink, (car, view) =>
            {
                Assert.That(view.Eyes, Is.Not.Null);
                Assert.That(view.Eyes.transform.parent.name, Is.EqualTo("body"));
                view.ConfigureFeel(Feel);
                view.Show(Vector3.zero, 90, TileColor.Pink, 0, true);
                Assert.That(car.GetComponentsInChildren<CarEyes>(true), Has.Length.EqualTo(1), "không tạo trùng");

                var first = view.Eyes.GetComponent<MeshFilter>().sharedMesh;
                view.Show(Vector3.zero, 90, TileColor.Blue, 0, true);
                Assert.That(car.GetComponentsInChildren<CarEyes>(true), Has.Length.EqualTo(1));
                Assert.That(view.Eyes.GetComponent<MeshFilter>().sharedMesh, Is.Not.SameAs(first), "dáng xe mới, lưới mắt mới");
            });
        }

        [Test]
        public void Eyes_HideOnlyWhenTheCarFacesAway([Values(false, true)] bool truck)
        {
            WithCar(truck, TileColor.Green, (car, view) =>
            {
                view.Eyes.Manual = true;
                foreach (var yaw in new[] { 90f, 0f, 180f, -90f })
                {
                    view.Show(Vector3.zero, yaw, TileColor.Green, 0, true);
                    view.Eyes.Advance(.05f);
                    Assert.That(view.Eyes.Shown, Is.EqualTo(yaw != -90f), "yaw " + yaw);
                }
            });
        }

        [Test]
        public void Eyes_SquintWhileDriving_RelaxAfterStopping_AndIgnoreJumps()
        {
            WithCar(false, TileColor.Yellow, (car, view) =>
            {
                var eyes = view.Eyes;
                eyes.Manual = true;
                eyes.Advance(.05f);
                Assert.That(eyes.Squint, Is.Zero);
                for (int step = 1; step <= 5; step++)
                {
                    view.Show(new Vector3(0, 0, -.1f * step), 90, TileColor.Yellow, 0, true);
                    eyes.Advance(.05f);
                }

                Assert.That(eyes.Squint, Is.EqualTo(1));
                for (int step = 0; step < 30; step++) { eyes.Advance(.05f); }
                Assert.That(eyes.Squint, Is.Zero, "đứng lại thì mở mắt");

                // Hoàn tác hoặc cổng dịch chuyển: xe nhảy chỗ, không nheo.
                view.Show(new Vector3(3, 0, 2), 90, TileColor.Yellow, 0, true);
                eyes.Advance(.05f);
                Assert.That(eyes.Squint, Is.Zero);
            });
        }

        [Test]
        public void Scene_HasTheFullFrostLayerUnderTheButtons()
        {
            InPlaying(playing =>
            {
                var view = playing.GetComponentInChildren<FrostView>(true);
                Assert.That(view, Is.Not.Null, "thiếu trong scene hoặc asset");
                Assert.That(view.name, Is.EqualTo("029 Frost"));
                var back = playing.Find("029 Frost Back");
                Assert.That(back, Is.Not.Null);
                Assert.That(back.GetSiblingIndex(), Is.Zero, "viền và tuyết vẽ dưới các nút");
                foreach (var image in back.GetComponentsInChildren<Image>(true)) { Assert.That(image.raycastTarget, Is.False, image.name); }
                foreach (var image in view.GetComponentsInChildren<Image>(true)) { Assert.That(image.raycastTarget, Is.False, image.name); }
                var data = new SerializedObject(view);
                foreach (var field in new[] { "group", "back", "bleed", "flakeLayer", "dot", "seconds", "barFill", "feel" })
                {
                    Assert.That(data.FindProperty(field).objectReferenceValue, Is.Not.Null, field);
                }

                Assert.That(data.FindProperty("corners").arraySize, Is.EqualTo(4));
                Assert.That(data.FindProperty("flakes").arraySize, Is.EqualTo(3));
            });
        }

        [Test]
        public void Frost_AppearsCountsDownAndMelts()
        {
            InPlaying(playing =>
            {
                // Làm trên bản sao để không đụng scene thật.
                var copy = Object.Instantiate(playing.gameObject);
                try
                {
                    var view = copy.GetComponentInChildren<FrostView>(true);
                    var data = new SerializedObject(view);
                    var front = (CanvasGroup)data.FindProperty("group").objectReferenceValue;
                    var back = (CanvasGroup)data.FindProperty("back").objectReferenceValue;
                    var fill = (RectTransform)data.FindProperty("barFill").objectReferenceValue;
                    var snow = (RectTransform)data.FindProperty("flakeLayer").objectReferenceValue;
                    Assert.That(front.transform.IsChildOf(copy.transform), Is.True);
                    Assert.That(front.alpha, Is.Zero);

                    view.Tick(10, 1);
                    Assert.That(view.Shown, Is.EqualTo(1));
                    Assert.That(front.alpha, Is.EqualTo(1));
                    Assert.That(back.alpha, Is.EqualTo(1));
                    Assert.That(fill.anchorMax.x, Is.EqualTo(1).Within(.001f));
                    Assert.That(snow.childCount, Is.EqualTo(Feel.FrostFlakeCount));

                    view.Tick(5, .1f);
                    Assert.That(fill.anchorMax.x, Is.EqualTo(.5f).Within(.001f));
                    view.Tick(0, 2);
                    Assert.That(view.Shown, Is.Zero);
                    Assert.That(front.alpha, Is.Zero);
                    Assert.That(back.alpha, Is.Zero);

                    view.Tick(10, 1);
                    Assert.That(snow.childCount, Is.EqualTo(Feel.FrostFlakeCount), "dùng lại bông tuyết cũ");
                    view.Clear();
                    Assert.That(back.alpha, Is.Zero);
                }
                finally
                {
                    Object.DestroyImmediate(copy);
                }
            });
        }

        private static void WithCar(bool truck, TileColor color, Action<GameObject, CarView> check)
        {
            var car = Object.Instantiate(Catalog.Prefab(color, truck));
            try
            {
                var view = car.GetComponent<CarView>();
                view.Initialize(0, truck ? 3 : 2, Palette, Catalog, truck, color, null);
                view.ConfigureFeel(Feel);
                view.Show(Vector3.zero, 90, color, 0, true);
                check(car, view);
            }
            finally
            {
                Object.DestroyImmediate(car);
            }
        }

        private static void InPlaying(Action<Transform> check)
        {
            const string path = "Assets/_Project/Scenes/Play.unity";
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
            bool opened = !scene.isLoaded;
            if (opened) { scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive); }
            try
            {
                BoosterHud hud = null;
                foreach (var root in scene.GetRootGameObjects()) { hud = hud != null ? hud : root.GetComponentInChildren<BoosterHud>(true); }
                Assert.That(hud, Is.Not.Null);
                check(hud.transform);
            }
            finally
            {
                if (opened) { EditorSceneManager.CloseScene(scene, true); }
            }
        }
    }
}
