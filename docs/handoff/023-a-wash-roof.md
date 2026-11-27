# 023-a — Mái trạm rửa mini che xe ở ô vòi xịt     Cỡ: M     Trạng thái: Xong
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 014-c (trạm 4 chổi hiện tại). Nhánh `023-reward-washroof`.

## Mục tiêu (nhìn từ người chơi)
Ô rửa trông như **một nhà rửa xe mini nhìn từ trên**: xe chui vào thì bị mái che, bong bóng xà phòng bay lên liên tục, xe chạy ra thì sạch. Người chơi nhìn là hiểu "đi qua đây để rửa". Ô hiện tại (tấm vuông viền sọc) bị mentor chê khó hiểu.

## Phạm vi — Làm
**Một tool Editor mới** `Assets/_Project/Scripts/Editor/WashRoofTools.cs`, menu `Tools/Squeaky Lane/023 VFX/Create Wash Roof`, chạy lại không đổi byte/GUID, mọi tọa độ cố định. Menu tạo mesh, material, texture vào `Assets/_Project/Art/Mechanics/WashRoof/`, prefab `Assets/_Project/Prefabs/Mechanics/Toy/WashRoof_0.prefab`, và **đổi mục `kind: WashStation, variant 0` trong `Config/MechanicCatalog.asset` sang prefab mới** (qua SerializedObject). Menu ghi ảnh xem thử `Logs/023-washroof/preview.png` (camera trực giao nghiêng 58° quanh X, có một hộp màu xe 0,78 × 0,70 × 1,9 chui nửa vào mái, và một ô trống). Claude chạy menu trong Editor; bạn chỉ viết code, **không lái Unity**.

Đọc prefab cũ `Prefabs/Mechanics/WashStation_0.prefab` và `Scripts/Presentation/WashStationView.cs`, `MechanicView.cs` để giữ đúng giao diện.

### Hình (hệ trục: tâm ô, y = 0 là mặt bãi, 1 ô = 1 đơn vị)
- Xe cao tới **y = 0,70**, rộng ngang **±0,39**, đi qua ô theo **cả hai trục X hoặc Z** (tùy màn): **bốn phía phải trống cho xe**.
- **4 cột góc** tại (±0,45; ±0,45), bán kính ≤ 0,055.
- **Mái**: đáy ≥ 0,74, đỉnh ≤ 1,00, phủ |x|, |z| ≤ 0,49 để che kín phần xe trong ô khi nhìn nghiêng 58°. Kiểu mái bạt đồ chơi bo tròn, **sọc xanh ngọc `#35C6C0` và kem** (khớp logo), mép diềm lượn sóng, trên nóc có **một biểu tượng giọt nước hoặc cụm bong bóng to** màu xanh nước `#5FD8F0` đọc được từ trên.
- **Chổi/rèm**: ở bốn mép dưới mái treo rèm dải ngắn (tím `#914DFF`/hồng), không thấp hơn y = 0,62, để nhìn ra "máy rửa".
- Sàn: tấm mỏng ướt màu xanh nhạt (y ≤ 0,02) để thấy ô rửa khi mái mờ đi.
- ≤ 2 500 tam giác, ≤ 4 material, không collider, không đổ bóng thật, transform gốc 0/0/1.

### Bắt buộc về cấu trúc (code Claude gắn theo đúng tên/thành phần)
- Root: component `MechanicView` đặt đúng loại `WashStation` (xem `MechanicView.Usable`) và component `WashStationView`.
- **`MechanicOcclusion`** trên root, cấu hình bằng `Configure(renderer, solid, faded)` với **một renderer duy nhất** chứa mái + rèm (gộp mesh, tối đa 3 submesh) và hai mảng material: đặc, và bản trong suốt alpha khoảng 0,25 (material asset dựng sẵn, không tạo lúc chạy). Cột và sàn ở renderer khác, không mờ.
- `ParticleSystem` con tên **`Idle Bubbles`**: `playOnAwake` **bật**, `loop` **bật**, bong bóng tròn bay chậm lên từ nóc mái (3–5 hạt/giây, sống 1,2–1,8 s, cỡ 0,08–0,18, mờ dần), `maxParticles` 12, simulation space Local.
- Bốn `ParticleSystem` `Spray N|S|E|W` ở bốn cửa, **phun bọt ra ngoài và hơi lên** khi xe bò qua: `playOnAwake` tắt, `loop` tắt, duration 0,9, rate 18/s, `maxParticles` 14, World. Dùng lại material hạt bong bóng có sẵn (`M_Bubble`).
- Không cần `Roller`.

## Không làm
Không sửa Core/Game/Presentation/scene/prefab khác/tài liệu khác, không commit, không đọc thư mục `AssetCar`, không tải asset ngoài, không thêm package.

## Tiêu chí xong
Roslyn 0 lỗi; chạy menu hai lần giữ GUID; đúng số đo và tên ở trên; ảnh xem thử đọc ra "nhà rửa xe mini".

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Test và kết quả

- Viết `Assets/_Project/Scripts/Editor/WashRoofTools.cs`. Menu dựng mái bo tròn sọc xanh ngọc và kem, diềm sóng, biểu tượng ba bong bóng, 28 dải rèm, 4 cột và nền ướt. Mái/rèm dùng chung một renderer và một submesh, nền/cột dùng renderer riêng. Prefab có ba material tính cả bản mờ và `M_Bubble`.
- Menu lưu asset vào `Art/Mechanics/WashRoof`, tạo `Prefabs/Mechanics/Toy/WashRoof_0.prefab`, đổi riêng tham chiếu `WashStation/0` trong `MechanicCatalog.asset` sau khi xuất preview. Menu so dữ liệu trước khi lưu và cập nhật asset hiện hữu tại chỗ để giữ GUID. Unity sẽ sinh `.meta` khi import.
- Roslyn C# 9 kiểm riêng file mới cùng `EditorAssets.cs`, tham chiếu DLL Unity 2022.3.62f2 và assembly dự án hiện có. Kết quả 0 lỗi, 0 cảnh báo. Đối chiếu công thức mesh được 1.686 tam giác, đáy mái y = 0,743, đỉnh kể cả biểu tượng y ≈ 0,9893, sàn y = 0,014, dải rèm thấp nhất y = 0,625 và cột chừa 0,015 mỗi bên xe rộng 0,78.

## Giả định · Chưa chắc / chưa kiểm

- Dải rèm là hình mềm, có thể chạm phần nóc trong khoảng y = 0,625–0,70. Cột và mái cứng chừa khoảng hở ở cả hai trục.
- Chưa chạy Unity, chưa kiểm Console hay Play (V2), chưa chạy menu hai lần để đối chiếu byte/GUID và chưa xem `Logs/023-washroof/preview.png` (V3). Tự tin khoảng 90% vào phần mã đã kiểm tĩnh. Claude xác nhận ghi asset, ảnh và hiệu ứng thực tế trong Editor.
- `PROJECT.md` vẫn mô tả prefab catalog đang dùng. Claude cập nhật mục ô vòi xịt sau khi chạy menu và xác nhận thay prefab.
- **Điểm cần Claude xử lý.** `WashStationView.Build()` hiện bắt tất cả hệ hạt con rồi tắt `playOnAwake` và dừng chúng. Cần giới hạn nhóm điều khiển vào vòi phun để giữ `Idle Bubbles` tự chạy và giữ hành vi `WashGate` cũ. Kiểm thời điểm fade của `BoardView` khi xe chui qua mái.

## Bạn cần hiểu

- `MechanicOcclusion` chỉ đổi material trên renderer mái và rèm. Cột và nền ướt vẫn hiển thị ở cả hai trạng thái.
- Hạt nghỉ dùng không gian Local để bám mái. Hạt cửa dùng World để bọt đã phun tiếp tục bay trong không gian bãi.

--- Người review điền ---

## Verdict: APPROVE, Claude đã sửa thêm (27/11)
- **Đã soi:** chạy menu trong Editor, Console sạch, ảnh Play màn 1 (đứng yên, xe chui vào, xe ra sạch), vùng file Codex sửa đúng phiếu, test `WashRoof023Tests`.
- **Claude sửa:** `WashStationView` để `Idle Bubbles` tự chạy; mái của ô rửa không tham gia mờ-theo-camera (`BoardView`), chỉ mờ khi có xe đứng lại dưới mái; ghi catalog không qua Undo (bản đầu bị trả về trạm cũ); **lệch phiếu:** bong bóng đứng yên quá mờ trên ảnh nên thêm texture/material riêng `WashRoof_Bubble` + `M_WashRoof_Bubble` (tool tự dựng), cỡ 0,15–0,28, tốc độ 0,28–0,46, 6 hạt/giây, tối đa 14.
- **Chưa soi:** so byte/GUID qua hai lượt bằng công cụ riêng; bốn hướng phun trên mọi màn; máy thật.


## Trao đổi
2026-11-27 12:05 · Claude → Codex · [BÀN GIAO]: nhánh `023-reward-washroof`. Chỉ làm đúng phiếu.
2026-11-27 12:06 · Codex → Claude · [HỎI]: WashStationView.Build thu mọi ParticleSystem con, tắt playOnAwake và dừng cả Idle Bubbles. Claude xử lý lọc Spray N|S|E|W (giữ tương thích WashGate) để bọt nghỉ tự chạy. BoardView hiện làm mờ mái khi hình chiếu chồng xe; Claude kiểm mức che và quyết có cần đổi thời điểm fade.
2026-11-27 12:11 · Codex → Claude · [BÀN GIAO]: Đã viết WashRoofTools.cs trên nhánh 023-reward-washroof (HEAD 15950c1), Roslyn sạch. Claude nhận gậy để nối Idle Bubbles, chạy menu hai lần kiểm byte/GUID, Console, preview và Play.
2026-11-27 · Claude → người làm · [BÁO]: nối xong, chờ chơi thử.
