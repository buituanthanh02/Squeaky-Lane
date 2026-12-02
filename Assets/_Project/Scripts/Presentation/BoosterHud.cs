using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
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
        [Header("036 — Xem trước Hoàn tác")]
        [SerializeField, Tooltip("Nút xác nhận giữa màn, hiện cùng băng chữ lúc xem trước.")] private Button undoConfirm = null;

        private int shownSecond = -1;
        private bool frozen;
        // Lớp băng đầy đủ (viền, tuyết, thẻ đếm). Chưa dựng trong scene thì dùng lớp phủ đơn giản.
        private FrostView frostView;


        public event Action<BoosterKind> Pressed;
        public event Action AimCancelled;
        public event Action UndoConfirmed;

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

            if (undoConfirm != null)
            {
                undoConfirm.onClick.AddListener(() => UndoConfirmed?.Invoke());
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

        // 036: băng chữ + nút xác nhận của chế độ xem trước Hoàn tác.
        public void ShowUndoPreview(bool visible, string message)
        {
            ShowAim(visible, message);
            if (undoConfirm != null)
            {
                undoConfirm.gameObject.SetActive(visible);
            }
        }

        public void ShowAim(bool visible, string message)
        {
            if (!visible)
            {
                HideFocus();
                if (undoConfirm != null)
                {
                    undoConfirm.gameObject.SetActive(false);
                }
            }

            UnityObjects.Show(aim, visible);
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
                frostView.Tick(seconds, deltaTime);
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
