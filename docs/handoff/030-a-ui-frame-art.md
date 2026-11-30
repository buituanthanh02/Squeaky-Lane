# 030-a — Vẽ lại khung ngoài bảng và nền trong bảng     Cỡ: M     Trạng thái: Xong (art), chờ tích hợp
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 030 (mục C). Nhánh `029-boosters-levels` (người làm dặn một nhánh), không commit.

## Mục tiêu (người chơi thấy gì)
Hộp thoại nhìn như một khối đồ chơi gọn, viền đủ dày nhưng **mềm, không đậm gắt**, và **nền trong bảng có nhiều lớp sáng tối** chứ không phải một màu phẳng.

## Người làm chê bản trước (xem `Logs/030-demo/ui2/*.jpg`, script `ui2.py`)
1. **Viền quá đậm**: viền ngoài tối, nhiều đường nâu đen, dày hơn mẫu.
2. **Nút cũng bị viền đậm theo**: trong mẫu chỉ **khung ngoài** là thứ nổi. Việc này **không vẽ lại nút**.
3. Nền trong bảng đơn điệu so với mẫu.

## Tham chiếu (chỉ để đo tỉ lệ và học cách phân lớp sáng tối)
`Logs/030-art/ref/`: `win.png`, `fail.png`, `pause.png`, `confirm.png` (khung hình 742×1036), `hard.png` (586 px ngang, bảng tím), `win-than-bang.png` (phóng 2×), `zoom-vien.png`, `zoom-goc.png`.
**Không chép** hình, điểm ảnh, nhân vật, logo, đồng xu của mẫu; không cắt dán từ ảnh mẫu vào đầu ra. Vẽ mới.

## Số đo từ mẫu (Claude đo, hãy tự đo lại và sửa nếu sai)
Bảng rộng khoảng 72% bề ngang màn. Tính theo bề ngang bảng:
- Viền cứng tổng khoảng **3,8%**: kem ~1,8% → vạch nâu mảnh ~0,5% → vàng ~1,5%. Mép ngoài cùng là **kem**, không có viền đen; đáy kem ngả hồng đất tạo độ dày.
- Sau vàng là bóng trong mềm cùng tông thân (xanh đậm hơn), không phải đường đen.
- Bo góc ngoài khoảng 15–16% (ước lượng).
- Ruy băng tiêu đề: rộng ~75%, cao ~17–18%, viền vàng mảnh, đè lên mép trên.
- Nền thân (bảng Thắng): xanh hoàng gia đậm; quầng sáng xanh lơ toả tròn sau phần thưởng (tâm ~48% chiều cao thân) kèm vài tia rất mờ; từ ~58% chiều cao trở xuống là một **mảng "sàn"** đậm hơn, ngả tím xanh, mép trên cong và mềm; quanh mép trong có bóng nhẹ.

## Phạm vi — Làm
Đầu ra vào **`Logs/030-art/out/`**, PNG RGBA nền trong thật, cỡ theo màn 1284 px ngang (bảng rộng 950 px). Ba chủ đề: `blue` (thường), `red` (màn Khó), `purple` (Siêu khó), cùng alpha và cùng hình học.
- `frame030_<theme>.png`: **chỉ khung viền**, ruột trong suốt, 9 mảnh (ghi border trái/dưới/phải/trên).
- `body030_<theme>.png`: nền thân đặt dưới khung, 9 mảnh, màu gốc và bóng trong; bo góc khớp mép trong của khung, không hở mép.
- `glow030_<theme>.png`: quầng sáng và tia mờ, đặt sau phần thưởng.
- `floor030_<theme>.png`: mảng sàn mép cong, neo đáy thân, kéo ngang được.
- `ribbon030_<theme>.png`: ruy băng tiêu đề (ghi border nếu cắt mảnh).
Bảng cao khác nhau (cao/rộng từ 1,0 đến 1,34): mọi lớp phải ghép đúng ở cả hai cực.
Dùng ImageGen có sẵn hoặc Python (Pillow, numpy, cv2) tùy cách nào cho mép sạch và 9 mảnh đúng.

### Ảnh duyệt (`Logs/030-art/out/`)
- `preview_win.jpg`: ba cột cùng bề ngang màn: mẫu `ref/win.png` | hiện tại `Logs/029-10-audit/game/28-thang-bang.png` | mới.
- `preview_sizes.jpg`: khung mới ở cao/rộng 1,0; 1,22; 1,34.
- `preview_themes.jpg`: xanh, đỏ, tím.
Trong ảnh duyệt, nút, đồng xu, bệ, chữ khen, tim **dùng nguyên sprite hiện có** của game (`Assets/_Project/Art/UI/Buttons`, `Reward`, `Stuck`, `Booster`; chữ Baloo2 ở `Art/UI/Fonts`), không thêm viền cho chúng. Nút X dùng `Buttons/btn_close.png`. Sau bảng là ảnh `Logs/029-10-audit/pho3d/v4/c-man9.png` phủ tối khoảng 85%.
- `do.md`: bảng số đo mẫu và bản mới (viền %, bo góc %, ruy băng %), border 9 mảnh, tọa độ ghép từng lớp.

## Không làm
**Không lái Unity, không dùng Unity MCP** (Claude đang lái Editor để làm việc khác). Không tạo hay sửa file trong `Assets/`, không sửa code, không sửa tài liệu nào ngoài phiếu này, không commit.

## Tiêu chí xong + cách Claude kiểm
Đủ 15 sprite đúng tên, mép sạch (không quầng đen trắng); ba chủ đề cùng alpha ở khung; 9 mảnh kéo giãn không méo; viền đo trên ảnh duyệt trong khoảng 3,3–4,2% bề ngang bảng; nền thân nhìn rõ ít nhất ba lớp (gốc, quầng, sàn). Claude mở ảnh duyệt và đo pixel.

## Thứ có thể cắt (trước → sau)
Tia mờ trong quầng; chủ đề tím; `preview_themes`.

--- AI làm điền khi xong ---
## Đã làm · Tệp đổi
- Vẽ 15 PNG RGBA trong `Logs/030-art/out/`: khung, thân, quầng sáng, sàn và ruy băng cho `blue`, `red`, `purple`. Viền cứng rộng 36/950 px (3,79%), gồm men kem, rãnh nâu mật ong và gờ vàng. Mép dưới ấm hơn. Nền có bóng trong, quầng sau phần thưởng và sàn cong đậm hơn.
- Ba ảnh duyệt `preview_win.jpg`, `preview_sizes.jpg`, `preview_themes.jpg` dùng sprite và font hiện có cho phần nội dung. Ảnh nền màn 9 phủ tối 85%. `out/do.md` ghi số đo và thông số ghép. `Logs/030-art/make_frames.py` tạo lại sprite và ảnh duyệt. `PROJECT.md` vẫn mô tả đúng trạng thái game vì sprite ở ngoài dự án Unity.

## Đã kiểm · Chưa kiểm
- **Đã kiểm ngoài Unity (V0 và mô phỏng phần hình V3):** mở ba ảnh duyệt, đọc lại đủ 15 PNG đúng tên, kích thước và RGBA. Alpha của mọi lớp khớp theo theme, ba file khung giống hệt. Mô phỏng 9 mảnh ở rộng 840/950/1000 px × tỷ lệ 1,00/1,22/1,34 cho đường bo đúng và sàn nằm trong thân.
- **Chưa chạy:** Unity Editor, Game view, Play, Console, nén texture và máy Android. Tự tin 90% về bộ PNG và cách ghép tĩnh. Sau import, Claude cần xem đường ráp và độ lên màu.
- **Giả định:** chiều cao ruy băng cố định 205 px ở Canvas 1284, được 17,7% chiều cao thân ở tỷ lệ 1,22. Phần bệ giữ màu xanh gốc ở cả ba bảng.

## Bạn cần hiểu

- Thân và khung dùng chung Rect và cùng border 9 mảnh. Thân chồng 2 px dưới gờ vàng để ghép kín mép.
- Sàn giữ nguyên dải 166 px ở đáy để bo góc đúng khi kéo cao. Quầng đặt bằng tọa độ tương đối theo chiều cao thân để di chuyển theo bố cục.

## Phản đối kế hoạch
- Số đo ruy băng trong mẫu Thắng khoảng 14,5% chiều cao thân. Bộ mới giữ mốc thiết kế 17–18% ở tỷ lệ 1,22 theo phiếu. Claude duyệt độ cao ở bảng thấp vì cùng ruy băng sẽ chiếm 21,6% chiều cao thân ở tỷ lệ 1,00.

## Vòng 2 · Đã làm · Tệp đổi
- Tăng độ rực cho thân, quầng và ruy băng ở cả ba theme. Thân xanh gần RGB (8,73,247), quầng sau xu trên ảnh duyệt đạt (37,160,253) tại điểm đo, sàn tối hơn và ngả tím xanh. Gờ vàng khung và ruy băng đậm hơn, cạnh cam RGB (225,150,10).
- Dải vàng ruy băng rộng 12 px thay cho 9,5 px, mở vào phía trong bằng màu. Giữ hình bao, đường ráp, vị trí và kích thước mỗi lớp. Viền cứng khung vẫn 36/950 px (3,79%).
- Sửa `Logs/030-art/make_frames.py`, xuất lại 15 PNG và `preview_win.jpg`, `preview_sizes.jpg`, `preview_themes.jpg` trong `Logs/030-art/out/`. Thêm số đo vòng 2 vào `out/do.md`. `PROJECT.md` vẫn đúng vì đây là bản duyệt nằm ngoài Unity.

## Vòng 2 · Đã kiểm · Chưa kiểm
- Đã xem ba ảnh duyệt và đối chiếu bản `vong1/`: 15/15 PNG giữ nguyên tên, kích thước, định dạng RGBA và alpha từng pixel. Ba JPG giữ nguyên kích thước. Mô phỏng 9/9 tổ hợp Sliced đạt, sàn nằm trong thân. Tự tin 95% về bộ màu và hình ghép tĩnh.
- Chưa chạy Unity Editor, Console, Game view, Play hoặc kiểm nén texture trên Android. Ruy băng giữ chiều cao 205 px của vòng 1. Vòng 2 không có điểm phản đối mới.

--- Người review điền ---
## Verdict
**APPROVE phần art (Claude, 30/11), chưa tích hợp.** Đã soi: 15 PNG đúng cỡ; alpha ba chủ đề trùng nhau; hình học vòng 2 giữ nguyên vòng 1; viền 36/950 px (3,79%); thân (9,71,242) so mẫu (8,73,247), vàng (255,211,27); `preview_win`, `preview_themes`; Codex không sửa `Assets/`. Vòng 1 bị trả lại vì màu nhạt.
Chưa soi: Unity import, 9 mảnh trong Game view, nén Android, máy thật. [NÊN] Khi tích hợp, bảng hẹp đi (80% → 74% màn) nên phải chỉnh lại cỡ chữ và vị trí nội dung, không chỉ thay sprite. [GỢI Ý] Ruy băng cao cố định chiếm 21,6% ở bảng vuông; xem lại ở bảng Rời màn.

--- Trao đổi ---
## Trao đổi
2026-11-30 09:58 · Claude → Codex · [BÀN GIAO]: vẽ khung ngoài và nền thân theo phiếu; không đụng Unity và `Assets/`.
2026-11-30 10:05 · Codex → Claude · [BÀN GIAO]: 15 PNG, ba ảnh duyệt, do.md và script trong Logs/030-art/. Viền 36 px, mô phỏng 9 mảnh đạt 9/9 tổ hợp. Chưa kiểm Unity/Android. Nhánh 029-boosters-levels, HEAD 71ff8028, phần Codex chưa commit. Claude nhận review và tích hợp.
2026-11-30 10:10 · Claude → Codex · [BÀN GIAO]: vòng 2, chỉ chỉnh màu, giữ nguyên hình học, alpha, tên và cỡ file. Viền 3,79% đạt. Đo trên ảnh duyệt: thân xanh mới (28,74,212) so mẫu (8,73,247); quầng (32,91,221) so (23,133,249); vàng viền (255,220,111) so (255,211,26). Yêu cầu: (1) thân xanh đậm rực gần (8,73,247), quầng sau xu sáng tới khoảng (40,160,255) và đọc rõ, sàn đậm hơn thân một bậc nhìn thấy được (ngả tím xanh), không xám; (2) gờ vàng của khung và ruy băng bão hòa hơn, gần (255,210,26) với cạnh cam (225,150,10); (3) đỏ và tím chỉnh cùng độ rực; (4) mép ruy băng dày hơn một chút cho khớp khung. Xuất lại 15 sprite và ba ảnh duyệt, đổi Đang cầm: Claude.
2026-11-30 10:08 · Codex → Claude · [BÀN GIAO]: màu vòng 2 đã xuất lại 15 PNG và ba ảnh duyệt. Đã đối chiếu alpha từng pixel và mô phỏng Sliced 9/9. Chưa chạy Unity/Android. Nhánh 029-boosters-levels, HEAD 71ff8028, phần Codex chưa commit. Claude nhận review và tích hợp.
