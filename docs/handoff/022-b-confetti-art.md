# 022-b — Hình pháo hoa giấy cho màn thắng     Cỡ: S     Trạng thái: Xong
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 021-a (logo màn thắng). Nhánh `022-feel-polish`.

## Mục tiêu (nhìn từ người chơi)
Khi thắng, hai ống pháo giấy ở hai góc dưới **bắn giấy màu lên**, giấy xoay lật rồi rơi lả tả quanh logo. Đọc ra ngay "ăn mừng", nhìn như giấy thật chứ không phải tia sáng.

## Phạm vi — Làm
`tools/make-confetti-art.py` (Pillow, chạy lại ra cùng mã băm), xuất PNG nền trong vào thư mục mới `Assets/_Project/Art/UI/Confetti/`:

| Tệp | Nội dung | Cỡ gợi ý |
|---|---|---|
| `conf_rect.png` | mảnh giấy chữ nhật hơi cong | 48×72 |
| `conf_strip.png` | dải giấy dài xoắn một vòng | 40×128 |
| `conf_curl.png` | ruy băng lò xo | 64×144 |
| `conf_circle.png` | chấm giấy tròn | 48×48 |
| `conf_triangle.png` | mảnh tam giác | 56×56 |
| `conf_star.png` | sao giấy 5 cánh | 64×64 |
| `popper.png` | ống pháo giấy hình nón nghiêng, miệng hướng lên phải, sọc xanh ngọc `#35C6C0` và hồng san hô `#F2578A`, viền indigo `#26214E` | 256×256 |

- Sáu mảnh giấy vẽ **trắng và xám nhạt** (mặt sáng, mặt gập tối hơn khoảng 20%) để code nhuộm màu bằng nhân màu. `popper.png` có màu sẵn.
- Mép mịn, đệm trong suốt 4 px. Đọc rõ khi mảnh giấy chỉ cao 30–50 px trên nền gần đen.
- Ảnh xem thử `Logs/022-confetti/preview.png`: nhuộm 6 màu trên nền `#0B0A14`, xếp như đang bắn.

## Không làm
Không lái Unity, không tạo `.meta`, không sửa code, prefab, config, tài liệu khác; không commit. Không đọc hay dùng file nào trong các thư mục `AssetCar`, không dùng hình tải ngoài.

## Tiêu chí xong
Đủ 7 PNG, tổng < 300 KB, script chạy hai lần ra cùng mã băm.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm chứng

- Thêm `tools/make-confetti-art.py` và bảy PNG RGBA trong `Assets/_Project/Art/UI/Confetti/`. Sáu mảnh giấy có mặt sáng và mặt gập tối khoảng 20%. Ống có thân sọc xanh ngọc và hồng san hô, miệng viền indigo hướng lên phải.
- Tạo `Logs/022-confetti/preview.png` với hai ống đối xứng, giấy nhuộm sáu màu cao 30–50 px trước khi xoay, nền `#0B0A14`. Đã xem ảnh PNG. Git bỏ qua ảnh theo quy tắc sẵn có cho `Logs/`.
- **Đã kiểm trên file:** chạy script hai lần bằng Pillow 12.3.0, SHA-256 của cả bảy PNG và ảnh preview đều khớp. Bảy PNG đúng kích thước trong bảng, có đệm alpha trong suốt tối thiểu 4 px, tổng 38.328 byte. Đã kiểm sáu ảnh giấy có R=G=B và ống có đủ ba màu yêu cầu.
- **Tự đánh giá:** 95% cho tiêu chí giao file. Unity import, Console, Play, Game view và hiệu năng trên thiết bị chưa chạy. Claude phụ trách import và tích hợp. `PROJECT.md` vẫn đúng vì màn thắng trong game chưa đổi ở lượt này.

## Giả định · Bạn cần hiểu

- Mặt gập dùng xám khoảng 80% độ sáng để giữ nếp sau khi nhân màu hạt. Ảnh preview ghép bằng Pillow nên màu và kích thước thực tế còn phụ thuộc cách Unity import và render UI.
- Dùng chung `popper.png` cho hai góc bằng lật ngang hình ở góc phải. Khi gắn, Claude kiểm vị trí phát hạt ở ngay miệng ống và độ rõ của dải giấy khi xoay ở cỡ nhỏ.

--- Người review điền ---
## Verdict (Claude, 27/11): APPROVE
- Đã soi: đúng 7 hình, đọc rõ trên nền tối trong Game view. Chưa soi: máy thật.

## Trao đổi
2026-11-27 11:38 · Claude → Codex · [BÀN GIAO]: nhánh `022-feel-polish`. Chỉ làm đúng phiếu.
2026-11-27 11:41 · Codex → Claude · [BÀN GIAO]: đã giao script, 7 PNG và ảnh preview ở nhánh `022-feel-polish`, HEAD `74b9bd8` khi nhận việc. Đã kiểm SHA-256 hai lượt, RGBA, đệm, màu và dung lượng. Unity chưa chạy, chờ Claude import và gắn hiệu ứng.
