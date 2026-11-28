using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 029: lớp đóng băng giờ — viền băng phủ cả màn hình, tinh thể mọc ở bốn góc, mũ băng trên đồng hồ,
    // bông tuyết trôi và thẻ đếm ngược. Object được dựng sẵn (menu Editor); bông tuyết tạo một lần lúc chạy.
    // Số cảm giác nằm trong FeelConfig. Không chặn chạm.
    public sealed class FrostView : MonoBehaviour
    {
        [SerializeField, Tooltip("Mũ băng trên đồng hồ và thẻ đếm ngược (vẽ trên HUD).")] private CanvasGroup group = null;
        [SerializeField, Tooltip("Viền băng và tuyết (vẽ dưới các nút để không che chạm).")] private CanvasGroup back = null;
        [SerializeField, Tooltip("Khung phủ đúng cả màn hình (kể cả ngoài vùng an toàn).")] private RectTransform bleed = null;
        [SerializeField, Tooltip("Tinh thể bốn góc; chiều lật nằm trong localScale đã đặt.")] private RectTransform[] corners = Array.Empty<RectTransform>();
        [SerializeField, Tooltip("Nơi chứa bông tuyết (con của khung phủ).")] private RectTransform flakeLayer = null;
        [SerializeField, Tooltip("Hình bông tuyết lớn.")] private Sprite[] flakes = Array.Empty<Sprite>();
        [SerializeField, Tooltip("Đốm tuyết mềm.")] private Sprite dot = null;
        [SerializeField] private TMP_Text seconds = null;
        [SerializeField, Tooltip("Phần đầy của thanh thời gian: co bằng anchorMax.x.")] private RectTransform barFill = null;
        [SerializeField] private FeelConfig feel = null;

        private Flake[] pool;
        private Vector3[] cornerSigns;
        private float shown, grow, total, clock;
        private int shownSecond = -1;
        private System.Random random;

        private struct Flake
        {
            public RectTransform Rect;
            public Image Image;
            public float X, Y, Fall, Sway, Pace, Phase, Spin, Angle;
        }

        public float Shown => shown;

        public void Configure(CanvasGroup front, CanvasGroup behind, RectTransform screen, RectTransform[] cornerItems, RectTransform snow,
            Sprite[] flakeSprites, Sprite dotSprite, TMP_Text secondsText, RectTransform fill, FeelConfig config)
        {
            group = front;
            back = behind;
            bleed = screen;
            corners = cornerItems;
            flakeLayer = snow;
            flakes = flakeSprites;
            dot = dotSprite;
            seconds = secondsText;
            barFill = fill;
            feel = config;
            pool = null;
            cornerSigns = null;
            Clear();
        }

        private void Awake()
        {
            Clear();
        }

        public void Clear()
        {
            shown = grow = total = 0;
            shownSecond = -1;
            Fade(group, 0);
            Fade(back, 0);
        }

        private static void Fade(CanvasGroup target, float alpha)
        {
            if (target != null)
            {
                target.alpha = alpha;
                target.interactable = target.blocksRaycasts = false;
            }
        }

        // remaining = thời gian băng còn lại; 0 thì lớp băng tan dần.
        public void Tick(float remaining, float deltaTime)
        {
            if (group == null || feel == null)
            {
                return;
            }

            bool frozen = remaining > 0;
            if (!frozen && shown <= 0)
            {
                total = 0;
                return;
            }

            if (frozen && shown <= 0)
            {
                Begin();
            }

            shown = Mathf.MoveTowards(shown, frozen ? 1 : 0, deltaTime / Mathf.Max(.01f, feel.FrostFadeSeconds));
            grow = Mathf.MoveTowards(grow, 1, deltaTime / Mathf.Max(.01f, feel.FrostGrowSeconds));
            clock += deltaTime;
            total = Mathf.Max(total, remaining);
            Fade(group, shown);
            Fade(back, shown);
            PoseCorners();
            MoveFlakes(deltaTime);
            ShowTime(remaining);
        }

        private void Begin()
        {
            grow = 0;
            total = 0;
            shownSecond = -1;
            Fit();
            if (pool == null)
            {
                Build();
            }

            for (int i = 0; i < pool.Length; i++)
            {
                Spawn(ref pool[i], i, true);
            }
        }

        // Khung phủ khớp canvas gốc để viền băng nằm sát mép màn hình dù HUD bị thu vào vùng an toàn.
        private void Fit()
        {
            var canvas = GetComponentInParent<Canvas>();
            if (bleed == null || canvas == null)
            {
                return;
            }

            var root = (RectTransform)canvas.rootCanvas.transform;
            var parent = (RectTransform)bleed.parent;
            var world = new Vector3[4];
            root.GetWorldCorners(world);
            var low = parent.InverseTransformPoint(world[0]);
            var high = parent.InverseTransformPoint(world[2]);
            bleed.anchorMin = bleed.anchorMax = bleed.pivot = new Vector2(.5f, .5f);
            bleed.sizeDelta = new Vector2(high.x - low.x, high.y - low.y);
            bleed.localPosition = (low + high) * .5f;
        }

        private void PoseCorners()
        {
            if (cornerSigns == null)
            {
                cornerSigns = new Vector3[corners.Length];
                for (int i = 0; i < corners.Length; i++)
                {
                    var scale = corners[i].localScale;
                    cornerSigns[i] = new Vector3(Mathf.Sign(scale.x), Mathf.Sign(scale.y), 1);
                }
            }

            float eased = 1 - (1 - grow) * (1 - grow);
            float size = Mathf.Lerp(feel.FrostCornerStartScale, 1, eased);
            for (int i = 0; i < corners.Length; i++)
            {
                corners[i].localScale = new Vector3(cornerSigns[i].x * size, cornerSigns[i].y * size, 1);
            }
        }

        private void Build()
        {
            random = new System.Random(29);
            int count = flakeLayer != null ? feel.FrostFlakeCount : 0;
            pool = new Flake[count];
            for (int i = 0; i < count; i++)
            {
                var item = new GameObject("Tuyết", typeof(RectTransform), typeof(Image));
                item.layer = flakeLayer.gameObject.layer;
                var rect = (RectTransform)item.transform;
                rect.SetParent(flakeLayer, false);
                var image = item.GetComponent<Image>();
                image.raycastTarget = false;
                image.preserveAspect = true;
                pool[i] = new Flake { Rect = rect, Image = image };
            }
        }

        private float Between(float low, float high) => low + (float)random.NextDouble() * (high - low);

        // Hai phần ba là đốm nhỏ; bông lớn dạt về hai mép, vào giữa thì nhỏ và nhạt để không che xe.
        private void Spawn(ref Flake flake, int index, bool anywhere)
        {
            bool big = index % 3 == 0 && flakes.Length > 0;
            var area = flakeLayer.rect;
            float x = (float)random.NextDouble();
            if (big && random.NextDouble() < .65)
            {
                x = random.NextDouble() < .5 ? Between(0, .2f) : Between(.8f, 1);
            }

            float middle = 1 - Mathf.Clamp01((Mathf.Abs(x - .5f) - .22f) / .18f);
            var range = feel.FrostFlakeSize;
            float size = big ? Between(Mathf.Lerp(range.x, range.y, .4f), range.y) * Mathf.Lerp(1, .6f, middle)
                : Between(range.x * .35f, range.x * .8f);
            flake.X = (x - .5f) * area.width;
            flake.Y = anywhere ? Between(-.5f, .5f) * area.height : area.height * .5f + size;
            flake.Fall = Between(feel.FrostFlakeFall.x, feel.FrostFlakeFall.y) * (big ? 1 : .7f);
            flake.Sway = Between(.3f, 1) * feel.FrostFlakeSway;
            flake.Pace = Between(.6f, 1.6f);
            flake.Phase = Between(0, 6.28f);
            flake.Spin = big ? Between(-1, 1) * feel.FrostFlakeSpin : 0;
            flake.Angle = Between(0, 360);
            flake.Image.sprite = big || dot == null ? flakes[index / 3 % flakes.Length] : dot;
            flake.Image.color = new Color(1, 1, 1, Mathf.Lerp(Between(.75f, 1), feel.FrostCenterAlpha, middle));
            flake.Rect.sizeDelta = new Vector2(size, size);
        }

        private void MoveFlakes(float deltaTime)
        {
            if (pool == null)
            {
                return;
            }

            float bottom = -flakeLayer.rect.height * .5f;
            for (int i = 0; i < pool.Length; i++)
            {
                var flake = pool[i];
                flake.Y -= flake.Fall * deltaTime;
                flake.Angle += flake.Spin * deltaTime;
                if (flake.Y < bottom - flake.Rect.sizeDelta.y)
                {
                    Spawn(ref flake, i, false);
                }

                flake.Rect.anchoredPosition = new Vector2(flake.X + Mathf.Sin(clock * flake.Pace + flake.Phase) * flake.Sway, flake.Y);
                flake.Rect.localRotation = Quaternion.Euler(0, 0, flake.Angle);
                pool[i] = flake;
            }
        }

        private void ShowTime(float remaining)
        {
            int second = Mathf.CeilToInt(remaining);
            if (seconds != null && second != shownSecond && second > 0)
            {
                shownSecond = second;
                seconds.text = second + "s";
            }

            if (barFill != null)
            {
                barFill.anchorMax = new Vector2(total > 0 ? Mathf.Clamp01(remaining / total) : 0, 1);
            }
        }
    }
}
