using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 030-h: thanh tab ở menu. Hộp chọn đi theo vị trí trang (kể cả lúc đang vuốt), lún xuống giữa đường rồi
    // nảy lên khi tới nơi; biểu tượng của tab đang chọn phóng to, nhấc lên và hiện chữ.
    // MenuPager gọi Show mỗi khi vị trí trang đổi; bố cục tĩnh do menu '030 UI/Apply Menu Bars' đặt.
    public sealed class TabBarView : MonoBehaviour
    {
        [SerializeField] private FeelConfig feel = null;
        [SerializeField, Tooltip("Hình hộp chọn, con của thanh; neo giữa mép trên.")] private Image box = null;
        [SerializeField, Tooltip("Hộp ở từng mức nhô, từ thấp tới cao.")] private Sprite[] boxSprites = Array.Empty<Sprite>();
        [SerializeField, Tooltip("Mức nhô tương ứng từng hình (1 = nhô đủ).")] private float[] boxRises = Array.Empty<float>();
        [SerializeField, Tooltip("Biểu tượng ba tab theo thứ tự trang.")] private RectTransform[] icons = Array.Empty<RectTransform>();
        [SerializeField, Tooltip("Chữ ba tab; chỉ hiện ở tab đang chọn.")] private TMP_Text[] captions = Array.Empty<TMP_Text>();
        [SerializeField, Tooltip("Vạch ngăn; mờ đi khi hộp tới gần.")] private Image[] dividers = Array.Empty<Image>();
        [Header("Bố cục (đơn vị Canvas)")]
        [SerializeField, Tooltip("Hai tab kề nhau cách nhau.")] private float spacing = 326;
        [SerializeField] private float iconSize = 143, chosenIconSize = 185;
        [SerializeField, Tooltip("Tâm biểu tượng so với tâm tab: lúc thường và lúc được chọn.")] private float iconY = -10, chosenIconY = 89;
        [SerializeField] private float captionY = -39;
        [SerializeField, Tooltip("Chữ trồi lên từ thấp hơn ngần này.")] private float captionDrop = 18;
        [SerializeField, Tooltip("Vạch cách tâm hộp dưới ngần này thì ẩn hẳn.")] private float dividerClear = 161;
        [SerializeField, Min(1), Tooltip("Qua thêm khoảng này thì vạch rõ lại.")] private float dividerFade = 46;

        // Còn cách trang đích dưới ngần này (tính theo trang) thì coi như đã tới.
        private const float Arrived = .04f;
        private float position = 1;
        private float popAge = float.MaxValue;
        private int pressed = -1;
        private bool moving;

        public bool Popping => feel != null && popAge < feel.TabPopSeconds;
        // Mức nhô hiện tại, để test đọc.
        public float Rise { get; private set; } = 1;

        // page: vị trí trang đang hiện, 0..2, có phần lẻ khi đang trượt hoặc vuốt.
        public void Show(float page)
        {
            position = page;
            bool away = Mathf.Abs(page - Mathf.Round(page)) > Arrived;
            if (moving && !away) { popAge = 0; }
            moving = away;
            Render();
        }

        public void Press(int tab, bool down)
        {
            if (down) { pressed = tab; }
            else if (pressed == tab) { pressed = -1; }
            else { return; }
            Render();
        }

        private void OnEnable() { Render(); }

        private void OnDisable()
        {
            pressed = -1;
            popAge = float.MaxValue;
            moving = false;
        }

        private void Update() { Advance(Time.unscaledDeltaTime); }

        public void Advance(float seconds)
        {
            if (!Popping) { return; }
            popAge += Mathf.Max(0, seconds);
            Render();
        }

        private void Render()
        {
            if (feel == null) { return; }
            float pop = Popping ? Mathf.Sin(Mathf.PI * popAge / feel.TabPopSeconds) : 0;
            // Giữa hai trang hộp lún nhiều nhất.
            float between = Mathf.Clamp(Mathf.Abs(position - Mathf.Round(position)), 0, .5f);
            Rise = 1 - feel.TabDip * Mathf.Sin(Mathf.PI * between) + feel.TabPopRise * pop;
            int last = icons.Length - 1;
            float boxX = (position - last * .5f) * spacing;
            if (box != null)
            {
                var sprite = Nearest(Rise);
                if (sprite != null) { box.sprite = sprite; }
                var rect = box.rectTransform;
                rect.anchoredPosition = new Vector2(boxX, rect.anchoredPosition.y);
            }

            int chosen = Mathf.Clamp(Mathf.RoundToInt(position), 0, Mathf.Max(0, last));
            for (int i = 0; i <= last; i++)
            {
                float weight = Mathf.SmoothStep(0, 1, 1 - Mathf.Abs(position - i));
                var icon = icons[i];
                if (icon != null)
                {
                    icon.sizeDelta = Vector2.one * Mathf.Lerp(iconSize, chosenIconSize, weight);
                    icon.anchoredPosition = new Vector2(icon.anchoredPosition.x, Mathf.Lerp(iconY, chosenIconY, weight));
                    float bounce = i == chosen ? 1 + feel.TabIconPop * pop : 1;
                    float held = i == pressed ? feel.TabPressScale : 1;
                    icon.localScale = Vector3.one * (bounce * held);
                }

                if (i < captions.Length && captions[i] != null)
                {
                    float seen = Mathf.Clamp01((weight - .35f) / .65f);
                    captions[i].alpha = seen;
                    var rect = captions[i].rectTransform;
                    rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, captionY - (1 - seen) * captionDrop);
                }
            }

            foreach (var line in dividers)
            {
                if (line == null) { continue; }
                Color tint = line.color;
                tint.a = Mathf.Clamp01((Mathf.Abs(line.rectTransform.anchoredPosition.x - boxX) - dividerClear) / dividerFade);
                line.color = tint;
            }
        }

        private Sprite Nearest(float rise)
        {
            int best = -1;
            float off = float.MaxValue;
            for (int i = 0; i < boxSprites.Length && i < boxRises.Length; i++)
            {
                float distance = Mathf.Abs(boxRises[i] - rise);
                if (distance < off)
                {
                    off = distance;
                    best = i;
                }
            }

            return best >= 0 ? boxSprites[best] : null;
        }
    }
}
