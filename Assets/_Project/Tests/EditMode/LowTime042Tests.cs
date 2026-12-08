using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 042: sắp hết giờ thì viền đỏ chớp theo từng giây cuối rồi tự tan; báo kẹt vẫn được ưu tiên.
    public sealed class LowTime042Tests
    {
        private GameObject host, edgeObject;
        private NavigationView view;
        private CanvasGroup edge;
        private FeelConfig feel;

        [SetUp]
        public void Setup()
        {
            host = new GameObject("nav");
            edgeObject = new GameObject("edge");
            view = host.AddComponent<NavigationView>();
            edge = edgeObject.AddComponent<CanvasGroup>();
            edge.alpha = 0;
            typeof(NavigationView).GetField("stuckEdge", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(view, edge);
            feel = ScriptableObject.CreateInstance<FeelConfig>();
        }

        [TearDown]
        public void Cleanup()
        {
            Object.DestroyImmediate(host); Object.DestroyImmediate(edgeObject); Object.DestroyImmediate(feel);
        }

        [Test]
        public void LastSeconds_FlashTheEdgeThenItFadesAway()
        {
            view.LowTimeBeat(feel, feel.LowTimeEdgeSeconds + 1);
            Assert.That(edge.alpha, Is.Zero, "Còn nhiều giây thì chỉ đồng hồ phồng");
            view.LowTimeBeat(feel, feel.LowTimeEdgeSeconds);
            Assert.That(edge.alpha, Is.EqualTo(feel.LowTimeEdgeAlpha).Within(.001f));
            Assert.That(edge.blocksRaycasts, Is.False, "Viền không được chặn chạm");
            view.TickStuck(feel.LowTimeEdgeFade * .5f);
            Assert.That(edge.alpha, Is.EqualTo(feel.LowTimeEdgeAlpha * .5f).Within(.001f));
            view.TickStuck(feel.LowTimeEdgeFade);
            Assert.That(edge.alpha, Is.Zero);
        }

        [Test]
        public void StuckPulse_IsNotOverriddenByTheCountdown()
        {
            view.ShowStuck(true);
            float stuck = edge.alpha;
            view.LowTimeBeat(feel, 3);
            Assert.That(edge.alpha, Is.EqualTo(stuck).Within(.001f));
            view.ShowStuck(false);
            view.TickStuck(.1f);
            Assert.That(edge.alpha, Is.Zero);
        }
    }
}
