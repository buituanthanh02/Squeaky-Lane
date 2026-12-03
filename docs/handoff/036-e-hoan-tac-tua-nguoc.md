# 036-e — Hoàn tác "tua ngược"     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 036 (nhánh `036-xe-dep`), 036 xem trước Hoàn tác (hologram).

## Mục tiêu (nhìn từ người chơi)
Bấm xác nhận Hoàn tác thì thấy xe **chạy lùi** về đúng chỗ hologram (thay vì nhảy tức thì), và thấy số giây bị trừ bay lên đồng hồ. Người làm chọn hướng A ngày 03/12.

## Phạm vi
**Làm:** `ActionAnimator.Rewind` (xe trượt lùi, xe trên bàn xoay quay ngược, trụ quay ngược, xe đã ra khỏi bãi lùi vào lại từ cổng, nhún khi tới nơi); hologram giữ tới khi xe về tới; số "−N giây" bay từ xe lên đồng hồ, bỏ dòng "Đã hoàn tác"; số ở `FeelConfig`.
**Không làm:** đổi luật, đổi giá Hoàn tác, hình vẽ mới, scene/prefab; "Hoàn tác" trong hộp Kẹt xe vẫn nhảy tức thì như cũ.

## Tiêu chí xong + bậc kiểm
V2: biên dịch sạch, Console không lỗi/cảnh báo mới, EditMode qua; Play thử xe chạy thẳng, xe đã ra cổng, bàn xoay. Chưa thử trên điện thoại.

## Điều dễ làm sai / cắt nếu trễ
Chạm nước mới giữa lúc tua; `ExitNumber`; bùn/màu đổi sai lúc; trụ quay vòng dài. Cắt: nhún khi tới, số giây bay.

--- AI làm điền khi xong ---
**Đã làm:** `ActionAnimator.Rewind` (đi qua hệ clip sẵn có), nhớ hướng ra cổng theo trạng thái để lùi vào đúng cổng; `UndoCostView` (chữ "−N s" là bản sao chữ đồng hồ, tạo một lần lúc chạy); hologram giữ tới khi xe về tới. Sửa thêm lỗi có từ trước: hologram vô hình với xe đã ra khỏi bãi (xe bị co về cỡ 0) trong `UndoGhosts`.
**Tệp:** `Presentation/ActionAnimator.cs`, `UndoCostView.cs` (mới), `UndoGhosts.cs`, `GameBootstrap.cs`, `GameBootstrap.Boosters.cs`, `Game/FeelConfig.cs`, `Config/FeelConfig.asset`, `PROJECT.md`. Số mới: `undoRewindSeconds` 0,45, `undoLandBump` 0,08, `undoPenaltySeconds` 0,8, `undoPenaltyScale` 1,25, `undoPenaltyColor` (1; 0,42; 0,36). Không sửa scene/prefab.
**Kiểm:** biên dịch sạch, Console không lỗi/cảnh báo mới; EditMode 787/788 (1 bỏ qua); Play màn 20 (Editor): hoàn tác xoay bàn, xe đã ra cổng, xe chạy thẳng; ảnh `Logs/036-booster/u2-*, u3-*, u4-*`.
**Chưa kiểm:** trụ xoay, cổng dịch chuyển, bùn/sơn đổi màu, xe đẩy hàng, rửa cổng nước; chạm nước mới giữa lúc tua; bài dạy Hoàn tác; điện thoại.

## Trao đổi
2026-12-03 09:13 · Claude → Người làm · [BÁO]: xong tua ngược; chờ chơi thử.
