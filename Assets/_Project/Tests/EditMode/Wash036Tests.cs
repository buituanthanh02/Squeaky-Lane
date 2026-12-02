using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 036: màn rửa ở hầm cổng nước: lưới hình hiệu ứng, số liệu thật trong asset, xe luôn nằm trong màn hình.
    public sealed class Wash036Tests
    {
        private static WashParticle Particle(float born, float life, WashLayer layer) => new WashParticle
        {
            Sprite = WashSprite.Foam, Layer = layer, Color = new Color32(255, 255, 255, 255), Size = .3f, EndSize = .3f,
            Born = born, Life = life, Stretch = 1
        };

        [Test]
        public void Batch_StaysWithinCapacity_DropsTheDead_AndKeepsHeldFoam()
        {
            var batch = new WashSpriteBatch(4);
            try
            {
                for (int i = 0; i < 4; i++) { Assert.That(batch.Add(Particle(0, i == 3 ? WashSpriteBatch.Held : 1, i == 0 ? WashLayer.Glow : WashLayer.Foam)), Is.True); }
                Assert.That(batch.Add(Particle(0, 1, WashLayer.Foam)), Is.False, "hết chỗ thì bỏ hình mới, không tràn mảng");

                batch.Draw(.5f, Vector3.right, Vector3.up, Vector3.back);
                Assert.That(batch.Mesh.vertexCount, Is.EqualTo(16));
                Assert.That(batch.Mesh.subMeshCount, Is.EqualTo(2));
                Assert.That(batch.Mesh.GetIndexCount(1), Is.EqualTo(6), "một hình Glow vẽ bằng material cộng sáng");
                Assert.That(batch.Mesh.GetIndexCount(0), Is.EqualTo(18));

                batch.Expire(5);
                Assert.That(batch.Count, Is.EqualTo(1), "chỉ bọt đang bám xe (sống tới khi được bung) còn lại");
                batch.Clear();
                Assert.That(batch.Count, Is.Zero);
                Assert.That(batch.Mesh.vertexCount, Is.Zero);
            }
            finally { batch.Dispose(); }
        }

        [Test]
        public void Batch_DoesNotDrawAParticleBeforeItIsBorn()
        {
            var batch = new WashSpriteBatch(2);
            try
            {
                batch.Add(Particle(1, 1, WashLayer.Water));
                batch.Draw(.5f, Vector3.right, Vector3.up, Vector3.back);
                Assert.That(batch.Mesh.vertexCount, Is.Zero);
                batch.Draw(1.5f, Vector3.right, Vector3.up, Vector3.back);
                Assert.That(batch.Mesh.vertexCount, Is.EqualTo(4));
            }
            finally { batch.Dispose(); }
        }

        [Test]
        public void FeelConfigAsset_HasTheWashMaterials_AndTheCarStaysInTheFrame()
        {
            var feel = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
            var show = feel.WashShow;
            Assert.That(show.Ready, Is.True, "thiếu material atlas trong FeelConfig.washShow");
            Assert.That(show.spriteMaterial.mainTexture, Is.Not.Null);
            Assert.That(show.glowMaterial.mainTexture, Is.SameAs(show.spriteMaterial.mainTexture), "hai lượt vẽ dùng chung một atlas");
            Assert.That(show.shineMaterial, Is.Not.Null);
            Assert.That(show.shineMaterial.shader.name, Is.EqualTo("SqueakyLane/Car Shine"));

            // Khung camera chừa đúng quãng đường (RoadReach) cộng viền ngoài mép bãi: xe vào hầm không được vượt quãng đó.
            var lane = AssetDatabase.LoadAssetAtPath<LaneTheme>("Assets/_Project/Config/LaneTheme.asset");
            var camera = AssetDatabase.LoadAssetAtPath<CameraConfig>("Assets/_Project/Config/CameraConfig.asset");
            Assert.That(feel.WashGateReachCells, Is.LessThanOrEqualTo(Mathf.Max(lane.Reach, camera.WashGateFrameReach) + camera.Padding),
                "đầu xe ra ngoài màn hình lúc rửa");
        }

        [Test]
        public void Settings_AreClampedByValidate()
        {
            var settings = new WashShowSettings { capacity = 5000, waterDensity = float.NaN, foamCount = -3, ringSize = 99 };
            settings.Validate();
            Assert.That(settings.capacity, Is.EqualTo(1024));
            Assert.That(settings.waterDensity, Is.EqualTo(1));
            Assert.That(settings.foamCount, Is.Zero);
            Assert.That(settings.ringSize, Is.EqualTo(6));
            Assert.That(new WashShowSettings().Ready, Is.False, "chưa gán material thì không dựng hiệu ứng");
        }
    }
}
