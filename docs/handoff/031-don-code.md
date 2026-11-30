# 031 — Dọn code: bỏ tool dùng một lần và code không còn ai gọi     Cỡ: M     Trạng thái: Chờ người làm xem
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 030. Nhánh `031-don-code` (mở 30/11 từ `030-feel-ui`).

## Mục tiêu
Người chơi không thấy gì đổi. Người làm đọc code dễ hơn khi nộp: bớt phần đã dùng xong, phần lặp và phần không còn ai gọi.

## Phạm vi
- Làm: xóa tool Editor dựng scene/asset một lần; xóa class, hàm, field không còn ai gọi (kể cả gợi ý cũ đã thay bằng booster); sửa test, chú thích và tài liệu theo đó.
- Không làm (phải hỏi): xóa hình/âm thanh, đổi package/Project Settings, đổi luật chơi, bỏ kiểu phố cũ và các nhánh code dự phòng còn chạy được, chia nhỏ class lớn, đụng AssetCar.

## Tiêu chí xong
Biên dịch sạch, Console không lỗi/cảnh báo mới, EditMode qua hết, Play thử trang chủ + một màn (V2); PlayerPrefs không đổi.

## Điều dễ làm sai
- Code trong `#if UNITY_ANDROID && !UNITY_EDITOR` không hiện khi quét ở Editor (rung dùng nhiều field của `FeelConfig`).
- Property chỉ test đọc là cửa quan sát cho test, không phải code thừa.
- Field serialize bỏ đi thì YAML còn khóa cũ; không để menu hay lưu asset ghi đè giá trị đã duyệt.

--- AI làm điền khi xong ---
## Đã làm
- Xóa 34 tool Editor dựng scene/asset một lần (kèm test của `KeepLayout`). Còn lại: `LevelEditorWindow`, `LevelDesignIO`, `PlayTools`, `EditorAssets`, `CarOutlineTools`, `CarEyesTools` (hai cái sau cần khi thêm xe). Lấy lại tool: `git checkout 183bcd71 -- <đường dẫn>`.
- Xóa gợi ý cũ (`HintProvider`, phạt gợi ý, `GameConfig.hintsPerLevel/hintPenalty`, `LevelSetup.Hints`, ô gợi ý trong Level Editor), hai kiểu giữ chỗ assembly và các hàm, property không ai gọi.
- Rút 72 field không còn đọc của `UiTheme` và phần số đo dựng prefab của `MechanicCatalog.Design` (còn 12 field), bỏ các kiểm `OnValidate` chỉ canh số đo đã bỏ.
- Sửa chú thích, tooltip, lời nhắn test còn nhắc menu đã xóa; sửa `PROJECT.md`.
- Không đụng scene, prefab, asset hình, package, Project Settings. Diff code: khoảng 10.700 dòng bị bỏ.

## Test và kết quả
EditMode 798: 797 qua, 0 lỗi, 1 bỏ qua (bớt 3 bài của phần đã xóa); Console 0 lỗi 0 cảnh báo. Quét IL sau cùng: không còn hàm nào không được gọi; field còn lại không đọc đều là dữ liệu JSON/Inspector. Play trong Editor, bộ nhớ tạm: trang chủ, màn 19, bảng thắng hiện bình thường (`Logs/031/`); PlayerPrefs 83 khóa không đổi.

## Chưa kiểm · Còn lại
- Chưa thử booster, hướng dẫn, Cài đặt trong Play; chưa thử điện thoại, chưa build.
- YAML của `UiTheme`, `MechanicCatalog`, `GameConfig` còn khóa cũ (vô hại, tự mất khi Unity lưu lại asset).
- Giữ theo người làm: các nhánh code dự phòng khi scene/config để trống (gồm nhánh dựng nền cũ trong `SceneThemeView`), script vẽ hình trong `tools/` (`make-town-atlas.py` nay không còn hình đích trong game).

## Đợt 2 (người làm duyệt: xóa mục 1, 3; giữ 2, 4)
- Bỏ ba kiểu phố cũ: `CityBeach`, `CityMeshes` (`SceneStyle`), `LaneProps`, phần dựng khu phố cũ trong `CityBuilder`/`CityProps`, nút đổi khung cảnh ở bảng DEV, field liên quan của `UiTheme`/`LaneTheme`; `LaneTheme.Ready` gộp điều kiện phố 3D.
- Xóa hình chỉ ba kiểu đó dùng (đã kiểm không còn ai tham chiếu): `Art/Town/LaneProps.mat`, `town_atlas.png/.json`, `Art/Environment/City3D/M_CityToy`, `M_CityGround`, `M_CityToyPlain`. Giữ `city_palette.png`.
- Xóa 9 bài tập `Resources/Tutorial/*.json` (không code nào nạp).
- Lưu lại bốn asset config để bỏ khóa cũ: diff chỉ xóa dòng, trừ `portalColors` đổi vị trí, giá trị giữ nguyên.
- Test: bỏ `City016Tests` và các bài của phố cũ. EditMode 793: 792 qua, 0 lỗi, 1 bỏ qua. Play màn 19: ảnh trước và sau khác 0% điểm ảnh (`Logs/031/`); PlayerPrefs 83 khóa không đổi; Console trong Play sạch.
- Đợt này thay cho dòng "YAML còn khóa cũ" ở trên.

## Đợt 3 (người làm: soát object dùng code, thừa thì bỏ)
- Quét `Play.unity`: không có script thiếu, mọi script đều đang dùng. Bỏ 26 object tắt sẵn không code nào bật (chi tiết ở `021-scene-changes.md`, mục 031).
- Xóa 26 prefab đời đầu không còn ai trỏ tới (bộ cơ chế P1 trước bản Toy, đồ phố Kenney cũ, `ToyFence`, `ToyRock`) và 88 file chỉ chúng dùng (lưới, material, texture, `cone.fbx`); đã quét cả `.meta` của model.
- Lỗi do chính đợt này gây ra và đã sửa: `NavigationView` lấy chữ nút Hoàn tác bằng "TMP con đầu tiên"; xóa chữ ẩn thì nó trúng huy hiệu và ghi đè số lượt thành "Hoàn tác". Nay bỏ qua huy hiệu và chấp nhận nút không có chữ; thêm kiểm vào `UiHudTests`.
- Kiểm: EditMode 793: 792 qua, 0 lỗi, 1 bỏ qua; nạp lại scene từ đĩa: cây object khớp, Console sạch; Play: Cài đặt, Tạm dừng, bảng thắng hiện đúng, màn 19 khác 0% điểm ảnh so với ảnh đầu, huy hiệu Hoàn tác ghi 5; PlayerPrefs không đổi.
- Hướng gộp để sau (chưa làm): ba bản `016 Backdrop` (tranh nền) ở ba trang menu gộp thành một nền chung đứng yên sau các trang; `Lost`, `stuckBanner`, `MessageText` của bảng Thắng là nhánh dự phòng (giữ theo mục 2).

--- Trao đổi ---
## Trao đổi
2026-11-30 16:54 · Claude → Người làm · [BÁO]: dừng ở mốc 1 theo yêu cầu (sắp hết token); commit trên `031-don-code`, chưa push, chưa Play thử.
2026-11-30 17:14 · Claude → Người làm · [BÁO]: đã làm nốt sau mốc 1. Đính chính dòng trên: chưa có commit nào trên `031-don-code`; thay đổi đang ở cây làm việc.
2026-11-30 17:20 · Người làm → Claude · [TRẢ LỜI]: (trong chat) xóa mục 1 và 3, giữ 2 và 4.
2026-11-30 17:20 · Claude → Người làm · [BÁO]: đã làm và kiểm xong đợt 2; chưa commit, chưa thử điện thoại.
2026-11-30 17:22 · Người làm → Claude · [TRẢ LỜI]: (trong chat) commit lên nhánh 031; đã commit, chưa push.
2026-11-30 17:33 · Claude → Người làm · [BÁO]: xong đợt 3 (object chết trong scene, prefab đời đầu); chưa commit.
2026-11-30 17:34 · Người làm → Claude · [TRẢ LỜI]: (trong chat) commit đợt 3 lên nhánh 031; đã commit, chưa push.
