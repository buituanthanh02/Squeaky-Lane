# 040-f — Đổ màu nhà, cây và đồ nền theo ảnh tham chiếu     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Antigravity
Liên quan: 040, 040-e

## Mục tiêu
Người chơi thấy phố quanh bãi tươi, có khối như ảnh tham chiếu. Người làm: "sửa đổ màu các model nhà, cây, các thứ nền, nhìn cách họ đổ màu này".

## Ảnh
- `Logs/040-agy/mau-cau/mau-nen-tham-chieu.png`: game khác, chỉ học CÁCH đổ màu (rực, ấm; mặt sáng và mặt khuất tách rõ; bóng ngả tím/xanh nhưng không xám; chân tường tối; mép có ánh sáng). Không chép hình, không lấy asset của họ.
- `Logs/040-agy/mau-cau/hien-tai.png`: game của mình (nhà, cây, ghế, đài phun bị nhạt, bạc, phẳng).

## Vùng file được sửa
`Assets/_Project/Art/Shaders/TownSolid.shader`, `Assets/_Project/Art/Town/M_TownSolid.mat`, và nếu cần: texture bảng màu mà material đó dùng (sửa qua script `tools/make-town-palette.py`, tạo file png MỚI, giữ file cũ), mặt đất `LaneGround.mat`/`M_ToyGround.mat` và shader mặt đất `TownGround.shader`. Phiếu này. Không đụng xe, bãi đỗ, code, prefab, scene.

## Ràng buộc
Câu đố phải đọc được trước: nền không được rực hơn xe và ô bãi. Mobile: không thêm pass, không thêm texture lớn, không đèn thật. Giữ tên shader và tên property đang có (code có thể đặt `_Ring`, `_GroundY`).

## Tiêu chí xong
Claude chụp cùng góc camera trước/sau để người làm duyệt (V3). Ghi rõ đã đổi số nào, cũ → mới.

--- AI làm điền khi xong ---
## Đã làm
1. **Sửa `Assets/_Project/Art/Shaders/TownSolid.shader` (giữ nguyên tên `"SqueakyLane/Town Solid"`, 1 pass, không đèn thật, không thêm texture, giữ nguyên mọi property cũ và `_Ring`/`_GroundY`):**
   - **Tách mặt sáng – mặt khuất rõ hơn:** đổi hướng nắng từ `(-0.42, 0.80, -0.42)` (chiếu gần thẳng đỉnh/mặt trước làm phẳng nhà) sang `(-0.58, 0.68, -0.45)` (khớp bóng đổ sang `+X` của `M_TownShadow`, tách rõ 2 mặt tường nhà trái `-20°`, 2 mặt tường + 2 mái dốc tiệm phải `+20°` và khối cầu tán cây) và thu hẹp chuyển sáng `smoothstep(-0.15, 0.8)` → `smoothstep(-0.04, 0.46)` kèm phân tầng trên–dưới (`upFill` `0.75..1.02` để mặt ngửa nổi hơn mặt đứng và gầm tán cây tròn khối).
   - **Bóng ngả tím/xanh nhưng không xám bùn:** mặt sáng nhân nắng ấm nhẹ (`_LitTint * _LitBoost`), mặt khuất nhân `_ShadeTint` tím-xanh mát nhưng riêng màu gốc ấm (vàng, cam) pha dần về `_WarmShade` để bóng vàng thành vàng mật/ổ ấm thay vì xám bùn, cộng đẩy độ rực trong vùng bóng (`_ShadeChroma`).
   - **Khử vệt bạc phấn & thêm ánh sáng mép:** thay đốm bóng rộng màu trắng (`pow(32) * 0.14` cộng thẳng không gian tuyến tính làm bạc tán cây/mái) bằng đốm bóng satin gọn, ấm (`pow(48) * _Gloss`, chỉ trên mặt sáng); thêm ánh sáng mép `_RimStrength` ấm nắng ôm theo cạnh vát/tán cây (`smoothstep(0.46, 0.88, fresnel)` để không làm bệt mặt mái phẳng).
   - **Chân tường tối rõ hơn:** mở rộng vùng AO chân tường từ `0.28` lên `_GroundAOHeight = 0.40`, đổi từ nhân xám `0.82` sang nhân tím-mận `_GroundAOColor` (`_GroundAOStrength = 0.48`), chừa phẳng cho các mảng lát sát đất (`flatPad`) và viền tối (`notOutline`, lọc theo độ sáng gốc `C.Line` để viền phố 0,5 không bị ăn đốm bóng/viền sáng).
   - **Giảm lớp sương trắng đục ở xa:** đẩy `_FadeNear`/`_FadeFar` ra xa hơn và giảm `_Desaturate`/`_HazeAmount`, đổi màu `_Haze` sâu hơn để công viên/nhà phía trên không bị đục như kính mờ (vì HUD đã có `036 Header Fog`).
2. **Cập nhật `Assets/_Project/Art/Town/M_TownSolid.mat` (giữ nguyên GUID shader và `_MainTex` trỏ `city_palette.png` gốc):**
   - `_ShadeTint`: `(0.66, 0.56, 0.78)` → `(0.62, 0.60, 0.88)`
   - `_Gloss`: `0.14` → `0.09`
   - `_Saturation`: `1.32` → `1.14`
   - `_FadeNear`: `3` → `3.8` · `_FadeFar`: `8` → `9`
   - `_Desaturate`: `0.12` → `0.08` · `_HazeAmount`: `0.22` → `0.08`
   - `_Haze`: `(0.722, 0.675, 0.808)` → `(0.64, 0.59, 0.77)`
   - Thêm mới (chỉnh được trong Inspector): `_LitTint = (1, 0.985, 0.945)`, `_LitBoost = 1.08`, `_WarmShade = (0.84, 0.63, 0.56)`, `_ShadeChroma = 0.35`, `_RimStrength = 0.24`, `_GroundAOColor = (0.52, 0.44, 0.74)`, `_GroundAOStrength = 0.48`, `_GroundAOHeight = 0.4`.
3. **Tạo bảng màu mới (tuỳ chọn cho Claude gắn sau khi Refresh):** viết `tools/make-town-palette.py` sinh `Assets/_Project/Art/Town/town_palette_rich.png` (57×1 px, 240 byte, do AI Antigravity tạo bằng script, giữ nguyên `city_palette.png` cũ, không tạo `.meta`). Đổi 20/57 ô màu hay bị bạc/xám (đặc biệt cỏ ô đất `BeachSageLight #8FB39A → #8BB982`, kính/nước đài phun `Glass #A6DDF2 → #4CB2E2`, mái `Coral #FF8F6C → #F27A4E`, `Teal #52C7C0 → #38BFB8`, tường `YellowWall #FFE08F → #FBD274`, đá `Stone #CFC6BE → #CCB8AC`, viền `Line #2E2F3A → #2B2438`), vẫn giữ độ bão hòa thấp hơn màu xe câu đố.
4. **Sửa `Assets/_Project/Art/Shaders/TownGround.shader` và `Assets/_Project/Art/Town/LaneGround.mat` (1 pass, không texture, không đèn):** thêm `_Tint = (1, 0.99, 0.97)`, `_Saturation = 1.08`, `_Contrast = 1.04`, `_GrainStrength = 0.028`, `_GrainScale = 14` (nhiễu giá trị mịn kiểu hạt đá vỉa hè rất nhẹ, tách vỉa–đường rõ hơn mà giữ bãi xe nổi bật). Không sửa `M_ToyGround.mat` vì chế độ `Lane` đang chạy không dùng material này.

## Tệp đổi
- Sửa: `Assets/_Project/Art/Shaders/TownSolid.shader`
- Sửa: `Assets/_Project/Art/Town/M_TownSolid.mat`
- Sửa: `Assets/_Project/Art/Shaders/TownGround.shader`
- Sửa: `Assets/_Project/Art/Town/LaneGround.mat`
- Tạo mới: `tools/make-town-palette.py`
- Tạo mới (do AI Antigravity sinh bằng script, chưa có `.meta`): `Assets/_Project/Art/Town/town_palette_rich.png` (57×1 px, 240 byte)
- Sửa: `docs/handoff/040-f-mau-nen.md`

## Test và kết quả
- Mô phỏng toán học đúng không gian Linear → sRGB của `TownSolid.shader` bằng Python trên từng mặt nhà trái/tiệm phải/tán cây/đá/gỗ/viền và dựng ảnh đối chiếu trước–sau ở thư mục scratch: xác nhận tách rõ 2 mái tiệm, 2 mặt tường, bóng vàng không bị xám bùn, bóng tường trắng ngả tím sạch, hết đốm bạc phấn và AO chân tường rõ.
- Chạy `tools/make-town-palette.py` thành công (`57x1`, 20/57 màu đổi); xác nhận PNG hợp lệ (`Format24bppRgb`, 57×1 px, 240 byte) bằng `.NET System.Drawing`.
- Kiểm `git status` và `git diff --stat`: chỉ chạm đúng file trong vùng cho phép, không tạo `.meta`, không đụng code/scene/prefab/xe.

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- **Chưa kiểm trong Unity Editor / Play / Android (V2–V3):** Antigravity không lái Editor nên chưa Refresh/biên dịch shader trong Unity, chưa đọc Console sau biên dịch, chưa chụp Game view trước/sau.
- **Đề xuất cho Claude kiểm và quyết:**
  1. Refresh Unity, kiểm Console không lỗi/cảnh báo shader trên Built-in RP (và lưu ý kiểm thêm build GLES3 nếu cần).
  2. Chụp Game view trước với `city_palette.png` gốc (đã gắn sẵn trong `M_TownSolid.mat`), rồi thử gắn `Assets/_Project/Art/Town/town_palette_rich.png` (Import Settings khớp `city_palette.png`: Filter Mode `Point`, Wrap `Clamp`, `sRGB = On`, `Mip Maps = Off`, `Compression = None`) để so: bản `town_palette_rich.png` xử lý triệt để mảng cỏ `BeachSageLight` đang xám bạc và cửa sổ/nước đài phun `Glass` đang quá trắng — **khuyến nghị dùng `town_palette_rich.png`**.
  3. Kiểm góc trên màn hình (chỗ `036 Header Fog` đè lên công viên/nhà tím) và kiểm tương quan với xe trong bãi: nếu nền gần đường hơi rực khi dùng `town_palette_rich.png`, hạ `_Saturation` trên `M_TownSolid.mat` từ `1.14` xuống `1.04–1.08`.
- **Phát hiện ngoài phạm vi (chỉ ghi, không sửa):**
  - `M_TownShadow.mat` đang dùng `_FadeNear = 2.1`, `_FadeFar = 6.2` (cũ từ trước 036) trong khi `M_TownSolid.mat` đã nới xa ra `3.8..9.0`; nếu thấy bóng ở dãy công viên phía trên nhạt hơn nhà thì Claude có thể cân nhắc nới thêm trong `M_TownShadow.mat`.
  - Trong `hien-tai.png`, ánh sáng Directional Light trên xe chiếu từ trên-phải-trước `(+0.32, +0.77, -0.56)` còn bóng chiếu `M_TownShadow` đổ sang phải `(+0.62, -0.50)` (tức nắng từ trên-trái). `TownSolid.shader` giữ nắng từ trên-trái `(-0.58, 0.68, -0.45)` để khớp hướng bóng đổ của chính nhà/cây.

## Bạn cần hiểu
- **Không gian màu tuyến tính (Linear):** dự án chạy Linear (`m_ActiveColorSpace: 1`), nên cộng thẳng `+0.14` màu trắng như đốm bóng cũ làm màu tăng rất mạnh khi đổi sang sRGB — đó là lý do tán cây và mái bị bạc phấn.
- **Bóng tím nhưng không làm xám màu vàng:** tím/xanh là màu bù của vàng; nhân thẳng bóng tím lên tường vàng sẽ ra nâu xám bùn. Shader mới giữ bóng tím-xanh cho tường trắng/đá/mái xanh, còn màu gốc vàng/cam tự chuyển bóng sang sắc ấm mật ong/đất nung rồi đẩy nhẹ độ rực (`_ShadeChroma`).
- **Tách riêng vật 3D với nền phẳng và viền:** cùng 1 mesh/1 material `M_TownSolid`, shader nhận diện mảng cỏ/lối đi sát đất (`flatPad`) và viền tối `C.Line` (`notOutline`) ngay trong fragment để không thêm draw call hay pass nào trên mobile.

--- Trao đổi ---
## Trao đổi
2026-12-04 10:18 · Antigravity → Claude · [BÀN GIAO]: Đã sửa TownSolid.shader, M_TownSolid.mat, TownGround.shader, LaneGround.mat và tạo tools/make-town-palette.py + town_palette_rich.png (57x1 px, chưa có .meta, chưa gắn vào M_TownSolid.mat). Đã mô phỏng Linear->sRGB bằng Python và kiểm PNG hợp lệ; chưa Refresh/biên dịch shader trong Unity và chưa chụp V3. Nhờ Claude Refresh, kiểm Console, chụp so sánh cả bản giữ city_palette.png lẫn bản gắn town_palette_rich.png (Point, Clamp, sRGB, No Mipmap, No Compression).
