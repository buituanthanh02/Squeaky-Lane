using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    // 028: ba trang của main menu nằm cạnh nhau (Chọn màn | Trang chủ | Cài đặt). Bấm tab hoặc vuốt ngang thì trượt sang.
    // Bố cục vẫn nằm trong scene: mỗi phần tử giữ chỗ đã đặt, code chỉ cộng thêm độ lệch ngang theo trang.
    // Thanh tab đứng yên. 030-h: có TabBarView thì nó vẽ ô đang chọn theo vị trí trang; không có thì ô đang chọn
    // mượn đúng kiểu dáng của tab "Trang chủ" đã dựng sẵn.
    public sealed class MenuPager : MonoBehaviour
    {
        public const int Levels = 0, Home = 1, Settings = 2, Count = 3;

        [Serializable]
        public sealed class Page
        {
            [Tooltip("Các phần tử trượt cùng trang này.")] public RectTransform[] items = new RectTransform[0];
        }

        [SerializeField] private Page[] pages = new Page[Count];
        [SerializeField, Tooltip("Ba tab theo thứ tự trang. Tab giữa đang mang kiểu 'được chọn' trong scene.")] private RectTransform[] tabs = new RectTransform[Count];
        [SerializeField, Tooltip("030-h: thanh tab động. Menu '030 UI/Apply Menu Bars' gán.")] private TabBarView tabBar = null;
        [SerializeField, Tooltip("Khoảng hở giữa hai trang, để tranh nền tràn mép không lộ sang trang bên.")] private float gap = 90;
        [SerializeField, Tooltip("Thời gian trượt mềm tới trang, giây.")] private float slideSeconds = .11f;
        [SerializeField, Range(.05f, .5f), Tooltip("Kéo quá phần này của bề rộng thì sang trang.")] private float turnFraction = .2f;
        [SerializeField, Tooltip("Vuốt nhanh hơn (bề rộng/giây) thì sang trang dù kéo ngắn.")] private float flickSpeed = .9f;

        private struct Look
        {
            public Sprite Back;
            public Color Tint;
            public float Y, IconY, CaptionY, FontSize, IconScale;
            public Vector2 Size;
        }

        private Vector2[][] home;
        private Vector2[] iconSizes;
        private Look selected, normal;
        private float position, velocity, dragged;
        private bool dragging, ready;

        public int Current { get; private set; } = Home;
        public float Position => position;
        public bool Dragging => dragging;
        public event Action<int> PageChanged;

        private float Width => Mathf.Max(1, ((RectTransform)transform).rect.width);

        // Nhớ chỗ đặt trong Scene một lần, trước khi dời.
        private void Capture()
        {
            if (ready) { return; }
            ready = true;
            home = new Vector2[pages.Length][];
            for (int p = 0; p < pages.Length; p++)
            {
                home[p] = new Vector2[pages[p].items.Length];
                for (int i = 0; i < home[p].Length; i++) { home[p][i] = pages[p].items[i] != null ? pages[p].items[i].anchoredPosition : Vector2.zero; }
            }

            iconSizes = new Vector2[tabs.Length];
            if (tabs.Length == Count && tabs[Levels] != null && tabs[Home] != null)
            {
                selected = Read(tabs[Home]);
                normal = Read(tabs[Levels]);
                float scale = normal.IconScale > 0 ? selected.IconScale / normal.IconScale : 1;
                for (int i = 0; i < tabs.Length; i++)
                {
                    var icon = Icon(tabs[i]);
                    // Cỡ biểu tượng khi không được chọn; tab Trang chủ đang được chọn nên chia lại tỉ lệ.
                    iconSizes[i] = icon == null ? Vector2.zero : i == Home ? icon.sizeDelta / scale : icon.sizeDelta;
                }

                selected.IconScale = scale;
            }

            position = Current;
        }

        public void Go(int page, bool instant = false)
        {
            Capture();
            page = Mathf.Clamp(page, 0, Count - 1);
            bool changed = page != Current;
            Current = page;
            dragging = false;
            if (instant)
            {
                position = page;
                velocity = 0;
            }

            Dress();
            Apply();
            if (changed) { PageChanged?.Invoke(page); }
        }

        public void BeginDrag()
        {
            Capture();
            dragging = true;
            dragged = 0;
            velocity = 0;
        }

        // `pixels` theo đơn vị Canvas; kéo sang trái (âm) là đi tới trang bên phải.
        public void Drag(float pixels)
        {
            if (!dragging) { return; }
            dragged += pixels;
            // Quá hai đầu thì chỉ nhích nhẹ để báo hết trang.
            position = Mathf.Clamp(Current - dragged / Width, -.12f, Count - 1 + .12f);
            Apply();
        }

        public void EndDrag(float pixelsPerSecond)
        {
            if (!dragging) { return; }
            dragging = false;
            Go(Settle(Current, position, -pixelsPerSecond / Width, turnFraction, flickSpeed));
        }

        // Trang sẽ dừng lại: kéo đủ xa hoặc vuốt đủ nhanh thì sang trang kề, mỗi lần một trang.
        public static int Settle(int page, float position, float speed, float fraction, float flick)
        {
            float moved = position - page;
            int step = 0;
            if (Mathf.Abs(speed) >= flick) { step = speed > 0 ? 1 : -1; }
            else if (Mathf.Abs(moved) >= fraction) { step = moved > 0 ? 1 : -1; }
            return Mathf.Clamp(page + step, 0, Count - 1);
        }

        private void Update()
        {
            if (!ready || dragging || position == Current) { return; }
            Advance(Time.unscaledDeltaTime);
        }

        public void Advance(float seconds)
        {
            Capture();
            position = Mathf.SmoothDamp(position, Current, ref velocity, slideSeconds, Mathf.Infinity, Mathf.Min(seconds, .05f));
            if (Mathf.Abs(position - Current) < .001f) { position = Current; velocity = 0; }
            Apply();
        }

        private void Apply()
        {
            float span = Width + gap;
            for (int p = 0; p < pages.Length; p++)
            {
                var offset = new Vector2((p - position) * span, 0);
                for (int i = 0; i < pages[p].items.Length; i++)
                {
                    if (pages[p].items[i] != null) { pages[p].items[i].anchoredPosition = home[p][i] + offset; }
                }
            }

            if (tabBar != null) { tabBar.Show(position); }
        }

        private static RectTransform Icon(RectTransform tab) => tab != null ? tab.Find("016 Icon") as RectTransform : null;

        private static Look Read(RectTransform tab)
        {
            var back = tab.GetComponent<Image>();
            var icon = Icon(tab);
            var caption = tab.Find("016 Caption") as RectTransform;
            var text = caption != null ? caption.GetComponent<TMP_Text>() : null;
            return new Look
            {
                Back = back != null ? back.sprite : null,
                Tint = back != null ? back.color : Color.white,
                Y = tab.anchoredPosition.y,
                Size = tab.sizeDelta,
                IconY = icon != null ? icon.anchoredPosition.y : 0,
                IconScale = icon != null ? icon.sizeDelta.y : 0,
                CaptionY = caption != null ? caption.anchoredPosition.y : 0,
                FontSize = text != null ? text.fontSize : 0,
            };
        }

        private void Dress()
        {
            if (tabBar != null || tabs.Length != Count || tabs[Levels] == null || tabs[Home] == null) { return; }
            for (int i = 0; i < tabs.Length; i++)
            {
                var tab = tabs[i];
                if (tab == null) { continue; }
                bool on = i == Current;
                var look = on ? selected : normal;
                var back = tab.GetComponent<Image>();
                if (back != null) { back.sprite = look.Back; back.color = look.Tint; }
                tab.anchoredPosition = new Vector2(tab.anchoredPosition.x, look.Y);
                tab.sizeDelta = look.Size;
                var icon = Icon(tab);
                if (icon != null)
                {
                    icon.anchoredPosition = new Vector2(icon.anchoredPosition.x, look.IconY);
                    icon.sizeDelta = iconSizes[i] * (on ? selected.IconScale : 1);
                }

                var caption = tab.Find("016 Caption") as RectTransform;
                if (caption == null) { continue; }
                caption.anchoredPosition = new Vector2(caption.anchoredPosition.x, look.CaptionY);
                var text = caption.GetComponent<TMP_Text>();
                if (text != null && look.FontSize > 0) { text.fontSize = look.FontSize; }
            }
        }
    }
}
