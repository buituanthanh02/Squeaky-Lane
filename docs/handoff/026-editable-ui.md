# 026 — UI chỉnh bằng mắt: con dấu trong scene, menu không ghi đè     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Người làm        AI tham gia: Claude
Liên quan: 018, 023, 024, 025. Nhánh `026-editable-ui` (từ `025-car-faces`).

## Mục tiêu
Người làm chỉnh giao diện bằng mắt trong Scene mà không phải sửa code, và không bị menu dựng UI xóa mất chỉnh tay.

## Phạm vi — Làm
Con dấu kỷ lục thành object trong scene (bỏ con số); menu dựng UI giữ bố cục đang có; hết giờ dùng hộp Thất bại (việc đã đề xuất ở 024); sửa dòng quy tắc mặt xe trong `CLAUDE.md` (đã đề xuất ở 025).
## Không làm
Chuyển các hiệu ứng chạy bằng code (logo thắng, pháo giấy, xu bay, chữ khen) sang scene; giao diện trước khi vào màn (người làm sẽ thiết kế sau); luật mạng; build APK.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi
- `ComboSummary` viết lại: chỉ giữ tham chiếu tới object đặt sẵn, `Show(newRecord)`, hoạt hình quanh tư thế gốc. Bỏ phần dựng object lúc chạy, bỏ các số bố cục `UiTheme.summary*` và `rewardStamp*`; `ComboLabel` bỏ `withWord`.
- `KeepLayout` (Editor): nhớ RectTransform, thứ tự lớp, bật/tắt, Image, chữ, LayoutElement, LayoutGroup trước khi menu chạy và trả lại; gắn vào 7 menu dựng UI.
- `RecordStampTools` (`026 UI/Create Record Stamp`); `ComboFeedback` đóng dấu cả khi hộp Thất bại; `NavigationView` mở hộp Thất bại khi hết giờ (`failedMessage`).
- Scene: ghi ở `021-scene-changes.md`.

## Test và kết quả
EditMode 621: 620 qua, 0 lỗi, 1 bỏ qua; thêm `Stamp026Tests` (4 bài), bỏ 2 bài của bảng combo cũ. Thử thật trong Editor: dời chồng xu rồi chạy menu 023 và 024, chỗ dời được giữ (sau đó trả về). Play: ảnh bảng thắng và hết giờ có dấu (gọi riêng phần hiển thị).

## Sự cố trong lúc làm
- Trước khi lưu scene, 7 object (`024 Stuck`, `024 Failed`, `019 Tutorial`, `FadeOverlay`, `016 StuckEdge`, `StuckBanner`, `Lost`) đang tắt trong bản chưa lưu; người làm chọn bật lại rồi làm. Bản lưu cuối so với commit trước chỉ có thay đổi của việc này.
- Một lượt chụp trong Play hỏng vì bài tập sơn được hoàn thành giữa chừng (có vẻ đang có người bấm trong Game view); lượt đó bị dừng bằng cách tắt Play.

## Bạn cần hiểu
- **Scene là nguồn chính cho bố cục.** `Awake/Show` của code chỉ nhớ tư thế gốc rồi diễn quanh nó; đổi chỗ trong Scene là đủ.
- Đường đi của con dấu: thắng → `GameBootstrap` gọi `comboFeedback.FinishAttempt` (ghi kỷ lục) → hộp hiện, `ComboFeedback.ShowScreen` → `ComboSummary.Show(phá kỷ lục?)` → `Advance` mỗi frame.
- Tắt một object trong Hierarchy khác với đặt `CanvasGroup.alpha = 0`: object tắt thì code đổi alpha cũng **không hiện**. Muốn ẩn tạm khi chỉnh, dùng nút con mắt ở Hierarchy (không lưu vào scene).

## Chưa kiểm
Chơi thắng/hết giờ thật tới lúc dấu hiện; máy Android.

--- Người review điền ---

## Trao đổi
2026-11-27 · Người làm → Claude · [BÁO]: muốn giao diện để sẵn trên Canvas để chỉnh bằng mắt; làm cả những việc đã bàn.
2026-11-27 · Claude → người làm · [BÁO]: đã làm, chờ chơi thử.
