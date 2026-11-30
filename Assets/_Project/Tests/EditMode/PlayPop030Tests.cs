using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 030-g: cú biến hình của nút màn — nhịp, lưới bọt và sao, hình đã gắn vào scene.
    public sealed class PlayPop030Tests
    {
        private GameObject root;
        private FeelConfig feel;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("burst test", typeof(RectTransform));
            feel = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
        }

        [TearDown]
        public void TearDown() { Object.DestroyImmediate(root); }

        [Test]
        public void Timeline_SwapsUnderTheFullWhite_AndEndsAtRestSize()
        {
            var pop = feel.PlayPop;
            Assert.That(pop.White.Evaluate(pop.SwapSeconds), Is.EqualTo(1).Within(.001f), "đổi nút khi lớp trắng che kín");
            Assert.That(pop.Scale.Evaluate(0), Is.EqualTo(1).Within(.001f));
            Assert.That(pop.Scale.Evaluate(.1f), Is.LessThan(.95f), "co trước khi phồng");
            Assert.That(pop.Scale.Evaluate(.33f), Is.EqualTo(1.25f).Within(.005f));
            Assert.That(pop.Scale.Evaluate(pop.SwapSeconds), Is.EqualTo(1).Within(.001f), "nút mới đứng đúng cỡ");
            Assert.That(pop.White.Evaluate(pop.TotalSeconds), Is.Zero);
            Assert.That(pop.Shade.Evaluate(pop.TotalSeconds), Is.Zero);
            Assert.That(pop.TotalSeconds, Is.GreaterThanOrEqualTo(pop.StarSeconds + pop.StarDelay.y + pop.StarLife.y), "sao tắt hết mới dọn");
            Assert.That(pop.TotalSeconds, Is.GreaterThanOrEqualTo(pop.FoamBurstSeconds + .05f + pop.FoamLife.y - .001f), "bọt tan hết mới dọn");
        }

        [Test]
        public void Burst_IsEmptyBeforeTheFoam_FillsInTheMiddle_AndIsRepeatable()
        {
            var burst = root.AddComponent<PlayBurstGraphic>();
            var pop = feel.PlayPop;
            burst.Prepare(pop, false);
            Assert.That(Vertices(burst, pop.FoamSeconds - .01f), Is.Zero);
            int plain = Vertices(burst, .75f);
            Assert.That(plain, Is.GreaterThan(100));
            Assert.That(Vertices(burst, pop.TotalSeconds + .01f), Is.Zero);

            burst.Prepare(pop, false);
            Assert.That(Vertices(burst, .75f), Is.EqualTo(plain));
            burst.Prepare(pop, true);
            Assert.That(Vertices(burst, .75f), Is.GreaterThan(plain), "huy hiệu có thêm bọt");

            burst.Clear();
            Assert.That(Vertices(burst, .75f), Is.Zero);
        }

        [Test]
        public void Burst_FoamHugsTheButtonEdge_WhenItFirstSwells()
        {
            var burst = root.AddComponent<PlayBurstGraphic>();
            var pop = feel.PlayPop;
            burst.Prepare(pop, false);
            var mesh = new VertexHelper();
            burst.Show(pop.FoamSeconds + .15f);
            burst.Fill(mesh);
            var vertex = new UIVertex();
            for (int i = 0; i < mesh.currentVertCount; i++)
            {
                mesh.PopulateUIVertex(ref vertex, i);
                Assert.That(Mathf.Abs(vertex.position.x), Is.LessThan(400));
                Assert.That(Mathf.Abs(vertex.position.y), Is.LessThan(260));
            }

            mesh.Dispose();
        }

        [Test]
        public void Coins_ComeOutOfTheButton_ThenAllLandOnTheCounter()
        {
            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
            var fly = new GameObject("fly", typeof(RectTransform));
            var icon = new GameObject("icon", typeof(RectTransform));
            var button = new GameObject("button", typeof(RectTransform));
            foreach (var item in new[] { fly, icon, button }) { item.transform.SetParent(root.transform, false); }
            button.transform.localPosition = new Vector3(0, -700);
            icon.transform.localPosition = new Vector3(-300, 1000);
            var view = root.AddComponent<RewardView>();
            var data = new SerializedObject(view);
            data.FindProperty("theme").objectReferenceValue = theme;
            data.FindProperty("flyLayer").objectReferenceValue = fly.transform;
            data.FindProperty("totalIcon").objectReferenceValue = icon.transform;
            data.FindProperty("coinSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/Reward/coin_3d.png");
            // Ô số tiền là chữ TMP; lấy kiểu qua field để test khỏi tham chiếu TMP.
            var label = new GameObject("total", typeof(RectTransform));
            label.transform.SetParent(root.transform, false);
            var field = typeof(RewardView).GetField("totalLabel", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            data.FindProperty("totalLabel").objectReferenceValue = label.AddComponent(field.FieldType.Assembly.GetType("TMPro.TextMeshProUGUI"));
            data.ApplyModifiedPropertiesWithoutUndo();

            var pop = feel.PlayPop;
            view.SetTotal(500);
            view.SetWin(1, 20);
            view.Fly(pop.LeadSeconds, false, (RectTransform)button.transform, pop);
            view.Advance(pop.LeadSeconds + pop.CoinSeconds - .05f);
            Assert.That(Shown(fly), Is.Zero, "xu chờ bọt vỡ");
            view.Advance(.1f);
            Assert.That(Shown(fly), Is.GreaterThan(0));
            var first = (RectTransform)fly.transform.GetChild(0);
            Assert.That(first.anchoredPosition.y, Is.LessThan(-400), "trồi từ nút");

            for (int i = 0; i < 400; i++) { view.Advance(.01f); }
            Assert.That(Shown(fly), Is.Zero);
            Assert.That(view.Flying, Is.False);
            Assert.That(view.ShownTotal, Is.EqualTo(500));
        }

        [Test]
        public void Scene_HasTheMorphWired()
        {
            var yaml = System.IO.File.ReadAllText("Assets/_Project/Scenes/Play.unity");
            foreach (var name in new[] { "030 Shade", "030 Rim", "030 Burst" }) { Assert.That(yaml, Does.Contain("m_Name: " + name)); }
            var guid = AssetDatabase.AssetPathToGUID("Assets/_Project/Art/UI/Menu030/menu_pop_bits.png");
            Assert.That(yaml, Does.Contain(guid));
        }

        private static int Vertices(PlayBurstGraphic burst, float seconds)
        {
            var mesh = new VertexHelper();
            burst.Show(seconds);
            burst.Fill(mesh);
            int count = mesh.currentVertCount;
            mesh.Dispose();
            return count;
        }

        private static int Shown(GameObject layer)
        {
            int count = 0;
            foreach (var image in layer.GetComponentsInChildren<Image>()) { count += image.enabled ? 1 : 0; }
            return count;
        }
    }
}
