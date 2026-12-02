using System.Text;
using NUnit.Framework;
using UnityEngine;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 034-e: nút màn xếp cách đều theo chiều dài con đường vẽ sẵn (tâm đường đọc từ saga_path.json).
    public sealed class LevelMapPath034eTests
    {
        private const string AssetPath = "Assets/_Project/Art/UI/LevelMap/Saga/saga_path.json";

        // Đường thẳng đứng ở giữa ảnh 100×1000, mẫu mỗi 10 px.
        private static string Straight()
        {
            var text = new StringBuilder();
            text.Append("{\"width\":100,\"height\":1000,\"step\":10,\"firstFromBottom\":100,\"lastFromBottom\":900,\"tiles\":[{\"name\":\"a\",\"height\":600},{\"name\":\"b\",\"height\":400}],\"centreTopToBottom\":[");
            for (int i = 0; i <= 100; i++) { text.Append(i == 0 ? "0.5" : ",0.5"); }
            text.Append("]}");
            return text.ToString();
        }

        [Test]
        public void Parse_ReadsSizeAndTiles_AndRejectsBadInput()
        {
            var path = LevelMapPath.Parse(Straight());
            Assert.That(path, Is.Not.Null);
            Assert.That(path.Width, Is.EqualTo(100));
            Assert.That(path.Height, Is.EqualTo(1000));
            Assert.That(path.TileHeights, Is.EqualTo(new[] { 600, 400 }));
            Assert.That(LevelMapPath.Parse(""), Is.Null);
            Assert.That(LevelMapPath.Parse("{\"width\":0}"), Is.Null, "thiếu dữ liệu thì bỏ, trở về đường sin cũ");
        }

        [Test]
        public void PointAt_SpacesPointsEvenlyBetweenFirstAndLast()
        {
            var path = LevelMapPath.Parse(Straight());
            var first = path.PointAt(0);
            var last = path.PointAt(1);
            Assert.That(first.y, Is.EqualTo(100).Within(.01f));
            Assert.That(last.y, Is.EqualTo(900).Within(.01f));
            Assert.That(first.x, Is.EqualTo(.5f).Within(.001f));
            const int count = 25;
            float gap = (last.y - first.y) / (count - 1);
            for (int i = 1; i < count; i++)
            {
                float step = path.PointAt(i / (count - 1f)).y - path.PointAt((i - 1) / (count - 1f)).y;
                Assert.That(step, Is.EqualTo(gap).Within(.5f), "khoảng cách giữa màn " + i + " và " + (i + 1));
            }
            Assert.That(path.PointAt(-3).y, Is.EqualTo(100).Within(.01f), "ngoài đầu thì kẹp ở đầu");
            Assert.That(path.PointAt(7).y, Is.EqualTo(900).Within(.01f), "ngoài cuối thì kẹp ở cuối");
        }

        [Test]
        public void ShippedPath_ClimbsFromBottomToTop_WithinThePage()
        {
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(AssetPath);
            Assert.That(asset, Is.Not.Null, "thiếu saga_path.json");
            var path = LevelMapPath.Parse(asset.text);
            Assert.That(path, Is.Not.Null);
            float previous = -1;
            for (int i = 0; i < 25; i++)
            {
                var point = path.PointAt(i / 24f);
                Assert.That(point.y, Is.GreaterThan(previous), "đi từ dưới lên, màn " + (i + 1));
                Assert.That(point.x, Is.InRange(.25f, .75f), "nút nằm trong dải đường, màn " + (i + 1));
                previous = point.y;
            }
            int total = 0;
            foreach (int height in path.TileHeights) { total += height; }
            Assert.That(total, Is.EqualTo(path.Height), "các tấm ảnh phủ vừa đủ chiều cao bản đồ");
        }
    }
}
