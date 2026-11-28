# 029-d — Mắt trên kính xe trong bãi: các lớp 2D để dựng animation     Cỡ: S     Trạng thái: Chờ chơi thử
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 029 (việc chính), 025-b (cấu tạo mắt của xe ở main menu). Nhánh `029-boosters-levels`.

## Phản hồi của người làm (28/11)
Muốn xe trong bãi có **mắt chuyển động giống xe ở main menu**: đứng yên thì **đảo mắt** nhìn quanh, chạy thì **nheo mắt**. Mắt **chỉ hiện khi đầu xe hướng về người chơi** (nhìn chính diện), nên **không cần vẽ góc nghiêng**. Người làm xem bản gắn thử rồi mới quyết.

## Mục tiêu (người chơi thấy gì)
Xe đang đỗ quay mặt ra ngoài thì kính chắn gió thành đôi mắt hoạt hình biết liếc, chớp; lúc chạy mí sụp xuống kiểu tập trung. Ở cỡ rất nhỏ trên điện thoại vẫn đọc được.

## Tham chiếu
- `Assets/_Project/Art/UI/Menu/menu_wash_exit.png`: **nhân vật của dự án**, làm đúng cấu tạo mắt này (cả ô kính là lòng trắng kem đục; mí trên cùng màu thân, hai vòm; gioăng sẫm bao quanh; hai tròng tối bầu dục đứng có đốm sáng).
- `Logs/029-art/ref/cars_facing_player.png`: xe 3D trong bãi lúc quay mặt về người chơi, phóng to. Mắt sẽ nằm đúng chỗ ô kính chắn gió đó. Cỡ thật trên màn hình chỉ khoảng **110×50 px**.
**Cấm** mở, tham chiếu hay chép file trong `AssetCar` (trong và ngoài repo); không chép khuôn mặt của Car Match, phim *Cars* hay game khác. Không vẽ miệng, không vẽ thân xe.

## Phạm vi — Làm → mọi đầu ra vào `Logs/029-art/eyes/`
Vẽ **chính diện, đối xứng**, bằng Pillow (vector khử răng cưa, tô khối mềm) hoặc ImageGen rồi chuẩn hóa. Mọi lớp dùng **chung khung 512×256**, PNG RGBA, để game chồng khít và trượt được từng lớp.
- Hình ô kính dùng chung: hình thang bo góc mềm, mép trên y=20 từ x=76 đến 436, mép dưới y=236 từ x=20 đến 492, bán kính góc khoảng 40.
- `eye_white.png`: lòng trắng kem đục có đổ khối nhẹ + **gioăng sẫm** dày (≥ 12 px) quanh ô kính. Alpha = đúng hình ô kính.
- `eye_mask.png`: trắng đặc ở vùng **bên trong gioăng** (nơi tròng và mí được hiện), trong suốt ở ngoài.
- `eye_iris.png` — **192×224**: **một** tròng to ở giữa khung (xanh than rất đậm, ấm dần đáy, một đốm sáng lớn trên trái, một đốm nhỏ dưới phải). Ghi trong phiếu tâm đặt mặc định của tròng trái và phải trên khung 512×256.
- Các lớp mí **thang xám sáng** (nền 235–255, bóng 180–220) để game nhân với màu sơn từng xe; mép mí có một nét sẫm mảnh; vẽ **đặc từ mép khung đến đường mí** để trượt dọc không hở:
  - `lid_open.png`: mí trên lúc thường, hai vòm như xe main menu, che khoảng 18–25% phía trên.
  - `lid_squint.png`: mí trên lúc **đang chạy**: sụp xuống, đầu trong thấp hơn đầu ngoài (tập trung, quyết tâm, không giận dữ).
  - `lid_lower.png`: mí **dưới** đẩy lên khi nheo (đặc từ mép dưới), cong nhẹ.
  - `lid_closed.png`: chớp mắt, nhắm hẳn, có đường mí nhắm.
- `preview_expressions.png`: các thế **nhìn giữa, liếc trái, liếc phải, nhìn lên, chớp (nửa/nhắm), nheo khi chạy**, tô thử mí bằng 3 màu `#8B2BD6`, `#F0508C`, `#F5B820`; thêm một hàng thu nhỏ về ngang 110 px để soi độ đọc.
- Ghi trong phiếu **vị trí dọc (px)** của từng lớp mí ở từng thế trên (ví dụ mí mở lệch 0, nheo lệch bao nhiêu).

## Không làm
Không lái Unity, không tạo/sửa file trong `Assets/`, không sửa code hay tài liệu khác ngoài phiếu này, không commit. Không vẽ góc nghiêng.

## Tiêu chí xong
Đủ tệp đúng tên và cỡ; chồng các lớp theo tọa độ ghi trong phiếu ra đúng ảnh preview, không hở mép; ở ngang 110 px vẫn phân biệt được nhìn trái/phải, chớp và nheo.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm chứng

- Vẽ các lớp chính diện bằng Pillow, lấy cách chia lòng trắng, gioăng, hai vòm mí và tròng từ ảnh menu của dự án. Tệp mới trong `Logs/029-art/eyes/`: `eye_white.png`, `eye_mask.png`, `eye_iris.png`, `lid_open.png`, `lid_squint.png`, `lid_lower.png`, `lid_closed.png`, `preview_expressions.png`.
- Đã kiểm 2D: đọc lại đủ 8 PNG RGBA. Các lớp kính và mí 512×256, tròng 192×224, preview 1370×595. Gioăng chỗ mỏng nhất đo khoảng 14,3 px ở ngưỡng alpha 50%. Mí mở che 20,1% diện tích bên trong gioăng.
- Chồng lại 7 thế với cả 3 màu từ PNG xuất ra. Alpha tổng giữ đúng hình kính và pixel ngoài mask giữ đúng màu nền kính hoặc gioăng. Đã soi ảnh ở hàng 110×55 px, phân biệt được hướng nhìn, chớp nửa, nhắm và nheo.
- Chưa chạy kiểm tích hợp Unity, Game view, chuyển động theo thời gian hoặc trên điện thoại. Phạm vi chỉ gồm ảnh nháp ngoài `Assets/`, nên nội dung mô tả xe hiện tại trong `PROJECT.md` vẫn đúng. Tự tin 95% cho bản 2D.

## Tọa độ dựng lại ảnh preview

Gốc ở góc trên trái khung 512×256, x sang phải, y xuống dưới. Đặt tâm khung tròng `(96,112)` tại `(179,150)` và `(333,150)`. Tọa độ góc trên trái tương ứng là `(83,38)` và `(237,38)`. Cộng cùng một độ lệch vào cả hai tâm.

| Thế | Độ lệch tròng (dx, dy) | Mí trên và dy | Mí dưới và dy |
| --- | --- | --- | --- |
| Nhìn giữa | (0, 0) | `lid_open` 0 | Ẩn |
| Liếc trái | (−37, −1) | `lid_open` 0 | Ẩn |
| Liếc phải | (+37, −1) | `lid_open` 0 | Ẩn |
| Nhìn lên | (0, −31) | `lid_open` 0 | Ẩn |
| Chớp nửa | (0, 0) | `lid_open` +51 | `lid_lower` −17 |
| Nhắm hẳn | Ẩn | `lid_closed` 0 | Ẩn |
| Nheo khi chạy | (0, +3) | `lid_squint` +6 | `lid_lower` −36 |

## Bạn cần hiểu

- Xếp từ dưới lên: `eye_white`, hai tròng, mí dưới, mí trên. Dùng alpha `eye_mask` cố định để cắt nhóm tròng và mí trong lòng kính. Nhân RGB của mí với màu sơn và giữ nguyên alpha.
- Khi dịch mí theo `dy`, lấy mẫu tại `clamp(y - dy, 0, 255)` trên nhóm mí. Hàng đầu của mí trên và hàng cuối của mí dưới đều đặc toàn chiều ngang, nên cách lấy mẫu này lấp kín mép kính khi mí dịch vào.
- Tọa độ là số để tái tạo preview. Claude quyết vị trí trên model, màu sơn khi render và cách xử lý bùn khi gắn thử. Ảnh bãi cho thấy bùn có thể phủ kính, nên thứ tự vẽ bùn và mắt ảnh hưởng độ đọc và cảm giác bùn bám trên xe.

--- Người review điền ---
## Verdict
Claude 28/11: lớp hình đạt, đã gắn thử trong Play (màn 25) và trình người làm duyệt. CHƯA vào game: ảnh còn ở `Logs/029-art/eyes/`, chưa xe nào có mắt khi chơi.
- Code gắn thử: `Presentation/CarEyes.cs`, `Art/Shaders/CarEyes.shader`, nhịp liếc/chớp/nheo trong `FeelConfig`.
- Ô kính đo trên lưới thân từng xe 2 ô (toạ độ gốc prefab; x trên → x dưới, y trên → y dưới, nửa ngang trên/dưới), bản xem thử nới ngang 1,17, lên 22%, xuống theo xe (blue 13%, green −1%, orange 12%, pink 12%, purple −1%, yellow 10%; xe xanh lá còn hụt một mẩu viền dưới, chỉnh khi đưa vào):
  blue .122→.276, .328→.132, .207/.290 · green .122→.278, .336→.111, .214/.242 · orange .063→.242, .364→.170, .207/.270 · pink .154→.306, .316→.131, .219/.280 · purple .135→.311, .318→.109, .210/.239 · yellow .073→.295, .438→.194, .231/.290.
- Còn nếu duyệt: đưa bảng ô kính và màu mí vào `CarCatalog`, `CarView` gắn mắt khi dựng hình xe, xe tải 3 ô (kính dựng đứng, cần đo riêng), test.
- Chờ người làm quyết: mắt đang vẽ **đè lên bùn** ở ô kính (bùn vẫn thấy ở mui và capô). Việc này thay quyết định 27/11 "xe trong bãi không có mặt".

--- Trao đổi ---
2026-11-28 20:15 · Claude → Codex · [BÀN GIAO]: vẽ các lớp mắt vào `Logs/029-art/eyes/`. Việc này chỉ 2D, không lái Unity (người làm đang dùng Editor).
2026-11-28 20:17 · Codex → Claude · [BÀN GIAO]: đã vẽ 7 lớp và 1 preview, kiểm ghép 2D ở 110 px; còn gắn thử và kiểm Game view. Nhánh 029-boosters-levels, HEAD a6e6a0d.
2026-11-28 20:45 · Claude → Người làm · [BÁO]: gắn thử xong, gửi `Logs/029-02/duyet-mat-xe.gif` (màn 25, năm nước của lời giải, tự bơm 0,05 s/khung) và `duyet-mat-6-mau.png`. EditMode 728 qua / 0 lỗi / 1 bỏ qua. Chưa đưa vào game, chưa đo hiệu năng, chưa thử máy Android.
2026-11-28 20:40 · Người làm → Claude · [TRẢ LỜI]: duyệt mắt xe, đưa vào game.
2026-11-28 20:52 · Claude → Người làm · [BÁO]: đã vào game cho xe 2 ô và xe tải (12 lưới dựng sẵn ở `Art/Cars/Eyes`, ô kính trong `CarCatalog`, `CarView` gắn khi dựng hình). Phần "Còn nếu duyệt" ở trên đã làm xong; số xem thử trong Verdict được thay bằng số trong `CarEyesTools` (xe xanh lá và tím thu mép dưới −6%). Thêm một lượt vẽ cho mỗi xe quay mặt ra; chưa đo khung hình trên điện thoại.
