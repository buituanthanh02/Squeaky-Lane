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

## Cảnh xa và khay booster
- Mẫu dựng trong game: cảnh xa E1/E2/E3, người làm nêu nút xanh sẽ lẫn vào cảnh; booster F1 khay / F2 chuyển tối / F3 nút tím; xem thêm cách đặt của Car Match và Sand Loop. Chọn **E2 + F1**.
- `M_TownSolid.mat`: `_Desaturate` 0,62 → 0,12 · `_HazeAmount` 0,66 → 0,22 · `_FadeNear` 2,1 → 3 · `_FadeFar` 6,2 → 8.
- `tools/make-booster-tray.py` (mới) vẽ `Art/UI/Booster/booster_tray.png`; scene thêm `036 Booster Tray` (ghi ở `021-scene-changes.md`).
- Thêm `Hud036Tests.BoosterTray_SitsBehindEveryBoosterButton_AndCoversTheBottomEdge`.
- Kiểm: EditMode 770 test — 769 qua, 0 đỏ, 1 bỏ qua. Play: màn 10, lớp đóng băng giờ, hộp mở booster, bài trỏ nút ở màn 5, nút khóa. PlayerPrefs 0 khác biệt, Console 0 lỗi/cảnh báo.
- Đánh đổi: viền băng ở đáy bị khay che gần hết.
- **Cân hàng nút (G1):** `Presentation/BoosterRowCenter.cs` (mới) đặt tâm nút theo phần màn dưới vùng an toàn; khay cao 500 → 512. Mẫu G3 (khay nổi) không được chọn.
- Kiểm lại: EditMode 774 test — 773 qua, 0 đỏ, 1 bỏ qua (thêm ca công thức cân). Đo trên ảnh: giả lập iPhone 68/70 đơn vị, kiểu Android (kéo `SafeArea` xuống đáy lúc Play) 29/31; bài trỏ nút màn 5 vẫn đúng nút (chụp trước lần chỉnh viền).
- **Sửa sau khi người làm chơi thử trên máy giả lập:** bản cân đầu để số đếm thò dưới vùng an toàn 13 đơn vị. Nay đáy số đếm cách mép an toàn ít nhất 16 (`safeMargin`), khay tự cao thêm để vẫn cân. EditMode 775 test — 774 qua, 0 đỏ, 1 bỏ qua. Play màn 6: giả lập iPhone phần thấp nhất của hàng nút cao hơn mép an toàn 16, khay 570; kiểu Android khay 512, nút 138; đổi qua lại thì khay co giãn đúng.
- **Chốt cuối:** người làm yêu cầu cân theo khung vùng an toàn, không theo phần màn hiển thị được. Bỏ component dời nút; bốn nút y 142 → 138 trong scene, khay 512; thay hai test cũ bằng `Hud036Tests.BoosterRow_IsCentredBetweenTheTrayTopAndTheSafeAreaBottom`. EditMode 771 test — 770 qua, 0 đỏ, 1 bỏ qua. Play màn 6 giả lập iPhone: đo trên ảnh trên 29, dưới 31 đơn vị. Các số đo ở những gạch trên là của hai cách trước. File `BoosterRowCenter.cs` không còn dùng, đã xóa bằng `git rm` sau khi người làm đồng ý; EditMode chạy lại 770/0/1. Trong lúc biên dịch lại sau khi xóa, Editor đang Play nên Console có loạt `NullReferenceException` do nạp lại script giữa lượt chơi; một lượt Play mới (màn 6) không còn lỗi.
- Chưa kiểm: trên điện thoại; chụm phóng bãi xuống dưới khay.

## Header màn chơi
- Người làm thấy header cũ lệch, xem game mẫu và chọn kiểu xếp khối cát: bánh răng góc trên phải, thêm ô xu, bỏ số nước, tối giản. Qua ba vòng mẫu (bộ màu, sương mỏng và ngắn, nhiều màu) chọn **bộ 2 "khung kem như nút booster"**.
- `tools/make-header-art.py` (mới) vẽ 8 ảnh `Art/UI/Header/hud_*` (xu, đồng hồ thường và sắp hết giờ, ba tên màn, bánh răng, sương).
- Scene: xem mục "036 — Header màn chơi" trong `021-scene-changes.md`.
- `UiTheme.asset`: `clockNormal` → `hud_clock` · `clockLow` → `hud_clock_low` · `clockTextNormal` tím đậm → trắng.
- Code: `NavigationView.hudCoins` (field mới, trống thì không có ô xu); `RefreshCoins` ghi cả ô xu ở menu lẫn trên header.
- `Hud036Tests` thêm bốn bài: một hàng không chồng nhau, ẩn số nước và sương nằm dưới, xu được ghi lên header, `hudCoins` đã nối trong scene.
- Kiểm: EditMode 775 test — 774 qua, 0 đỏ, 1 bỏ qua. Play (giả lập iPhone 1284×2778): màn 1 (không tính giờ, ∞), màn 6, màn 10 (tên màn đỏ), đóng băng giờ, mua booster xe cẩu (xu 660 → 560, dải nhắm nằm dưới hàng trên), còn 8 giây (đồng hồ đỏ). PlayerPrefs 0 khác biệt (92 khóa). Console sau khi thoát Play chỉ có một dòng của cầu MCP (`WebSocket is not initialised`).
- Khác trước: màn thường trên header màu xanh ngọc, trang Chọn màn vẫn xanh dương.
- Chưa kiểm: trên điện thoại; số xu từ 5 chữ số; bề ngang canvas hẹp hơn 940.

## Tốc độ xe ra cổng
- Người làm gửi nhận xét "có con đi nhanh có con đi chậm" và thấy vấn đề chính là xe bứt tốc lúc thắng. Đo trong Play: xe trên đường 6,5 → 19,5 ngay lúc chạm xe cuối (`GameBootstrap` bật `Hurry` khi Core đã thắng, hình chưa xong); sau cổng còn khựng 3,5 ở cua.
- Mẫu ảnh động bốn cột (hiện tại; cổng 8; cổng 6,5; cổng 4), người làm chọn **cột 1**: qua cổng còn 8 và giữ nguyên, không bứt tốc.
- Code: `ActionAnimator.DriveThroughGate` hãm ba nấc trong `GateBrakeSeconds`; thời gian cua = cung ÷ `RoadSpeedCells` (`streetTurnSeconds` chỉ còn cho kiểu chạy phố cũ); cọc cổng giữ theo tốc độ đường; `RoadTraffic.Join(..., spent)` để khung nhập đường không đi hai lần.
- `FeelConfig` (asset và mặc định): `roadSpeedCells` 6,5 → 8 · `roadWinHurry` 3 → 1 · `gateHoldSeconds` 0,35 → 0,45 · field mới `gateBrakeSeconds` 0,1. Không tạo field "tốc độ qua cổng" riêng: cổng, cua, đường dùng chung một số nên không lệch được.
- Test mới `RoadSpeed036Tests` (2 bài): một xe ra cổng chỉ chậm một lần rồi giữ tốc độ dù đã thắng; asset không tăng tốc lúc thắng.
- Kiểm: EditMode 777 test — 776 qua, 0 đỏ, 1 bỏ qua. Play màn 3, đo từng khung: sau cổng 7,65–8,18 ô/giây ở cả bốn xe, kể cả sau lần chạm cuối; xe cuối khuất sau 2,88 giây (trùng mẫu). Tự giải màn 3, 4, 16 đều tới bảng Thắng; Console 0 lỗi/cảnh báo; PlayerPrefs 0 khác biệt.
- Chưa kiểm: trên điện thoại; cảm giác chờ bảng Thắng lâu hơn.
- Phát hiện khi đo (chưa sửa, đang chờ chọn phương án VFX): tia nước hầm rửa gần như không thấy; ở cổng bên, xe ra ngoài màn hình một nửa lúc rửa; trạm rửa trên ô bãi không màn nào trong 25 màn dùng.

## Rửa xe ở hầm cổng nước
- Nhận xét của anh người làm: thêm VFX lúc rửa xe, xe nhìn bẩn. Đo trong Play: tia nước hầm chỉ đổi 256 điểm ảnh, bùn tan lộ liễu, xe ra nửa màn hình ở cổng bên.
- Người làm nói mục tiêu là đẹp, không phải rẻ; mình dựng mẫu hình thật trong game cho cả bốn ý và bản gộp (ảnh động `Logs/036-rua/`). Người làm chọn **gộp cả bốn**, phun lâu hơn.
- Code mới: `Presentation/Wash/` (`WashSpriteBatch`, `WashShow`, `CarShine`, `CarFoamPoints`), `Game/WashShowSettings.cs`, shader `Art/VFX/Wash/CarShine.shader`, atlas và ba material, `tools/make-wash-art.py`.
- Sửa code cũ: `ActionAnimator` (sự kiện `TunnelEntered`/`TunnelLeft`, đoạn khựng khoe, quãng vào hầm), `CarBody.Hop`, `CarView` (`Celebrate`, `BodyRenderer`, bùn đổi muộn ở hầm), `FeelEffects` (dựng `WashShow`, bỏ cú xịt chung ở hầm), `WashStationView.TryArches`, `FeedbackRouter`, `SfxCatalog` (+`Shine`).
- `FeelConfig` (asset và mặc định): `washGateExtraCells` 0,3 → thay bằng `washGateReachCells` 1,35 · `washGateCrawlSeconds` 1,1 → 1,5 · thêm `washGateShineSeconds` 0,45, `washGateMudDelaySeconds` 0,8, `washGateMudFadeSeconds` 0,25 và nhóm `washShow`. `SfxCatalog`: cue 28 dùng clip `sfx_coin`, nốt 1,3–1,4.
- Test: `Wash036Tests` (4 bài), `WashGate015Tests` thêm `TunnelEvents_...`; sửa hai bài cũ vì thiết kế đổi: quãng vào hầm nay là 1,35 ô đầu xe (trước đòi cả thân ra khỏi mép), và bài lùi liền mạch tắt nhịp khựng khoe.
- Kiểm: EditMode 782 test — 781 qua, 0 đỏ, 1 bỏ qua. Play: màn 4 chụp từng khung (hình đúng mẫu); màn 4, 5, 17 đo xe luôn trong màn hình lúc rửa (cổng phải, trên, trái); tự giải màn 17 chạy thật, không lỗi Console; PlayerPrefs 0 khác biệt. Tối đa khoảng 330 hình hiệu ứng cùng lúc.
- Chưa kiểm: trên điện thoại (fps, độ nặng lớp bọt), cổng dưới, màn 9/10/15 (có xoay bàn nên chưa đo tự động), tiếng "ting" nghe thử.
- Mỗi lần rửa dài thêm khoảng 0,85 giây (bò 1,5 s thay 1,1 s và khựng 0,45 s); đồng hồ vẫn chạy.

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
2026-12-01 14:38 · Claude → Người làm · [BÁO]: đã vào game cảnh xa E2 và khay booster F1; EditMode 769/0/1; chưa commit, chưa thử máy.
2026-12-01 14:53 · Claude → Người làm · [BÁO]: hàng nút đã cân giữa khay (G1); EditMode 773/0/1; phần cảnh xa + khay chưa commit, chưa thử máy.
2026-12-01 14:56 · Claude → Người làm · [BÁO]: sửa số đếm booster thò khỏi vùng an toàn; EditMode 774/0/1; vẫn chưa commit.
2026-12-01 15:00 · Claude → Người làm · [BÁO]: nút cân theo khung vùng an toàn; EditMode 770/0/1; chưa commit. [HỎI]: cho xóa `BoosterRowCenter.cs` (+ .meta) không?
2026-12-01 15:02 · Người làm → Claude · [TRẢ LỜI]: cho xóa file và commit.
2026-12-01 15:02 · Claude → Người làm · [BÁO]: đã xóa, commit cảnh xa + khay booster vào 036-xe-dep; chưa thử máy.
2026-12-01 15:32 · Claude → Người làm · [BÁO]: đã vào game header bộ 2; EditMode 774/0/1; chưa commit, chưa thử máy.
2026-12-01 15:58 · Người làm → Claude · [TRẢ LỜI]: cho commit.
2026-12-01 15:58 · Claude → Người làm · [BÁO]: commit header vào 036-xe-dep; không đưa file font TMP, `CityMap.cs`, `finish_gate.png`, `make-level-map-*`; chưa thử máy.
2026-12-01 16:30 · Người làm → Claude · [TRẢ LỜI]: tốc độ chọn cột 1.
2026-12-01 16:30 · Claude → Người làm · [BÁO]: đã vào game tốc độ cột 1; EditMode 776/0/1; chưa commit, chưa thử máy.
2026-12-01 16:32 · Người làm → Claude · [TRẢ LỜI]: cho commit.
2026-12-01 16:32 · Claude → Người làm · [BÁO]: commit phần tốc độ vào 036-xe-dep; chưa thử máy.
2026-12-02 · Người làm → Claude · [TRẢ LỜI]: gộp cả bốn ý rửa xe, rồi "chơi thử rửa xe".
2026-12-02 · Claude → Người làm · [BÁO]: rửa xe ở hầm đã vào game; EditMode 781/0/1; chưa commit, chưa thử máy.
2026-12-02 08:46 · Người làm → Claude · [TRẢ LỜI]: cho commit.
2026-12-02 08:46 · Claude → Người làm · [BÁO]: commit rửa xe ở hầm vào 036-xe-dep; chưa thử máy, chưa đo fps.
