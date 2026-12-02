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
