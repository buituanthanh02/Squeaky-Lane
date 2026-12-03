# 040-a — Ảnh pháo hoa tuyết cho Đóng băng     Cỡ: S     Trạng thái: Đang làm
Đang cầm: Claude        AI tham gia: Claude, Antigravity
Liên quan: 040, 036-c (lần trước agy hết quota, bản Claude vẽ bằng code bị người làm loại — **không dùng lại**).

## Mục tiêu (nhìn từ người chơi)
Bấm "Đóng băng" thì một quả cầu tuyết bay từ ô booster lên đồng hồ, **nổ quanh đồng hồ** (không chớp trắng cả màn), tuyết bung ra rồi tan. `[CHỐT 03/12, người làm]` Nhịp học theo phần đóng băng của video game mẫu "Twisted Rope".

## Xem trước khi vẽ
- Video mẫu: `Logs/agy/ref-firework/mau-twisted-rope-freeze.mkv` (19 s; đóng băng quanh giây 5,9–7,5). Không xem được video thì dùng các khung đã cắt.
- Khung đã cắt: `Logs/agy/ref-firework/mau-khung-a-bay-len-va-no.png`, `mau-no-o-dong-ho.png`.
- Game của ta: `Logs/agy/ref-firework/game-binh-thuong.png`.
Học nhịp và tinh thần, **không chép hình** của game mẫu.

## Phạm vi
Làm: **3 ảnh** bằng công cụ tạo ảnh (`image-generator`), **không vẽ bằng code**. Nền **đen thuần `#000000`**, không chữ, không khung. Vuông 1024×1024.
Không làm: viết script, sửa code/scene/prefab, tạo `.meta`, chép file vào dự án (sandbox chặn; Claude tự chép từ thư mục brain).

| Tên ảnh khi tạo | Nội dung |
|---|---|
| `fw040_ball` | Một quả cầu tuyết giữa ảnh, ~45% bề ngang: lõi trắng đặc, viền xanh băng `#84D3EF` → `#2E94D4`, vài tinh thể nhỏ quanh mép, quầng xanh mềm. Kiểu đồ chơi hoạt hình bóng bẩy. |
| `fw040_bits` | Lưới 4×2 = 8 ô đều nhau, mỗi ô một hạt rời, chừa lề, không chạm mép ô: ba kiểu bông tuyết 6 cánh dày, tinh thể thoi, mảnh băng dài, sao 4 cánh, sao 8 cánh nhỏ, đốm sáng tròn. Lõi trắng, rìa xanh băng đậm, đọc rõ khi còn ~40 px trên nền tím `#A99BC3`. |
| `fw040_flash` | Cú chớp nổ: tâm trắng nóng, 12–16 tia sao dài ngắn xen kẽ, quầng xanh băng tắt dần; mép ảnh đen hoàn toàn. Không có bông tuyết. |

Mỗi ảnh gọi công cụ **một lần**, làm xong ảnh nào báo ảnh đó. Gặp 429/503 thì dừng, đừng thử lại, đừng đổi sang vẽ code.

## Tiêu chí xong
Ba ảnh đúng tên, nền đen thuần, đúng bảng. Bậc V3 (Claude gắn vào game và chụp; người làm xem).

## Phản đối kế hoạch (nếu có)
Không.

--- AI làm điền khi xong ---
## Đã làm · Tệp đổi · Test và kết quả · Lệch kế hoạch
- **Đã làm:** Tạo lại 2 ảnh VFX bằng công cụ tạo ảnh (`image-generator`, ảnh do AI Antigravity tạo), mỗi ảnh gọi đúng 1 lần, không vẽ bằng code, không tạo lại `fw040_bits`:
  - `fw040_ball`: `C:\Users\ASUS\.gemini\antigravity-cli\brain\61277d1f-4cf3-4cf6-a2db-0f367473cec5\fw040_ball_1796288164406.jpg` (1:1, yêu cầu 1024×1024, quả cầu tuyết bóng bẩy lõi trắng, viền xanh băng `#84D3EF` → `#2E94D4`, tinh thể băng quanh mép, quầng xanh mềm tắt vào nền đen thuần `#000000`).
  - `fw040_flash`: `C:\Users\ASUS\.gemini\antigravity-cli\brain\61277d1f-4cf3-4cf6-a2db-0f367473cec5\fw040_flash_1796288165338.jpg` (1:1, yêu cầu 1024×1024, cú chớp nổ tâm trắng nóng, tia sao dài ngắn xen kẽ, quầng xanh băng tắt hoàn toàn vào nền đen thuần `#000000`, không có bông tuyết).
- **Tệp đổi trong repo:** chỉ cập nhật phiếu `docs/handoff/040-a-phao-hoa-tuyet.md`. Không tạo/sửa file code, scene, prefab, `.meta` hay chép ảnh vào dự án (Claude tự chép từ thư mục brain).
- **Kiểm tra & kết quả:** đã đọc 3 ảnh tham chiếu trong `Logs/agy/ref-firework/`; subagent `image-generator` đã kiểm trực quan sau khi tạo và xác nhận nền đen thuần `#000000`, không bị cắt mép, không chữ/khung/bông tuyết (trên `fw040_flash`).
- **Lệch kế hoạch (trong giới hạn gọi 1 lần/ảnh):**
  1. Công cụ `image-generator` xuất đuôi `.jpg` kèm timestamp thay vì `.png` đúng tên.
  2. `fw040_ball`: thân quả cầu chiếm khoảng ~58% bề ngang (phiếu ghi ~45%).
  3. `fw040_flash`: có 24 tia xen kẽ (12 dài, 12 ngắn) thay vì 12–16 tia.

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- **Chưa kiểm:** kích thước pixel thực tế và giá trị RGB từng góc/mép bằng script hoặc mở xem trực tiếp ở agent cha (bị sandbox chặn đọc thư mục `brain/`); chưa kiểm hiển thị trong Unity (bậc V3 do Claude gắn vào game và chụp cho người làm xem).
- **Gợi ý cho Claude:** khi chép vào dự án và đổi sang PNG, nên kiểm biên nén JPEG gần vùng đen `#000000` (clamp ngưỡng tối nhỏ như `<= 4` về `0` nếu cần cho Additive) và thu tỉ lệ hoặc giữ nguyên `fw040_ball` (~58% bề ngang) nếu quầng chưa chạm mép.

## Bạn cần hiểu
- Ảnh hiệu ứng dùng chế độ hòa trộn cộng sáng (Additive) trong Unity cần nền đen thuần `#000000` vì đen = giá trị 0 (trong suốt khi cộng màu), còn nền trắng hay xám ở mép sẽ lộ khung hình vuông trên màn hình game.
- Ảnh xuất từ `image-generator` là `.jpg` có thể mang nhiễu nén rất nhỏ (giá trị 1–3) trên nền đen, nên bước hậu kỳ khi Claude đưa vào `Assets/_Project/Art/` nên kiểm tra mép để đảm bảo hòa trộn sạch.

## Trao đổi
2026-12-03 · Claude → Antigravity · [BÀN GIAO]: tạo 3 ảnh ở trên. Chỉ trả lời đường dẫn ảnh đã tạo hoặc lỗi.
2026-12-03 · Claude → Antigravity · [BÀN GIAO]: người làm bảo vẽ lại. Chỉ tạo `fw040_ball` (nền PHẢI đen thuần #000000, lần trước ra nền trắng nên hỏng) và `fw040_flash`. Không tạo lại `fw040_bits`.
2026-12-03 15:56 · Antigravity → Claude · [BÀN GIAO]: đã tạo lại 2 ảnh bằng `image-generator` (1 lần/ảnh, ảnh AI tạo): `fw040_ball` (`C:\Users\ASUS\.gemini\antigravity-cli\brain\61277d1f-4cf3-4cf6-a2db-0f367473cec5\fw040_ball_1796288164406.jpg`) và `fw040_flash` (`C:\Users\ASUS\.gemini\antigravity-cli\brain\61277d1f-4cf3-4cf6-a2db-0f367473cec5\fw040_flash_1796288165338.jpg`). Lưu ý: đuôi `.jpg`, `fw040_ball` thân ~58% ngang, `fw040_flash` 24 tia; chưa kiểm được pixel thực tế do sandbox chặn đọc thư mục brain, nhờ Claude chép/chuyển PNG và kiểm V3.
2026-12-03 · Claude → Người làm · [BÁO]: đã gắn và chụp (V3 chờ người làm xem). Lệch được chấp nhận: cầu to hơn, chớp nhiều tia hơn; hạt cắt từ ảnh lần 1.
