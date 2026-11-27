# 025-a — Xe có mắt trên kính (menu) và hình thua dựng 3D — BẢN NHÁP ĐỂ DUYỆT     Cỡ: S–M     Trạng thái: Xong
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 021-b (tranh menu), 024-a (xe khóc vẽ bằng Pillow, người làm chê phẳng như vẽ giấy). Nhánh `025-car-faces`.

## Quyết định mới của người làm (27/11)
**Được vẽ mặt lên kính xe** ở tranh minh họa (thay quy tắc "không vẽ mặt lên kính"). Cảm hứng: xe hoạt hình 3D có **hai mắt to nằm trên kính chắn gió**, miệng ở cản trước/lưới tản nhiệt, thân bóng, bánh mập.

## Mục tiêu (nhìn từ người chơi)
Chiếc xe hồng của game **có hồn**: vui ở main menu, buồn khóc khi kẹt xe; trông là hình **dựng 3D** có khối, bóng đổ, ánh sáng, cùng chất với tranh menu.

## Phạm vi — Làm
Dùng **công cụ tạo ảnh có sẵn trong phiên Codex (ImageGen)** như phiếu 021-b (không dịch vụ ngoài trả phí, không dùng key của người làm). **Không** vẽ bằng Pillow (chỉ được dùng Pillow để đổi cỡ, tách nền, ghép ảnh xem thử).
Mọi đầu ra vào **`Logs/025-art/`** (bản nháp). **Không** tạo hay sửa file nào trong `Assets/`.

| Tệp | Nội dung | Cỡ |
|---|---|---|
| `menu_face_A.png` | **Chỉnh sửa** `Assets/_Project/Art/UI/Menu/menu_wash_exit.png` (bản không mặt): thêm **mắt to trên kính chắn gió** (có tròng, đốm sáng, mí mắt tạo bởi viền nóc) và miệng cười tươi ở cản trước. Đèn pha vẫn là đèn pha. Giữ nguyên bố cục, vị trí xe, trạm rửa, trời, sân | 1080×1920 |
| `menu_face_B.png` | Như A, biểu cảm khác: nháy một mắt, cười há miệng phấn khích | 1080×1920 |
| `car_cry_A.png` | **Cùng nhân vật xe** đó đang buồn khóc: mắt trên kính ngấn nước, lông mày chùng, miệng mếu ở cản trước, giọt nước mắt to, vũng nước nhỏ, vài vệt bùn, thân xệ nhẹ. Nhìn ba phần tư từ trước, ánh sáng mềm, **bóng tiếp đất**. Nền **trong suốt** (đặt lên hộp xanh `#1257D8`), không lấy trạm rửa làm nền | 1280×880 |
| `car_cry_B.png` | Như A, khóc òa hơn (miệng há, nước mắt tuôn hai dòng) | 1280×880 |
| `heart_broken_3d.png` | tim đỏ bóng khối 3D nứt đôi, chữ **-1** trắng nổi đúng nét, có bóng; nền trong suốt | 720×640 |
| `preview.png` | một bảng ghép: hai tranh menu cạnh nhau; hai xe khóc và tim trên nền `#1257D8`; ghi nhãn A/B | tự chọn |

Nếu ImageGen không xuất được nền trong suốt: tạo trên nền phẳng một màu tương phản rồi tách bằng Python, **soi viền** để không còn quầng màu nền.

### Cấm
Không mở, đưa làm ảnh tham chiếu, chép hay phỏng theo file trong `AssetCar` (trong và ngoài repo). **Thiết kế nhân vật riêng**: không dùng nhân vật, khuôn mặt, màu sơn, logo hay bố cục của Car Match, phim *Cars* hay game/phim khác. Không chữ (trừ `-1`), không UI, không viền khung.

## Không làm
Không lái Unity, không sửa code/scene/prefab/config/tài liệu khác, không commit.

## Tiêu chí xong
Đủ 6 tệp đúng cỡ; mắt nằm trên kính ở mọi hình xe; tranh menu A/B giữ khung như bản gốc (xe và vòm trong 90% bề ngang, vùng trên 30% và dưới 32% vẫn trống); xe khóc đọc rõ khi thu còn ~420 px ngang; nền trong suốt sạch. Ghi prompt đã dùng.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm chứng
- Dùng ImageGen có sẵn để tạo năm ảnh. Menu A mở cả hai mắt và cười, menu B nháy mắt và cười há miệng. Hai ảnh dùng `menu_wash_exit.png` làm đích chỉnh sửa. Căn lại rồi ghép riêng vùng kính và cản trước vào tranh gốc để giữ bố cục.
- Hai xe khóc dùng cùng tranh menu gốc và mô tả mắt xanh làm tham chiếu. A mếu với giọt lớn, B khóc òa thành hai dòng. Dùng alpha của ImageGen, dọn đốm alpha thấp và chừa lề trong suốt khi đổi cỡ. Bảng ghép dùng nền hộp thoại `#1257D8`.
- Tệp giao trong `Logs/025-art/`: `menu_face_A.png`, `menu_face_B.png` (1080×1920), `car_cry_A.png`, `car_cry_B.png` (1280×880), `heart_broken_3d.png` (720×640), `preview.png` (1372×930). Thư mục này bị Git bỏ qua. Phiếu là tệp bàn giao trong repo.
- Đã kiểm 6/6 PNG đọc được, đúng kích thước, ba ảnh cắt nền có alpha và lề trong suốt. Đối chiếu pixel xác nhận phần chỉnh sửa menu chỉ nằm ở vùng mặt, trong khoảng y=878–1230; vòm và các khoảng trống trên 30% / dưới 32% giữ theo bản gốc. Đã soi bảng ghép, hai xe khóc đọc rõ ở khung ảnh ngang 420 px và chữ “-1” đúng nét.
- Phạm vi là bản nháp ngoài Unity nên thông tin tích hợp trong `PROJECT.md` vẫn áp dụng. Các thay đổi có sẵn ở `PROJECT.md` thuộc phiên của Claude.

## Giả định · Chưa kiểm · Quyết định còn mở
- Tự đánh giá khoảng 90% cho bản nháp. Xe khóc được dựng lại từ ảnh tham chiếu nên chi tiết kính và tỷ lệ xe có sai khác nhẹ giữa hai biểu cảm. Xe khóc A thiếu cần gạt kính thấy rõ trên menu và bản B.
- Unity import, Console, Game view và Play trên thiết bị chưa chạy. Claude và người làm duyệt biểu cảm và độ vừa trong khung hộp thoại trước khi tích hợp. Mình nghiêng về menu A và xe khóc A để cảm xúc dễ đọc mà dịu hơn.
- Điểm cần xem khi duyệt là vũng và bóng trong bản B trải rộng hơn A. Cần soi khoảng trống dưới hình ở kích thước hộp thoại thực tế.

## Bạn cần hiểu
- Ghép cục bộ giúp giữ vị trí tranh nền khi đổi biểu cảm. Alpha giữ bóng mềm và cho màu xanh hộp thoại hiện xuyên qua mép trong suốt.
- Bảng ghép là bằng chứng ở cỡ thu nhỏ ngoài game. Vị trí, cỡ hiển thị và cách Unity nén sprite cần kiểm trong giao diện thật.

## Prompt ImageGen đã dùng
- `menu_face_A.png` — Use case: precise-object-edit. Edit the supplied vertical 9:16 game menu illustration. Match the original full canvas and pixel alignment, the exact position, perspective and proportions of the pink compact hatchback, cream roof and wheel hubs, rubber wheels, mirrors, both headlamps, wash tunnel and backdrop. The top 30% and bottom 32% remain clear. Add only two convincing animated eyes inside the existing blue front windshield with rich blue irises, pupils, catchlights and upper lids implied by the roof. Keep side windows and wipers. Integrate the expression into the original glossy 3D rendering and daylight. The mouth belongs inside the front bumper grille, keeping its grey surround. No text, logos, extra objects or UI. Both eyes open, endearing bright gaze. The mouth is a wide cheerful smile.
- `menu_face_B.png` — Use case: precise-object-edit. Edit the supplied vertical 9:16 game menu illustration. Match the original full canvas and pixel alignment, the exact position, perspective and proportions of the pink compact hatchback, cream roof and wheel hubs, rubber wheels, mirrors, both headlamps, wash tunnel and backdrop. The top 30% and bottom 32% remain clear. Add only two convincing animated eyes inside the existing blue front windshield with rich blue irises, pupils, catchlights and upper lids implied by the roof. Keep side windows and wipers. Integrate the expression into the original glossy 3D rendering and daylight. The mouth belongs inside the front bumper grille, keeping its grey surround. No text, logos, extra objects or UI. One eye closes in a clear playful wink. The other remains wide open. Mouth wide open in an excited laugh.
- `car_cry_A.png` — Use case: stylized-concept. The supplied image is a character design reference only. Create an isolated glossy 3D render of that same original compact rose-pink four-door hatchback with a cream cap roof, cream wheel hubs, thick rubber tires, pink mirrors, two rounded rectangular headlamps and grey front bumper, framed three-quarters from the front with nose facing right. In the existing blue windshield place two large eyes with blue irises and catchlights, and sad sloping eyebrows. The mouth belongs in the grey front bumper grille, never in the windshield. Parked and slightly slumped with a few small mud marks, clear expressive tears, a small low puddle, grounded tire contact shadow, soft studio lighting. Wide 16:11 canvas, full vehicle occupies ~86% width, no cropping, transparent background including around the soft shadow. No stage, station, text, logo, frame or UI. Quiet crying: watery eyes, two oversized falling teardrops and a readable closed trembling frown.
- `car_cry_B.png` — Use case: stylized-concept. The supplied image is a character design reference only. Create an isolated glossy 3D render of that same original compact rose-pink four-door hatchback with a cream cap roof, cream wheel hubs, thick rubber tires, pink mirrors, two rounded rectangular headlamps and grey front bumper, framed three-quarters from the front with nose facing right. In the existing blue windshield place two large eyes with blue irises and catchlights, and sad sloping eyebrows. The mouth belongs in the grey front bumper grille, never in the windshield. Parked and slightly slumped with a few small mud marks, clear expressive tears, a small low puddle, grounded tire contact shadow, soft studio lighting. Wide 16:11 canvas, full vehicle occupies ~86% width, no cropping, transparent background including around the soft shadow. No stage, station, text, logo, frame or UI. Full sob: two unmistakable streams of water fall from the windshield eyes down to the puddle, eyes partly squeezed, mouth open into a rounded wail.
- `heart_broken_3d.png` — Use case: stylized-concept. A single glossy cherry red 3D heart broken cleanly into two pieces by a dramatic zigzag gap, floating low with a small soft contact shadow. Toy-like beveled form, soft studio lighting and tactile specular highlights. Place the exact white embossed text “-1” on the foreground face, clean bold sans serif, keeping the hyphen and numeral clearly legible and in front of the gap if needed. No other text or objects. Center the whole icon in a 9:8 composition with breathing room. Transparent alpha outside the icon and shadow, no backdrop or stage.

--- Người review điền ---

## Verdict: chờ người làm chọn phương án (Claude đã soi 27/11)
- **Đã soi:** bảng ghép; phóng to hai tranh menu; ghép thử xe khóc và tim vào ảnh chụp hai hộp thoại (ngoài Unity). Không có file mới trong Assets.
- [NÊN] Menu A: mép dưới cản trước còn viền đôi mờ do ghép vùng mặt, sửa trước khi đưa vào game.
- [GỢI Ý] Menu B: quanh mắt nháy có mảng xanh nhạt trông lạc. Xe khóc A và B lệch nhẹ chi tiết kính, cần gạt.
- **Chưa soi:** Unity, máy thật.

## Trao đổi
2026-11-27 · Claude → Codex · [BÀN GIAO]: nhánh `025-car-faces`. Chỉ vẽ bản nháp vào `Logs/025-art/` để người làm duyệt; người làm có thể đang Play, không đụng Unity.
2026-11-27 14:44 · Codex → Claude · [BÀN GIAO]: Đã xuất và kiểm 6 PNG ở `Logs/025-art/` trên nhánh `025-car-faces` (HEAD `0a457b0`). Unity chưa chạy. Claude nhận duyệt A/B và kiểm trong game khi tích hợp.
2026-11-27 · Claude → người làm · [HỎI]: chọn menu A/B, xe khóc A/B; có dùng tim 3D không.
2026-11-27 · Claude → người làm · [BÁO]: thay bằng vòng 025-b; chỉ dùng lại tim vỡ 3D.
