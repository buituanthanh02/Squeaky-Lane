using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SqueakyLane.Presentation
{
    // 040: bảng hiện khi bấm nút màn ở trang chủ — số màn, sao đã đạt, kỷ lục combo, ô chọn trước Đóng băng và nút Chơi.
    // Chỉ hiển thị và báo người bấm gì; việc trừ lượt, mua, vào màn do GameBootstrap làm.
    public sealed class LevelIntroDialog : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group = null;
        [SerializeField] private TMP_Text title = null, stars = null, record = null;
        [SerializeField, Tooltip("Cả cụm bổ trợ; ẩn ở màn không tính giờ.")] private GameObject boosterArea = null;
        [SerializeField] private Button freeze = null, play = null, close = null;
        [SerializeField] private Image freezeTile = null, freezeIcon = null, freezeCheck = null;
        [SerializeField] private TMP_Text freezeCount = null, freezeNote = null;
        [SerializeField] private Sprite tileOff = null, tileOn = null;

        public event Action FreezePressed, PlayPressed, ClosePressed;
        public bool IsOpen { get; private set; }
        public UiTheme Theme { get; set; }

        private void Awake()
        {
            freeze.onClick.AddListener(() => FreezePressed?.Invoke());
            play.onClick.AddListener(() => PlayPressed?.Invoke());
            close.onClick.AddListener(() => ClosePressed?.Invoke());
            Hide();
        }

        public string NumberPrefix { get; set; } = "";

        public void Show(int number, int earned, int bestCombo)
        {
            IsOpen = true;
            title.text = "Màn " + NumberPrefix + number;
            stars.text = Theme != null ? Theme.Stars(earned) : earned + "/3 sao";
            record.text = bestCombo > 0 ? "Kỷ lục: combo x" + bestCombo : "Chưa có kỷ lục";
            UiMotion.Set(group, true, Theme, false, true);
        }

        // visible = màn có đồng hồ. unlockLevel > 0 = chưa mở khóa.
        public void ShowFreeze(bool visible, int unlockLevel, int count, bool selected, Sprite icon)
        {
            boosterArea.SetActive(visible);
            if (!visible)
            {
                return;
            }

            bool locked = unlockLevel > 0;
            freeze.interactable = !locked;
            freezeIcon.sprite = icon;
            freezeIcon.color = locked ? new Color(1, 1, 1, .35f) : Color.white;
            freezeTile.sprite = selected ? tileOn : tileOff;
            freezeCheck.enabled = selected;
            freezeCount.text = locked ? "" : count < 0 ? "∞" : count == 0 ? "+" : count.ToString();
            freezeNote.text = locked ? "Mở ở màn " + unlockLevel : selected ? "Đã chọn Đóng băng" : "Chạm để dùng Đóng băng";
        }

        public void Hide()
        {
            IsOpen = false;
            UiMotion.Set(group, false, Theme);
        }
    }
}
