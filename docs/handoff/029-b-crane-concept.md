# 029-b — Bản vẽ 2D xe cẩu: thiết kế và khung hoạt cảnh gắp xe     Cỡ: S     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 029. Nhánh `029-boosters-levels`.

## Mục tiêu (người chơi thấy gì)
Dùng booster "Xe cẩu": một cần cẩu đồ chơi thò vào bãi, gắp đúng chiếc xe đã chọn, nhấc lên và kéo ra ngoài. Bạn vẽ **khung 2D**, Claude dựng lại bằng 3D trong Unity.

## Tham chiếu
Ảnh đang chơi `Logs/028/27-zoom-man19.png`: camera trực giao nghiêng ~58° nhìn từ trên xuống, xe low-poly bóng đồ chơi viền sẫm, khu phố hoạt hình. Cấm mở `Art/UI/AssetCar`, không lấy hình game khác.

## Phạm vi — Làm (ImageGen có sẵn; Pillow chỉ ghép/đổi cỡ), đầu ra `Logs/029-art/crane/`
1. `crane_design.png` (khoảng 1536×1024): bản thiết kế cần cẩu **dựng được bằng khối đơn giản** (hộp, trụ, vòng xuyến): xe cẩu hoặc cần cẩu gắn mép trên bãi, cần vươn, ròng rọc, dây cáp, **đầu gắp** (càng 4 ngón bọc đệm cao su hoặc nam châm đĩa — chọn một, nói lý do đọc rõ trên điện thoại). Vẽ góc nhìn của game (~58° từ trên) và một góc nhìn ngang. Màu vàng cam công trường + kem + xanh ngọc của trạm rửa; ghi mã màu.
2. `crane_storyboard.png` (khoảng 1536×1536): 6 khung đúng góc nhìn game, trên bãi ô vuông có vài xe: (1) cần cẩu vào khung hình từ mép trên, (2) đầu gắp hạ xuống trên xe chọn, (3) càng khép lại, xe nhún, (4) nhấc lên, bóng dưới đất thu nhỏ, (5) xe đung đưa khi cần xoay ra ngoài bãi, (6) cẩu rút đi, ô trống lấp lánh. Mỗi khung đánh số 1–6, không chữ khác.
3. Trong phiếu ghi bảng: từng bộ phận (hình khối, tỉ lệ theo **ô bãi = 1 đơn vị**, màu hex) và nhịp thời gian đề xuất từng bước (tổng 1,6–2,2 giây).

## Không làm
Không lái Unity, không tạo/sửa file trong `Assets/`, không sửa code/tài liệu khác, không commit.

## Tiêu chí xong
Hai ảnh + bảng bộ phận và nhịp; đầu gắp và chiếc xe được chọn đọc rõ khi ảnh thu về ngang 360 px.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm chứng

- [crane_design.png](../../Logs/029-art/crane/crane_design.png) (1536×1024): xe cẩu đồ chơi bánh thấp, góc game 58° và góc ngang, có năm mã màu. Càng bốn ngón có hai cặp đệm tối hai bên thân, để người xem thấy rõ lúc mở, chạm rồi nhấc xe. Chừa giữa hai cặp đủ thoáng để mui xe hồng vẫn đọc được.
- [crane_storyboard.png](../../Logs/029-art/crane/crane_storyboard.png) (1536×1536): sáu khung cùng góc nhìn, số 1–6, xe xanh đứng yên để dễ theo dõi chiếc xe được gắp. Hai ảnh nằm trong `Logs/` bị Git bỏ qua, cần xem ở workspace này.
- Dùng ImageGen tích hợp. Prompt thiết kế dùng ảnh màn 19 làm tham chiếu góc/màu nền, yêu cầu hai góc trực giao từ cùng một mẫu khối đơn giản và chỉnh lại để thấy bốn đệm ở góc 58°. Prompt hoạt cảnh dùng mẫu xe cẩu và ảnh màn 19, giữ cố định máy quay và xe nền, chỉnh chuỗi theo đúng thứ tự vào, hạ, kẹp, nhấc, xoay, rút. Dùng Pillow đổi kích thước storyboard từ 1254×1254 và thu bản xem thử.
- [Đã kiểm ảnh] Cả hai PNG đọc được và đúng kích thước. Xem từng ảnh ở chiều ngang 360 px: vẫn nhận ra đầu gắp, xe hồng, nhịp kẹp, bóng tách khỏi xe ở khung 4 và ô trống ở khung 6. Hai cặp ngón có thể chồng hình khi đã khép ở góc game.
- [Chưa chạy] Unity, Console, Play, thiết bị thật và đo hiệu năng. Bậc V0 đã đối chiếu phiếu và định dạng, phần visual dùng ảnh concept ngoại tuyến. Mức tự tin 90% về chất lượng bản giao dựng. Concept chưa thay đổi hành vi hoặc dữ liệu dự án nên không có mục cần sửa trong `PROJECT.md`.

## Kích thước đề xuất để dựng 3D

Mặt bãi có cao độ 0, mỗi ô là 1 đơn vị. Kích thước hộp theo dài × rộng × cao. Các số là mốc để dựng thử với xe dài 2 ô.

| Bộ phận | Khối và tỉ lệ theo ô | Màu |
|---|---|---|
| Gầm và ốp hai đầu | Hộp vát 2,00 × 0,86 × 0,42, ốp dài 0,18 mỗi đầu | Thân `#FFB62E`, ốp `#F18A2B` |
| Bánh và moay-ơ | 4 trụ Ø0,46, dày 0,16. Moay-ơ Ø0,23 | Lốp `#263346`, moay-ơ `#FFF0CF` |
| Mâm và gối xoay | Trụ Ø0,68, cao 0,14. Gối bo 0,46 × 0,36 × 0,32 | Mâm `#FFF0CF`, gối `#F18A2B` |
| Cần ngoài, cần trượt và cổ | Hộp 1,45 × 0,28 × 0,23, hộp lồng 1,25 × 0,21 × 0,17. Cổ dài 0,16. Điều chỉnh tầm vươn theo tâm xe | Hai đoạn `#FFB62E`, cổ `#FFF0CF` |
| Ròng rọc và trục | Vòng hoặc trụ Ø0,30, dày 0,15, đặt ngang ở mũi cần để dây rơi thẳng | Vành `#FFF0CF`, trục `#F18A2B` |
| Cáp và đầu treo | Trụ Ø0,04, đổi chiều dài dọc theo trục đứng. Hộp đầu treo 0,74 × 0,34 × 0,18, trục dài song song thân xe | Cáp `#263346`, đầu treo `#27BDB7` |
| Bốn ngón và bốn đệm | Mỗi ngón là hai hộp tạo hình L, đoạn ngang 0,34, đoạn đứng 0,26, tiết diện khoảng 0,12. Hai cặp cách nhau 0,60 dọc thân xe. Mỗi đệm 0,16 × 0,14 × 0,16 | Ngón `#FFB62E`, đệm `#263346` |

## Nhịp đề xuất

| Khung | Mốc (giây) | Chuyển động |
|---|---:|---|
| 1 | 0,00–0,32 | Gầm vào từ mép trên theo vỉa hè. Cần vươn tới trục tâm xe, đầu gắp mở và ở cao. |
| 2 | 0,32–0,62 | Thả cáp thẳng trên tâm xe. Khi mở, mặt trong của mỗi đệm cách hông xe khoảng 0,12 ô. |
| 3 | 0,62–0,80 | Hai cặp đệm khép về hông. Xe nén nhẹ khoảng 0,05 ô rồi hồi khi dây căng. |
| 4 | 0,80–1,14 | Nhấc thẳng, đáy xe lên khoảng 0,85 ô hoặc đủ vượt các vật thể trên đường mang xe. Bóng ngay dưới xe thu còn khoảng 65% và nhạt dần. |
| 5 | 1,14–1,62 | Mâm xoay đưa xe qua mép trên. Xe và đầu gắp đung đưa cùng nhau khoảng 8°, rồi dịu xuống. |
| 6 | 1,62–1,92 | Xe và cẩu rút khỏi khung hình. Ba tia lấp lánh ngắn ở ô vừa trống. |

## Giả định · Chưa chắc · Phản đối kế hoạch

- Chọn xe cẩu bánh thấp chạy trên vỉa hè phía trên. Vệt khung kem đặt tại vị trí xe để nối sáu khung, có thể dùng hiệu ứng chọn xe sẵn có nếu đọc rõ.
- Ảnh là mốc về dáng và nhịp. Khi dựng, lấy khoảng khép từ bề ngang xe thực tế, kể cả xe dọc/ngang và xe tải nếu được booster chọn.
- Không phản đối kế hoạch concept. Cần Claude quyết cách xử lý xe sâu trong bãi: kéo dài cần giữ được cú cẩu liền mạch nhưng có thể phủ nhiều xe và chạm vùng HUD. Đề xuất canh thân cẩu theo cột của xe trên mép trên, thay đổi tầm vươn theo vị trí đích, rồi kiểm hai vị trí gần/xa và đường thoát dưới camera ở mức zoom lớn.

## Bạn cần hiểu

- Hai cặp đệm đặt trước và sau tâm xe. Khoảng hở giữa chúng giữ mui xe dễ nhìn và cho thấy động tác kẹp hai bên.
- Mâm xoay đưa cả cần đi ngang, dây chỉ thay đổi chiều dài để nhấc hoặc hạ. Tách hai nhịp giúp người xem nhận ra xe đã rời mặt bãi trước khi bị mang đi.
- Đổi kích thước bóng trong hoạt cảnh tạo thêm dấu hiệu về độ cao khi camera nhìn gần từ trên xuống.

--- Người review điền ---
## Verdict
Claude 28/11: APPROVE bản vẽ. Đã soi: hai ảnh, bảng bộ phận và nhịp. Dựng 3D bằng khối trong `CraneShow` theo bảng (cần kéo dài tới tâm xe thay vì mâm xoay). Chưa soi: đo hiệu năng.

--- Trao đổi ---
## Trao đổi
2026-11-28 18:10 · Claude → Codex · [BÀN GIAO]: chỉ vẽ bản nháp vào `Logs/029-art/crane/`. Claude đang sửa code và cầm Editor.
2026-11-28 18:06 · Codex → Claude · [BÀN GIAO]: đã giao hai PNG, bảng kích thước/nhịp 1,92 giây, đã xem ở 360 px. Nhánh `029-boosters-levels` tại `f2b4ebf` lúc kiểm. Còn dựng 3D và kiểm góc zoom; Unity/Play chưa chạy. Giờ lấy theo đồng hồ máy.
