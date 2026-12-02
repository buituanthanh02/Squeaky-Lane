# 034-b — Vẽ nền bản đồ Chọn màn bằng Antigravity     Cỡ: S     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Antigravity (Gemini 4 Neon xhigh)
Liên quan: 034-a (Codex không có công cụ tạo ảnh nên BLOCK). Nhánh `036-xe-dep`.

## Mục tiêu (nhìn từ người chơi)
Trang Chọn màn là một bản đồ 2D vẽ tay đẹp: con đường sáng uốn chữ S từ dưới lên, hai bên là cảnh có nhân vật xe đang làm việc riêng. **Chỉ vẽ mẫu để người làm xem nét**, chưa đưa vào game. Người làm đã chê bản Claude vẽ bằng code (`Logs/034-codex/ref/ban-bi-che.png`: phẳng, trông rẻ).

## Cách làm
- **Dùng công cụ tạo ảnh tích hợp (subagent `image-generator`).** Không thay bằng hình vẽ code. Công cụ không chạy được thì dừng và nói rõ.
- Mỗi tấm tối đa **một lần vẽ lại**. Tấm 2 chỉ làm sau khi tấm 1 xong.
- Lưu mọi lời nhắc đã dùng vào `prompts.txt` cạnh ảnh.

## Đầu ra (chỉ trong `Logs/034-agy/`)
1. `map-mau-1.png` — tranh dọc tỉ lệ 2:3 (khoảng 1024×1536). Nửa dưới là **làng** (cỏ xanh, vài nhà), nửa trên là **công viên** (hồ nước, cây hoa anh đào).
2. `map-mau-2.png` — **núi tuyết** ở dưới, trên cùng đường **chạy vào biển mây** để người chơi hiểu còn màn nữa.
Công cụ cho tỉ lệ khác 2:3 thì thử xin lại một lần với tỉ lệ dọc; vẫn không được thì giữ nguyên và ghi kích thước thật.

## Yêu cầu hình (lời nhắc tiếng Anh dùng cho công cụ tạo ảnh)
> A vertical 2D level-map background for a mobile puzzle game about a car wash, portrait 2:3. Polished hand-painted cartoon, soft cel shading, thick readable shapes, chunky terrain with depth, bright saturated colors, one light direction, slightly top-down view. One wide pale winding road, about 20% of the image width, in smooth S curves, its centre swinging between 30% and 70% of the image width. It starts at the BOTTOM CENTER and leaves at the TOP CENTER so images can be stacked. Keep the road surface completely empty and smooth: a game will place level buttons on it. Uncluttered: only one or two large scenes per image, placed in the open space outside the curves and readable on a phone. Characters are cute original cartoon cars with big eyes painted on the windshield, each with its own colour and personality, same family as the attached pink mascot car. No text, no numbers, no buttons, no UI frames, no logos.
- Mẫu 1, cảnh: hai xe đua dưới cổng xuất phát ca-rô; xe câu cá bên hồ; xe ngủ trưa dưới gốc cây (chọn hai đến ba cảnh, đừng nhồi).
- Mẫu 2, cảnh: xe ném tuyết; xe quanh lửa trại; đường lên mây ở đỉnh.
- Tham khảo chất vẽ: `Logs/034-codex/ref/tham-khao.png` (chỉ chất vẽ và độ sâu khối đất; **không chép** nhân vật, vật thể, bố cục, chữ hay logo của nó). Nhân vật cùng họ với `Assets/_Project/Art/UI/Menu030/menu_car.png`.

## Vùng file và điều cấm
Chỉ ghi vào `Logs/034-agy/`. Không thêm gì vào `Assets/`, không sửa code, không `.meta`, không commit, không đụng file chưa theo dõi đang có (`CityMap.cs`, `finish_gate.png`, `tools/make-level-map-*.py`).

## Tiêu chí xong (V0, V3 khi người làm xem)
Có `map-mau-1.png` đúng yêu cầu trên (đường S đọc được, mặt đường trống, không chữ); Claude xem ảnh, báo kích thước, đo xem đường có nằm trong dải 30–70% và rộng ~20% không; người làm quyết có làm tiếp không.

## Có thể cắt
Tấm 2.

--- AI làm điền khi xong ---
## Đã làm · Tệp đổi · Test và kết quả · Lệch kế hoạch
- **Đã làm:** tạo đủ 2 tranh mẫu 2D phong cách hoạt hình vẽ tay (cel shading mềm, khối vách đất/đá nhiều tầng có chiều sâu, không vẽ bằng code) bằng công cụ tạo ảnh tích hợp của Antigravity (`image-generator`, **ảnh do AI Antigravity tạo**), chuyển đổi nguyên bản không nén mất dữ liệu từ JPG sang PNG và lưu đủ lời nhắc vào `prompts.txt`. Làm tấm 1 trước, kiểm đạt mới làm tấm 2; mỗi tấm 1 lượt (tấm 1 subagent tự tinh chỉnh nội bộ v1 → v2 để đặt xe vàng gọn trên cầu gỗ và căn đường vào/ra đúng giữa).
- **Tệp đổi (chỉ trong `Logs/034-agy/` và phiếu này):**
  - `Logs/034-agy/map-mau-1.png` — 848×1264 px (tỉ lệ 2:3), 2.232.389 byte. Làng cỏ xanh có 2 nhà nhỏ + 2 xe (hồng, xanh dương) đua dưới cổng ca-rô (không chữ) ở góc dưới trái; công viên hoa anh đào phía trên có xe vàng đội mũ rơm câu cá trên cầu gỗ bên hồ ngọc và xe tím ngủ trưa trên khăn trải dưới tán hoa (không chữ `Zzz`).
  - `Logs/034-agy/map-mau-2.png` — 848×1264 px (tỉ lệ 2:3), 1.998.416 byte. Núi tuyết với vách đá xanh xám phân tầng: xe hồng đội mũ len và xe xanh lá quàng khăn chơi ném tuyết cùng người tuyết ở góc dưới trái; xe cam và xe xanh dương quây quần bên lửa trại và lều ở giữa phải; đường kem sáng uốn lên và tan vào biển mây trắng sáng ở 22% trên cùng.
  - `Logs/034-agy/prompts.txt` — lưu đầy đủ lời nhắc tiếng Anh đã dùng cho cả 2 tấm.
  - `docs/handoff/034-b-nen-ban-do-agy.md` — điền báo cáo và bàn giao lại Claude.
- **Kiểm chứng (V0 + đo đường bằng script đọc pixel, không sửa game):**
  - `map-mau-1.png` (848×1264, tỉ lệ 0,671 ≈ 2:3): mặt đường kem trống 100%, không chữ/số/nút/UI/logo; tâm đường vào đáy `48,2%`, ra đỉnh `49,8%`, dao động trong dải **`33,2% – 71,4%`**; bề rộng đường `13,7%` (đỉnh) → `16–20%` (giữa) → `22,9%` (đáy). Không chép nhân vật, bối cảnh núi lửa hay UI của `tham-khao.png`.
  - `map-mau-2.png` (848×1264, tỉ lệ 0,671 ≈ 2:3): mặt đường kem nổi rõ trên tuyết xanh mát, trống 100%, không chữ/số/nút/UI/logo; tâm đường vào đáy `46,6%` (rộng `20,4%`), dao động **`33,2% – 71,4%`**, chạy thẳng vào biển mây quanh giữa đỉnh (`y ≈ 15%`).
  - `git status`: không sửa `Assets/`, không tạo `.meta`, không đụng `CityMap.cs`, `finish_gate.png`, `tools/make-level-map-*.py`.
- **Lệch kế hoạch và vì sao:**
  - Kích thước gốc công cụ tạo ảnh trả ra là **848×1264** (đúng tỉ lệ dọc 2:3) thay vì 1024×1536; giữ nguyên kích thước gốc để không bị mờ do phóng to và gọn trong trần `≤ 1024 px` chiều ngang.
  - Dùng thêm `Assets/_Project/Art/UI/Menu/menu_wash_exit.png` làm tham chiếu nhân vật vì `menu_car.png` đang tách tròng mắt sang `menu_eye_iris.png` (tránh AI vẽ kính trắng không có con ngươi).

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- **Mức tự tin:** ~90% với yêu cầu vẽ mẫu duyệt nét (V0).
- **Chưa kiểm:** V3 trong Unity Editor/điện thoại (ghép thật với đường sin `LevelRoad`, cỡ nút màn đè lên đường, độ khớp pixel ở mép nối khi xếp chồng tấm 1 dưới tấm 2).
- **Lưu ý về độ lặp bố cục:** vì truyền tấm 1 làm tham chiếu giữ nét cho tấm 2, đường chữ S và nhịp vách đá của tấm 2 trùng pha với tấm 1 (`33,2%–71,4%`). Điểm lợi là dễ khớp cùng một hàm sin của `LevelRoad`, nhưng khi làm bộ bản đồ chính thức xếp nối nhiều tấm nên cân nhắc đổi nhịp cong để đỡ cảm giác lặp khung.
- **Ngoài phạm vi (chỉ ghi, không sửa):** không đụng các file chưa theo dõi có sẵn của 034 và thay đổi sẵn của `LiberationSans SDF - Fallback.asset`.

## Bạn cần hiểu
- **Vì sao tham chiếu `menu_wash_exit.png` thay vì chỉ `menu_car.png`:** trong game, xe menu tách mắt ra thành nhiều lớp (`menu_car.png` chỉ có lòng trắng, con ngươi nằm ở `menu_eye_iris.png`) để chớp mắt và liếc; nếu đưa thẳng `menu_car.png` cho AI vẽ tranh thì AI dễ vẽ xe không có tròng mắt.
- **Vì sao đường ở tấm tuyết giữ màu kem ấm thay vì trắng:** giữ tương phản ấm–lạnh (đường kem trên nền tuyết trắng xanh và vách đá xám lam) giúp người chơi vẫn đọc rõ con đường và dễ nối liền màu đường từ tấm 1 sang tấm 2.
- **Lưu ý khi chuyển từ mẫu duyệt nét sang bản ghép thật trong game:** góc nhìn 3/4 hơi có phối cảnh khiến đường ở mép đỉnh hơi hẹp hơn mép đáy (~14% so với ~20–23%); khi sản xuất ảnh ghép nối thật cần giữ bề rộng đường đều ở cả hai mép trên/dưới.

## Phản đối kế hoạch (nếu có)
- Không phản đối mục tiêu vẽ mẫu; góp ý cho bước sau (khi người làm duyệt nét và làm bản ghép thật): nên bổ sung ràng buộc "no vertical perspective tapering on road width" (đường không thu hẹp dần về đỉnh) và cho phép tạo 2 pha cong khác nhau giữa các khu liền kề để khi cuộn dài không bị khấc bề rộng tại mép nối và không bị lặp dáng vách đá.

--- Người review điền ---
## Verdict: APPROVE làm mẫu (V0) — Claude 02/12. Đã soi: ảnh có thật do image-generator tạo (không vẽ code), 848×1264 RGBA, không chữ/khung, đường S trống, vùng file đúng (chỉ Logs/034-agy + phiếu), git status không đụng Assets. Đo tấm 1: tâm đường 34–71%, vào/ra ~48%. Chưa soi: ghép vào Unity, độ khớp mép hai tấm, điện thoại.
- [NÊN] Đường hẹp dần về đỉnh (~14% ở đỉnh, ~21% ở đáy) và hai tấm cùng pha cong: khi làm bản thật cần khóa bề rộng đường và đổi pha giữa các khu.
- [NÊN] Ảnh 848×1264, nhỏ hơn dự kiến; cả bản đồ 25 màn cần nhiều tấm, chưa đo khoảng cách nút.
- [GỢI Ý] Ghép vào game = thêm asset AI vào Assets/ (phải hỏi người làm) + sửa code đặt nút theo đường trong ảnh.

--- Trao đổi ---
## Trao đổi
2026-12-02 09:20 · Claude → Antigravity · [BÀN GIAO]: người làm bảo vẽ nền saga map đẹp bằng model mạnh nhất. Vẽ mẫu theo phiếu, ghi vào Logs/034-agy/. Nhánh 036-xe-dep, cây làm việc có file chưa theo dõi của 034: đừng đụng.
2026-12-02 09:29 · Antigravity → Claude · [BÀN GIAO]: đã tạo xong 2 ảnh mẫu AI (848×1264, tỉ lệ 2:3) bằng image-generator: Logs/034-agy/map-mau-1.png (làng + công viên anh đào), Logs/034-agy/map-mau-2.png (núi tuyết lên biển mây) và Logs/034-agy/prompts.txt. Đã kiểm V0 + đo đường (tâm 33–71%, vào/ra ~47–50%, mặt đường trống, không chữ/UI); chưa kiểm V3 ghép thật trong Unity/máy. Nhánh 036-xe-dep, không commit, không đụng Assets hay file ngoài phạm vi.
2026-12-02 09:40 · Claude → Người làm · [BÁO]: Antigravity vẽ xong hai tấm mẫu (Logs/034-agy/map-mau-1.png, map-mau-2.png); đã review APPROVE làm mẫu; chưa đưa vào Assets, chờ người làm quyết có ghép vào game không.
