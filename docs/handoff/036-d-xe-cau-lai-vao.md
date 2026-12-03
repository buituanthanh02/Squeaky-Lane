# 036-d — Xe cẩu lái vào, vươn tay gắp, cùng xe bị cẩu chạy ra     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude (code); model/animation đẹp để agy dựng sau
Liên quan: 029 (booster Xe cẩu), 036 (nhánh `036-xe-dep`).

## Mục tiêu (nhìn từ người chơi)
Hiện tại xe cẩu "bay từ trời xuống" gắp xe. Người làm muốn: **xe cẩu được lái từ trên xuống** theo đường quanh bãi, **dừng ở đoạn đường gần xe cần gắp nhất**, **tay vươn ra** gắp xe, rồi **cả hai chạy ra khỏi khung hình** cùng nhau. Model hiện tại (khối) làm được việc này; về sau thay bằng model đẹp, nhân hóa (có mắt) mà không phải sửa phần diễn.

## Phạm vi
**Làm:** (1) tách "rig" (model) khỏi "diễn" (đường đi, nhịp): `CraneRig` là giao diện nhỏ, `BlockCraneRig` là bản khối hiện tại (thêm mắt, bóng đơn giản); (2) `CraneShow` diễn theo đường `RoadRoute` của màn: lái vào ngược chiều xe (từ lối ra phía trên) tới điểm đường gần xe nhất, vươn tay, hạ cáp, kẹp, nhấc, thu tay đưa xe lên đầu xe cẩu, **quay đầu tại chỗ**, rồi lái xuôi chiều ra lối ra phía trên tới khi khuất màn; (3) số nhịp vào `FeelConfig` nhóm 029. Màn không có đường (không có `Road`): dùng đường thẳng dự phòng từ cạnh trên.
**Không làm:** model/animation đẹp (giao agy sau), đổi luật cẩu, đổi `CraneCheck/CraneScan`, sửa scene/prefab.

## Tệp dự kiến
Mới: `Presentation/CraneRig.cs` (giao diện + bản khối). Sửa: `Presentation/CraneShow.cs`, `Game/FeelConfig.cs`, `Presentation/GameBootstrap.Boosters.cs` (một dòng truyền camera), `Assets/_Project/Config/FeelConfig.asset` (số). Không cần Editor để sửa code; cần Play để kiểm.

## Hợp đồng để thay model về sau (`ICraneRig`)
Model mới chỉ cần cài đặt: `Show(parent)`, `Hide()`, `PlaceTruck(vị trí, hướng, nghiêng)`, `Reach(vị trí đầu gắp, hướng đầu)` (cần và cáp tự nối từ trục cần tới đầu gắp), `SetGrip(độ hở)`, `BoomPivot` (điểm trục cần theo thế giới). Phần đường đi, thời gian, nhấc xe, quay đầu nằm ở `CraneShow` nên không đụng khi đổi model.

## Tiêu chí xong + bậc kiểm
V2: biên dịch sạch, Console không lỗi/cảnh báo mới, EditMode test qua; Play màn có đường, cẩu một xe ở giữa và một xe gần mép, xe cẩu dừng đúng đoạn đường gần xe, ra khỏi khung hình, bãi cập nhật đúng. V3: ảnh các pha (Claude chụp); **chưa thử trên điện thoại**.

## Điều dễ làm sai / cắt nếu trễ
Chạm xe cẩu vào bãi, quay đầu lệch tâm, xe bị cẩu xuyên thân xe cẩu, xe cẩu dừng giữa góc cua, đứng tạm dừng game giữa chừng (phải dừng theo `running`). Cắt: mắt, nghiêng chúi lúc phanh, đung đưa.

--- AI làm điền khi xong ---
## Đã làm · Tệp đổi · Kiểm gì và kết quả · Chưa kiểm
**Đã làm:** xe cẩu lái từ lối ra phía trên xuống theo `RoadRoute`, dừng ở điểm đường gần xe nhất (chọn nhánh trái/phải gần hơn), chúi mũi phanh, vươn cần tới trên xe, hạ cáp, kẹp, nhấc, thu cần đưa xe lên đầu xe cẩu (lệch về phía bãi, xoay dọc thân), quay đầu tại chỗ nửa vòng, rồi chở xe ra xuôi chiều tới khi khuất màn (kiểm bằng camera). Xe cẩu thu nhỏ 0,8 cho lọt đường; cabin có kính nghiêng và hai mắt trên nóc.
**Tệp:** mới `Presentation/CraneRig.cs` (ICraneRig + BlockCraneRig), `Presentation/CranePath.cs`; sửa `Presentation/CraneShow.cs`, `Game/FeelConfig.cs` (đổi tên `craneEnterSeconds`→`craneDriveInSeconds` 0,32→1,3 và `craneCarrySeconds`→`craneDriveOutSeconds` 0,55→1,2, có `FormerlySerializedAs`; thêm `craneDriveCellsPerSecond` 12, `craneReachSeconds` 0,45, `craneRetractSeconds` 0,4, `craneTurnSeconds` 0,5, `craneTruckScale` 0,8, `craneCarrySideCells` 0,8, `craneCarryHeight` 2,05), `Config/FeelConfig.asset`, `GameBootstrap.Boosters.cs` (tạo CraneShow + truyền camera), `PROJECT.md` §6.6. Không sửa scene/prefab.
**Kiểm:** biên dịch sạch, Console không lỗi/cảnh báo mới; EditMode 788 test: 787 qua, 1 bỏ qua, 0 lỗi; đã Play (Editor, 1284×2778) màn 20: cẩu xe xanh ở góc trên trái (xe cẩu dừng ở đường trên) và xe cam trên bàn xoay (xe cẩu dừng ở đường dưới, chở ra bên phải lên lối ra); ảnh ở `Logs/036-booster/k1-*`, `k2-*`. Cả hai lần xe cẩu và xe bị cẩu khuất màn rồi bãi cập nhật đúng.
**Chưa kiểm:** trên điện thoại; cẩu lúc tạm dừng giữa chừng; màn không có đường quanh bãi (đường thẳng dự phòng); xe cẩu lúc có xe khác đang chạy trên đường; bài dạy cẩu (màn 7). Toàn cảnh kéo dài ~3 s, người làm nói nếu thấy lâu (giảm `craneDriveInSeconds`/`craneDriveOutSeconds`).
**Lệch / ghi nhận:** quay đầu tại chỗ là cách tạm vì đường ra chỉ một chiều; xe cẩu đi ngược chiều xe khi vào. Model đẹp và animation thật để agy dựng sau (phải cài `ICraneRig`).

## Trao đổi
2026-12-02 17:05 · Claude → Người làm · [BÁO]: xong bản code cho model khối; chờ bạn chơi thử cảnh cẩu và nói muốn chỉnh gì (nhịp, quay đầu, cỡ xe cẩu). Chưa commit push.
2026-12-02 17:12 · Claude → Người làm · [BÁO]: làm chậm xe cẩu theo yêu cầu: tốc độ 12→7 ô/giây, tối đa lái vào 1,3→2,8 s và chở ra 1,2→2,8 s, vào dùng OutQuad thay OutCubic (hết cảm giác dịch chuyển tức thời), ra tăng tốc t^1,5. Cẩu xe ở dưới bãi (xa nhất) đo ~7,2 s cả cảnh; xe ở trên ngắn hơn. Chỉnh thêm ở FeelConfig: craneDriveCellsPerSecond, craneDriveInSeconds, craneDriveOutSeconds.
2026-12-03 08:43 · Claude → Người làm · [BÁO]: theo yêu cầu, chỉ khóa điều khiển từ lúc xe cẩu tới nơi tới lúc nhấc xe. Đo ở màn 20 (cẩu xe trên bàn xoay): lái vào chạy được xe khác, xe bị nhắm bị từ chối; khóa 1,74→3,22 s; sau đó chạy được xe khác khi xe cẩu còn trên màn; cảnh hết ở 6,9 s. EditMode 787/788 (1 bỏ qua). Sửa: CraneShow (callback tới nơi/nhấc xong, tắt hình xe khi khuất), GameBootstrap(.Boosters).cs (trạng thái Craning, không CancelAndSnap), ActionAnimator.CountCraneExit. Chưa kiểm: bài dạy cẩu màn 7, tạm dừng giữa cảnh cẩu, Hoàn tác/Giải hộ lúc xe cẩu đang chở ra (Hoàn tác lúc đó làm xe bị cẩu biến mất khỏi móc), thắng đúng lúc xe cẩu còn trên màn, điện thoại.
