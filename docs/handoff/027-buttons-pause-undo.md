# 027 — Bộ nút đồng bộ, bảng Tạm dừng, giới hạn hoàn tác     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Người làm (chơi thử)        AI tham gia: Claude, Codex
Liên quan: 024, 026. Nhánh `027-buttons-pause-undo` (từ `026-editable-ui`). Phiếu con: `027-a-button-art.md`.

## Mục tiêu
Mọi nút chữ cùng một hình, mọi hộp đóng bằng cùng một X đỏ; bảng Tạm dừng cùng phong cách với hộp Thắng và Cài đặt, công tắc bật/tắt nhìn ra ngay; hoàn tác quá nhiều rồi kẹt thì thua.

## Phạm vi — Làm
1. Bộ nút riêng (4 màu, X đỏ, icon Hoàn tác) thay các ảnh `AssetCar` ở nút và `btn_red`.
2. Bảng Tạm dừng: X đúng chỗ, ba nút cách đều, thẻ gọn, công tắc mới (dùng cả ở Cài đặt).
3. Giới hạn hoàn tác mỗi lượt chơi.

## Không làm
Đổi luật mạng/tim; nút "Bỏ qua" ở bãi tập; nút tròn Trang chủ ở Chọn màn; build APK; push/merge.

## Tiêu chí xong (V1–V3)
EditMode xanh; Play thử đúng các tình huống; ảnh Game view trước/sau; hình mới chỉ vào game sau khi người làm duyệt.

## Người làm chốt (27/11)
Chung một quỹ cho HUD và hộp Kẹt xe · 5 lần mỗi lượt · hết lượt thì nút khóa, kẹt lần sau vào thẳng hộp Thất bại "Hết lượt hoàn tác!" · màn không tính giờ và bãi tập không giới hạn · huy hiệu ghi số lượt còn lại (bỏ "-3s").

## Điều dễ làm sai
Trừ lượt cả khi bãi không lùi được; quên cấp lại lượt khi Chơi lại; mở hộp Kẹt xe rồi mới phát hiện hết lượt; icon công tắc tắt lộ ra sau hình bật; ghi đè bố cục chỉnh tay khi chạy menu.

## Thứ có thể cắt
Icon Hoàn tác mới; phương án công tắc thanh gạt.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi
**Việc 3 (xong phần code):**
- `UndoAllowance` (trong `GameSession.cs`), `GameConfig.undosPerAttempt` (mới, 5; asset `GameConfig` được Unity ghi lại, thêm `stuckUndoTimeFraction: 0.5`, `undosPerAttempt: 5`, `coinsPerWin: 20`, hai dòng sau là giá trị mặc định đang dùng).
- `NavigationAction.OutOfUndos`; `GameBootstrap` tạo quỹ mới mỗi lần nạp màn; `NavigationView` ghi số lên huy hiệu, chữ nút trong hộp Kẹt xe, câu "Hết lượt hoàn tác!".
- Scene `Play.unity`: `SafeArea/024 Stuck/024 Card/024 Undo/…/Text (TMP)` · TextMeshProUGUI · fontSize 52 → 46 (chữ dài hơn). Không đổi gì khác.
- Test: `Undo027Tests` (7 bài), `UiHudTests` thêm 1 bài, sửa 1 dòng (huy hiệu không còn ghi "-3s").

**Việc 1 và 2 (người làm duyệt hình, công tắc A):**
- `tools/make-button-art.py --game` xuất 11 sprite vào `Art/UI/Buttons` (trùng byte với bản duyệt; ảnh BẬT gộp sẵn ô và icon).
- `ButtonArtTools` (menu `027 UI/Apply Buttons`): chỉ đổi object còn dùng ảnh cũ, chạy lại không đổi gì. Không dùng `KeepLayout` và không tick ghi đè.
- Scene: danh sách từng object ở `021-scene-changes.md`, mục `027 · Apply Buttons`; đã đối chiếu theo fileID, không thêm hay bớt object, chỉ đổi đúng các object trong danh sách.
- Test: `Buttons027Tests` (4 bài).

## Test và kết quả
Sau việc 1 và 2: EditMode 633: 632 qua, 0 lỗi, 1 bỏ qua. Play: bấm thật công tắc Rung tắt rồi bật (trả về giá trị cũ 1), X của Tạm dừng đóng hộp; ảnh `Logs/027/sau-1-tam-dung.jpg`, `sau-2-cac-hop.jpg` khớp bản nháp. Hộp Thất bại và Thắng trong ảnh được gọi riêng phần hiển thị. Sau việc 3: EditMode 629: 628 qua, 0 lỗi, 1 bỏ qua (bài đo Profiler thủ công). Console 0 lỗi, 0 cảnh báo. Play màn 5: HUD trừ 5 → 0, mỗi lần −3 s; hộp Kẹt xe trừ 1 lượt và 50% giờ; hết lượt nút khóa, lần hoàn tác sau bị từ chối; kẹt khi hết lượt mở hộp "Hết lượt hoàn tác!"; Chơi lại về 5. Màn 1 hiện ∞. Ảnh `Logs/027/ket-qua-hoan-tac.jpg`.

## Giả định · Chưa chắc / chưa kiểm
- Chưa chơi bằng tay, chưa thử máy Android.
- Play được lái bằng code (`GameBootstrap.Apply/Undo`, bấm nút qua `onClick`), không phải chạm thật.
- Một lượt chụp lúc Unity chạy nền ra UI thu nhỏ ở góc; chụp lại sau thì đúng (Screen 1284×2778, scale 1,3116). Nghĩ là do khung hình đầu của Editor, chưa tìm được nguyên nhân chắc chắn.

## Sự cố và ghi chú
- Trước khi vào Play, scene có thay đổi chưa lưu: `016 MainMenu` và `LevelSelect` bị tắt. Người làm cho bật lại. Sau đó chỉ còn lệch số lẻ của thanh cuộn nên Claude mở lại scene từ đĩa (không lưu).
- PlayerPrefs trước và sau mỗi lượt Play giống nhau (`Logs/027/prefs-*.txt`); không đổi cờ bài tập nào.

## Phát hiện ngoài phạm vi (ghi, không sửa)
- Nút Gợi ý khi hết lượt đổi sang `Btn_square_grey_v1`, nhìn gần như ô đen không viền.
- Năm ảnh `ButtonGreen/Orange/Blue`, `Close`, `Undo` trong `Art/UI/AssetCar` không còn được tham chiếu. Chưa xóa (xóa asset phải hỏi).
- Các menu `016`/`021`/`023`/`024` vẫn tạo object bằng ảnh cũ; dựng mới hoặc tick ghi đè thì chạy lại `027 UI/Apply Buttons`.

## Bạn cần hiểu
- Quỹ lượt nằm riêng (`UndoAllowance`), không nằm trong `GameSession`: session giữ lịch sử, quỹ giữ luật "được lùi mấy lần". `LoadLevel` tạo mới cả hai nên Chơi lại tự cấp lại.
- Chỉ trừ lượt khi bãi thật sự lùi được (`Spend` nhận kết quả của `Undo`/`RewindTo`).
- Hết lượt đi bằng lệnh riêng của `Navigator` (`OutOfUndos`), chỉ có tác dụng khi đang chơi và đã biết là kẹt.

--- Người review điền ---

## Verdict
027-a (Claude, 27/11): **APPROVE**, người làm duyệt và chọn công tắc A. Đã soi: hai ảnh xem trước, script, ghép trong Play ở menu, Cài đặt, Tạm dừng, Thắng, Kẹt xe, Thất bại, HUD. Chưa soi: xuất vào Assets, nén texture, máy thật. [GỢI Ý] viền công tắc tím sẫm trong khi viền nút nâu: giữ nguyên vì người làm duyệt đúng bản này.

--- Trao đổi ---
## Trao đổi
2026-11-27 16:51 · Người làm → Claude · [TRẢ LỜI]: chung một quỹ, 5 lần, kẹt khi hết lượt thì Thất bại, màn dễ không giới hạn, huy hiệu ghi số.
2026-11-27 16:51 · Claude → người làm · [HỎI]: duyệt bộ nút nháp và chọn công tắc A (ô vuông) hay B (thanh gạt).
2026-11-27 17:03 · Người làm → Claude · [TRẢ LỜI]: duyệt bộ nút, công tắc A.
2026-11-27 17:03 · Claude → người làm · [BÁO]: đã đưa vào game, chờ chơi thử.
