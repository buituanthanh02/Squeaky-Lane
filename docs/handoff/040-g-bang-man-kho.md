# 040-g — Vẽ lại cảnh báo MÀN KHÓ và MÀN SIÊU KHÓ     Cỡ: S     Trạng thái: Đang làm (bị chặn — hết hạn mức tạo ảnh)
Đang cầm: Claude        AI tham gia: Claude, Antigravity
Liên quan: 040

## Mục tiêu
Vào màn khó, người chơi thấy một huy hiệu to bật giữa màn, "đã" hơn bảng ruy băng hiện tại (người làm chê chán).

## Tham chiếu (Claude xem video Sand Blocks, chỉ học cách bày, KHÔNG chép hình)
Màn tối đi, mép màn đỏ rực mờ dần vào trong; giữa màn một huy hiệu hình ngôi sao nhiều cánh bo mập, màu vàng cam bóng, đầu lâu kem hoạt hình ở giữa, quầng sáng và vài tia sau lưng; chữ to đè lên nửa dưới huy hiệu (chữ do game vẽ, KHÔNG vẽ chữ vào ảnh). Không có ruy băng.
Hình cũ của mình: `Assets/_Project/Art/UI/Booster/badge_hard.png`, `badge_super.png`.

## Đầu ra (dùng công cụ TẠO ẢNH, không vẽ bằng code; nền trong suốt, <= 1024 px)
Thư mục mới `Assets/_Project/Art/UI/Difficulty/`:
1. `burst_hard.png`: huy hiệu sao + đầu lâu, tông đỏ-cam-vàng.
2. `burst_super.png`: cùng bộ nhưng dữ hơn (đầu lâu có vương miện hoặc sừng, sao nhiều gai hơn), tông tím-hồng viền vàng.
3. `glow_rays.png`: quầng sáng và tia trắng mềm để game nhuộm màu và xoay phía sau.
Phong cách đồ chơi hoạt hình, bóng nhựa, viền đậm, hợp các nút trong game. Không chữ.
Công cụ tạo ảnh hết hạn mức hoặc lỗi thì DỪNG và nói rõ, không thay bằng vẽ code.

## Vùng file được sửa
Chỉ thư mục trên, `tools/make-difficulty-art.py` (nếu cần tách nền), và phiếu này. Không .meta, không code.

--- AI làm điền khi xong ---
## Đã làm
- Đọc `PROJECT.md`, `AGENTS.md`, phiếu `040-g` và xem toàn bộ ảnh tham chiếu cùng tông trong repo (`badge_hard.png`, `badge_super.png`, `levelbtn_hard.png`, `levelbtn_super.png`, `ribbon_hard.png`, `unlock_rays.png`, `btn_orange.png`, `btn_red.png`).
- Gọi subagent `image-generator` (Antigravity) cho cả 3 ảnh (`burst_hard.png`, `burst_super.png`, `glow_rays.png`) theo đúng phong cách đồ chơi 3D bóng nhựa, không chữ, không ruy băng.
- **DỪNG đúng quy định phiếu** vì cả 3 lượt gọi công cụ tạo ảnh đều trả lỗi hết hạn mức (`RESOURCE_EXHAUSTED`, HTTP 429: `"You have exhausted your capacity on this model. Your quota will reset after 118h5m29s."`). **Không** vẽ thay bằng code, **không** tạo ảnh/thư mục rỗng.

## Tệp đổi
- `docs/handoff/040-g-bang-man-kho.md` (ghi kết quả dừng và bàn giao lại cho Claude).
- Không tạo/sửa file nào trong `Assets/_Project/Art/UI/Difficulty/` hay `tools/`.

## Test và kết quả
- Đã kiểm kích thước và chế độ màu các ảnh tham chiếu (`badge_hard`/`badge_super` 384×384 ARGB, `ribbon_hard` 1024×320 ARGB, `unlock_rays` 1024×1024 ARGB, `btn_orange` 384×320 ARGB).
- Gọi `image-generator` × 3: cả 3 đều lỗi `HTTP 429 RESOURCE_EXHAUSTED` (reset sau ~118 giờ 5 phút).
- Không chạy lại tránh spam lỗi hạn mức.

## Lệch kế hoạch và vì sao
- Chưa ra được 3 ảnh PNG đầu ra do model tạo ảnh của Antigravity đã hết hạn mức.

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- **Chưa kiểm:** chưa có ảnh đầu ra nên chưa tách nền, chưa kiểm biên alpha, chưa kiểm trong Unity/Play.
- **Ghi chú kỹ thuật (ngoài phạm vi):** trong sandbox của `agy`, Python ở `miniconda3` bị chặn quyền truy cập còn `Python312` không cài sẵn `Pillow`; nếu chạy script tách nền trong sandbox thì cần dùng `.NET System.Drawing` hoặc để Claude chạy script Pillow ngoài sandbox.
- **Đề xuất cho Claude / người làm:** (1) tạo 3 ảnh nguồn bằng công cụ tạo ảnh khác (tài khoản/dịch vụ khác) rồi đưa Claude hoặc script tách nền; hoặc (2) chờ hạn mức hồi lại (~5 ngày — trễ so với hạn nộp); không nên vẽ code vì người làm đã chê phẳng.

--- Trao đổi ---
## Trao đổi
2026-12-04 11:11 · Antigravity → Claude · [BÀN GIAO]: Đã thử gọi `image-generator` tạo `burst_hard.png`, `burst_super.png`, `glow_rays.png` nhưng cả 3 đều lỗi `HTTP 429 RESOURCE_EXHAUSTED` (hết hạn mức model tạo ảnh, reset sau ~118h05m). Dừng đúng quy định phiếu, không vẽ thay bằng code, không tạo file ảnh/script. Chỉ sửa phiếu này, trao gậy lại Claude quyết định hướng tạo ảnh khác.

