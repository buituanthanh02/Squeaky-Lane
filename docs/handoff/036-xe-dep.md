# 036 — Xe đẹp hơn     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 010 (xe Kenney), 029 (mắt xe), 030 (viền xe)

## Mục tiêu
Xe trong bãi nhìn cùng một bộ đồ chơi: viền mảnh hơn, màu sơn đậm, xe tải hợp kiểu với xe con.

## Phạm vi
- Làm: viền xe 2,4 → 1,0; sơn kiểu E; xe tải đồ chơi thùng hở dáng thon thay xe Kenney.
- Không làm: đổi luật, đổi kích thước ô hay va chạm của xe tải, sửa file trong `Art/Cars/AssetCar`.

## Đã làm
- Người làm chọn từ mẫu chụp trong game:
  - viền 4 mức → chọn 1,0;
  - phản sáng 4 kiểu → chọn E;
  - xe tải qua 3 vòng → chọn "thùng hở thon".
- **Sơn:** chép 6 material `AssetCar/M_Car_*` sang `Art/Cars/Paint/M_CarPaint_*` và đặt số kiểu E. `CarCatalog.material` và 6 prefab xe con trỏ sang bản chép.
- **Xe tải:** `Editor/ToyTruckTools.cs` (menu `036 Art/Build Toy Truck`) dựng:
  - lưới thân và lưới bánh dùng chung;
  - 6 ảnh dải màu `Art/Cars/Truck/truck_*.png`;
  - 6 material `Paint/M_TruckPaint_*`;
  - ghi ô kính mới vào `CarCatalog.truckGlass`;
  - thay con của `Visual` trong 6 prefab xe tải (thân + 6 bánh `wheel-*`);
  - rồi gọi `029 Art/Apply Car Eyes`.
- **Code:**
  - `CarCatalog.Entry.truckMaterial` và `MaterialFor(truck)`.
  - `CarView` dùng `MaterialFor`.
  - `CarEyesTools`: số đo dự phòng của xe tải lấy từ `ToyTruckTools.Windshield`.
  - Test `CoreFeelTests.KenneyWheels…` nhận số bánh theo loại xe (xe con 4, xe tải 6).

- **Viền phố 0,5:**
  - Mỗi nhà, cây, dù, ghế có viền tối riêng. Viền dựng lúc ghép phố: `CityMesh.AppendHull`, gọi từ `LaneSite.Put`.
  - Số chỉnh được ở `LaneTheme.solidOutline` (0,008) và `solidOutlineMinSize` (0,3).
  - Để giữ phố dưới ngưỡng 60.000 tam giác, bỏ viền cho khối nhỏ hơn 0,3 và cho mặt vỏ quay về camera. Phố còn 49.000–54.000 tam giác.
- **Đã thử rồi bỏ:** dải màu theo độ cao và viền cho vật cản, dải màu cho phố. Mẫu cho thấy màu bạc đi, vật nhỏ bị viền nuốt, xoáy cổng tường mất. Phần shader thử đã gỡ.

- **Mép mắt liền (mẫu B, người làm chọn 01/12):** xe nằm ngang lộ mép mắt răng cưa.
  - Nguyên nhân: mỗi đỉnh lưới bị ép thẳng vào vỏ; đỉnh trượt (vỏ lõm quá 7 cm, hoặc tia lọt đường ghép) nằm lại trên mặt kính cạnh đỉnh bám sâu.
  - Sửa: `Editor/EyeRelief.cs` (mới) đo độ nhô, lấp đỉnh trượt, lọc trung vị, làm mượt, nâng chỗ chìm; `CarEyesTools` dùng nó, mắt nổi 0,022 (trước 0,02).
  - Chạy lại `029 Art/Apply Car Eyes`: đổi 12 file `Art/Cars/Eyes/eyes_*.asset`, trùng 0,000 mm với mẫu đã chọn. Scene và FeelConfig không đổi.
  - Mẫu C (mặt cong toán học) bị loại vì vài xe mất một đoạn viền.

## Nền bãi (thêm vào nhánh này theo lời người làm: không mở 037)
- Mẫu dựng trong game: vòng 1 (gạch sáng bóng, ô cờ, nhựa đường) bị chê bóng quá; vòng 2 chọn **2B** (ô cờ mờ có bọt, viền be).
- `tools/make-lot-art.py` (mới) vẽ `Art/Mechanics/Lot/lot_tiles.png` 1024×1024, 4×4 ô.
- `LotSurfaceView.BuildMesh` thêm UV theo ô; `BoardView.TintLot` gắn ảnh và ẩn vạch; `UiTheme` thêm `cityLotTiles`, `cityLotTileSpan`.
- `UiTheme.asset`: `cityLotTiles` trống → `lot_tiles` · `cityLotTileSpan` 4 · `cityLotCurb` #E4E0F2 → #EBD8D2. Lưu lại asset cũng ghi thêm hai field 035 chưa có trong file (`tutorialPinchReach`, `tutorialPinchPeriod`, đúng mặc định trong code).
- Thêm `MechanicCatalogTests.SurfaceUvCountsCells_AndLotTilesRepeat`.
- Kiểm: EditMode 769 test — 768 qua, 0 đỏ, 1 bỏ qua. Play màn 1, 2, 10, 25 (bãi 5×5, 4×5, 5×6): gạch khớp ô và cổng; máy tự giải màn 2 tới thắng. PlayerPrefs 0 khác biệt.
- Chưa kiểm: trên điện thoại (độ rõ của bọt, tương phản), fps.

## Test và kết quả
- EditMode (sau phần mép mắt): 767 test — 766 qua, 0 đỏ, 1 bỏ qua (bài đo Profiler thủ công). Thêm `Eyes029Tests.EyeShapes_BendSmoothlyAcrossTheVisiblePart` (độ gãy giữa ba đỉnh liền nhau dưới 30 mm; lưới cũ 87–127 mm, lưới mới 12–21 mm).
- Play sau phần mép mắt: xếp đủ 12 loại xe trên màn 16, quay phải, quay trái, nheo và nhắm; không thấy mép răng cưa. PlayerPrefs 0 khác biệt, Console 0 lỗi/cảnh báo sau khi thoát Play. Lúc làm có một lỗi Console do lệnh kiểm của Claude gọi menu không tồn tại (không đổi gì).
- EditMode (trước phần mép mắt): 765 test — 764 qua, 0 đỏ, 1 bỏ qua.
- Play trong Editor, PlayerPrefs trước và sau khi chơi giống nhau (0 khác biệt):
  - màn 16, 17, 18, 20, 25 có xe tải mới với mắt và 6 bánh;
  - cho máy tự giải màn 18 thì Console không có lỗi hay cảnh báo.
- Chưa kiểm:
  - trên điện thoại;
  - bùn phủ lên xe tải mới (mud skin dùng lưới thân);
  - xe tải ra đường và bị xe cẩu nhấc;
  - fps: thân xe tải 9.440 đỉnh, lớn hơn xe con 1.394 đỉnh.

## Bạn cần hiểu
- Xe con có sáng tối vì thân của nó trải lên một mảng vẽ tay trong ảnh màu. Xe tải tự dựng không có mảng đó, nên mỗi đỉnh tự chọn một điểm trên dải tối → sáng theo hướng mặt. Đó là "nướng" ánh sáng vào UV.
- Game dùng chung material cho xe con và xe tải cùng màu, nên phải thêm `truckMaterial`; trống thì vẫn chạy như cũ.

## Phát hiện ngoài phạm vi
- `Art/Cars/Kenney` (truck.fbx, 6 material) không còn được tham chiếu. Chờ người làm cho xóa.

## Trao đổi
2026-12-01 11:33 · Claude → Người làm · [BÁO]: xong viền 1,0, sơn E, xe tải thùng hở thon trên nhánh 036-xe-dep; chưa commit, chưa thử máy.
2026-12-01 12:00 · Claude → Người làm · [BÁO]: thêm viền phố 0,5 (đã giảm, 49.000–54.000 tam giác); EditMode 764/0/1. Lượt Play cuối làm khóa squeaky-lane.music đổi 1 → 0, chưa rõ nguyên nhân.
2026-12-01 14:02 · Claude → Người làm · [BÁO]: đã vào game mẫu B (mép mắt liền); EditMode 766/0/1; chưa commit, chưa thử máy.
2026-12-01 14:17 · Claude → Người làm · [BÁO]: đã commit 036 (f93f14c4); nền bãi mẫu 2B đã vào game, EditMode 768/0/1, chưa commit, chưa thử máy.
2026-12-01 14:20 · Người làm → Claude · [BÁO]: commit nền bãi; các sửa làm đẹp tiếp theo vẫn ở nhánh 036-xe-dep, không mở 037.
