# 021-01 — Xếp lại bố cục UI theo game mẫu, tranh menu mới     Cỡ: M     Trạng thái: Chờ người làm chơi thử
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 021 (đã vào `main`); nhánh `021-01-ui-layout` mở 27/11 từ `main` (bdc5e66)

## Mục tiêu
HUD, Cài đặt và Tạm dừng bố trí như game mẫu anh lead gửi; main menu có xe nhân vật chạy ra khỏi trạm rửa và logo.

## Yêu cầu người làm (27/11)
Sửa hai lỗi bảng Thắng; giao Codex vẽ lại tranh main menu; xếp lại khung UI gameplay và Cài đặt bằng asset có trong dự án.

## Phạm vi
Làm: như mục PROJECT.md 6.4 "021-01". Không làm: tiền, máu, xu bay, về menu sau khi thắng, đổi vị trí tab Cài đặt (giữ ở thanh dưới như video anh lead gửi), đổi Core/Navigator.
Sprite mới gắn đều từ `Sprites/Pack`, `Library`, `UI/Logo`, `UI/Menu`. Không gắn thêm và không đổi các sprite `AssetCar` đang có trên scene; chỉ đổi chỗ nút.

## Đã làm · tệp đổi
- Code: `NavigationView` (hai lỗi bảng Thắng, màu chữ đồng hồ), `GameBootstrap` (chỉ che đen khi nạp/gỡ bãi), `UiTheme` (clockTextNormal/Low), `UiLayoutTools` (mới).
- `UiTheme.asset`: clockNormal → bg_coin_holder, hintOn → bg_popup_blue, clockTextNormal trắng → indigo (clockLow, hintOff giữ nguyên giá trị).
- `Play.unity` qua menu: từng thay đổi ở `docs/handoff/021-scene-changes.md` (chạy menu hai lần, lần hai chỉ đổi cỡ logo).
- Tranh: `Art/UI/Menu/menu_wash_exit(_face).png` (phiếu 021-b).

## Test và kết quả
- EditMode 602 chạy, 601 đạt, 1 bỏ qua (2 ca mới `Layout021Tests`).
- Play trong Editor (1284×2778): menu, Cài đặt, bãi màn 19, Tạm dừng, bảng Thắng (ép hiện), Chọn màn, bãi tập màn 1. Console không lỗi từ code game. Ảnh `Logs/021-layout/` (trước: before-*, sau: sau.jpg, sau-2.jpg).
- Cờ `tutorial.basics` đặt 0 để chụp bãi tập rồi trả về 1. Sao và kỷ lục không đổi.

## Chưa kiểm
Chạm bằng tay, tỉ lệ màn khác, tai thỏ thật, bảng Thua, APK.

## Bạn cần hiểu
- Bố cục nằm trong một menu Editor chạy lại được; scene chỉ lưu kết quả.
- `Transition` chỉ mờ đen khi danh sách lệnh có nạp/gỡ bãi, nên Tạm dừng không chớp.

## Trao đổi
2026-11-27 11:28 · Claude → Người làm · [BÁO]: xong trên 021-01-ui-layout, chờ chơi thử; chọn bản tranh có mặt hay không.
