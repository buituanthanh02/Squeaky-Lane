# 022-a — Vết bùn bám sát thân xe     Cỡ: M     Trạng thái: Xong
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 014-b, 016-f (bùn khối hiện tại). Nhánh `022-feel-polish`.

## Mục tiêu (nhìn từ người chơi)
Xe bẩn trông **bẩn thật**: bùn khô và ướt **dính sát vào thân**, có mảng loang và giọt văng, nhiều hơn bây giờ, **nhưng vẫn nhận ra ngay màu xe** (hồng, xanh dương, vàng, xanh lá, cam, tím) từ camera nghiêng 58° gần như nhìn từ trên.

Người chơi chê bản hiện tại: cục bùn 3D **tràn ra ngoài thân, lơ lửng, bóng như nhựa**.

## Cách làm đã chọn
Không dùng cục mesh nữa. Một **shader phủ** vẽ lại chính lưới xe (material thứ hai), tính mảng bùn theo tọa độ trong không gian xe, nên không thể lơ lửng hay lòi ra ngoài.

## Phạm vi — Làm
Thư mục mới `Assets/_Project/Art/VFX/Mud/`:
1. `CarMudOverlay.shader`, tên `SqueakyLane/Car Mud Overlay` (Built-in, mobile, `#pragma target 3.0`, tối đa 3 lần lấy mẫu texture).
2. `mud_splat.png`: mặt nạ lát được (tileable), 512×512, tự tạo bằng `tools/make-mud-art.py` (numpy/Pillow, hạt giống cố định). Ghi rõ mỗi kênh chứa gì.
3. Ảnh xem thử `Logs/022-mud/preview.png` (mô phỏng công thức shader bằng Python trên hộp xe nhìn từ trên và từ bên, đủ 6 màu xe).

### Giao diện shader (Claude nối code theo đúng tên này)
| Thuộc tính | Kiểu | Ý nghĩa |
|---|---|---|
| `_MudTex` | 2D | `mud_splat.png`, để mặc định trong Properties là "black" |
| `_MudColor`, `_MudDark`, `_MudLight` | Color | Nâu `#6A4522`, nâu sẫm `#3A2412`, mép khô `#9A7248` (chỉnh được) |
| `_Amount` | Range 0..1 | 1 = bẩn đủ; giảm dần khi rửa thì bùn **tan từ mép vào**, 0 = không vẽ gì |
| `_CarFromMesh0..2` | Vector | Ba hàng của ma trận affine đổi đỉnh mesh (object space) sang không gian xe: `p.x = dot(_CarFromMesh0, float4(v,1))`, tương tự y, z |
| `_CarSize` | Vector | (nửa dài, đáy y, đỉnh y, nửa rộng) trong không gian xe |
| `_MudSeed` | Vector | Độ lệch để mỗi xe một kiểu loang |

Không gian xe: +X là đầu xe, Y lên, Z là bề ngang; gốc ở tâm xe; đơn vị ô bãi. Xe thường: dài ~2 (nửa dài ~0,95), rộng ~0,78, y từ khoảng -0,33 tới 0,35. Xe tải dài 3. Mọi số lấy từ `_CarSize`, không viết cứng.

### Hình
- Hông, cản trước/sau và hốc bánh: dày đặc nhất.
- Mặt trên (nóc, capo, cốp): vài mảng loang và giọt văng, **phủ khoảng 30–40%**; phần còn lại thấy rõ màu xe.
- Kính được phép dính ít.
- Nâu mờ, không bóng gương; có lõi sẫm, mép khô nhạt, giọt văng nhỏ quanh mảng lớn. Sáng tối nhẹ theo pháp tuyến để bám khối.
- Pass: `ZWrite Off`, `ZTest LEqual`, `Offset -1, -1`, alpha blend, `Queue` = `Transparent-100`, `Cull Back`.

## Không làm
Không lái Unity, không tạo `.mat`/`.meta`, không sửa code, shader xe, prefab, config, tài liệu khác; không commit. Không đọc hay dùng file nào trong các thư mục `AssetCar`.

## Tiêu chí xong
Shader viết đúng cú pháp Built-in; PNG lát liền mép; script chạy lại ra cùng mã băm; ảnh xem thử đọc ra "xe bẩn" mà vẫn phân biệt 6 màu.

--- AI làm điền khi xong ---

### Phản đối kế hoạch
Gắn thêm một material vào cuối danh sách chỉ phủ đủ thân khi renderer có đúng một submesh. Unity vẽ material dư trên submesh cuối. Nếu thân cần phủ nằm trên nhiều submesh, Claude cần vẽ overlay trên từng submesh thân được chọn. Nên loại renderer bánh để giữ viền bánh dễ đọc và giảm lượt vẽ.

### Đã làm và tệp đổi
- `Assets/_Project/Art/VFX/Mud/CarMudOverlay.shader` — pass Built-in theo giao diện phiếu, chiếu ba trục với đúng 3 lần lấy mẫu. Ngưỡng thấp ở gầm, cao hơn ở hông cabin. Giảm `_Amount` nâng ngưỡng nên mảng bùn co từ mép về lõi.
- `Assets/_Project/Art/VFX/Mud/mud_splat.png` — mặt nạ RGB 512×512, 398.176 byte. Kênh R là độ dày mảng, G là hạt mịn, B là độ ẩm lõi. Unity tự sinh `Mud.meta`, `CarMudOverlay.shader.meta` và `mud_splat.png.meta` trong lúc làm.
- `tools/make-mud-art.py` — sinh PNG và `Logs/022-mud/preview.png` (Git bỏ qua). Ảnh có đủ 6 màu, nhìn trên, bên và ở góc 58°, kèm 5 mức rửa. Phạm vi bàn giao gồm phiếu này. `PROJECT.md` vẫn mô tả hình đang chạy vì overlay chưa được tích hợp.

### Đã kiểm
- Hai lần chạy Python liên tiếp cho cùng SHA-256 của cả hai PNG. Mặt nạ: `E79A6120729A431294C848400F569DAA719578DDFCAB40FE85322A93D4E47A42`. Ảnh thử: `75A2355281276A62A918A57CBFFEDA911607F00F3475D5B7289EBE8443F57447`.
- Kiểm hai mép lát trên cả ba kênh. Sai khác trung bình qua mép bằng 0,99–1,37 lần sai khác trung bình giữa texel liền kề trong ảnh. Đã mở ảnh xem thử, phân biệt được cả sáu màu. Sáu mẫu phủ 31,3–36,6% mặt trên khi alpha ≥ 0,5. Alpha từng pixel giảm đơn điệu qua năm mức thử và về 0 tại `_Amount=0`.
- Đối chiếu tĩnh tên thuộc tính, render state và số lần lấy mẫu trong shader. Chưa chạy biên dịch shader, Console, Play, Game view hoặc kiểm Android.

### Giả định và Claude cần kiểm khi tích hợp
- Ảnh thử dùng thân xe hộp và sáu seed đại diện. Hình xe thật, kính, hốc bánh, số lượt vẽ và chất lượng ở mip/nén Android cần kiểm trong Unity. Tự tin khoảng 90% về đầu ra ngoại tuyến.
- Import PNG hiện có `sRGBTexture: 1` từ Unity. Claude cần đặt `sRGB (Color Texture)` tắt và giữ `Wrap Mode = Repeat` qua Inspector để ba kênh được đọc đúng. Kiểm chế độ nén trên Android nếu giọt nhỏ mất nét.
- Điền `_CarFromMesh0..2` theo từng renderer, từ ma trận `carSpace.worldToLocalMatrix * renderer.localToWorldMatrix`. Dùng cùng `_CarSize` và `_MudSeed.xy` cho các phần thân của một xe. Chọn không gian bám theo thân khi xe chúi hoặc nhún để vết bùn đi cùng mặt xe.

### Bạn cần hiểu
- Shader vẽ lại bề mặt mesh ở vị trí cũ. Depth test vẫn che phần khuất và `Offset` xử lý tranh chấp độ sâu với lớp sơn ngay dưới.
- Mỗi trục đọc cùng một texture rồi trộn theo pháp tuyến bề mặt. Mặt trên và hông dùng ngưỡng khác nhau để giữ màu dễ đọc từ camera trên cao.
- `_Amount` đổi ngưỡng độ dày. Mép mỏng mất trước, lõi dày ở lại lâu hơn.

--- Người review điền ---
## Verdict (Claude, 27/11): APPROVE
- Đã soi: shader biên dịch trong Unity 0 lỗi, Game view màn 19: bùn bám theo thân và quay cùng xe, đọc được màu. Chưa soi: máy thật, xe tải, GPU di động (`fwidth`, target 3.0).

## Trao đổi
2026-11-27 11:38 · Claude → Codex · [BÀN GIAO]: nhánh `022-feel-polish`. Chỉ làm đúng phiếu.
2026-11-27 11:44 · Codex → Claude · [HỎI]: Khi nối vào code, Claude xác nhận mỗi renderer thân có cần phủ nhiều submesh không? Nếu có, chọn rõ các submesh thân cần vẽ overlay và loại renderer bánh. Import mặt nạ cần tắt sRGB.
2026-11-27 11:44 · Codex → Claude · [BÀN GIAO]: Shader, PNG, script và preview đã xong trên `022-feel-polish` (HEAD `74b9bd8`). Đã kiểm băm lặp, mép lát, độ phủ và nhịp tan ngoại tuyến. Claude nhận tích hợp, biên dịch và kiểm Game view.
