# 028 — Sửa tổng hợp sau khi chơi trên điện thoại     Cỡ: L (nhiều mốc)     Trạng thái: Đang làm
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 014, 021, 024, 026, 027. Nhánh `028-phone-feedback` (từ `027-buttons-pause-undo`). Phiếu con: `028-a-theme-concept.md` (tranh theme; ảnh ở `Logs/029-theme/`).

## Người làm chốt (27/11)
Triển khai hết 11 ghi chú; gộp một nhánh 028, không tách nhiều nhánh; không hỏi lại những điều đã rõ trong ghi chú; Codex vẽ tranh khung cảnh ngay.

## Mục tiêu theo ghi chú (người chơi)
1. Thua thì không hiện "Kỷ lục mới".
2. Bấm Chơi lại giữa màn thì được báo sẽ mất 1 tim.
3. Tạm dừng có nút Trang chủ; rời màn cũng báo mất 1 tim.
4. Màn loading có logo game và thanh/vòng đang tải khi chuyển cảnh.
5. Chụm hai ngón để phóng to; màn lớn phóng sát bãi, xe vơi dần thì cam lùi về khung hiện tại.
6. Trạm rửa chỉ rỉ ít bong bóng; có xe trong trạm mới bùng bong bóng. VFX bớt nhạt.
7. Hộp thua có nút về trang chủ.
8. Main menu vuốt ngang giữa các trang; Cài đặt thành trang toàn màn.
9. Nút dev: FPS, CPU, GPU, RAM; nhảy màn; xem model xe và vật (xoay, phóng to); đổi theme.
10. Theme khung cảnh mới cùng phong cách xe (giữ theme cũ, đổi được trong nút dev).
11. Xe và vật cản có bóng đổ nhìn thấy được.

## Mốc và thứ tự (mỗi mốc một commit)
A: 1, 2, 3, 7 · B: 6, 11 · C: 4, 8 · D: 9 · E: 5 · F: 10 (chờ người làm chọn tranh).
Cắt nếu trễ (từ trước ra sau): F phần 3D → xem model → 8 → phần cam tự chỉnh của 5.

## Quyết định mặc định của Claude (người làm đổi được)
- 1: chỉ lượt thắng ghi kỷ lục combo và đóng dấu. Kỷ lục đã lưu giữ nguyên.
- 2, 3: hỏi lại khi rời từ Tạm dừng hoặc hộp Kẹt xe (Chơi lại, Chọn màn, Trang chủ), kể cả chưa đi nước nào; bãi tập không hỏi. Tim vẫn chỉ là hình, chưa có luật mạng.
- 3, 7: nút Trang chủ xanh dương ở Tạm dừng, Thắng, Kẹt xe, Thất bại. Cài đặt của main menu đang ở sẵn trang chủ nên không thêm.

## Điều dễ làm sai
Hộp xác nhận mở mà bãi hoặc đồng hồ vẫn chạy; hủy hoạt hình khi mới chỉ hỏi; menu dựng UI đè bố cục chỉnh tay; kỷ lục cũ làm dấu hiện ở lượt thua.

--- AI làm điền khi xong ---
## Đã làm · Tệp đổi · Test và kết quả
**Mốc A (xong, đã chạy):**
- `Navigator`: trạng thái `ConfirmLeave`, hành động `Home`, `ConfirmLeave`, lệnh `ShowHome`, cờ `LeaveCostsLife`, `Frozen`.
- `NavigationView`: nút Trang chủ trên hộp thoại, hộp Rời màn. `GameBootstrap`: đặt cờ, chỉ hủy hoạt hình khi bãi bị nạp lại hoặc gỡ.
- `ComboFeedback.FinishAttempt(…, won)`.
- Menu mới `028 UI/Build Home Buttons` (`LeaveDialogTools.cs`). Test mới `Leave028Tests`, sửa `Combo018Tests`.
- Scene `Play.unity` (qua menu, danh sách ở `021-scene-changes.md` mục 028): thêm `Paused/…/013 Buttons/HomeButton`, `Won/…/013 Buttons/HomeButton`, `024 Stuck/024 Card/028 Home`, `024 Failed/024 Card/028 Home`, `SafeArea/028 Confirm`; cao thẻ Paused 930→1084, Won 880→1021,6, Stuck 1100→1254, Failed 960→1114; chữ cảnh báo hộp Kẹt xe "Chơi lại sẽ mất 1 tim" → "Bỏ dở sẽ mất 1 tim"; gán `dialogHomeButtons`, `confirm*`. Ngoài danh sách chỉ có `LevelSelect/…/Scrollbar Horizontal` m_Size 1 → 0,99999994 (Unity tự tính).

**Mục 6, phần bong bóng:** `WashStationView.Configure(FeelConfig)`; lúc trống 0,8 bong bóng/s cỡ ×0,45, xe dính bùn vào thì bật 10 hạt, 26/s cỡ ×1,05, kéo thêm 0,5 s; Hoàn tác/Chơi lại tắt ngay. Xe sạch đi ngang không rửa nên không mưa. Prefab không đổi.

**Kiểm (27/11 20:32–20:40):** biên dịch sạch; Console không lỗi của dự án (một cảnh báo WebSocket của MCP). EditMode **642: 641 qua, 0 lỗi, 1 bỏ qua**. Play 1284×2778, bấm nút qua `onClick`: Tạm dừng → Trang chủ hỏi, Chơi tiếp về Tạm dừng, Chơi lại hỏi rồi nạp lại; Kẹt xe → Trang chủ hỏi, X về Kẹt xe, Chơi lại → Thất bại → Trang chủ mở main menu; màn 2 trạm đang rửa bùng bong bóng, trạm kia yên. PlayerPrefs trước và sau giống nhau. Ảnh `Logs/028/`.

**Chưa kiểm:** chạm tay thật, máy Android, tỉ lệ màn khác. Dấu "Kỷ lục mới" đè một góc nút Trang chủ ở bảng Thắng (`Logs/028/8-thang-ky-luc.png`): bố cục chỉnh tay nên chưa dời. Bong bóng mưa còn tụm một cụm, sẽ tỏa rộng khi làm phần VFX còn lại.

**Mốc B, bóng đổ (mục 11):** shader `SqueakyLane/Planar Shadow` vẽ lại lưới của xe và vật cản, ép phẳng xuống mặt bãi theo một hướng nắng (xuống-phải, cùng chiều bóng phố); stencil giữ không đậm chồng; phần sát đất không đổ bóng để màu cổng giữ nguyên. Material `Art/Shaders/M_PlanarShadow` (màu 0,06/0,07/0,2 alpha 0,42; đổ 0,7 × −0,6 ô trên mỗi ô cao). `UiTheme.planarShadowMaterial` mới, menu `028 Art/Setup Shadows`. Bóng mờ dưới gầm cũ giữ. Lúc lưu, Unity ghi lại `UiTheme.asset`: bỏ sáu field `summary*` không còn trong code, thêm các field xu và bảng thưởng đúng giá trị mặc định đang dùng.
Kiểm: EditMode 643: 642 qua, 0 lỗi, 1 bỏ qua (lần đầu 3 bài khung camera đỏ vì bóng của thảm phẳng, đã bỏ bóng cho vật phẳng). Play màn 5 và 19, ảnh `Logs/028/12`, `13`. Chưa đo fps: mỗi lưới thêm một lượt vẽ, màn 19 cần đo trên máy.

**Mốc C1, màn đang tải (mục 4):** `Canvas/028 Loading` (menu `028 UI/Build Loading`): tranh menu, logo, quầng xoay, thanh xanh, "Đang tải..."; `LoadingView`, `NavigationView.loading`. Hiện 1,4 s lúc mở game, 0,85 s khi vào màn hoặc rời màn, mờ đi 0,22 s (`FeelConfig`); Chơi lại cùng màn vẫn chớp đen. Việc nạp màn xảy ra ở 45% thanh. Thanh là trình diễn (màn nạp gần như tức thì). Logo "Made with Unity" lúc khởi động giữ nguyên.
Kiểm: EditMode 644: 643 qua, 0 lỗi, 1 bỏ qua; Play vào màn 5, ảnh `Logs/028/15-loading.png`. Chưa xem lúc mở app trên máy.

**Mốc C2, menu ba trang (mục 8):** `MenuPager` + `PagerDrag`: Chọn màn | Trang chủ | Cài đặt trượt ngang bằng tab hoặc vuốt; thanh tab đứng yên, ô đang chọn đổi theo; danh sách màn vẫn cuộn dọc. Cài đặt thành trang kín màn (thay hộp nhỏ chốt ở 021-01). Menu `028 UI/Build Menu Pages` (chi tiết scene ở `021-scene-changes.md`). Đổi test `Reward023Tests.MenuSettings_IsASmallPopup…` thành `…IsAFullPageBesideTheHomePage` vì yêu cầu đổi. Chạy lại `021 UI/Apply Layout` hoặc `023 UI/Settings Popup` kèm tick ghi đè sẽ phá trang Cài đặt.
Kiểm: EditMode 646: 645 qua, 0 lỗi, 1 bỏ qua. Play: ảnh `Logs/028/20-menu-sheet.jpg`, `21-trang-chu.png`; vuốt được lái bằng code (`BeginDrag/Drag/EndDrag`). **Chưa vuốt tay** (cả trường hợp bắt đầu vuốt trên nút hoặc danh sách màn).

**Mốc D, nút dev (mục 9):** `Scripts/Presentation/Dev/` (`DevPanel`, `DevStats`, `DevModelViewer`, `GameBootstrap.Dev`), vẽ bằng IMGUI, không đụng scene. Bật tắt bằng `GameConfig.devTools` (mới, mặc định bật). Bốn tab: Hiệu năng · Màn chơi (nhảy màn, thắng ngay, hết giờ, kẹt, tự giải bằng solver, giờ đứng yên, hoàn tác/gợi ý vô hạn, mở mọi màn) · Xem model (29 model, xoay, phóng to, bùn, rung) · Hiển thị (bóng, hạt, ẩn giao diện, 30/60/120 FPS, tốc độ xe). Lượt đã dùng lệnh dev không ghi sao, xu, kỷ lục. Không đọc được % GPU; GPU ms tùy máy; draw call, batch, tam giác chỉ có ở bản Development; chưa bật Frame Timing Stats (Project Settings, cần người làm đồng ý).
Kiểm: EditMode 647: 646 qua, 0 lỗi, 1 bỏ qua. Play: ảnh `Logs/028/26-dev-sheet.jpg`; tự giải thắng màn 2 trong 3 nước, PlayerPrefs không đổi. **Chưa thử trên máy:** chạm kéo trong bảng, chụm hai ngón ở màn xem model, số đo trên Android.

**Mốc E, phóng to (mục 5):** `CameraZoom` quanh khung `FitCamera`. Bãi từ 40 ô (hiện chỉ màn 19) tự phóng sát viền lúc đông xe (chừa 0,55 ô cho cổng, tối đa ×1,45; màn 19 khoảng ×1,16), lùi mượt theo số xe, còn ≤ 35% xe thì về khung thường. Chụm hai ngón phóng tới ×2,2 ở mọi màn, kéo hai ngón để dời trong phạm vi bãi; thu hết cỡ thì trả về tự động; bãi tập không phóng. Hai ngón thì không phát lệnh xe (riêng trụ xoay vẫn nhận ngay lúc ngón đầu chạm). Số ở `CameraConfig` nhóm 028. Editor thử bằng con lăn chuột.
Kiểm: EditMode 649: 648 qua, 0 lỗi, 1 bỏ qua; Play màn 19, ảnh `Logs/028/27-zoom-man19.png` (chụp lúc chừa 0,45 ô; sau đó tăng lên 0,55 vì thẻ cổng hai bên bị cắt nửa). **Chưa thử hai ngón trên máy.**

**Mốc F, VFX (mục 6, phần còn lại):** Codex vẽ giọt nước, bong bóng, sao (phiếu 028-b); Claude sửa màu tối do Linear, nối cú tóe nước ở cổng, rải hạt, thứ tự vẽ, dời chữ khen, trần hạt 120. Kiểm: EditMode 649: 648 qua, 0 lỗi, 1 bỏ qua; Play màn 2, ảnh `Logs/028/40-ra-cong-truoc-sau.png`. **Chưa đo fps trên máy.**

**Mốc G, theme phố biển (mục 10):** `CityBeach.cs` dựng theo tranh concept A; `CityBuilder.Build(…, SceneStyle)`; `UiTheme.sceneStyle` (mặc định Town) và `beachSand`; bảng DEV → Hiển thị có nút "Khu phố" / "Phố biển". `city_palette.png` dựng lại (thêm 14 màu), chỉ gọi phần bảng màu của `016 Toy/City Setup` để không ghi đè material đã chỉnh. Test mới: theme biển dựng được ở màn 1, 5, 19 và không nặng hơn khu phố quá 15%. Kiểm: EditMode 650: 649 qua, 0 lỗi, 1 bỏ qua; PlayerPrefs không đổi; ảnh so sánh `Logs/028/46-theme-so-sanh.jpg`, nút dev `47-dev-theme.png`. **Khác tranh:** màu phẳng, không có biển bên phải (khung dọc của game không thấy tới đó), đá và lá dừa ít mịn hơn. Chưa xem trên máy.

Sửa thêm: menu VFX ghi `FeelConfig` không qua Undo; trước đó Test Runner hoàn tác nhóm Undo đang mở nên trả bốn nhóm hạt về số cũ trên Editor (bản đã commit vẫn đúng).

## Bạn cần hiểu
- Bóng không dùng đèn: shader đẩy từng đỉnh xuống mặt bãi theo độ cao của nó, nên không phải đổi Quality Settings.
- Navigator chỉ trả lệnh; "hỏi trước khi rời" là một trạng thái của nó nên test được không cần scene.

--- Người review điền ---
## Verdict

--- Trao đổi ---
## Trao đổi
2026-11-27 20:29 · Người làm → Claude · [TRẢ LỜI]: làm hết 11 mục, một nhánh 028.
