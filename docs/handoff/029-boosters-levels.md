# 029 — Booster mở dần, hướng dẫn trong màn, 25 màn có khó/siêu khó     Cỡ: L (nhiều mốc)     Trạng thái: Đang làm
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 019, 023, 027, 028. Nhánh `029-boosters-levels` từ `028-phone-feedback`. Phiếu con: `029-a-ui-art.md`, `029-b-crane-concept.md`.

## Người làm chốt (28/11, duyệt kế hoạch và 5 khuyến nghị)
1. Hết lượt booster thì mua 1 lượt bằng xu ngay tại ô: đóng băng 40, xe cẩu 100, giải hộ 120.
2. Bỏ nút Gợi ý khỏi HUD (booster giải hộ thay).
3. Cơ chế mới dạy ngay trên màn thật, bỏ bãi tập (thay quyết định 26/11).
4. 25 màn mới dùng id 101–125; sao cũ nằm im, xu giữ, chơi lại từ màn 1.
5. Commit Memory Profiler (`a3ae00d`), hoàn lại tệp font.

## Mục tiêu (người chơi)
Booster bị khóa và mở dần theo màn, được dạy ngay trên màn đang chơi; 25 màn dạy cơ chế từng cái một, có màn Khó và Siêu khó nhìn là biết.

## Video tham khảo
Sand Blocks: Drop Puzzle, level 1–20 (youtube 87wjJdCfZ1Y, 13:48). Cách xem: chụp khung mỗi ~5 giây, soi dày ở đoạn mở khóa. Không nghe tiếng; chuyển động ngắn giữa hai khung có thể sót; thời lượng màn là của người quay (±5 s).

| Màn | Sự kiện thấy được | Đồng hồ |
|---|---|---|
| 1 | Dạy kéo bằng bàn tay, một dòng chữ | 4:00 |
| 2–6 | Không có gì mới, dễ (~10–30 s) | 4:00 |
| 7 | Mở booster 1 (đóng băng giờ) | 4:00 |
| 8 | Vật cản mới 1 (khối băng), màn rất dễ | 3:00 |
| 9 | Mở booster 2 (búa) | 3:00 |
| 10–11 | Ghép băng, dài dần | 3:00 |
| 12 | KHÓ (~50 s) | 2:00 |
| 13 | Mở booster 3 (nam châm), màn thường | 3:00 |
| 14 | KHÓ (~70 s) | 3:00 |
| 15 | SIÊU KHÓ (~75 s) | 2:30 |
| 16 | Vật cản mới 2 (hố một chiều), cực dễ (~5 s) | 3:00 |
| 17 | Mở booster 4 (UFO), dễ | 3:00 |
| 18–19 | Thường | 3:00 |
| 20 | SIÊU KHÓ (~55 s) | 2:10 |

- Ô booster chưa mở: ổ khóa + "Lv.N", hiện từ màn 1.
- Dạy booster: popup "New feature unlocked" (hình lớn, tên, một dòng) → vào màn, ô mở khóa có 3 lượt → tối màn hình, chỉ nút sáng, bàn tay → booster cần chọn mục tiêu thì có băng tên ở trên (có X) và chỉ mục tiêu sáng → còn 2 lượt. Đồng hồ đứng suốt lúc dạy.
- Vật cản mới: popup có hình động minh họa; thanh "New feature XX%" ở bảng thắng đầy dần (70% sau màn 5 → mở ở màn 8; 4% → 87% sau màn 14 → mở ở màn 16).
- Màn khó: khay số màn ở trang chủ đổi màu (tím thường, đỏ khó, xanh đen siêu khó, có đầu lâu); vào màn có băng "HARD / SUPER HARD LEVEL"; màn khó nền đỏ.

## Phạm vi
| # | Yêu cầu | Loại | Mức | Cỡ | Cách kiểm |
|---|---|---|---|---|---|
| 1 | Bốn ô booster đáy màn; chưa mở hiện khóa + "Màn N" | mới | chặn | M | Test mở khóa; ảnh màn 1, 5, 7, 11 |
| 2 | Dạy booster ngay trong màn (popup, lớp tối, bàn tay, dùng thử) | mới | chặn | M | Play màn 5, 7, 11; trả cờ PlayerPrefs |
| 3 | Hoàn tác mở từ màn 1 (giữ 5 lượt/lượt chơi) | chỉnh | chặn | S | Test `Undo027` |
| 4 | Đóng băng giờ 10 s, mở màn 5 | mới | chặn | S | Test đồng hồ, tạm dừng giữa chừng |
| 5 | Xe cẩu, mở màn 7: chọn xe, solver kiểm trước, kẹt thì báo và không trừ lượt | mới (đổi luật) | chặn | M | Test Core + Play |
| 6 | Cẩu 3D gắp, kéo xe ra (theo khung 2D Codex vẽ) | mới | nên | M | Ảnh/video Game view |
| 7 | Giải hộ 3 nước, mở màn 11 | mới | chặn | S | Test: 3 nước đúng, không tìm ra thì không trừ |
| 8 | Hết lượt booster (chờ trả lời câu 1) | mới | nên | S | Test trừ xu, lưu |
| 9 | 25 màn theo nhịp bên dưới | mới | chặn | L | Test nạp + solver + số nước + ngân sách trạng thái; người làm chơi hết |
| 10 | Dạy cơ chế mới (chờ trả lời câu 3) | chỉnh | chặn | M | Play từng màn "MỚI" |
| 11 | Khó/Siêu khó: khay số màn, ô ở Chọn màn, băng chữ khi vào màn, màu HUD | mới | nên | M | Ảnh ba loại màn |
| 12 | Codex vẽ: khay có viền (3 loại), icon booster + ô khóa, bàn tay + khung hướng dẫn, khung cẩu | mới | nên | M | Ảnh ghép thử trong game, duyệt rồi mới thay |
| 13 | Thanh "Sắp mở tính năng mới" ở bảng Thắng (lấy từ video, người làm chưa yêu cầu) | mới | để sau | S | Chỉ làm nếu được duyệt và còn giờ |

## 25 màn `[ĐỀ XUẤT]`
| Màn | Độ khó | Nội dung |
|---|---|---|
| 1 | Dễ | Chạm, vuốt, cổng cùng màu (không giờ) |
| 2 | Dễ | Xe chắn nhau, thứ tự (không giờ) |
| 3 | Dễ | Thứ tự nhiều xe (không giờ) |
| 4 | Dễ | MỚI: bùn + cổng nước |
| 5 | Dễ | BOOSTER Đóng băng |
| 6 | Vừa | Bùn + vũng bùn |
| 7 | Vừa | BOOSTER Xe cẩu |
| 8 | Dễ | MỚI: bàn xoay |
| 9 | Vừa | Bàn xoay + bùn |
| 10 | KHÓ | Bàn xoay + bùn |
| 11 | Dễ | BOOSTER Giải hộ (nghỉ) |
| 12 | Dễ | MỚI: đèn giao thông |
| 13 | Vừa | Đèn + bàn xoay |
| 14 | Vừa | Đèn + bùn |
| 15 | SIÊU KHÓ | Bàn xoay + đèn + bùn |
| 16 | Dễ | MỚI: xe tải |
| 17 | Vừa | Xe tải + bùn |
| 18 | KHÓ | Xe tải + bàn xoay |
| 19 | Dễ | MỚI: cổng tường |
| 20 | SIÊU KHÓ | Xe tải + đèn + bàn xoay |
| 21 | Dễ | Luyện cổng tường (nghỉ) |
| 22 | Dễ | MỚI: trụ xoay |
| 23 | Vừa | Trụ + cổng tường |
| 24 | KHÓ | Ghép 3 cơ chế |
| 25 | SIÊU KHÓ | Tổng lực |

12 Dễ, 7 Vừa, 3 Khó, 3 Siêu khó. Sau mỗi màn Khó/Siêu khó là một màn Dễ. Tối đa 3 cơ chế mỗi màn. Không dùng ô vòi xịt, bùn văng, vũng sơn, cọc, barie.
Thang đo (chỉnh sau khi chơi thử): Dễ 2–6 nước, Vừa 5–9, Khó 8–12, Siêu khó từ 12; kèm tỉ lệ thắng khi đi ngẫu nhiên (càng thấp càng nhiều bẫy). Mọi màn: solver tìm ra đường trong ngân sách đủ cho điện thoại.
Cách làm: màn MỚI/BOOSTER đặt tay; màn còn lại sinh bằng tool Node (`logic.js`) rồi chọn; C# solver kiểm lại. Không chép màn của video.

## Mặc định của Claude (người làm đổi được)
- Tặng 3 lượt khi mở khóa, bước dạy dùng 1 (còn 2). Lượt lưu chung mọi màn.
- Dùng booster vẫn tính sao. Chơi lại không hoàn lượt booster.
- Hoàn tác không lùi qua lần cẩu (xóa lịch sử trước đó), để không mất lượt oan.
- Đã kẹt (hộp Kẹt xe) thì không dùng booster để cứu.
- Màn không tính giờ: đóng băng giờ khóa tạm.
- Xu thắng: thường 20, khó 30, siêu khó 40 (`GameConfig`).
- Số hiển thị theo vị trí trong danh sách (1–25), không theo id file.

## Thứ tự làm
- A (tối 28): luật booster + test; gửi Codex vẽ nháp ngay (chạy song song).
- B (tối 28 – sáng 29): 25 màn + test.
- C (29): HUD bốn ô, mở khóa, hướng dẫn trong màn, cẩu 3D.
- D (29 chiều): hình khó/siêu khó sau khi duyệt nháp.
- E (29 tối): người làm chơi thử; APK khi người làm bảo.
- 30/11: chỉ sửa lỗi; tắt `devTools`, `unlockAll`.

Cắt nếu trễ (trước → sau): mục 13 → hiệu ứng phủ băng → ô Chọn màn đổi màu → cẩu chỉ nhấc thẳng → dạy cơ chế trong màn (giữ bãi tập) → trụ xoay (còn 6 cơ chế). Không cắt 25 màn.

## Điều dễ làm sai
Đồng hồ chạy lúc đang dạy hoặc đóng băng chạy tiếp lúc Tạm dừng; cẩu trừ lượt khi solver chưa kết luận; solver chạy một mạch làm khựng máy; barie đếm xe cẩu như xe đã rửa (chưa màn nào dùng); sao cũ gán nhầm vào màn mới; ghi đè xu/sao thật khi thử.

--- AI làm điền khi xong ---
## Đã làm
- **Booster (mục 1–8):** bốn ô đáy màn, khóa "Màn 5/7/11", mở khóa tặng 3, hộp "Tính năng mới", băng chọn xe, lớp băng giá, cẩu 3D dựng bằng khối (`CraneShow`), hộp mua bằng xu; bỏ nút Gợi ý khỏi HUD. Code: `Core/Rules/CraneRule`, `Game/Boosters`, `Presentation/Booster*`, `GameBootstrap.Boosters`, `CraneShow`.
- **Dạy ngay trên màn (mục 10):** bài nằm trong `level_NN.json`; thêm bước `booster`, `crane`.
- **25 màn (mục 9):** id 101–125, 9 màn đặt tay, 16 màn máy sinh (`tools/levelgen/`). Số nước: Khó 10/10/11, Siêu khó 12/12/15, thường trung bình khoảng 4,7.
- **Độ khó (mục 11):** khay số màn, ô Chọn màn, ô tên màn, băng chữ khi vào màn (`DifficultyView`); xu thưởng 20/30/40.
- **Hình (mục 12):** Codex vẽ 22 hình và bản vẽ cẩu. Người làm duyệt 28/11 tối; đã vào `Art/UI/Booster` bằng `029 UI/Apply Booster Art` (khay số màn trong bộ này bỏ, thay bằng nút màn của `029-c`).
- Scene: menu `029 UI/Build Boosters` và vài chỉnh vị trí, chi tiết ở `021-scene-changes.md`.
- Lỗi thấy khi Play và đã sửa: khay số màn đè lên trang Chọn màn (có test đỏ trước, xanh sau); danh sách 25 màn đè viền khung.
- **Sửa sau khi người làm xem (28/11 tối):** bỏ khay và nút CHƠI, `016 PlayButton` là nút màn duy nhất (600×280), đổi hình theo độ khó. Hình đã vào `Art/UI/Booster` (`levelbtn_*`, `badge_*`) bằng `029 UI/Apply Level Button Art`; phiếu `029-c`. Phần hình booster còn lại vẫn chờ duyệt.

## Kiểm
- EditMode 729: 728 qua, 0 lỗi, 1 bỏ qua (bài đo thủ công).
- Play 1284×2778, lái bằng code (`onClick`, gọi hàm chọn xe): màn 1 dạy chạm; màn 5 mở khóa, chỉ nút, đóng băng (còn 2 lượt, giờ đứng); màn 7 cẩu đúng xe (còn 2); màn 11 giải hộ đi 3 nước (còn 2); hộp mua mở được; màn 10, trang chủ, Chọn màn. Ảnh `Logs/029/`.
- PlayerPrefs đã trả đúng bản chụp trước khi thử (xóa khóa booster và bài dạy phát sinh).

## Chưa kiểm
- Chạm tay thật, máy Android, tỉ lệ màn khác, fps. Chưa build APK.
- Bấm "Mua" trong Play (bị chặn vì trừ xu thật); luật mua có test.
- Chưa ai chơi hết 25 màn: độ khó đo bằng solver, giới hạn giờ chưa hiệu chỉnh.

## Lệch kế hoạch
- Màn dạy rất ngắn (104, 119, 122 chỉ 2 nước tối ưu).
- Màn 125: bỏ xe tải thì số nước ngắn nhất không đổi (xe tải chỉ để trang trí ở màn này).
- Cơ chế mới dạy bằng dòng chữ và bàn tay, chưa có hộp "Tính năng mới" như booster.
- Mục 13 (thanh tiến độ) chưa làm.

## Còn chờ người làm
Duyệt hình; cho xóa `Resources/Tutorial/lesson_*.json` và `HintProvider` không còn dùng; tắt `devTools`, `unlockAll` trước khi nộp.

## Bạn cần hiểu
- Xe cẩu không phải một nước đi: Core chỉ đánh dấu xe rời bãi trên bản sao trạng thái; solver kiểm bản sao đó trước rồi mới trừ lượt.
- Solver chạy chia theo frame (ngân sách ms), nên không làm khựng game.
- Màn lưu theo id, hiển thị theo vị trí: đổi thứ tự không làm sao gán nhầm màn.

--- Người review điền ---
## Verdict

--- Trao đổi ---
## Trao đổi
2026-11-28 17:55 · Claude → Người làm · [HỎI]: duyệt kế hoạch và trả lời: (1) hết lượt booster thì mua bằng xu? (2) bỏ nút Gợi ý? (3) dạy cơ chế mới ngay trên màn thật? (4) 25 màn dùng id mới 101–125? (5) 3 tệp chưa commit xử lý sao?
2026-11-28 18:00 · Người làm → Claude · [TRẢ LỜI]: duyệt cả 5 khuyến nghị, làm luôn.
2026-11-28 18:50 · Claude → Người làm · [BÁO]: xong luật, 25 màn, giao diện với hình tạm; chờ duyệt hình ở `Logs/029/duyet-*.jpg` và chơi thử. Nhánh `029-boosters-levels`, chưa push/merge.
2026-11-28 20:30 · Claude → Người làm · [BÁO]: gộp xong nút màn (một nút, đổi theo độ khó), EditMode 728 qua / 0 lỗi / 1 bỏ qua; đang làm bản xem thử đóng băng và mắt xe.
2026-11-28 20:52 · Claude → Người làm · [BÁO]: người làm duyệt mắt xe và lớp đóng băng, đã đưa vào game (`029-c`, `029-d`). Còn chờ duyệt: hình booster (`029-a`).
2026-11-28 21:24 · Người làm → Claude · [TRẢ LỜI]: xem ảnh giải thích, duyệt bộ hình booster, đưa vào.
2026-11-28 21:24 · Claude → Người làm · [BÁO]: đã vào game, EditMode 737 qua / 0 lỗi / 1 bỏ qua; ảnh `Logs/029-04/`. Chưa thử máy Android.
2026-11-29 02:05 · Claude → Người làm · [BÁO]: sửa xong ba yêu cầu 29/11: thắng/thua khi đang đóng băng thì băng tan ngay (đã tái hiện lỗi trước khi sửa, chơi thử lại trên màn 9); nút màn có vệt lóa (menu `029 UI/Build Button Shine`, scene chỉ thêm `016 PlayButton/029 Lóa`); chọn màn đưa lên trang chủ. EditMode 741 qua / 0 lỗi / 1 bỏ qua; ảnh `Logs/029-05/`. Bốn kiểu theme ở `029-e` chờ chọn, chưa dựng. Chưa thử máy Android.
