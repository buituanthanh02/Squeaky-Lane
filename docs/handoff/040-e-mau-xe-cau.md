# 040-e — Đổ màu xe cẩu cho hợp style game     Cỡ: S     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Antigravity
Liên quan: 040

## Mục tiêu
Người chơi thấy xe cẩu cùng "bộ đồ chơi" với các xe đang đỗ trong bãi. Người làm chê đổ màu (shading trên thân xe, KHÔNG phải bóng dưới đất) đang chán.

## Ảnh tham chiếu
- `Logs/040-agy/mau-cau/hien-tai.png`: trong game hiện tại. So xe cẩu (trên cùng bên trái) với xe cam, xanh, tím: chúng có khối rõ, viền tối, điểm bóng, kính tương phản; xe cẩu phẳng, nhạt, một màu vàng cam, khó tách chi tiết.
- `Logs/040-agy/mau-cau/can-canh-mau-cu.png`: bản màu trước đó (bị nâu, xỉn).

## Đầu vào
- Texture màu gốc: `Assets/_Project/Art/Cars/Crane/{xe_cau_than,gau_than,gau_cang}_mau.jpg`.
- Shader: `Assets/_Project/Art/Shaders/ToyLit.shader`. Xe thường dùng `Art/Cars/Paint/M_TruckPaint_orange.mat` (đọc để lấy số; có viền và material viền ở `Art/Cars/Outline` nếu cần hiểu).
- Material hiện tại: `Art/Cars/Crane/M_CraneTruck.mat`, `M_CraneHub.mat`, `M_CraneArm.mat`.

## Vùng file được sửa
Chỉ: ba file `.mat` ở `Art/Cars/Crane/`, texture MỚI (png, <= 1024) trong `Art/Cars/Crane/`, script `tools/make-crane-paint.py`, và phiếu này. Không sửa ảnh gốc, shader chung, prefab, code.

## Đầu ra
1. Số mới cho ba material (được sửa trực tiếp trong .mat, giữ nguyên guid texture nếu không đổi ảnh).
2. Nếu số material không đủ (ảnh gốc quá phẳng) thì tạo texture mới từ ảnh gốc, đúng UV (thêm tương phản giữa thân cam, kính, bánh, chi tiết). Không .meta: Claude refresh rồi gắn; ghi rõ file nào gắn vào material nào.
3. Nếu cần viền như xe thường hoặc shader riêng: ghi [HỎI], nói rõ cần gì.

## Tiêu chí xong
Ở camera game, xe cẩu đọc được cabin / kính / bánh / cần, độ bóng và độ đậm ngang xe thường. Claude chụp lại để người làm duyệt (V3).

---
## Đã làm (Antigravity)
- Phân tích `ToyLit.shader`, `ProjectSettings.asset` (Linear color space), `Play.unity` (`m_AmbientSkyColor` 0.604/0.663/0.761), `M_TruckPaint_orange.mat` và hai ảnh tham chiếu để tìm nguyên nhân gốc:
  1. `_RampThreshold` 0.25 + `_AmbientStrength` 0.45 làm toàn bộ xe cẩu nằm trong vùng sáng và bị bợt, mất khối 2-tone.
  2. `_ShadowColor` tím lạnh `(0.549, 0.525, 0.69)` nhân với texture vàng-cam trong Linear space tạo ra màu nâu ô-liu xỉn ở `can-canh-mau-cu.png`; đổi sang tím-đất ấm `(0.68, 0.45, 0.54)` để vùng tối ngả cam đậm (gần bóng xe cam thường) mà không làm bẩn chi tiết xám/xanh/đen.
  3. `BodyPaintMask(i.uv)` trong `ToyLit.shader` khóa cứng cho bảng màu 8×4 của AssetCar, nên `_TopTint` / `_TopSaturation` ≠ 1 tạo đốm đậm/nhạt ngẫu nhiên lên UV xe cẩu → đưa cả hai về `1` để vô hiệu hóa an toàn không sửa shader chung.
  4. Tăng độ bóng nhựa (`_SpecStrength` 0.2 → 0.48/0.52, `_SpecPower` 20 → 18, `_SpecSize` 0.93 → 0.88–0.90) và viền sáng mép (`_RimStrength` 0.1 → 0.16, `_RimMin/Max` 0.55/0.75 → 0.6/0.82); tách nhẹ `_Color` giữa thân xe/càng và thân gầu.
- Không tạo ảnh/mô hình AI mới ở lượt này (chỉ chỉnh số YAML trong 3 file `.mat`, giữ nguyên toàn bộ GUID).

## Tệp đổi
- `Assets/_Project/Art/Cars/Crane/M_CraneTruck.mat`: `_AmbientStrength` 0.45→0.2, `_RampThreshold` 0.25→0.6, `_RimMin/Max` 0.55/0.75→0.6/0.82, `_RimStrength` 0.1→0.16, `_SpecPower` 20→18, `_SpecSize` 0.93→0.9, `_SpecStrength` 0.2→0.48, `_TopTint` 1.05→1, `_TopSaturation` 1.1→1, `_Color` `(1,1,1,1)`→`(1,0.95,0.9,1)`, `_ShadowColor` `(0.549,0.525,0.69,1)`→`(0.68,0.45,0.54,1)`.
- `Assets/_Project/Art/Cars/Crane/M_CraneHub.mat`: `_AmbientStrength` 0.45→0.2, `_RampThreshold` 0.25→0.62, `_RimMin/Max` 0.55/0.75→0.6/0.82, `_RimStrength` 0.1→0.16, `_SpecPower` 20→18, `_SpecSize` 0.93→0.89, `_SpecStrength` 0.2→0.52, `_TopTint` 1.05→1, `_TopSaturation` 1.1→1, `_ShadowColor` `(0.549,0.525,0.69,1)`→`(0.68,0.45,0.54,1)` (giữ `_Color` 1,1,1,1).
- `Assets/_Project/Art/Cars/Crane/M_CraneArm.mat`: `_AmbientStrength` 0.45→0.2, `_RampThreshold` 0.25→0.6, `_RimMin/Max` 0.55/0.75→0.6/0.82, `_RimStrength` 0.1→0.16, `_SpecPower` 20→18, `_SpecSize` 0.93→0.88, `_SpecStrength` 0.2→0.52, `_TopTint` 1.05→1, `_TopSaturation` 1.1→1, `_Color` `(1,1,1,1)`→`(1,0.94,0.88,1)`, `_ShadowColor` `(0.549,0.525,0.69,1)`→`(0.68,0.45,0.54,1)`.
- `docs/handoff/040-e-mau-xe-cau.md`: điền báo cáo và bàn giao.

## Test và kết quả
- Đã kiểm tĩnh: đọc lại 3 file `.mat` (YAML sạch, GUID `_MainTex` và shader giữ nguyên), đối chiếu công thức Linear space của `ToyLit.shader` và `Play.unity`.
- **Chưa kiểm:** chưa mở/refresh Unity Editor, chưa chụp Game view (V3), chưa kiểm Console qua MCP.

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- **Giả định:** `_LightColor0` là ánh nắng trắng ấm cường độ ~1,0; sửa YAML khi Editor chưa chỉnh dở 3 file `.mat` này.
- **Chưa chắc:** hiệu quả thực tế ở camera 58° cần Claude chụp Game view xác nhận (đặc biệt độ sáng vùng tối và độ rộng chấm bóng trên lưới cong của xe cẩu).
- **Phát hiện quan trọng ngoài phạm vi chỉnh `.mat`:**
  1. `ToyLit.shader` không vẽ viền (`_OutlineWidth`/`_OutlineColor` trong `.mat` là thừa); xe thường có lưới viền tím đậm (`CarOutlineStyle`), xe cẩu chưa có nên tách nền kém hơn.
  2. Texture gốc `xe_cau_than_mau.jpg` tô kính cabin màu vàng đất gần trùng thân xe → chỉ chỉnh `.mat` không tách được màu kính khỏi thân.
  3. Quả cầu trắng trên đỉnh gầu nhìn trơn, có thể không dùng `M_CraneHub`.

## Bạn cần hiểu
- Trong Linear color space, màu bóng lạnh `(0.55, 0.53, 0.69)` nhân với sơn vàng sẽ thành nâu bùn; muốn bóng đồ chơi tươi phải dịch màu bóng sang tông ấm hơn (giữ R cao, giảm G).
- `BodyPaintMask(uv)` của `ToyLit.shader` chỉ đúng với ảnh bảng màu 8×4 của xe con; với model có UV tự do như xe cẩu, cần đặt `_TopTint = 1` và `_TopSaturation = 1` để không bị loang đốm.

## Trao đổi
2026-12-04 10:08 · Antigravity → Claude · [HỎI]: (1) Xe cẩu hiện chưa có lưới viền `CarOutlineStyle` như xe thường (`_OutlineWidth` trong `.mat` không được `ToyLit.shader` dùng) — Claude xem có gắn viền rộng ~0.8–1.0 cho thân và càng gầu không. (2) Nếu ảnh chụp sau chỉnh `.mat` vẫn khó đọc kính cabin (do `xe_cau_than_mau.jpg` tô kính gần trùng màu thân), cho lượt sau tạo texture mới tăng tương phản kính/bánh/cần từ ảnh gốc. (3) Kiểm tra giúp material của quả cầu trắng trên đỉnh gầu.
2026-12-04 10:08 · Antigravity → Claude · [BÀN GIAO]: Đã chỉnh thông số shading cho `M_CraneTruck.mat`, `M_CraneHub.mat`, `M_CraneArm.mat` (sửa YAML trực tiếp, giữ nguyên GUID) và ghi chi tiết vào phiếu; đã kiểm tĩnh YAML/công thức Linear, chưa chạy Editor/chụp V3. Nhờ Claude refresh Unity, chụp Game view đối chiếu và quyết các mục [HỎI] trên.
