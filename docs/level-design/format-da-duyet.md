# Format màn đã được người làm duyệt

Chỉ ghi những gì **người làm đã nói là được**. Claude và công cụ sinh không tự thêm vào đây.
Bản chụp JSON nằm ở `da-duyet/` để không mất khi sinh lại màn.

## Luật xếp màn `[duyệt 04/12]`
1. Mỗi cơ chế là một chặng: rất dễ → tăng dần → màn nền có công thức → một màn khó → mới sang cơ chế kế.
2. Màn khó là bài thi của thứ đã học ngầm qua các màn trước (không dạy bằng lời). Thiếu màn tập thì người chơi thấy khó đột ngột.
3. Bàn xoay: dùng thoải mái ở màn dễ. Màn khó chỉ dùng khi xe tới bàn một cách tự nhiên, không bắt xếp xe chỉ để canh vị trí.
4. Siêu khó: ghép nhiều cơ chế quanh một bệ ở giữa, setup kiểu F1 để độ khó không nổ.
5. **Mỗi cơ chế kết chặng bằng một màn khó riêng của cơ chế đó** `[duyệt 07/12]`: màn rộng (11×11, nhiều xe) dựng bằng `tools/levelgen/ch2/mega.js`, chỉ cơ chế sẵn có. Các màn combo khó (212, 217, 223, 230) giữ nguyên. Đã có: nước (241), bàn xoay (242), đèn (243, hiện là đèn+bàn xoay, xem vòng 7 phiếu 041), xe tải (244), cổng dịch chuyển (245) — dựng bằng `mega2.js`, **chờ người làm chơi thử và lọc**.

## F1. Bệ xoay dưới cổng nước (màn nền, dạy cách setup)
- File: `da-duyet/level_220.json` · id 220 · hiện là **2-9** · 6×6 · 19 nước.
- **Vì sao được:** dễ hơn tên "siêu khó" cũ; có bệ sẵn nên người chơi học được cách sắp đặt.
- **Bố cục:** bàn xoay 2×2 đặt ngay dưới cổng nước ở mép trên, xe bẩn (A, D) đã đứng sẵn trên bàn.
- **Công thức lặp:** xoay cho xe hướng lên → rửa ở cổng nước → về cổng màu.

```
.  .  B  .  .  .
.  .  B  D* D* .
.  F  F  A* A* .
.  .  G  C  .  .
.  .  G  C  .  .
.  .  E  E  H  H        * = ô thuộc bàn xoay; A, D dính bùn
```

## F2. Bãi tải chật (màn khó sau chặng xe tải)
- File: `da-duyet/level_217.json` · id 217 · hiện là **2-20** · 6×7 · 17 nước.
- **Vì sao giữ:** khó đúng kiểu, **nhưng bắt buộc có màn tập "cầu thang" đứng trước** (xe này đỗ làm điểm dừng cho xe kia).
- **Lõi:** đầu màn chừng 6 nước chỉ để đỗ xe tựa nhau, rồi xe tải mới húc được và bãi mới tháo ra.
- Bàn xoay cũ đã bỏ vì lời giải không dùng.

```
C  C  .  .  .  .
B  .  .  .  .  .
B  .  .  A  A  A        A = xe tải
J  I  I  .  .  .
J  E  E  .  .  .
F  G  D  H  H  .
F  G  D  .  .  .
```

## F3. Cổng bị chiếm (màn khó sau chặng cổng dịch chuyển)
- File: `da-duyet/level_223.json` · id 223 · hiện là **2-25** · 6×7 · 14 nước · 1 đèn, 1 cặp cổng tường.
- **Vì sao được:** màn khó tốt, đặt sau màn siêu khó đầu tiên và sau khi đã giới thiệu cổng.
- **Lõi:** dọn lớp ngoài theo đúng thứ tự, cổng dịch chuyển chỉ dùng ở nước cuối.
- Lưu ý đo máy: đi bừa vẫn thắng khoảng 67%.

```
.  E  .  .  .  .
.  E  .  J  .  .
.  C  .  J  .  .        đèn ở hàng 2, cột 3
.  C  H  D  D  G
I  I  H  .  .  G
.  F  B  B  A  A
.  F  .  .  K  K        cổng tường: trái hàng 7 ↔ trên cột 6
```

## Đã loại
- id 226 "Rửa trước đã" (đi thứ tự nào cũng thắng) và id 240 "Không cơ chế" 11×11: người làm bỏ qua 07/12. File 226 còn, 240 đã xóa (sinh lại được bằng `mega.js`).
- id 225 (2-25 cũ): chỉ xếp thứ tự màu, "chẳng có gì".

## Chờ người làm lọc (thứ tự đang chơi, 07/12)
Ghi nhận xét vào cột cuối, hoặc cứ nói trong chat. Bỏ khỏi dãy 07/12 (file còn): 227, 210, 229, 218.

| Màn | id | Tên | Ghi chú | Nhận xét |
|---|---|---|---|---|
| 2-1 | 201 | Lấy xe làm cọc |  | |
| 2-2 | 202 | Ai đi trước |  | |
| 2-3 | 203 | Rửa rồi mới về |  | |
| 2-4 | 232 | Cẩu xe | chép từ 107 | |
| 2-5 | 241 | Bãi rửa lớn (super) | mới, 11×11 | |
| 2-6 | 205 | Xoay một cái |  | |
| 2-7 | 206 | Xoay để đi rửa |  | |
| 2-8 | 220 | Bến xoay | đã duyệt (F1) | |
| 2-9 | 242 | Bãi xoay lớn (super) | mới, 11×11, 4 bàn xoay | |
| 2-10 | 212 | Mở cửa ngoài (hard) |  | |
| 2-11 | 209 | Đèn làm cọc |  | |
| 2-12 | 211 | Đỗ đúng nhịp |  | |
| 2-13 | 231 | Nhịp đèn (hard) | mới | |
| 2-14 | 243 | Bãi đèn lớn (super) | mới, 11×11, đèn làm cọc cho bàn xoay | |
| 2-15 | 213 | Cú húc đầu tiên |  | |
| 2-16 | 214 | Húc lên bàn xoay |  | |
| 2-17 | 228 | Hai bậc thang | mới | |
| 2-18 | 215 | Có chỗ mới đẩy |  | |
| 2-19 | 217 | Bãi tải chật (hard) | giữ (F2) | |
| 2-20 | 244 | Bãi tải lớn (super) | mới, 11×11, 4 xe tải | |
| 2-21 | 230 | Bến xoay trung tâm (super) | siêu khó | |
| 2-22 | 216 | Đi cửa sau |  | |
| 2-23 | 222 | Hai đường vòng |  | |
| 2-24 | 223 | Cổng bị chiếm (hard) | đã duyệt (F3) | |
| 2-25 | 245 | Bãi cổng lớn (super) | mới, 11×11, 3 cặp cổng tường | |
