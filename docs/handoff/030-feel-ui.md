# 030 — Cảm giác chạm xe và UI main sau góp ý của lead     Cỡ: L     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 029. Nhánh `030-feel-ui` (mở 30/11 từ `029-boosters-levels`, người làm yêu cầu không commit đợt này vào 029). Các phiếu `030-*` ghi "nhánh 029" là chỗ làm lúc chưa tách.

## Mục tiêu (người chơi)
Chạm và vuốt xe ăn ngay, tay cảm thấy phản hồi; trang chủ sống và đẹp hơn.

Góp ý của lead (người làm chép lại 30/11): chỉnh viền xe cho đẹp; thêm rung khi tương tác với xe; vuốt mượt và nhạy hơn; vẫn hơi khó chịu ở tay; UI main đang hơi xấu.

## A. Cảm ứng — đã duyệt 30/11, sửa một lượt sau
Người làm xem `Logs/030-demo/2-cham-vuot.webm`, `3-lenh-bi-mat.webm`: "phần cảm ứng ok".

| Việc | Hiện tại | Đã duyệt |
|---|---|---|
| Ngưỡng vuốt (`GameConfig.swipeShortSideRatio`) | 0,06 | 0,03 |
| Lệch trục tối đa (`CarGesture`, đang là 0,65) | khoảng 49° | 60° (0,5) |
| Chạm trượt cạnh xe | không ăn | bắt xe gần nhất trong khoảng 0,35 ô ngoài collider |
| Ngón thứ hai (`InputController.ReadPinch`) | hủy mọi lệnh | mỗi ngón ra lệnh riêng; chỉ phóng to khi hai ngón tách hoặc chụm thật |
| `FeelConfig.accelCells` | 1,2 | 0,6 |
| Chạm xe (ngón còn giữ) | chỉ có tiếng | xe nhún khoảng 0,18 s, viền trắng, mắt nhìn theo hướng kéo, nhích tối đa 0,12 ô |
| Rung | 20 ms khi dừng hoặc ra cổng | nhẹ khi chạm, vừa khi dừng; video chỉ minh họa, mức thật chỉnh trên máy |

Đề xuất kèm theo trong chat, video không thể hiện (số cụ thể chọn khi làm): rung khi bị chặn, bàn xoay, trụ xoay, hoàn tác, booster; đâm sau quãng dài thì rung mạnh; nhịp mạnh không bị giãn cách 0,12 s nuốt mất.

Dựng thử dùng viền trắng rộng 5,6 (đơn vị `_OutlineWidth`).

## B. Viền xe — đã xem, chưa nghe người làm duyệt
`1-outline.webm`. Cách dựng thử: pháp tuyến làm mượt theo vị trí đỉnh; lượt 1 ghi stencil theo từng xe (bit 3–7, vì bóng đổ dùng bit 2); lượt 2 vẽ vỏ phồng, bỏ chỗ trùng stencil của chính xe, đẩy 0,14 về camera; rộng 2,4; màu đậm theo màu xe; xe tải dùng lại colormap Kenney. Khử răng cưa 2x trên Android phải đổi Project Settings: hỏi riêng.

## C. UI main và chuyển động màn hình — chưa duyệt, làm lại theo video mẫu
Bản dựng thử `4-ui-main.webm` bị yêu cầu xem lại. Mẫu: video người làm quay Car Match `2026-11-30 09-22-22.mkv` (ngoài repo). Yêu cầu: màn hình có chuyển động, các mảng UI đối chiếu với video, nút chơi khi giữ có cảm giác lõm xuống. Chỉ học cách chuyển động; không chép hình, nhân vật, logo.

### Đối chiếu video mẫu (Claude, 30/11; xem khung hình, không nghe tiếng; đáy cửa sổ game bị cắt nên không thấy thanh tab và trạng thái nhấn nút)
| Mốc video | Mẫu làm gì | Game hiện tại | Đề xuất (chờ duyệt) | Giờ |
|---|---|---|---|---|
| Yêu cầu người làm | Không thấy rõ trạng thái nhấn | `MÀN n`, X: chỉ đổi màu; 3 tab: không phản ứng; nút `UiButtonPress`: chỉ chữ lún | Mọi nút: mặt lún khoảng 12 px, bóng trong mép trên, co 0,96; nhả nảy 1,04 trong 0,15 s | 0,75 |
| 57–64 s | Chỉ xe và nút động, nền đứng yên; xe nhấp giữa 3 nấc (biên độ khoảng 10 px trên khung rộng 1284), giữ khoảng 1 s; mắt đảo, chớp khoảng 2,4 s | Tranh liền, chỉ vệt sáng nút mỗi 3,3 s | Tách xe khỏi tranh, xe nhún và chớp mắt; logo trôi; bong bóng | 1,5–2 |
| 2,7–5,4 s | Về trang chủ: nút phồng khoảng 1,3 lần, lóe trắng và vòng tia, số màn đổi, xu gom ở nút rồi bay về ô, ô xu đếm từng nấc | Xu bay từ giữa màn về ô; số trên nút đổi sẵn | Khoảnh khắc lên màn trên nút, xu xuất phát từ nút | 1 |
| 38,4–39 s; 46,6; 51,5; 54,6 s | Bảng Cài đặt hiện tức thì; Hồ sơ thả từ trên khoảng 0,3 s; Thắng dựng từng lớp, chữ bật từng cái; tim vỡ đập | Chỉ bảng Thắng và mở booster có động | Mọi hộp mở 0,22 s (0,85 → 1,05 → 1), đóng 0,12 s; chữ thắng bật từng cái; tim đập | 1 |
| Các bảng | Nền gần đen; thân bảng chuyển sắc; nút dày | Còn thấy rõ phố; thân bảng phẳng; nút mỏng | Nền tối đậm hơn, thân bảng chuyển sắc, nút dày hơn | 0,75 |
| 14,6; 50,0 s | Vào màn cắt thẳng, biển tên màn rơi xuống khoảng 0,2 s | Màn tải 0,85 s; biển đứng yên | Màn tải 0,4 s (giữ, vì người làm đã yêu cầu), thêm biển rơi | 0,5 |

Ảnh cạnh nhau: `Logs/030-demo/ref-vs-game.jpg` (ảnh game chụp 29/11).

### Video mẫu 2 (`2026-11-30 09-36-27.mkv`): nút bấm và thưởng màn khó
Đo trên cửa sổ game rộng 586 px, thấy đủ thanh tab. Thay hai ý ở bảng trên: trạng thái nhấn đã thấy rõ (vệt tối viền trong ở video 1 cũng là nút đang bị giữ), và biên độ nhấn lấy theo mục này.

- **Giữ nút** (13,9–19,5 s, bấm 5 lần; bảng thắng 4,0–4,4 s): mặt nút thụt vào trong viền khoảng 2–3 px (quy ra khung 1284: khoảng 5 px), hiện khe tối ở mép trên, mép dưới thu lại. Viền, chữ, vị trí, cỡ không đổi. Đổi tức thì trong một khung, giữ suốt lúc đè; hành động chạy khi nhả.
- **Đứng yên:** nút không phóng, không nhấp nhô (rộng 258 px suốt 12,6–19,5 s). Vẻ nổi đến từ viền kem và mép dày.
- **Về trang chủ sau thắng:** 4,75 s co còn 0,93 → 4,99 s phồng 1,25 kèm quầng vàng, giữ khoảng 0,15 s → thu về → 5,37 s lóe trắng, đổi màu và số màn → tia sáng khoảng 1 s → xu bay 6,3–7,4 s, mỗi xu cộng 10.
- **Màn khó:** bảng thắng tím, huy hiệu đầu lâu chữ HARD trên ruy băng, bệ xu tím, quầng sáng sau xu, 60 xu; nút trang chủ tím, nhãn "Hard Level", thẻ x3.
- **Game mình:** nút trang chủ đã đổi đỏ / tím, có huy hiệu; **bảng thắng màn khó giống màn thường**, chỉ khác số xu (20 / 30 / 40 theo mặc định trong `GameConfig.cs`).
- **Đề xuất, chờ duyệt:** (1) mọi nút có trạng thái giữ: mặt lún 8–10 px, khe tối mép trên, chữ xuống theo (mạnh hơn mẫu, vì người làm muốn thấy lõm); (2) bảng thắng Khó nền đỏ, Siêu khó nền tím viền vàng, huy hiệu đầu lâu có sẵn; (3) thẻ hệ số trên nút trang chủ theo số xu thật (x1,5 / x2), không đổi số xu khi chưa duyệt.

### Quy tắc dựng khung (đo 30/11) và bản vẽ lại — chờ người làm duyệt
Người làm nhận xét: UI mẫu "động" hơn vì viền đủ lớn, khung vuông hơn, không bị dài; muốn xem khung vẽ lại trước khi đưa vào game.

| Chi tiết | Mẫu | Game mình (ảnh 29/11) | Bản vẽ lại |
|---|---|---|---|
| Viền bảng / bề ngang bảng | 3 lớp (kem, nâu, vàng) khoảng 3,8% và bóng trong | 1 lớp khoảng 2% | 4,8% và bóng trong |
| Bo góc / bề ngang (ước lượng) | khoảng 16% | khoảng 8% | 15,5% |
| Bề ngang bảng / màn | 72% | 80% | 74% |
| Cao/rộng bảng | Thắng 1,30; Tạm dừng 0,98 | Thắng 1,29; Thất bại 1,42; Kẹt xe 1,60; Tạm dừng 1,38 | 1,22–1,34 |
| Cao/rộng nút chính | khoảng 0,40 | 0,20–0,27 | 0,33–0,47 |
| Nền sau bảng | gần đen | còn thấy rõ phố | tối 87% |

Bảng Thắng không dài hơn mẫu; cảm giác dài đến từ nút dẹt và các bảng xếp 3–4 nút chồng.

Ảnh và script: `Logs/030-demo/ui2/` (`1-mau-cu-moi.jpg` … `4-nut-giu.jpg`, `ui2.py`; chép sang `tools/` khi được duyệt). Đổi cách xếp nút, cần duyệt: Thắng và Thất bại đặt Trang chủ thành nút vuông cạnh nút chính; Tạm dừng còn một nút Tiếp tục lớn và ba nút biểu tượng; Kẹt xe đặt Chơi lại và Trang chủ cạnh nhau. Không bỏ chức năng nào.

## Phạm vi — Không làm
Đổi luật chơi; xem trước chỗ xe dừng; còi xe.

## Tiêu chí xong + bậc kiểm
A: EditMode cho ngưỡng, góc, bắt xe gần, hai ngón (V1); Play (V2); rung và độ nhạy trên điện thoại (V3). B, C: ảnh hoặc video Game view và điện thoại (V3).

## Điều dễ làm sai
Bắt xe gần nhất không được giành chạm của nút bàn xoay và trụ xoay; bài dạy vẫn phân biệt chạm với vuốt; mỗi ngón tối đa một lệnh; đang chọn xe cho booster thì không ra lệnh.

--- AI làm điền khi xong ---
## Đã làm (A, 30/11; chưa commit)
- `InputController` viết lại: mỗi ngón một cử chỉ, bắt xe gần nhất, phóng to chỉ khi hai ngón tách hoặc chụm; `CarGesture` nhận góc lệch từ config.
- Phản hồi chạm: `CarView.Press/Pull/LetGo`, `CarBody` nhún và nhích, `CarEyes.Attend`, viền trắng bằng property block (không tạo material).
- `Haptics` theo mức (`HapticKind`, `HapticThrottle`), `FeedbackRouter` nối dừng, ra cổng, đẩy, xoay, cổng tường, hoàn tác, booster, bị chặn.
- Số mới (asset đã lưu qua Editor): `GameConfig.swipeShortSideRatio` 0,06 → 0,03; thêm `swipeAxisMinDot` 0,5, `nearCarCells` 0,35, `pinchStartRatio` 0,025. `FeelConfig.accelCells` 1,2 → 0,6; `shortVibrationMs` 20 → `hapticBumpMs` 24; `vibrationAmplitude` 80 → `hapticBumpAmplitude` 150; thêm nhóm 030 (`touchOutlineWidth` 2,5).
- Lưu asset lần này Unity ghi thêm các field mới theo giá trị mặc định đang dùng, gồm `devTools: 1` (trước chưa lưu): muốn tắt bảng DEV phải bỏ tick trong `GameConfig.asset`.
- Không đổi scene, prefab, package, Project Settings.

## Test và kết quả
EditMode 774: 773 qua, 0 lỗi, 1 bỏ qua (thêm `Touch030Tests`, 14 bài). Console sạch. Play trong Editor màn 16 trên bộ nhớ tạm, gọi `Press/Move/Lift` bằng code: chạm thì xe sáng viền; vuốt lệch 55° xe chạy 2 ô; chạm trượt 0,25 ô cạnh xe vẫn ăn; hai ngón chồng nhau thì cả hai xe chạy. PlayerPrefs không đổi (68 khóa).

## Chưa kiểm
Cảm ứng thật, độ nhạy, rung, chụm hai ngón, fps trên điện thoại; xem động cú nhún và nhích. Viền trắng còn răng cưa ở gương và cản trước (do shader viền cũ, mục B chưa duyệt).


## Đã làm (B, C đợt 1, 30/11 khoảng 10:40; người làm: "thử theo ý của bạn và các thứ kia vào game đi")
- Viền xe: `CarOutline`, `CarOutlineStyle`, shader `Car Outline` và `Car Outline Mask`, menu `030 Art/Setup Car Outline` (làm mượt lưới, đổi material xe sang `Toy Lit`, `touchOutlineWidth` → 5,6).
- Bảng: `DialogPop` (mở nảy 0,22 s, số ở `UiTheme`), `DialogSkin` (ba màu và huy hiệu theo độ khó), `UiButtonPress` thay hình "đang giữ", menu `030 UI/Apply Dialog Frames`. Ảnh khung chép vào `Art/UI/Frames030`.
- **Chưa áp vào asset và scene**: hệ thống quyền chặn lệnh chạy menu; người làm bấm `Tools/Squeaky Lane/030 Apply All`. Chạy lại được.
- EditMode 778: 777 qua, 0 lỗi, 1 bỏ qua (thêm `Ui030Tests`, 4 bài). Console không lỗi dự án. Chưa Play kiểm viền và bảng mới.

## Trang chủ (30/11, từ phiếu 030-b)
Code và ảnh đã vào `Assets` (`MenuIdleView`, `PlayButtonPop`, `Art/UI/Menu030`); scene chờ người làm bấm `Tools/Squeaky Lane/030 Apply All` (một lần cho viền xe, bảng, nút giữ và trang chủ).

## Soát trong Play (30/11 10:40–10:50)
Người làm mới chạy `Apply Menu Motion`; viền xe và khung bảng **chưa áp**. Trang chủ trong Play (bộ nhớ tạm, 1284×2778): hết dải xanh, xe đổi tư thế giữa hai ảnh, bong bóng bay; cú phồng đổi nút màn 9 sang màn 10 Khó đúng mốc (ảnh `Logs/030-demo/play2-home.jpg`, `play2-pop.jpg`, dựng bằng cách gọi `PopHomeButton`, chưa đi qua cảnh thắng thật). EditMode 778: 777 qua, 1 bỏ qua. PlayerPrefs không đổi (71 khóa).

## Soát đợt 2 sau `030 Apply All` (30/11)
Play trong Editor, bộ nhớ tạm, 1284×2778: viền xe và viền trắng khi chạm (màn 25); Tạm dừng, Xác nhận rời, Thắng thường / Khó / Siêu khó, Hết giờ, Kẹt xe, Mua booster đều đúng khung mới, không thấy lệch; giữ nút "Tiếp tục" thấy lõm. Ảnh `Logs/030-demo/play3-*`. PlayerPrefs không đổi (71 khóa). Sửa `Reward023Tests.MenuSettings_IsAFullPageBesideTheHomePage`: bảng Tạm dừng chờ bộ khung 030 thay bộ xanh đậm 029. EditMode 778: 777 qua, 0 lỗi, 1 bỏ qua.
**Chưa soi:** bảng Mở booster trong Play, hình "đang giữ" của từng nút, cú nảy mở bảng khi xem động, về trang chủ qua cảnh thắng thật, tỉ lệ màn khác, máy Android.
**Chưa làm (chưa duyệt):** xếp lại nút trong bảng, biển tên màn rơi, màn tải ngắn hơn, thẻ x1,5 / x2.
**Lệch quy tắc cần người làm biết:** yêu cầu đầu phiên là "không đụng AssetCar", menu viền xe đổi shader của sáu material `AssetCar/M_Car_*` (không đổi model, ảnh). Muốn giữ nguyên AssetCar thì chép material sang `Art/Cars/Outline` và trỏ prefab sang đó.

## Dọn sau khi người làm duyệt hình (chưa xóa gì; xóa asset phải hỏi)
- `Logs/030-demo`, `030-menu`, `030-art`, `030-btn`: khoảng 410 MB đồ tạm, git bỏ qua, không vào APK.
- Công cụ áp một lần `Scripts/Editor/CarOutlineTools.cs`, `DialogFrameTools.cs`, `MenuMotionTools.cs`: không vào APK; `Ui030Tests` gọi `CarOutlineTools.Smooth`, xóa thì sửa test. Xóa rồi không áp lại được bằng một nút.
- `Art/UI/Menu/menu_wash_exit.png` còn vào bản build vì `Image` đã tắt vẫn trỏ tới: gỡ tham chiếu rồi mới nhẹ APK.
- Ảnh cũ `Play.unity` không dùng (`Menu/menu_ip`, `menu_ip_a`, `menu_wash_exit_face`, `Logo/fx_dot`, `fx_trail`): kiểm tham chiếu khác trước khi xóa.

--- Trao đổi ---
## Trao đổi
2026-11-30 09:31 · Người làm → Claude · [TRẢ LỜI]: phần cảm ứng ok, lưu lại để sửa một lượt; UI main phải xem lại, đối chiếu video Car Match.
2026-11-30 10:56 · Claude → Người làm · [BÁO]: đã soát khung bảng và viền xe trong Play, test xanh, chưa commit; chờ duyệt hình và quyết chuyện material AssetCar.
2026-11-30 11:05 · Người làm → Claude · [HỎI]: bấm nút xoay rất khó chịu; đế xoay vẽ lại sao cho hợp lý; nút màn Thường cần nhiều màu.
2026-11-30 11:05 · Claude → Người làm · [BÁO]: nguyên nhân nút xoay: màn 15 hai xe cùng trên bàn, `TableButtons` lấy xe đầu tiên và đẩy nút sang làn bên kia nên đè lên xe thứ hai; không xe nào xoay được. Bản sửa (chỉ hiện nút khi xoay được) chờ thoát Play. Hình: phiếu 030-d.
2026-11-30 11:07 · Claude → Người làm · [BÁO]: đã áp bản sửa nút xoay (`TableButtons.Refresh` chỉ gắn nút cho xe xoay được; thêm `TableButtonShowsOnlyWhenACarCanRotate`). EditMode 779: 778 qua, 1 bỏ qua. Play màn 15 bộ nhớ tạm: bàn hai xe không có nút, chạm xe bùn chạy, nút hiện ở làn trống và xoay được. PlayerPrefs 75 khóa không đổi. Chưa thử trên điện thoại.
2026-11-30 11:11 · Claude → Người làm · [BÁO]: nút màn Thường đã đổ màu và vào game (EditMode 778 qua, 1 bỏ qua; PlayerPrefs 75 khóa không đổi). Mẫu đế xoay A/B/C ở `Logs/030-art2/out/preview_turntable.jpg`, đề xuất A, chờ chọn rồi mới dựng 3D.
2026-11-30 11:21 · Claude → Người làm · [BÁO]: đế xoay mẫu A đã vào game (phiếu 030-e); màn 8 và 15 soát trong Play, EditMode 779 qua, 1 bỏ qua; chưa commit, chưa thử trên điện thoại.
2026-11-30 14:51 · Claude → Người làm · [BÁO]: sang chat mới. Sau phiếu 030-e đã thêm (phiếu 030-f): cổng cọc chổi, mắt xe nằm ngang, nút trang chủ đổi số sau khi màn che tan; cú ting đã làm rồi bỏ và xóa ba asset. EditMode 791: 790 qua, 1 bỏ qua. Cả đợt 030 chưa commit (đã hỏi, chờ trả lời), chưa thử trên điện thoại, chưa build.
