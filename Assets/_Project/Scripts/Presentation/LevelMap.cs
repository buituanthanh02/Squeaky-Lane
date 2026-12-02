using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    // 034: xếp các nút màn dọc con đường (màn 1 ở đáy, trên cùng đường khuất vào mây), đặt xe ở màn đang đứng và cuộn tới đó.
    public sealed class LevelMap : MonoBehaviour
    {
        [SerializeField] private ScrollRect scroll = null;
        [SerializeField] private LevelRoad road = null;
        [SerializeField, Tooltip("Xe đứng cạnh màn đang đứng.")] private RectTransform car = null;
        [SerializeField, FormerlySerializedAs("goal"), Tooltip("Dải mây che cuối đường (Image Sliced, viền dưới là phần bồng bềnh).")]
        private RectTransform clouds = null;
        [Header("Hình dáng đường (đơn vị Canvas)")]
        [SerializeField, Min(1), Tooltip("Khoảng cách dọc giữa hai màn.")] private float step = 215;
        [SerializeField, Tooltip("Đường uốn sang hai bên bấy nhiêu.")] private float amplitude = 235;
        [SerializeField, Min(.5f), Tooltip("Số màn cho nửa vòng uốn.")] private float halfPeriod = 2.4f;
        [SerializeField, Tooltip("Màn 1 cách đáy: chừa thanh tab.")] private float bottomPad = 470;
        [SerializeField, FormerlySerializedAs("goalGap"), Tooltip("Đường chạy tiếp quá màn cuối ít nhất bấy nhiêu, kéo tới chỗ về giữa kế tiếp.")]
        private float roadBeyond = 300;
        [SerializeField, Tooltip("Phần mây cuộn được ở trên đầu đường.")] private float topPad = 400;
        [Header("Mây cuối đường")]
        [SerializeField, Tooltip("Mép dưới ảnh mây cách màn cuối bấy nhiêu.")] private float cloudGap = 130;
        [SerializeField, Min(0), Tooltip("Mây vươn quá đỉnh nội dung để cuộn nảy không lộ nền.")] private float cloudReach = 500;
        [Header("Bản đồ vẽ sẵn (034-e)")]
        [SerializeField, Tooltip("saga_path.json: tâm đường trong ảnh bản đồ. Trống thì dùng đường uốn hình sin tự dựng như cũ.")] private TextAsset artPath = null;
        [SerializeField, Tooltip("Các tấm ảnh bản đồ, từ ĐÁY lên đỉnh; chiều cao lấy theo saga_path.json, bề ngang trải hết trang.")] private RectTransform[] artTiles = null;
        [Header("Xe và cuộn")]
        [SerializeField, Tooltip("Xe lệch ngang so với tâm màn đang đứng.")] private float carOffset = 278;
        [SerializeField, Range(0, 1), Tooltip("Màn đang đứng nằm ở độ cao này của khung nhìn (0 = đáy).")] private float focus = .42f;

        private readonly List<LevelNode> placed = new List<LevelNode>();
        private LevelMapPath art;
        private float artScale = 1, artWidth = 1;
        private int artCount;
        private int current = -1;
        private bool pending;
        private CanvasGroup page;
        private static readonly Vector3[] Corners = new Vector3[4];

        public int Current => current;
        public RectTransform Car => car;
        public RectTransform Clouds => clouds;

        // Tâm của màn thứ `index` (từ 0), tính từ giữa đáy nội dung.
        public Vector2 PointAt(float index)
        {
            if (art != null)
            {
                // Bản đồ vẽ sẵn: các màn cách đều theo chiều dài đường vẽ; x là lệch so với giữa trang.
                var p = art.PointAt(artCount > 1 ? index / (artCount - 1) : 0);
                return new Vector2((p.x - .5f) * artWidth, p.y * artScale);
            }

            return new Vector2(amplitude * Mathf.Sin(index * Mathf.PI / halfPeriod), bottomPad + index * step);
        }

        public void Arrange(IReadOnlyList<LevelNode> nodes)
        {
            placed.Clear();
            current = -1;
            ReadArt(nodes.Count);
            for (int i = 0; i < nodes.Count; i++)
            {
                if (nodes[i] == null) { return; }
                Stick(nodes[i].Rect, PointAt(i));
                placed.Add(nodes[i]);
            }

            if (art != null)
            {
                ArrangeArt();
                return;
            }

            // Đường về giữa ở các vị trí halfPeriod * n.
            float earliest = Mathf.Max(0, placed.Count - 1) + roadBeyond / step;
            float end = halfPeriod * Mathf.Ceil(earliest / halfPeriod);
            float finish = PointAt(end).y;
            var content = scroll.content;
            content.sizeDelta = new Vector2(content.sizeDelta.x, finish + topPad);
            float turn = Mathf.PI / (halfPeriod * step);
            road.SetCurve(amplitude, turn, bottomPad, 0, finish);
            // Mây trải ngang cả trang, từ trên màn cuối tới quá đỉnh nội dung.
            float bottom = PointAt(Mathf.Max(0, placed.Count - 1)).y + cloudGap;
            clouds.anchorMin = Vector2.zero;
            clouds.anchorMax = new Vector2(1, 0);
            clouds.pivot = new Vector2(.5f, 0);
            clouds.anchoredPosition = new Vector2(0, bottom);
            clouds.sizeDelta = new Vector2(clouds.sizeDelta.x, finish + topPad + cloudReach - bottom);
        }

        // 034-e: đọc đường vẽ sẵn (nếu có) và tính tỉ lệ từ bề ngang trang lúc chạy: trang rộng khác nhau theo máy.
        private void ReadArt(int count)
        {
            art = artPath != null ? LevelMapPath.Parse(artPath.text) : null;
            artCount = count;
            if (art == null) { return; }
            Canvas.ForceUpdateCanvases();
            float width = scroll.content.rect.width;
            if (width < 1) { width = ((RectTransform)scroll.transform).rect.width; }
            if (width < 1) { width = 1000; }
            artWidth = width;
            artScale = width / art.Width;
        }

        // Trải các tấm ảnh từ đáy lên, cao theo tỉ lệ ảnh; tắt đường sin; mây vẫn phủ cuối đường.
        private void ArrangeArt()
        {
            var content = scroll.content;
            float total = art.Height * artScale;
            content.sizeDelta = new Vector2(content.sizeDelta.x, total);
            float y = 0;
            for (int i = 0; artTiles != null && i < artTiles.Length && i < art.TileHeights.Length; i++)
            {
                var tile = artTiles[i];
                if (tile == null) { continue; }
                float height = art.TileHeights[i] * artScale;
                tile.anchorMin = Vector2.zero;
                tile.anchorMax = new Vector2(1, 0);
                tile.pivot = new Vector2(.5f, 0);
                tile.anchoredPosition = new Vector2(0, y);
                tile.sizeDelta = new Vector2(0, height);
                y += height;
            }

            road.SetCurve(0, 0, 0, 0, total);
            road.gameObject.SetActive(false);
            float bottom = PointAt(Mathf.Max(0, placed.Count - 1)).y + cloudGap;
            clouds.anchorMin = Vector2.zero;
            clouds.anchorMax = new Vector2(1, 0);
            clouds.pivot = new Vector2(.5f, 0);
            clouds.anchoredPosition = new Vector2(0, bottom);
            clouds.sizeDelta = new Vector2(clouds.sizeDelta.x, total + cloudReach - bottom);
        }

        // Đặt xe; màn đang đứng đổi thì hẹn cuộn tới đó lúc trang không hiện, để người đang xem không bị giật.
        public void Mark(int index)
        {
            if (index < 0 || index >= placed.Count) { return; }
            var point = PointAt(index);
            // Xe đứng phía rộng hơn của đường để không tràn mép màn hình.
            var beside = new Vector2(point.x + (point.x > 40 ? -carOffset : carOffset), point.y);
            Stick(car, beside);
            placed[index].Rect.SetAsLastSibling();
            car.SetAsLastSibling();
            if (index == current) { return; }
            bool first = current < 0;
            current = index;
            if (first) { Center(); }
            pending = true;
        }

        // Cuộn để màn đang đứng nằm trong tầm mắt.
        public void Center()
        {
            if (current < 0 || scroll == null) { return; }
            var view = scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
            float room = scroll.content.rect.height - view.rect.height;
            if (view.rect.height <= 0 || room <= 0) { return; }
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = Mathf.Clamp01((PointAt(current).y - view.rect.height * focus) / room);
        }

        private void LateUpdate()
        {
            if (!pending || !Hidden()) { return; }
            pending = false;
            Center();
        }

        // Trang đang tắt hoặc đã trượt hẳn ra ngoài màn hình.
        private bool Hidden()
        {
            if (page == null) { page = GetComponentInParent<CanvasGroup>(); }
            if (page != null && page.alpha <= 0) { return true; }
            ((RectTransform)scroll.transform).GetWorldCorners(Corners);
            return Corners[2].x <= 1 || Corners[0].x >= Screen.width - 1;
        }

        private static void Stick(RectTransform item, Vector2 position)
        {
            item.anchorMin = item.anchorMax = new Vector2(.5f, 0);
            item.anchoredPosition = position;
        }
    }
}
