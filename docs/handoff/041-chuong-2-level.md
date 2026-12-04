# 041 — Chương 2: 25 màn thử mạch độ khó     Cỡ: L     Trạng thái: Đang làm
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 029 (bộ 25 màn phát hành, giữ nguyên)

## Mục tiêu
Người chơi thử một bộ 25 màn mới (2-1 … 2-25) để cảm được tiến trình: phần lớn màn dễ, màn khó xen vào và dồn về cuối;
màn khó có ít cách giải, phải khai thông từ ngoài vào, cơ chế đẩy/xoay lo nốt khi đã có chỗ trống.

## Yêu cầu của người làm (04/12)
- 25 màn mới, tên 2-1, 2-2…, tách khỏi bộ hiện tại. Không dùng cọc.
- Đa phần dễ, cuối có màn khó. Khó và siêu khó: số cách giải giới hạn, có thể dùng bãi rộng nhiều xe.
- Phân tích kĩ dòng game "sand block" (dễ xen khó, cơ chế mở khóa lẫn nhau) rồi mới thiết kế.

## Phạm vi
Làm: 25 file màn, công cụ sinh/kiểm `tools/levelgen/ch2/`, chuyển chương trong bảng DEV, nhãn "2-N".
Không làm: đổi luật, thêm cơ chế mới, đổi hình/UI, đổi bộ 101–125, đổi bản đồ Chọn màn.

## Phân tích tham chiếu
Chưa chắc "sand block" là game nào của Rollic: Sand Blocks hay Color Block Jam. Dùng cả hai.
Nguồn mỏng; không tìm thấy lịch mở khóa hay tỉ lệ màn khó chính thức.

Đọc được từ nguồn:
- Color Block Jam, trang trợ giúp chính thức: vật cản đa số là "cái khóa mở bằng tiến độ" (băng mở sau khi dọn N khối,
  xích mở bằng chìa trên khối khác, dây cắt bằng kéo, cửa nút bấm, rèm/barie đổi sau mỗi khối ra).
  <https://rollic.helpshift.com/hc/en/24-color-block-jam/faq/1234-obstacles-in-color-block-jam/>
- Sand Blocks, bài phân tích bên thứ ba: 12 màn đầu đều thường, màn khó xuất hiện thưa ở 12–20 rồi dày dần.
  <https://www.gamigion.com/4m-iap-in-30-days-how-rollics-sand-blocks-redefined-the-block-puzzle-category-it-invented/>
- Bách khoa bên thứ ba (chưa kiểm chứng): nhịp "3 màn đổi một mức khó".
  <https://baike.baidu.com/en/item/Color%20Block%20Jam/5147735>
- Đánh giá của người chơi: màn khó bị chê vì đồng hồ quá gắt hơn là vì câu đố.

Suy luận của Claude (không phải nguồn):
1. "Cơ chế mở cho nhau" = mỗi vật cản biến bài toán chỗ trống thành **đồ thị phụ thuộc**: muốn B thì phải xong A.
2. Màn khó khó vì **phễu hẹp**: đầu màn chỉ một hai thứ nhúc nhích được, dọn lớp ngoài mới tới lớp trong.
3. Màn dễ xen giữa để người chơi thấy mình mạnh lên, đồng thời là chỗ giới thiệu công cụ cho màn khó sau.
4. Không chép phần ép giờ.

## Ánh xạ sang Squeaky Lane (không thêm cơ chế)
| Mở khóa | Bằng |
|---|---|
| Làn ra cổng | xe lớp ngoài rời đi |
| Xe dính bùn ra được cổng màu | đưa nó qua cổng nước trước |
| Xe tải húc được | cả hàng phía sau còn một ô trống |
| Bàn xoay xoay được | ô đích của phép xoay đã trống |
| Cổng tường chui được | thân xe có chỗ ở cửa ra |
| Đèn đỏ thành xanh | bất kỳ thao tác nào khác, kể cả xoay bàn/trụ |

## Nhịp 25 màn
Chặng A 2-1…2-7 (nền, nước, bùn, xoay; đỉnh 2-7) · B 2-8…2-12 (đèn; đỉnh 2-12) · C 2-13…2-17 (xe tải; đỉnh 2-17) ·
D 2-18…2-25 (cổng, trụ; đỉnh 2-20, 2-23, 2-25). Dễ/vừa 19 màn, khó 4 (7, 12, 17, 23), siêu khó 2 (20, 25).

## Cách đo "ít cách giải" và "ngoài vào trong"
- **ra ngay**: số xe ra bãi được bằng một nước ở thế đầu.
- **phễu a/b/c/d**: có bao nhiêu tập xe khác nhau có thể là 1/2/3/4 xe ra đầu tiên. Số nhỏ = phải gỡ đúng thứ tự.
- **ngoài→trong**: xe ra ở nửa sau nằm sâu hơn xe ra ở nửa đầu bao nhiêu ô.
- **late**: xe tải/bàn xoay/cổng chỉ dùng lần đầu sau khi đã có vài xe ra.
- Số này đo đường ngắn nhất và thế đầu; **không** chứng minh người chơi thấy khó. Phải chơi thử.

## Tiêu chí xong (V2, một phần V3)
25 màn nạp được, solver C# giải đúng `minMoves` trong ≤ 300000 thế; test EditMode xanh; Console sạch;
Play chương 2 và đổi qua lại chương 1; ảnh Game view bãi lớn nhất. Người làm chơi thử trước khi commit/merge.

## Thứ có thể cắt
Bãi 7×7 (hạ 2-25 về 6×7); trụ xoay 2-19.

## Đã làm (04/12)
- 25 màn `level_201…225` (Resources và LevelDesign), `chapter2_order.json`.
- DEV → Màn chơi: nút Chương 1 / Chương 2; nhãn "2-N" ở trang chủ, ô bản đồ, HUD, bảng màn.
- `tools/levelgen/ch2/`: luật bản nhanh (khớp `logic.js` 854.537 nước / 3.048 bãi), sinh leo đồi, dựng file.
- **2-20 và 2-25 là bản mượn tạm** (mượn yêu cầu của 2-12 và 2-7) vì chưa sinh xong.

## Test và kết quả
- EditMode: 828 đạt, 0 lỗi, 1 bỏ qua (đo hiệu năng, Explicit). `Chapter2LevelsTests` thêm sau: 26/26 đạt.
- Play: đổi 1↔2 được, menu hiện "MÀN 2-1", 2-23 (6×7, 11 xe) vẽ đúng, Console sạch.
- Chưa: chơi tay từng màn, máy Android, bản đồ Chọn màn ở chương 2 (chưa xem ảnh).

## Chưa đạt / cần biết
- Đi bừa vẫn thắng: 2-7 97%, 2-23 67%, 2-25 (tạm) 78% (60 nước ngẫu nhiên, 100 lượt). Phễu hẹp không đủ làm khó
  khi nước đi nào cũng lùi lại được; muốn khó thật cần thế kẹt (bùn, vũng bùn, nước, đẩy tải) và chỉ tiêu "đi bừa".
- 2-12 và 2-20 đi bừa 0%.
- 2-17, 2-23 chưa đạt chỉ tiêu (xe ra được ngay, độ sâu ngoài→trong).
- Chương 2 không có lời dạy; booster mở theo vị trí như chương 1.

## Bạn cần hiểu
- Màn là dữ liệu: thêm chương chỉ cần một file thứ tự và các file màn, luật không đổi.
- Sao lưu theo id (201–225) nên hai chương không đè sao nhau.
