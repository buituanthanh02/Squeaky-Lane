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

## Góp ý sau khi người làm chơi (04/12) `[người làm đã xác nhận Claude hiểu đúng]`
- Màn khó là bài thi của thứ đã học ngầm qua các màn trước, không phải qua lời dạy.
- Mỗi cơ chế một chặng: rất dễ → tăng dần → màn nền có công thức → một màn khó → mới sang cơ chế kế.
- 2-12 thiếu màn dẫn tới "đưa xe bẩn đi rửa trước" và "xoay hai lần để đổi làn".
- 2-17 thiếu màn tập "cầu thang" (xe này đỗ làm điểm dừng cho xe kia). Lời giải của nó không dùng bàn xoay.
- Bàn xoay: thoải mái ở màn dễ; màn khó chỉ dùng khi xe tới bàn tự nhiên.
- 2-20 (bản mượn) dễ nhờ "bệ": bàn dưới cổng nước, xe bẩn đứng sẵn, một công thức lặp lại → dùng làm màn nền.
- Siêu khó: nhiều cơ chế quanh một bệ giữa, setup kiểu 2-20.
- 2-23 đứng sau siêu khó đầu tiên và sau khi giới thiệu cổng. 2-25 bỏ.

## Để sau, KHÔNG làm trong 041 `[người làm yêu cầu 04/12]` — dự kiến việc 042
Game đang phán trước tương lai nên người chơi không đọc được vì sao:
1. Hết đường thắng thì xe giật, bãi rung, hộp Kẹt xe (`StuckDetector`, `GameBootstrap` Jolt).
2. Sau Hoàn tác xe ở xa nháy đỏ (`UndoWarning`, 040).
3. Đi lại nước đã bị coi là thủ phạm thì bị chặn và nháy lại (`BlockedMoves`, 040).
Hướng đã bàn: bỏ cả ba; cho chơi nốt, chỉ thua khi **không xe nào còn ra được** (`ExitScan`). Đảo quyết định 03/12.
Cần tính: đi qua đi lại trong thế đã chết (đồng hồ, nút Chơi lại), màn không tính giờ, Hoàn tác giới hạn.

## Vòng 2 — xếp lại theo góp ý (04/12)
- Thứ tự mới trong game: nước/bùn 2-1…2-5 · bàn xoay 2-6…2-12 · đèn 2-13…2-14 · xe tải 2-15…2-20 · siêu khó 2-21 · cổng 2-22…2-25.
- Màn mới: 226 (2-5), 227 (2-9), 228 (2-17), 229 (2-19), 230 (2-21). 220 đổi tên "Bến xoay", hạ thành thường. 217 bỏ bàn xoay thừa (vẫn 17 nước).
- Bỏ khỏi thứ tự (giữ file): 207, 208, 219, 221, 225.
- Công cụ: `lessons.js` (kiểm lời giải đúng kỹ thuật), `compose.js` (ghi thứ tự, thay `build.js --write`).
- Kiểm: `logic.js`, bộ luật nhanh và `Solver` C# trong Editor giải đúng `minMoves` 25/25; Console sạch. **EditMode test chưa chạy lại** (Editor đang Play).
- **Tạm:** 226 chưa có bẫy "ra vội là hỏng", đi bừa thắng 100%. 230 chưa có cú húc nào (xe tải để không), hai xe phải xếp chỗ trước khi xoay.
- Format đã duyệt: `docs/level-design/format-da-duyet.md`.

## Vòng 3 — đủ 25 màn (04/12) `[người làm: thiếu thì bù màn mới, bộ đủ thì bỏ thẳng vào game]`
- Thứ tự (thay vòng 2): nước/bùn 2-1…2-5 · bàn xoay 2-6…2-10 · đèn 2-11…2-14 · xe tải 2-15…2-20 · siêu khó 2-21 · cổng 2-22…2-25.
- Đèn trước đây xuất hiện ở chặng bàn xoay: 210 chuyển sang chặng đèn, 224 bỏ khỏi thứ tự (giữ file).
- Mới: 231 "Nhịp đèn" (khó) cho chặng đèn. 230 làm lại: bỏ xe tải, ghép bàn xoay + nước + bùn + đèn quanh bệ của 220. 226 đổi sang bản đầu màn không xe nào ra được.
- Kiểm: EditMode 860 đạt, 0 lỗi, 1 bỏ qua (Explicit); Console sạch; chưa Play thử.
- Còn yếu (đo máy): 2-5 đi bừa vẫn thắng 100% (không có thế chết); 2-14 đi bừa 44%, chỉ một lần dùng đèn đỏ làm điểm dừng; 2-21 xoay 10 lần, cần chơi để biết có mỏi không.

## Vòng 4 — thành bộ chính (07/12) `[người làm]`
- 2-4 thay bằng bản chép của 107 (id 232, bỏ bài dạy cẩu vì booster mở theo vị trí). Thứ tự: 201,202,203,232,226,205,206,227,220,212,209,210,211,231,213,214,228,215,229,217,230,216,218,222,223.
- `level_order.json` = bộ mới; bộ cũ lưu ở `chapter1_order.json` (file màn 101–125 giữ nguyên). Bỏ `chapter2_order.json`, nút chương trong DEV, `ProgressStore.Chapter`, `ConfigProvider.LevelOrder(chapter)`. Nhãn "2-N" còn hook `NumberPrefix` nhưng luôn rỗng.
- Test: `Levels029Tests` và `Tutorial019Tests` đọc `chapter1_order`; `Chapter2LevelsTests` đọc `level_order`.
- **Chưa biên dịch / chưa chạy test** (Unity MCP mất kết nối).

## Vòng 5 — màn siêu khó rộng 11×11 (07/12) `[người làm: cuối dãy, cơ chế sẵn có, không thêm cơ chế]`
- `tools/levelgen/ch2/mega.js` dựng NGƯỢC từ bãi trống (xe ra sau cùng đặt trước, mỗi xe lúc đặt có đường ra thông), rồi phát lại lời giải bằng luật nhanh: mỗi xe ra bằng đúng một nước.
- Đã ghi 2 màn vào cuối `level_order` (vị trí 26, 27): 240 "Không cơ chế · trước màn 1" (41 xe, độ sâu phụ thuộc 16), 241 "Nước · trước màn 3" (38 xe, 8 xe bùn, độ sâu 9).
- **Chưa làm:** bàn xoay, đèn, xe tải, cổng dịch chuyển. Cần máy dựng phức tạp hơn (cơ chế phải thật sự cần thiết, không để trang trí).
- Đo máy: đi bừa 160 nước thắng 100% (240) và 78% (241). Bãi kiểu "chạm xe ra" không có thế chết nên khó ở **quy mô và thời gian**, không ở đường sai.
- `minMoves` = số xe (mỗi xe một nước, chưa phải tối ưu chứng minh); bộ giải trong game không giải nổi bãi này nên gợi ý/dò kẹt có thể không dùng được: **chưa kiểm**.
- `Chapter2LevelsTests` chỉ giải 25 màn đầu; màn rộng chỉ kiểm nạp được và ≥ 30 xe. **Chưa biên dịch, chưa chạy test** (Unity MCP mất kết nối).

## Vòng 6 — màn nước rộng vào chặng đầu (07/12) `[người làm]`
- 241 "Bãi rửa lớn" (11×11, 38 xe, 8 xe bùn) thay 226 làm màn khó của chặng nước (vị trí 5). Màn 240 bỏ (xóa file). `level_order` lại đúng 25 màn: 201,202,203,232,241,205,206,227,220,212,209,210,211,231,213,214,228,215,229,217,230,216,218,222,223.
- Mục tiêu mới: mỗi cơ chế kết chặng bằng một màn khó riêng; combo khó hiện có giữ nguyên. Còn thiếu bàn xoay, đèn, xe tải, cổng dịch chuyển (cần máy dựng mới).
- `mega.js --write` không còn tự sửa `level_order`.

## Vòng 7 — 4 màn khó 11×11 cho bàn xoay, đèn, xe tải, cổng tường (07/12) `[người làm]`
- Máy dựng mới `tools/levelgen/ch2/mega2.js` (+ `show2.js` in bãi và phát lại bằng `logic.js`, `lightgad.js` tìm gadget đèn, `export-solutions.js` sinh test C#). Dựng ngược như `mega.js`, nhưng đặt trước vài **gadget** (cụm xe + vật cố định) mà CẦN cơ chế mới ra được, rồi xe thường đặt vòng quanh và che đường chúng. Mỗi gadget được kiểm riêng bằng BFS vét cạn: có cơ chế giải được, **bỏ cơ chế thì vô nghiệm**.
- 242 "Bãi xoay lớn" (40 xe, 4 bàn xoay, 50 nước): xe cam nằm ngang đỗ sẵn trên bàn, màu cam chỉ có cổng đứng (t/b) nên phải xoay (1–3 lần) mới ra; xe cam khác đều đứng. Bỏ bàn → xe cam ngang không ra được.
- 244 "Bãi tải lớn" (40 xe, 4 xe tải, 44 nước): xe tím chỉ có cổng ở hàng kế bên, phải bị xe tải húc xuống một hàng. Tím chỉ do gadget dùng nên không có lối khác.
- 245 "Bãi cổng lớn" (40 xe, 3 cặp cổng tường, 40 nước): xe cam ngang trượt ra mép phải, chui cổng tường ra mép trên rồi chạy dọc cả cột xuống cổng đáy; cam chỉ có cổng đứng.
- 243 "Bãi đèn lớn" (38 xe, 3 đèn + 3 bàn xoay, 55 nước): **không phải đèn thuần**. Tìm ngẫu nhiên gadget đèn thuần (≈10⁴ cụm, vét cạn "bỏ đèn là vô nghiệm") không ra cụm nào; lý do: trong bãi trượt hết đoạn thì đèn chỉ là chướng ngại, chỉ cần khi phải dừng giữa làn. Phương án dùng: đèn đỏ ngay sau bàn xoay làm cọc để xe dừng đúng trên bàn rồi xoay ra cổng đứng. Bỏ đèn → xe trượt qua bàn tới tường; bỏ bàn → không ra. **Người làm quyết có giữ combo này hay không.** (Pha đèn tính tự động theo số nước đã đi lúc gadget chạy.)
- `level_order` (đúng 25): 201,202,203,232,241,205,206,220,242,212,209,211,231,243,213,214,228,215,217,244,230,216,222,223,245. Bỏ khỏi dãy (file còn): 227 "Xoay hai lần", 210 "Xoay đổi đèn", 229 "Ba bậc thang", 218 "Dọn cửa ra". Màn combo khó 212, 217, 223, 230 giữ nguyên; mỗi chặng giờ có màn khó riêng của cơ chế đó (241, 242, 243, 244, 245) đứng gần cuối chặng.
- Kiểm: lời giải của từng màn phát lại bằng `fast.js` (khi dựng) và bằng `logic.js` (`show2.js`: thắng 50/55/44/40 nước). Test mới `BigLevelSolutionTests` (sinh bởi `export-solutions.js`) phát lại lời giải của 241–245 bằng luật C# thật. **EditMode 31/31 xanh** (BigLevelSolutionTests + Chapter2LevelsTests), Console không lỗi, Editor không Play lúc biên dịch.
- Đo máy: đi bừa 160 nước thắng 28% (242), 0% (243), 0% (244), 93% (245). 245 dễ nhất theo đo này (mỗi xe cổng chỉ 1 nước); **chưa chơi thử, chưa đo cảm giác**.
- `minMoves` = số nước lời giải phát lại, không phải tối ưu chứng minh; bộ giải trong game không giải nổi các bãi này nên gợi ý/dò kẹt có thể không dùng được (như 241).
- Chưa chứng minh toàn cục "bỏ cơ chế là vô nghiệm" trên cả bãi 40 xe (BFS không nổi): gadget kiểm riêng + cấu trúc (màu chỉ có cổng đứng / màu riêng của gadget). Xe thường không thể thay vai cọc vì lúc gadget chạy chúng đã ra hết.

## Vòng 8 — hoàn lại thứ tự cũ, thêm màn 26 và 27 (07/12) `[người làm]`
- Người làm **không** muốn thay màn cũ bằng 242–245 (lặp và chán). `level_order` trở lại bản trước vòng 7 (225 màn đầu như cũ, 241 vẫn ở vị trí 5). File 242–245 và `mega2.js` giữ lại trong repo nhưng **không nằm trong dãy**; đừng coi vòng 7 là thứ tự đang dùng.
- Hướng mới: màn khó hơn nhưng bãi vừa (6×7), mỗi màn chỉ 2 cơ chế, không bùn/nước. `level_order` giờ 27 màn (thêm cuối dãy); `Chapter2LevelsTests` sửa `Regular` 25 → 27.
- 26 = id 233 "Đèn trên bệ xoay" (6×7, 9 xe, 17 nước, bàn xoay + đèn; lời giải ngắn nhất dùng đèn đỏ 1 lần, xoay 6 lần). 27 = id 234 "Húc qua cổng" (6×7, 11 xe, 18 nước, xe tải + cổng tường; lời giải dùng húc 2, dịch chuyển 2). Sinh bằng `gen.js` (spec n=33, 34 trong `specs.js`), chọn/ghi bằng `make-final.js`.
- Kiểm: logic.js và fast.js giải ra cùng số nước; EditMode 33/33 xanh (bộ giải C# giải đúng minMoves cả hai màn); Console không lỗi. Chưa chơi thử. 233 chỉ 9 xe nên có thể thấy nhỏ; phạt gen.js còn 33 (chưa đạt hết tiêu chí phễu/trạng thái), 234 phạt 0.

