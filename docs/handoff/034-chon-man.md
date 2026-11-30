# 034 — Trang Chọn màn đẹp hơn, sửa ô Khó hóa xanh khi vuốt     Cỡ: M     Trạng thái: Chờ người làm chơi thử (bản tạm)
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 029 (độ khó). Làm chung nhánh `032-cai-dat` (người làm: không tách nhánh).

## Mục tiêu
Vuốt qua trang Chọn màn thì ô Khó, Siêu khó giữ nguyên hình; trang đẹp hơn, nút giống nút màn ngoài trang chủ.

## Phạm vi
- Làm: sửa lỗi đổi hình; dựng mẫu trang mới cho người làm chọn rồi mới đưa vào game.
- Không làm: đổi luật mở khóa, sao, độ khó của màn.

--- AI làm điền khi xong ---
## Đã làm
- Lỗi (xem video người làm gửi): `LevelButton.prefab` dùng `SpriteSwap`, ba hình di qua, đè, được chọn đều là ô xanh cũ nên đè lên hình độ khó gán lúc chạy. Bỏ ba hình đó (`m_SpriteState` highlighted/pressed/selected: `Btn_square_green_v1` → trống), giữ hình khóa. Nhấn nút vẫn có phản hồi của `UiButtonPress` (chữ lún).
- Mẫu trang mới ở `Logs/034-chon-man/so-sanh.png` (A lưới 3 cột, B 2 cột nút to, C con đường), dựng bằng hình và chữ của game trong preview scene, chưa đụng scene thật. Hình ô khóa xám và con đường là hình tạm trong `Logs`.
- Thấy thêm: biển tiêu đề trang cũ (`016 Ribbon`) có vệt cắt ngang; ba mẫu đều thay bằng biển của trang Cài đặt.

## Test và kết quả
EditMode 795: 794 qua, 0 lỗi, 1 bỏ qua (thêm một bài cho prefab). Play: giả lập di qua, đè, kéo ra, nhả, chọn trên màn 10, 15, 16, 18: hình giữ nguyên. PlayerPrefs 89 khóa, 0 khác.

## Chưa kiểm · Còn lại
Chưa thử điện thoại. Trang mới chưa làm, chờ chọn mẫu.

## Bản tạm đã vào game (01/12)
Người làm chọn dùng tạm, bản đồ có cảnh sửa sau.
- Đường uốn từ dưới lên, nút cùng hình với trang chủ, chỉ ghi số; xe đứng cạnh màn đang đứng; mở mọi màn.
- Chọn màn nào thì thành màn đang đứng (lưu ở `squeaky-lane.current`), thắng thì sang màn ngay sau.
- Bỏ tiêu đề và đích; cuối đường khuất vào dải mây (`tools/make-level-clouds.py`).
- Sửa vệt hở vài pixel ở hai mép (sprite `UIMask` của khung cắt).
- Test và kết quả: EditMode 797: 796 qua, 0 lỗi, 1 bỏ qua; Console sạch. Play (Simulator 1284×2778): xem ở màn 3, màn 25 và kéo quá đỉnh; PlayerPrefs 89 khóa, 0 khác. Ảnh `Logs/034-may/play-*.png`; ảnh kéo quá đỉnh chụp bằng cách ép vị trí cuộn, chưa vuốt tay.
- Chưa kiểm: điện thoại thật, màn hình tỉ lệ rộng (máy tính bảng).
- Không commit, còn trong thư mục làm việc vì game không dùng (người làm cho phép mới xóa): `Presentation/City/CityMap.cs`, `Art/UI/LevelMap/finish_gate.png`, `tools/make-level-map-art.py`, `tools/make-level-map-2d.py`, `tools/make-level-map-render.py`.

--- Trao đổi ---
## Trao đổi
2026-11-30 · Người làm → Claude · [HỎI]: (trong chat, kèm video) làm đẹp trang Chọn màn; nút giống nút ngoài trang chủ; sửa ô độ khó hóa bình thường khi vuốt.
2026-11-30 · Claude → Người làm · [BÁO]: đã sửa lỗi, dựng ba mẫu; chưa commit.
2026-11-30 23:58 · Người làm → Claude · [HỎI]: (trong chat, kèm hai ảnh tham khảo) cần mây, cảnh vật và công trình trên đỉnh.
2026-11-30 23:58 · Claude → Người làm · [BÁO]: dựng thử cảnh 3D từ khối phố của game (CityMap.cs) và lâu đài (tools/make-level-map-art.py); ảnh ở Logs/034-chon-man/the-gioi.png; chưa đưa vào game. Đã kiểm trong Play: chọn màn 1 rồi thắng thì đứng ở màn 2.
2026-12-01 00:09 · Người làm → Claude · [HỎI]: (trong chat, kèm ảnh) theo kiểu ảnh: đường dẫn lên mây (còn màn nữa), bỏ đích và tiêu đề; thử cả 2D và 3D.
2026-12-01 00:09 · Claude → Người làm · [BÁO]: dựng hai bản (Logs/034-chon-man/2d-3d.png): 2D vẽ bằng tools/make-level-map-2d.py, 3D bằng CityMap.cs; chưa đưa vào game, chờ chọn.
2026-12-01 00:18 · Người làm → Claude · [TRẢ LỜI]: (trong chat) chọn 2D; ít đồ, chia khu, cảnh nhân vật xe 2D (đua, lửa trại...), không dùng xe 3D.
2026-12-01 00:18 · Claude → Người làm · [BÁO]: vẽ lại bằng tools/make-level-map-2d.py, mười cảnh trong năm khu; ảnh Logs/034-chon-man/2d-canh.png; chờ duyệt để đưa vào game.
2026-12-01 01:29 · Người làm → Claude · [HỎI]: (trong chat) tạm bỏ việc vẽ bản đồ; đổi đích thành đám mây, dùng tạm.
2026-12-01 01:29 · Claude → Người làm · [BÁO]: đã thay đích bằng mây, bỏ tiêu đề; chưa commit.
