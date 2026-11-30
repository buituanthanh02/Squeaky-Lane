using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SqueakyLane.Core.Model;
using SqueakyLane.EditorTools;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 030: bảng mở phóng nảy, nút giữ lõm, khung đổi màu theo độ khó và viền xe theo đường bao.
    public sealed class Ui030Tests
    {
        private GameObject root;

        [SetUp]
        public void Setup() { root = new GameObject("Ui030"); }

        [TearDown]
        public void Cleanup() { Object.DestroyImmediate(root); }

        [Test]
        public void DialogPopGrowsPastItsSizeThenSettles()
        {
            Assert.That(DialogPop.Scale(0, .85f, 1.05f), Is.EqualTo(.85f).Within(1e-4f));
            Assert.That(DialogPop.Scale(.62f, .85f, 1.05f), Is.EqualTo(1.05f).Within(1e-4f));
            Assert.That(DialogPop.Scale(1, .85f, 1.05f), Is.EqualTo(1).Within(1e-4f));
            root.transform.localScale = Vector3.one * .9f;
            var pop = root.AddComponent<DialogPop>();
            pop.Play(.2f, .85f, 1.05f);
            Assert.That(root.transform.localScale.x, Is.EqualTo(.9f * .85f).Within(1e-4f));
            pop.Advance(1);
            Assert.That(root.transform.localScale.x, Is.EqualTo(.9f).Within(1e-4f));
            Assert.That(pop.Playing, Is.False);
        }

        [Test]
        public void HeldButtonSwapsToTheSunkenSpriteAndRestores()
        {
            var texture = new Texture2D(4, 4);
            var up = Sprite.Create(texture, new Rect(0, 0, 4, 4), Vector2.one * .5f);
            var down = Sprite.Create(texture, new Rect(0, 0, 4, 4), Vector2.one * .5f);
            var theme = ScriptableObject.CreateInstance<UiTheme>();
            var data = new SerializedObject(theme);
            var list = data.FindProperty("pressedSprites");
            list.arraySize = 1;
            list.GetArrayElementAtIndex(0).FindPropertyRelative("normal").objectReferenceValue = up;
            list.GetArrayElementAtIndex(0).FindPropertyRelative("down").objectReferenceValue = down;
            data.ApplyModifiedPropertiesWithoutUndo();
            var face = root.AddComponent<Image>();
            face.sprite = up;
            var label = new GameObject("Label", typeof(RectTransform)).GetComponent<RectTransform>();
            label.SetParent(root.transform, false);
            var press = root.AddComponent<UiButtonPress>();
            press.Configure(theme, label, face);

            press.OnPointerDown(new PointerEventData(null));
            Assert.That(face.overrideSprite, Is.EqualTo(down));
            Assert.That(label.anchoredPosition.y, Is.EqualTo(-theme.PressedLabelDrop).Within(1e-4f));
            Assert.That(label.localScale, Is.EqualTo(Vector3.one), "chữ không co khi mặt nút lõm");
            press.OnPointerUp(new PointerEventData(null));
            Assert.That(face.overrideSprite, Is.EqualTo(up));
            Assert.That(label.anchoredPosition.y, Is.EqualTo(0).Within(1e-4f));
            Object.DestroyImmediate(theme);
            Object.DestroyImmediate(up);
            Object.DestroyImmediate(down);
            Object.DestroyImmediate(texture);
        }

        [Test]
        public void SmoothedMeshSharesOneNormalPerCorner()
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var source = cube.GetComponent<MeshFilter>().sharedMesh;
            var smooth = CarOutlineTools.Smooth(source);
            var vertices = smooth.vertices;
            var normals = smooth.normals;
            for (int i = 0; i < vertices.Length; i++)
            {
                Assert.That(Vector3.Dot(normals[i], vertices[i].normalized), Is.GreaterThan(.99f), "pháp tuyến góc phải hướng ra theo đường chéo");
            }

            Object.DestroyImmediate(smooth);
            Object.DestroyImmediate(cube);
        }

        [Test]
        public void CarOutlineAddsOneShellPerPartAndARingWhenTouched()
        {
            var style = ScriptableObject.CreateInstance<CarOutlineStyle>();
            var mask = new Material(Shader.Find("SqueakyLane/Car Outline Mask"));
            var line = new Material(Shader.Find("SqueakyLane/Car Outline"));
            var data = new SerializedObject(style);
            data.FindProperty("mask").objectReferenceValue = mask;
            data.FindProperty("line").objectReferenceValue = line;
            data.ApplyModifiedPropertiesWithoutUndo();
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.transform.SetParent(root.transform, false);
            var outline = new CarOutline(style, 2);
            var sources = new Renderer[] { part.GetComponent<Renderer>() };
            outline.Build(sources, TileColor.Pink);
            outline.Build(sources, TileColor.Blue);
            Assert.That(part.transform.childCount, Is.EqualTo(1), "dựng lại không nhân đôi viền");
            var shell = part.transform.Find(CarOutline.ChildName).GetComponent<MeshRenderer>();
            Assert.That(shell.sharedMaterials.Length, Is.EqualTo(2));
            outline.Highlight(true, Color.white, 5.6f);
            Assert.That(shell.sharedMaterials.Length, Is.EqualTo(3));
            Assert.That(shell.sharedMaterials[1].renderQueue, Is.LessThan(shell.sharedMaterials[2].renderQueue), "vòng sáng vẽ trước viền sẫm");
            outline.Highlight(false, Color.white, 5.6f);
            Assert.That(shell.sharedMaterials.Length, Is.EqualTo(2));
            outline.Dispose();
            Object.DestroyImmediate(style);
            Object.DestroyImmediate(mask);
            Object.DestroyImmediate(line);
        }
    }
}
