using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 021: màn trình diễn thắng dùng theme thật: đủ hình, đúng thứ tự, pháo 029, bỏ qua được, chừa nền tối sau bảng và tái dùng object.
    public sealed class WinShow021Tests
    {
        private GameObject canvas;
        private RectTransform layer;
        private UiTheme theme;
        private FeelConfig feel;
        private WinShow show;

        [SetUp]
        public void SetUp()
        {
            canvas = new GameObject("Canvas test", typeof(RectTransform), typeof(Canvas));
            layer = new GameObject("Layer", typeof(RectTransform)).GetComponent<RectTransform>();
            layer.SetParent(canvas.transform, false);
            layer.sizeDelta = new Vector2(1080, 2340);
            new GameObject("Dialog", typeof(RectTransform)).transform.SetParent(layer, false);
            theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_Project/Config/UiTheme.asset");
            feel = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
            show = new WinShow(layer, 0, theme, feel);
        }

        [TearDown]
        public void TearDown()
        {
            show.Dispose();
            Object.DestroyImmediate(canvas);
        }

        [Test]
        public void Timeline_LettersInOrder_ThenWord_ThenAllWavesFireBeforeDialog()
        {
            for (int i = 1; i < 7; i++)
            {
                Assert.That(WinShowTimeline.LetterStart(feel, i), Is.GreaterThan(WinShowTimeline.LetterStart(feel, i - 1)));
            }

            Assert.That(WinShowTimeline.WordStart(feel, 7), Is.GreaterThan(WinShowTimeline.LetterStart(feel, 6)));
            float last = WinShowTimeline.VolleyStart(feel, feel.WinConfettiVolleys - 1);
            Assert.That(last, Is.LessThan(feel.WinShowSeconds - .8f), "đợt cuối còn đủ thời gian bay");
            var rising = WinShowTimeline.Flight(new Vector2(0, 3000), 400, 2.4f, .3f);
            var falling = WinShowTimeline.Flight(new Vector2(0, 3000), 400, 2.4f, 6);
            Assert.That(rising.y, Is.GreaterThan(0));
            Assert.That(WinShowTimeline.Flight(new Vector2(0, 3000), 400, 2.4f, 7).y, Is.LessThan(falling.y), "cuối đời giấy rơi xuống");
            Assert.That(feel.WinShowSkipAfter, Is.LessThan(feel.WinShowSeconds));
            Assert.That(WinShowTimeline.Slam(1, 2), Is.EqualTo(1));
            Assert.That(WinShowTimeline.Slam(0, 2), Is.EqualTo(2));
        }

        [Test]
        public void Theme_HasEveryLogoPiece()
        {
            Assert.That(theme.HasWinShow, Is.True, "chạy menu 021 UI/Setup Win Logo");
            var layout = JsonUtility.FromJson<WinShow.Layout>(theme.WinLogoLayout.text);
            int letters = 0;
            foreach (var piece in layout.pieces)
            {
                var sprite = theme.WinLogoSprite(piece.sprite);
                Assert.That(sprite, Is.Not.Null, piece.sprite);
                Assert.That(new[] { "back", "letter", "word", "deco" }, Does.Contain(piece.role), piece.sprite);
                if (piece.role == "letter") { letters++; }
            }

            Assert.That(letters, Is.EqualTo("SQUEAKY".Length));
        }

        [Test]
        public void Plays_BlocksTouch_ThenDismissKeepsOnlyTheBackdrop()
        {
            show.Play();
            Assert.That(show.Playing, Is.True);
            var root = (RectTransform)layer.Find("021 WinShow");
            Assert.That(root.GetSiblingIndex(), Is.Zero, "phải nằm dưới bảng thắng");
            var group = root.GetComponent<CanvasGroup>();
            Assert.That(group.blocksRaycasts, Is.True);
            foreach (var image in root.Find("Show/Logo").GetComponentsInChildren<Image>()) { Assert.That(image.raycastTarget, Is.False); }

            show.Advance(feel.WinShowSeconds + 1);
            Assert.That(show.Playing, Is.False);
            Assert.That(show.Visible, Is.True, "giữ nền tối tới khi bảng thắng mở");
            show.Dismiss();
            Assert.That(group.blocksRaycasts, Is.False);
            show.Advance(feel.WinShowFadeSeconds + .01f);
            Assert.That(show.Visible, Is.True, "nền tối ở lại sau bảng thắng");
            Assert.That(root.Find("Show").GetComponent<CanvasGroup>().alpha, Is.Zero);
            Assert.That(root.Find("Dim").GetComponent<Image>().color.a, Is.EqualTo(theme.WinBackdropAlpha).Within(.001f));
            show.Hide();
            Assert.That(show.Visible, Is.False);
            Assert.That(root.gameObject.activeSelf, Is.False);
        }

        [Test]
        public void Skip_IgnoredTooEarly_ThenJumpsToEnd()
        {
            show.Play();
            show.Skip();
            Assert.That(show.Playing, Is.True);
            show.Advance(feel.WinShowSkipAfter + .01f);
            show.Skip();
            Assert.That(show.Playing, Is.False);
            var logo = layer.Find("021 WinShow/Show/Logo");
            foreach (Transform piece in logo) { Assert.That(piece.GetComponent<Image>().color.a, Is.EqualTo(1).Within(.001f), piece.name); }
        }

        [Test]
        public void Burst_ThreeThinningWaves_DrawsDuringShow_NothingAfterSkip()
        {
            for (int wave = 0; wave < 3; wave++)
            {
                Assert.That(WinBurst.WaveCount(180, wave), Is.EqualTo(180 >> wave));
                Assert.That(WinBurst.WaveCount(10, wave), Is.EqualTo(new[] { 10, 5, 3 }[wave]));
            }

            show.Play();
            var burst = layer.Find("021 WinShow/Show/Burst").GetComponent<WinBurst>();
            Assert.That(burst.raycastTarget, Is.False);
            Assert.That(burst.GetComponent<CanvasRenderer>(), Is.Not.Null, "thiếu CanvasRenderer thì pháo vô hình");
            Assert.That(burst.transform.GetSiblingIndex(), Is.Zero, "logo phải nằm trên pháo");
            show.Advance(WinShowTimeline.VolleyStart(feel, 0) * .5f);
            Assert.That(Vertices(burst), Is.Zero, "chưa tới đợt đầu");
            show.Advance(.4f);
            int first = Vertices(burst);
            Assert.That(first, Is.InRange(200, 20000));
            show.Advance(WinShowTimeline.VolleyStart(feel, 2) - show.Age + .3f);
            Assert.That(Vertices(burst), Is.InRange(first, 20000), "ba đợt chồng nhau, vẫn trong ngân sách một lưới");
            show.Skip();
            Assert.That(Vertices(burst), Is.Zero);
        }

        [Test]
        public void WinSound_CoversTheShow_AtFixedPitch()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<SfxCatalog>("Assets/_Project/Config/SfxCatalog.asset");
            var entry = catalog.Find(SoundCue.Won);
            Assert.That(entry.clips[0].length, Is.GreaterThanOrEqualTo(feel.WinShowSeconds));
            Assert.That(entry.volume, Is.EqualTo(.9f).Within(.001f));
            // Đổi cao độ ngẫu nhiên sẽ lệch tiếng nổ khỏi pháo.
            Assert.That(entry.pitchMin, Is.EqualTo(1));
            Assert.That(entry.pitchMax, Is.EqualTo(1));
        }

        private static int Vertices(WinBurst burst)
        {
            using (var mesh = new VertexHelper())
            {
                burst.Fill(mesh);
                return mesh.currentVertCount;
            }
        }

        [Test]
        public void SecondPlay_ReusesSameObjects()
        {
            show.Play();
            int children = layer.Find("021 WinShow/Show").childCount;
            show.Hide();
            show.Play();
            Assert.That(layer.childCount, Is.EqualTo(2));
            Assert.That(layer.Find("021 WinShow/Show").childCount, Is.EqualTo(children));
            Assert.That(show.Age, Is.Zero);
        }
    }
}
