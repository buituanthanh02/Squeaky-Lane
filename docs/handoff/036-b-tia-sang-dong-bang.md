# 036-b — Hình cho tia sáng Đóng băng (đầu tia, đuôi, vòng nổ)     Cỡ: S     Trạng thái: Xong (Claude tự vẽ)
Đang cầm: Claude        AI tham gia: Claude, Antigravity
Liên quan: 036 (nhánh `036-xe-dep`), 029 (Đóng băng giờ). Claude đã viết `BoosterBeam.cs` và dựng object trong scene; phiếu này chỉ xin **hình**.

## Mục tiêu (nhìn từ người chơi)
Chạm nút Đóng băng thì một tia sáng băng bay từ nút lên đồng hồ rồi nổ một vòng sáng ở đồng hồ. Hiện dùng tạm `Art/UI/Frost/snow_dot.png`: **quá nhỏ và nhạt**, trên màn điện thoại gần như không thấy. Cần ba hình sáng, rõ, cùng tông băng của bộ Frost (trắng ngà `#E8FCFF`, xanh băng `#7FDCFF`, xanh đậm `#2E8FD8`).

## Phạm vi — Làm: ba ảnh PNG nền trong suốt + script tạo chúng. Không làm: sửa code, scene, prefab, tạo `.meta`.
Vùng file được sửa: `Assets/_Project/Art/UI/Beam/` (thư mục mới) và `tools/make-beam-art.py`.
| Tệp | Cỡ | Hình |
|---|---|---|
| `beam_orb.png` | 128×128 | Đầu tia: **lõi trắng nóng đặc** (bán kính ~18% ảnh), quầng xanh băng mềm tắt dần tới mép, mép ảnh alpha = 0. Nhìn rõ được khi chỉ rộng ~50 px trên điện thoại. |
| `beam_star.png` | 128×128 | Đốm đuôi: sao bốn cánh lấp lánh (cánh dọc dài hơn cánh ngang một chút), lõi trắng, quầng xanh nhạt. Dùng nhỏ dần phía sau đầu tia. |
| `beam_ring.png` | 256×256 | Vòng nổ ở đồng hồ: một **vòng mỏng sáng** (dày ~6% ảnh, trắng ở trong, xanh băng ở ngoài) cộng quầng mờ rất nhẹ bên trong, mép ngoài tắt dần. Được phóng từ nhỏ lên to rồi mờ đi. |

## Cách làm
Đây là **hình hiệu ứng phát sáng**, không phải tranh minh họa: viết script Pillow + numpy tạo bằng gradient (công cụ tạo ảnh AI không giữ được alpha sạch cho quầng sáng). Theo kiểu `tools/make-wash-art.py`. Nền trong suốt thật; không viền đen; không chữ.
Ngân sách: mỗi ảnh một lớp, không atlas (chỉ ba ảnh), tổng dưới 120 KB.

## Điều dễ làm sai
- Quầng sáng cắt cứng ở mép ảnh (alpha mép phải về 0).
- Lõi nhỏ và mờ như `snow_dot` (đó chính là lỗi hiện tại).
- Màu ngả tím hoặc xám: phải ra băng trong, sáng.
- Alpha premultiplied sai làm viền đen khi vẽ trên nền sáng: kiểm bằng cách ghép thử lên nền `#A99BC3` (tím nền phố) và `#6C3FE0` (viền đồng hồ), lưu ảnh ghép ở `Logs/036-beam/preview.png`.

## Tiêu chí xong
Ba ảnh đúng tên, đúng cỡ; ảnh ghép thử đọc rõ trên cả hai nền; script chạy lại được (`python tools/make-beam-art.py`).

--- AI làm điền khi xong ---
## Đã làm · Tệp đổi · Kiểm gì và kết quả · Chưa kiểm
Antigravity hết giờ 15 phút (846 s, 323k token), chỉ để lại `tools/make-beam-art.py` dang dở, không có ảnh. Claude tự vẽ: `tools/make-booster-beam-art.py` → `Assets/_Project/Art/UI/BoosterBeam/` (beam_orb 128, beam_star 128, beam_ring 256; 59 KB). Ảnh ghép thử trên `#A99BC3` và `#6C3FE0` đọc rõ ở 50 px (`Logs/036-beam/claude/preview.png`). Đã Play: tia bay đúng nút → đồng hồ. Chưa chụp vòng nổ ở đồng hồ; chưa thử trên máy.

--- Người review điền ---
## Verdict:

## Trao đổi
2026-12-02 · Claude → Antigravity · [BÀN GIAO]: xin ba hình ở trên; Claude đã đặt `Đang cầm: Antigravity`, sẽ nhận lại để import và gắn.
2026-12-02 11:12 · Claude → Antigravity · [BÁO]: có ảnh game thật làm tham chiếu ở Logs/agy/ref-ui/ (hud-man5.png, hud-man5-bang.png, crop-header-bang.png, crop-booster-khay.png; ảnh 1440×2560, 1 đơn vị canvas ≈ 1,33 px) và sổ tay docs/agy-art-guide.md (bảng màu đã đo, cách ghép thử nền). Nếu bạn chưa nộp thì xem ảnh trước khi chốt cỡ lõi sáng.
2026-12-02 11:22 · Claude → Người làm · [BÁO]: agy báo DEADLINE_EXCEEDED (15 phút, chưa ra ảnh); Claude đã tự vẽ ba hình và nhận lại gậy. Bài học: việc nhỏ cũng mất >15 phút khi agy kẹt, lần sau đặt AGY_TIMEOUT ngắn (300–400 s) và có sẵn phương án tự vẽ.
