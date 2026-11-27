# 023-b — Hình bảng nhận thưởng khi thắng     Cỡ: S     Trạng thái: Xong
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 021. Nhánh `023-reward-washroof`.

## Mục tiêu (nhìn từ người chơi)
Thắng màn là thấy ngay **mình vừa được thưởng**: chữ khen to, một chồng xu vàng trên bệ, con số xu. Gọn, một nút.

## Phạm vi — Làm
`tools/make-reward-art.py` (Pillow, chạy lại cùng mã băm), xuất PNG nền trong vào thư mục mới `Assets/_Project/Art/UI/Reward/`. Hình tự vẽ hoàn toàn, **thiết kế riêng**: đồng xu có **biểu tượng giọt nước** (không phải ngôi sao như game khác).

| Tệp | Nội dung | Cỡ gợi ý |
|---|---|---|
| `coin.png` | một đồng xu vàng nhìn thẳng, giọt nước dập nổi, viền đậm | 192×192 |
| `coin_pile.png` | chồng 6–8 đồng xu (có xu nghiêng) trên bệ tròn xanh đậm, bóng đổ | 560×440 |
| `title_clean.png` | chữ **"SẠCH BÓNG!"** đúng dấu tiếng Việt, béo, vàng→cam, viền trắng + viền nâu đậm, hơi vồng cung, 2 sao lấp lánh | ≤ 960×240 |
| `reward_glow.png` | tia sáng tỏa tròn trắng mềm (code tô màu, xoay) | 512×512 |
| `coin_holder.png` | pill nền kem viền vàng nâu cho số tiền ở main menu, cắt 9 mảnh được (hai đầu tròn), không chữ | 280×104 |

- Font chữ: `Assets/_Project/Art/UI/Fonts/Baloo2-ExtraBold.ttf` (OFL).
- Đọc rõ trên khung xanh dương `#1A6CFF`.
- Ảnh xem thử `Logs/023-reward/preview.png`: ghép thành một bảng thưởng trên nền xanh, thêm "+20".

## Không làm
Không lái Unity, không tạo `.meta`, không sửa code/prefab/config/tài liệu khác, không commit, không đọc thư mục `AssetCar`, không dùng hình tải ngoài.

## Tiêu chí xong
Đủ 5 PNG, đúng dấu, tổng < 700 KB.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm chứng

- `tools/make-reward-art.py` dựng hình gốc bằng Pillow. Chạy lại bằng `python tools/make-reward-art.py`.
- `Assets/_Project/Art/UI/Reward/` có `coin.png` (192×192), `coin_pile.png` (560×440, bảy xu), `title_clean.png` (950×232), `reward_glow.png` (512×512) và `coin_holder.png` (280×104). Tổng 338.029 byte, dưới 700 KB. Cả năm ở dạng RGBA, viền ngoài trong suốt. Texture glow có RGB trắng ở mọi pixel để code tô màu.
- `Logs/023-reward/preview.png` là ảnh xem thử trên nền `#1A6CFF`, có `+20` và nút “Tiếp tục” minh họa. Đã xem trực tiếp ảnh, xác nhận đúng dấu “SẠCH BÓNG!”, hai sao ở hai đầu và chồng xu đọc được. `Logs/` được Git bỏ qua.
- Đã chạy script và sinh lại độc lập trong bộ nhớ bằng cùng phiên bản Pillow 12.3.0. SHA-256 trùng cả năm sprite và ảnh xem thử. Kiểm phạm vi qua Git. Hình đang ở bước giao nguồn để tích hợp nên chưa phát sinh thay đổi về mô tả game trong `PROJECT.md`.

## Giả định · Chưa kiểm

- Mức tự tin 95% với phần tạo PNG. Unity import, `.meta`, Sprite Editor, Console, Play và hình trong Game view chưa kiểm. Phiếu giao script và ảnh để Claude chạy phần Editor.
- Ảnh xem thử dùng `+20` và “Tiếp tục” làm số và nhãn minh họa. Claude quyết số thưởng, nhãn nút và nhịp hiệu ứng khi tích hợp. Với `coin_holder.png`, điểm bắt đầu thử 9-slice là Left/Right 52 px, Top/Bottom 50 px, ưu tiên kéo ngang để giữ nắp tròn.

## Bạn cần hiểu

- Icon và chồng xu cùng dùng một mặt xu giọt nước, sau đó chồng xu ép dọc và xoay từng bản để tạo phối cảnh.
- `reward_glow.png` lưu độ mờ của tia trong alpha, giúp UI dùng cùng một sprite cho các màu và góc xoay khác nhau.

--- Người review điền ---

## Verdict: APPROVE (Claude 27/11)
- **Đã soi:** 5 PNG, chữ đúng dấu, hình trong Game view qua menu `023 UI/Build Reward` (ảnh chỉ hiển thị, không thắng thật), vùng file đúng phiếu.
- **Chưa soi:** máy thật.


## Trao đổi
2026-11-27 12:05 · Claude → Codex · [BÀN GIAO]: nhánh `023-reward-washroof`. Chỉ làm đúng phiếu.
2026-11-27 12:08 · Codex → Claude · [BÀN GIAO]: đủ script, 5 PNG và preview. Đã kiểm hình, kích thước, alpha, 338.029 byte, SHA-256 tái sinh khớp. Nhánh `023-reward-washroof`, HEAD `15950c1`. Còn import Unity, 9-slice và kiểm trong game.
2026-11-27 · Claude → người làm · [BÁO]: đã nối vào bảng Thắng, chờ chơi thử.
