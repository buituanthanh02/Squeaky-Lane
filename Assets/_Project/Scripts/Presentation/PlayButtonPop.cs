using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 030-g: nút màn biến sang nút mới sau khi thắng: co, phồng kèm viền vàng, lớp trắng và bọt xà phòng trùm
    // kín, đổi hình và số bên dưới, bọt vỡ thành bong bóng và sao. Mốc thời gian ở FeelConfig (PlayPop).
    public sealed class PlayButtonPop : MonoBehaviour
    {
        [SerializeField] private FeelConfig feel = null;
        [SerializeField, Tooltip("RectTransform của 016 PlayButton, pivot ở giữa.")]
        private RectTransform buttonVisual;
        [SerializeField, FormerlySerializedAs("glow"), Tooltip("Quầng vàng sau nút, raycast tắt.")]
        private Image halo;
        [SerializeField, Tooltip("Viền sáng đè lên mép nút, con của nút.")]
        private Image rim;
        [SerializeField, FormerlySerializedAs("flash"), Tooltip("Bản trắng theo dáng nút, đặt trên cả chữ.")]
        private Image white;
        [SerializeField, Tooltip("Quầng tối mềm sau nút.")]
        private Image shade;
        [SerializeField, Tooltip("Lưới bọt và sao, nằm trên thanh tab.")]
        private PlayBurstGraphic burst;
        [Header("Hình theo độ khó: Thường, Khó, Siêu khó")]
        [SerializeField] private Sprite[] haloSprites = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] rimSprites = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] whiteSprites = Array.Empty<Sprite>();

        private Action pendingSwap;
        private Vector3 buttonStart, haloStart;
        private Vector2 haloPlace;
        private float age;
        private int nextLook;
        private bool swapped;

        public bool IsPlaying { get; private set; }
        // Đang chờ trang chủ hiện ra (màn đang tải còn che): chưa chạy nhịp nào.
        public bool Waiting { get; private set; }
        public PlayPopFeel Settings => feel != null ? feel.PlayPop : null;
        public float LeadSeconds => feel != null ? feel.PlayPop.LeadSeconds : 0;
        public RectTransform Button => buttonVisual;

        public void Release() { Waiting = false; }

        // from, to: độ khó của nút cũ và nút mới (0 Thường, 1 Khó, 2 Siêu khó).
        public void Play(int from, int to, Action onSwap, bool wait = false)
        {
            Complete();
            if (!isActiveAndEnabled || buttonVisual == null || feel == null)
            {
                onSwap?.Invoke();
                return;
            }

            buttonStart = buttonVisual.localScale;
            if (halo != null)
            {
                haloStart = halo.rectTransform.localScale;
                haloPlace = halo.rectTransform.anchoredPosition;
            }

            Dress(halo, haloSprites, from);
            Dress(rim, rimSprites, from);
            Dress(white, whiteSprites, from);
            // Huy hiệu của màn Khó nhô khỏi thân nút, bọt phải trùm cả chỗ đó.
            if (burst != null) { burst.Prepare(feel.PlayPop, from > 0 || to > 0); }
            nextLook = to;
            pendingSwap = onSwap;
            swapped = false;
            age = -feel.PlayPop.LeadSeconds;
            IsPlaying = true;
            Waiting = wait;
            Advance(0f);
        }

        private void Awake()
        {
            HideEffects();
        }

        private void Update()
        {
            Advance(Time.unscaledDeltaTime);
        }

        private void OnDisable()
        {
            Complete();
        }

        public void Advance(float seconds)
        {
            if (!IsPlaying || Waiting) { return; }

            PlayPopFeel pop = feel.PlayPop;
            age += Mathf.Max(0f, seconds);
            if (age >= pop.TotalSeconds)
            {
                Complete();
                return;
            }

            if (!swapped && age >= pop.SwapSeconds)
            {
                swapped = true;
                Dress(white, whiteSprites, nextLook);
                InvokeSwap();
            }

            bool started = age > 0f;
            float scale = started ? pop.Scale.Evaluate(age) : 1f;
            buttonVisual.localScale = buttonStart * scale;
            float glow = started && !swapped ? pop.Glow.Evaluate(age) : 0f;
            if (halo != null)
            {
                // Quầng nằm sau nút nên không phải con của nút: tự phóng theo.
                halo.rectTransform.localScale = haloStart * scale;
                halo.rectTransform.anchoredPosition = haloPlace * scale;
            }

            SetAlpha(halo, glow);
            SetAlpha(rim, glow);
            SetAlpha(white, started ? pop.White.Evaluate(age) : 0f);
            SetAlpha(shade, started ? pop.Shade.Evaluate(age) : 0f);
            if (burst != null) { burst.Show(Mathf.Max(0f, age)); }
        }

        // Rời trang hoặc thay lượt: áp đổi số còn chờ đúng một lần rồi dọn hình.
        public void Complete()
        {
            if (!IsPlaying) { return; }

            IsPlaying = false;
            Waiting = false;
            if (buttonVisual != null) { buttonVisual.localScale = buttonStart; }
            if (halo != null)
            {
                halo.rectTransform.localScale = haloStart;
                halo.rectTransform.anchoredPosition = haloPlace;
            }

            HideEffects();
            InvokeSwap();
        }

        private void InvokeSwap()
        {
            Action swap = pendingSwap;
            pendingSwap = null;
            swap?.Invoke();
        }

        private void HideEffects()
        {
            SetAlpha(halo, 0f);
            SetAlpha(rim, 0f);
            SetAlpha(white, 0f);
            SetAlpha(shade, 0f);
            if (burst != null) { burst.Clear(); }
        }

        private static void Dress(Image target, Sprite[] sprites, int look)
        {
            if (target != null && look >= 0 && look < sprites.Length && sprites[look] != null) { target.sprite = sprites[look]; }
        }

        private static void SetAlpha(Image image, float alpha)
        {
            if (image == null) { return; }

            Color tint = image.color;
            tint.a = alpha;
            image.color = tint;
            image.enabled = alpha > 0f;
        }
    }
}
