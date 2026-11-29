# 029-h — Đối chiếu yêu cầu cũ và mẫu, kế hoạch tới hạn nộp     Cỡ: L     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 029, 021, 029-f. Nhánh `029-boosters-levels`, HEAD `212019db`.

## Mục tiêu (người chơi)
Bản APK nộp ngày 30/11 không lỗi trên máy thật; HUD và cảm giác chơi gần mẫu ở những chỗ rẻ mà thấy rõ.

## Đã kiểm bằng gì (29/11, buổi sáng tới 11:10)
- **Play trong Editor** (Simulator iPhone 1284×2778), lái bằng code (`DevJump`, `onClick`, `DevSolve`), tiến trình để trong **bộ nhớ tạm**. Đối chiếu 54 khóa PlayerPrefs sau khi thoát: không đổi. Scene không bẩn. Ảnh: `Logs/029-10-audit/game`, `seq9`, `seqR`.
- Console: không lỗi hay cảnh báo của game (một dòng lỗi WebSocket của MCP).
- **Video** (tắt tiếng, tua từng mốc): Sand Blocks 87wjJdCfZ1Y; Car Match 5BE7-6zx5k4 và lyRtE3i51oI.
- **Chưa làm:** điện thoại thật, build bản này, nghe âm thanh, chụm hai ngón, tỉ lệ màn khác, ô màn bị khóa (`unlockAll` đang bật), chạy lại EditMode (753 là số bạn báo).
- **Không quan sát được từ video:** rung, âm thanh, hoạt hình ngắn hơn khoảng giữa hai khung, cảnh sắp hết giờ và cảnh đâm xe ở mẫu. Mốc thời gian đo từ ảnh chụp nên sai số khoảng ±0,3 s.

## 1. Yêu cầu của lead
| Mục | Hiện trạng | Bằng chứng |
|---|---|---|
| APK hoàn chỉnh | **Một phần** | APK gần nhất 28/11 23:05 (`Builds/SqueakyLane-021.apk`), trước các thay đổi 29/11. Nút DEV và mở mọi màn còn bật; icon trống (mặc định Unity); `companyName: DefaultCompany` |
| ≥ 25 màn gồm tutorial | **Đạt** | 25 file id 101–125, 12 màn có bài dạy. Mở thử màn 1, 5, 9, 15, 16, 19, 22, 25; tự giải xong màn 9. Giải được cả 25: theo test, chưa chạy lại |
| Âm thanh và rung | **Một phần** | 27/28 tiếng đã gán (`Step` trống, có chủ đích). Rung chỉ khi xe dừng/ra cổng, thắng/thua, kỷ lục (`FeedbackRouter`). Chưa nghe, chưa rung thử |
| Không crash, không đơ | **Chưa kiểm** trên máy | Editor sạch lỗi trong phiên này |
| 50–60 fps | **Chưa kiểm** trên máy | Editor màn 25: 177 batch, 48 setpass, 57k tam giác; code game cấp phát khoảng 353 B mỗi khung |
| < 250 MB | **Chưa kiểm** bản này | Bản 28/11 là 47,6 MB; ước lượng vẫn đạt |
| 30–60 phút không nóng | **Chưa kiểm** | |

## 2. Yêu cầu cũ: HUD / giao diện
| Mã | Hiện trạng | Bằng chứng, chỗ còn lệch |
|---|---|---|
| H1 | Đạt (Editor) | Một bộ nút viền kem, quanh bãi có phố (`12-man9`) |
| H2 | Đạt | Đồng hồ dạng ô góc trái, bánh răng góc phải, Tạm dừng 4 nút + 2 công tắc (`21-tam-dung`). Các lớp là object riêng trong **một** Canvas |
| H3 | Đạt ở 1284×2778 | Máy thật chưa xem |
| H4 | Đạt | `01-home`, `02-chon-man`. Ô khóa chưa xem |
| H5 | Đạt phần hình | Combo 2–4 và con dấu kỷ lục thấy được. Cú đập động và tiếng to dần: chỉ đọc config |
| H6 | Đạt, có lỗi mới | Chữ rõ, nhưng chồng 2 chữ che bãi (V2) |
| H7 | **Một phần** | Logo, màn tải, khung trong màn đã có. Vào màn và thắng chậm hơn mẫu (V3, V4) |
| H8 | Đạt | `seqR/31-ky-luc-*`: dấu tràn góc dưới phải |
| H9 | Đạt | Avatar, tim ∞, xu cùng bộ |
| H10 | Đạt (hết lượt hoàn tác: chưa thử) | `25`, `26`, `27`. Tim chỉ là hình, mâu thuẫn “Vô hạn” (V15) |
| H11 | **Một phần** | Một bộ nút; nút MÀN n, tab, nhiều nút X, Bỏ qua không nhún khi bấm (V5). Combo, chữ khen, logo thắng, xu bay vẫn tạo bằng code |
| H12 | Đạt phần nút Home và hộp mất tim | Tự phóng, chụm hai ngón: chỉ đọc code |
| H13 | Đạt (Editor) | `10`, `11`, `24`. Máy đã lưu mở khóa nên màn 1 hiện cả cẩu, giải hộ; cài mới chưa kiểm |
| H14 | Đạt | Chọn màn 15 đưa nút Siêu khó lên trang chủ (`40`); vệt lóa thấy ở `29c` |

## 3. Yêu cầu cũ: cảm giác / hình
| Mã | Hiện trạng | Bằng chứng, chỗ còn lệch |
|---|---|---|
| F1 | Đạt, có lỗi mới | Hạt, bóng có thật; bóng cổng/hầm thành vệt dài (V6) |
| F2 | **Một phần kiểm** | Thấy vệt bánh, đèn. Tăng tốc và lắc khi đâm: có trong code/config, chưa xem động |
| F3 | Đạt phần hình | Bùn vẫn đọc được màu; xe chui hầm rửa, bọt nổ khi ra cổng. “Không giật tốc”: chỉ code |
| F4 | Đạt | `seq9/02–05`: chui hầm trên rồi lùi. Hầm cạnh bên che một phần xe |
| F5 | Đạt | Hai tông, đốm bóng, mui đậm |
| F6 | **Chưa kiểm** | Không nghe được trong phiên |
| F7 | **Một phần** | Bỏ số, cổng tường theo màu. Lưới ô rộng khoảng 65% bề ngang (Sand Blocks khoảng 72%, Car Match gần 100%); đèn, trụ, cổng tường nhỏ (V8) |
| F8 | Đạt | Tối màn, vùng sáng, bàn tay (`10`, `15`–`17`). Bãi tập đã đổi thành dạy trên màn |
| F9 | **Một phần** | Pháo giấy thấy được; đầu xe quay ngược: theo code. **Mái trạm rửa và bong bóng không có ở màn nào trong 25 màn** (không màn nào dùng ô vòi xịt) |
| F10 | Đạt phần hình | Mắt ở xe quay xuống, viền băng và tuyết (`20`). Đảo/chớp mắt chưa soi động; “chỉ đóng băng đồng hồ”: theo code |
| F11 | Đạt (bạn duyệt 29/11) | Một đường đi lên, xe nối đuôi (`seq9/13–17`) |

**Đã đổi ý (không tính là thiếu):** bãi tập → dạy trên màn; viền đỏ → hộp xe khóc; phố lưới → phố một lối ra; không mắt → có mắt; hoàn tác vô hạn → 5 lượt.
**Sót khi đọc lời gốc:** 27/11 bạn nói thông tin kỷ lục sẽ nằm ở giao diện trước khi vào màn; chưa thiết kế, chưa làm (V20).

## 4. HUD so mẫu (% màn dọc, đo trên ảnh)
| Phần | Mình | Sand Blocks | Car Match | Nhận xét |
|---|---|---|---|---|
| Đồng hồ | Trái, ngang 3–33, cao 7–12 | Giữa, ngang 34–67, cao khoảng 7–12 | Không có | Giữ theo bố cục bạn duyệt 021-01 |
| Tên màn | Giữa, cao 12–16 | Phải, cùng hàng đồng hồ | Giữa, cao khoảng 11–15 | Ổn |
| Bánh răng | Phải 83–96, cao 7–12, to | Phải trên, khoảng 9% ngang | Phải trên | Ổn |
| Xu trong màn | Không hiện | Trái trên, có nút + | Trái trên | Để sau (V19) |
| Ô “0 nước” | Có | Không | Không | Để sau (V18) |
| Lưới ô (ngang) | khoảng 65 | khoảng 72 (cả khung 81) | gần 100 | Do đường bao (V9) |
| Booster | 4 ô, cao 85–94 | 4 ô, cao 86–95 | 4 ô, cao 90–97 | Khớp |
| Khóa booster | Ổ khóa + “Màn N” | Ổ khóa + “Lv.N” | — | Khớp |

## 5. Cảm giác so mẫu theo mốc
| Việc | Mình | Mẫu | Mã |
|---|---|---|---|
| Bấm nút | Chữ/hình nút co 0,94; nút MÀN n chỉ đổi màu | Không đo được | V5 |
| Vào màn | Màn tải 0,85 + mờ 0,22 s | Car Match < 0,1 s (phiếu 021) | V4 |
| Đầu màn | Băng khó + dòng chữ nhắc mỗi màn | Sand Blocks 322 s: chỉ băng khó | V1 |
| Chạm / vuốt / tăng tốc | Ra lệnh khi còn giữ tay; gia tốc 1,2 ô; vệt bánh, đèn | Car Match 13,9 s: khói đuôi khi vọt | V13 |
| Đâm | Lắc 8°, 0,5 s, hạt va, tiếng, rung (config) | Không quan sát được | — |
| Rửa | Bò chậm qua hầm 1,1 s | Không có tương đương | — |
| Ra cổng | Bọt + sao + chữ khen + combo | Car Match 14,1–15,0 s: nhún rồi vòng nổ, không chữ | V2 |
| Chạy đường | Xe nối đuôi đi khuất | Không có tương đương | — |
| Sắp hết giờ | Ô đồng hồ đỏ + tiếng mỗi giây | Không quan sát được | V10 |
| Booster | Băng giá, cẩu 3D; dùng tiếng chung | Sand Blocks khoảng 130 s: viền băng; 640 s: băng chọn + bàn tay | V12 |
| Thắng | Xe cuối → logo khoảng 3 s → bảng khoảng 6 s | Car Match: logo +1 s, bảng khoảng +3 s (phiếu 021); Sand Blocks 39 → 41 s | V3 |
| Xu bay | Bay về ô xu, số đếm, khoảng 1 s | Car Match tương tự | Đạt |
| Rung | 4 dịp, 20 ms biên độ 80 | Không quan sát được | V11 |

## 6. Bảng việc đề xuất
Giờ là ước lượng phần Claude làm và tự kiểm. Ảnh cạnh nhau: `Logs/029-10-audit/so-sanh/<mã>*.jpg`.

| Mã | Hiện trạng → khác ở đâu | Đề xuất | Mức | Cỡ | Giờ | Cách kiểm |
|---|---|---|---|---|---|---|
| C1 | Chưa chạy trên máy từ trước các đổi 28–29/11 | APK #1 từ HEAD; bạn chơi theo checklist dưới | Chặn | M | 0,5 + bạn 1 | Máy thật: fps (bảng DEV), nhiệt, ghi lỗi |
| C2 | Cài mới chưa kiểm (mở khóa, ô khóa, booster khóa) | Chạy tiến trình trống trong bộ nhớ tạm và trên máy | Chặn | S | 0,5 | Ảnh màn 1, 5, 7, 11; Chọn màn khóa |
| C3 (P2) | DEV đè ô xu; icon trống | Bản cuối tắt DEV; icon; tên công ty; `unlockAll` theo câu 2 | Chặn | S | 0,7 | Cài sạch APK cuối |
| C4 | Lỗi thấy ở C1 | Sửa, có test nếu là luật | Chặn | ? | dự phòng 2,5 | Test + máy |
| V1 | Dòng “Chạm nửa xe để chạy” hiện mỗi màn, chen băng/hộp | Bỏ (màn 1 đã dạy) | Nên | S | 0,3 | Ảnh màn 5, 15 |
| V2 | 2–3 chữ khen chồng, che xe và bàn | Mỗi lúc một chữ; đang combo ≥ 2 thì bỏ chữ | Nên | S | 0,5 | Chụp chuỗi màn 9 |
| V3 | Chờ lâu sau xe cuối | `roadWinHurry` 1,8 → 3; `winShowSeconds` 3,2 → 2,2 (vẫn đợi xe khuất) | Nên | S | 0,4 | Đo lại mốc |
| V4 | Màn tải khoảng 1,1 s mỗi lần | `loadingSeconds` 0,85 → 0,4, giữ màn tải bạn yêu cầu | Nên | S | 0,2 | Chụp chuỗi |
| V5 | Nút chính không nhún | Gắn `UiButtonPress` cho MÀN n, tab, X, Bỏ qua bằng menu (đổi scene) | Nên | S | 0,6 | Bấm thử; liệt kê đổi scene |
| V6 | Bóng cổng/hầm thành vệt dài | Rút ngắn bóng vật cổng, hoặc tắt bóng cổng | Nên | S | 0,4 | Ảnh màn 9, 25 |
| V7 | Bàn đầy 2 xe: nút xoay đè mặt xe | Thu nhỏ hoặc đẩy ra khe/mép bàn, giữ vùng chạm 9 mm | Nên | S | 0,8 | Test + ảnh mọi màn có bàn |
| V8a | Đèn giao thông tí hon, là vật chặn ở màn 12–15, 20, 25 | Phóng đèn khoảng 1,5 lần, ô chặn đậm hơn | Nên | S | 0,8 | Ảnh màn 12, 25 |
| V10 | Sắp hết giờ ít báo | Ô đồng hồ nảy mỗi giây + viền đỏ nhẹ | Nên | S | 0,5 | Ảnh/video |
| V11 | Rung ít | Thêm rung ngắn: đâm, hoàn tác, booster, hộp kẹt; chỉnh theo máy | Nên | S | 0,4 | Máy thật |
| V15 | “Vô hạn” nhưng báo mất 1 tim | Theo câu 4 | Nên | S | 0,3 | Ảnh 3 hộp |
| P4 | Android dùng Quality “Medium”: không khử răng cưa; Editor đang xem ở “Ultra” 2x | Xem APK #1; nếu răng cưa thì bật 2x (Project Settings, câu 3) | Nên | S | 0,4 | So ảnh máy, đo fps |
| V8b | Trụ xoay, cổng tường khó đọc | Phóng/tăng tương phản | Để sau | M | 1,5 | Ảnh 19, 22 |
| V9 | Bãi hẹp hơn mẫu | Thử `roadGap`/`roadWidth` | Để sau | S | 0,5 | So ảnh 25 màn |
| V12 | Booster dùng tiếng chung | Thêm tiếng băng, cẩu (`make-sfx.py`) | Để sau | S | 0,7 | Nghe |
| V13 | Thiếu khói/nhún kiểu Car Match | Khói đuôi lúc vọt | Để sau | S | 0,8 | Video |
| V16 | Mái trạm rửa không xuất hiện | Thêm vào 1–2 màn, sinh và giải lại (câu 5) | Để sau | M | 2,5 | Test màn |
| V17 | Hầm rửa che một phần cổng màu bên cạnh | Thu hầm | Để sau | S | 0,7 | Ảnh 9, 25 |
| V18–V20 | Ô “0 nước”; xu trong màn; trang Cài đặt trống, chưa có bảng trước màn | Dọn sau | Để sau | S–M | 2+ | — |

Phần Claude: chặn khoảng 4,2 giờ (gồm dự phòng), nên khoảng 5,6 giờ.

## 7. Kế hoạch theo giờ
Giả định nộp **trước 12:00 ngày 30/11** (chưa biết giờ thật).

| Giờ | Claude | Bạn |
|---|---|---|
| 29/11 11:15–12:00 | Build APK #1 (khi bạn bảo) | Duyệt, trả lời 5 câu |
| 12:00–13:15 | V1, V2, V3, V4 | Chơi APK #1 theo checklist |
| 13:15–15:45 | **Sửa lỗi máy thật trước**, rồi C2 | Gửi lỗi, ảnh, video |
| 15:45–19:15 | V6, V7, V5, V8a, V10, V11, V15. **Khóa tính năng 19:15** | Nghỉ, xem ảnh |
| 19:15–20:00 | EditMode, icon, P4; APK #2 | |
| 20:00–21:30 | Chờ | Chơi liền 30–60 phút, đủ 25 màn, sờ máy |
| 21:30–23:00 | Sửa lỗi | |
| 30/11 08:00–09:30 | Tắt DEV, EditMode, APK cuối | Gỡ bản cũ, cài sạch, chơi 15 phút |
| 09:30–12:00 | Chỉ lỗi chặn | Nộp; merge/push nếu lead xem repo |

**Checklist máy (C1):** fps ở màn 9, 15, 25 · chạm nửa xe và vuốt · nút bàn xoay không bấm nhầm · chụm hai ngón · nút Back · khóa màn hình rồi mở lại · nghe tiếng (rè, trễ, lặp) · rung · răng cưa · mép màn/tai thỏ · nhiệt sau 30 phút.

## 8. Rủi ro và phản biện
- Rủi ro lớn nhất là **chưa thử máy**, không phải thiếu hình. Dồn giờ đánh bóng trước APK #1 là sai thứ tự.
- V3 và V4 đụng điều bạn đã yêu cầu (đợi xe khuất; có màn tải): chỉ rút ngắn, không bỏ.
- V5 phải lưu `Play.unity`: làm qua menu, kiểm diff, không lưu kèm thay đổi khác.
- Tắt DEV quá sớm thì mất nhảy màn và đo fps trên máy: để tới bản cuối.
- V16 đổi nội dung màn sát hạn, dễ hỏng độ khó đã đo.
- Tệp font `LiberationSans SDF - Fallback` đã đổi sẵn từ trước phiên: không đưa vào commit.

**Thứ tự cắt nếu trễ** (cắt trước đứng trước): V12, V13, V9, V17, V18–V20, V16, V8b → V11 → V10 → V5 → V8a → P4. Không cắt C1–C3.

## 9. Câu hỏi chờ bạn
1. Build APK #1 ngay từ HEAD để bạn thử máy trước khi sửa? Hạn 30/11 là mấy giờ? (Đề xuất: build ngay.)
2. Bản nộp: tắt DEV; còn “mở mọi màn” thì sao? (Đề xuất: **giữ mở** để lead xem được màn khó, ghi rõ khi nộp.)
3. Cho đổi Project Settings: icon app, tên công ty, khử răng cưa 2x trên Android nếu máy giữ được fps? (Đề xuất: cho.)
4. Tim chưa có luật: giữ chữ “mất 1 tim” như bạn yêu cầu 27/11, hay giữ hộp xe khóc mà bỏ nhắc tim? (Đề xuất: bỏ nhắc tim, lead dễ coi là lỗi.)
5. Mái trạm rửa không có ở 25 màn: thêm vào 1–2 màn (khoảng 2,5 giờ) hay bỏ? (Đề xuất: bỏ.)

## 10. Bổ sung 29/11 sau góp ý (thay mục 7 và thứ tự cắt ở mục 8)
Người làm **duyệt Đ1, Đ2** (Đ2 theo ý mới) và yêu cầu làm lại cảnh thắng giống Sand Blocks, tiếng thắng có lực hơn. W1, W2 chờ xem ảnh động và nghe thử.

| Mã | Việc | Số cụ thể | Giờ | Cách kiểm |
|---|---|---|---|---|
| Đ1 | Khay phẳng sau booster, nền tối nhẹ sau HUD | Khay `#4E427E`; phía trên tối dần trong khoảng 19% màn | 0,5 | Ảnh màn 9, 25 và màn tỉ lệ 16:9 |
| Đ2 | Quanh đường giữ rực, càng xa càng bạc | Nguyên màu trong 60 px (khung 1284), bạc hẳn từ 560 px; bớt đậm tới 70%, phủ màu `#B8ACCE` tới 72%. Đường giữ nguyên. Làm bằng shader/màu đỉnh, không thêm lượt vẽ | 1 | Ảnh trước/sau, đếm batch |
| W1 | Pháo thắng bắn từ đáy, bỏ hai ống pháo | Tối nền tím đậm 0,9 trong 0,15 s; ba đợt ở 0,08 / 0,70 / 1,35 s: 10/5/3 dải sáng dài, 180/90/45 mảnh giấy mảnh; logo 0,22–1,2 s; `winShowSeconds` 3,2 → 2,5 (gộp V3, kèm `roadWinHurry` 1,8 → 3) | 1,5 | Test mốc thời gian, chuỗi ảnh, fps trên máy |
| W2 | Tiếng thắng mới, phát đúng lúc pháo nổ | Cú nổ trầm, kèn bốn nốt ngân, hai quả pháo, chuông theo chữ; âm lượng 0,6 → 0,9; ba tiếng giấy cũ bỏ | 0,5 | Bạn nghe trên điện thoại |

**Số đo tiếng thắng** (đúng nhịp và âm lượng trong game, 1,5 s đầu): đỉnh 0,28 → 0,56; trong dải 300–8000 Hz RMS 0,036 → 0,110. Tiếng đang dùng còn phát ngay khi thắng, trước màn trình diễn 0,45 s.

**Mốc Sand Blocks** (video 87wjJdCfZ1Y): 38,2 s khối cuối đi, có ba đốm sao; 38,65 s nền tối đặc và giấy phụt từ đáy giữa; 38,75–39,05 s dải sáng dài vút lên; chữ logo bật từng cái từ 38,75 s, chữ lớn đập xuống 39,6 s; giấy rơi chậm; 40,7 s mở bảng.

Xem thử (chưa phải game): `Logs/029-10-audit/so-sanh/mock2-truoc-sau.jpg`, `W1-phao-moi.gif`; `Logs/029-10-audit/sfx/thang-dang-dung.wav`, `thang-moi.wav`.

**Cắt để bù giờ:** V5, V8a, V10, V11 chuyển sang để sau (cùng danh sách cũ). V7 và P4 chỉ làm nếu còn giờ.

### Lịch mới (nếu duyệt lúc 13:00)
| Giờ | Claude | Bạn |
|---|---|---|
| 29/11 13:00–13:15 | Build APK #1 (khi bạn bảo) | |
| 13:15–15:15 | W2, Đ1, Đ2 | Chơi APK #1 theo checklist |
| 15:15–17:15 | Sửa lỗi máy thật | Gửi lỗi, ảnh, video |
| 17:15–18:45 | W1 | Xem ảnh |
| 18:45–20:30 | V1, V2, V4, V6, V15, C2. **Khóa tính năng 20:30** | |
| 20:30–21:00 | EditMode, icon, APK #2 | |
| 21:00–22:15 | Chờ | Chơi liền 30–60 phút, sờ máy |
| 22:15–23:30 | Sửa lỗi | |
| 30/11 08:00–12:00 | Tắt DEV, APK cuối, chỉ lỗi chặn | Cài sạch, chơi 15 phút, nộp |

## 11. Phố 3D (29/11, chờ chơi thử)
Bản thử đầu (13:04, nhiều vật, dùng lại khối của khu phố cũ) đã được thay. Người làm gửi ảnh Scene view và yêu cầu: dựng thành phần 3D, không ghép ảnh; ít đồ, hợp lý.

- **Mặc định đổi sang `SceneStyle.Lane3D`** (`UiTheme.sceneStyle` 2 → 3). Bản tấm hình còn trong bảng DEV → Hiển thị → “Một lối ra”.
- Bố cục: mỗi bên đường ra ba ô đất; ô gần trái là nhà mái dốc, phải là tiệm mái hiên sọc có bàn dù; ô giữa góc công viên và một nhà; ô xa chỉ cây. Dưới bãi: quảng trường đài phun, ô cây, ô dù; sau nút trợ giúp hai nhà. Mép ngoài một hàng thông (chỉ lộ trên màn rộng).
- Code: `City/CityLane.cs` (viết lại, nhà `Cottage`/`Store`, mái `Gable`), `CityMesh` (mức giữa tròn hơn một bậc), `Lane3DTools` (menu đặt luôn mặc định), `LaneTownTools` (không đè mặc định khi đang dùng 3D), test mới `Town3D_StandsClearOfTheRoad_WithinTriangleBudget`; test cũ đổi mong đợi sang `Lane3D`.
- Kiểm: EditMode 755, 754 qua / 0 lỗi / 1 bỏ qua. Play trong Editor chụp đủ 25 màn (1284×2778): không vật nào đè đường hay hầm rửa. PlayerPrefs giữ nguyên (57 khóa).
- Số đo Editor: mesh phố ~43.000 tam giác (bản thử đầu 86.000), vẽ hai lần; cả khung 99.000–147.000 (bản thử đầu 214.000; bản tấm hình ~43.000 ở màn 9); batch màn 9 không đổi đáng kể (159).
- Chưa xem: tỉ lệ màn khác (16:9, máy bảng), điện thoại, fps, nóng máy.
- Ảnh: `Logs/029-10-audit/pho3d/v4/` (`b-man9.png`, `c-sheet25.jpg`, `goc-nghieng.png`).

## 12. W1, W2 đã làm (29/11; người làm: “làm nốt pháo và âm thanh vào luôn đi”)
- Code: `WinBurst.cs` (mới, một lưới UI), `WinShow` (bỏ ống pháo và 144 object giấy), `GameBootstrap` (tiếng thắng phát cùng lúc lớp pháo), `SfxPlayer` (nạp sẵn tiếng thắng), `tools/make-sfx.py` (`victory()`; chỉ `sfx_won.wav` đổi, khớp bản đã nghe thử).
- `FeelConfig`: confettiEnabled 1→0 · winShowDelaySeconds 0,45→0,25 · winShowSeconds 3,2→2,5 · roadWinHurry (mặc định) 1,8→3 · winDimStart 0,05→0 · winDimSeconds 0,5→0,15 · winBackStart 0,15→0,22 · winBackSeconds 0,3→0,28 · winLetterStart 0,3→0,34 · winLetterSeconds 0,24→0,22 · winConfettiStart 0,9→0,08 · winConfettiStep 0,45→0,63.
- `UiTheme`: winDimColor (0,008; 0,006; 0,025; 0,985)→(0,07; 0,031; 0,173; 0,975) · winConfettiRise 1,08→1,05 · winConfettiFall 360→290 · winConfettiSize 68→34 · bỏ winPopper, winConfettiSprites, winConfettiPerShot, winPopperSize · thêm winSliverCount 180, winSliverWidth 10, winStreamerCount 10, winStreamerWidth 13, winStreamerColors.
- `SfxCatalog` Won: âm lượng 0,6→0,9, cao độ 0,95–1,05→1–1.
- **Lệch kế hoạch:** tắt pháo giấy 3D trên bãi và rút thời gian chờ còn 0,25 s (không có trong mục 10); nền để alpha 0,975 vì dự án dùng không gian màu Linear (trông tương đương 0,9 của bản thử).
- **Sửa test cũ:** `Audio016Tests` giới hạn mọi tiếng ≤ 1,25 s; nới riêng tiếng thắng ≤ 3 s.
- Lỗi đã gặp: lần chạy đầu pháo vô hình do thiếu `CanvasRenderer`; đã thêm `RequireComponent` và test.
- Kiểm: EditMode 756, 755 qua / 0 lỗi / 1 bỏ qua. Play trong Editor: tự giải màn 1, tiếng bắt đầu cùng khung với lớp pháo, màn pháo 2,5 s, khung chậm nhất 19–20 ms; dựng lưới pháo khoảng 0,6 ms. PlayerPrefs giữ nguyên. **Chưa kiểm trên điện thoại** (fps, độ trễ tiếng, loa).
- Ảnh: `Logs/029-10-audit/pho3d/v4/win-trong-game.gif`, `win-chuoi.jpg`, `win-that-2.jpg`.

## 13. Tab Cài đặt (29/11; người làm chọn “Theo Car Match” sau khi xem ảnh so sánh)
- Menu `029 UI/Build Settings Page` (`SettingsPageTools.cs`) sửa `Play.unity`; từng thay đổi ghi ở `021-scene-changes.md`. Không tắt object nào.
- Test `MenuSettings_IsAFullPageBesideTheHomePage` thêm: hai ô không đè nhau, nút nằm trong ô hướng dẫn.
- Kiểm: EditMode 756, 755 qua / 0 lỗi / 1 bỏ qua. Play 1284×2778: tab, trang chủ, lúc vuốt giữa hai trang. Tỉ lệ 16:9 mới tính số, chưa xem.
- PlayerPrefs: xu 430→460 so với bản chụp; đã là 460 khi vào Play lượt này (nhiều khả năng người làm chơi giữa hai lượt). Tôi không ghi gì.
- Ảnh: `Logs/029-10-audit/pho3d/v4/cai-dat-3.jpg`, `Logs/029-10-audit/so-sanh/cai-dat-so-sanh.jpg`.

## 14. Màu Cài đặt và Tạm dừng (29/11; người làm: “chỉnh màu theo bọn này, cả setting trong màn chơi”)
- Hình mới (không sửa hình cũ): `panel_navy`, `panel_header_royal`, `panel_inset_navy`, `settings_band`, `settings_shade` từ `tools/make-settings-art.py`.
- Menu `029 UI/Apply Settings Colours` (`SettingsColourTools.cs`) gán vào `Play.unity`; chỉ đổi hình, màu và độ bo, không dời chỗ.
- Màu đo trên khung Car Match (651 s): nền #1B2A6D, ô #152262, biển #0950FA, dải #0B3DEA.
- Kiểm: ảnh `Logs/029-11-navy/so-sanh-mau.jpg` (1284×2778). Chưa xem trên điện thoại.

## 15. Nút Xem lại hướng dẫn (29/11; người làm: “chỉnh font chữ trong này, thêm icon cho giống Car Match”)
- Biểu tượng quyển sách tự vẽ; chữ 44 → 62 với material `ButtonGreenText` (viền đậm và bóng đổ); nút 716×170 → 760×184.
- Kiểm: ảnh `Logs/029-11-navy/nut-huong-dan.jpg`. Chưa xem trên điện thoại (bóng chữ dùng UNDERLAY của TMP).

## 16. Bảng DEV (29/11; người làm: nút bật tắt lỗi, thêm nút reset màn, xu, booster)
- Lỗi: tắt “Hiệu ứng hạt trên bãi” rồi bật lại thì hiệu ứng không chạy, vì `FeelEffects` tự gỡ khỏi animator khi object tắt mà bật lại không nối lại. Sửa: `GameBootstrap.ConnectEffects()`.
- Trang mới “Tiến trình”; thêm `ProgressStore.ClearLevel/ForgetBooster`, `UndoAllowance.Add`, `LevelTimer.AddSeconds` và `DevTools029Tests`.
- Kiểm: EditMode 760, 759 qua / 0 lỗi / 1 bỏ qua. Play trong Editor trên bộ nhớ tạm: tắt bật hiệu ứng nối lại đúng; từng lệnh đổi đúng số. Nút được gọi bằng code, chưa bấm tay trên màn hay trên điện thoại.
- **Nhắc khi nộp:** tắt `GameConfig.devTools`.

--- AI làm điền khi xong ---
## Đã làm
Đợt soát và lập kế hoạch (mục 1–10) không đổi game. Sau đó làm theo yêu cầu của người làm: phố 3D (11), pháo và tiếng thắng (12), tab Cài đặt (13), màu Cài đặt và Tạm dừng (14), nút hướng dẫn (15). EditMode lần cuối 756: 755 qua, 0 lỗi, 1 bỏ qua. Chưa thử điện thoại.

--- Trao đổi ---
## Trao đổi
2026-11-29 11:10 · Claude → Người làm · [HỎI]: duyệt bảng mục 6, lịch mục 7 và trả lời 5 câu mục 9.
2026-11-29 12:38 · Người làm → Claude · [TRẢ LỜI]: Đ1, Đ2 được; Đ2 giữ rực quanh chỗ chơi, càng xa càng bạc. Thêm: pháo thắng như Sand Blocks, tiếng thắng có lực hơn.
2026-11-29 12:38 · Claude → Người làm · [HỎI]: xem ảnh thử Đ2, ảnh động W1, nghe W2; duyệt mục 10 thì tôi bắt đầu làm.
2026-11-29 13:04 · Người làm → Claude · [TRẢ LỜI]: dựng bản 3D có bóng, sắp xếp hợp lý, thử một màn để xem.
2026-11-29 13:04 · Claude → Người làm · [HỎI]: xem `Logs/029-10-audit/pho3d/3d-so-sanh.jpg`, chọn phố 3D hay giữ phố tấm hình.
2026-11-29 15:43 · Người làm → Claude · [TRẢ LỜI]: dựng thành phần 3D, không ghép ảnh; ít đồ, hợp lý.
2026-11-29 15:43 · Claude → Người làm · [HỎI]: chơi thử phố 3D mới (đã là mặc định); ổn thì cho commit.
2026-11-29 15:59 · Người làm → Claude · [TRẢ LỜI]: làm nốt pháo và âm thanh.
2026-11-29 15:59 · Claude → Người làm · [HỎI]: xem pháo, nghe tiếng thắng trong game; ổn thì cho commit cùng phố 3D.
2026-11-29 16:12 · Người làm → Claude · [TRẢ LỜI]: tab Cài đặt làm theo Car Match, xong thì commit.
2026-11-29 16:12 · Claude → Người làm · [HỎI]: xem tab Cài đặt mới; ổn thì commit cả đợt lên 029.
2026-11-29 16:20 · Người làm → Claude · [TRẢ LỜI]: chỉnh màu Cài đặt theo Car Match, cả bảng trong màn.
2026-11-29 16:20 · Claude → Người làm · [HỎI]: xem màu mới; ổn thì commit cả đợt lên 029.
2026-11-29 16:27 · Người làm → Claude · [TRẢ LỜI]: chỉnh chữ nút hướng dẫn, thêm icon.
2026-11-29 16:27 · Claude → Người làm · [HỎI]: xem nút mới; ổn thì commit cả đợt lên 029.
2026-11-29 16:29 · Người làm → Claude · [TRẢ LỜI]: commit các thay đổi đang có.
2026-11-29 16:42 · Người làm → Claude · [TRẢ LỜI]: sửa nút bật tắt ở bảng DEV, thêm nút reset màn, xu, booster.
2026-11-29 16:42 · Claude → Người làm · [HỎI]: thử bảng DEV; ổn thì cho commit.
2026-11-29 16:52 · Người làm → Claude · [TRẢ LỜI]: commit các thay đổi đang có.
