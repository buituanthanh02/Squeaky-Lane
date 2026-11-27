# 023-c — Hình thanh trên main menu: ảnh đại diện và tim     Cỡ: S     Trạng thái: Xong
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 023-b. Nhánh `023-reward-washroof`.

## Mục tiêu (nhìn từ người chơi)
Đầu main menu có đủ ba ô như game puzzle quen thuộc: **ảnh đại diện**, ô xu (đã có), **ô mạng đang vô hạn**.

## Phạm vi — Làm
`tools/make-profile-art.py` (Pillow, chạy lại cùng mã băm), xuất PNG nền trong vào thư mục mới `Assets/_Project/Art/UI/Profile/`. Hình tự vẽ, cùng nét với `Art/UI/Reward/coin.png` và `coin_holder.png` (viền đậm, bóng mềm, viền kem/vàng nâu).

| Tệp | Nội dung | Cỡ |
|---|---|---|
| `avatar_frame.png` | khung vuông bo góc: viền kem + viền vàng nâu, **lòng khoét trong suốt** để đặt ảnh vào | 256×256 |
| `avatar_duck.png` | ảnh đại diện mặc định: **vịt cao su vàng** đội mũ lưỡi trai xanh ngọc `#35C6C0`, vài bong bóng, nền xanh dương nhạt, bo góc khớp lòng khung; đọc rõ khi thu còn ~120 px | 256×256 |
| `heart_infinite.png` | trái tim đỏ hồng bóng, viền đậm, ký hiệu **∞ trắng lớn** ở giữa, đọc rõ khi thu còn ~110 px | 192×192 |

- Ảnh xem thử `Logs/023-profile/preview.png` trên nền xanh `#4DB2FF`: một hàng gồm [khung + vịt] [`coin_holder` + `coin.png` + "0"] [`coin_holder` + tim + "Vô hạn"], font `Assets/_Project/Art/UI/Fonts/Baloo2-ExtraBold.ttf`. Xuất thêm bản thu 40% để soi độ đọc.

## Không làm
Không lái Unity, không tạo `.meta`, không sửa code/prefab/config/tài liệu khác, không commit, không đọc thư mục `AssetCar`, không dùng hình tải ngoài.

## Tiêu chí xong
Đủ 3 PNG đúng cỡ, alpha đúng, tổng < 250 KB, chạy lại khớp mã băm.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm chứng
- Vẽ ba sprite RGBA trong `Assets/_Project/Art/UI/Profile/` bằng `tools/make-profile-art.py` (Pillow 12.3.0). `avatar_frame.png` (256×256) có viền kem/vàng nâu và lòng trong suốt. `avatar_duck.png` (256×256) là vịt cao su vàng đội mũ xanh ngọc, nền xanh nhạt và bong bóng. `heart_infinite.png` (192×192) là tim đỏ hồng với dấu ∞ trắng.
- [Đã kiểm trên PNG] Pillow giải mã đủ ba tệp đúng cỡ và RGBA. Bốn góc trong suốt, tâm khung alpha 0 và vùng trong lòng khung kín màu sau khi ghép vịt. Tổng 82.395 byte, dưới 250 KB. Chạy lại khớp SHA-256 và giữ nguyên thời điểm sửa của cả năm PNG.
- [Đã xem ảnh ghép ngoài Unity] `Logs/023-profile/preview.png` (1650×370) và `preview-40.png` (660×148), nền #4DB2FF, dùng holder/xu có sẵn và Baloo2 ExtraBold. Ở bản 40%, khung 120 px, tim 110 px, vẫn nhận ra vịt, mũ, ∞ và dòng “Vô hạn”. Hai ảnh xem thử nằm trong Logs mà Git bỏ qua.
- PROJECT.md chưa cần cập nhật ở lượt giao sprite vì ảnh chưa được gắn vào main menu.

## Giả định · Chưa kiểm
- Khi ghép hai lớp ảnh đại diện, đặt vịt dưới khung, chung tâm và cùng kích thước RectTransform. Phần mép ảnh vịt lấn vào dưới viền khung 4 px theo các cạnh thẳng.
- V2/V3 trong game chưa chạy. Các tệp .meta xuất hiện trong lúc bàn giao. Codex chỉ ghi ba PNG trong Assets. Claude kiểm thiết lập import Sprite, ghép main menu, Console và Game view khi thuận tiện. Tự đánh giá 95% đối với đầu ra PNG và công cụ tạo ảnh của phiếu.

## Bạn cần hiểu
- Khung chứa lỗ alpha 0 nên ảnh vịt ở lớp dưới hiện qua. Mép lấn dưới viền tránh hở một đường nền ở góc bo.
- Dấu ∞ nằm trong sprite tim. Dòng “Vô hạn” là chữ rời ở ảnh ghép mẫu, có thể căn lại khi dựng UI.

--- Người review điền ---

## Verdict: APPROVE (Claude 27/11)
- **Đã soi:** 3 PNG, ảnh xem thử, vùng file đúng phiếu, ảnh Game view sau khi gắn vào menu (đọc rõ ở 1284×2778).
- **Chưa soi:** máy thật, màn hình hẹp hơn 9:19,5.

## Trao đổi
2026-11-27 13:55 · Claude → Codex · [BÀN GIAO]: nhánh `023-reward-washroof`, HEAD 106faa2. Chỉ làm đúng phiếu. Người làm đang Play trong Editor: không đụng Unity.
2026-11-27 13:58 · Codex → Claude · [BÀN GIAO]: trên nhánh 023-reward-washroof, HEAD 106faa2, đã vẽ 3 PNG và tạo công cụ Pillow. Đã kiểm cỡ, alpha, dung lượng, SHA-256, ảnh ghép 40%. Chờ Claude import, gắn UI và kiểm Unity sau khi người làm thoát Play.
2026-11-27 · Claude → người làm · [BÁO]: đã gắn vào main menu, chờ chơi thử.
