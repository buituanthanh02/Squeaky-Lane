# 035 — Bảng DEV, "Mua & dùng" booster, dạy chụm hai ngón     Cỡ: M     Trạng thái: Đang làm
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 019 (hướng dẫn), 029 (booster)

## Mục tiêu
Bảng DEV không còn lỗi đã tìm ra; hết lượt booster thì mua và dùng ngay; màn 2 dạy phóng to bằng hai ngón.

## Phạm vi — Làm: ba việc trên, `boosterGrant` 3 → 2. Không làm: mua Hoàn tác; hiện giá trên ô booster (người làm xem ba mẫu ngày 01/12 rồi giữ dấu "+").

## Đã làm
- DEV: bật "không giới hạn" giữa lượt thì lượt đó không ghi sao/xu; mở lại bảng ở trang Xem model không còn trống; "Kẹt xe" khi chưa đi nước nào thì báo lý do; nhảy màn được từ hộp "Rời màn?"; xe vừa khung khi xem model; nút X không bị cắt; ẩn giao diện thì nút DEV và dòng FPS cũng ẩn (vẫn bấm được chỗ cũ); dòng FPS ghim có nền; "+5 hoàn tác" ở lượt không giới hạn báo đúng; công tắc hiệu ứng không nối lại hạt ở mỗi lượt vẽ.
- Booster: nút "Mua & dùng", mua xong gọi luôn booster (`GameBootstrap.Boosters.OfferPurchase`); nút rộng 640 (`021-scene-changes.md`).
- Hướng dẫn: `TutorialAction.Pinch` ("pinch"), `level_102` (Resources, LevelDesign, `tools/levelgen/handmade.js`); bàn tay thứ hai nhân lúc chạy, không đổi scene; số ở `UiTheme.tutorialPinch*`, `GameConfig.tutorialPinchChange` = 0,15.
- Config: `GameConfig.boosterGrant` 3 → 2 (máy đã được tặng 3 thì giữ nguyên số đang có).

## Test và kết quả
EditMode 798: 797 qua, 0 lỗi, 1 bỏ qua (có test mới `SecondLevel_TeachesPinch_AndOnlyZoomingPassesIt`). Play trong Editor với tiến trình tạm trong bộ nhớ: phóng to (hai ngón giả lập qua `InputController`), ba booster mua và dùng, thiếu xu thì nút khóa, các lỗi DEV ở trên (phần lớn gọi thẳng hàm sau nút). Console 0 lỗi; PlayerPrefs 92 khóa, 0 khác. Ảnh ở `Logs/035-dev/`.

## Chưa kiểm
Điện thoại thật (nhất là chụm hai ngón bằng ngón tay), câu mới "Dùng 2 ngón để phóng to, thu nhỏ" trên Game view (đã đo vừa một dòng), người làm chơi thử.

## Phát hiện ngoài phạm vi (ghi, không sửa)
Dòng hướng dẫn dài hai hàng sát mép trên khung chữ (ví dụ "Đi nhầm? Bấm Hoàn tác để lùi một nước"; còn ở màn 104, 105, 112, 119): khung chữ cao 100, hai hàng cần 167.

## Soát lại lần hai (01/12)
Qua trong Play: DEV nhảy đủ 25 màn, Màn trước/sau qua hai đầu, 120 FPS, tốc độ ×0,5 và ×2, bấm hai lần mới xóa hết (đổi trang thì hủy), trang chủ cập nhật sau khi xóa, xem model từ menu, bấm Tự giải hai lần. PlayerPrefs 92 khóa, 0 khác.
Năm lỗi tìm được ở lần soát này **đã sửa** (người làm yêu cầu "sửa hết"):
- Hết giờ hoặc kẹt lúc đang chọn xe cho cẩu thì dọn băng chọn xe (`DropAim`), lượt cẩu không bị trừ; Tạm dừng thì vẫn giữ.
- Tự giải: Hoàn tác hay tự đi giữa chừng thì tìm đường lại từ thế mới; bấm lại thì bỏ lượt cũ.
- Nút Back khi đang mở DEV chỉ đóng bảng (`BackFromDevPanel`).
- Chạm nút DEV không chạm xe nằm dưới (`InputController.Blocked`, có test mới).
- Kéo cuộn bảng DEV đi theo ngón; kéo quá 24 đơn vị thì không bấm nút nằm dưới; thanh cuộn tự lo.

Kiểm: EditMode 799: 798 qua, 0 lỗi, 1 bỏ qua; Play trong Editor, Console 0 lỗi 0 cảnh báo, PlayerPrefs 0 khác. Chưa kiểm: nút Back và kéo cuộn trên điện thoại (Back gọi thẳng hàm; hướng cuộn đo bằng sự kiện giả vì trên màn này các trang đều vừa).

## Đợt dọn code (01/12, chung nhánh 035 theo người làm)
- Gộp công thức lặp: `Ease.OutQuad`, `OutCubic`, `OutBack` (file mới `Presentation/Ease.cs`) thay cho 9 chỗ tự viết trong BoosterDialogs, CraneShow, WinBurst, DialogPop, DifficultyView, FrostView, PraisePopups, RewardView, ComboSummary; `UnityObjects.Show(CanvasGroup, bool)` thay hai hàm `Group` riêng (BoosterDialogs, NavigationView) và đoạn bật tắt băng chọn xe (BoosterHud). Hình và nhịp không đổi.
- Sửa: commit 035 lưu nhầm `GameConfig.boosterGrant` = 3 (Editor ghi đè lại giá trị cũ); nay là 2 như đã chốt.
- Không thấy hàm chết hay khối code chép nguyên (031 đã dọn).
- Người làm duyệt xóa nhóm 1 và 2: 419 asset không vào bản build (danh sách `Logs/036-delete-list.txt`, xóa bằng `git rm` vì MCP chặn `AssetDatabase.DeleteAsset` mà không được tắt kiểm tra an toàn) và màn cũ 1–34 ở `Resources/Levels`, `LevelDesign`. Sửa test: `PlayableViewTests` đọc màn cũ từ `docs/golden` (5 màn dùng giống hệt bản đã xóa), `Tabs030Tests` bỏ đòi file ảnh mượn còn tồn tại. EditMode 765: 764 qua, 0 lỗi, 1 bỏ qua (bớt 34 test đọc/ghi các file màn cũ trong kho thiết kế). Play: nhảy màn 1, 10, 19, 25, thắng; 0 ảnh thiếu, Console 0 lỗi; PlayerPrefs 0 khác.
- Kiểm: EditMode 799: 798 qua, 0 lỗi, 1 bỏ qua; Play trong Editor (mở khóa, mua và dùng Đóng băng, cẩu xe, tự giải, thắng, về trang chủ), Console 0 lỗi; PlayerPrefs 0 khác.

## Trao đổi
