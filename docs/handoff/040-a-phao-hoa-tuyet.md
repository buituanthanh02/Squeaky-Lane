# 040-a — Ảnh pháo hoa tuyết cho Đóng băng     Cỡ: S     Trạng thái: Đang làm
Đang cầm: Antigravity        AI tham gia: Claude, Antigravity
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

## Trao đổi
2026-12-03 · Claude → Antigravity · [BÀN GIAO]: tạo 3 ảnh ở trên. Chỉ trả lời đường dẫn ảnh đã tạo hoặc lỗi.
