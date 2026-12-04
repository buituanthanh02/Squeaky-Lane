# 040 — Sửa nhỏ: chạm tự đi, xe dáng gốc, pháo hoa tuyết     Cỡ: M     Trạng thái: Đang làm
Đang cầm: Claude        AI tham gia: Claude, Antigravity (040-a)
Liên quan: 039, 036 (nhánh `040-sua-luat`, mở từ `038-chuyen-canh` vì phần tim chưa vào `main`)

## Chốt với người làm (03/12)
1. Chạm tự đi, bộ giải tự biết như dò kẹt, dễ hơn một chút cũng được; vuốt vẫn đúng hướng.
2. Xe về dáng gốc (hết bị kéo dài ~27%), **luật vẫn 2 ô**; khi đâm thì chồm tới chạm đầu thật rồi về giữa.
3. Pháo hoa: Antigravity vẽ, xem đoạn đóng băng của video "Twisted Rope"; chỉ chớp quanh đồng hồ (phiếu 040-a).

## Đã làm
- `TapAssist` (Game) + `GameConfig.tapAssist`; `GameBootstrap.ApplyFromInput` (chỉ lệnh chạm, không đổi lúc đang dạy). Test `TapAssist040Tests` (5 ca).
- Bộ giải chạy một mạch lúc chạm, giới hạn `searchMaxStates`; **chưa đo thời gian** trên 25 màn.
- `BoosterBeam` + `FeelConfig` nhóm 040: quả cầu, chớp, hạt bung; chưa gán ảnh nên game vẫn chạy tia cũ.

- **Hết khựng:** chạm không đợi nhả, giữ yên `tapHoldSeconds` 0,15 s là chạy (người làm chơi thử 03/12, đổi từ 0,1; phần còn lại duyệt); bộ giải lúc chạm giới hạn `tapAssistMilliseconds` 12 ms. Log lúc dò: tay giữ chuột 217–250 ms, xử lý 0–2 ms.
- **Viền chạm:** `touchOutlineWidth` 5,6 → 2,8.
- **Xe dáng gốc:** co `Visual` của 6 prefab xe nhỏ (xanh dương .788×.991, vàng .806×.911, xanh lá .754×1.012, tím .668×1.080, cam .738×1.040, hồng .589×1.199; đáy giữ y=-0,330, bánh tròn lại). Xe tải và collider không đổi. `CarCatalog` chỉnh lại vùng kính; bóng và hiệu ứng đường theo chiều dài hình (`UiTheme.carShadowOverhang` .45). Cú chồm tới chạm đầu thật (`CarView.NoseGap`), không giữ chỗ nên không làm xe khác chờ.
- **Lỗi mất nút xoay** sau Hoàn tác trong hộp Kẹt xe: `TableButtons` nghe `GameSession.Changed`. Test `TableButtonsComeBackAfterRewind`.

## Kiểm
- Sau các sửa trên: EditMode 802: 801 qua, 1 bỏ qua; Console không lỗi, không cảnh báo.
- Play màn 9: đi 2 nước cho mất nút xoay, `RewindTo(0)` → nút hiện lại, bấm được (gọi thẳng, không qua hộp Kẹt xe).
- Play màn 7 và 5: chụp đủ 6 màu. Vàng đâm tím: chồm 0,534 ô, mép đầu xe trùng mép hông xe tím. Xu 900, tim 5 trước và sau.
- EditMode 801: 800 qua, 1 bỏ qua. Console không lỗi, không cảnh báo.
- Đo `TapAssist` trên 25 màn (dọc đường giải, mọi xe, hai nửa): 912 lần, 1 lần quá 16 ms (40 ms, `level_110` lúc đầu), đo trên PC. Chưa đo trên điện thoại.
- Play màn 9: chạm nửa "sai" của một xe thì xe đi hướng kia và ra cổng (gọi qua `InputController`, không phải ngón tay thật). Xu 820, tim 5 giữ nguyên.
- Pháo hoa: Antigravity chưa tạo được ảnh (503), game vẫn chạy tia cũ.

- **Pháo hoa (đã gắn):** ảnh Antigravity vẽ (040-a), Claude bỏ nền đen và cắt 9 hạt bằng script vào `Art/UI/Fireworks040`, gán vào `FeelConfig` nhóm 040. Chụp màn 11 ở ba thời điểm (gọi thẳng hiệu ứng, không tốn lượt booster); xu 950, tim 5 giữ nguyên. EditMode 801 qua, 1 bỏ qua.

- Người làm xem rồi yêu cầu (03/12): pháo hoa hào nhoáng hơn, tan chậm hơn — `FeelConfig` `fireworkFlashSize` 520→700, `fireworkBitCount` 22→40, `fireworkBitSize` (34,92)→(36,110), `fireworkSpread` 290→420, `fireworkFall` 90→140, `fireworkSeconds` 0,9→1,7, `beamFlashSeconds` 0,35→0,7. `tapHoldSeconds` 0,15→0,2.

- Người làm yêu cầu (03/12): viền băng quanh màn chỉ nở sau khi pháo hoa nổ; Đóng băng dùng chồng được, không cộng dồn giây (mỗi lần vẫn tốn một lượt). `LevelTimer.Freeze`, `BoosterHud.TickFrost`, `BoosterBeam.FireworkInFlight`; bắn chồng thì dọn hạt lượt trước. EditMode 801 qua, 1 bỏ qua. Play màn 11 (gọi thẳng `UseFreeze`, không qua bảng xem trước): đang bay chưa có viền, nổ xong mới có; lần hai lúc còn 6,8 s thì về 10 s; ô booster vẫn bấm được. Lượt Đóng băng trả lại 7, xu 950, tim 4.

- **Gậy phép Giải hộ (người làm yêu cầu 03/12):** `WandShow` + `FeelConfig` nhóm 040 Gậy; gậy cắt từ icon (Antigravity lỗi 503), cú bụp Antigravity vẽ (040-b). `OutlineMove` thay `FocusMove` (viền chạm). EditMode 801 qua, 1 bỏ qua; Play màn 11 chạy `BeginSolve` thẳng (không qua bảng xem trước): gậy → bụp → viền → 3 nước; lượt Giải hộ trả lại 15, xu 950.

- **Gậy lượn vòng (người làm chọn 03/12):** bay lên → một vòng tròn → gõ xuống → bụp; dải cầu vồng (`RainbowTrail`, ảnh `rainbow.png` từ bộ Texture2D của người làm vì Antigravity 503, 040-c) mờ dần đến hết. Thay kiểu vẫy hai nhịp. EditMode 801 qua, 1 bỏ qua; Play màn 11: Giải hộ đủ 3 nước, chụp từng thời điểm; chưa xem liền mạch trên máy.

- **Cảnh báo sau Hoàn tác (người làm yêu cầu và chốt 03/12):** lùi xong thì xét các nước vừa lùi; nước đầu tiên làm bãi hết đường thắng bị coi là thủ phạm: xe vừa đi và xe hết đường ra nháy viền đỏ, hiện "Đừng cho xe X đi hướng đó: xe Y sẽ kẹt", và nước đó bị chặn (không tốn lượt) khi bãi giống hệt lúc đó. Bãi sau khi lùi vẫn kẹt thì báo "Vẫn kẹt, hoàn tác thêm". Áp cho cả nút HUD và hộp Kẹt xe; không áp lúc đang dạy. `ExitScan` (Core), `UndoWarning`/`BlockedMoves` (Game), `GameBootstrap.UndoWarning.cs`, `CarView.Warn`, `FeelConfig` nhóm "040 — Cảnh báo" (chưa ghi vào `.asset`, đang dùng mặc định). Test `UndoWarning040Tests`: 66 nước thủ phạm dọc đường giải, 63 chỉ ra được xe kẹt. Play màn 20: hộp Kẹt xe → Hoàn tác → nháy đỏ + chữ; đi lại nước đó bị chặn; xu 990, tim 5 (một lần đồng hồ chạy hết trong lúc thử, đã đặt lại tim 5). Chưa Play nhánh nút HUD và nhánh "Vẫn kẹt"; chưa thử trên điện thoại.

- Người làm xem rồi đổi (03/12): chỉ xe sẽ kẹt viền đỏ (thay "cả hai"), viền mỏng hơn (`undoWarnWidth` 7→4), nháy rồi tắt sau 3 s (`undoWarnSeconds` 2,4→3), chữ còn "Xe … bị kẹt" và to 1,4 lần (`undoWarnTextScale`), `undoWarnTextSeconds` 3,5→3.

- **Bóng xe (người làm yêu cầu 03/12):** bóng đổ theo dáng thân nhìn lố và răng cưa nên tắt cho xe (`UiTheme.carCastShadow` = false; cảnh và xe cẩu giữ nguyên). Thay bằng bóng tròn mềm cố định dưới xe: ảnh `ContactShadow.png` có sẵn, material riêng `CarShadow.mat` (đậm 0,6), `carShadowScale` 1,25, `carShadowOffset` (-0,03, -0,1). Sửa test `Shadows_FollowEveryCarModel…` theo hành vi mới. EditMode 803 qua, 1 bỏ qua; chụp màn 20.

- **Bảng Thắng và bóng xe (người làm yêu cầu 04/12):** bỏ ô xu nổi trên bảng Thắng (bấm Nhận về menu mới thấy xu bay). Bóng xe: sửa lỗi đo chiều dài trước khi nạp hình (bóng luôn dài 1,82 ô); giờ theo hình xe, `carShadowScale` 1,1, lệch (-0,02, -0,14), `CarShadow.mat` đậm 0,6 với `_Strength` 2,6 (thuộc tính mới của shader Contact Shadow, bóng cảnh giữ 1); bỏ `carShadowOverhang`. Chụp màn 20; xu, tim không đổi qua lượt thử (devTouched). Chưa sửa: vệt bánh/đèn xe (`CarRoadFx`) có thể cũng đang lấy chiều dài đo sớm, chưa kiểm.

- **Xe cẩu model mới (người làm yêu cầu 04/12):** ráp ba FBX Tripo (người làm tạo) vào `BlockCraneRig` qua `UiTheme`; material Toy Lit riêng, sáng hơn xe thường. Diễn thử bằng `CraneShow` trong Play màn 20 (không dùng lượt booster, không ghi tiến độ), chụp ảnh. Còn: mắt; giảm số mặt (≈34 nghìn mỗi model); chơi thử trên máy; ghi nguồn Tripo AI trong game/hồ sơ nộp.

- **Đổ màu (người làm yêu cầu 04/12):** phiếu 040-e (xe cẩu) và 040-f (nền), Antigravity làm, Claude gắn bảng màu mới và chụp màn 20 trước/sau; EditMode 803 qua, 1 bỏ qua. Verdict Claude: ổn để người làm duyệt hình; xe cẩu vẫn thiếu viền và tương phản kính. Chưa đo fps, chưa thử trên máy, chưa xem màn theme khác.

- **Tô lại xe cẩu (người làm yêu cầu 04/12, "cố dựng mesh hoặc cách nào cho giống style"):** Claude viết `tools/make-crane-paint.py` đổi màu ảnh của model theo bảng màu xe tải, thêm viền `CarOutline`, material theo xe tải; thay kết quả 040-e. Diễn thử màn 20, EditMode 803 qua, 1 bỏ qua. Chưa thử trên máy.

- **Càng gầu (người làm yêu cầu 04/12: "như đang di chuyển ở không khí"):** gốc bốn càng chốt vào đế gầu, nghiêng và co giãn nhẹ (0,85–1,2) để đệm tới chỗ kẹp (`CraneRig.PlaceArm`). Diễn thử màn 20, chụp góc nghiêng và góc game; EditMode 803 qua, 1 bỏ qua. Chưa thử cẩu xe tải và xe trên máy.

- **Mắt và cần cẩu (người làm yêu cầu 04/12; chọn "cái trục" = cần cẩu dài):** mắt xe vàng dựng lại lưới theo kính xe cẩu; cần cẩu đổi thành ống tròn nhiều màu có viền. Diễn thử màn 20; EditMode 803 qua, 1 bỏ qua. Chưa thử trên máy.

- **Cảnh vào màn khó (người làm yêu cầu 04/12):** Antigravity hết hạn mức ảnh (040-g) nên theo lời người làm dùng hình trong bộ Texture2D. Scene `Play.unity`: dưới `029 Difficulty/Splash/Card` thêm `Quầng sáng`, `Tia`, `Vương miện`; đổi `Ruy băng`→`Khiên`, `Huy hiệu`→`Đầu lâu`; chữ 96→144, giãn dòng -75; `splashSeconds` 1,5→1,8. Play xem cả hai loại; EditMode 803 qua, 1 bỏ qua. Chưa xem liền mạch lúc bật ra, chưa thử trên máy.

- **Bảng vào màn (người làm yêu cầu 04/12, theo Sand Blocks; chỉ sao, kỷ lục, Đóng băng):** `LevelIntroDialog.cs`, `GameBootstrap.LevelIntro.cs`; `NavigationView` thêm `levelIntro`, sự kiện `PlayPressed`. Scene `Play.unity`: dưới `SafeArea` thêm `040 Level Intro` (trước `029 Booster Dialogs`), nối `NavigationView.levelIntro`: trống → bảng này. Ảnh dấu chọn `check_picked.png` lấy từ bộ Texture2D. Play: mở bảng, chọn, vào màn 19 (bài dạy) và màn 21 (đóng băng chạy, lượt 3→2, đã trả lại); EditMode 803 qua, 1 bỏ qua. Chưa thử: hộp mua khi hết lượt, ô khóa, nút Back, máy thật.

- **Bảng Tạm dừng (người làm yêu cầu 04/12):** bỏ nút Chọn màn vì ngoài trang chủ đã có. Scene `Play.unity`: `Paused/013 Card/013 Body/013 Buttons/SelectButton` active 1 → 0; `013 Buttons` cao 592 → 438; `013 Card` cao 1084 → 930. Bảng Thua giữ nguyên. Chụp trong Play; EditMode 803 qua, 1 bỏ qua.

- **Đóng băng chọn trước bay vào nút (người làm yêu cầu 04/12):** `FreezeLoadShow.cs` (vẽ ảnh booster bằng lưới để kéo méo); field mới `FeelConfig` `loadSize 280, loadPopSeconds .25, loadFlightSeconds 1, loadSuckSeconds .42, loadRadius 220, loadLoops 2, loadPunchScale .25, loadPunchSeconds .25` (mới thêm). Không đổi scene. Chụp 11 khung ở màn 21, lượt 1→0 (đã trả lại); EditMode 803 qua, 1 bỏ qua. Chưa thử: tạm dừng giữa chừng, bấm tay nút Đóng băng lúc đang bay, màn có bài dạy, máy thật.

- **Đứng 1 s, vầng sao, tiếng (người làm yêu cầu 04/12):** `FeelConfig` thêm `loadHoldSeconds 1, loadDimFadeSeconds .3, loadDimAlpha .86, loadStarCount 10, loadStarRadius 230`, ảnh vầng (`Difficulty/glow`, `rays`, `Booster/halo_star.png` chép từ `Texture2D/Star01.png`); `loadFlightSeconds 1 → 1.35`, `loadSuckSeconds .42 → .55`. Bước thời gian mỗi khung chặn 0,05 s. Tiếng mượn bộ sẵn có: ComboUp, RecordWhoosh ×2, Tele, RecordSlam; `FeedbackRouter.Play(cue, pitch)` mới. Chụp trong Play; EditMode 803 qua, 1 bỏ qua. Chưa nghe thử, chưa thử máy thật.

- **Một vòng, đường bay ngẫu nhiên (người làm yêu cầu 04/12):** `loadLoops 2 → 1`; mỗi lượt bốc lại chiều lượn, độ nghiêng ±0,8 rad, bán kính 0,8–1,15, chỗ hết hơi, nhịp rung; ảnh xoay đúng 360° (không bám hướng bay). Dò 6 đường bay ngoài Play; EditMode 803 qua, 1 bỏ qua. Chưa xem trong Play.

- **Người làm duyệt tạm (04/12):** hiệu ứng Đóng băng chọn trước "tạm vậy"; còn muốn **xoay ít hơn** (hiện ảnh xoay 360°), chưa làm.

## Còn lại
Người làm chơi thử (chạm, xe dáng mới, cú đâm), cả trên điện thoại; người làm xem pháo hoa chạy thật.

## Trao đổi
