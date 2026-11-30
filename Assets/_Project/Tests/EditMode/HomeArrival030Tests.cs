using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SqueakyLane.Game;
using SqueakyLane.Presentation;

namespace SqueakyLane.Tests.EditMode
{
    // 030: về trang chủ sau thắng — nút giữ số cũ tới khi màn che tan, thêm một nhịp, rồi mới phồng và đổi số.
    public sealed class HomeArrival030Tests
    {
        private GameObject root;

        [SetUp]
        public void SetUp() { root = new GameObject("pop test", typeof(RectTransform)); }

        [TearDown]
        public void TearDown() { Object.DestroyImmediate(root); }

        private PlayButtonPop MakePop()
        {
            var pop = root.AddComponent<PlayButtonPop>();
            var data = new SerializedObject(pop);
            data.FindProperty("buttonVisual").objectReferenceValue = root.transform;
            data.FindProperty("feel").objectReferenceValue = AssetDatabase.LoadAssetAtPath<FeelConfig>("Assets/_Project/Config/FeelConfig.asset");
            data.ApplyModifiedPropertiesWithoutUndo();
            return pop;
        }

        [Test]
        public void Pop_WaitsForTheCover_ThenHoldsTheOldNumber_ThenSwaps()
        {
            var pop = MakePop();
            bool swapped = false;
            pop.Play(0, 1, () => swapped = true, true);
            pop.Advance(5);
            Assert.That(swapped, Is.False, "màn che còn thì chưa chạy");
            Assert.That(root.transform.localScale.x, Is.EqualTo(1));

            pop.Release();
            pop.Advance(pop.LeadSeconds - .05f);
            Assert.That(swapped, Is.False);
            Assert.That(root.transform.localScale.x, Is.EqualTo(1).Within(.001f), "giữ nút cũ cho người xem kịp thấy");

            for (int i = 0; i < 70 && !swapped; i++) { pop.Advance(.02f); }
            Assert.That(swapped, Is.True);
            for (int i = 0; i < 100; i++) { pop.Advance(.02f); }
            Assert.That(pop.IsPlaying, Is.False);
            Assert.That(root.transform.localScale.x, Is.EqualTo(1));
        }

        [Test]
        public void Pop_CutShort_StillSwapsOnce()
        {
            var pop = MakePop();
            int swaps = 0;
            pop.Play(0, 1, () => swaps++, true);
            pop.Complete();
            pop.Complete();
            Assert.That(swaps, Is.EqualTo(1));
            Assert.That(pop.Waiting, Is.False);
        }
    }
}
