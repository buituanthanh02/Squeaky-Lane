# Sổ tay vẽ cho Antigravity (agy) — Squeaky Lane

> Claude đọc lại và cập nhật khi agy làm sai một điều lặp lại. Không phải file quy tắc dự án: thứ tự đọc vẫn `PROJECT.md` → `AGENTS.md` → phiếu. Chưa phải "skill" của agy (chưa kiểm định dạng plugin của nó); phiếu nào cũng nhắc tới file này.

## 1. Trước khi vẽ: nhìn game thật
- Mỗi phiếu hình UI/hiệu ứng có thư mục tham chiếu do Claude chụp trong Unity (không phải ảnh mô tả bằng chữ). Hiện có `Logs/agy/ref-ui/`: `hud-man5.png` (màn chơi bình thường), `hud-man5-bang.png` (lúc đóng băng), `crop-header*.png`, `crop-booster-khay.png`. Ảnh 1440×2560; canvas game là **1080×1920**, nên 1 đơn vị canvas ≈ 1,33 px trong ảnh. Cỡ hình ghi trong phiếu tính theo đơn vị canvas.
- **Nhìn ảnh trước khi vẽ** và ghi vào phiếu: hình sẽ nằm ở đâu, to bao nhiêu px trên ảnh, nền ngay sau nó là màu gì.
- Xe/nhân vật: ảnh chụp prefab ở `Logs/034-agy/ref3d/` và sổ `so-nhan-vat.md`.
- Chỉ đọc Unity qua MCP (`read_console`, `find_gameobjects`). Không Play, không lưu scene, không tạo `.meta`.

## 2. Bảng màu đã đo từ hình có sẵn
| Dùng cho | Màu |
|---|---|
| Băng sáng nhất (lõi tuyết, viền băng) | `#E8FCFF` – `#EBFAFC` |
| Băng vừa (thanh thời gian, mũ băng đồng hồ) | `#84D3EF` – `#8ECEF2` |
| Băng đậm (tinh thể góc, bóng) | `#2E94D4` – `#3C97BC` |
| Nền thanh băng | `#2F6494` |
| Nền phố tím (để thử alpha) | `#A99BC3` |
| Viền đồng hồ tím (để thử alpha) | `#6C3FE0` |
Các màu khác (xu cam, màn xanh ngọc, nút xanh lá, khung kem): lấy mẫu từ ảnh tham chiếu, không đoán.

## 3. Quy tắc
1. **Hình hiệu ứng phát sáng** (quầng, tia, vòng nổ, hạt): viết script Pillow + numpy trong `tools/make-<tên>-art.py` (kiểu `make-wash-art.py`), nền trong suốt thật, alpha mép = 0, không viền đen.
2. **Tranh minh họa** (menu, hộp thoại, nhân vật): dùng công cụ tạo ảnh của agy, **không** thay bằng hình vẽ bằng code (người làm chê là phẳng và rẻ). Công cụ ảnh không chạy được thì dừng và báo.
3. Texture ≤ 1024 px; hiệu ứng nhỏ gom atlas; mỗi phiếu ghi tổng dung lượng.
4. Phải đọc rõ khi nhỏ: hình sẽ hiển thị ~50–130 px trên điện thoại. Lõi sáng đặc, không chỉ quầng mờ.
5. Kiểm trước khi giao: ghép thử lên **hai nền thật** trong bảng trên và lưu `Logs/<việc>/preview.png`; ghi "đã soi / chưa soi".
6. Không chép hình, logo, nhân vật của ai. Không đụng `Assets/_Project/Scripts`, `Play.unity`, `.meta`.
7. Vùng file chỉ nằm ở phiếu; thấy thiếu gì ghi `[HỎI]`.

## 5. Giới hạn của sandbox (đo 02/12, phiếu 036-b) — đọc trước khi nhận việc
agy chạy với `--sandbox` trên Windows nên **không tự chạy được script tạo ảnh**: Python có Pillow/numpy (miniconda của máy) nằm ngoài vùng đọc của nó (`Access is denied`), các bản Python khác thiếu `PIL`/`numpy`, và tiến trình con bị chặn ghi vào `Assets/`. Lần 036-b nó mất khoảng 7,5 phút dò Python rồi viết shim, hết giờ mà chưa ra ảnh.
Đã thử đặt miniconda vào vùng làm việc (`agy --add-dir C:\Users\ASUS\miniconda3`, 02/12): import Pillow 12.3.0 và numpy 2.5.3 chạy được, **nhưng tiến trình con vẫn bị chặn ghi** vào cả `Logs/` lẫn `Assets/` (`PermissionError`). Vậy rào thật là ghi file từ lệnh chạy trong `--sandbox`, không phải vị trí Python.
Cách làm từ giờ: **agy chỉ viết script** (`tools/make-<tên>-art.py`; công cụ `write_file` của nó ghi được) rồi nộp; **Claude chạy script**, import vào Unity và gửi lại ảnh chụp trong game nếu cần chỉnh. Đừng dò Python hay chạy script. Việc nhỏ đặt `AGY_TIMEOUT` 300–400 s.

## 4. Việc Claude làm sau khi agy giao
Import vào Unity (Sprite, không nén lệch màu), gắn vào scene, Play chụp ảnh thật, so với ảnh tham chiếu. agy không biết kết quả trong game: nếu sai cỡ hoặc độ sáng thì Claude gửi lại **ảnh chụp trong game kèm lời nhận xét cụ thể** (đo bằng px và màu), không chỉ "chưa đẹp".
