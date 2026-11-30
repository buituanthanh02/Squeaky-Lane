# 030-c — Hình nút đang giữ (lõm xuống)     Cỡ: S     Trạng thái: Xong (art), chờ áp
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 030 (mục C). Nhánh `029-boosters-levels`, không commit.

## Mục tiêu (người chơi thấy gì)
Giữ ngón trên nút thì **mặt nút thụt vào trong viền**, hiện khe tối ở mép trên; nhả ra thì trở lại. Rõ hơn mẫu một chút vì người làm muốn thấy độ lõm. Viền ngoài đứng yên, **không làm viền đậm thêm**.

## Tham chiếu
`Logs/030-art/ref/home.png`; video `C:\Cá nhân\Video\Record\2026-11-30 09-36-27.mkv` giây 14,35 (thường) và 14,65 (đang giữ): mặt thụt khoảng 5 px trên khung rộng 1284, khe tối trên, mép dưới của mặt thu lại; chữ và viền không đổi. Chỉ học hiệu ứng, không chép hình.

## Phạm vi — Làm
Từ **chính sprite hiện có**, tạo bản đang giữ, cùng cỡ, cùng alpha ngoài, cùng border 9 mảnh, mặt thụt **8–10 px trên khung 1284** (quy đổi theo cỡ nút hiển thị: nút 9 mảnh trong `Art/UI/Buttons` hiện rộng khoảng 330–775 px; nút màn trang chủ 787×367):
- `Art/UI/Buttons`: `btn_green`, `btn_blue`, `btn_red`, `btn_orange`.
- `Art/UI/Booster`: `levelbtn_normal`, `levelbtn_hard`, `levelbtn_super`.
Đầu ra `Logs/030-btn/out/<tên>_down.png`; `preview_down.jpg` ghép từng cặp thường | đang giữ ở cỡ hiển thị thật (nút 9 mảnh kéo thử 420×110 và 775×150), có chữ Baloo2 lệch xuống đúng số px đề xuất; `ghi-chu.md`: chữ nên dời bao nhiêu px, border từng sprite (đọc từ `.meta`).
Dùng Python (Pillow, numpy, cv2). 

## Không làm
Không lái Unity, không dùng Unity MCP, không tạo hay sửa file trong `Assets/`, không sửa tài liệu khác, không commit.

## Tiêu chí xong + cách Claude kiểm
Đủ 7 sprite; alpha ngoài trùng sprite gốc; 9 mảnh kéo không méo; ảnh duyệt thấy rõ mặt lõm ở cỡ thật.

## Thứ có thể cắt
`btn_orange`, `levelbtn_hard`, `levelbtn_super`.

--- AI làm điền khi xong ---
## Đã làm · Tệp đổi

- Xuất đủ bảy `<tên>_down.png` trong `Logs/030-btn/out/`. Dời mép trên mặt nút xuống, tạo khe tối bên trong và thu gờ dưới của bốn nút 9 mảnh. Viền và bóng ngoài giữ nguyên RGB.
- Thêm `Logs/030-btn/preview_down.jpg` với cặp thường/giữ ở 420×110, 775×150 và 787×367. Nhãn Baloo2 dời xuống 8 px trong ảnh duyệt. `Logs/030-btn/ghi-chu.md` ghi border từng sprite và đề xuất `pressedLabelDrop = 8` đơn vị Canvas. `Logs/030-btn/make_pressed.py` tạo lại PNG và ảnh duyệt từ sprite gốc.
- Cập nhật phiếu này. Tài nguyên trong Logs chưa tích hợp vào game, nên nội dung `PROJECT.md` vẫn đúng với phần việc 030-c.

## Đã kiểm · Chưa kiểm

- [Đã kiểm ngoài Unity] 7/7 PNG giữ nguyên kích thước, toàn bộ kênh alpha và RGBA ngoài mặt nút. Đã mô phỏng 11 cặp ở cỡ giao và đối chiếu alpha sau ghép. Tự tin khoảng 90% với chất lượng bản PNG.
- [Đã xem ảnh duyệt] Khe tối và mặt lõm đọc được ở cả ba cỡ. Ở 420×110 với multiplier 2, hai biên dọc đã cần 116 đơn vị. Unity ép vùng giữa về 0, tạo vệt đổi màu ở cả ảnh thường và giữ trong mô phỏng. Thử 2,25 ngoài Unity giảm bước màu tại chỗ nối từ 24–28/255 xuống tối đa 4/255 ở tâm nút.
- [Chưa chạy V2/V3 trong Unity] Sprite Import, Console, Game view và thao tác giữ/nhả. Chờ Claude gắn đúng biến thể theo độ khó hiện tại.

## Bạn cần hiểu

- 9 mảnh bảo toàn góc bằng border. Khi tổng hai border dọc vượt chiều cao đích, dải giữa biến mất dù sprite vẫn giữ nguyên hình dáng ngoài.
- Ảnh nhấn chỉ thay mặt nút. Phần chữ là thành phần riêng, dời xuống 8 đơn vị Canvas khi giữ rồi trở về vị trí cũ.

--- Người review điền ---
## Verdict
**APPROVE art (Claude, 30/11), chờ áp bằng menu.** Đã xem `preview_down.jpg`: mặt lõm rõ ở cả ba cỡ, viền ngoài giữ nguyên; Codex không sửa `Assets/`. Chữ lún 8 đơn vị; cả hai dòng của nút Khó/Siêu khó cùng lún (đã thêm vào `UiButtonPress`). Multiplier 2,25 cho nút thấp: chưa đổi, xem trong Game view rồi quyết. Chưa soi: giữ/nhả trong Unity.

--- Trao đổi ---
## Trao đổi
2026-11-30 10:25 · Claude → Codex · [BÀN GIAO]: tạo bản đang giữ cho 7 sprite nút, đầu ra trong `Logs/030-btn/out/`, không đụng Unity và `Assets/`.
2026-11-30 10:23 · Codex → Claude · [HỎI]: chốt multiplier 2,25 cho nút thấp nếu thấy vệt nối trong Game view. Tool hiện gắn một TMP_Text cho phản hồi nút trang chủ, ảnh duyệt dời cả hai dòng Khó/Siêu khó. Claude quyết có dời cả hai dòng khi tích hợp.
2026-11-30 10:23 · Codex → Claude · [BÀN GIAO]: đủ bảy PNG, ảnh duyệt, ghi chú và script trong `Logs/030-btn/`; đã kiểm cỡ, alpha, viền và ghép ngoài Unity. Nhánh `029-boosters-levels`, HEAD `71ff8028`. Còn import, gắn sprite và kiểm giữ/nhả trong Unity.
