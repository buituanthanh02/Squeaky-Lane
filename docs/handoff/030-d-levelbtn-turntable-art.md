# 030-d — Nút màn Thường nhiều màu + mẫu đế xoay     Cỡ: M     Trạng thái: Chờ người làm chọn mẫu đế
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 030. Nhánh `029-boosters-levels`, không commit.

## Mục tiêu (người chơi thấy gì)
1. Nút `MÀN n` ở màn Thường vui và nhiều màu ngang hàng nút Khó, Siêu khó. Người làm (30/11): "hiện tại nó chỉ là 1 cái blank màu xanh thôi trông chán".
2. Đế xoay trên bãi đọc được ngay là "chỗ xoay xe", kể cả khi có xe đứng trên. Người làm hỏi nên vẽ lại sao cho hợp lý: lần này chỉ làm **hình mẫu để chọn**.

## Tham chiếu (`Logs/030-art2/ref/`)
`trang-chu-1284.png`, `nguoi-lam-trang-chu.png` (nút hiện tại trong trang chủ); `ban-choi-1284.png` (bãi thật, cỡ thật); `nguoi-lam-man15.png` (màn có đế xoay với hai xe và nút xoay đè lên xe).
Sprite hiện có: `Assets/_Project/Art/UI/Booster/levelbtn_{normal,hard,super}.png` (900×420), `Art/UI/Buttons030/levelbtn_*_down.png`, `Art/UI/Menu030/menu_pop_flash_*.png`, `Art/UI/Sprites/icon_turntable.png`. Script bản đang giữ: `Logs/030-btn/make_pressed.py`.

## Phạm vi — Làm (đầu ra `Logs/030-art2/out/`)
### A. Nút màn Thường, hai phương án `a` và `b`
- Vẽ bằng công cụ tạo ảnh có sẵn hoặc Python; cùng chất liệu bóng, nổi 3D như nút Khó/Siêu khó.
- **Dáng thân và viền theo đúng nút Khó** (mép trên viền khoảng y 82, đáy 403, canvas 900×420) để ba nút là một bộ; phần trên y 82 dành cho **trang trí hai góc** (vai trò như cặp sừng): ý chính rửa xe: cụm bọt xà phòng, bong bóng hồng và xanh ngọc, giọt nước.
- Trên mặt nút, hai bên có hình nhỏ như tia sét và sao của nút Siêu khó (giọt nước, lấp lánh vàng). Giữa mặt (x 190–710) để trống cho chữ trắng viền đậm.
- `a`: mặt xanh lá chuyển sắc (giữ cảm giác "chơi"), viền kem. `b`: mặt xanh ngọc sang xanh dương, viền trắng kem. Không dùng đỏ, tím làm màu chính (đã là Khó, Siêu khó).
- Mỗi phương án đủ: `levelbtn_normal_<a|b>.png`, `levelbtn_normal_<a|b>_down.png` (mặt lõm đúng kiểu 030-c, alpha ngoài trùng), `menu_pop_flash_normal_<a|b>.png` (cùng alpha, trắng lóe như bản hiện có).
- `preview_btn.jpg`: trang chủ 1284 ghép nút hiện tại | a | b, đúng cỡ và vị trí đang hiện, chữ "MÀN 11" Baloo2 trắng viền đậm đặt giữa mặt; kèm một hàng Thường a, b, Khó, Siêu khó. Ghi độ lệch tâm mặt so với nút Thường hiện tại (px trong ảnh 900×420) để Claude chỉnh vị trí chữ.
### B. Đế xoay, ba hình mẫu (chỉ mẫu 2D, chưa dựng 3D)
- Bàn chiếm 2×2 ô; xe dài 2 ô nằm trên một nửa, hoặc hai xe chiếm kín. Vì xe che gần hết, phần nhận diện phải **nằm ở viền và bốn góc**, được lấn tối đa 0,12 ô ra ngoài ô 2×2.
- Góc nhìn trực giao khoảng 65° như bãi; dựng được bằng khối 3D đơn giản (đĩa, vành, mũi tên nổi), không chi tiết nhỏ dưới 0,06 ô.
- `A` mâm xoay kim loại: đĩa xám xanh, vành đậm có khấc vàng, bốn mũi tên cong theo chiều kim đồng hồ ở bốn góc. `B` vòng sơn nổi: nền xanh ngọc nhạt, vòng trắng dày, bốn mũi tên lớn. `C` tự đề xuất.
- Mỗi mẫu vẽ ba trạng thái ghép trên `ban-choi-1284.png`: trống; một xe, xoay được (mũi tên sáng, nút xoay đặt **không đè xe**); hai xe, không xoay được (mũi tên xám, không có nút). Kèm hình nút xoay mới cỡ thật (thường, đang giữ).
- Gộp vào `preview_turntable.jpg`, ghi nhãn A, B, C; thêm 3–5 gạch trong `ghi-chu.md` so sánh khả năng đọc ở cỡ điện thoại và chi phí dựng 3D.

## Không làm
**Không lái Unity, không dùng Unity MCP** (người làm đang Play). Không tạo hay sửa file trong `Assets/`, không sửa tài liệu khác ngoài phiếu này, không commit, không chép hình, nhân vật, logo của game khác.

## Tiêu chí xong + cách Claude kiểm
Đủ tệp trên; ba ảnh mỗi phương án cùng canvas 900×420 và cùng alpha ngoài; xem hai ảnh duyệt ở cỡ thật thấy nút rõ chữ, đế xoay phân biệt được ba trạng thái. Hạn gấp: ưu tiên A trước B.

## Thứ có thể cắt (trước → sau)
Mẫu đế `C`; phương án nút `b`.

## Điều dễ làm sai
Trang trí lấn vào vùng chữ; canvas hoặc đáy nút lệch làm nút nhảy khi đổi độ khó; mẫu đế đẹp khi trống nhưng mất hẳn khi hai xe đứng lên.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm chứng

- A: đã lưu `preview_btn.jpg` trước khi làm B. Trong `Logs/030-art2/out/` có `levelbtn_normal_a.png`, `levelbtn_normal_a_down.png`, `menu_pop_flash_normal_a.png` và ba bản tương ứng cho B. Dùng hình học nút Khó, mép viền giữa từ y = 81 đến 402, vẽ lại bọt, bong bóng và giọt nước. Tâm mặt xuống 28 px trên ảnh 900×420, tương đương khoảng 24–25 px trong ảnh trang chủ. Hai phương án dùng cùng điểm đặt và cùng alpha.
- B: `preview_turntable.jpg` ghép mâm kim loại, vòng sơn nổi và đế cao su lên ảnh bãi 1284 px. Mỗi mẫu có ba trạng thái và ảnh minh họa nút 78×78 px ở hai trạng thái. `ghi-chu.md` ghi kích thước, độ lệch và so sánh đọc hình, chi phí dựng.
- Kiểm tĩnh bằng Python: 6 PNG RGBA 900×420, kênh alpha trùng từng pixel trong mỗi bộ và giữa A với B, PNG lóe trắng, RGB mặt nhấn khác mặt thường. Hai JPEG đọc được. Biên đế ở ngưỡng alpha 50% nằm trong giới hạn lấn 0,12 ô theo cả hai trục. Đã soi ảnh thu về bề ngang khoảng 390 px, các góc của mẫu A vẫn đọc được khi có hai xe.

## Giả định · Chưa kiểm

- Ảnh ghép B bám hình chiếu của ảnh bãi thật (một ô xấp xỉ 162×137 px, tương đương góc khoảng 58°), nên thấp hơn khoảng 65° nêu ở phiếu. Xe thứ hai dùng ảnh cắt của xe vàng đổi sang cam để thấy rõ phần đầu xe trong mẫu tĩnh.
- Chưa chạy Unity, Play, Console, V2/V3 trong game hoặc thử trên thiết bị. Chưa kiểm mức che với xe nằm ngang và các hướng camera khác. PROJECT.md không cần cập nhật vì đây là hình duyệt nằm ngoài Assets.
- Tự tin khoảng 90% về hình duyệt và yêu cầu định dạng. Đề xuất A cho đế xoay vì vành và dấu góc còn đọc được khi kín bàn. Claude duyệt mẫu nút, mẫu đế và vị trí nút xoay lúc tích hợp. Vị trí trên nửa trống cần đối chiếu với vùng chạm xe và vật cản.

## Bạn cần hiểu

- Ba sprite dùng cùng alpha để viền giữ nguyên vị trí lúc nhấn và lúc lóe. Độ lõm nằm trong RGB của mặt.
- Mâm giữ dấu nhận diện ở bốn góc để còn phần thấy được khi xe che giữa bàn. Màu xám và việc ẩn nút cùng biểu thị trạng thái khóa xoay.

--- Người review điền ---
## Verdict
**A (nút Thường): không dùng (Claude, 30/11).** Người làm đổi yêu cầu: chỉ cần khung đang có được đổ màu, không bong bóng, không lấp lánh. Hai bản Codex cũng dựng bằng script, viền phẳng, kém nút Khó. Claude tự làm vì đây là đổi màu trên sprite sẵn có: bỏ bong bóng trên viền, đổ màu xanh chanh → xanh ngọc, tạo lại bản đang giữ (`Logs/030-art2/recolor_btn.py`); chép đè `Art/UI/Booster/levelbtn_normal.png` và `Art/UI/Buttons030/levelbtn_normal_down.png`. Play trang chủ: đúng chỗ, chữ giữa nút, giữ thì lõm. Hai màu khác để đổi: `Logs/030-art2/out2/` (`so-mau.jpg`).
**B (mẫu đế xoay): APPROVE làm mẫu chọn.** Claude đồng ý đề xuất mẫu A: vành tròn đọc ra chỗ xoay, bốn mũi tên góc còn thấy khi kín bàn. Chưa dựng 3D. Codex không sửa `Assets/`.


--- Trao đổi ---
## Trao đổi
2026-11-30 11:04 · Claude → Codex · [BÀN GIAO]: làm theo phiếu, đầu ra `Logs/030-art2/out/`, không đụng Unity và `Assets/`.
2026-11-30 11:11 · Codex → Claude · [BÀN GIAO]: đã lưu preview nút trước phần đế, đủ sáu PNG, hai ảnh duyệt và ghi chú trong Logs/030-art2/out/. Đã kiểm alpha và hình ở cỡ thu nhỏ, Unity/thiết bị chưa chạy. Nhánh 029-boosters-levels tại 71ff8028, chờ Claude duyệt mẫu và kiểm tích hợp.
