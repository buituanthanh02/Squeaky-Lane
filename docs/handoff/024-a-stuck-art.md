# 024-a — Hình hộp Kẹt xe, hộp Thất bại và khung hộp thoại có bóng     Cỡ: M     Trạng thái: Xong
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 024. Nhánh `024-stuck-popup`.

## Mục tiêu (nhìn từ người chơi)
Kẹt xe là thấy ngay **một chiếc xe buồn khóc** và hiểu mình sắp mất tim. Mọi hộp thoại có **khung dày dặn, có bóng và vát cạnh** như game puzzle phát hành, thay khung chỉ có viền phẳng.

## Phạm vi — Làm
`tools/make-stuck-art.py` (Pillow, chạy lại cùng mã băm), PNG nền trong. Hình tự vẽ hoàn toàn, cùng nét với `Art/UI/Reward` và `Art/UI/Profile`. Có thể mở các khung hiện tại để lấy bảng màu: `Art/UI/Library/bg_popup_blue.png`, `bg_header_blue.png` (giữ nhận diện **xanh dương + viền kem**).

### A. `Assets/_Project/Art/UI/Stuck/`
| Tệp | Nội dung | Cỡ |
|---|---|---|
| `car_cry.png` | xe đồ chơi màu hồng nhìn chếch trước, **đang buồn khóc**: hai **đèn pha là mắt** rưng rưng, nước mắt chảy thành giọt, **lưới tản nhiệt là miệng mếu**, thân hơi xệ, vài vệt bùn, vũng nước mắt nhỏ. **Không vẽ mặt lên kính** (quy tắc dự án). Đọc rõ khi thu còn ~400 px ngang | 640×440 |
| `heart_broken.png` | trái tim đỏ bóng nứt đôi, chữ **-1** trắng to viền đỏ đậm ở giữa; đọc rõ ở ~120 px | 360×320 |

### B. `Assets/_Project/Art/UI/Frames/`  (đúng số đo, code sẽ bù lề theo các số này)
Quy ước lề: **phần thân nhìn thấy** cách mép ảnh **trái 16, phải 16, trên 12, dưới 28 px**; phần lề chỉ chứa bóng đổ mềm (lệch xuống ~14 px, mờ ~14 px, đen alpha ~0,35).

| Tệp | Nội dung | Cỡ | 9-slice (L,R,T,B px) |
|---|---|---|---|
| `panel_blue.png` | thân bo góc bán kính ~56: viền ngoài mảnh nâu đậm, **vành kem dày ~12 px có vát sáng/tối**, mép dưới dày hơn (khối 3D) , lòng xanh dương `#1A6CFF` có **bóng trong** đậm dần sát vành (mạnh ở cạnh trên) và vệt sáng nhẹ sát đáy | 256×256 | 88,88,84,100 — lòng giữa **phẳng một màu** để kéo giãn không sọc |
| `panel_header.png` | dải tiêu đề hình thang bo góc (cùng dáng `bg_header_blue`), xanh đậm hơn thân, vành kem, vát và bóng như trên | 640×224 | 140,140,90,100 — kéo ngang không méo |
| `panel_inset.png` | ô lõm bên trong hộp: xanh đậm `#1257D8`, **bóng trong** ở cạnh trên và hai bên, viền sáng mảnh ở cạnh dưới; **không** bóng đổ ngoài, thân sát mép ảnh (lề 0) | 128×128 | 48,48,48,48 |

### C. Xem thử
`Logs/024-art/preview.png`: ghép (bằng 9-slice thật trong script) một hộp 780×1000 gồm `panel_blue`, `panel_header` có chữ "Kẹt xe rồi!", `panel_inset` chứa `car_cry`, dòng "Chơi lại sẽ mất 1 tim" cạnh `heart_broken` nhỏ, hai nút giả. Font `Art/UI/Fonts/Baloo2-ExtraBold.ttf`. Thêm bản thu 40%.

## Không làm
Không lái Unity, không tạo `.meta`, không sửa code/prefab/config/tài liệu khác, không commit, không đọc thư mục `AssetCar`, không dùng hình tải ngoài.

## Tiêu chí xong
Đủ 5 PNG đúng cỡ và lề, kéo 9-slice không sọc, tổng < 900 KB, chạy lại khớp mã băm.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm chứng

- `tools/make-stuck-art.py` vẽ các lớp màu và đường cong bằng Pillow, xuất PNG trong suốt và chỉ ghi lại file khi byte thay đổi.
- `Assets/_Project/Art/UI/Stuck/` có `car_cry.png` và `heart_broken.png`. Xe có mắt ở đèn pha, miệng mếu ở lưới tản nhiệt, nước mắt và vệt bùn. Tim tách đôi và có số `-1`.
- `Assets/_Project/Art/UI/Frames/` có `panel_blue.png`, `panel_header.png` và `panel_inset.png`. Preview 9-slice ở `Logs/024-art/preview.png` (780×1000) và `Logs/024-art/preview-40.png` (312×400).
- **Đã kiểm ngoài Unity:** cả 7 ảnh đúng kích thước và định dạng RGBA. 5 sprite tổng cộng 246.363 byte. Chạy lại bằng Pillow 12.3.0 khớp SHA-256 của cả 7 ảnh. Phần thân 3 khung đúng lề và lòng giữa mỗi khung có đúng một màu. Đã xem cả hai preview. Tại đường nối trên các trục được kéo, chênh lệch tối đa 1/255 trên mỗi kênh sau khi nhân alpha.

## Giả định · Chưa kiểm

- Dải tiêu đề kiểm kéo ngang ở chiều cao 224 px theo phiếu. Khi gắn vào Unity, Claude cần giữ chiều cao theo tỉ lệ pixel của Canvas để hai cạnh chéo giữ dáng. Kéo riêng chiều dọc theo 9-slice sẽ làm đổi độ dốc của đoạn cạnh bên giữa hai đường cắt.
- **Chưa chạy V2/V3 trong Unity:** import, cấu hình Sprite, Console, Play và hiển thị trên máy. Claude tiếp nhận phần kiểm tích hợp và các `.meta` do Unity sinh khi import. Tự tin 95% đối với đầu ra PNG ngoài Unity.
- `PROJECT.md` vẫn mô tả UI đang chạy. Bộ PNG mới đang chờ nối vào UI ở việc 024.

## Bạn cần hiểu

- 9-slice giữ góc và kéo dài phần giữa. Giữ màu giữa phẳng giúp vùng kéo giãn liền với góc và cạnh.
- Hai khung ngoài có lề bóng trái/phải 16, trên 12, dưới 28 px. Khi căn nội dung theo phần thân, chừa lề trên và dưới theo hai số riêng để bóng đổ không làm lệch tâm nhìn.

--- Người review điền ---

## Verdict: APPROVE (Claude 27/11)
- **Đã soi:** ảnh xem thử; 5 PNG trong Game view sau khi gắn (hộp Kẹt xe, Thất bại, Tạm dừng, Thắng, Cài đặt, Chọn màn) ở 1284×2778; mặt xe không vẽ lên kính; vùng file đúng phiếu.
- **Chưa soi:** máy thật; màn tỉ lệ khác.

## Trao đổi
2026-11-27 14:25 · Claude → Codex · [BÀN GIAO]: nhánh `024-stuck-popup`. Chỉ làm đúng phiếu; người làm có thể đang Play, không đụng Unity.
2026-11-27 14:23 · Codex → Claude · [BÀN GIAO]: Đủ 5 PNG, script và hai preview trên `024-stuck-popup` (HEAD `3f22000`). Đã kiểm cỡ, lề, 9-slice ngoài Unity, dung lượng và SHA-256. Còn Claude import, gắn và kiểm trong Unity.
2026-11-27 · Claude → người làm · [BÁO]: đã gắn, chờ chơi thử.
