using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Core.Model;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 022: bùn là lớp phủ dùng chung lưới xe: bật khi bẩn, mờ hết khi rửa, không lẫn vào danh sách renderer sơn của xe.
    public sealed class Mud022Tests
    {
        [Test]
        public void Config_HasMudOverlayMaterialWithMask()
        {
            var feel = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
            Assert.That(feel.MudOverlayMaterial, Is.Not.Null, "chạy menu 022 VFX/Setup Mud Overlay");
            Assert.That(feel.MudOverlayMaterial.shader.name, Is.EqualTo("SqueakyLane/Car Mud Overlay"));
            Assert.That(feel.MudOverlayMaterial.GetTexture("_MudTex"), Is.Not.Null);
        }

        [Test]
        public void DirtyCar_ShowsSkinsOnItsMeshes_AndWashingHidesThem()
        {
            var root = new GameObject("mud skin");
            var feel = ScriptableObject.CreateInstance<FeelConfig>();
            var palette = ScriptableObject.CreateInstance<VisualPalette>();
            var material = new Material(Shader.Find("Standard"));
            var mud = new Material(Shader.Find("SqueakyLane/Car Mud Overlay"));
            try
            {
                Set(palette, "material", material);
                Set(feel, "mudOverlayMaterial", mud);
                var builder = new LevelDefBuilder(5, 2);
                builder.Cars.Add(new CarDef(Axis.Horizontal, 0, 0, TileColor.Pink, mud: 1));
                var session = new GameSession(builder.Build());
                var board = root.AddComponent<BoardView>();
                board.Build(session.Level, session.State, palette);
                var car = board.Car(0);
                car.ConfigureFeel(feel);
                var skins = car.GetComponentsInChildren<MeshRenderer>(true).Where(item => item.name == "022 Mud").ToArray();
                Assert.That(skins.Length, Is.GreaterThan(0));
                foreach (var skin in skins)
                {
                    Assert.That(skin.enabled, Is.True);
                    Assert.That(skin.sharedMaterial, Is.SameAs(mud));
                    Assert.That(skin.GetComponent<MeshFilter>().sharedMesh, Is.SameAs(skin.transform.parent.GetComponent<MeshFilter>().sharedMesh));
                }

                car.ConfigureFeel(feel);
                Assert.That(car.GetComponentsInChildren<MeshRenderer>(true).Count(item => item.name == "022 Mud"), Is.EqualTo(skins.Length), "không tạo trùng");
                car.BeginWash(.1f);
                car.AdvanceFeel(5);
                foreach (var skin in skins) { Assert.That(skin.enabled, Is.False); }
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(feel);
                Object.DestroyImmediate(palette);
                Object.DestroyImmediate(material);
                Object.DestroyImmediate(mud);
            }
        }

        private static void Set(object target, string field, object value)
        {
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }
    }
}
