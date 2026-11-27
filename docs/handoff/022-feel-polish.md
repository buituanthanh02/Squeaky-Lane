# 022 — Bàn xoay, tiếng, pháo giấy, vết bùn     Cỡ: M     Trạng thái: Chờ người làm chơi thử
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 021, 021-01; nhánh `022-feel-polish` mở 27/11 từ `021-01-ui-layout`

## Yêu cầu người làm (27/11)
Xe xoay hai lần trên bàn phải quay ngược; tiếng đỡ chán, nhất là lúc ra cổng; thắng bắn pháo giấy; vết bùn hết lơ lửng và bẩn hơn mà vẫn thấy màu; xóa dữ liệu chơi để thử "Kỷ lục mới".

## Đã làm
- Nguyên nhân bàn xoay: luật chỉ lưu trục ngang/dọc nên sau lượt xoay thứ hai hình nhảy về hướng cũ. `ActionAnimator` nhớ hướng đầu xe theo từng trạng thái; `CarView.Reversed` đảo chiều hoạt hình, giữ `PositiveDirection` theo luật. Không đổi Core.
- Tiếng: 19 file do `tools/make-sfx.py`; `SfxCatalog` đổi clip của Ui, SelectCar, StopWall, Exit, Undo, Won, Lost, ComboUp, ComboBig; thêm cue `ConfettiPop`. Âm lượng, pitch, cooldown giữ nguyên.
- Pháo giấy: `WinShow` thay tia pháo hoa. `FeelConfig` winConfettiStart/Step/Volleys (thay winFirework*, winRocketSeconds, winSparkSeconds); `UiTheme` winPopper, winConfetti* (thay winFx*, winFirework*, winBurst*, winSpark*). Hình `fx_dot`, `fx_trail` còn trong repo, không dùng.
- Bùn: mỗi phần lưới xe có renderer phủ dùng chung mesh; `FeelConfig.mudOverlayMaterial` (trống thì về cục bùn cũ). Thêm khoảng 1 lượt vẽ cho mỗi phần lưới của xe bẩn.
- Công cụ: menu `022 VFX/Setup Mud Overlay`; `021 UI/Setup Win Logo` gán thêm pháo giấy; `UiLayoutTools` bỏ gán material chữ lệch font.

## Test và kết quả
- EditMode 607 chạy, 606 đạt, 1 bỏ qua (ca mới: `Turntable022Tests`, `Mud022Tests`, pháo giấy trong `WinShow021Tests`).
- Play trong Editor: màn 19 xoay bàn hai lần (xe quay ngược, bùn quay theo), pháo giấy chụp theo mốc. Console không lỗi từ code game. Ảnh `Logs/022-feel/`.

## Chưa kiểm
Tiếng chưa ai nghe; chuyển động liền mạch; fps với nhiều xe bẩn và 144 mảnh giấy trên điện thoại; xe tải bẩn; APK.

## Bạn cần hiểu
- Hướng đầu xe là chuyện hình ảnh: gắn theo đối tượng trạng thái nên Hoàn tác tự trả đúng.
- Bùn dùng chính lưới xe nên không thể lơ lửng; muốn bẩn nhiều hay ít thì chỉnh ngưỡng trong shader.

## Trao đổi
2026-11-27 11:48 · Claude → Người làm · [BÁO]: xong trên 022-feel-polish, chờ chơi thử và nghe.
