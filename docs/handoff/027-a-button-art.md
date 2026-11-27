# 027-a — Bộ nút đồng bộ, nút X, công tắc Âm thanh/Rung — BẢN NHÁP ĐỂ DUYỆT     Cỡ: S     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 027 (việc chính), 024-a (khung xanh viền kem). Nhánh `027-buttons-pause-undo`.

## Mục tiêu (người chơi thấy gì)
Mọi nút chữ cùng một hình, cùng viền kem, có bóng, 3D mờ; mọi hộp đóng bằng cùng một X đỏ; công tắc Âm thanh/Rung hợp khung xanh viền kem, bật và tắt nhìn ra ngay.

## Tham chiếu phong cách (chỉ để xem màu và chất liệu)
`Assets/_Project/Art/UI/Frames/panel_blue.png`, `panel_inset.png`, `panel_header.png`: viền kem `#FFF9E4` → `#E9C289` ở mép trên, mép dưới nâu cam `#C68147`, viền ngoài nâu `#693D2F`, thân `#1A6CFF`, ô lõm `#1257D8`.
**Cấm** mở, tham chiếu hay chép file trong `Art/UI/AssetCar`. Không lấy hình từ game khác.

## Phạm vi — Làm
Một script Pillow **`tools/make-button-art.py`** (vẽ lớn ×4 rồi thu, chạy lại cho cùng byte, không dùng ImageGen, không thư viện mới). Mặc định ghi vào `Logs/027-art/`; có tham số `--out <thư mục>` để Claude xuất vào `Assets/` sau khi người làm duyệt (bạn **không** chạy vào `Assets/`).

Chất liệu chung: đồ chơi **mờ lì**, chuyển sáng êm từ trên xuống đậm ở đáy, tối đa một mảng sáng mềm rộng và mờ. **Không** vệt trắng gắt, không bóng gương. Sáng từ trên. Bóng đổ mềm vẽ sẵn trong ảnh.

### 1. Nút chữ 9 mảnh — `btn_green.png`, `btn_red.png`, `btn_orange.png`, `btn_blue.png`
- Ảnh **384×320** RGBA. Lề trong suốt cho bóng: trái/phải 16, trên 8, dưới 32 px → thân nút 352×280.
- Một hình duy nhất cho cả bốn màu (alpha **giống hệt nhau**): chữ nhật bo góc (bán kính ngoài khoảng 80 px, **không phải viên thuốc**), viền ngoài nâu sẫm ~5 px, **viền kem** dày ~16 px (sáng trên, ngả cam nâu ở đáy như khung hộp), lòng nút màu có gờ đáy đậm hơn ~18 px tạo khối, đường phân cách mảnh giữa viền kem và lòng.
- Màu lòng (trên → dưới): xanh lá `#72DA35` → `#36A818`; đỏ `#FF5C50` → `#D6252C`; cam `#FFA22C` → `#EE6410`; xanh dương `#45C6FF` → `#0F86DE` (phải tách được khỏi thân hộp `#1A6CFF`). Gờ đáy: đậm hơn màu dưới khoảng 30%.
- Biên 9 mảnh Unity (trái, dưới, phải, trên) = **(112, 128, 112, 104)** px. Dải giữa theo chiều ngang phải đồng nhất từng hàng (kéo giãn không lộ vệt); chuyển màu dọc phải liền mạch qua ranh giới 9 mảnh, không có mảng sáng nằm vắt qua ranh giới.
- Dùng trong game ở `pixelsPerUnitMultiplier = 2` (1 đơn vị = 2 px), nút rộng 520–741, thân cao 130–220 đơn vị. Chữ trắng viền tím sẫm đặt giữa **thân**.

### 2. Nút đóng — `btn_close.png` 192×192
X đỏ: nút tròn-vuông (bo lớn), cùng viền kem, cùng bóng, lòng đỏ như nút đỏ, chữ X trắng kem mập bo đầu có bóng ngắn. Đọc rõ khi thu còn 96 px.

### 3. Icon Hoàn tác — `icon_undo.png` 256×256, nền trong suốt
Mũi tên vòng **ngược chiều kim đồng hồ** (đầu mũi tên bên trái, đúng nghĩa "lùi lại"), nét rất mập, vàng kem, viền nâu sẫm, bóng ngắn. Đặt trên ô vuông xanh đậm, đọc rõ khi thu còn 100 px.

### 4. Công tắc — hai phương án để người làm chọn, dùng chung icon
- Icon `ic_sound.png`, `ic_vibrate.png` (192×192, trắng kem viền sẫm) và bản tắt `ic_sound_off.png`, `ic_vibrate_off.png` (xám xanh, **có gạch chéo đỏ**).
- **Phương án A, ô vuông:** `toggle_tile_on.png`, `toggle_tile_off.png` (288×288, cùng alpha): viền kem và bóng như nút; BẬT lòng xanh lá của nút xanh; TẮT lòng xám xanh chìm `#7D8FBE` → `#566694`. Không chứa icon.
- **Phương án B, thanh gạt:** `switch_on.png`, `switch_off.png` (320×160, cùng alpha ngoài): rãnh viền kem; BẬT rãnh xanh lá, núm kem bên **phải**; TẮT rãnh xám xanh, núm bên **trái**. Không chữ.
- Không dùng màu nâu hay viền vàng đậm cho công tắc.

### 5. Ảnh xem trước (chỉ để duyệt)
`preview_buttons.png`: nền `#1A6CFF`, bốn nút kéo giãn 9 mảnh đúng cỡ dùng thật ở 2 px/đơn vị (thân 734×130, 520×148, 620×220), chữ mẫu tiếng Việt bằng font Baloo2 trong `Art/UI/Fonts` (Tiếp tục, Chơi lại, Chọn màn, MÀN 5), nút X, icon Hoàn tác trên ô xanh đậm.
`preview_toggles.png`: hai phương án A và B đặt trong ô lõm `#1257D8`, mỗi phương án một cái BẬT và một cái TẮT, chú thích "Âm thanh", "Rung" cỡ tương đương 48 đơn vị; chừa lề để **không phần nào chạm mép ô lõm**.

## Không làm
Không lái Unity (người làm đang dùng Editor), không tạo/sửa file trong `Assets/`, không sửa code C#, tài liệu khác, không commit.

## Tiêu chí xong
Đủ tệp đúng cỡ trong `Logs/027-art/`; bốn nút cùng alpha; kéo giãn 9 mảnh không lộ đường nối; script chạy hai lần cho cùng byte. Cách Claude kiểm: soi preview, so SHA-256, ghép thử trong Play bằng sprite tạo trong bộ nhớ.

## Thứ có thể cắt
Phương án B (thanh gạt); icon Hoàn tác.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm chứng

- Thêm `tools/make-button-art.py`. Pillow vẽ sprite ở ×4 rồi thu Lanczos. Xuất 14 sprite RGBA vào `Logs/027-art/`: bốn nút chữ, nút X, Hoàn tác, bốn icon âm/rung, hai ô vuông và hai thanh gạt.
- Hai ảnh duyệt `Logs/027-art/preview_buttons.png` và `Logs/027-art/preview_toggles.png` dùng Baloo2 ExtraBold. `--out` đổi thư mục xuất 14 sprite, còn hai ảnh duyệt luôn ở `Logs/027-art/`.
- [Đã kiểm ngoài Unity] 16 PNG đúng tên, kích thước và chế độ màu. Bốn nút chữ cùng alpha từng pixel. Hai cặp ô vuông và thanh gạt bật/tắt cũng cùng alpha từng pixel. SHA-256 của 16/16 PNG trùng qua hai lượt, 14/14 sprite xuất qua `--out` trùng bản mặc định.
- [Đã kiểm ngoài Unity] 12 phối hợp màu/cỡ theo ba kích thước trong phiếu qua phép kiểm 9 mảnh. Các cột sát hai ranh giới trái/phải trùng RGBA. Tại tâm nút, hai ranh giới trên/dưới chênh tối đa 1/255 mỗi kênh. Soi cả hai preview, nút X ở 96 px và icon Hoàn tác ở 100 px.
- Tệp repo thêm là script và phiếu này. PNG nằm trong `Logs/` được Git bỏ qua. Bản nháp chưa thay đổi nội dung đã tích hợp trong game, nên `PROJECT.md` vẫn đúng.

## Giả định · Chưa kiểm

- Cỡ 734×130, 520×148 và 620×220 trong ảnh duyệt là cỡ thân. Khung ảnh ghép tại 2 px/đơn vị cộng riêng 32 px ngang và 40 px dọc cho lề bóng. Công tắc dùng viền ngoài tím sẫm và kem dịu ở đáy để giữ chất liệu chung.
- Tự tin khoảng 95% với bản nháp PNG. Unity Sprite Import, Game view và Play chưa chạy. Claude kiểm phép ghép `Image.Type.Sliced` ở hệ số 2 trong Play và trình hai mẫu công tắc để người làm chọn trước khi xuất sprite vào `Assets/`.

## Bạn cần hiểu

- Bốn nút chữ đổi màu bằng gradient theo hàng, chung hình và lề bóng. Dải giữa đồng màu theo chiều ngang để khi kéo rộng, phần giữa nối liền với góc bo.
- Kích thước RectTransform của ảnh tính cả lề bóng. Ở hệ số 2, biên sprite `(112, 128, 112, 104)` cố định ở `(56, 64, 56, 52)` đơn vị nếu sprite và canvas cùng PPU.

--- Người review điền ---

## Verdict (Claude, 27/11): APPROVE bản nháp, chờ người làm duyệt
Xem mục Verdict của `027-buttons-pause-undo.md`.

## Trao đổi
2026-11-27 · Claude → Codex · [BÀN GIAO]: nhánh `027-buttons-pause-undo`. Chỉ vẽ bản nháp bằng script vào `Logs/027-art/`; không đụng Unity và `Assets/`.
2026-11-27 16:36 · Codex → Claude · [BÀN GIAO]: xong 14 sprite + 2 preview. Đã kiểm SHA-256, cỡ, alpha và ghép 9 mảnh ngoài Unity. Nhánh `027-buttons-pause-undo`, HEAD `6f87611`, thay đổi chưa commit. Chờ Claude kiểm trong Play và người làm chọn mẫu công tắc.
