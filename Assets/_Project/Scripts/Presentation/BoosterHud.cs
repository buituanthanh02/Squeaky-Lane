using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 029: ba ô booster có số lượt, băng "chọn xe" của Xe cẩu và lớp phủ băng giá khi đóng băng giờ.
    // Object dựng sẵn và gán trong Play.unity.
    public sealed class BoosterHud : MonoBehaviour
    {
        [SerializeField] private BoosterSlot[] slots = Array.Empty<BoosterSlot>();
        [Header("Chọn xe để cẩu")]
        [SerializeField] private CanvasGroup aim = null;
        [SerializeField] private TMP_Text aimText = null;
        [SerializeField] private Button aimCancel = null;
        [Header("Đóng băng giờ")]
        [SerializeField] private CanvasGroup frost = null;
        [SerializeField] private TMP_Text frostText = null;
        [SerializeField, Min(.01f)] private float frostFadeSeconds = .35f;
        [Header("036 — Tia sáng từ ô booster tới thứ nó tác động")]
        [SerializeField] private BoosterBeam beam = null;
        [Header("036 — Khung sáng chọn xe")]
        [SerializeField] private AimFocusView focus = null;
        [Header("036 — Xem trước booster (Đóng băng, Giải hộ, Hoàn tác)")]
        [SerializeField, FormerlySerializedAs("undoConfirm"), Tooltip("Nút xác nhận giữa màn, hiện cùng bảng giới thiệu lúc xem trước. Bấm mới dùng booster.")] private Button confirm = null;
        [SerializeField, Tooltip("Bảng giới thiệu: biểu tượng, tên và một dòng nói booster làm gì.")] private CanvasGroup previewInfo = null;
        [SerializeField] private Image previewIcon = null;
        [SerializeField] private TMP_Text previewTitle = null, previewText = null;
        [SerializeField, Tooltip("Hình X thay biểu tượng của ô booster đang xem trước; chạm vào ô là hủy.")] private Sprite cancelIcon = null;
        [SerializeField, Tooltip("Biểu tượng Hoàn tác (nút Hoàn tác không phải ô booster nên không tự lấy được).")] private Sprite undoIcon = null;

        private int shownSecond = -1;
        private bool frozen;
        // Lớp băng đầy đủ (viền, tuyết, thẻ đếm). Chưa dựng trong scene thì dùng lớp phủ đơn giản.
        private FrostView frostView;
        private WandShow wand;
        private FreezeLoadShow load;
        // 036: nút đang được xem trước (phình lên) và nhãn nút xác nhận.
        private RectTransform highlighted;
        private Image highlightedIcon;
        private Sprite highlightedSprite;
        private TMP_Text confirmLabel;
        // 036: thứ tự các con của Playing trước khi đẩy lớp tối lên trên; trả lại khi thoát xem trước.
        private readonly List<Transform> savedOrder = new List<Transform>(24);

        public event Action<BoosterKind> Pressed;
        public event Action AimCancelled;
        public event Action Confirmed;
        public Sprite UndoIcon => undoIcon;

        private void Awake()
        {
            foreach (var slot in slots)
            {
                if (slot != null)
                {
                    slot.Pressed += Press;
                }
            }

            if (aimCancel != null)
            {
                aimCancel.onClick.AddListener(() => AimCancelled?.Invoke());
            }

            if (confirm != null)
            {
                confirm.onClick.AddListener(() => Confirmed?.Invoke());
                confirmLabel = confirm.GetComponentInChildren<TMP_Text>(true);
            }

            ShowAim(false, null);
            if (frost != null)
            {
                frostView = frost.GetComponent<FrostView>();
            }

            ClearFrost();
        }

        public BoosterSlot Slot(BoosterKind kind)
        {
            foreach (var slot in slots)
            {
                if (slot != null && slot.Kind == kind)
                {
                    return slot;
                }
            }

            return null;
        }

        // 036: tia bay từ ô của booster tới target (đồng hồ). Chưa dựng tia trong scene thì bỏ qua.
        public void PlayBeam(BoosterKind kind, RectTransform target)
        {
            var slot = Slot(kind);
            if (beam != null && slot != null)
            {
                beam.Play(slot.Rect, target);
            }
        }

        // 040: Đóng băng chọn trước bay vào ô rồi gọi onArrive. Không dựng được thì gọi ngay.
        public void PlayFreezeLoad(Func<bool> running, Action<LoadStage> onStage, Action onArrive)
        {
            var slot = Slot(BoosterKind.Freeze);
            if (beam == null || beam.Feel == null || slot == null || slot.Icon == null)
            {
                onArrive();
                return;
            }

            if (load == null)
            {
                load = FreezeLoadShow.Create((RectTransform)beam.transform, beam.Feel);
            }

            load.Play(slot.Icon, slot.Rect, running, onStage, onArrive);
        }

        public bool FreezeLoading => load != null && load.IsPlaying;

        public void StopFreezeLoad()
        {
            if (load != null)
            {
                load.Stop();
            }
        }

        // 040: gậy phép của Giải hộ, dựng lúc chạy cạnh tia booster. Chưa có ảnh thì trả null (xe chạy ngay).
        public WandShow PlayWand(Vector2 screenPoint, System.Func<bool> running)
        {
            var slot = Slot(BoosterKind.Solve);
            if (beam == null || slot == null)
            {
                return null;
            }

            if (wand == null)
            {
                wand = WandShow.Create((RectTransform)beam.transform, beam.Feel);
            }

            return wand != null && wand.Play(slot.Rect, screenPoint, running) ? wand : null;
        }

        public void StopWand()
        {
            if (wand != null)
            {
                wand.Stop();
            }
        }

        // 036: lớp tối và khung sáng quanh các xe được chọn (pixel màn hình). Chưa dựng trong scene thì bỏ qua.
        public void ShowFocus(List<Rect> screenRects)
        {
            if (focus != null)
            {
                focus.Show(screenRects);
            }
        }

        public void HideFocus()
        {
            if (focus != null)
            {
                focus.Hide();
            }
        }

        // 036: bảng giới thiệu + nút xác nhận của chế độ xem trước. Booster chỉ được dùng khi bấm nút này.
        public void ShowPreview(Sprite icon, string title, string text, Color titleColor, string confirmText, RectTransform selected, float selectedScale, RectTransform clock)
        {
            if (previewIcon != null)
            {
                previewIcon.sprite = icon;
                previewIcon.enabled = icon != null;
            }

            if (previewTitle != null)
            {
                previewTitle.text = title;
                previewTitle.color = titleColor;
            }

            if (previewText != null)
            {
                previewText.text = text;
            }

            UiMotion.Set(previewInfo, true, Theme);
            if (confirmLabel != null)
            {
                confirmLabel.text = confirmText;
            }

            if (confirm != null)
            {
                bool fresh = !confirm.gameObject.activeSelf;
                confirm.gameObject.SetActive(true);
                if (fresh && Application.isPlaying && Theme != null)
                {
                    var pop = confirm.GetComponent<DialogPop>();
                    if (pop == null) { pop = confirm.gameObject.AddComponent<DialogPop>(); }
                    pop.Play(Theme.DialogPopSeconds, Theme.DialogPopFrom, Theme.DialogPopOver);
                }
            }

            bool changed = selected != highlighted;
            Highlight(selected, selectedScale);
            Spotlight(selected, clock);
            // 038: ô vừa chọn phình lên dần (nảy sau khi lớp tối đã đo xong vị trí).
            if (changed && selected != null && selectedScale > 0 && Application.isPlaying && Theme != null)
            {
                var pop = selected.GetComponent<DialogPop>();
                if (pop == null) { pop = selected.gameObject.AddComponent<DialogPop>(); }
                pop.Play(Theme.DialogPopSeconds, 1 / selectedScale, 1.04f);
            }
        }

        // 036: đẩy lớp tối lên trên các nút HUD, rồi kéo ô vừa chọn, đồng hồ, bảng giới thiệu và nút xác nhận lên trên nó.
        // Nhờ vậy chỉ những thứ đó sáng (đồng hồ luôn sáng vì giờ là thứ người chơi cần theo dõi), xu, màn, bánh răng và các ô khác tối đi.
        private void Spotlight(RectTransform selected, RectTransform clock)
        {
            RestoreOrder();
            if (focus == null)
            {
                return;
            }

            for (int i = 0; i < transform.childCount; i++)
            {
                savedOrder.Add(transform.GetChild(i));
            }

            focus.transform.SetAsLastSibling();
            Raise(clock);
            Raise(selected);
            Raise(previewInfo != null ? previewInfo.transform : null);
            Raise(confirm != null ? confirm.transform : null);
        }

        // Kéo phần tử con trực tiếp của Playing chứa target lên trên cùng.
        private void Raise(Transform target)
        {
            while (target != null && target.parent != transform)
            {
                target = target.parent;
            }

            if (target != null)
            {
                target.SetAsLastSibling();
            }
        }

        private void RestoreOrder()
        {
            for (int i = 0; i < savedOrder.Count; i++)
            {
                if (savedOrder[i] != null)
                {
                    savedOrder[i].SetSiblingIndex(i);
                }
            }

            savedOrder.Clear();
        }

        // 036: ô booster đang xem trước phình lên và biểu tượng của nó đổi thành dấu X (chạm vào là hủy), để người chơi biết mình vừa chọn ô nào
        // và cách thoát. null = trả mọi nút về như cũ.
        public void Highlight(RectTransform target, float scale)
        {
            if (highlighted != null)
            {
                var pop = highlighted.GetComponent<DialogPop>();
                if (pop != null) { pop.Stop(); }
                highlighted.localScale = Vector3.one;
                if (highlightedIcon != null)
                {
                    highlightedIcon.sprite = highlightedSprite;
                }
            }

            highlighted = target;
            highlightedIcon = null;
            if (highlighted == null)
            {
                return;
            }

            highlighted.localScale = Vector3.one * scale;
            var icon = highlighted.Find("013 ButtonVisual/013 Icon");
            highlightedIcon = icon != null ? icon.GetComponent<Image>() : null;
            if (highlightedIcon != null && cancelIcon != null)
            {
                highlightedSprite = highlightedIcon.sprite;
                highlightedIcon.sprite = cancelIcon;
            }
        }

        // Hình chữ nhật (pixel màn hình) bao cả con của một phần tử HUD; canvas là Screen Space Overlay nên tọa độ thế giới chính là pixel.
        public static Rect ScreenRect(RectTransform target)
        {
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(target);
            var low = target.TransformPoint(bounds.min);
            var high = target.TransformPoint(bounds.max);
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        // 038: như BoosterDialogs.Theme.
        public UiTheme Theme { get; set; }

        public void ShowAim(bool visible, string message)
        {
            if (!visible)
            {
                HideFocus();
                RestoreOrder();
                UiMotion.Set(previewInfo, false, Theme);
                Highlight(null, 1);
                if (confirm != null)
                {
                    confirm.gameObject.SetActive(false);
                }
            }

            UiMotion.Set(aim, visible, Theme);
            if (visible && aimText != null)
            {
                aimText.text = message;
            }
        }

        // seconds = thời gian băng còn lại; 0 thì lớp phủ tan dần.
        public void TickFrost(float seconds, float deltaTime)
        {
            if (frostView != null)
            {
                // 040: băng quanh viền chỉ nở ra sau khi pháo hoa nổ; đang phủ sẵn (dùng chồng) thì giữ nguyên.
                bool waiting = beam != null && beam.FireworkInFlight && !frostView.IsShowing;
                frostView.Tick(waiting ? 0 : seconds, deltaTime);
                return;
            }

            if (frost == null)
            {
                return;
            }

            frozen = seconds > 0;
            frost.alpha = Mathf.MoveTowards(frost.alpha, frozen ? 1 : 0, deltaTime / frostFadeSeconds);
            int second = Mathf.CeilToInt(seconds);
            if (frostText != null && second != shownSecond)
            {
                shownSecond = second;
                frostText.text = second > 0 ? second + "s" : "";
            }
        }

        public void ClearFrost()
        {
            if (frostView != null)
            {
                frostView.Clear();
            }

            if (frost == null)
            {
                return;
            }

            frozen = false;
            shownSecond = -1;
            frost.alpha = 0;
            frost.interactable = frost.blocksRaycasts = false;
            if (frostText != null)
            {
                frostText.text = "";
            }
        }

        private void Press(BoosterKind kind) => Pressed?.Invoke(kind);
    }
}
