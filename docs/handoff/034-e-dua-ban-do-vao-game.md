# 034-e — Đưa bản đồ vẽ vào trang Chọn màn (bản tạm)     Cỡ: M     Trạng thái: Đang làm
Đang cầm: Claude        AI tham gia: Claude (ảnh do Antigravity vẽ, 034-d)
Liên quan: 034, 034-d. Nhánh `036-xe-dep`. **Người làm duyệt 02/12: "dùng bản tạm"** (thêm ảnh AI vào `Assets/` đã được đồng ý; khu 5 chưa có xe tải, chỗ nối còn phai bằng code, chưa có nắp mây).

## Mục tiêu (nhìn từ người chơi)
Trang Chọn màn là bản đồ vẽ sáu khu thay cho con đường sin tự dựng; 25 nút màn nằm đúng trên con đường vẽ; xe đứng cạnh màn đang đứng; cuộn mượt.

## Phạm vi — Làm
1. Trộn sáu khu thành một dải (`tools/stitch-saga-map.py`, thay `Logs/.../blend2.py`), cắt ba tấm ngang, đưa vào `Assets/_Project/Art/UI/LevelMap/Saga/`.
2. Tách **tâm đường theo từng hàng ảnh** (từ màu đường, bù bằng công thức khi bị sương che) ghi `Saga/saga_path.json`.
3. Sửa `LevelMap`: có `artPath` + `artTiles` thì xếp 25 nút **cách đều theo chiều dài đường** dọc tâm đường vẽ, tính tỉ lệ theo bề ngang trang lúc chạy (trang rộng ~979 đơn vị, đổi theo máy), tắt `LevelRoad`; không có `artPath` thì chạy như cũ.
4. Scene: dưới `LevelScroll/Viewport/Content` thêm container `034 Saga Art` với ba Image, đặt sau `034 Road`; gán trường mới của `LevelMap`; liệt kê thay đổi scene.
5. Test EditMode cho phần tính vị trí (parse JSON, cách đều, hai đầu).

## Không làm
Không đổi luật, số màn, nút màn, xe đứng cạnh. Không đụng `Art/Cars/AssetCar`, package, Project Settings. Không xử lý phần panel của việc 037 (phiên đó đang ở Plan, chưa sửa scene). Không vẽ lại ảnh (chờ hạn mức ảnh 19:51).

## Điều dễ làm sai
- Bề ngang trang đổi theo máy → tỉ lệ ảnh phải lấy lúc chạy, không hard-code 1080.
- Cuộn tới màn đang đứng (`Center()`) dùng `PointAt`; phải khớp với vị trí nút.
- Chiều rộng ảnh chỉ 848 px, phóng ~1,15× trên máy: ảnh hơi mềm (chấp nhận bản tạm).
- Tấm texture ≤ 2328 px cao để an toàn cho Android cũ.

## Tiêu chí xong + bậc kiểm
V2: biên dịch sạch, Console không lỗi/cảnh báo mới, EditMode test qua, Play thử trang Chọn màn (màn 1, màn 13, màn 25, cuộn lên đỉnh) có ảnh Game view; V3 (điện thoại thật, cảm giác) do người làm.

## Điều cấm / rủi ro / có thể cắt
Có thể cắt: nắp mây (tạm dùng `034 Clouds` cũ), test. Nếu ảnh tạm xấu khi lên máy: tắt `artPath` là về đường sin cũ.

--- AI làm điền khi xong ---

--- Trao đổi ---
## Trao đổi
2026-12-02 16:30 · Người làm → Claude · [HỎI]: (trong chat) dùng bản tạm, đưa bản đồ vào game.
2026-12-02 16:30 · Claude → Người làm · [BÁO]: bắt đầu 034-e; một AI lái Editor: phiên 037 đang chờ duyệt, không sửa scene.
2026-12-03 09:20 · Claude → Người làm · [BÁO]: thay bằng bản v4 (người làm duyệt bản gộp): bốn tấm saga_1..4 + saga_path.json mới; scene thêm `034 Saga Art/Saga 4` (Image, raycast tắt), LevelMap.artTiles 3 → 4, carOffset 278 → 215; prefab LevelButton: width 280 → 190, hardWidth 300 → 205, currentWidth 380 → 255, badgeSize 86 → 60, currentBadgeSize 124 → 88, numberSize 68 → 48, currentNumberSize 80 → 60, cỡ chữ sao 46 → 32; LevelMap tắt `034 Clouds` khi có ảnh vẽ; test mới cho bản đồ vẽ (test cũ giữ cho đường dự phòng). EditMode 788/789 (1 bỏ qua theo thiết kế), Play qua MCP chụp màn 1-5, 6-10, 13-17, 19-23, 24-25. Chưa thử trên máy.
2026-12-03 09:25 · Claude → Người làm · [BÁO]: người làm bảo nút to hơn chút: width 190 → 220, hardWidth 205 → 236, currentWidth 255 → 295, badgeSize 60 → 70, currentBadgeSize 88 → 100, numberSize 48 → 55, currentNumberSize 60 → 68, sao 32 → 37, carOffset 215 → 235. EditMode 788/789, Play chụp màn 6–10.
2026-12-03 09:40 · Claude → Người làm · [BÁO]: phóng nút thêm: width 220 → 250, hardWidth 236 → 268, currentWidth 295 → 330, badgeSize 70 → 80, currentBadgeSize 100 → 112, numberSize 55 → 62, currentNumberSize 68 → 76, sao 37 → 42, carOffset 235 → 255. EditMode 788/789 (1 bỏ qua theo thiết kế), Play chụp quanh màn 5–10. Chưa thử trên máy.
