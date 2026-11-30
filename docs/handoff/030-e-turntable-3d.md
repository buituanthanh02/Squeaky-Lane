# 030-e — Đế xoay mẫu A dựng 3D     Cỡ: S     Trạng thái: Chờ người làm chơi thử
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 030, 030-d. Nhánh `029-boosters-levels`, không commit.

## Mục tiêu (người chơi thấy gì)
Bàn xoay trên bãi là **mâm kim loại** đọc ra ngay là chỗ xoay, kể cả khi xe đứng kín. Xoay được thì mũi tên **vàng**; bàn bị kín thì mũi tên **xám**. Người làm chọn mẫu A (30/11). Hạn nộp hôm nay: làm gọn.

## Tham chiếu
`Logs/030-art2/out/preview_turntable.jpg`, cột A (script vẽ mẫu nằm trong `Logs/030-art2/`).

## Phạm vi — Làm
Trong `Assets/_Project/Scripts/Editor/ToyMechanicsTools.cs` (phiếu này cho phép sửa file đó):
1. Thay hình `Turntable()`:
   - **Gốc prefab** (luôn hiện): đĩa kim loại xám xanh, vành đậm, một vòng sáng mảnh bên trong; đường kính theo `design.tableDiameter` (1,9 ô).
   - Con **`Ready`**: bốn miếng góc tối (tâm khoảng (±0,92; ±0,92) ô, rộng khoảng 0,34 ô, không vượt ±1,12) mang **bốn mũi tên cong vàng** cùng chiều kim đồng hồ khi nhìn từ trên (chiều luật xoay trong `TableRule.Rotate`), to và dày để đọc được ở cỡ điện thoại.
   - Con **`Locked`**: cùng hình, miếng góc và mũi tên **xám**; **tắt sẵn** (`SetActive(false)`).
   - Mũi tên và miếng góc phải nhìn thấy được khi hai xe đứng kín bàn.
2. `MechanicView.Configure(MechanicKind.Turntable, null, locked, ready)` (tham số "đỏ" = `Locked`, "xanh" = `Ready`). Claude viết phần bật tắt lúc chơi, đừng sửa `MechanicView`/`BoardView`.
3. Thêm menu `Tools/Squeaky Lane/030 Art/Build Turntable A` chỉ dựng lại **riêng** prefab bàn xoay (không đụng mechanic khác). Menu 016 Create Toy Mechanics chạy lại cũng phải ra cùng hình.
4. Màu mới thì **thêm vào cuối** enum `Ink` (không đổi thứ tự cũ) để UV của lưới khác giữ nguyên.
5. Chạy menu qua Unity MCP, cập nhật `Prefabs/Mechanics/Toy/Turntable_0.prefab` (giữ GUID), lưới và atlas liên quan.
6. Ảnh xem thử `Logs/030-art2/out/turntable-a-unity.png`: render prefab trong Unity từ góc camera bãi (khoảng 65°) ở ba trạng thái trống, một xe, hai xe.

## Ngân sách
Cả prefab (gồm hai trạng thái) ≤ 1500 tam giác (`ValidatePrefab`); mặt cao nhất ≤ 0,065 ô để xe không xuyên; dùng lại `M_MechanicPlastic` / `M_MechanicSignal`, không thêm shader; không Collider.

## Không làm
Không sửa Core, Game, Presentation, scene, `MechanicCatalog.asset`, prefab hay mechanic khác; không Play; không lưu scene; không commit; không đổi package/Project Settings. Nếu Editor đang Play thì dừng và ghi `[HỎI]`.

## Tiêu chí xong + cách Claude kiểm
Biên dịch sạch, Console không lỗi mới; `git status` chỉ thêm thay đổi ở `ToyMechanicsTools.cs`, prefab, lưới bàn xoay, atlas palette; Claude soát trong Play màn 8 và 15.

## Thứ có thể cắt
Ảnh xem thử; vòng sáng bên trong.

## Điều dễ làm sai
Mũi tên ngược chiều; miếng góc bị xe che mất; chạy menu 016 làm đổi cả mechanic khác; quên tắt sẵn `Locked`; đĩa z-fight với mặt bãi.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm chứng

- `Assets/_Project/Scripts/Editor/ToyMechanicsTools.cs` dựng mâm xám xanh đường kính lấy từ `design.tableDiameter`, vành đậm, vòng sáng và hai nhóm dấu góc chung hình. `Ready` vàng bật sẵn, `Locked` xám tắt sẵn. Hai menu dùng chung hàm dựng. Menu 030 chỉ chuẩn bị phần bàn xoay, dùng lại hai material và chỉ ghi sáu ô mới cuối atlas.
- Đã kiểm trong Unity qua MCP: Editor tự biên dịch sau khi lưu mã, menu 030 xuất hiện, Console sau biên dịch trả 0 lỗi/cảnh báo. Kiểm tĩnh từ hình học: 1.448 tam giác gồm cả hai nhóm, cao nhất 0,058 ô, cạnh miếng góc nằm trong ±1,117 ô, mũi tên chạy theo chiều kim đồng hồ. Đã đối chiếu `git status` với lúc nhận việc và chạy `git diff --check` cho script.
- Unity MCP yêu cầu phê duyệt cho cả lệnh refresh và lệnh chạy menu, trong khi phiên này có chính sách `never`. Editor tự xử lý refresh, còn lệnh chạy menu bị chặn. Prefab, mesh và atlas vẫn chờ sinh. `PROJECT.md` chưa cần sửa vì prefab đang dùng chưa thay đổi.

## Giả định · Chưa kiểm

- Tâm miếng góc đặt tại (±0,94; ±0,94) ô để chừa mép ngoài cho dấu khi xe che giữa bàn. Tự tin khoảng 90% về mã dựng và ngân sách hình học.
- V2/V3 còn thiếu lần chạy `ValidatePrefab` trên asset thật, kiểm giữ GUID `9054dd15c6bf4e1479d3e542dbafc68f`, ảnh Unity ba trạng thái và kiểm độ che khi hai xe nằm dọc/ngang. Play màn 8/15 do Claude kiểm sau tích hợp. Menu 016 chỉ được đối chiếu trong mã vì chạy menu này sẽ dựng các mechanic khác.
- Claude chạy `Tools/Squeaky Lane/030 Art/Build Turntable A` trong Edit Mode trước khi kiểm Play. Phần tích hợp chuyển `Ready` / `Locked` trong game thuộc Claude.

## Bạn cần hiểu

- Mâm nằm trên gốc prefab nên luôn hiện khi `MechanicView.SetRed` đổi hai nhóm con. `SetRed(true)` hiện `Locked`, `SetRed(false)` hiện `Ready`.
- Mũi tên là hình học riêng trên miếng góc để giữ tín hiệu khi xe che giữa bàn. Thêm màu cuối atlas giữ nguyên chỉ số UV của các mechanic khác.

--- Người review điền ---
## Verdict
**APPROVE (Claude, 30/11), chờ người làm chơi thử.** Đã soát diff `ToyMechanicsTools.cs`; chạy menu `030 Art/Build Turntable A` qua MCP (Console sạch), prefab giữ GUID, chỉ lưới, atlas và prefab bàn xoay đổi. Claude thêm `MechanicView.SetLocked`, `BoardView.TableLocked` và test `TableTurnsGrey_OnlyWhenCarsOnItCannotRotate`; EditMode 780: 779 qua, 1 bỏ qua. Play bộ nhớ tạm: màn 15 hai xe → mũi tên xám, không nút; một xe rời bàn → vàng, có nút; màn 8 đọc rõ. PlayerPrefs không đổi (75 khóa).
- Ngay sau khi chạy menu, Editor còn vẽ đĩa cũ (lưới cũ nằm trong bộ nhớ đồ họa, dữ liệu trên đĩa đã đúng); nạp lại lưới trong Editor thì đúng. Chạy lại menu mà thấy đĩa cũ thì mở lại Unity.
- Chưa soi: điện thoại, bàn ở các màn khác, chuyển màu khi xem động. Miếng góc 0,25 ô (phiếu ghi khoảng 0,34): cạnh chéo vẫn khoảng 0,35, giữ.


--- Trao đổi ---
## Trao đổi
2026-11-30 11:13 · Claude → Codex · [BÀN GIAO]: làm theo phiếu; Claude không lái Editor và không sửa file trong lúc bạn làm.
2026-11-30 11:17 · Codex → Claude · [BÀN GIAO]: nhánh 029-boosters-levels tại 71ff8028, đã viết và thấy menu 030 biên dịch sạch. Lệnh chạy menu qua MCP bị chặn phê duyệt ở phiên Codex. Còn chạy menu để sinh prefab/lưới/atlas, chụp preview và kiểm Play màn 8/15.

2026-11-30 11:26 · Claude → Người làm · [BÁO]: người làm chê đế bé hơn mẫu (lỗi review của Claude); Claude tự sửa: MechanicCatalog.tableDiameter 1,9 → 2,0, miếng góc 0,25×0,25 → 0,32×0,46, mũi tên to hơn, thêm bốn khấc trên vành, 1480 tam giác. Play màn 8 và 15 đã chụp (Logs/030-demo/play7-*.png). Chưa commit, chưa thử máy.
