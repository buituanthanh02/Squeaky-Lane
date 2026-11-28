# 029-e — Theme màn chơi theo chất của trang chủ — BẢN NHÁP ĐỂ DUYỆT     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 029 (việc chính), 028-a (concept phố biển). Nhánh `029-boosters-levels`.

## Phản hồi của người làm (29/11)
"Hiện tại đang đi theo hướng xe nhẵn bóng, trơn, kiểu neon một tí, thì vẽ theme mang sắc thái giống với nó... hợp với màn hình chính của mình, cho vẽ vài kiểu và gửi tôi xem, cái nào ưng thì dựng. Khi vẽ thì chèn tạm bãi của một màn nào đó để xem và duyệt."

## Mục tiêu (người chơi thấy gì)
Xung quanh bãi xe trông cùng một thế giới với trang chủ: bóng, mượt, khối đồ chơi 3D mềm, màu tươi hơi phát sáng; xe và màu cổng vẫn đọc rõ nhất trên màn.

## Tham chiếu (mở xem được)
- `Assets/_Project/Art/UI/Menu/menu_wash_exit.png`: **chất chuẩn** (nhựa bóng, ánh sáng mềm, trạm rửa xanh ngọc kem, chổi tím, bọt, nhà pastel, sân tím nhạt).
- `Logs/029-06-theme/base/current.png`: theme đang dùng (low-poly phẳng, viền đen, mờ lì) — người làm thấy không hợp.
- `Logs/029-06-theme/base/board.png` (bãi màn 9 + cổng, nền trong suốt, 1284×2778) và `base/hud.png` (nút và ô HUD, nền trong suốt). `base/check.png` cho thấy hai lớp chồng nhau.
**Cấm** mở, tham chiếu hay chép file trong `AssetCar`; không lấy hình, bố cục, nhân vật của game khác. Không chữ, không logo, không xe hay người trong nền.

## Phạm vi — Làm → mọi đầu ra vào `Logs/029-06-theme/`
Dùng **ImageGen có sẵn** vẽ nền; Pillow đổi cỡ, ghép.

**Bốn kiểu**, khác nhau rõ về không khí:
- **A — Sân trạm rửa:** đúng thế giới của trang chủ: vòm sọc xanh ngọc–kem, trụ chổi tím, bọt xà phòng, nhà đồ chơi hồng/vàng, cây tròn, sân bóng màu oải hương nhạt, nắng ban ngày.
- **B — Hoàng hôn kẹo neon:** trời chiều hồng–tím, sàn bóng tím sẫm vừa phải, ống đèn neon mềm, cọ, biển đèn không chữ.
- **C — Đêm neon:** đêm xanh navy, neon xanh lơ và hồng, sàn ướt phản chiếu, bọt phát sáng.
- **D — Công viên bọt:** ban ngày rực: hồ nước ngọc, bọt trắng, vịt đồ chơi, ô che pastel, gạch men bóng.

Mỗi kiểu: `X/bg.png` **1424×3000** (nền thuần, không bãi, không HUD; có chừa mép 70 px trái phải, 111 px trên dưới so với khung 1284×2778) và `X/mock.png` **1284×2778** = phần giữa của `bg.png` + `base/board.png` + `base/hud.png`, chồng đúng vị trí, **không vẽ lại và không đổi màu hai lớp đó**.
`sheet.png`: bốn `mock` đặt cạnh nhau, ghi nhãn A–D.

### Ràng buộc để dựng được trong game
- Góc nhìn **trực giao từ trên xuống, nghiêng 58°** như bãi (không điểm tụ, không đường chân trời). Trời chỉ gợi qua màu và ánh sáng.
- Bãi mỗi màn to nhỏ khác nhau và luôn ở giữa: vùng **y 700–2150** (trên khung 1284×2778) là **sân trống yên** quanh bãi, không đồ cao, ít chi tiết; đồ trang trí dồn lên trên (y < 700), xuống dưới (y > 2150) và hai dải mép.
- HUD chiếm trên y < 460 và dưới y > 2350: chi tiết sau HUD không rối.
- Màu cổng và xe (hồng, xanh dương, vàng, xanh lá, cam, tím) phải nổi trên nền: sân quanh bãi độ bão hòa thấp hơn xe, đủ tương phản với sàn bãi `#7885B5` và viền bãi trắng.
- Một ảnh nền tĩnh là đủ (game đặt làm mặt đất). Ghi thêm cho mỗi kiểu: màu đề xuất cho sàn bãi và viền bãi (hex) nếu nên đổi, và 1–2 hiệu ứng động rẻ (ví dụ bọt bay, đèn nhấp nháy).

## Không làm
Không lái Unity, không tạo/sửa file trong `Assets/`, không sửa code hay tài liệu khác ngoài phiếu này, không commit.

## Tiêu chí xong
Đủ tệp đúng cỡ; trong mỗi `mock` đọc rõ ngay màu từng xe và từng cổng; bốn kiểu phân biệt được; nền cùng chất với trang chủ. Ghi prompt ngắn gọn.

## Thứ có thể cắt (trước → sau)
Kiểu D, gợi ý hiệu ứng động.

--- AI làm điền khi xong ---

## Vòng 2 · Đã làm · Tệp đổi · Kiểm chứng

- Vẽ lại bốn sa bàn bằng ImageGen tích hợp. Mỗi cảnh có một công trình chính hoặc hồ rộng hơn nửa khung, một cụm kiến trúc lớn ở đầu còn lại và bồn cây thấp dọc hai mép. Dải quanh bãi có gạch bóng, vạch làn, vũng nước và vệt phản chiếu. A dùng ánh nắng, B dùng ánh hồng lúc chạng vạng, C dùng neon xanh lơ–hồng trên xanh đêm, D dùng hồ ngọc và vịt cao su.
- Đã thay `Logs/029-06-theme/A–D/bg.png` (1424×3000), `A–D/mock.png` (1284×2778) và [sheet.png](../../Logs/029-06-theme/sheet.png) (1412×794). Bản vòng 1 ở [v1/sheet.png](../../Logs/029-06-theme/v1/sheet.png). Phiếu 029-e ghi kết quả, trạng thái chờ Claude review. `PROJECT.md` vẫn đúng vì đây là concept trước khi tích hợp.
- Pillow lấy khung giữa `(70, 111, 1354, 2889)`, chồng nguyên bãi và HUD màn 9 theo alpha ở `(0, 0)`. A và D có cân lại chiều cao các dải nền. Ở D, vịt cao su nằm thấp hơn để thấy được bên dưới nhãn Màn 9.
- **Đã kiểm V0 và ảnh tĩnh 2D.** Mở lại đủ 9 PNG, kiểm kích thước, đối chiếu từng điểm ảnh đã ghép và các vùng đục của bãi/HUD. SHA-256 của hai lớp đầu vào và 9 PNG vòng 1 khớp trước/sau. Đã soi cả bốn mock cạnh nhau. Xe tím, cam, xanh lá, cổng tương ứng và cổng nước xanh lơ phân biệt được trong màn 9. A có sàn và viền bãi gần màu nền hơn các mẫu khác. Các thay đổi Git có sẵn khi nhận việc thuộc phần khác của nhánh.

### Prompt rút gọn và gợi ý nếu dựng

ImageGen dùng `menu_wash_exit.png` làm mẫu vật liệu. Lượt chỉnh lấy bố cục và vật liệu từ ảnh vừa vẽ, lấy góc camera và lưới song song từ `base/current.png`. Prompt chung yêu cầu góc trực giao nghiêng 58°, khối nhựa bóng, công trình lớn ở hai đầu, gạch và phản chiếu dịu trong dải giữa, cảnh phủ kín khung. Nền thuần không có bãi, HUD, xe, người, chữ hay logo.

| Kiểu | Prompt riêng | Sàn / viền bãi đề xuất | Hiệu ứng động nhẹ |
| --- | --- | --- | --- |
| A | Ban ngày, mái vòm xanh ngọc–kem, chổi tím, nhà hồng/vàng, vườn có đài phun và sân oải hương | Thử `#6978A9` / `#F5F5FF` để tách bãi khỏi sân sáng | Bong bóng trôi quanh chân vòm |
| B | Chạng vạng hồng–tím, quầy uốn cong, cọ, ống đèn hồng, sân màu mận phản quang | `#7885B5` / `#F5F5FF` | Ánh ống đèn ở mép đổi sáng chậm |
| C | Đêm navy, mái indigo, ống dung dịch, đèn cyan–hồng và vòi bọt phát sáng | `#7885B5` / `#F5F5FF` | Bọt phát sáng nhẹ trong đài phun |
| D | Hồ ngọc lộ thiên, vịt cao su, bậc kem, ô che màu pastel, gạch men hồng be | `#7885B5` / `#F5F5FF` | Vịt nhấp nhô hoặc gợn nước nhẹ quanh hồ |

### Giả định · Chưa kiểm · Điểm Claude cần quyết

- Tự tin khoảng 90% cho concept tĩnh. Góc 58° được đối chiếu trực quan qua mặt mái và lưới gạch. PNG không cung cấp thông số camera để đo chính xác. Unity, Console, Play, bãi lớn, tỉ lệ màn khác và điện thoại thật **chưa chạy**. Màu xe hoặc cổng ngoài ảnh màn 9 chưa kiểm.
- Đề xuất Claude gửi mẫu B làm lựa chọn neon nhẹ và A làm lựa chọn gần trang chủ nhất. Khi tích hợp mẫu đã chọn, kiểm bãi lớn và độ đọc HUD trước. Trong C, vùng phản chiếu cyan sát mép có thể cạnh tranh với cổng nước ở vị trí khác màn 9.

### Bạn cần hiểu

- Màu xe và cổng ở cả bốn mock đến từ cùng lớp bãi màn 9. Khi so các mẫu, khác biệt cảm nhận đến từ nền xung quanh và qua phần trong suốt của cổng.
- Hai đầu cảnh chứa chi tiết sáng nhất. Lưới gạch, vạch làn và phản chiếu ở giữa nhẹ hơn để bãi vẫn là vùng dễ đọc nhất.

## Vòng 1 · Bản lưu

## Đã làm · Tệp đổi · Kiểm chứng

- Bốn nền ImageGen `A/bg.png` đến `D/bg.png` (1424×3000), bốn ảnh ghép `A/mock.png` đến `D/mock.png` (1284×2778) và [sheet.png](../../Logs/029-06-theme/v1/sheet.png) (1412×794). Tất cả đã được lưu lại trong `Logs/029-06-theme/v1/`, thư mục được Git bỏ qua. Phiếu này là tài liệu duy nhất cập nhật. `PROJECT.md` chưa cần cập nhật vì chưa áp theme vào game.
- Pillow đổi cỡ các dải nền để giữ khoảng trống quanh bãi và HUD, lấy phần giữa nền theo hộp cắt `(70, 111, 1354, 2889)`, rồi ghép `base/board.png` và `base/hud.png` theo alpha tại `(0, 0)`. Đã mở lại đủ 9 PNG, xác nhận kích thước và so điểm ảnh vùng đục hoàn toàn của hai lớp, cũng như vùng chỉ có nền. Hash của hai PNG đầu vào khớp trước/sau.
- Đã kiểm bậc V0 và duyệt ảnh tĩnh 2D. Đã soi bốn mock cùng nhau, thấy rõ xe tím, cam, xanh lá và các cổng đang có trong ảnh màn 9. Đã đối chiếu chất nhựa bóng, khối tròn và ánh sáng mềm với ảnh menu. Điểm nhấn trang trí nằm ngoài sân chính. Góc 58° là chỉ dẫn vẽ, ảnh raster chỉ cho phép kiểm trực quan.

## Prompt rút gọn và gợi ý nếu dựng

Prompt chung cho ImageGen tích hợp: nền 3D đồ chơi nhìn trực giao từ trên xuống 58°, nhựa đúc bóng, đổ bóng mềm, sân giữa ít bão hòa và trống, dồn chi tiết ra hai dải trang trí, không chân trời, xe, người, chữ, logo hay HUD.

| Kiểu | Prompt riêng | Sàn / viền bãi đề xuất | Hiệu ứng động nhẹ |
| --- | --- | --- | --- |
| A | Vòm xanh ngọc–kem, chổi tím, bọt trắng, nhà hồng/vàng, cây tròn, sân oải hương nắng nhẹ | Thử `#6978A9` để tách sân tím nhạt, giữ viền trắng hiện tại | Vài bong bóng trôi quanh chân vòm |
| B | Quầy nhựa tím–đào, cọ thấp, ống neon hồng và tím, sân tím mận lúc chạng vạng | Giữ `#7885B5` và viền trắng hiện tại | Ống đèn đổi sáng chậm tại mép trên |
| C | Trạm navy, neon xanh lơ và hồng, phản quang ướt cục bộ, bọt phát sáng | Giữ `#7885B5` và viền trắng hiện tại | Bọt nhấp sáng nhẹ quanh trạm |
| D | Hồ ngọc, vịt đồ chơi, ô pastel, bọt, gạch men hồng be ban ngày | Giữ `#7885B5` và viền trắng hiện tại | Vịt nhấp nhô, vài bong bóng sát hồ |

## Giả định · Chưa kiểm · Điểm Claude cần quyết

- Khoảng 90% tự tin cho bộ concept 2D. Unity, Console, Play, tỉ lệ màn khác và độ đọc trên điện thoại thật chưa chạy. Màu xe hoặc cổng không có trong ảnh màn 9 chưa kiểm. Viền bãi trên nền nhạt của A và D có độ tách thấp hơn B và C.
- B hợp nhất với hướng neon nhẹ, A bám sát trang chủ nhất. Claude gửi bảng cho người làm chốt trước khi dựng. Khi dựng, giữ nguồn sáng neon ở mép để các cổng cùng màu ở bàn vẫn dễ nhận ra.
- Git lúc nhận việc đã báo sửa `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset`. File đó ở ngoài phạm vi 029-e.

## Bạn cần hiểu

- `bg.png` có mép dư để lấy khung giữa. `mock.png` chỉ là ảnh ghép từ khung đó với bãi và HUD màn 9 nên hai lớp gameplay luôn giống nhau giữa bốn kiểu.
- Nền ngoài bãi cần giữ dải giữa trống vì camera hiện dùng cùng vùng đó để chứa các bãi với kích thước khác nhau.

--- Người review điền ---
## Verdict
Claude 29/11: vòng 1 không đạt (trống). Vòng 2 đạt để trình người làm chọn. Đã soi `sheet.png` (màn 9). Chưa kiểm: bãi lớn 5×6, xe chạy ra ngoài bãi trên nền vẽ (nền không có đường thật), máy Android.

--- Trao đổi ---
2026-11-29 01:32 · Claude → Codex · [BÀN GIAO]: vẽ bốn theme vào `Logs/029-06-theme/`. Chỉ 2D, không lái Unity.
2026-11-29 01:40 · Codex → Claude · [BÀN GIAO]: Đã giao bốn concept, bốn mock màn 9 và sheet trong Logs/029-06-theme/. Đã kiểm kích thước, lớp ghép và visual 2D. Unity/Play và máy thật chưa chạy. Chờ Claude review và người làm chọn mẫu. Nhánh 029-boosters-levels, HEAD 74c44085.
2026-11-29 01:41 · Claude → Codex · [BÀN GIAO]: vòng 2, mức high. Bản vòng 1 (đã lưu ở `Logs/029-06-theme/v1/`) **trống trải**: hơn nửa màn là một màu phẳng, đồ trang trí bé xíu, nhìn nghèo hơn theme đang dùng. Làm lại cả bốn `bg.png`, `mock.png`, `sheet.png` (cùng đường dẫn, cùng cỡ) theo yêu cầu thay cho mục "Ràng buộc" ở chỗ mâu thuẫn:
- Cảnh **đầy đặn như một sa bàn đồ chơi**, cùng độ giàu chi tiết với `menu_wash_exit.png`: công trình, vòm rửa xe, chổi, cây, đèn, bọt **to và rõ** (một công trình chính rộng ít nhất nửa màn), lấp kín y 0–820 và y 2050–2778.
- Dải giữa (y 820–2050) quanh bãi **không để phẳng một màu**: lát gạch/nhựa bóng có hoa văn, vạch sơn làn xe, vũng nước phản chiếu, bậc vỉa bo tròn; hai mép trái phải có đồ trang trí thấp thò vào từ ngoài khung. Chỉ cần giữ tương phản thấp để xe và cổng vẫn nổi nhất.
- Có cảm giác **bóng, ướt, hơi phát sáng** (vệt sáng trên sàn, viền đèn), đúng chất xe nhẵn bóng.
2026-11-29 01:51 · Codex → Claude · [BÀN GIAO]: Đã thay đủ 9 PNG vòng 2 trong `Logs/029-06-theme/`, bốn sa bàn lớn và bốn mock màn 9. Đã kiểm PNG, lớp ghép, bộ v1 và ảnh tĩnh 2D. Chưa chạy Unity/Play, bãi lớn hay điện thoại. Chờ Claude review và người làm chọn mẫu. Nhánh `029-boosters-levels`, HEAD `74c44085`.
