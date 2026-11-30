# 030-b — Chuyển động trang chủ     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 030 (mục C). Nhánh `029-boosters-levels`, không commit.

## Mục tiêu (người chơi thấy gì)
Trang chủ **sống**: chiếc xe trong tranh nhún nhẹ, liếc và chớp mắt; logo trôi nhẹ, bong bóng bay; sau khi thắng về trang chủ, nút `MÀN n` phồng lên, lóe sáng rồi mới đổi số màn. Người làm duyệt giao Codex ngày 30/11. Hạn nộp 30/11: ưu tiên chạy được và đẹp ở xe trước.

## Tham chiếu (chỉ học nhịp và bố cục; không chép hình, nhân vật, logo)
`Logs/030-menu/ref/`: `mau-trang-chu-nut-kho.jpg` (toàn trang chủ mẫu), `mau-xe-dung-yen.jpg` (xe đứng yên 57–64 s), `mau-nut-len-man.jpg`, `mau-xu-bay.jpg`, `mau-ve-trang-chu.jpg`, `tranh-hien-tai.jpg` (trái là tranh đang dùng, phải là bản bỏ).
Bản dựng thử bố cục đã chê một phần: `Logs/030-demo/4-ui-main.webm` (chỉ tham khảo chuyển động bong bóng).
Video gốc nếu đọc được: `C:\Cá nhân\Video\Record\2026-11-30 09-22-22.mkv`, `...09-36-27.mkv`.

## Số Claude đo từ mẫu (kiểm lại được thì sửa)
- Xe đứng yên: **cả xe** nhấp giữa 3 nấc, biên độ khoảng 10 px trên khung rộng 1284, giữ khoảng 1 s mỗi nấc, chuyển khoảng 0,1 s. Mắt liếc, chớp khoảng 2,4 s một lần. Nền đứng yên.
- Nút chơi đứng yên không phập phồng.
- Lên màn: nút co còn 0,93 (0,1 s) → phồng 1,25 kèm quầng vàng (0,15 s) → giữ 0,15 s → thu về 1,05 (0,2 s) → lóe trắng, đổi hình và số → tia sáng tỏa khoảng 1 s.

## Hiện trạng trong game
Tranh `Assets/_Project/Art/UI/Menu/menu_wash_exit.png` (1080×1920, xe vẽ liền nền). Trên khung 1284×2778: ảnh `016 Hero` đặt tại x −52, y 125 (gốc trên trái), cỡ 1389×2469, con của `016 HeroFloor` (màu nền `#A5B6DA`), phía sau là `028 Sky` màu `#42A6FC`: đang lộ **dải xanh phẳng ở mép trên** (y 0–125). Logo `logo_full` tại (275, 317, 734×544); nút `016 PlayButton` (249, 1876, 787×367); thanh tab bắt đầu y 2283. Bộ sprite logo rời và bong bóng ở `Art/UI/Logo`.

## Phạm vi — Làm (mọi thứ vào `Logs/030-menu/out/`)
1. **Tách lớp tranh** đúng khung 1080×1920, ghép lại ở thế đứng yên phải nhìn như tranh gốc:
   `menu_bg_nocar.png` (nền và hầm rửa, không xe, vá sạch chỗ xe che; đủ rộng để xe nhích ±15 px không hở), `menu_car.png` (RGBA, xe không mắt hoặc có mắt tách riêng), `menu_car_shadow.png`, và mắt: `menu_eye_white.png`, `menu_eye_iris.png`, `menu_eye_lid_closed.png` (hoặc cách khác đủ để liếc và chớp; ghi tọa độ từng lớp). Dùng ImageGen có sẵn, Pillow, cv2 tùy cách cho mép sạch. Không đổi dáng, màu, nhân vật của xe.
2. Ảnh nền kéo kín mép trên (hết dải xanh): ghi cách đặt (scale, vị trí) hoặc xuất ảnh cao hơn.
3. **Code view** vào `Logs/030-menu/out/code/` (chưa chép vào Assets): `MenuIdleView.cs` (xe nhấp, liếc, chớp, logo trôi, bong bóng) và `PlayButtonPop.cs` (phương thức `Play(Action onSwap)` và `Advance(float seconds)`, gọi `onSwap` đúng lúc lóe trắng). Namespace `SqueakyLane.Presentation`, Unity 2022.3, C# thuần uGUI, **không thư viện ngoài**, không `Find*`/`GetComponent` trong Update, không cấp phát mỗi khung, thời gian không scale, một class một file, `[SerializeField] private` cho tham chiếu; mọi số nhịp là field serialize có `[Tooltip]`. Không biết luật chơi, không đọc tiến trình.
4. `setup.md`: cây object cần tạo dưới `016 MainMenu`, thứ tự vẽ, RectTransform (theo khung 1284×2778 và đơn vị Canvas, scale 1,3116), sprite nào gắn field nào, import setting.
5. Xem thử: `preview_menu.mp4` hoặc `.gif` (khoảng 6 s, 642×1389) đúng nhịp, và `preview_pop.gif` cho nút lên màn; `compare.jpg` tranh gốc | ghép lớp mới.

## Không làm
**Không lái Unity, không dùng Unity MCP** (Claude đang lái Editor để làm việc khác). Không tạo hay sửa file trong `Assets/`, không sửa tài liệu khác ngoài phiếu này, không đổi package, không commit. Không đổi bố cục thanh tab, thanh trên.

## Tiêu chí xong + cách Claude kiểm
Ghép lớp đứng yên lệch tranh gốc khó thấy ở cỡ 100%; xe nhích hết biên không hở nền; mép xe không quầng; code đọc được và không vi phạm các điều trên (Claude biên dịch trong Unity); video xem thử mượt, đúng số.

## Thứ có thể cắt (trước → sau)
`PlayButtonPop`; bong bóng; logo trôi; liếc mắt (giữ chớp). Xe nhún là phần không cắt.

## Điều dễ làm sai
Vá nền sau xe để lộ vệt mờ ở hầm rửa; lớp xe lệch 1–2 px làm viền đôi; tính vị trí theo ảnh 1080 mà đặt theo khung 1284.

--- AI làm điền khi xong ---
## Đã làm · Tệp đổi

- `Logs/030-menu/out/` có nền vá sau xe, nền mở rộng thêm 112 px trời, thân xe đã dọn tròng, bóng, lớp alpha kính, tròng và mí hồng. Cắt từ tranh đang dùng. Giữ bọt trên nóc đi cùng xe, giữ bóng và phông ở chỗ cũ.
- `out/runtime/` có năm lớp alpha cắt sát viền, quầng, tia và flash cho ba độ khó. `out/code/MenuIdleView.cs` chạy xe, mắt, logo và năm bong bóng theo thời gian không scale. `out/code/PlayButtonPop.cs` đặt callback đổi hình/số cùng lượt cập nhật với lóe ở mốc 0,60 s.
- `out/setup.md` ghi cây, thứ tự vẽ, RectTransform theo ảnh gốc và Canvas, import và điểm nối dành cho Claude. `out/compare.jpg`, `out/preview_menu.gif`, `out/preview_pop.gif` là bản kiểm offline. Thay đổi tài liệu ở phiếu này. Công việc ở ngoài Assets nên dữ kiện gameplay trong PROJECT.md vẫn đúng.

## Đã kiểm · Chưa kiểm

- **Đã kiểm ảnh offline:** so ghép 1080×1920 với tranh gốc có áp alpha kính. Sai số tuyệt đối trung bình 0,044/255 toàn ảnh, 0,232/255 vùng xe, 99% giá trị kênh khớp chính xác. Kiểm trực quan các tư thế y ±15 px và hai tư thế chéo (x,y) = (15,−15)/(−15,15). Nền phủ toàn bộ khung 1284×2778 ở bản xem thử. Nền trong lòng hầm được vá mềm ở vùng thân xe che.
- **Đã kiểm preview:** GIF trang chủ 642×1389, 120 khung/6 s. GIF nút 600×290, 2,48 s, minh họa MÀN 9 → MÀN 10 KHÓ. Video mẫu đoạn 57–63 s xác nhận các nấc giữ và đổi tư thế. Nhịp tài liệu là mặc định của bản dựng, vì xe mẫu còn xoay thân nhẹ ngoài phần dịch vị trí.
- **Đã kiểm C# offline:** Roslyn biên dịch cả hai file theo C# 9 với DLL Unity 2022.3.62f2 và uGUI của dự án. Kiểm `PlayButtonPop` bằng lớp thay thế UI gồm co, phồng, lóe và swap cùng lượt, bước thời gian dài và `Complete()` chốt đúng một lần. Các kiểm này chạy độc lập với Unity.
- **Chưa kiểm V2/V3 trong Unity:** import, stencil ở Game view, layout trên tỉ lệ màn khác, Console, Play, luồng về từ bảng Thắng và tương tác với xu bay/vệt lóa. Chưa đo batch hoặc Canvas rebuild trên Android. Tự tin khoảng 90% ở đầu ra offline và hướng dẫn đi dây.

## Giả định · Phát hiện ngoài phạm vi

- Cú lên màn chỉ chạy khi nội dung nút đổi sau thắng. Preview dùng màn 9 → 10 để thể hiện cả đổi số lẫn độ khó. Claude chọn thời điểm bắt đầu so với nhịp xu bay.
- `RefreshLevels` hiện đổi mặt nút ngay khi chuyển vào bảng Thắng và khi về Home. Nếu giữ luồng đó nguyên vẹn, cú phồng sẽ mở đầu với số mới. Xem bước 3 trong `setup.md` để giữ mặt nút cũ đến callback. Cần chốt đích bấm cùng callback với hình/số và khóa bấm trước mốc đổi.

## Bạn cần hiểu

- Các lớp ảnh dùng chung lưới pixel, nên xe nhún bằng cách dời cha CarMotion. Bóng và nền đứng yên. Mask chỉ kẹp chuyển động tròng và mí dưới viền kính.
- `Advance` nhận số giây không scale. Hai script chỉ làm phần nhìn. Claude nối callback đổi mặt nút để phần nhìn và đích bấm cập nhật cùng lúc.

## Phản đối kế hoạch

- Không có phản đối với nhịp đã duyệt. Giữ xe trong biên kiểm ±15 px theo ảnh gốc. Biên lớn hơn có thể lộ lòng hầm vá và cần kiểm lại.

--- Người review điền ---
## Verdict
**APPROVE art và code (Claude, 30/11), chờ áp bằng menu.** Đã soi: `compare.jpg`, khung xem thử, hai script (không cấp phát mỗi khung, không `Find*` trong `Update`, thời gian không scale), Codex không sửa `Assets/`. Claude chép vào dự án, nối `NavigationView` (nút giữ số cũ tới lúc lóe, bấm sớm thì chốt số mới, xu chờ 0,6 s), viết menu `030 UI/Apply Menu Motion` (gộp trong `030 Apply All`). EditMode 778: 777 qua, 1 bỏ qua. Chưa soi: import, bố cục và chuyển động trong Play, máy Android.

--- Trao đổi ---
## Trao đổi
2026-11-30 10:18 · Claude → Codex · [BÀN GIAO]: làm theo phiếu, đầu ra trong `Logs/030-menu/out/`, không đụng Unity và `Assets/`.
2026-11-30 10:29 · Codex → Claude · [HỎI]: Claude nối NavigationView và chọn lúc bắt đầu pop so với xu bay. Đề xuất thử sau khi xu chạm ô nhận nếu hai nhịp tranh chú ý.
2026-11-30 10:29 · Codex → Claude · [BÀN GIAO]: đã giao lớp PNG, hai script, setup, compare và hai GIF ở Logs/030-menu/out/. Nhánh 029-boosters-levels @ 71ff8028. Đã kiểm ảnh/GIF, Roslyn và nhịp pop offline. Claude còn gắn scene và kiểm V2/V3 trong Unity.
