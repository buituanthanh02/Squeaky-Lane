# 029-a — Khay màn theo độ khó, icon booster, bàn tay và khung hướng dẫn — BẢN NHÁP ĐỂ DUYỆT     Cỡ: M     Trạng thái: Đang làm
Đang cầm: Codex        AI tham gia: Claude, Codex
Liên quan: 029 (việc chính), 025-c (chất liệu 3D mờ), 027-a (nút viền kem). Nhánh `029-boosters-levels`.

## Mục tiêu (người chơi thấy gì)
Nhìn trang chủ biết ngay màn sắp chơi là Thường, Khó hay Siêu khó qua một khay có viền đầy đủ; bốn booster có icon riêng hợp game rửa xe đồ chơi; ô khóa, bàn tay và khung hướng dẫn cùng một bộ.

## Tham chiếu phong cách (mở xem được)
`Assets/_Project/Art/UI/Buttons/btn_green.png`, `btn_blue.png` (viền kem, bóng, mờ lì); `Assets/_Project/Art/UI/Frames/panel_blue.png`; `Assets/_Project/Art/UI/Reward/coin_3d.png` (khối đồ chơi mờ lì, sáng êm từ trên trái, không đốm trắng gắt).
Ảnh game hiện tại để ghép thử: `Logs/028/21-trang-chu.png` (1284×2778, trang chủ), `Logs/028/27-zoom-man19.png` (đang chơi).
**Cấm** mở, tham chiếu hay chép file trong `Art/UI/AssetCar`. Không lấy hình, logo hay bố cục chi tiết của game khác. Không chữ nào trong sprite (chữ do game vẽ).

## Phạm vi — Làm
Dùng **ImageGen có sẵn** cho hình khối 3D; Pillow cho khung 9 mảnh, tách nền, đổi cỡ, ghép. Mọi đầu ra vào **`Logs/029-art/ui/`**, PNG RGBA nền trong suốt thật. Hình cùng nhóm phải **cùng dáng**, chỉ đổi màu/chi tiết (tạo bản gốc rồi chỉnh từ chính nó).

### 1. Khay số màn ở trang chủ (quan trọng nhất)
`tray_normal.png`, `tray_hard.png`, `tray_super.png` — **960×560**. Một cái khay trưng bày nhìn hơi từ trên (như khay đồ chơi / bệ trạm rửa xe), **viền đầy đủ bốn cạnh**, dày, có khối, lòng khay phẳng sạch ở giữa (vùng trống ít nhất 560×200 để game ghi "MÀN 12" và độ khó). 
- Thường: xanh ngọc trạm rửa + viền kem (`#27C4C4` / `#FFF9E4`), vài bọt xà phòng ở góc.
- Khó: đỏ cam (`#FF5C50` → `#C81E2E`), viền kem ngả vàng, thêm đinh tán/sọc cảnh báo nhẹ, chỗ gắn huy hiệu ở giữa mép trên.
- Siêu khó: tím đêm (`#4A2A9A` → `#1E1250`), viền vàng, vài tia sét/ngôi sao sắc, cùng chỗ gắn huy hiệu.
Cả ba cùng kích thước, lòng khay cùng vị trí (ghi tọa độ vùng trống vào phiếu).

### 2. Huy hiệu độ khó
`badge_hard.png`, `badge_super.png` — 384×384. Đầu lâu **hoạt hình dễ thương** kiểu đồ chơi (mặt tinh nghịch, không rùng rợn); Siêu khó thêm sừng nhỏ hoặc vương miện gai, nền khiên tím. Đọc rõ ở 96 px.

### 3. Ô ở trang Chọn màn
`cell_hard.png`, `cell_super.png` — 256×256, **9 mảnh** biên Unity (trái, dưới, phải, trên) = (80, 88, 80, 72), cùng alpha; ô chữ nhật bo góc, đỏ (khó) và tím đêm (siêu khó), có gờ đáy như ô xanh trong `Logs/028/19-chon-man.png`.

### 4. Icon booster (không khung) — 512×512, đọc rõ ở 128 px
- `ic_boost_undo.png`: mũi tên vòng **ngược chiều kim đồng hồ** (đầu mũi tên bên trái), khối kem vàng mập.
- `ic_boost_freeze.png`: đồng hồ báo thức xanh bị đóng băng, vài tinh thể đá.
- `ic_boost_crane.png`: móc cẩu/càng gắp vàng với dây cáp, đang kẹp một chiếc xe đồ chơi nhỏ màu hồng.
- `ic_boost_solve.png`: đũa phép (cán sọc kem–xanh ngọc, ngôi sao vàng) kèm ba mũi tên nhỏ chỉ hướng chạy — nghĩa "chơi hộ 3 nước". Không chữ số.

### 5. Ô booster và dấu phụ
- `slot_on.png`, `slot_locked.png` — 320×320, cùng alpha: ô vuông bo góc viền kem như nút; BẬT lòng xanh lá; KHÓA lòng xám xanh chìm.
- `ic_lock.png` 256×256 (ổ khóa vàng mờ lì). `lock_tag.png` 288×128 (thẻ nhỏ tím sẫm bo tròn để game ghi "Màn 7").
- `badge_count.png` 128×128 (tròn đỏ viền kem), `badge_plus.png` 128×128 (tròn xanh lá viền kem, dấu + trắng) — dùng khi hết lượt.

### 6. Hướng dẫn
- `hand.png` 384×384: bàn tay hoạt hình đeo **găng rửa xe** trắng, cổ găng xanh ngọc, ngón trỏ chỉ **lên chéo trái** (đầu ngón ở gần góc trên trái, ghi tọa độ đầu ngón vào phiếu).
- `banner_tip.png` 768×256, 9 mảnh (96, 96, 96, 96): băng hướng dẫn nền kem viền cam vàng, lòng sạch.
- `unlock_rays.png` 1024×1024: chùm tia sáng tỏa mềm vàng nhạt trên nền trong suốt (đặt sau icon ở bảng "Tính năng mới").
- `ribbon_hard.png`, `ribbon_super.png` 1024×320: dải ruy băng đỏ / tím cho băng chữ "MÀN KHÓ" / "SIÊU KHÓ" khi vào màn, lòng sạch.
- `ic_coin_price.png` không cần (dùng `coin_3d.png`).

### 7. Ảnh duyệt (`Logs/029-art/ui/`)
- `preview_home.png`: ghép ba khay lên ảnh trang chủ (che nút "MÀN 20" cũ, khay đặt phía trên một nút xanh "CHƠI"), ba ảnh đặt cạnh nhau, có chữ mẫu Baloo2 (`Art/UI/Fonts`).
- `preview_hud.png`: ảnh đang chơi, thay hai nút đáy bằng **bốn ô** (Hoàn tác bật; ba ô còn lại: một bật có số 3, một hết lượt có dấu +, một khóa ghi "Màn 11").
- `preview_sheet.png`: toàn bộ sprite trên nền `#1A6CFF`, kèm bản thu nhỏ.

## Không làm
Không lái Unity, không tạo/sửa file trong `Assets/`, không sửa code hay tài liệu khác, không commit.

## Tiêu chí xong
Đủ tệp đúng tên và cỡ; nền trong sạch viền (không quầng đen/trắng); ba khay nhìn là một bộ; icon đọc rõ ở cỡ nhỏ. Ghi prompt ngắn gọn.

## Thứ có thể cắt (trước → sau)
`unlock_rays`, ribbon, ô Chọn màn.

--- AI làm điền khi xong ---

--- Người review điền ---
## Verdict

--- Trao đổi ---
## Trao đổi
2026-11-28 18:10 · Claude → Codex · [BÀN GIAO]: chỉ vẽ bản nháp vào `Logs/029-art/ui/`. Claude đang sửa code và cầm Editor.
