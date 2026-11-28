# 029-c — Nút màn theo độ khó và hiệu ứng đóng băng     Cỡ: M     Trạng thái: Chờ chơi thử
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 029 (việc chính), 029-a (icon, huy hiệu đầu lâu). Nhánh `029-boosters-levels`.

## Phản hồi của người làm (28/11)
1. Trang chủ **chỉ còn một nút màn**, không có nút CHƠI riêng. Màn khó thì chính nút đó **trông khó hơn**.
2. Hiệu ứng đóng băng hiện tại quá đơn điệu (chỉ phủ xanh nhạt và chữ "6s"). Cần **hạt tuyết trôi** xung quanh, **viền màn hình cho cảm giác đang bị đóng băng**, hợp theme game rửa xe đồ chơi. Người làm xem trước rồi mới áp.

## Mục tiêu (người chơi thấy gì)
Nhìn trang chủ là biết bấm vào đâu và màn đó khó cỡ nào. Bấm Đóng băng thì cả màn hình như bị phủ băng, tuyết bay, đồng hồ đóng đá, nhưng bãi xe vẫn đọc rõ.

## Tham chiếu phong cách (mở xem được)
`Assets/_Project/Art/UI/Buttons/btn_green.png` (viền kem, gờ đáy, mờ lì), `Logs/029-art/ui/` (khay, huy hiệu `badge_hard.png`/`badge_super.png`, bộ icon đã vẽ ở 029-a), `Assets/_Project/Art/UI/Reward/coin_3d.png`.
Ảnh game: `Logs/029/12-home-super.png` (trang chủ hiện tại, 1284×2778), `Logs/029/19-man11-sau-giai-ho.png` (đang chơi, 1284×2778).
**Cấm** mở, tham chiếu hay chép file trong `Art/UI/AssetCar`. Không lấy hình, nhân vật, bố cục chi tiết của game khác. **Không chữ nào trong sprite** (chữ do game vẽ).

## Phạm vi — Làm
Dùng **ImageGen có sẵn** cho hình khối 3D; Pillow cho tách nền, đổi cỡ, ghép, hạt nhỏ. PNG RGBA nền trong suốt thật.

### A. Nút màn trang chủ → `Logs/029-art/button/`
`levelbtn_normal.png`, `levelbtn_hard.png`, `levelbtn_super.png` — **900×420**, cùng một dáng nút đồ chơi **to, mập, bấm được** (viền dày bốn cạnh, gờ đáy sâu), đủ nổi bật để là nút duy nhất của trang chủ.
- Thường: xanh lá như `btn_green`, viền kem, vài bọt xà phòng nhỏ ở góc.
- Khó: đỏ cam (`#FF5C50` → `#C81E2E`), viền kem vàng, thêm sừng/gai tròn hoặc sọc cảnh báo ở hai đầu: **nhìn dữ hơn**.
- Siêu khó: tím đêm (`#4A2A9A` → `#1E1250`), viền vàng kim, gai/sừng lớn hơn, vài tia sét và sao: **dữ nhất**, nhìn một lần là phân biệt được với Khó.
Mặt nút giữ **một vùng phẳng sạch ít nhất 560×230, cùng tọa độ ở cả ba** (game ghi "MÀN 15" và "SIÊU KHÓ"); chừa chỗ giữa mép trên để game đặt huy hiệu đầu lâu đè lên một nửa. Ghi tọa độ vùng chữ và tâm huy hiệu vào phiếu.
`preview_button.png`: ba bản cạnh nhau, ghép lên `12-home-super.png` (xóa khay và nút CHƠI cũ, đặt **một nút** vào khoảng y 1550–1950), chữ mẫu Baloo2 (`Art/UI/Fonts`), có huy hiệu ở bản Khó và Siêu khó.

### B. Đóng băng → `Logs/029-art/frost/`
- `frost_screen.png` — **1080×2340**: lớp băng viền màn hình: sương giá và tinh thể mọc từ bốn mép vào, dày nhất ở bốn góc, mép trong tan dần; xanh băng `#BFEFFF` / `#7FD4FF` / trắng. **Vùng giữa** x 10%–90%, y 20%–82% gần như trong suốt (alpha ≤ 0.10) để bãi xe đọc rõ.
- `frost_corner.png` — 640×640: cụm tinh thể băng 3D ở **góc trên trái** (game lật ra bốn góc và cho "mọc" vào).
- `icicles.png` — 1080×240: dải nhũ đá treo mép trên (game đặt ở đỉnh màn hình).
- `snow_a.png`, `snow_b.png`, `snow_c.png` — 192×192: ba bông tuyết **khác dáng**, kiểu đồ chơi mập, đầu cánh tròn, viền xanh nhạt để thấy được trên nền sáng; một bông có thể lồng trong bọt xà phòng đông đá (hợp theme rửa xe). `snow_dot.png` 64×64 đốm tuyết mềm.
- `ice_clock.png` — 512×224: mũ băng phủ lên **ô đồng hồ** góc trái trên (trong ảnh 1284×2778, ô nằm khoảng x 38–443, y 170–335): băng đọng mép trên, vài nhũ nhỏ mép dưới, **giữa trong suốt** để số đọc rõ. Ghi cách canh vào phiếu.
- `frost_pill.png` — 640×160, 9 mảnh biên (trái, dưới, phải, trên) = (80, 64, 80, 64): thẻ đếm ngược nền xanh băng đậm viền băng trắng, đặt dưới đồng hồ. `frost_bar_back.png`, `frost_bar_fill.png` — 400×56, 9 mảnh (28, 24, 28, 24): thanh thời gian đóng băng còn lại.
- `preview_freeze.png` — ghép đủ các lớp lên `19-man11-sau-giai-ho.png`, thẻ ghi mẫu "6s" ở giữa, ngay dưới ô tên màn; thêm một bản thu nhỏ trên nền tối để soi viền.

## Không làm
Không lái Unity, không tạo/sửa file trong `Assets/`, không sửa code hay tài liệu khác ngoài phiếu này, không commit.

## Tiêu chí xong
Đủ tệp đúng tên và cỡ; nền trong sạch viền; ba nút nhìn là một bộ nhưng phân biệt được ngay; trong ảnh ghép đóng băng, xe và cổng ở giữa vẫn đọc rõ màu. Ghi prompt ngắn gọn.

## Thứ có thể cắt (trước → sau)
`frost_bar_*`, `icicles`, `ice_clock`.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi
- `Logs/029-art/button/` có `levelbtn_normal.png`, `levelbtn_hard.png`, `levelbtn_super.png`, `preview_button.png`. Căn ba mặt nút về cùng vùng chữ. Bản Siêu khó dùng cặp sừng vàng lớn, tia sét và sao hai bên. Preview phục hồi phần tranh bị UI cũ che bằng tranh menu gốc đã căn theo ảnh chụp rồi ghép đúng một nút, chữ Baloo 2 và huy hiệu ở hai mức khó.
- `Logs/029-art/frost/` có `frost_screen.png`, `frost_corner.png`, `icicles.png`, `snow_a.png`, `snow_b.png`, `snow_c.png`, `snow_dot.png`, `ice_clock.png`, `frost_pill.png`, `frost_bar_back.png`, `frost_bar_fill.png`, `preview_freeze.png`. Bản ghép có thẻ “6s” và thanh ngay dưới tên màn, kèm hình thu nhỏ nền tối và mẫu rời để soi biên.
- Bản tím do Claude chuẩn bị trong lúc làm được giữ tại `Logs/029-art/ref/levelbtn_super_claude.png` để đối chiếu. Bản sừng lớn trong `button/levelbtn_super.png` là bản đang ghép trong preview.

## Căn ảnh
- Tọa độ gốc trên trái. Trên sprite 900×420, vùng chữ dùng `x=[170,730), y=[99,329)` (560×230), tâm huy hiệu `(450,70)`. Preview dùng nút rộng 698 px đặt tại `(293,1706)` trên ảnh 1284×2778 để chừa mặt xe. Chữ mẫu và huy hiệu là lớp ghép riêng.
- Ảnh mẫu 1284×2778 đặt `ice_clock` tại `(36,165)`, cỡ 409×179. Khi đặt theo khung đồng hồ, canh gần sát mép trái, phủ cả bề ngang, vượt khoảng 5 px lên trên và 9 px xuống dưới. Cửa sổ trong suốt hoàn toàn ở hàng 69–176 của sprite để chừa số giờ. Preview đặt thẻ `(469,445)`, cỡ 346×87. Biên 9 mảnh theo thứ tự trái/dưới/phải/trên là `80/64/80/64` cho thẻ và `28/24/28/24` cho cả hai ảnh thanh.

## Kiểm chứng · Chưa kiểm
- [Đã kiểm ảnh] Pillow đọc và kiểm đủ 14 sprite RGBA đúng cỡ, đều có alpha 0. Alpha vùng an toàn `frost_screen` đo được 0/255 (x 108–971, y 468–1919). Alpha vùng chữ trên ba mặt nút từ 251/255 trở lên. Đã xem hai preview ở kích thước thu nhỏ, nhận ra ba mức khó và đọc rõ màu xe, cổng, số giờ. Tự đánh giá 90% cho phần ảnh.
- [Chưa chạy] Unity, Console, Play, chuyển động tuyết và 9-slice khi hiển thị trong game theo phạm vi phiếu. Ba PNG nút đã có trong `Assets/_Project/Art/UI/Booster/` có hash khác bản bàn giao. Claude xác nhận lựa chọn visual và đồng bộ từ `Logs` nếu dùng bản này. `Logs/` được Git bỏ qua. Phần Codex chỉ đổi ảnh ngoại vi và phiếu nên dữ kiện trong `PROJECT.md` vẫn đúng.

## Prompt đã dùng
- ImageGen tích hợp cho nút. “Blank front-facing rounded matte molded toy start button, thick four-sided rim, deep lower bevel, plain label area, transparent RGBA.” Ba biến thể xanh lá viền kem và bọt, đỏ cam viền vàng kem và sừng tròn, tím đêm viền vàng với sừng nhọn đặc, tia sét và sao ở hai đầu.
- ImageGen tích hợp cho băng. “Toy car-wash game ice, pale cyan faceted crystals in the upper-left, hanging top trim, round six-arm white snowflake, briefer chunky cyan snow crystal, frozen soap bubble with a snowflake; isolated on transparent RGBA.” Pillow xử lý kích cỡ, nền alpha, sương giá, đốm tuyết, mũ đồng hồ, thẻ, thanh và ảnh ghép.

## Bạn cần hiểu
- `frost_screen` phủ toàn màn, `frost_corner` lật theo từng góc, còn bông tuyết là các sprite rời để chuyển động độc lập. Vùng chơi trong suốt giúp viền tạo cảm giác đóng băng mà vẫn giữ màu xe.
- 9-slice giữ góc bo và độ dày viền khi thay đổi cỡ thẻ hoặc thanh. Nút màn dùng chung một vùng chữ giữa ba biến thể, nên đổi ảnh theo độ khó mà không dời chữ.

--- Người review điền ---
## Verdict
Claude 28/11 20:30 — **Phần A (nút): đã vào game.** Dùng bộ nút đầu tiên của Codex cho Thường và Khó. Bản Siêu khó đầu tiên vẽ "sừng" thành kèn đồng nên Claude dựng lại từ nút Khó (đổi màu, giữ tia sét và sao). Bản Codex vẽ lại sau đó không dùng: viền mảnh hơn, lệch bộ so với hai nút kia. Đã soi Game view cả ba mức. **Phần B (đóng băng):** đã dựng thử trong Play bằng `029 UI/Apply Frost Art` (hàm `FrostArtTools.Dress`, hình nạp thẳng từ `Logs`, không lưu scene); chờ người làm duyệt. CHƯA vào game: duyệt xong chạy menu đó, thêm test scene. Code: `Presentation/FrostView`, số chuyển động ở `FeelConfig` (nhóm "029 — Đóng băng giờ"); viền và tuyết vẽ dưới nút HUD, mũ đồng hồ và thẻ đếm vẽ trên.

--- Trao đổi ---
2026-11-28 20:15 · Claude → Codex · [BÀN GIAO]: vẽ phần A và B vào `Logs/029-art/`. Việc này chỉ 2D, không lái Unity (người làm đang dùng Editor).
2026-11-28 20:21 · Codex → Claude · [BÀN GIAO]: Đủ 14 sprite và 2 preview trên nhánh `029-boosters-levels`, mốc `a6e6a0d`. Đã kiểm PNG, alpha và xem ảnh ghép. Chờ Claude review hình, đồng bộ PNG nút đã nhập nếu chọn bản bàn giao, thử tuyết động và 9-slice khi tích hợp. Unity/Play chưa chạy.
2026-11-28 20:45 · Claude → Người làm · [BÁO]: gửi `Logs/029-02/duyet-dong-bang.gif` (màn 9, dựng trong Play bằng hình nháp) để duyệt; chưa đưa vào game, chưa thử máy Android.
2026-11-28 20:40 · Người làm → Claude · [TRẢ LỜI]: duyệt lớp đóng băng, đưa vào game.
2026-11-28 20:52 · Claude → Người làm · [BÁO]: đã vào scene bằng `029 UI/Apply Frost Art` (hình ở `Art/UI/Frost`); thử trong Play màn 25 và với hộp Tạm dừng. EditMode 736 qua / 0 lỗi / 1 bỏ qua (thêm `Eyes029Tests`). Chưa thử máy Android.
