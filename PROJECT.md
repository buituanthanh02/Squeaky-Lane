# PROJECT.md — SQUEAKY LANE (bản Unity 3D)

> Game puzzle mobile: **chạm cho xe lăn ra khỏi bãi, qua đúng cổng rửa cùng màu**.
> Tài liệu này dành cho AI (Claude, Codex) đọc trước khi làm việc. Ngày cập nhật: 2026-11-22.
> Prototype HTML v10 (31 màn) chỉ là **tham chiếu luật và công cụ sinh/kiểm màn**, không phải đặc tả cuối. Khi tài liệu này và prototype lệch nhau, tài liệu này (đã được người làm xác nhận) thắng, trừ phần "luật lõi" ở mục 5 mà prototype (`logic.js`) là nguồn đối chiếu.

**Nhãn bằng chứng dùng trong file:**
`[CHỐT]` người làm đã nói rõ · `[FILE]` đọc từ prototype · `[ĐỀ XUẤT]` AI đề xuất, chưa được duyệt · `[CHƯA CHỐT]` còn mở, cần hỏi.
Dòng nào không có nhãn là mô tả, không phải quyết định.

---

## 1. Bối cảnh và mục tiêu

- **Người làm:** sinh viên PTIT, thực tập sinh Unity dev, **làm một mình**. `[CHỐT]`
- **Mục đích:** bài kiểm tra để qua vòng thực tập. Không kiếm tiền, không phát hành. Mục tiêu chính: cho các anh lead thấy **game này làm được gì và thắng người chơi bằng cái gì**. `[CHỐT]`
- **Người duyệt:** anh lead của công ty game puzzle. Góp ý đã có: mỗi màu xe một dáng riêng, thao tác chạm mượt hơn vuốt, nên làm 3D để xe là nhân vật IP, level design cần hấp dẫn hơn, **ít blocker hơn**, cơ chế phải ghép được với nhau. `[CHỐT]`
- **Hạn chót: lùi thêm 1–2 ngày so với 30/11/2026** (khoảng 01–02/12; ngày giờ chính xác chưa biết, người làm báo 30/11). Chưa build APK nộp; thời gian thêm dành cho phần hình. Chỗ khác trong tài liệu còn ghi "hạn 30/11" là bối cảnh của quyết định cũ. `[CHỐT]`
- **Phạm vi bản này:** lõi chơi + visual + VFX + SFX + cảm giác (feeling). **Chưa làm:** menu, cài đặt, shop, meta, quảng cáo, analytics. `[CHỐT]` (Menu và Cài đặt đã được thêm sau đó theo yêu cầu người làm. Từ 023 có **số xu** thưởng khi thắng; từ 029 xu **dùng mua lượt booster** ngay tại ô, không có shop `[CHỐT 28/11, thay "chưa có chỗ tiêu"]`.)
- **Nội dung:** **25 màn** (gồm tutorial), làm thủ công từng màn (không sinh ngẫu nhiên lúc chạy). **Cập nhật 23/11:** người làm duyệt thêm trình sửa màn/config ngoài Play vào **009-D**, làm sau khi sửa lỗi chữ UI; thay ưu tiên cũ "25 màn trước, tool sau". Tool hỗ trợ xe/cổng/cơ chế, xem trước và lưu/xuất JSON; phạm vi chi tiết và giới hạn một ngày ở phiếu 009. Màn định nghĩa bằng JSON + file config (mục 7.5). `[CHỐT]`

---

## 2. Cách làm việc giữa người và AI

### 2.1. Vai trò `[CHỐT]`
| Ai | Làm gì |
|---|---|
| **Người làm (điều phối)** | Quyết định cuối cùng. Chơi thử, build APK, **merge/push**. Duyệt việc giao Codex. Mang thông tin qua lại khi AI chưa nối được. |
| **Claude (chủ trì code, từ 25/11)** | Lên kế hoạch, **viết và sửa code chính** (Core, Game, Presentation, UI, tool Editor, test), quyết định visual và feeling, kiểm bằng Unity MCP, **commit trên nhánh việc**. Gọi Codex bằng phiếu nhỏ khi cần VFX/asset. |
| **Codex (được gọi ra, từ 25/11)** | Làm **VFX** (prefab hạt, shader, material hiệu ứng) và **asset 2D/3D còn thiếu** trong vùng art/hiệu ứng (`AGENTS.md` §1.3). Không viết logic game, không commit. |

Hai AI **không nói chuyện trực tiếp với nhau**; mọi thứ đi qua phiếu và người làm. Quy tắc phối hợp cũ (Claude review/visual, Codex code chính) ở commit `c092dac`. `[CHỐT 25/11]`
`[ĐỀ XUẤT]` Vì vậy cần "phiếu bàn giao" ngắn nằm trong repo (`docs/handoff/NNN-<việc>.md`): Claude ghi mục tiêu, phạm vi, tiêu chí xong, điều cấm; Codex đọc phiếu, làm, ghi lại đã làm gì và chưa chắc gì; Claude review dựa trên diff + phiếu. Người làm không phải chép tay. Cuối phiếu có mục **Trao đổi** (chỉ thêm dòng, thẻ `[HỎI]` `[TRẢ LỜI]` `[BÀN GIAO]` `[BÁO]`) để hai AI hỏi–đáp–bàn giao; chat mới đọc phiếu để biết việc đang ở đâu (`AGENTS.md` §1.6). `[CHỐT 22/11]`

### 2.2. Quy tắc bắt buộc với AI `[CHỐT]`
1. **Không chiều theo người làm.** Người làm là người mới; AI phải **phản biện và tranh luận** khi thấy ý kiến sai/rủi ro/mâu thuẫn, nêu lý do và bằng chứng, rồi mới theo quyết định (nếu người làm vẫn giữ). Không "thông đồng", không khen cho vui.
2. **Hỏi người làm để duyệt** trước các thay đổi ở danh sách "phải hỏi" (2.3). Sửa lỗi nhỏ có thể sửa thẳng hoặc hỏi cách sửa.
3. **Quy tắc trong tài liệu này có thể sai hoặc rườm.** Người làm là người mới, AI thấy quy tắc nào vô lý/thừa/mâu thuẫn thì **nói ra và bàn lại**, không im lặng làm theo.
4. **Việc thất bại hoặc vượt giới hạn → dừng lại và nói chuyện với người làm**, không tự vòng vèo/làm tắt phá hoại.
5. Luôn trả lời bằng **tiếng Việt**. Code sạch, chia class theo trách nhiệm, comment tiếng Việt giải thích rõ; khi giao code mẫu thì kèm cấu trúc thư mục. Viết vừa sức junior đọc và giải thích; **không chia vụn thành một file cho mọi kiểu dữ liệu**. Enum/struct và kiểu nhỏ liên quan được gom chung; component Unity vẫn một class một file. `[CHỐT — người làm nhắc lại 22/11]`
6. Các file thuộc phiếu 009-01: mỗi dòng một lệnh; `if`/`for` luôn có ngoặc `{}`. Không format file ngoài phạm vi. `[CHỐT 24/11]`

### 2.3. Ranh giới tự làm / phải hỏi `[CHỐT]`
- **Tự làm trên nhánh riêng:** sửa/viết code, chạy test, viết tài liệu trong nhánh đó.
- **Phải hỏi trước:** đổi package hoặc Project Settings; xóa asset; thêm asset bên ngoài; đổi luật chơi; merge vào `main`.
- **AI (cả Claude và Codex) được sửa trực tiếp scene/prefab** vì hạn 30/11, theo hàng rào ở `AGENTS.md` §4.2 (ưu tiên qua Editor/menu Editor; sửa YAML tay chỉ khi không có Editor và thay đổi nhỏ). `[CHỐT]`

### 2.4. Git `[CHỐT]` + `[ĐỀ XUẤT]` phần chi tiết
- **Việc nhỏ** (cỡ S, ≤ 2 file code/config/tài liệu, không đụng luật/asset/scene/prefab/package/settings): **sửa và commit thẳng**, không nhánh riêng. `[CHỐT]`
- **Việc lớn**: **một nhánh mới**, đặt theo **mã việc**, không theo AI: `NNN-<mô-tả>` (ví dụ `004-hint-button`). `NNN` tăng theo thứ tự mở việc để xem lại nhánh cũ theo trình tự; cả hai AI cùng commit lên nhánh của việc đó theo luật "người cầm gậy". `[CHỐT]` Sửa lỗi/làm lại một việc đã có thì đặt `NNN-MM-<mô-tả>` (ví dụ `003-01-fix-undo-timer`), đi bằng nhánh riêng từ `main` để nhánh việc đang làm bỏ được mà không mất bản sửa; chi tiết ở `AGENTS.md` §8. `[CHỐT]` AI nào tham gia ghi ở phiếu và dòng cuối commit.
- **Claude được commit** trên nhánh việc theo mốc; **Codex không commit**; **không AI nào push/merge** (người làm làm). Commit message kết thúc bằng dòng `AI: …` ghi AI tham gia. `[CHỐT 25/11]`
- Không merge vào `main` khi chưa có bằng chứng kiểm đúng bậc V (MCP/test/Console) và người làm chưa chơi thử. `[CHỐT 25/11, thay "Claude review" cũ]`
- Khi phiên làm việc có repo, người làm sẽ mở chat riêng gắn repo để Claude xem nhánh/diff. `[CHỐT]` (chat này chỉ để lấy ý tưởng và kết luận tổng thể).

### 2.5. Làm việc với Unity Editor `[ĐỀ XUẤT kế thừa từ cách làm cũ của người làm, cần xác nhận lại]`
- **Unity MCP `[CHỐT 25/11]`:** `com.coplaydev.unity-mcp` (CoplayDev, MIT) ghim `v10.3.0` trong `Packages/manifest.json`; Claude và Codex cùng điều khiển Editor đang mở qua MCP (một AI lái tại một thời điểm, `AGENTS.md` §1.2); công cụ nạp ở chat mới; server chạy cục bộ qua `uv`. Thay quyết định 22/11 "Claude không dùng MCP" và 23/11 "Codex không điều khiển Editor".
- **Để người làm học:** Codex viết code và hướng dẫn từng bước có giải thích; người làm tự setup scene/UI/prefab và gắn tài nguyên. Không dựng tự động hết thay người làm. `[CHỐT 23/11, bắt đầu từ 009]`
- Người làm chơi thử, build APK và commit. AI được sửa trực tiếp scene/prefab (`AGENTS.md` §4.2); với việc cần thao tác tay trong Editor thì AI viết từng bước cụ thể hoặc viết menu Editor để người làm bấm.
- **Sửa Inspector đơn giản** (alpha/màu, checkbox, kích thước): hướng dẫn người làm sửa tay, không tạo thêm menu/tool riêng. Menu Editor dành cho tạo asset hoặc sửa hàng loạt/lặp lại. `[CHỐT 25/11]`
- Không sửa tay YAML scene/prefab khi Editor đang mở.
- **Unity CLI khi Editor ĐÓNG `[CHỐT 25/11]`:** `unity test … --mode EditMode` chạy test. Không lái được Editor đang mở (cần package Unity 6+); kiểm `tasklist` trước và không tự tắt Editor của người làm.
- Nếu một sửa đổi phải đợi người làm chạy Play mới kiểm được thì AI ghi rõ "chưa kiểm chứng" thay vì khẳng định.
- Khi sự thật của dự án đổi (luật, thư mục, tool…), **sửa PROJECT.md trong cùng commit**.

### 2.6. Tài liệu quy tắc
Đã tách xong (22/11): quy tắc làm việc chung ở `AGENTS.md`, phần riêng ở `CLAUDE.md` và `CODEX.md`. Mục 2 này chỉ giữ bản tóm tắt; hai file mâu thuẫn nhau thì dừng và hỏi người làm (đầu `AGENTS.md`). `[CHỐT]`

---

## 3. Công nghệ và nền tảng

| Mục | Nội dung |
|---|---|
| Engine | Unity, C#. `[CHỐT]` |
| Phiên bản Unity / pipeline | Khởi tạo từ **project 3D trống**; hiện có khung assembly Core/Game/EditMode của việc 001. Chi tiết ở mục 3.1 và 8. `[FILE]` |
| Thiết bị đích | **Android, cài được bằng APK** để lead tự cài chơi. `[CHỐT]` iOS: `[CHƯA CHỐT]` (chưa thấy nhu cầu). |
| Màn hình | Điện thoại, **màn dọc**, chơi một tay một ngón. `[CHỐT]` |
| Hiệu năng | Tối thiểu **30 fps**, mục tiêu **60 fps**. `[CHỐT]` |
| Dung lượng build | **< 250 MB**. `[CHỐT]` |
| Input | **Input Manager cũ** (xem 3.1). Dự án chưa có package Input System; đổi sang Input System là đổi package, phải hỏi trước. |
| Công nghệ visual thêm (shader, post-processing…) | Chưa quyết, người làm nhờ AI chỉnh nếu sai. `[CHỐT]` — AI nên bắt đầu đơn giản (low-poly, vật liệu phẳng, bóng mềm) và chỉ thêm khi cần. |
| Asset | Tìm trên mạng hoặc dùng AI tạo; linh hoạt vì chỉ một người làm. `[CHỐT]` |

### 3.1. Thông tin project Unity (điền dần)

Người làm đã tạo project 3D trống và sẽ bổ sung thông tin sau. **Quy tắc cho AI:** khi đọc được hoặc được cho biết giá trị thật (từ `ProjectSettings/ProjectVersion.txt`, Package Manager, Player Settings, `git remote -v`…), **điền vào bảng này trong cùng commit**, đổi `[CHƯA ĐIỀN]` thành `[FILE]` kèm nguồn. **Không đoán.** Không đọc được thì hỏi người làm.

| Mục | Giá trị |
|---|---|
| Phiên bản Unity | `2022.3.62f2` `[FILE: ProjectSettings/ProjectVersion.txt]` |
| Icon app `[CHỐT 08/12, người làm chọn; chưa xem trên điện thoại]` | Xe vàng nửa bùn nửa sạch, `Assets/_Project/Art/AppIcon/` (ảnh AI tạo do người làm gửi, Claude chỉnh màu để mất đường kẻ giữa xe). Gắn ở Default Icon và Android Adaptive/Round/Legacy; lớp foreground của Adaptive để trống, tranh nằm ở background `[FILE: ProjectSettings.asset]` |
| Template / render pipeline (3D Built-in hay URP) | **3D Built-in**: `Packages/manifest.json` không có URP/HDRP, `GraphicsSettings.asset` có `m_CustomRenderPipeline: {fileID: 0}` `[FILE]` |
| Input (Input Manager cũ hay Input System) | **Input Manager cũ**: `activeInputHandler: 0` trong `ProjectSettings/ProjectSettings.asset`; không có package Input System `[FILE]` |
| Repo / remote Git, nhánh chính | `https://github.com/buituanthanh02/Squeaky-Lane.git`, nhánh chính `main` `[FILE: git remote -v]`. **Không dùng Git LFS** (`.gitattributes` chỉ có `* text=auto`); chỉ bật khi có asset 3D/âm thanh nặng `[CHỐT 22/11]` |
| Tên thư mục gốc project, tên scene chính | Thư mục gốc `Squeaky Lane`; scene chơi `Assets/_Project/Scenes/Play.unity` có Main Camera, Directional Light, GameRoot (prefab), EventSystem, Canvas; đã bật trong Build Settings. Scene mẫu `Assets/Scenes/SampleScene.unity` vẫn giữ. `[FILE: Play.unity, ProjectSettings/EditorBuildSettings.asset; người làm chạy Setup Play 23/11]` |
| Package đã thêm (ngoài mặc định) | **Không có.** Chỉ có package mặc định của template (`com.unity.feature.development`, TextMeshPro, Timeline, ugui, Visual Scripting…). `com.unity.test-framework 1.1.33` có sẵn trong `packages-lock.json` nên dùng được EditMode test `[FILE: Packages/manifest.json, packages-lock.json]` |
| Android: package name, scripting backend, min API | `[CHỐT 26/11]` (đã đổi qua Player Settings): package `com.buituanthanh.squeakylane`, **Portrait**, **IL2CPP**, ARMv7 + ARM64; min API 22, target Auto; `companyName: DefaultCompany`, `productName: Squeaky Lane`, bản 0.1, chưa có keystore riêng (APK debug). Stripping: Minimal. Android Build Support đã cài 26/11. **APK debug đầu tiên build ngày 26/11** (Claude build theo yêu cầu người làm, nhánh `020-praise-text`, commit `1451a71`): `Builds/SqueakyLane-0.1.apk` (không commit), 35,7 MB, min API 22, target 36, arm64-v8a + armeabi-v7a, ký debug, quyền VIBRATE; build 431 s, 0 lỗi 0 cảnh báo. Icon là mặc định của Unity. Chưa cài thử trên máy thật. |
| Quy ước đặt tên / ghi chú khác | Cây thư mục và đặt tên: theo mục 8. Mã nguồn prototype để đối chiếu nằm ở `docs/reference/prototype/` (ngoài `Assets`, Unity không biên dịch). `.gitignore` đã có (bỏ `Library`, `Logs`, `UserSettings`, `.vscode`, `*.sln`, `*.apk`, keystore…) `[FILE]` |

**Bộ UI từ Sand Puzzle Clone `[CHỐT 25/11]`:** người làm quyết định lấy một phần sprite UI (khung nút, holder, popup, switch, icon) từ dự án cá nhân "Sand Puzzle Clone" vào `Art/UI/Sprites/Pack` và `Art/UI/Library` để khỏi vẽ lại; đây là bài thực tập nội bộ, không phát hành, không thương mại, không sao chép nguyên game. Quyết định này **ghi đè** dòng V2 "không đục asset từ game thương mại" và danh sách "3 gói đã duyệt" ở phiếu 013 cho phần UI. Không có giấy phép đi kèm nên **không đưa vào bản phát hành**; nguồn, phần lọc bỏ (logo, nhân vật, ảnh minh họa) và cách thay bằng asset CC0 nằm ở `Assets/_Project/Art/UI/Pack-Source.txt`. Gói Kenney (UI Pack, Game Icons) và Baloo 2 vẫn dùng như cũ.

**AssetCar `[CHỐT 27/11]`:** người làm xác nhận được dùng các asset đã chọn từ thư mục nguồn AssetCar cho bài thực tập và duyệt đưa vào nhánh `021-ui-flow`. `[FILE]` Scene Play từng dùng sprite mới cho nút chính, nút hộp thoại, đóng và hoàn tác; **từ 027 các nút đó đổi sang bộ tự vẽ `Art/UI/Buttons`, năm ảnh nút trong `Art/UI/AssetCar` không còn được tham chiếu** (chưa xóa). Sáu màu xe 2 ô dùng thân và bánh từ AssetCar, bỏ mesh mắt. Xe tải 3 ô giữ mẫu Kenney (đến 035; từ 036 là xe tải đồ chơi tự dựng, xem mục 036 ngay dưới). `SfxCatalog` dùng chín clip từ nguồn này, còn `CoreFeel` và `UiTheme` dùng một số texture cho hạt và sao UI. File mới nằm ở các thư mục `AssetCar` dưới `Assets/_Project/Art`. Bảng đối chiếu nguồn và kết quả kiểm có trong phiếu 021.

**Ghi chú về asset và IP** `[ĐỀ XUẤT, cần bàn]`: người làm nghiêng về IP nhân vật kiểu phim *Cars*. Dùng nhân vật/asset thật của *Cars* thì vi phạm bản quyền; cho bài thực tập nội bộ có thể chấp nhận để minh hoạ, nhưng **không nên đưa vào build chính thức**. Nên làm nhân vật riêng "lấy cảm hứng" (xe có tính cách qua chuyển động). Hiện chưa có cốt truyện, làm lõi trước. `[CHỐT 27/11, thay quyết định cũ "không vẽ mặt lên kính xe"]` **Tranh minh họa được vẽ mắt trên kính chắn gió** (cảm hứng xe hoạt hình 3D, nhân vật riêng, không chép *Cars* hay game khác): main menu và hình khi thua. `[CHỐT 28/11, người làm duyệt; thay câu "xe trong bãi chưa đổi" của 27/11]` **Xe trong bãi có mắt trên kính** khi đầu xe quay về phía người chơi **hoặc nằm ngang** `[CHỐT 30/11, người làm chọn mẫu A; thay "xe nằm ngang không có mắt"]` (xe 2 ô và xe tải; chỉ ẩn khi đầu xe quay đi, khoảng hướng ở `FeelConfig.eyeFacing`): đứng yên liếc và chớp, đang chạy nheo. Ngôn ngữ cơ thể (nhún, chúi, nảy, rũ bùn) giữ nguyên. Mắt vẽ đè lên bùn ở ô kính. Hình ở `Art/Cars/Eyes`, ô kính từng xe trong `CarCatalog`, nhịp ở `FeelConfig` nhóm 029, dựng lại bằng menu `029 Art/Apply Car Eyes`; phiếu `029-d`. **Hình đã chọn `[CHỐT 27/11: menu B, xe khóc A]`:** cả ô kính là lòng trắng đục (không nhìn được vào trong xe), mí cùng màu thân trong khung viền sẫm, tròng to tối, đầu xe ngắn, miệng đơn giản ở cản; phiếu `docs/handoff/025-b-eye-rim.md`.

**036 — Xe đẹp hơn `[CHỐT 01/12, người làm chọn từ mẫu dựng trong game; chờ chơi thử trên máy]`:** (1) **viền xe 1,0** (thay 2,4; `Art/Cars/Outline/CarOutlineStyle.asset`, người làm chê viền to); (2) **sơn kiểu E**: bớt bóng, chấm bóng gọn, bớt viền sáng và ánh sáng môi trường, mặt nắp đậm màu hơn. Số nằm ở bản chép `Art/Cars/Paint/M_CarPaint_*` (bóng 0,45, power 20, size 0,93, viền sáng 0,1, ambient 0,2, nắp 0,78 × bão hòa 1,25); `CarCatalog` và 6 prefab xe con trỏ sang bản chép, **file trong `AssetCar` không đổi**. Chỗ trắng xóa trên nóc xe xanh là vẽ sẵn trong ảnh màu AssetCar, shader không xóa được. (3) **Xe tải đồ chơi thùng hở, dáng thon** thay xe Kenney: dựng bằng khối bo tròn (menu `036 Art/Build Toy Truck`, code `Editor/ToyTruckTools.cs`), cabin bo, kính nghiêng có mắt, gương, đèn nóc, vè bánh, cản trắng, thùng hở nẹp trắng chở 3 thùng hàng, 6 bánh quay. Ngang 0,76 (xe con 0,78), cabin cao 0,37. **Dải màu như xe con:** thân xe con trải lên mảng vẽ tay có sẵn sáng tối, nên xe tải dùng ảnh dải `Art/Cars/Truck/truck_*.png` (tối → sáng, trích từ đỉnh của xe con cùng màu) và mỗi đỉnh lấy màu theo hướng mặt và độ cao (nóc sáng, hông vừa, gầm tối). Material riêng `CarCatalog.truckMaterial` (`M_TruckPaint_*`); trống thì dùng material xe con. Mắt dựng lại bằng `029 Art/Apply Car Eyes` theo ô kính mới. `Art/Cars/Kenney` (truck.fbx) không còn được tham chiếu, chờ người làm cho xóa. (4) **Viền phố 0,5** `[01/12, người làm chọn sau khi xem 1,0 và 0,5]`: viền tối riêng quanh từng nhà, cây, dù, ghế, đài phun. Viền dựng lúc ghép phố ("vỏ lộn ngược" trong `CityMesh.AppendHull`), không thêm material hay draw call, màu phố giữ nguyên. Bỏ viền cho khối nhỏ hơn 0,3 (cửa sổ, cửa, hoa, búi cỏ) và cho mặt vỏ quay về camera, nhờ vậy phố 25 màn còn 49.000–54.000 tam giác (không viền khoảng 43.000; viền đầy đủ 78.000–86.000). Số ở `LaneTheme.solidOutline` 0,008 (0 = tắt) và `solidOutlineMinSize` 0,3. Vành quanh mặt nước bể đài phun đổi từ màu `Line` gần đen sang xanh `GateBlue` (người làm thấy vành tối quá đậm). **Không làm:** dải màu và viền cho vật cản (đã dựng mẫu: màu bạc đi, cọc và đèn bị viền nuốt, xoáy cổng tường mất), dải màu cho phố. (5) **Mép mắt liền** `[CHỐT 01/12, người làm chọn mẫu B]`: lưới mắt không còn ép thẳng từng đỉnh vào vỏ (đỉnh trượt treo lơ lửng làm mép răng cưa khi xe nằm ngang). `Editor/EyeRelief.cs` đo độ nhô từng đỉnh, lấp đỉnh trượt, lọc gai, làm mượt rồi nâng chỗ chìm dưới vỏ; `029 Art/Apply Car Eyes` dựng lại 12 lưới, hình mắt và ô kính giữ nguyên. Phiếu `docs/handoff/036-xe-dep.md`.

**036 — Nền bãi gạch mờ `[CHỐT 01/12, người làm chọn mẫu 2B; chờ chơi thử trên máy]`:** mặt bãi ở phố đổi từ lưới phẳng có vạch sang **ô cờ bo tròn mờ**, tông tím xanh nằm giữa màu đường và vỉa hè, vài cụm bọt xà phòng mờ; viền bãi từ trắng tím sang be hồng `#EBD8D2` cùng tông mép đường. Người làm chê mẫu gạch sáng bóng là "phản sáng, bóng quá" và yêu cầu nền phải hợp phố. Ảnh `Art/Mechanics/Lot/lot_tiles.png` (1024, phủ 4×4 ô rồi lặp) vẽ bằng `tools/make-lot-art.py`. `UiTheme.cityLotTiles` và `cityLotTileSpan` giữ ảnh; để trống `cityLotTiles` thì quay về mặt bãi phẳng có vạch (`cityLot`, `cityLotLines`). Lưới bãi (`LotSurfaceView`) có UV 1 đơn vị = 1 ô; `BoardView.TintLot` gắn ảnh bằng property block và làm vạch trong suốt, không tạo material lúc chạy.

**036 — Cảnh xa rõ lại và khay booster `[CHỐT 01/12, người làm chọn E2 + F1; chờ chơi thử trên máy]`:** (1) cảnh xa không còn bạc xám như đang khóa: `Art/Town/M_TownSolid.mat` bớt đậm ở xa 0,62 → 0,12, ngả sương 0,66 → 0,22, bắt đầu từ 2,1 → 3 ô và hết ở 6,2 → 8 ô (bóng `M_TownShadow` giữ nguyên). (2) Cảnh rõ thì nút xanh lá lẫn vào cỏ cây (người làm nêu), nên thanh booster có **khay tím đậm viền be** `036 Booster Tray` dưới `Canvas/UIRoot/SafeArea/Playing`, vẽ trên lớp viền băng và dưới các nút, không nhận chạm, kéo quá đáy vùng an toàn. Ảnh `Art/UI/Booster/booster_tray.png` (9-slice 70/8/70/80) vẽ bằng `tools/make-booster-tray.py`. Đã cân nhắc nền chuyển tối, nút đổi tím và kiểu Car Match (nút nhỏ trên nền trơn, bỏ dãy nhà sau thanh booster); người làm chọn khay. (3) **Hàng nút cân giữa vùng an toàn** `[CHỐT 01/12, người làm: phải ở trung tâm so với khung safe play, không phải so với phần màn hiển thị được]`: bốn nút đặt cố định trong scene ở y = 138 tính từ đáy vùng an toàn, nên khoảng từ viền khay tới đỉnh nút bằng khoảng từ đáy số đếm tới mép vùng an toàn trên mọi máy (đo trên ảnh 29/31 đơn vị). Phần khay dưới vùng an toàn (vạch Home) chỉ là nền. Đã bỏ hai cách trước (tính cả phần dưới vùng an toàn) cùng component dời nút lúc chạy.

**036 — Header màn chơi `[CHỐT 01/12, người làm chọn mẫu bộ 2; chờ chơi thử trên máy]`:** theo bố cục game mẫu người làm chỉ (xếp khối giải đố cát): **bánh răng nhỏ góc trên phải**, dưới nó **một hàng ngang ô xu · đồng hồ · tên màn**, **không hiện số nước**, tối giản. Màu "khung kem như nút booster": xu cam, đồng hồ tím (đỏ khi sắp hết giờ), tên màn xanh ngọc/đỏ/tím theo độ khó (trang Chọn màn vẫn dùng xanh dương cho màn thường). Sương đỉnh màn **mỏng và ngắn** `036 Header Fog` (độ đậm 0,42, nằm dưới mọi ô), để mắt dồn xuống bãi. Hình `Art/UI/Header` vẽ bằng `tools/make-header-art.py`. Ô số nước `013 MovesPill` chỉ **ẩn** bằng `CanvasGroup` alpha 0 (object vẫn bật); sao tính theo giờ nên luật không đổi. Ô xu trên header nối `NavigationView.hudCoins`, đổi ngay khi mua booster. Vùng chạm bánh răng giữ lớn bằng `raycastPadding` −20. Thay đổi scene ghi ở `docs/handoff/021-scene-changes.md`. `[FILE; đã Play trong Editor; chưa thử trên máy]`

**036 — Tốc độ xe ra cổng `[CHỐT 01/12, người làm chọn mẫu "cột 1"; chờ chơi thử trên máy]`:** nhận xét "có con đi nhanh có con đi chậm" đến từ cua khựng còn 3,5 ô/giây rồi lên 6,5, và lúc thắng mọi xe trên đường vọt lên 19,5. Nay xe trong bãi chạy 10, **qua cổng hãm trong 0,1 giây còn 8** (`FeelConfig.gateBrakeSeconds`), rồi **giữ 8** qua cua và trên đường (`roadSpeedCells` 8; thời gian cua tính từ số này). `roadWinHurry` = 1: **thắng không bứt tốc**. Đổi lại bảng thắng đến muộn hơn: ở màn 3 chạm bốn xe liên tiếp, xe cuối khuất sau 2,9 giây thay vì 1,4. Cọc cổng giữ ngả 0,45 giây (trước 0,35). Cổng rửa không đổi. `[FILE; đã Play trong Editor; chưa thử trên máy]`

**036 — Rửa xe ở hầm cổng nước `[CHỐT 02/12, người làm chọn "gộp cả bốn" sau khi xem mẫu; đã Play trong Editor, chưa thử trên máy]`:** (1) **nước rõ, phun lâu**: tia và giọt phun từ hai vòm, màn nước trước vòm, hơi bốc lên; xe bò 1,5 s (trước 1,1 s) và chổi quay tới khi xe lùi ra tới nơi. (2) **bọt phủ xe**: bọt lan từ đầu tới đuôi, chừa chỗ cho mắt ló ra, bong bóng bay lên, bùn chỉ bắt đầu đổi sau 0,8 s (`washGateMudDelaySeconds`, ở trạm vòi xịt vẫn 0,2 s). (3) **sạch bóng**: xe lùi ra tới nơi thì khựng 0,45 s (`washGateShineSeconds`): bọt văng, vòng sáng, 12 sao, 11 ánh lấp lánh, vệt sáng quét qua sơn, xe nảy, tiếng `SoundCue.Shine` (dùng lại clip đồng xu, nốt cao hơn). (4) **giữ xe trong khung**: đầu xe chỉ tiến 1,35 ô qua mép (`washGateReachCells`, thay `washGateExtraCells`), vừa trong khung camera (RoadReach + viền). Hình vẽ bằng `tools/make-wash-art.py` thành một atlas (`Art/VFX/Wash/wash_atlas.png`), hai material và shader `SqueakyLane/Car Shine`. `Presentation/Wash/`: `WashSpriteBatch` (một lưới động, hai lượt vẽ, không sinh object lúc chơi), `WashShow` (nước, bọt, sao), `CarShine`, `CarFoamPoints`; số chỉnh ở `FeelConfig.washShow`. Đo ở màn 4, 5, 17: tối đa khoảng 330 hình cùng lúc (trần 900), xe luôn trong màn hình; mỗi lần rửa dài thêm khoảng 0,85 s. Tia nước cũ của prefab hầm vẫn chạy nhưng gần như không thấy. Chưa đo fps trên máy; chưa kiểm cổng dưới (bottom).

**034-e — Bản đồ vẽ sáu khu cho trang Chọn màn `[CHỐT 03/12, người làm: duyệt bản gộp "oke đấy cho vào"; đã Play qua MCP, chưa thử trên máy]`:** trang Chọn màn dùng **ảnh bản đồ sáu khu + đỉnh mây** (làng rửa xe, phố ăn vặt, đường đua, công viên, núi tuyết, biển mây) thay cho đường sin tự dựng. **Ảnh do AI tạo** (Antigravity, công cụ tạo ảnh), xe đúng model game theo `Logs/034-agy/ref3d/so-nhan-vat.md`; dùng cho bài thực tập nội bộ. Chỗ nối khu **không được lộ đường cắt** `[CHỐT 03/12]`: Antigravity vẽ liền từng mối rồi phủ dải mây (cũng do nó vẽ) hai bên, chừa mặt đường; `tools/seam-saga-map.py` (cắt, dán, xuất) và `tools/agy-seam.sh`. Ra bốn tấm `Art/UI/LevelMap/Saga/saga_1..4.png` + `saga_path.json` (tâm đường theo từng hàng ảnh); nguồn ảnh khu nằm ở `Logs/034-agy/v4` (không có trong git). `LevelMap` có `artPath` + `artTiles`: có thì 25 nút màn **cách đều theo chiều dài đường vẽ**, tỉ lệ theo bề ngang trang lúc chạy, `034 Road` và `034 Clouds` tắt; để trống `artPath` thì về đường sin cũ. Nút màn thu cho vừa mặt đường (`LevelNode`: rộng 250 / khó 268 / đang đứng 330, được tràn mép đường một chút; sao cỡ 42; `LevelMap.carOffset` 255). Phiếu `034-b..e`.

**036 — Dạy Đóng băng rõ hơn `[CHỐT 02/12, người làm xem hai video game mẫu rồi yêu cầu làm bước 1 và 2; đã Play trong Editor, chưa thử trên máy]`:** theo nguyên tắc "thứ chạm được sáng, thứ bị tác động cũng sáng". (1) Bước dạy Đóng băng ở màn 5 khoét sáng **cả ô booster và đồng hồ** (`level_105.json`, nguồn `tools/levelgen/handmade.js`: hàm `booster(kind, text, extra)`). (2) Dùng Đóng băng xong thì một **tia sáng bay từ ô booster lên đồng hồ** rồi nổ vòng sáng ở đồng hồ (`BoosterBeam`, con của `Playing` tên `036 Booster Beam`; `BoosterHud.PlayBeam`; gọi ở `GameBootstrap.UseFreeze`). Số ở `FeelConfig` nhóm "036 — Tia sáng": bay 0,4 s, cong 130, đuôi 7 đốm cách 0,03 s. **Huy hiệu số lượt phồng 1,45 lần trong 0,3 s** khi một lượt vừa bị trừ (`BoosterSlot.Pop`, gọi ở `Pay`, áp cho cả ba booster). Hình tia: `Art/UI/BoosterBeam` (đầu tia, đốm đuôi, vòng nổ; Claude vẽ bằng gradient, `python tools/make-booster-beam-art.py`; phiếu `036-b`: Antigravity chạy hết 15 phút mà chưa ra ảnh nên Claude tự vẽ). Không đổi luật. Từ bản 036 sau cùng, chạm nút Đóng băng không còn dùng ngay mà vào xem trước (đoạn dưới); tia sáng bay khi bấm nút xác nhận.

**042 `[07/12, người làm yêu cầu; thay phần "quét xong mới sáng" của 036 dưới]`:** chạm Xe cẩu là bãi tối ngay, xe nào kiểm xong thì sáng luôn; `CraneScan` xét nhiều lượt, lượt đầu giới hạn 1500 trạng thái mỗi xe rồi nới dần. Đo trong Editor: màn 9 đủ xe sáng sau 0,2 s (trước khoảng 1,5 s, ước tính từ thời gian tính, không đo bằng code cũ); màn 27 phần lớn sau 3 s, xe khó nhất 11 s.

**036 — Khung sáng chọn xe của Xe cẩu và Giải hộ `[CHỐT 02/12, người làm chọn: tối đi, lắc từ chối, khung sáng viền rộng; đã Play trong Editor, chưa thử trên máy]`:** (1) **Xe cẩu:** chạm nút thì quét sẵn mọi xe còn trong bãi (`CraneScan`, chia frame như `CraneCheck`; đo 25 màn: cả bãi dưới 80 ms, mỗi màn 0–3 xe cẩu đi sẽ làm kẹt). Chỉ xe **cẩu đi mà bãi vẫn thắng được** được khoét khung sáng bo góc có viền vàng dày; cả bãi phủ lớp tối, các nút HUD vẫn sáng (`036 Aim Focus` dưới `Playing`, `AimFocusView`, dùng lại `SpotlightGraphic`). Xe làm kẹt nằm dưới lớp tối, chạm vào thì **xe lắc lư từ chối** (`CarView.Hit`, tiếng `StopWall`), không nói gì thêm; **bỏ dòng chữ "Cẩu xe này sẽ kẹt"**. Quét chưa xong mà chạm xe thì vẫn qua kiểm cũ (`CraneCheck`) rồi lắc từ chối. Màn dạy cẩu giữ khung của bài dạy, không dùng khung này. Khung hình chữ nhật theo hộp va chạm của xe nên xe sát nhau có thể hở một góc xe bên cạnh. (2) **Giải hộ:** mỗi nước, xe (bàn xoay, trụ) sắp đi được khoanh sáng 0,3 s rồi mới chạy (`FeelConfig.solveFocusSeconds`, 0 = tắt); không thêm bước chạm. (3) Số ở `FeelConfig` nhóm "036 — Khung sáng chọn xe": lề 24, viền 14, bo 40, hiện 0,2 s, nhấp nháy 1,1 s. `CarScreenRect` là hàm tính khung chung với hướng dẫn. Test `CraneScan_*` trong `Booster029Tests`.

**040 — Gậy phép của Giải hộ `[CHỐT 03/12, người làm; đã Play trong Editor, chưa thử trên máy]`:** bấm xác nhận thì cây gậy bay từ ô booster lên giữa bãi, lượn một vòng tròn lớn rồi gõ xuống "bụp", kéo theo dải cầu vồng mờ dần đến hết, sau đó xe mới tự chạy. Trong lúc chạy **không còn tối màn và khung sáng từng xe** (thay phần Giải hộ của mục 036 ở trên): xe sắp đi chỉ hiện viền như lúc người chơi chạm. Số ở `FeelConfig` nhóm "040 Gậy phép".

**036 — Hoàn tác xem trước rồi xác nhận `[CHỐT 02/12, người làm chọn: chạm → xem trước → bấm nút xác nhận; bản sao xe 3D mờ; cả bãi sáng, ngoài bãi tối; đã Play trong Editor, chưa thử trên máy]`:** chạm nút Hoàn tác thì **không lùi ngay** mà vào chế độ xem trước (`BoosterStage.Previewing`): băng chữ "Lùi nước vừa đi · −3 giây" (số giây lấy từ `GameConfig.UndoPenalty`, màn không tính giờ thì không có), **hologram của xe** ở chỗ xe đứng trước nước vừa đi (`UndoGhosts`: sao lưới thân và bánh của xe, dựng khi vào xem trước và hủy khi thoát, không giữ object; từ 02/12 vẽ bằng shader `SqueakyLane/Hologram` material `Art/Cars/Ghost/M_UndoHologram`: đúng dáng xe, màu xe pha xanh băng (`FeelConfig.undoHologramColor`, `undoHologramMix` 0,6), độ đậm `undoGhostAlpha` 0,85, viền sáng, vạch quét chạy, nhấp nháy, thỉnh thoảng giật ngang và rơi hạt nhiễu; số vạch, nhịp giật, mật độ nhiễu chỉnh trên material. `M_UndoGhost` cũ không còn được tham chiếu, chờ người làm cho xóa), **cả bãi sáng khung vàng, ngoài bãi tối** (`LotScreenRect` + `AimFocusView` của Xe cẩu), và nút xanh **"Hoàn tác"** giữa màn (`036 Booster Confirm`, nhân bản từ nút Mua, dùng chung cho cả ba booster). Bấm nút đó mới lùi thật (mất lượt và giờ như cũ); chạm lại nút Hoàn tác hoặc nút Back thì hủy, không mất gì; chạm booster khác thì chuyển sang xem trước booster đó (bảng xem trước chung, đoạn dưới). Đồng hồ vẫn chạy lúc xem trước, bãi và các booster khác khóa. **Bài dạy (đang dắt tay) vẫn lùi ngay**, hộp Kẹt xe không đổi. Xe ra khỏi bãi ở nước vừa đi thì bản sao nằm tại chỗ cũ trong bãi; bàn xoay và trụ không đổi xe thì không có bản sao. `GameSession.TryPeekUndo` xem trạng thái trước không lùi. Test `TryPeekUndo_*` trong `Booster029Tests`.

**028 — Vạch sáng và dải ảnh lạ giữa hai trang menu khi vuốt `[CHỐT 02/12, người làm báo hai lần; đã kiểm bằng ảnh Play hai chiều, chưa thử trên máy]`:** có hai nguyên nhân chồng nhau. (1) `MenuPager.gap` 90 đơn vị canvas (107 px) để hở một dải nền nhạt giữa hai trang: đổi về **0**, hai trang khít nhau (đo: mép trang Chủ và mép trang bên cạnh trùng nhau ở gap 0). (2) Ảnh `016 Hero` (`menu_wash_exit`) của mỗi trang rộng thêm 80 đơn vị (khoảng 52 px mỗi mép) so với nền; ở trang Cài đặt phần thừa phía trái không có lớp tối `016 Shade` che nên hiện ra một dải cảnh sáng khác tỉ lệ cạnh nền xanh đậm. Trang Cài đặt không cần ảnh này (đã bị khung và lớp tối che hết), nên `028 Backdrop/016 HeroFloor/016 Hero` đổi bề rộng thừa 80 → 0. Trang Chọn màn và trang Chủ giữ nguyên ảnh thừa (nằm dưới trang kề nên không lộ). Chiều cao ảnh Hero của trang Cài đặt tự co theo bề rộng (1882 → 1740), không nhìn thấy.

**036 — Xem trước rồi mới dùng: Đóng băng và Giải hộ `[CHỐT 02/12, người làm xem hai video game mẫu: chạm nút booster không dùng ngay, phải có bảng giải thích rồi bấm nút để dùng; đã Play trong Editor, chưa thử trên máy]`:** chạm Đóng băng hoặc Giải hộ thì **chưa trừ lượt, chưa đổi gì**: (1) lớp tối phủ màn (đậm hơn: `FeelConfig.aimShadeAlpha` 0,82, trước là 0,62; áp cho cả khung sáng của Xe cẩu và Giải hộ), **khoét thứ bị tác động**: Đóng băng khoanh **đồng hồ** (viền vàng nhấp nháy), Giải hộ khoanh **cả bãi** (như Hoàn tác); lớp tối nằm **trên** các nút HUD nên xu, tên màn, bánh răng và các ô booster khác tối đi, chỉ còn đồng hồ, ô vừa chọn, bảng và nút xác nhận sáng (`BoosterHud.Spotlight` đổi thứ tự anh em của `Playing` lúc xem trước và trả lại khi thoát); (2) **bảng giới thiệu** dưới đồng hồ (`036 Preview Info`: biểu tượng booster to bên trái, tên chữ màu theo booster, một dòng nói làm gì: "Đồng hồ đứng yên 10 giây." / "Xe tự chạy 3 nước đúng." / "Lùi nước vừa đi · −3 giây"); (3) **ô booster vừa chạm phình 1,14 lần và biểu tượng của nó đổi thành dấu X** (chạm vào X là hủy; hết xem trước thì trả biểu tượng cũ); (4) **nút vàng giữa màn** (`Art/UI/Buttons/btn_yellow.png`, xoay màu từ `btn_green` bằng `tools/make-btn-yellow.py`, để nổi trên nền tối như nút vàng của game mẫu; `036 Booster Confirm`, nhãn "Đóng băng" / "Giải hộ" / "Hoàn tác"). **Bấm nút đó mới dùng** (mất lượt, tia sáng bay, xe tự chạy). Hủy: chạm lại đúng ô booster đang xem (chính là dấu X, kể cả nút Hoàn tác) hoặc nút Back, không mất gì. **Chạm booster khác thì đổi sang xem trước booster đó** (kể cả đang chọn xe cẩu; Xe cẩu giữ băng "Chạm vào xe cần cẩu" `[CHỐT 02/12, người làm: giữ lời của booster; thứ bị bỏ là dòng "Đã cẩu xe ra" vì trùng chỗ với thẻ đếm ngược băng giá]`: băng dời xuống y = -440 (dưới thẻ đếm ngược) và bỏ nút X của băng (X nằm ở ô Xe cẩu: ô phình lên và thành dấu X, chạm lại để hủy). Xe cẩu xong không còn băng "Đã cẩu xe ra" (hai băng khác như "Đã hoàn tác" vẫn nằm chỗ cũ và vẫn có thể chạm thẻ đếm ngược). Bãi khóa, đồng hồ vẫn chạy trong lúc xem. Mua lượt ngay ở ô cũng vào xem trước thay vì dùng luôn. **Bài dạy đang dắt tay cũng xem trước như chơi thường** `[CHỐT 02/12, người làm: dù có hướng dẫn hay không cũng phải có đoạn xem trước]`: lúc xem trước, lời hướng dẫn tạm ẩn (`TutorialDirector.Tick(..., suspended)`, vẫn giữ bước hiện tại), hủy thì hiện lại, bấm nút xác nhận thì qua bước sau. Bảng và nút nằm trong scene dưới `Playing`; chữ tên, nhãn nút do `GameBootstrap` điền (`TryBeginPreview`), số ở `FeelConfig` nhóm "036 — Bảng xem trước booster" (màu tên theo booster, độ phình). Không có nút X trên bảng (X nằm ở ô booster). Chưa có test tự động cho luồng này (nằm ở `GameBootstrap`, MonoBehaviour); đã Play kiểm: chạm → xem trước → chạm lại hủy, chuyển qua lại giữa Hoàn tác / Đóng băng / Giải hộ, xác nhận Giải hộ (trừ 1 lượt, xe chạy 3 nước), xác nhận Đóng băng (trừ 1 lượt, băng phủ, đồng hồ đứng).

---

## 4. Camera và hình học 3D

- Hướng 3D. Luật gần như không đổi so với 2D. `[CHỐT]`
- **Camera cố định**, có thể đổi sau khi có góp ý. `[CHỐT]`
- **Góc nghiêng 60–70° được chấp nhận.** `[CHỐT]` `[ĐỀ XUẤT]` mặc định **65°, camera trực giao (orthographic)**, để chỉnh bằng một biến trong prefab camera.
- Nguyên tắc chọn góc: nếu góc nghiêng làm che mất thông tin chơi (cơ chế) thì dùng nhìn thẳng từ trên xuống; còn nếu vẫn đọc được thì giữ nghiêng để thấy ngôn ngữ cơ thể của xe. `[CHỐT]`
- `[ĐỀ XUẤT]` Quy tắc chống che: vật cao (trụ xoay, đèn giao thông, cổng/barie phía dưới) làm thấp còn ~60–70% so với thực tế; vật nào che xe thì tự mờ dần (fade).
- **Giá trị đang dùng:** `CameraConfig.tiltDegrees = 58` (65 → 70 ngày 23/11; 70 → 58 ngày 26/11 theo phiếu 015 bước 2, người làm duyệt; đã kiểm 846/846 điểm chạm nửa xe trúng đúng xe/nửa trên 25 màn, chưa thử máy thật). Camera vẽ/xóa nền toàn màn; vùng dành cho bãi chỉ dùng để tính kích thước và tâm nhìn, nhằm tránh vệt chữ HUD ngoài vùng camera cũ. Code đã biên dịch CLI; người làm xác nhận hết lỗi chữ sau khi chơi thử. `[FILE: Assets/_Project/Config/CameraConfig.asset, Scripts/Presentation/BoardView.cs; CHỐT 23/11]`
- **Bố cục 016:** HUD chơi dành 12% safe area ở đáy (trước là 17%). Khung trung gian chừa phố theo `UiTheme.streetVisible` và chừa chỗ xe xuyên hầm. Phiếu 016-f dùng thêm số ô trong `CameraConfig`: từ 25 ô trở xuống chừa thêm 0,32 ô mỗi phía để thấy phố, từ 36 ô trở lên ưu tiên bãi và chừa tối thiểu 1,1 ô cho khung hầm, có thể cắt phần thảm ngoài hầm. Kiểm 846/846 điểm chạm trên 25 màn là kết quả trước 016-f. `[FILE: CameraConfig, UiTheme, BoardView; chưa Play kiểm 016-f]`
- Cạm bẫy 3D: chạm "nửa xe" phải tính trên **trục thân xe trong không gian bàn chơi**, không phải theo nửa trên/dưới màn hình (xem mục 6.2).

---

## 5. Luật chơi cốt lõi `[FILE]` (nguồn đối chiếu: `logic.js` của prototype)

- **Bãi** là lưới `cols × rows`. Mép bãi có **cổng**. Xe dài 2 ô (xe tải dài 3), nằm ngang hoặc dọc, **chỉ chạy dọc thân (tới/lùi) và chạy tới khi vướng**.
- **Cổng màu X:** xe màu X **và sạch bùn** thì chạy xuyên qua → được rửa, rời bãi. Không thì dừng sát mép.
- **Thắng** khi mọi xe ra khỏi bãi. **Kẹt xe** = không còn đường thắng từ trạng thái hiện tại.
- **Trạng thái bất biến:** `Move()` trả trạng thái mới + danh sách sự kiện (`step, paint, mud, spray, water, exit, stop, splash, push, tele`; bàn xoay và trụ xoay có sự kiện riêng `rotate`, `pyl` do `rotate()`, `rotatePylon()` trả về). Hoàn tác = giữ lại trạng thái cũ. Phần hình ảnh chỉ đọc sự kiện, không tự suy luận lại luật.
- Mọi lệnh có thể ra ngay (nhiều xe chạy song song); luật tính ô trống tại lúc ra lệnh, phần hình ảnh đặt chỗ đường đi để xe không chồng hình.

### 5.1. Bộ cơ chế cho bản 25 màn

| Cơ chế | Quyết định | Ghi chú |
|---|---|---|
| Cổng màu (rửa + ra) | **Giữ** (lõi) | |
| **Bùn bám** (mud 1) | **Giữ** `[CHỐT]` | Xe còn bùn không qua được cổng màu. **Hình `[CHỐT 26/11]`:** "vẩy bùn" (3 kiểu, nhiều đốm rời + 1–2 giọt chảy trên mui, thay cục bùn đơn bị người làm chê), giọt bùn rơi khi xe chạy, vệt bánh đổi nâu khi xe dính bùn; **không** phủ/đổi màu cả thân (màu xe phải đọc được để chọn cổng). **Hình mới `[27/11, người làm yêu cầu; thay cục bùn khối; chờ chơi thử]`:** lớp phủ dính sát thân vẽ lại đúng lưới xe (`Art/VFX/Mud`, shader Codex, phiếu 022-a), bẩn hơn, phủ khoảng 31–37% mặt trên để vẫn đọc được màu; `FeelConfig.mudOverlayMaterial`, menu `022 VFX/Setup Mud Overlay`. **Ô vòi xịt `[27/11, người làm yêu cầu theo gợi ý mentor, thay trạm 4 chổi chốt 26/11; chờ chơi thử]`:** **mái trạm rửa mini** (`WashRoof_0`, menu `023 VFX/Create Wash Roof`, phiếu 023-a): mái sọc xanh ngọc và kem **che** xe đang chui qua, **lúc trống chỉ rỉ vài bong bóng nhỏ, xe dính bùn vào thì bùng mưa bong bóng** `[27/11, người làm yêu cầu; thay bong bóng bay liên tục; `FeelConfig` nhóm 028]`, xe chạy ra thì sạch. Có xe **đứng lại** dưới mái thì mái mờ đi để thấy và chạm được. Nhịp giữ nguyên: xe dính bùn **bò chậm** 0,7 s qua ô, bùn trôi giữa chừng, ra ô thì bứt tốc lại (phiếu 014). |
| **Vòi phun / cổng nước** (xịt sạch rồi đẩy ngược vào bãi) | **Giữ** `[CHỐT]` | Làm sạch bùn trước cổng màu. Nếu sau này bỏ ô vòi xịt trong bãi thì đây là nơi duy nhất làm sạch → màn có bùn phải có cổng nước. |
| **Vũng bùn** | **Giữ** `[CHỐT]` | Nguồn tạo bùn bám. |
| **Bàn xoay** (2×2) | **Giữ** `[CHỐT]` | Xoay 90° bằng nút mũi tên trên bàn, xem mục 6.3. |
| **Cọc** | **Giữ** `[CHỐT]` | |
| **Đèn giao thông** (đổi sau mỗi lượt) | **Giữ** `[CHỐT]` | |
| **Cổng tường (portal)** | **Giữ** `[CHỐT — nói từ vòng trước]` | Xe trồi nguyên thân ở cổng B vuông góc mặt tường B; tối đa 1 lần chui mỗi lượt. Hình `[CHỐT 26/11]`: hai miệng nối nhau cùng màu (`MechanicCatalog.portalColors`: xanh ngọc, xanh chanh, trắng), thẻ màu ngoài mép bãi không mờ theo cổng; trụ xoay chia hai nửa màu, vòng thấp 0,3 ô. |
| **Xe tải đẩy** | **Giữ** `[CHỐT — từ vòng trước]` | Đẩy cả hàng phía trước đúng 1 ô nếu có chỗ. |
| **Xoay 90°** | **Giữ** `[CHỐT]` | Gồm trụ xoay (chạm = xoay thêm 90° một chiều, 4 chạm về chỗ cũ) và bàn xoay. Nếu người làm muốn chỉ một trong hai thì báo lại. |
| Bùn dày "?" (che màu) | **Bỏ khỏi 25 màn** `[CHỐT — lead muốn ít blocker]` | Khó đọc trong 3D. Người làm xác nhận lại 22/11: bỏ. Trong luật, bùn dày chỉ là dữ liệu `mud: 2` (luật chỉ xét `mud > 0`; "che màu" là việc của hiển thị), nên bỏ khỏi màn không tốn gì ở Core. |
| Ô vòi xịt trong bãi · Bùn văng · Vũng sơn | **Tạm giữ, bỏ sau nếu cần** `[CHỐT — "cứ để lại, sẽ bỏ sau"]` | Xem quy tắc ưu tiên bên dưới. |
| Barie đếm xe · Barie liên động (chốt A/B) | **Chưa đưa vào 25 màn**; còn thời gian thì có thể thêm `[CHỐT 22/11]`. Core vẫn port đủ (prototype đã có `barriers`, `switches`) | `[ĐỀ XUẤT]` **chưa đưa vào 25 màn**: đèn giao thông và cọc đã đóng vai blocker; barie liên động cần thêm nhiều visual (chốt, hai barie, trạng thái) và khó đọc trong 3D. Thêm lại nếu còn thời gian. |

**Hệ quả:** 25 màn mới được sinh/kiểm lại với bộ cơ chế ở bảng trên (mục 7), không dùng lại nguyên 31 màn cũ (thừa cơ chế, nhiều màn bãi lớn).

**Quy tắc ưu tiên `[ĐỀ XUẤT]`:** phần **luật** (Core, C#) port từ prototype gần như không tốn thêm, nên Core **giữ đủ mọi luật**. Thứ tốn thời gian là **visual + VFX + SFX + tutorial cho từng cơ chế trong 3D**. Vì vậy chia hai bậc:
- **Bậc A (làm kỹ):** cổng màu, bùn bám, vòi phun, vũng bùn, cọc, đèn giao thông, bàn xoay, cổng tường, xe tải, trụ xoay.
- **Bậc B (có luật, làm visual nếu còn thời gian):** ô vòi xịt, bùn văng, vũng sơn.
25 màn chủ yếu dùng bậc A; chỉ dùng bậc B khi visual đã sẵn. Cơ chế nào về sau bị bỏ thì gỡ khỏi dữ liệu màn, không cần sửa Core.

---

## 6. Điều khiển và luật thời gian

### 6.1. Điều khiển (một ngón, một tay) `[CHỐT]`
Hỗ trợ **cả hai**:
1. **Chạm nửa xe:** chạm nửa nào, xe chạy về đầu đó.
2. **Chạm vào xe rồi vuốt** theo hướng muốn đi.
Camera cố định. Hoàn tác, chơi lại luôn có.
- **040 — Chạm tự đi `[CHỐT 03/12, người làm; chờ chơi thử]`:** chạm (không phải vuốt) vào xe mà hướng chạm bị chặn ngay, hoặc hướng kia đưa xe ra cổng ngay còn hướng chạm thì không, xe tự đi hướng đó — chỉ khi nước đó không xô hay làm bẩn xe khác và đi xong vẫn còn đường thắng. Vuốt luôn đúng hướng vuốt; đang dạy thì không đổi. Tắt bằng `GameConfig.tapAssist` (`TapAssist`, phiếu `docs/handoff/040-sua-luat.md`). **042 `[CHỐT 08/12, người làm; chờ chơi thử]`:** "còn đường thắng" được kiểm bằng cách chạy lại đường giải mà chỗ dò kẹt đang giữ (`PathReplay`, `StuckDetector.KnownPath`); không ra thắng mới dò từ đầu trong `tapAssistMilliseconds`, vẫn chưa chắc thì giữ hướng chạm (không đổi hướng theo kiểu đoán, vì dễ đẩy người chơi vào thế kẹt). Đo trong Editor trên các thế dọc đường giải của 27 màn: đổi được 1481/1702 lượt đủ điều kiện (chỉ dò 12 ms: 1065).
- **040 — Xe dáng gốc `[CHỐT 03/12, người làm]`:** xe nhỏ hiển thị đúng tỉ lệ model gốc (nhìn gọn khoảng 1 ô, nằm giữa chỗ của nó), **luật và vùng chạm vẫn 2 ô**; khi đâm thì chồm tới chạm đầu thật vào vật cản rồi về giữa.
- **Vuốt vượt ngưỡng phải ra lệnh ngay khi tay còn giữ trên màn hình**, không đợi nhả tay; mỗi cử chỉ phát tối đa một lệnh, không phát lại lúc nhả. Chạm nhẹ vẫn phân biệt với vuốt. `[CHỐT 23/11]` **040 `[CHỐT 03/12, người làm]`:** chạm không phải đợi nhả — giữ yên `GameConfig.tapHoldSeconds` 0,2 s thì xe chạy; ngón đã nhích (bắt đầu vuốt) thì chờ vuốt như cũ.
- **030 — cảm giác tay `[CHỐT 30/11 sau khi xem video dựng thử; chưa thử trên điện thoại]`:** ngưỡng vuốt 3% cạnh ngắn màn; vuốt lệch trục tối đa 60° vẫn ăn; chạm trượt cạnh xe trong 0,35 ô bắt xe gần nhất (nút bàn xoay và trụ xoay ưu tiên hơn; **nút bàn xoay chỉ hiện khi có xe trên bàn xoay được** `[30/11, người làm báo bấm nút khó chịu]`, bàn bị kín thì không có nút và chạm vào xe ăn như thường); **mỗi ngón một lệnh**, chỉ phóng to khi hai ngón cùng đi để tách hoặc chụm (`GameConfig` nhóm 030). Ngón chạm xe thì xe nhún, nhích theo ngón tối đa 0,12 ô, viền trắng, mắt nhìn theo; rung theo mức: nhẹ (chạm, xoay, hoàn tác, booster), vừa (dừng, ra cổng, đẩy), mạnh (trượt từ 2 ô rồi dừng), rung đôi khi bị chặn ngay (`FeelConfig` nhóm 030, `Haptics`).
- **Nhịp kết thúc màn:** dừng đồng hồ khi luật xác định thắng; đợi xe chạy hết hoạt hình, phát chúc mừng rồi chờ thêm `FeelConfig.winDialogDelaySeconds = 0.9` giây trước khi mở bảng thắng. Giá trị asset tăng 0 → 0.5 khi người làm yêu cầu "lâu thêm 1 tí" (23/11), rồi 0.5 → 0.9 để pháo giấy 1 s của 012 hiện gần hết trước bảng thắng (25/11); chỉnh tiếp ngoài Play nếu cần. `[CHỐT 25/11; chưa Play lại sau khi đổi]`

### 6.2. Kỹ thuật cho chạm nửa xe `[ĐỀ XUẤT]`
Raycast vào xe → lấy điểm trúng → chiếu lên **trục thân xe trong không gian bàn chơi** → so với tâm xe để biết nửa đầu hay nửa đuôi. Vuốt: bắt đầu trên xe, lấy hướng vuốt chiếu lên trục thân xe, vượt ngưỡng (vài chục pixel) mới tính. Chạm nhẹ (không vuốt) = chạm nửa xe.

### 6.3. Bàn xoay `[CHỐT]`
- Khi có xe dài 2 nằm trọn trên bàn, huy hiệu mũi tên theo chiều kim đồng hồ hiện ở phía đối diện xe. `TableButtons` dùng hình chiếu collider để đẩy huy hiệu ra khỏi thân xe ở góc camera hiện tại.
- `GameConfig.tableTouchMillimeters` giữ vùng chạm 9 mm theo DPI Unity báo, với cách ước lượng cũ khi thiếu DPI. GraphicRaycaster cho vùng này ưu tiên hơn thao tác chạm xe. Kích thước huy hiệu, độ lệch theo ô và khoảng hở với xe chỉnh trong `UiTheme`. Chưa xác nhận cảm giác chạm trên máy thật.
- Trụ xoay (cơ chế tường) thì chạm thẳng vào trụ, không có xung đột.

### 6.4. Thời gian và sao `[CHỐT]` + số liệu `[ĐỀ XUẤT]`
- **Có đồng hồ đếm ngược; hết giờ = thua.** Lý do người làm đưa ra: luật hiện tại dễ cho xe chạy quá tầm làm kẹt, nếu không có áp lực thì người chơi chỉ việc thử sai đến khi qua.
- **Hoàn tác có giới hạn, quá lượt mà kẹt thì thua `[CHỐT 27/11, thay "không giới hạn số lần"; chờ chơi thử]`:** mỗi lượt chơi một màn được **5 lần** (`GameConfig.undosPerAttempt`, −1 = không giới hạn). Nút Hoàn tác ở HUD và nút Hoàn tác trong hộp Kẹt xe **chung một quỹ**; hộp Kẹt xe lùi nhiều nước vẫn tính 1 lần. Mỗi lần vẫn trừ giờ (HUD 3 s, hộp Kẹt xe 50% giờ đang còn). Huy hiệu trên nút ghi số lượt còn lại (∞ khi không giới hạn); hết lượt thì nút khóa, bãi vẫn chơi tiếp; **kẹt khi đã hết lượt thì mở thẳng hộp Thất bại** ghi "Hết lượt hoàn tác!". **Màn không tính giờ và bãi tập không giới hạn.** Chơi lại thì cấp lại đủ (`UndoAllowance`, phiếu `docs/handoff/027-buttons-pause-undo.md`).
- **Sao theo thời gian:** chỉ để thưởng người muốn giải nhanh, không phải yếu tố chính.
- `[ĐỀ XUẤT]` ban đầu: `Tổng giờ = 20 s + 5 s × (số nước ngắn nhất do solver tính)`, tinh chỉnh sau playtest. Mỗi lần hoàn tác trừ ~3 s. 3★ nếu thắng khi còn ≥ 50% giờ, 2★ nếu còn ≥ 20%, 1★ nếu thắng. Các màn tutorial (vài màn đầu) **không tính giờ**. Đồng hồ **tạm dừng** khi hiện hộp thoại (thắng, thua, tutorial).
- **Ghi chú tranh luận:** nguyên tắc cũ của người làm là "khó do luật, không do giờ". Bản này đổi sang có giờ. Rủi ro: câu đố cần nghĩ (cổng tường, trụ xoay) sẽ bị áp lực giờ làm mất vui. Cách giảm: giờ rộng, không tính giờ ở màn học cơ chế mới, chỉnh theo thời gian người thật chơi chứ không theo số nước.
- **Chấp nhận thua khi hết giờ** (đã xác nhận lại). `[CHỐT]`
- **Gợi ý: đã thay bằng booster Giải hộ `[CHỐT 28/11]`** (6.6); quyết định cũ: phải tốn kém: trừ giờ **hoặc** giới hạn số lần như booster. `[CHỐT]` `[ĐỀ XUẤT]` mặc định nhẹ cả hai: tối đa 3 lần/màn, mỗi lần trừ ~5 s; cả hai là biến trong file config (7.5) để chỉnh hoặc tắt. Dùng solver sẵn có. Màn tutorial không giới hạn.
- **029 — Độ khó `[CHỐT 28/11; chờ chơi thử]`:** trang chủ **chỉ có một nút vào màn** ghi số màn `[CHỐT 28/11, người làm yêu cầu; thay khay số màn + nút CHƠI]`; màn Khó/Siêu khó đổi chính nút đó (đỏ có sừng / tím viền vàng, huy hiệu đầu lâu), ô ở Chọn màn, ô tên màn lúc chơi và có băng "MÀN KHÓ / SIÊU KHÓ" khi vào màn (`DifficultyView`).
- **029 — Chọn màn và nút màn `[CHỐT 29/11, người làm yêu cầu; chờ chơi thử]`:** bấm một ô đã mở ở Chọn màn **không vào chơi ngay** mà quay về trang chủ, nút màn mang số và hình độ khó của màn đó, bấm nút mới chơi. Từ 034, màn đã chọn **được lưu** làm màn đang đứng (xem mục 034). Nút màn có **vệt lóa** nghiêng kéo từ trái sang phải khoảng 0,8 s, lặp mỗi 3,3 s (`ButtonShine`, shader `SqueakyLane/UI Shine`, số ở `FeelConfig` nhóm 029, menu `029 UI/Build Button Shine`).
- **029 — Phố một lối ra `[CHỐT 29/11, người làm duyệt bản nháp, yêu cầu dựng và xác nhận ổn]`:** khung cảnh mặc định (thay lưới phố hình # của 016; từ chiều 29/11 vật quanh đường là **khối 3D**, xem gạch ngay dưới). Đường một chiều bao quanh bãi, hai nhánh gặp nhau giữa cạnh trên rồi đi **thẳng lên**; camera căn vừa khít đường (18/25 màn bãi to hơn khung cũ 6–19%, 7 màn bãi 5×6 nhỏ hơn 2%). Xe ra cổng chạy theo đường, **nối đuôi** (xe sau chờ, không vượt), không chặn lượt chạm; game đợi xe đi khuất rồi mới ăn mừng (đến 035 còn tăng tốc xe lúc thắng, bỏ ở **036 — Tốc độ xe**); Hoàn tác trả xe về bãi. Luật chơi và 25 màn không đổi. Hầm rửa của cổng nước thò đè lên đường, xe khác chạy xuyên qua. Bản vật tấm hình (`SceneStyle.Lane`, còn trong DEV): 29 hình 2D (Codex) là tấm quay về camera, tự xếp theo màn, một draw call; không viền đen. Số đo, màu và hình ở `Config/LaneTheme.asset`; tốc độ và khoảng cách xe ở `FeelConfig` nhóm 029. Đổi hình: ảnh gốc ở `Logs/029-08-town` (không vào Git) → `python tools/make-town-atlas.py` → menu `029 Art/Build Lane Town`. Khu phố cũ và phố biển còn trong bảng DEV. Phiếu `029-f`, `029-g`.
- **029 — Phố 3D ít vật `[29/11, người làm yêu cầu dựng bằng khối 3D, ít đồ, hợp lý; chờ người làm duyệt và thử máy]`:** `UiTheme.sceneStyle = Lane3D`. Mỗi bên đường ra là các ô đất cỏ viền vỉa (ô gần: một nhà mái dốc bên trái, một tiệm mái hiên sọc bên phải; xa hơn là góc công viên, một nhà, cây), dưới bãi là quảng trường đài phun, ô cây, ô dù. Dựng bằng code (`City/CityLane.cs`), một mesh vẽ hai lần (vật và bóng đổ đúng dáng, shader `SqueakyLane/Town Solid`, `Town Shadow`), gần đường rực, càng xa càng bạc. Menu `029 Art/Build Lane 3D`. Mesh phố khoảng 43.000 tam giác (từ 036 có viền: 49.000–54.000, test giữ dưới 60.000); cả khung 99.000–147.000 trong Editor (bản tấm hình khoảng 43.000 ở màn 9). **Chưa đo trên máy.** Phiếu `029-h`.
- **028 — Rời màn và nút Trang chủ `[CHỐT 27/11, người làm yêu cầu; chờ chơi thử]`:** Tạm dừng, Thắng, Kẹt xe, Thất bại đều có nút **Trang chủ** (về main menu). Rời một lượt còn dang dở (Chơi lại, Trang chủ ở Tạm dừng — **040 `[CHỐT 04/12, người làm]`:** bỏ nút Chọn màn ở Tạm dừng; Trang chủ ở hộp Kẹt xe) thì mở hộp **"Rời màn?"** (tim vỡ, "Bạn sẽ mất 1 tim"): **Chơi tiếp** hoặc X quay lại, nút đỏ thì rời. Bãi tập không hỏi; hộp Thắng, Thất bại đi thẳng. Tim vẫn chỉ là hình. Dựng bằng menu `028 UI/Build Home Buttons` (chạy sau các menu `024`, `027 UI`). Phiếu `docs/handoff/028-phone-feedback.md`.
- **"Kẹt xe"** (hết đường thắng): vẫn dò và có tiếng kẹt `[CHỐT 22/11]`. **Cách xử lý `[27/11, người làm yêu cầu; thay viền đỏ + đồng hồ vẫn chạy chốt 26/11; chờ chơi thử]`:** xe dừng hẳn, chờ `FeelConfig.stuckDialogDelaySeconds` 0,7 s rồi mở hộp **"Kẹt xe rồi!"** (xe khóc, mắt có mí trên kính đục, hình `car_cry_3d` 025); đồng hồ dừng, bãi và nút HUD khóa, phải chọn (027: chỉ khi còn lượt hoàn tác, hết lượt thì vào thẳng hộp Thất bại): **Hoàn tác** (tốn 1 lượt, mất `GameConfig.stuckUndoTimeFraction` = 50% giờ đang còn; lùi về nước sâu nhất đã chứng minh còn giải được, thường là 1 nước) hoặc **Chơi lại** → hộp **"Thất bại"** (tim vỡ −1) có nút Chơi lại và X về main menu. **Tim −1 chỉ là hình: chưa có luật mạng**, mạng vẫn vô hạn. Bãi tập không mở hộp, vẫn dùng viền đỏ nhấp nháy (`UiTheme.stuck*`, menu `016 UI/Build Stuck Edge`).
- **040 — Cảnh báo sau Hoàn tác `[CHỐT 03/12, người làm; chờ chơi thử]`:** lùi xong, nếu nước vừa lùi làm bãi hết đường thắng thì **chỉ xe sẽ kẹt** nháy viền đỏ mỏng khoảng 3 giây kèm chữ to ngắn "Xe … bị kẹt", và **chặn đi lại đúng nước đó** khi bãi giống hệt lúc ấy (không tốn lượt). Lùi mà bãi vẫn kẹt thì báo cần hoàn tác thêm. Lúc đang dạy không áp dụng.
- **Combo `[CHỐT 26/11]`:** xe ra cổng cách xe trước không quá 3 giây (`FeelConfig.comboWindowSeconds`) nối thành chuỗi; từ 2 xe hiện hình "Combo N" ở giữa, dưới hàng trên của HUD (thay chữ "Liên tiếp xN"; đến 035 nằm dưới ô số nước, ô này ẩn từ 036). **Kỷ lục lưu riêng từng màn** (`ProgressStore.BestCombo`), **chỉ chốt khi thắng** `[CHỐT 27/11, người làm: thua không được khoe kỷ lục; thay "chốt khi thắng hoặc hết giờ"]`; bảng kết quả `[27/11, người làm yêu cầu]` **không ghi số combo hay kỷ lục**, chỉ khi phá kỷ lục thì **huy hiệu "KỶ LỤC MỚI!" đóng xuống** `[CHỐT 26/11, thay dải chữ]`: rung cả giao diện và camera bãi, kèm tiếng đập, vòng xung, sao lấp lánh. Hoàn tác không xóa combo đã đạt trong lượt; combo không đổi sao hay luật. **Tiếng theo combo `[26/11, chờ người làm nghe]`:** tiếng ra cổng cao và to dần (tới xe thứ 8), từ combo 2 chồng lớp "tưng", từ combo 4 đổi sang lớp lớn có tiếng trầm và chuông (`FeelConfig.comboVolumeStep`, `comboBigFrom`, `comboLayerGain…`; đỉnh trộn đo 0,92). Hình `Art/UI/Combo` (Codex, `tools/make-combo-art.py`), số chỉnh trong `UiTheme`/`FeelConfig`, gắn scene bằng menu `018 UI/Build Combo`.
- **Chữ khen `[26/11, chờ người làm xem]`:** xe ra cổng thì hiện "Sạch bóng!/Bóng loáng!/Thơm tho!" trên HUD gần cổng (thay chữ trắng nằm phẳng trên bãi bị mờ): chữ đậm viền, trắng → vàng, sao lấp lánh, bật rồi bay lên (`UiTheme` nhóm 020, `FeelConfig.popupSeconds` 1,35). Phiếu `docs/handoff/020-praise-text.md`.
- **Màn trình diễn thắng `[27/11; làm lại 29/11 theo yêu cầu người làm; chờ xem và nghe trên máy]`:** xe cuối đi khuất → chờ 0,25 s → nền tím đậm phủ trong 0,15 s, **pháo bắn từ đáy giữa** ba đợt (0,08 / 0,71 / 1,34 s: 10, 5, 3 dải sáng dài và 180, 90, 45 mảnh giấy mảnh), logo "Squeaky Lane" bật từng mảnh đè lên pháo, sau 2,5 s bảng Thắng hiện thẳng trên nền tối. Chạm sau 0,4 s hoặc nút Back để bỏ qua. Bãi tập không có. Tiếng thắng (2,9 s) phát đúng lúc lớp pháo hiện. Pháo giấy trên bãi và hai ống pháo cũ đã tắt/bỏ. Pháo vẽ bằng một lưới UI (`WinBurst`), không tạo object cho từng mảnh. Số ở `FeelConfig` nhóm 021 và `UiTheme` nhóm 021; hình `Art/UI/Logo` (Codex, `tools/make-logo-art.py`, phiếu `docs/handoff/021-a-logo.md`); gán bằng menu `021 UI/Setup Win Logo`; code `WinShow`, `WinBurst`, dựng lúc chạy, không đổi scene. Hình `Art/UI/Confetti` không còn dùng (chưa xóa). Phiếu `029-h`.
- **023/025 — Bảng nhận thưởng `[27/11, người làm yêu cầu theo game mẫu; chờ chơi thử]`:** bảng Thắng (thẻ 780×880) gồm tên màn, chữ khen to "SẠCH BÓNG!", "Phần thưởng:", chồng xu trên bệ tròn xanh với số "20", một nút **Tiếp tục** lớn và nút X. **Không vẽ sao, combo hay thời gian còn** trên bảng này (sao vẫn ghi và hiện ở Chọn màn). **Chỉ khi phá kỷ lục** combo: con dấu "KỶ LỤC MỚI!" đóng tràn ra **góc dưới bên phải** thẻ, **không kèm số** (object `025 Record Stamp` trên thẻ, xem 026). `[27/11, người làm]` Thông tin kỷ lục cao nhất sẽ đưa vào **giao diện trước khi vào màn**, thiết kế sau (chưa làm). Tiếp tục → **main menu**, xu bay vào ô xu rồi số đếm lên, có tiếng xu; chơi màn kế bằng nút MÀN n. Mỗi lần thắng màn thường cộng `GameConfig.coinsPerWin` = 20 (kể cả chơi lại; bãi tập không cộng), lưu `ProgressStore.Coins`. Hình: bộ 3D mờ lì `coin_3d`, `coin_pile_3d`, `heart_3d` (trước là `heart_infinite_3d`), `heart_broken_3d` (Codex, phiếu 025-c; **039 `[03/12]`:** xu, chồng xu, tim, tim vỡ, ổ khóa đã thay bằng hình bóng 3D từ bộ của người làm, nguồn và bản quyền ghi ở `docs/handoff/039-tim.md`), bệ `podium_blue` (`tools/make-podium.py`), còn lại `Art/UI/Reward` (phiếu 023-b). Menu `023 UI/Build Reward` (chạy lại sau `021 UI/Apply Layout`). Phiếu `docs/handoff/023-reward-washroof.md`.
- **023 — Thanh trên main menu `[27/11, người làm yêu cầu; chờ chơi thử]`:** ảnh đại diện (vịt cao su), ô xu, ô mạng (039: số tim trên hình tim và đếm giờ hồi, trước ghi "Vô hạn"). Ảnh đại diện và mạng **chỉ để xem, không bấm được**; ~~chưa có luật mạng~~ → **039 `[CHỐT 03/12]`:** tối đa 5 tim, 15 phút hồi 1; trừ khi hết giờ, kẹt, bỏ dở; màn dạy không trừ; mua 1 tim 30 xu (`GameConfig`). `[03/12]` Bỏ dở giữa chừng: hỏi trước, đồng ý thì hiện bảng "Bạn đã mất 1 tim!" có Chơi lại và Trang chủ. Bảng chỉ hiện ô của thứ nó đổi: hỏi mất tim, thua, kẹt có ô tim góc trên **phải**; Thắng và mua booster có ô xu góc trên **trái**; mua tim có cả hai (diễn +1); Tạm dừng không có. Chạm ô tim chưa đầy thì mở hộp mua; dấu + ở ô xu chỉ để nhìn. Hình `Art/UI/Profile` (Codex, `tools/make-profile-art.py`, phiếu 023-c), dựng cùng menu `023 UI/Build Reward`.
- **026 — UI chỉnh bằng mắt `[27/11, người làm yêu cầu]`:** bố cục nằm trong `Play.unity` và là **nguồn chính**; code chỉ bật tắt, điền chữ và làm chuyển động. Con dấu kỷ lục là object thật `025 Record Stamp` trên `Won/013 Card` và `024 Failed/024 Card`: kéo, đổi cỡ, xoay trong Scene; `ComboSummary` diễn cú đóng dấu quanh tư thế đó (nhịp ở `FeelConfig`). **Mọi menu dựng UI** (`016`, `018`, `019`, `021`, `023`, `024`) chỉ tạo cái còn thiếu, giữ nguyên phần đã có (`KeepLayout`); muốn dựng đè thì tick `Tools/Squeaky Lane/UI/Cho menu ghi đè bố cục`. **Hết giờ dùng chung hộp Thất bại** (tim vỡ, chữ "Hết giờ!", Chơi lại, X về main menu); hộp `Lost` cũ còn trong scene nhưng không mở. Vẫn do code tạo lúc chạy (chỉnh số trong `UiTheme`/`FeelConfig`): chữ "Combo N" lúc chơi, chữ khen trên bãi, màn logo và pháo giấy, xu bay, nút bàn xoay. Phiếu `docs/handoff/026-editable-ui.md`.
- **024 — Khung hộp thoại có bóng `[27/11, người làm yêu cầu; chờ chơi thử]`:** Tạm dừng, Thắng, Hết giờ, Cài đặt, danh sách màn, Kẹt xe, Thất bại dùng khung vát cạnh có bóng đổ `Art/UI/Frames` (lề bóng 16/16/12/28 px), hình `Art/UI/Stuck` (Codex, `tools/make-stuck-art.py`, phiếu 024-a). Menu `024 UI/Build Stuck Dialogs`, **chạy sau** `021 UI/Apply Layout`, `023 UI/Build Reward` và `023 UI/Settings Popup` (các menu đó gán khung cũ).
- **022 — Hướng xe trên bàn xoay `[27/11]`:** hình giữ hướng đầu xe qua các lần xoay (hai lần = quay ngược), Hoàn tác trả đúng hướng; luật và chạm nửa xe không đổi (`ActionAnimator`, `CarView.Reversed`).
- **022 — Tiếng nhộn hơn `[27/11, chờ người làm nghe]`:** ra cổng "bíp bíp" + mộc cầm, hầm rửa, cổng tường, thắng, thua, combo, đâm tường, chọn xe, Hoàn tác, nút, pháo giấy do `tools/make-sfx.py` tạo; gán trong `SfxCatalog` (thay các clip AssetCar ở đó). Từ 29/11 tiếng thắng là bản mới (cú nổ, kèn bốn nốt, hai quả pháo, chuông), âm lượng 0,9, cao độ cố định; tiếng pháo giấy không còn phát.
- **027 — Bộ nút đồng bộ và bảng Tạm dừng `[CHỐT 27/11 người làm duyệt hình, công tắc phương án A; chờ chơi thử]`:** mọi nút chữ (xanh lá, đỏ, cam, xanh dương) cùng một hình 9 mảnh viền kem, có bóng, mờ lì; mọi hộp đóng bằng cùng một X đỏ ở góc (-8, -6) cỡ 130; icon Hoàn tác là mũi tên ngược chiều kim đồng hồ. Công tắc Âm thanh/Rung (Tạm dừng và Cài đặt) là ô vuông: bật = xanh lá, tắt = xám xanh có gạch đỏ, chú thích cỡ 50. Tạm dừng: thẻ 780×930, ba nút cao 130 cách đều; lớp tối của Tạm dừng và Thắng phủ hết màn. Hình `Art/UI/Buttons` (Codex vẽ, `python tools/make-button-art.py --game`, phiếu 027-a), thay vào scene bằng menu `027 UI/Apply Buttons` (chỉ đổi object còn dùng ảnh cũ; chạy sau các menu `021`/`023`/`024 UI`). Nút "Bỏ qua" ở bãi tập và nút tròn Trang chủ ở Chọn màn giữ hình cũ.
- **021-01 — Bố cục theo game mẫu `[27/11, người làm yêu cầu; chờ chơi thử]`:** (Phần hàng trên của HUD đã thay ở **036 — Header**.) HUD: đồng hồ (pill kem, icon đồng hồ) góc trái trên, số nước ngay dưới, "Màn N" ở giữa thấp hơn một hàng, bánh răng vuông góc phải, hai booster vuông viền kem ở đáy với số ở góc dưới phải, không nhãn chữ. Khung hộp thoại xanh viền kem. Tạm dừng: công tắc âm/rung trong ô riêng phía trên các nút. Cài đặt ở menu là **một trang kín màn** trong menu ba trang `[CHỐT 27/11, người làm yêu cầu ở 028, thay hộp thoại nhỏ; xem mục 028 dưới]`. Bỏ công tắc lặp ở Chọn màn. **Hộp thoại mở và đóng ngay, chỉ che đen khi nạp hoặc gỡ bãi.** Bảng Thắng: màn cuối chỉ còn một nút "Chọn màn", màn không tính giờ không ghi giờ còn. Main menu: logo thay chữ tên game, tranh xe hồng lao ra khỏi trạm rửa `menu_wash_exit` (Codex; từ 025 xe có **mắt trên kính đục**, bản không mặt cũ còn trong lịch sử Git). Dựng bằng menu `021 UI/Apply Layout` (chạy lại sau `016 UI/Build Main Menu` và `019 UI/Build Tutorial`). Phiếu `docs/handoff/021-01-ui-layout.md`.

### 6.5. Hướng dẫn `[CHỐT 28/11, thay bãi tập riêng chốt 26/11]`
- **Dạy ngay trên màn thật:** file màn có thêm object `lesson` thì các bước chiếu trên chính bãi đó (lớp tối, bàn tay, một dòng chữ); đồng hồ đứng khi đang dắt tay, xong các bước thì chơi tiếp. Bỏ qua giữ nguyên ("Xem lại hướng dẫn" chỉ còn ở bảng DEV từ 032). **035 `[CHỐT 01/12, người làm yêu cầu; chờ chơi thử]`:** bãi rộng đầu tiên (từ 042 là màn 5) dạy **chụm hai ngón** (bước `pinch`: hai bàn tay tách rồi chụm giữa bãi, không phủ tối), qua bước khi người chơi nhấc tay sau khi đã đổi mức phóng ít nhất `GameConfig.tutorialPinchChange`; phóng to ăn ở bước này và ở các bước chơi tự do, các bước khác vẫn giữ khung. `Resources/Tutorial/lesson_*.json` (bãi tập cũ) không còn được game nạp, chờ người làm cho xóa.
- Cơ chế phải được dạy ở màn đầu tiên dùng nó (test `Tutorial019Tests`). Bước mới: `booster` (bấm ô booster) và `crane` (chọn xe để cẩu).
- **042 `[CHỐT 07/12, người làm: thứ gì gặp lần đầu thì phải hướng dẫn, không dạy từng màn, bỏ qua mục trong Cài đặt; đã Play trong Editor, chờ chơi thử]`:** bài dạy trên bộ 27 màn: màn 1 chạm, vuốt, cổng cùng màu · 2 xe chạy tới khi bị chặn, Hoàn tác · 3 bùn và cổng nước · 4 đồng hồ · 5 chụm hai ngón, Đóng băng · 6 bàn xoay · 7 Xe cẩu · 11 đèn, Giải hộ · 15 xe tải đẩy · 22 cửa dịch chuyển. Không dạy trụ xoay vì chưa màn nào dùng.
- **042 — giải thích lúc gặp chuyện** (`GameBootstrap.Tips.cs`): kẹt xe (soi xe hết đường rồi mới mở hộp), hết giờ (soi đồng hồ và xe còn lại rồi mới tới bảng thua), sau Hoàn tác (soi xe sẽ kẹt, kèm xe nháy đỏ của 040). Lần đầu đợi người chơi chạm; sau đó tự đóng sau `FeelConfig.loseFocusSeconds` (1,8 s). **Hai lời về kẹt xe chỉ hiện ở màn gặp đầu tiên `[CHỐT 07/12]`**, mỗi loại tối đa `FeelConfig.stuckTipRepeats` (3) lần; đã sang màn khác thì thôi hẳn, chỉ còn xe nháy đỏ. Lời hết giờ không theo giới hạn này.
- Số hình ở `UiTheme` nhóm 019; dựng UI bằng menu `019 UI/Build Tutorial`. Phiếu `docs/handoff/019-tutorial.md`, `029-boosters-levels.md`.

### 6.6. Booster `[CHỐT 28/11, người làm duyệt; chờ chơi thử]`
Bốn ô ở đáy màn chơi, ô chưa mở hiện ổ khóa và "Màn N". **Nút Gợi ý đã bỏ khỏi HUD** (code gợi ý cũ đã xóa ở việc 031; khóa `hints` còn trong JSON màn thì game bỏ qua).

| Booster | Mở | Tác dụng |
|---|---|---|
| Hoàn tác | màn 1 | Giữ luật 027: 5 lượt mỗi lượt chơi; màn không tính giờ không giới hạn. Hình `[CHỐT 03/12, người làm chọn "tua ngược"; chờ chơi thử]` (036-e): xác nhận xong xe **chạy lùi** về chỗ hologram (xe trên bàn xoay quay ngược, trụ quay ngược, xe đã ra khỏi bãi lùi vào lại từ cổng), nhún nhẹ khi tới; cơ chế cập nhật khi xe về tới; chữ "−N s" bay từ chỗ xe lên đồng hồ (thay dòng "Đã hoàn tác"). Không khóa điều khiển. Hoàn tác trong hộp Kẹt xe vẫn nhảy tức thì. Số ở `FeelConfig` (`undoRewindSeconds`…) |
| Đóng băng giờ | màn 5 | Đồng hồ đứng 10 s (chỉ đóng băng đồng hồ); tạm dừng thì băng cũng đứng; **040 `[CHỐT 03/12, người làm]`:** dùng chồng được lúc đang băng, giây không cộng dồn (đổ đầy lại 10 s, mỗi lần vẫn tốn một lượt), và viền băng quanh màn chỉ nở ra sau khi pháo hoa nổ; lượt ngã ngũ (thắng, bỏ cuộc, hết lượt hoàn tác) thì băng tan ngay, không che màn ăn mừng `[CHỐT 29/11, người làm yêu cầu]`. Hình `[CHỐT 28/11]`: viền băng phủ màn hình, tinh thể mọc ở bốn góc, tuyết trôi (đều dưới các nút), mũ băng trên đồng hồ, thẻ đếm ngược dưới đồng hồ (`FrostView`, `029 UI/Apply Frost Art`, số ở `FeelConfig`) |
| Xe cẩu | màn 7 | Chọn một xe, cẩu nhấc ra khỏi bãi. Solver kiểm trước: sẽ kẹt (hoặc chưa chắc) thì báo, không trừ lượt. Không tính là một nước (đèn không đổi); Hoàn tác không lùi qua lần cẩu. Cảnh cẩu `[CHỐT 02/12, người làm yêu cầu; chờ chơi thử trên máy]` (`CraneShow`, việc 036-d): xe cẩu **lái từ lối ra phía trên xuống** theo đường quanh bãi (ngược chiều xe), **dừng ở điểm đường gần xe nhất**, vươn cần, hạ cáp, kẹp, nhấc, thu cần đưa xe lên đầu mình, **quay đầu tại chỗ** rồi chở xe ra xuôi chiều tới khi khuất màn (màn không có đường quanh bãi thì đi thẳng từ cạnh trên). Model tách khỏi phần diễn: `ICraneRig` (`BlockCraneRig` = bản khối có mắt trên nóc cabin, thu nhỏ 0,8 cho lọt đường), đường đi ở `CranePath`; model đẹp hơn về sau chỉ cần cài `ICraneRig` và đổi một dòng ở `GameBootstrap.Boosters`. Nhịp ở `FeelConfig` nhóm 029. Điều khiển `[CHỐT 02/12, người làm yêu cầu]`: **chỉ khóa từ lúc xe cẩu tới nơi tới lúc xe bị nhấc lên**; lúc lái vào người chơi vẫn chạy xe khác và đồng hồ vẫn trôi (xe bị nhắm, bàn xoay, trụ, booster khác và Hoàn tác bị giữ); nhấc xong luật gỡ xe ngay, người chơi chơi tiếp trong lúc xe cẩu chở ra (chưa cẩu lần nữa tới khi nó khuất; thắng thì chờ nó khuất mới ăn mừng). Vì cẩu xóa lịch sử, nước đi trong lúc xe cẩu lái vào cũng không Hoàn tác được sau đó. Bài dạy cẩu vẫn khóa suốt |
| Giải hộ | màn 11 | Tìm đường ít nước nhất rồi đi giúp 3 nước; không tìm được thì không trừ lượt |

- Mở khóa tặng 2 lượt `[CHỐT 01/12, thay 3]` (bước dạy dùng 1). Lượt lưu chung mọi màn. Hết lượt: bảng mua có nút **"Mua & dùng"** (băng 40, cẩu 100, giải hộ 120), mua xong booster chạy ngay `[CHỐT 01/12, thay "mua rồi bấm lại"]`; cẩu thì vào chế độ chọn xe, hủy chọn hoặc không tìm được đường thì lượt vừa mua vẫn còn. Ô hết lượt **giữ dấu "+"**, không hiện giá trên ô `[CHỐT 01/12, người làm chọn sau khi xem ba mẫu ô giá]`. Hoàn tác không mua được. Dùng booster vẫn tính sao. Đã kẹt (hộp Kẹt xe) thì không dùng booster cứu.
- Số ở `GameConfig` nhóm 029; nhịp cẩu ở `FeelConfig` nhóm 029; UI dựng bằng menu `029 UI/Build Boosters` (chạy sau mọi menu UI cũ), hình `[CHỐT 28/11]` ở `Art/UI/Booster` (icon, ô mở/khóa, bàn tay, băng chữ, ô màn khó), đưa vào bằng `029 UI/Apply Booster Art`; phiếu `029-a`.

---

## 7. Level

### 7.0. Bộ 25 màn 029 `[CHỐT 28/11 nhịp và id; nội dung chờ chơi thử]`
- `level_order` chạy **id 101–125** (id mới để sao đã lưu của bộ cũ không gán nhầm); số màn hiển thị là **vị trí** 1–25. Màn 1–34 cũ **đã xóa** khỏi `Resources/Levels` và `LevelDesign` (035, 01/12, người làm duyệt; trước đó vẫn bị đóng vào APK); bản đối chiếu còn ở `docs/golden` (màn 1–31).
- Nhịp: 1–3 học chạm/vuốt (không giờ) · 4 bùn + cổng nước · 5 Đóng băng · 6 vũng bùn · 7 Xe cẩu · 8 bàn xoay · 10 KHÓ · 11 Giải hộ · 12 đèn · 15 SIÊU KHÓ · 16 xe tải · 18 KHÓ · 19 cổng tường · 20 SIÊU KHÓ · 22 trụ xoay · 24 KHÓ · 25 SIÊU KHÓ. Sau màn khó là màn thường. Không dùng cọc, barie, chốt, vòi xịt trong bãi, bùn văng, vũng sơn.
- File màn có `difficulty` (`normal`/`hard`/`super`, chỉ đổi hình và xu thưởng 20/30/40) và `timeLimit` riêng (rộng hơn công thức 6.4).
- Tạo màn: `tools/levelgen/` (Node, dùng `logic.js`): `handmade.js` (màn dạy), `specs.js` + `run.js` (máy sinh), `build.js --write` ghi JSON. Test `Levels029Tests` kiểm bằng solver C#.

**Bộ màn chính từ 07/12 (041) `[CHỐT 07/12; chờ chơi thử]`:** game dùng bộ 27 màn (id 201–232, 241 + 233, 234 ở cuối; hết nút "Chương 1/2" trong DEV), thứ tự ở `Resources/Levels/level_order.json`. Bộ 101–125 cũ **không dùng nữa nhưng giữ file**; thứ tự cũ ở `chapter1_order.json` (test `Levels029Tests` còn đọc nó). Màn 4 là bản chép của 107 (id 232, bỏ bài dạy cẩu). Bài dạy của bộ mới thêm ở 042 (mục 6.5). Sinh bằng `tools/levelgen/ch2/`; luật xếp màn và format đã duyệt ở `docs/level-design/format-da-duyet.md`.

### 7.1. Số lượng và cách làm `[CHỐT]`
- **25 màn**, gồm tutorial. Ít màn khó; chủ yếu để chơi và giới thiệu cơ chế bằng cảm giác. Làm thủ công từng màn.
- Tool 009-D mở qua `Tools → Squeaky Lane → Level Editor`: lưới sửa xe/cổng/cơ chế, xem trước 3D, thứ tự màn và ba config Game/Feel/Camera ngoài Play. Người làm đã thử lưới/preview và Nhân bản/Undo/Lưu/Export/Play, báo ổn; đã tạo ba bản sao32–34. Ảnh EditMode xác nhận352Passed/0Failed/1khôngchạy. Còn review và kiểm Android, chưa coi 009 xong. `[FILE; người làm báo/ảnh 23/11]`

### 7.2. Cách làm 25 màn trong ~9 ngày `[CHỐT — người làm đã duyệt]`
1. Dùng lại công cụ sinh/kiểm của prototype (Node, `tools/mech.js`, `CW.solve`) với **bộ cơ chế ở 5.1** để ra 25 màn **được kiểm là giải được**, mỗi cơ chế xuất hiện có chứng minh "tắt đi thì vô nghiệm" (ablation). Claude làm bước này trong workspace riêng, xuất JSON.
2. Unity nạp JSON → dựng bãi (không đặt tay từng xe trong scene). Người làm chỉnh bằng tool Editor 009-D hoặc JSON rồi kiểm/duyệt màn.
3. Xuất kèm **"số nước ngắn nhất" cho từng màn** làm dữ liệu chuẩn (golden file) để đối chiếu solver C# (mục 8) và tính giờ/sao.
4. **Cập nhật 23/11:** người làm đưa tool dựng màn ngoài Play vào 009-D trước khi chốt 25 màn. Không làm hệ node/drag dây phức tạp; dữ liệu vẫn là JSON, solver vẫn phải kiểm màn. `[CHỐT]`
Không tự đặt xe trong scene rồi dùng scene làm dữ liệu màn: dễ lệch luật và khó kiểm bằng solver.

### 7.3. Đường cong học `[ĐỀ XUẤT]`
Màn 1–6: tutorial từng cơ chế (cổng màu → cổng nước + bùn → cọc → đèn → bàn xoay) · 7–15: kết hợp 2 cơ chế · 16–25: cổng tường, trụ xoay, xe tải và vài màn khó. Mỗi màn tối đa 2–3 cơ chế. Mỗi cơ chế mới có tutorial bằng hình (bàn tay + vùng sáng; chữ một dòng ngắn) trong bãi tập riêng, xem 6.5 `[CHỐT 26/11, thay "màn giới thiệu"]`.

### 7.4. Định dạng dữ liệu màn Unity `[FILE: LevelJsonLoader.cs, docs/golden/levels]`
```json
{
  "id": 1, "name": "Ví dụ", "cols": 5, "rows": 5,
  "gates": [{ "side": "r", "i": 1, "color": "blue" }],
  "cars": [{ "axis": "h", "r": 1, "c": 0, "color": "blue", "len": 2, "truck": false, "mud": 0 }],
  "cones": [{ "r": 3, "c": 3 }], "muds": [], "sprays": [], "tables": [],
  "paints": [], "lights": [], "barriers": [], "switches": [],
  "portals": [], "pylons": [], "splash": false,
  "timeLimit": 45, "hints": 3, "minMoves": -1, "solveExhausted": false
}
```
`r/c` là hàng/cột từ 0, tọa độ ô trên-trái của xe. `axis/o`: `h` ngang, `v` dọc. Cổng mép dùng `side: t/b/l/r`; mặt portal dùng `N/W/S/E`. Màu: pink/blue/yellow/green/orange/purple; water chỉ cho cổng. Các ô là **object `{r,c}`**, không phải mảng `[r,c]` của prototype cũ. Portal là `{a:{r,c,side},b:{r,c,side}}`; trụ là `{r,c,o,fixed,to:[hai mặt]}`; chốt là `{r,c,a:[các ô],b:[các ô]}`. `sign` chỉ dùng trong lệnh: −1 trái/trên, +1 phải/dưới.

Vắng `timeLimit` thì dùng GameConfig; đặt timeLimit=0 là không tính giờ (`hints` không còn được đọc). `minMoves=-1` là chưa biết tối ưu. Tool giữ metadata lạ ở gốc (tag/hint/tutorial/...), nhưng chặn mở/sửa khi có field cơ chế lạ để tránh âm thầm mất dữ liệu.

### 7.5. Dữ liệu màn và file config `[CHỐT: dùng JSON + file config]`, chi tiết `[ĐỀ XUẤT]`

- **Mỗi màn một file JSON** `level_NN.json` trong `Assets/_Project/Resources/Levels/`, nạp bằng `Resources.Load<TextAsset>` (chạy ổn trên APK, khỏi xử lý đường dẫn Android). Thứ tự màn do một file/ScriptableObject danh sách màn quyết định.
- **Thiết kế ngoài Play (009-D):** lần lưu đầu khởi tạo `Assets/_Project/LevelDesign/` từ dữ liệu runtime hiện có. `Lưu thiết kế` chỉ ghi kho này; `Xuất vào game` hoặc `Sync Levels` mới chép các màn theo `level_order.json` sang Resources. Khi kho thiết kế đã tồn tại, Sync không dùng golden ghi đè. Bỏ màn khỏi thứ tự không xóa asset; đổi ID là tạo bản mới, không đổi tên file cũ. Có bản sao trước mỗi lần ghi đè ở `Logs/level-editor-backups/` (ignored).
- **Kiểm màn:** tool tái dùng loader/Core để chặn dữ liệu sai. Sửa bố cục làm minMoves=-1/solveExhausted=false; nút tìm đường dùng PathSearch theo ngân sách thời gian, chỉ chứng minh có đường thắng, **không nhận độ dài đó là tối ưu**. Bộ golden ở `docs/golden/` không đổi và không phải kho màn đang thiết kế. Không sinh thư mục/file thiết kế cho tới khi người làm lưu.
- **"Sinh nhanh" nghĩa là sinh bằng tool ngoài game** (Node, từ prototype) rồi bỏ JSON vào thư mục. Game **không sinh màn lúc chạy**: người làm muốn màn làm thủ công, và kiểm "giải được" cần solver nặng.
- **Config chia theo miền** `[CHỐT: mọi thứ liên quan setup nhanh nên là dữ liệu]`, ScriptableObject trong `Assets/_Project/Config/`, đọc qua một `ConfigProvider`:
  - `GameConfig`: công thức giờ (nền 20 s + 5 s/nước), phạt và số lượt hoàn tác, ngưỡng sao, bật/tắt cơ chế bậc B, fps mục tiêu. Mặc định lấy từ mục 6.4.
  - **013 — UiTheme (Presentation, đang dở):** sprite/nút/panel, màu/font Baloo2 TMP Static và atlas11 icon, số UI/cảnh. P1 đã áp qua Editor, giữ binding/OnClick; báo cáo field ở `docs/handoff/013-scene-changes.md`. Claude chốt Visual V2, người làm duyệt25/11: giữ P1, S1→S5. S1 Apply Bright Ground đã chạy14:06: cỏ hai tông/vỉa hè1 mesh/1 material asset, vignette dưới HUD, padding0.1; chưa props/ẩn nhãn. Ảnh Test Runner556 qua/0 lỗi; ảnh Stats162 batches ở384×216,16:9 (chưa xác nhận phép đo đúng màn16/cỡ yêu cầu). Lỗi P1 đặt alpha0 trên Viewport Image có Mask đã sửa trong UiSkinTools, Roslyn0 lỗi. Người làm sửa tay Inspector và xác nhận ổn; scene lưu alpha1/Show Mask Graphic=false. S2 sửa F1–F6 (25/11 15:42): sao hết lỗi (bỏ `tint=0` trong `UiTheme.Stars`), chữ viền đặc (màu `[HDR]` của TMP truyền dạng linear). S3 (Claude, 25/11 16:20): theo yêu cầu người làm, đổi sang bộ sprite UI lọc từ `_Project.rar` của Sand Puzzle Clone (`Art/UI/Sprites/Pack`, `Art/UI/Library`, nguồn ở `Pack-Source.txt`): đồng hồ mm:ss không thanh chạy, bánh răng nhỏ góc phải, viền nút mảnh, hộp Tạm dừng/Thắng/Thua nhiều lớp (Frame, Header, Close, Buttons, Toggles); đã áp lên Play.unity/LevelButton bằng Unity CLI, Run All 561/560/0/1; chưa Play thật/ảnh V3; S3 đã commit (cd32568); S4 giao Codex 25/11 (bóng giả, không bóng thật; kế hoạch ở phiếu 013), S5 hoãn. `[FILE/ẢNH/LOG/CHAT; phiếu013]`
  - `FeelConfig`: độ chúi, độ nảy, rung, thời lượng hiệu ứng, âm lượng (Claude chỉnh nhiều nhất).
    - **012 — chốt25/11:** đã có ngôn ngữ cơ thể/bánh quay, bùn mờ, hạt dùng chung5 hệ/trần60; gói B/C thêm xe ra cổng0.5s nhanh dần/giữ cỡ tới phần đuôi, popup khen/combo, cao độ tiếng Exit, lực va theo số bước Core. Số cuối: bubbles0.45, sparkles0.55, confetti40 hạt/cỡ0.5, popupTextSize0.08; winDialogDelaySeconds0.9. Codex đã review APPROVE phần B/C Claude viết; Roslyn5 lượt0 lỗi, Run All552/0/1 theo người làm báo trong phiếu, video09:53 Console0 theo Claude. Người làm chốt feeling đủ và yêu cầu merge localmain. Khôi phục đúng5 material và font TMP đã lỡ có trong b2d4996 về7e6d876 bằng commit mới theo người làm duyệt; giữ số feeling. Chưa kiểm Android/Stats/GC/nhiệt và riêng popup/Pause/Undo bằng Codex; kiểm ở APK013, gói A hoãn. Không đổi Core/scene/package/settings. `[FILE/PHIẾU/CHAT 25/11; phiếu012]`
    - **014 — xe chạy (đang làm 26/11, nhánh `014-car-feel`):** nhóm "014 — Xe chạy" trong FeelConfig: bứt tốc gia tốc đều tới `1/stepSeconds` sau `accelCells`=0,6 ô (từ 030, trước là 1,2) (mỗi lượt chậm thêm accelCells×stepSeconds; xe tải đẩy hàng cùng nhịp), lắc lư tắt dần khi đâm/bị đụng (nghiêng 7° × hệ số va, lắc đầu 0,45, 0,5 s), vệt bánh `TrailRenderer` và tia đèn trước (trắng)/khi lùi (đỏ) do `CarRoadFx` gắn root xe; material/prefab từ Codex (phiếu 014-a), trống thì tắt. Vệt xóa khi Hoàn tác/Chơi lại/portal. `[ĐỀ XUẤT, chờ người làm chơi thử]`
    - **016 — Âm thanh (26/11, người làm duyệt):** bỏ tiếng bước; tiếng xe chạy/rửa/cổng tường/bùn/kẹt/đếm ngược/thua do `python tools/make-sfx.py` tạo (`Audio/Sfx`), còn lại gói Kenney; `SfxPlayer` mỗi loại một bản, bản cũ tắt dần. Gán trong `Config/SfxCatalog.asset`. Phiếu 016-f thêm họa âm ở đầu tiếng lăn bánh, giảm attack 25 → 6 ms và nạp sẵn tiếng lăn, va xe, va tường khi khởi tạo. `[CHỐT 26/11: bỏ tiếng bước; độ khớp hình và tiếng 016-f chưa đo trên thiết bị]`
    - **Âm thanh · Project Settings `[CHỐT 26/11]`:** DSP Buffer Size = Good latency (512; trước 1024), giảm trễ phát tiếng trong Editor từ ~85 ms xuống ~43 ms. Máy yếu bị lụp bụp thì trả về 1024.
    - **016-f — Bùn trên xe:** `FeelConfig.mudSplatScale` mặc định 1,3 → 1,5. Từng mảng bùn to ×1,6 và dày ×1,45 (`WashVfxTools`), đã xem trên Simulator, màu xe còn đọc được; chờ máy thật. Số trên nóc xe đã tắt (`UiTheme.hideCarNumbers`). Camera bãi ít ô chỉ chừa tối đa `CameraConfig.washGateSceneryReach` 1,8 ô cho hầm rửa. Run All 596/595/0/1.
    - **016 — Khu phố hoạt hình (26/11, người làm duyệt):** khi `UiTheme.cityEnabled`, `CityBuilder` sinh theo kích thước màn đường, vỉa hè bo góc, 3 cửa hàng, công viên và cảnh xa lấp kín (x ±8, z ±15) cho màn nhỏ/máy khác tỉ lệ; thay nền, phố và props cũ. Màu bãi xám xanh trong UiTheme; vignette 013 tắt. Tạo asset bằng menu `016 Toy → City Setup`. ~120k tam giác, chưa đo trên máy. Chi tiết `docs/handoff/016-e-city-3d.md`. Đoạn mô tả nền/props 016 ngay dưới chỉ còn đúng khi tắt `cityEnabled`.
    - **016 — Phố, cơ chế, menu (26/11, nhánh `016-toy-world`):** bãi là trạm rửa giữa khu phố: lưới phố hình # quanh bãi (`UiTheme.streetsEnabled`, `streetInner` 0,8, `streetWidth` 0,95), khay thấp 0,06, camera chừa phần phố. Xe ra cổng cua lên phố tới lối ra gần rồi khuất (FeelConfig nhóm "016"). Cơ chế dùng `Prefabs/Mechanics/Toy` + dải màu nền trước cổng. Xe nóc đậm hơn thân (chỉ material xe bật `_TopTint`). Main menu (ảnh IP `Art/UI/Menu`, nút MÀN n, Chọn màn, Cài đặt) và màn Chọn màn mới, dựng bằng menu `016 UI → Build Main Menu`; không đổi Navigator/Core. `[CHỐT 26/11: xe theo phố tới lối ra gần, menu chỉ nút chạy được, không vẽ mặt (riêng mặt đã đổi ở 025); phần còn lại ĐỀ XUẤT chờ chơi thử]`
    - **016 — Bố cục và concept đô thị:** `UiTheme` giữ kích thước booster, áp lại qua `016 UI → Apply Booster Layout`. Game dựng phố và props 3D hiện tại qua `SceneThemeView`. Bố cục đô thị cartoon có ảnh nhìn từ trên và bản giao dựng 3D trong [phiếu 016](docs/handoff/016-toy-world.md). `[FILE; concept chưa dựng trong game]`
    - **015 — Hình đồ chơi (26/11):** xe dùng shader `SqueakyLane/Toy Lit Outline` (2 tông, đốm bóng, viền sáng mép, viền tối) qua `CarCatalog.material` = `Art/Cars/Toy/M_ToyCarOutline_*`; bỏ viền thì đổi sang `M_ToyCar_*`. Nền `M_ToyGround` (cỏ lấm tấm theo tọa độ thế giới), props đồ chơi `Prefabs/Environment/Toy`, khay bãi bo góc `UiTheme.trayCornerRadius` 0,45; props không đặt lên thảm hầm rửa. S4 (013) đã áp vào Play.unity (ambient Flat, Light không bóng); props Kenney của S4 hỏng nên không dùng. Màn 16 ~167 lượt vẽ 3D + UI ~25. `[ĐỀ XUẤT, chờ người làm chơi thử]`
    - **015 — Cổng rửa (26/11, nhánh `015-toy-look`):** cổng nước có hầm rửa `WashGate_0` (`MechanicKind.WashGate`, catalog): xe dính bùn bò xuyên hầm ra thảm ngoài bãi (từ 036: bò 1,5 s, đầu xe tiến 1,35 ô; trước đó 1,1 s và cả thân qua mép +0,3 ô), đứng 0,15 s, rồi lùi bứt tốc liền mạch (đường cong `FeelConfig.CellsAtTime`, áp cho mọi bước chạy); số ở FeelConfig nhóm "015 — Cổng rửa". Camera chừa thêm chỗ ở trục có hầm. Không đổi Core. `[ĐỀ XUẤT, chờ người làm xem]`
  - `CameraConfig`: góc nghiêng (mặc định 65°), kích thước camera trực giao, độ mờ khi vật che xe.
  - **Catalog** (thêm màu/cơ chế/theme = thêm một dòng): `CarCatalog` màu → prefab/dáng/vật liệu; `MechanicCatalog` cơ chế → prefab/icon/tutorial; `ThemeConfig`.
  - Quy tắc khi nào dùng config: `AGENTS.md` §7.
- **Đưa model ngoài vào game (việc 010):** phải qua bước kiểm asset/giấy phép/độ nặng → chuẩn hóa pivot, trục, scale, kích thước → tạo prefab bọc với collider và CarView → nối qua CarCatalog → thử chạy/Undo/xoay/portal/đẩy và đo trên máy. Không coi việc thả model vào Assets là đã tích hợp; luật/kích thước lưới vẫn do Core quyết định. `[CHỐT 23/11 — người làm yêu cầu có bước prefab riêng]`
- **Ghi đè theo từng màn** trong JSON: `timeLimit` (bỏ trống = dùng công thức/config).
- **010 — xe Kenney:** pink → hatchback-sports, blue → sedan, yellow → taxi, green → suv, orange → van, purple → sedan-sports; `truck.fbx` chỉ dùng cho 6 prefab tải. Sơn đổi cả dáng theo màu mới, giữ root/CarView/collider lưới và luồng hoạt hình. 6 material/colormap chỉ đổi ô thân; CarCatalog qua ConfigProvider, thiếu dữ liệu dùng khối/cảnh báo một lần. Đã có đủ12 prefab đúng bảng, root0/0/1, scale đều và đáy-0.33; collider vẫn theo lưới. Run All 512/0/1 theo ảnh25/11, ảnh Game01/16/20 Console sạch; còn xác nhận các thao tác Play. [CHỐT chat25/11] Hình tải chỉ dài1.534ô: nối dài riêng thùng bằng mesh phái sinh Editor để phủ2.82ô, giữ cabin/bánh đúng tỷ lệ và dời cầu bánh; không sửa FBX nguồn/luật/scale đều. Anchor ScrollRect/Scrollbar/font WIP được Claude chấp nhận, chỉ kiểm cuộn danh sách. `[CHỐT/FILE/ẢNH 25/11; chi tiết phiếu010]`
- **011 — bãi/cơ chế:** `MechanicCatalog` (Config) nhận qua `ConfigProvider`, ánh xạ loại/biến thể → prefab; thiếu/sai prefab dùng khối cũ và cảnh báo một lần trên BoardView. Catalog/material/mesh/prefab đã dựng sẵn trong repo; game dùng bộ `Prefabs/Mechanics/Toy` (bộ P1 đời đầu đã xóa ở việc 031). Mặt bãi/vạch/bó vỉa một mesh ba submesh, thích nghi kích thước màn khi nạp (không tạo material runtime); đèn/vạch đỏ-xanh nhận pha từ BoardView, tay trụ nhận góc từ ActionAnimator. Người làm gán `Mechanic Catalog` trên GameRoot; preview Editor cũng dùng catalog. [CHỐT chat25/11 theo ảnh29/30] Trụ là cổng tele xoay (Pylon): khung cửa tròn3D dựng đứng ở tâm, hai mặt A/B cùng khung quay90°; đĩa thấp/mũi tên ở chân chỉ hướng vào. Khung cao0.84/dày0.14, tổng cao0.875 gồm chân, không đổi luật. Cổng/portal che xe chuyển sang bộ sharedMaterial alpha0.18 dựng sẵn Editor, trả về rõ khi hết che; số trong catalog, không tạo material runtime. Stats16 trước sửa mới:156/66/57.7 ở568×320 (khác độ phân giải mốc010). Cần bấm Lot Mechanics nút4 rồi Run All/ảnh29–30 lại. P2 City/Racing và P3 chưa triển khai; asset City/Racing người làm đã nhập giữ nguyên, chỉ dọn qua Project theo danh sách duyệt trước commit. Đã tạo asset/gán catalog trong Play.unity; Run All518/0/1 theo ảnh25/11, hai warning do test fallback đã xác nhận stack log. Còn Console khi Play/ảnh/Stats. `[FILE/ẢNH/LOG 25/11; phiếu011]`
- **Test:** nạp cả 25 JSON → solver C# → so `minMoves` trong JSON.

---

## 8. Kiến trúc đề xuất `[ĐỀ XUẤT]`

**Hiện trạng assembly:** `Scripts/Core/SqueakyLane.Core.asmdef` không tham chiếu UnityEngine; Game → Core; Presentation → Game, Core, TMP, uGUI. Việc 009-01 thêm `Scripts/Editor/SqueakyLane.Editor.asmdef` chỉ dành cho Editor → Core, Game, Presentation, uGUI; test EditMode → các assembly trên, uGUI, TestRunner và NUnit. `LevelDesignIO` giữ `internal`, cấp quyền cho test qua `InternalsVisibleTo`; không có cạnh runtime → Editor. Người làm duyệt đổi asmdef 24/11; Run All A–E qua 504/0/1 (ảnh người làm), thay đổi F/H/I chưa chạy lại Run All. Các đường dẫn này nằm dưới `Assets/_Project/`. `[FILE; CHỐT 24/11]`

**Nguyên tắc:** 3 tầng, tầng trên gọi tầng dưới, không ngược lại.
`Core` (luật thuần C#, không dùng `UnityEngine`) ← `Game` (phiên chơi, input, đồng hồ, tutorial) ← `Presentation/UI` (hình, âm, hiệu ứng).
Lợi ích: hoàn tác chỉ là giữ lại trạng thái cũ; solver dùng chung; test luật không cần mở Unity.

```
Assets/_Project/
├─ Scripts/
│  ├─ Core/                     # asmdef "SqueakyLane.Core" (noEngineReferences = true)
│  │  ├─ CoreAssemblyMarker.cs
│  │  ├─ Model/
│  │  │  ├─ Enums.cs            # các enum dùng chung
│  │  │  ├─ LevelObjects.cs     # ô/cổng/sơn/đèn/barie/chốt/portal/trụ
│  │  │  ├─ CarDef.cs           # CarDef + CarState
│  │  │  ├─ LevelDef.cs         # màn bất biến + helper ReadOnlyData
│  │  │  ├─ LevelDefBuilder.cs
│  │  │  ├─ GameState.cs        # trạng thái bất biến từ bên ngoài
│  │  │  ├─ MoveEvent.cs        # MoveEvent + PushedCarEvent
│  │  │  └─ MoveResult.cs
│  │  ├─ Rules/
│  │  │  ├─ MoveResolver.cs
│  │  │  ├─ GateRule.cs
│  │  │  ├─ PushRule.cs
│  │  │  ├─ PortalRule.cs        # portal thường + tra liên kết hai chiều
│  │  │  ├─ PylonRule.cs         # hướng hai mặt cổng + xoay trụ
│  │  │  ├─ BarrierRule.cs       # chốt liên động + barie vừa mở
│  │  │  ├─ TableRule.cs
│  │  │  ├─ LightRule.cs
│  │  │  ├─ TileEffects.cs
│  │  │  ├─ Occupancy.cs
│  │  │  └─ GameRules.cs        # IsWin, WashedCount
│  │  └─ Solver/
│  │     ├─ StateKey.cs         # khóa byte, encoder và comparer
│  │     ├─ Solver.cs           # BFS ít lượt nhất + lệnh/kết quả
│  │     └─ StepSearch.cs       # WinSearch/PathSearch theo ngân sách node
│  ├─ Game/                     # asmdef "SqueakyLane.Game" → tham chiếu Core
│  │  ├─ LevelJsonLoader.cs     # JSON → LevelDef + LevelInfo trong cùng một lần parse; DTO cùng file
│  │  ├─ LevelSetup.cs          # dữ liệu thường → giờ, tutorial; không nhận ScriptableObject
│  │  ├─ TutorialData.cs        # 019: đọc bài tập, nhận ra cơ chế của màn
│  │  ├─ TutorialRunner.cs      # 019: bước hiện tại, lệnh nào được phép
│  │  ├─ GameSession.cs         # snapshot, lịch sử Undo/Restart, dùng lại SolverMove
│  │  ├─ LevelTimer.cs          # dt từ ngoài, giới hạn mỗi tick theo GameConfig; phạt Undo, sao
│  │  ├─ SearchServices.cs      # SearchBudget theo ms, StuckDetector
│  │  ├─ Navigator.cs           # luồng chọn/chơi/pause/thắng/thua; trả lệnh
│  │  ├─ ProgressStore.cs       # sao tốt nhất và công tắc âm/rung
│  │  ├─ GameConfig.cs
│  │  ├─ FeelConfig.cs
│  │  ├─ CameraConfig.cs
│  │  ├─ ConfigProvider.cs      # điểm đọc Resources duy nhất, nhận CarCatalog bằng tham chiếu
│  │  └─ CarCatalog.cs         # màu → material + prefab thường/tải; đã có asset trong Config (010)
│  ├─ Presentation/             # asmdef SqueakyLane.Presentation → Core, Game, TMP, uGUI
│  │  ├─ GameBootstrap.cs
│  │  ├─ BoardView.cs
│  │  ├─ CarView.cs
│  │  ├─ CarBody.cs             # 012: nhún hình con, quay bánh; reset/Pause theo ActionAnimator
│  │  ├─ FeelEffects.cs         # 012: hạt dùng chung, trần 120 (028); offset rung camera
│  │  ├─ InputController.cs     # chạm/vuốt → lệnh; ưu tiên raycast UI
│  │  ├─ ActionAnimator.cs      # events, hàng đợi mỗi xe và đặt chỗ đường hình
│  │  ├─ TableButtons.cs        # class thường, nút bàn xoay vẽ đè theo vị trí bàn
│  │  ├─ TutorialDirector.cs    # 019: class thường, đổi đích bài tập thành khung trên màn hình; gợi ý bằng tay
│  │  ├─ TutorialView.cs        # 019: dòng chữ, bàn tay, nút Bỏ qua
│  │  ├─ SpotlightGraphic.cs    # 019: lớp tối khoét lỗ và viền, vẽ bằng mesh
│  │  ├─ FeedbackRouter.cs      # class thường, nối input/animator/UI với âm/rung và cài đặt
│  │  ├─ NavigationView.cs      # tham chiếu UI do người làm dựng trong Canvas
│  │  ├─ SfxCatalog.cs
│  │  ├─ SfxPlayer.cs
│  │  ├─ Haptics.cs
│  │  ├─ UnityObjects.cs        # hủy object đúng cách trong và ngoài Play
│  │  └─ VisualPalette.cs
│  └─ Editor/
│     ├─ EditorAssets.cs       # việc chung của tool: thư mục, nạp asset, chặn chạy trong Play
│     ├─ PlayTools.cs          # Sync dùng kho thiết kế nếu có, nếu chưa có dùng 31 mẫu golden
│     ├─ LevelEditorWindow.cs  # lưới, thuộc tính, preview riêng, Undo bản nháp, config ngoài Play
│     ├─ LevelDesignIO.cs      # schema JSON, kiểm/lưu/xuất/thứ tự; không ghi golden
│     └─ Car{Outline,Eyes}Tools.cs  # dựng lưới viền và lưới mắt; chạy lại khi thêm hoặc đổi xe
├─ Resources/Levels/            # 25 màn id 101–125 + level_order (từ 01/12 không còn màn cũ 1–34)
├─ LevelDesign/                 # kho thiết kế ngoài Play: cùng 25 màn + level_order; Lưu rồi Xuất/Sync
│                               # [CHỐT 26/11] rút gọn để soát hình: 1,2,3,4,5,6,8,10,20,21,29 (màn cơ chế; bỏ 9 barie, 22–23 chốt vì ngoài 25 màn) + 19 (màn tổng); bản đủ 34 màn: git c3ef1bc
├─ Config/                      # GameConfig, FeelConfig, CameraConfig, VisualPalette, SfxCatalog + BlockMaterial
├─ Prefabs/                     # GameRoot.prefab, LevelButton.prefab
├─ Scenes/Play.unity
└─ Tests/EditMode/              # test luật + so khớp với golden file của prototype
```

**Tạo tài nguyên:** asset và UI đã dựng nằm trong repo, sửa trực tiếp trong scene/prefab. Menu còn lại trong `Tools/Squeaky Lane`: Level Editor, Sync Levels, `029 Art/Apply Car Eyes`, `030 Art/Setup Car Outline`, `036 Art/Build Toy Truck`. **017 và 031 dọn dự án `[CHỐT 26/11, 30/11]`:** tool dùng một lần đã xóa; lấy lại từ commit `c596a01` (tool 010–015) hoặc `183bcd71` (tool 016–030) bằng `git checkout <commit> -- <đường dẫn>`. Tài liệu cũ nhắc menu khác là lịch sử. **035 dọn asset `[CHỐT 01/12, người làm duyệt]`:** xóa 419 file không vào bản build (khoảng 31 MB): bộ Kenney City/Racing (`Art/Mechanics/Kenney`), 6 xe Kenney, sprite Sand Puzzle không dùng (`Art/UI/Library`, phần còn thừa của `Sprites`, `Sprites/Pack`), tranh menu cũ, phố 2D, tiếng và nút AssetCar đã thay, `Confetti`, material và shader viền xe cũ (`Art/Cars/Toy`, `ToyLitOutline`), hình 2D đã có bản 3D. Danh sách: `Logs/036-delete-list.txt` (không commit); lấy lại bằng `git checkout 6e23e5bb -- <đường dẫn>`. Các mục cũ trong file này nhắc tới chúng là lịch sử.

**028 — Bóng đổ `[27/11, người làm yêu cầu; chờ chơi thử]`:** xe và vật cản đổ bóng đúng dáng xuống mặt bãi bằng shader `SqueakyLane/Planar Shadow` (không đèn, không shadow map); hướng, độ dài, màu trên `Art/Shaders/M_PlanarShadow`; menu `028 Art/Setup Shadows`.

**040 — Xe cẩu model mới `[04/12, người làm tự tạo model; chờ chơi thử]`:** thân xe, đế gầu và càng (nhân bốn) là model người làm tạo bằng Tripo AI (`Art/Cars/Crane/`, prefab `CraneTruck`/`CraneHub`/`CraneArm`, gắn ở `UiTheme`; thiếu thì dựng bằng khối như cũ). Cần và cáp là khối kéo dài theo code. Mỗi model khoảng 34 nghìn tam giác (cả xe cẩu khoảng 205 nghìn, chưa kể bóng đổ): **nặng, chưa giảm và chưa đo fps trên máy**. Gói Tripo miễn phí: theo trang giá của Tripo phải ghi nguồn "Tripo AI" và quyền sở hữu model thuộc Tripo.

**040 — Đổ màu phố và xe cẩu `[04/12, người làm yêu cầu; chờ duyệt]`:** Antigravity làm lại đổ màu nền (shader `Town Solid`/`Town Ground`, `M_TownSolid`, `LaneGround`, bảng màu mới `Art/Town/town_palette_rich.png` tạo bằng `tools/make-town-palette.py`, giữ `city_palette.png`) và số material ba phần xe cẩu. Xe, bãi, đường không đổi.

**040 — Xe cẩu theo gu màu xe `[04/12, người làm yêu cầu; chờ duyệt]`:** ảnh màu gốc Tripo (loang cam, kính trùng thân) được tô lại theo bảng màu xe tải của game bằng `tools/make-crane-paint.py` (`*_son.png`, không đổi model): thân vàng, khối chân cần và cản cam, kính xanh, mâm và đèn trắng, lốp tối, đèn nóc đỏ. Ba material dùng đúng số của xe tải (thay số ở đoạn "Đổ màu phố và xe cẩu"), model có viền tối như xe vàng. Mắt dùng đúng bộ mắt và màu mí của xe vàng (lưới `Art/Cars/Eyes/eyes_crane.asset`, menu `040 Art/Apply Crane Eyes`). Cần cẩu là ống tròn vàng, vòng cam, ống lồng trắng bạc, khớp tối, ròng rọc cam, có viền.

**040 — Cảnh vào màn Khó/Siêu khó `[04/12, người làm yêu cầu theo Sand Blocks; chờ duyệt]`:** bỏ ruy băng; phủ màn đỏ sẫm (Khó) hoặc tím (Siêu khó), quầng sáng, tia xoay, khiên đỏ/tím có đầu lâu (Siêu khó thêm xương chéo và vương miện), chữ to hai dòng, bật to ra rồi mờ, 1,8 s. Hình lấy từ bộ Texture2D của người làm (`Art/UI/Difficulty/`), số ở `DifficultyView` trong `Play.unity`. Nguồn gốc/bản quyền của bộ hình này cần người làm xác nhận trước khi nộp.

**040 — Bảng vào màn `[04/12, người làm yêu cầu theo Sand Blocks; chờ duyệt]`:** bấm nút màn ở trang chủ mở bảng gồm số màn, sao đã đạt, kỷ lục combo, ô chọn trước **Đóng băng** và nút Chơi (thay việc vào chơi thẳng; chọn màn ở bản đồ không đổi). Đóng băng đã chọn chỉ trừ lượt khi dùng: sau băng Màn khó, bảng giới thiệu và bài dạy. Màn không tính giờ ẩn ô này; chưa mở khóa thì mờ; hết lượt thì mở hộp mua.

**040 — Đóng băng chọn trước "nạp đạn" `[04/12, người làm yêu cầu; chờ duyệt]`:** vào màn, biểu tượng hiện giữa màn trên nền tối có vầng sao, đứng 1 s, nền tan (0,3 s) rồi mới lượn như bóng xì hơi (**một vòng**, ảnh xoay đúng 360°, đường bay đổi ngẫu nhiên mỗi lượt, 1,35 s), bị hút méo vào nút Đóng băng, nút nảy rồi bắn tia băng lên đồng hồ như cũ. Lượt chỉ trừ khi biểu tượng vào tới nút; đồng hồ đứng trong lúc bay, bàn chơi vẫn chạm được. Số ở `FeelConfig` nhóm "Đóng băng chọn trước".

**040 — Bóng xe `[03/12, người làm yêu cầu; chờ chơi thử]`:** xe **không còn đổ bóng theo dáng** (nhìn lố, răng cưa); mỗi xe chỉ có bóng tròn đậm, gọn bằng hình xe (khoảng 1 ô), cố định dưới thân (`UiTheme.carCastShadow` tắt). Vật cản, cảnh và xe cẩu vẫn đổ bóng như 028.

**040 — Bảng Thắng `[04/12, người làm yêu cầu]`:** không còn ô xu nổi trên bảng Thắng; xu chỉ hiện khi bay vào ở menu sau khi bấm Nhận (thay phần ô xu của 039 cho bảng Thắng).

**028 — VFX hạt `[27/11, người làm: VFX còn nhạt; chờ chơi thử]`:** giọt nước, bong bóng viền và sao bốn cánh vẽ procedural (`Art/VFX`, menu `028 VFX/Apply Juicy Particles`, phiếu 028-b). Xe ra cổng nổ cú tóe nước + bong bóng + sao, phát cao hơn thanh cổng, rải rộng, to nhỏ khác nhau, bong bóng màu xe pha trắng (`FeelConfig` nhóm "028 — Cú nổ ra cổng"); chữ khen lùi vào bãi 1,9 ô (`praiseInset`) để không đè lên cú nổ. Trần hạt chung 60 → 120.

**028 — Theme phố biển `[27/11, người làm yêu cầu để so sánh; từ 29/11 mặc định là Phố một lối ra, mục 029; chỉ còn trong bảng DEV]`:** khung cảnh thứ hai quanh bãi (cát, quầy kem, dù, dừa, biển ở mép dưới) dựng 3D bằng code (`City/CityBeach.cs`) theo tranh concept A (phiếu 028-a), cùng lưới đường với khu phố. **Khu phố vẫn là mặc định** (`UiTheme.sceneStyle = Town`, màu nền `beachSand`); bảng DEV → Hiển thị đổi qua lại khi đang chơi, không lưu. Màu mới nối cuối bảng `CityMesh` nên sau khi thêm màu phải chạy lại `016 Toy/City Setup` để dựng lại `city_palette.png`.

**028 — Màn đang tải `[27/11, người làm yêu cầu; chờ chơi thử]`:** mở game, vào màn và rời màn che bằng tranh menu, logo và thanh xanh (`LoadingView`, menu `028 UI/Build Loading`, thời gian ở `FeelConfig`); Chơi lại chỉ chớp đen.

**028 — Menu ba trang `[27/11, người làm yêu cầu; chờ chơi thử]`:** Chọn màn | Trang chủ | Cài đặt nằm cạnh nhau, bấm tab hoặc vuốt ngang để trượt (`MenuPager`, `PagerDrag`, menu `028 UI/Build Menu Pages`, chạy sau mọi menu dựng UI cũ).

**029 — Tab Cài đặt `[29/11, người làm chọn bố cục theo Car Match; chờ chơi thử]`:** trang phẳng đầy màn (thay khung nổi): dải đầu trang có biển "Cài đặt", ô Âm thanh và Rung, ô "Hướng dẫn" có nút Xem lại hướng dẫn, số bản ở cuối; thanh tab giữ ở đáy nên không có X. Hình và màu của dự án; không thêm nút cho tính năng game không có. Bảng Tạm dừng trong màn giữ nguyên. Dựng bằng menu `029 UI/Build Settings Page` (chạy sau `028 UI/Build Menu Pages`, đã có thì không đổi). **Màu `[29/11, người làm yêu cầu theo kiểu Car Match, cả bảng Tạm dừng; chờ duyệt]`:** ba lớp sáng tối: dải đầu và biển tiêu đề xanh sáng, nền xanh đậm (27, 42, 109), ô lõm đậm hơn; nút giữ nguyên. Từ 030 bảng Tạm dừng theo khung chung của các bảng nổi (mục 030 ngay dưới); màu xanh đậm chỉ còn ở trang Cài đặt. Hình do `python tools/make-settings-art.py` tạo, gán bằng menu `029 UI/Apply Settings Colours`. Nút "Xem lại hướng dẫn" có biểu tượng quyển sách (`Art/UI/Buttons/ic_guide.png`) và chữ to viền xanh rêu có bóng (`Art/UI/Fonts/ButtonGreenText.mat`), menu `029 UI/Style Help Button`.

**032 — Cài đặt có nút X và nhạc nền `[CHỐT 30/11, người làm chọn mẫu B sau khi xem ba mẫu; thay bố cục 029 ở trên; chờ chơi thử]`:** trang Cài đặt theo ảnh người làm gửi: nút X đỏ cạnh biển tiêu đề (về trang chủ), một ô ba công tắc **Âm thanh · Nhạc · Rung** (chú thích nằm trên ô công tắc). Không thêm thông báo, đăng nhập, hỗ trợ, điều khoản vì game không có. Nút "Xem lại hướng dẫn" **bỏ** `[CHỐT 30/11]`: chỉ còn ở bảng DEV, nên tắt `devTools` thì người chơi không còn cách xem lại. "Âm thanh" chỉ tắt tiếng hiệu ứng, "Nhạc" chỉ tắt nhạc nền (khóa `squeaky-lane.music`). Nhạc là vòng 37 s tự tổng hợp bằng `python tools/make-music.py` (`Audio/Music/music_loop.wav`, **chưa được nghe duyệt**), phát bằng `MusicPlayer` trên GameRoot, âm lượng `FeelConfig.musicVolume` 0,35. Bảng Tạm dừng cũng có ba công tắc này `[CHỐT 30/11]`. Hai hình công tắc nhạc do `tools/make-button-art.py` vẽ. Phiếu `docs/handoff/032-cai-dat.md`.

**042 — Nhạc menu, nhạc trong màn, nhạc gấp cuối giờ `[CHỐT 08/12, người làm chọn sau khi thử]`:** thay vòng tự tổng hợp của 032. Menu phát `Audio/Music/music_menu.ogg`, trong màn phát `music_game.ogg` (`MusicPlayer.menuTrack`/`gameTrack` trên GameRoot); còn `musicRushSeconds` 10 giây thì nhạc nhanh dần tới `musicRushPitch` 1,12 (đóng băng, tạm dừng thì không). Tiếng hiệu ứng giữ bộ cũ. **Hai bản nhạc lấy từ bộ âm thanh của công ty: cần lead cho phép trước khi nộp**; không được dùng thì kéo `music_loop.wav` (vẫn còn trong repo, không vào build) vào `menuTrack` và để trống `gameTrack`.

**033 — Tiếng ra cổng leo thang `[CHỐT 30/11, người làm chọn mẫu E "bong bóng"; chờ nghe trong game]`:** thay tiếng còi "bíp bíp" của 022 và việc nâng cao độ theo chuỗi. Bậc tiếng theo **số xe đã ra trong màn** (không theo đồng hồ): bốn bậc `sfx_exit_1..4` (từ xe thứ năm giữ bậc 4), **xe cuối** luôn là `sfx_exit_last`; Hoàn tác và cẩu xe làm bậc đổi theo trạng thái bãi. Ra cách nhau không quá `comboWindowSeconds` thì chồng thêm chùm bong bóng (trừ xe cuối). Xe cuối ra thì nhạc hạ còn `musicDuckLevel` trong `musicDuckSeconds`. Tiếng do `python tools/make-sfx.py` tạo, gán theo thứ tự trong dòng Exit của `SfxCatalog`. Phiếu `docs/handoff/033-tieng-ra-cong.md`.

**034 — Trang Chọn màn thành con đường lên mây, bản tạm `[CHỐT 01/12, người làm yêu cầu dùng tạm, sửa sau; chờ chơi thử]`:** thay lưới ba cột bằng một con đường hình sin từ dưới lên (`LevelMap`, `LevelRoad`), nút cùng hình với nút màn ở trang chủ và **chỉ ghi số** (`LevelNode`, `LevelButton.prefab`), sao nằm dưới nút, xe nhỏ đứng cạnh màn đang đứng. **Không tiêu đề, không đích**: trên màn 25 đường khuất vào dải mây (`Art/UI/LevelMap/cloud_top.png`, `python tools/make-level-clouds.py`; Image Sliced, viền dưới 660, chỉ phần trắng bị kéo cao). Số đo đường và mây chỉnh trên `LevelMap` ở `LevelScroll` trong scene. Mở khóa mọi màn (`GameConfig.unlockAll`, quyết lại trước khi nộp). **Màn đang đứng** (khóa `squeaky-lane.current`): chọn màn nào thì màn đó thành màn đang đứng; thắng thì sang màn ngay sau nó (màn 25 thì giữ 25); chưa có khóa thì là màn đầu tiên chưa có sao. Ván thắng bằng bảng DEV không đổi khóa. Nền vẫn là tranh menu làm mờ: **bản đồ có cảnh 2D chưa làm** (các bản vẽ thử bị người làm chê, để ở `Logs/`). Phiếu `docs/handoff/034-chon-man.md`.

**030 — Hình sau góp ý của lead `[30/11, người làm yêu cầu làm thử theo bản đề xuất; đã soát trong Play ở Editor, chờ người làm duyệt và thử máy]`:** (1) **viền xe** liền, màu đậm theo màu xe, dựng bằng lưới làm mượt pháp tuyến và stencil (`CarOutline`, `Art/Cars/Outline`, menu `030 Art/Setup Car Outline`); sáu material `AssetCar/M_Car_*` đổi từ `Toy Lit Outline` sang `Toy Lit`; (2) **bảng nổi** (Thắng, Tạm dừng, Kẹt xe, Thất bại, Xác nhận rời, Mở và Mua booster) dùng khung viền dày, nền chuyển sắc, nền sau gần đen, mở nảy 0,22 s; bảng Thắng đổi đỏ / tím và có huy hiệu ở màn Khó / Siêu khó (`Art/UI/Frames030`, menu `030 UI/Apply Dialog Frames`, chạy sau các menu UI cũ); (3) **nút đang giữ** đổi sang hình lõm và chữ lún (`Art/UI/Buttons030`, `UiTheme.pressedSprites`); (4) **trang chủ động**: xe nhún, chớp mắt, logo trôi, bong bóng, nút màn phồng và đổi số sau khi thắng (`MenuIdleView`, `PlayButtonPop`, menu `030 UI/Apply Menu Motion`); cú đổi số và xu bay **chờ màn đang tải tan hẳn**, nút giữ số cũ thêm 0,7 s rồi mới phồng (đổi số khoảng 1,3 s sau khi trang chủ hiện) `[30/11, người làm báo không quay được đoạn đổi số]`. (5) **nút màn Thường** bỏ bong bóng trên viền, mặt và thành nút đổ màu xanh chanh → xanh ngọc `[30/11, người làm yêu cầu chỉ đổ màu, không trang trí; màu chờ duyệt]`. (6) **đế xoay mẫu A** `[CHỐT 30/11, người làm chọn trong ba mẫu; chờ chơi thử]`: mâm kim loại, bốn miếng góc có mũi tên cong cùng chiều xoay; **vàng** khi bàn trống hoặc còn xe xoay được, **xám** khi xe trên bàn không xe nào xoay được (`BoardView.TableLocked`, menu `030 Art/Build Turntable A`). (7) **cổng màu cọc chổi** `[CHỐT 30/11, người làm chọn mẫu H; đã vào game, chờ chơi thử]`: hai cọc chổi màu cổng ở hai đầu, giữa là thảm có mũi tên ra ngoài, cả cổng gọn trong bề ngang một ô; xe ra cổng thì cọc ngả ra rồi bật lại, chổi quay, bọt trắng (`GateView`; cú "ting" vòng và sao đã làm rồi **bỏ** `[CHỐT 30/11, nhịp game nhanh nên không đọc được]`, số ở `FeelConfig` nhóm "030 — Cổng cọc chổi", menu `030 Art/Build Brush Gates`). Cần chắn và huy hiệu của cổng cũ bỏ; ô màu dưới đất trước cổng bỏ (`LaneTheme.gatePads` để trống). Cổng nước giữ hầm rửa cũ. Phiếu `docs/handoff/030-f-mau-cong-mat-chuyen-dong.md`. (8) **nút màn biến hình, mẫu B bọt xà phòng** `[CHỐT 30/11, người làm chọn sau khi xem video dựng thử; đã vào game, chờ xem trên máy]`: thay cú lóe ở (4). Nút co, phồng kèm viền vàng, lớp trắng và bọt xà phòng trùm kín, đổi hình và số bên dưới (khoảng 0,68 s sau khi co), bọt vỡ thành bong bóng và sao trên quầng tối mềm; xu thưởng trồi từ nút, tụ chùm rồi bay lên ô xu (xu chỉ nổ giữa màn như cũ khi nút không đổi, ví dụ chơi lại màn cũ). Nhịp theo video Car Match người làm quay, hình tự vẽ. Số ở `FeelConfig.playPop`; hình `Art/UI/Menu030/menu_pop_{white,halo,rim,shade,bits}*` (`python tools/make-pop-art.py`, cần ảnh chụp nút); menu `030 UI/Apply Button Morph`; code `PlayButtonPop`, `PlayBurstGraphic` (một lưới cho mọi hạt). Phiếu `docs/handoff/030-g-mau-nut-doi.md`. (9) **thanh trên mẫu A và thanh tab mẫu 1** `[CHỐT 30/11, người làm chọn sau khi xem mẫu; ban đầu chọn thanh tab mẫu 2 rồi đổi sang 1; đã vào game, chờ xem trên máy]`: thanh trên kiểu trạm rửa (khung sọc xanh ngọc và kem có bọt, ảnh đại diện là mặt xe hồng, hai ô viền xanh ngọc; ô tim giữ nguyên khung (nội dung đổi ở 039)). Thanh tab xanh biển viền kem chạy liền quanh hộp tab đang chọn, ba biểu tượng mới (bản đồ, trạm rửa, bánh răng), **chữ chỉ hiện ở tab đang chọn**, thanh thấp hơn; hộp đi theo vị trí trang kể cả lúc vuốt, lún giữa đường rồi nảy, giữ tab thì biểu tượng lún (`TabBarView`, `TabPress`, số ở `FeelConfig` nhóm "030 — Thanh tab"). Hình tự vẽ `Art/UI/MenuBars030` (`python tools/make-menu-bars-art.py`), menu `030 UI/Apply Menu Bars`. Scene không còn trỏ năm ảnh thanh tab của Sand Puzzle Clone; ba ảnh trong `Sprites/Pack` vẫn bị atlas `UiSprites` đóng vào build cho tới khi xóa file. Phiếu `docs/handoff/030-h-mau-hai-thanh.md`. `Tools/Squeaky Lane/030 Apply All` chạy cả ba menu. Chạy lại menu `029 UI/Apply Settings Colours` sẽ đưa bảng Tạm dừng về bộ cũ. Phiếu `docs/handoff/030-feel-ui.md`.

**028 — Nút DEV `[27/11, người làm yêu cầu]`:** bảng thử game (hiệu năng, nhảy màn, tự giải, xem model, bật tắt hiển thị) ở giữa mép trên; `GameConfig.devTools` tắt đi khi đưa bản cho người ngoài. Lệnh gian lận trên bãi (thắng, tự giải, thêm giờ, thêm hoàn tác) khiến lượt đó không ghi sao, xu, kỷ lục. **029 `[29/11, người làm yêu cầu]`:** trang **Tiến trình** có chơi lại màn, thêm giờ và hoàn tác, thêm hoặc xóa xu và booster, xóa sao một màn, cho qua mọi màn, hiện lại hướng dẫn, **xóa hết dữ liệu game rồi mở lại như mới cài** (bấm hai lần; từ 042 xóa cả cài đặt âm và rung). Các nút xu, booster, sao, hướng dẫn **ghi thẳng vào tiến trình trên máy**, nên bản nộp phải tắt `devTools`. Code `Scripts/Presentation/Dev/`. **042 `[07/12, người làm yêu cầu]`:** công tắc **Ghim FPS** ở đầu trang Hiệu năng (nhớ qua lần mở sau); **Tự giải màn này** thắng xong thì sang luôn màn kế.

**028 — Phóng to bãi `[27/11, người làm yêu cầu; chờ chơi thử]`:** bãi lớn tự phóng sát viền khi đông xe rồi lùi dần về khung thường khi xe vơi; chụm hai ngón phóng và dời ở mọi màn (`CameraZoom`, số ở `CameraConfig`).

**042 — Sắp hết giờ và xu về ô `[CHỐT 08/12, người làm; đã thử trong Editor, chưa thử rung trên điện thoại]`:** trong vùng sắp hết giờ (`GameConfig.lowTimeRatio`) ô đồng hồ phồng mỗi giây; 10 giây cuối viền đỏ chớp theo nhịp (dùng lại `StuckEdge`); 3 giây cuối rung nhẹ và tiếng đếm cao lên. Xu bay về ô: **mỗi đồng một nhịp rung** và tiếng cao dần theo chùm. **Không thêm rung cho nút giao diện hay combo** (người làm: sợ rung nhiều quá). Số ở `FeelConfig` nhóm "042 — Sắp hết giờ và xu về ô".

**042 `[08/12, người làm yêu cầu; đã thử trong Editor, chờ thử trên điện thoại]`:** đang tự phóng to bằng hai ngón thì **giữ và vuốt một ngón** để xem quanh bãi: vuốt chỗ trống, vuốt hụt cạnh xe hoặc vuốt ngang thân là kéo khung; vuốt dọc thân xe hoặc chạm xe vẫn là cho xe chạy. Thu về khung thường thì cử chỉ như cũ.

**042 — nóng máy `[CHỐT 08/12, người làm: đẹp trước, không hạ chất lượng hình để chữa nóng; FPS phải tốt]`:** đã bỏ phần hạ độ phân giải vẽ, tắt HDR và bớt viền bánh xe. Chỉ giữ GPU instancing cho vật liệu cổng và trạm rửa (hình y hệt; màn 5 đo trong Editor: lượt vẽ 960 → khoảng 780). Vấn đề nóng máy **vẫn còn mở**, chưa đo trên điện thoại.

**013 S4 (đã đóng):** bóng xe dùng chung quad/material ở root, cập nhật theo `CarView.Show`; bãi giữ nguyên tọa độ ô. Cảnh Asset Lab và tool S4 đã gỡ ở 017.

**009-01 ngày 24/11:** đã viết A–F/H–I, không đổi scene/prefab. Người làm yêu cầu bỏ bước Editor vì sát hạn nên **hoãn G**: chưa dùng `PlayArea`, giữ vùng camera cũ theo safe area; không cần gán ô mới. Level Editor dùng chung bảng `DesignKinds` cho schema/nhãn và lấy màu lưới từ `VisualPalette`. Chờ kiểm bản sau F/H/I trong Unity; chi tiết ở phiếu 009-01. `[FILE; CHỐT 24/11]`

### 8.1. Code mẫu (minh hoạ cấu trúc; luật chính xác xem `logic.js`)

**`Core/Rules/PylonRule.cs`**
```csharp
namespace SqueakyLane.Core.Rules
{
    public enum Side { N, W, S, E }

    /// <summary>Luật trụ xoay: mỗi lần chạm xoay thêm 90° cùng một chiều (ngược kim đồng hồ).</summary>
    public static class PylonRule
    {
        // Thứ tự các cạnh khi xoay: Trên → Trái → Dưới → Phải.
        private static readonly Side[] Order = { Side.N, Side.W, Side.S, Side.E };

        /// <summary>Chạm trụ: tăng số lần xoay (0..3). 4 lần chạm thì về chỗ cũ.</summary>
        public static int Rotate(int turns) => (turns + 1) & 3;

        /// <summary>Cạnh mà mặt cổng số 0 đang hướng ra; mặt số 1 nằm ở cạnh đối diện.</summary>
        public static Side Face0(int turns) => Order[turns & 3];
        public static Side Face1(int turns) => Order[(turns + 2) & 3];
    }
}
```

**`Game/LevelTimer.cs`** — đồng hồ, trừ giờ khi hoàn tác, tính sao
```csharp
namespace SqueakyLane.Game
{
    /// <summary>Đồng hồ đếm ngược của một màn. Hết giờ = thua. Không tính giờ nếu TimeLimit &lt;= 0.</summary>
    public sealed class LevelTimer
    {
        public float TimeLimit { get; }      // giây; <= 0 nghĩa là màn không tính giờ
        public float Remaining { get; private set; }
        public bool IsOver => TimeLimit > 0f && Remaining <= 0f;
        public bool Paused { get; set; }     // true khi đang hiện hộp thoại / tutorial

        private const float UndoPenalty = 3f;   // số liệu tạm; sau này đọc từ GameConfig (7.5)

        public LevelTimer(float timeLimit) { TimeLimit = timeLimit; Remaining = timeLimit; }

        public void Tick(float dt)
        {
            if (TimeLimit <= 0f || Paused) return;
            Remaining = System.Math.Max(0f, Remaining - dt);
        }

        /// <summary>Gọi mỗi lần người chơi hoàn tác.</summary>
        public void ChargeUndo() { if (TimeLimit > 0f) Remaining = System.Math.Max(0f, Remaining - UndoPenalty); }

        /// <summary>3★ còn ≥ 50% giờ, 2★ còn ≥ 20%, còn lại 1★. Màn không tính giờ luôn 3★.</summary>
        public int StarsOnWin()
        {
            if (TimeLimit <= 0f) return 3;
            float ratio = Remaining / TimeLimit;
            return ratio >= 0.5f ? 3 : ratio >= 0.2f ? 2 : 1;
        }
    }
}
```

**`Game/InputController.cs`** — khung (chi tiết chạm nửa xe ở mục 6.2)
```csharp
// Thứ tự ưu tiên khi chạm: (1) nút bàn xoay → (2) trụ xoay → (3) xe (chạm nửa hoặc vuốt).
// Chỉ phát "lệnh" (CarMoveCommand / RotateCommand); không tự đụng vào trạng thái luật.
```

---

## 9. Kiểm thử và chất lượng `[ĐỀ XUẤT]`

- **Golden test:** xuất từ prototype danh sách (màn → số nước ngắn nhất, lời giải) cho 25 màn; test EditMode của solver C# phải **khớp 100%**.
- Test luật cho từng cơ chế (cổng nước + bùn, portal, xe tải đẩy, trụ xoay 4 hướng, đèn đổi sau mỗi lượt, bàn xoay).
- Test `LevelTimer`: hoàn tác trừ giờ, hết giờ = thua, sao đúng ngưỡng.
- Chạm nhanh liên tiếp: không xe chồng hình; hoàn tác giữa lúc xe đang chạy phải huỷ mọi animation rồi dựng lại từ trạng thái cũ.
- Kiểm trên điện thoại thật: fps ≥ 30, nút bàn xoay không bấm nhầm, đọc được cơ chế ở góc nghiêng đã chọn, build < 250 MB.
- Kiểm chứng: AI cầm gậy chạy biên dịch/test/Console/Play **qua MCP** (hoặc CLI khi Editor đóng) và ghi vào phiếu; visual/feeling kiểm bằng ảnh Game view (người làm gửi hoặc chụp qua MCP nếu có), video hoặc APK quay màn hình. Chưa nối MCP thì ghi "chưa chạy". `[CHỐT 25/11, thay 22/11]`

---

## 10. Lộ trình 9 ngày `[ĐỀ XUẤT — chưa duyệt; chờ xác nhận hạn chót]`

| Ngày | Việc chính | Xong khi |
|---|---|---|
| 1 (21–22/11) | Điền mục 3.1 từ project 3D trống đã tạo; dựng `.asmdef`; Claude xuất 25 màn JSON + golden; port mô hình + `MoveResolver` cơ bản | Project mở được, test mẫu chạy |
| 2–3 | Port đủ luật (bùn, cổng nước, ô vòi xịt, bùn văng, vũng sơn, portal, xe tải, trụ, bàn xoay, đèn); solver C# + golden test | Golden test khớp 100% |
| 4–5 | Dựng bãi từ JSON bằng khối xám; input (chạm nửa xe + vuốt + nút bàn xoay); hoàn tác; đồng hồ; gợi ý (3 lần/màn); thắng/thua | Chơi được 25 màn bằng khối xám trong Editor |
| 6–7 | Thay asset thật/low-poly; camera 65°; chống che; ngôn ngữ cơ thể xe; VFX + SFX | Nhìn và nghe "đủ sống" |
| 8 | Build APK, đo fps, chỉnh giờ/sao; sửa lỗi | Chạy mượt trên máy thật |
| 9 | Đánh bóng, quay video demo, chốt PROJECT.md | Bản gửi lead |

**Thứ tự cắt nếu trễ** (cắt từ dưới lên, từ trên xuống là giữ): lõi chơi + hoàn tác + giờ + thắng/thua → 25 màn chạy được → camera/feeling → SFX/VFX phụ → Gợi ý → asset thật đẹp. Rủi ro lớn: làm 3D + toàn bộ cơ chế + 25 màn trong 9 ngày; nếu hết hạn thì ưu tiên **chỉnh tốt ít cơ chế** hơn là đủ mọi thứ mà thô.

---

## 11. Rủi ro

| Rủi ro | Giảm thiểu |
|---|---|
| Quá nhiều việc trong ~9 ngày | Cắt theo thứ tự ở mục 10; dùng JSON + golden để khỏi dựng/kiểm màn tay |
| Đồng hồ + thua hết giờ làm câu đố bị căng, lỗ hổng cân bằng | Giờ rộng, màn học cơ chế không tính giờ, chỉnh theo người chơi thật |
| Chạm nút bàn xoay bấm nhầm xe | Ưu tiên nút hơn xe, vùng chạm lớn, thử máy thật |
| Che thông tin ở góc nghiêng | Hạ chiều cao vật, tự mờ vật che, có thể đưa về nhìn thẳng từ trên |
| Port luật sang C# lệch prototype | Golden test + test từng cơ chế |
| Hai AI hiểu khác nhau | Phiếu bàn giao trong repo, Claude review trước khi push |
| IP kiểu *Cars* | Dùng nhân vật riêng lấy cảm hứng; xem mục 3 |
| Bản quyền/nhãn hiệu tên game | Tên "Squeaky Lane" là tên làm việc, chưa tra nhãn hiệu `[CHƯA CHỐT]` |

---

## 12. Điểm còn mở

**Đã chốt vòng 21/11 (tối):** hạn 30/11 · thua khi hết giờ · gợi ý có chi phí · project 3D trống đã tạo · JSON + file config · tạm giữ các cơ chế bậc B · ưu tiên 25 màn, tool để sau.

**Còn mở:**
1. (Đã chốt 26/11: package, Portrait, IL2CPP, ARM64 — xem 3.1. Đã build APK đầu tiên 26/11. Còn: cài thử trên máy thật, icon app.)
2. (Đã chốt 22/11: giữ "Kẹt xe".)
3. (Đã chốt 22/11: barie chưa đưa vào 25 màn, còn thời gian thì thêm.)
4. (Đã chốt 22/11: bùn dày "?" bỏ khỏi 25 màn.)
5. Con số giờ/gợi ý mặc định ở mục 6.4 có ổn không.
6. Tên "Squeaky Lane" (chưa tra nhãn hiệu); có cần iOS; lead xem qua APK, có cần thêm video không.
- **Báo kẹt / cảnh báo nháy `[người làm 04/12: để sau 041]`:** người chơi không đọc được vì sao xe ở xa nháy. Hướng đã bàn: bỏ báo hết đường thắng sớm, bỏ cảnh báo và chặn nước sau Hoàn tác; chỉ thua khi không xe nào còn ra được. Chi tiết: phiếu 041, mục "Để sau".

---

## 13. Sổ công việc

| NNN | Việc lớn | Nhánh | AI | Trạng thái | Verdict | Liên quan |
|---|---|---|---|---|---|---|
| — | Tài liệu: `PROJECT.md`, `AGENTS.md`, `CLAUDE.md`, `CODEX.md` (làm trong chat, 21/11) | — | Claude | Xong (đã commit 22/11) | — | — |
| 001 | Khung thư mục và assembly Core/Game/EditMode | `001-project-skeleton` | Codex | Xong (đã merge 22/11) | APPROVE (Claude 22/11) | — |
| 002 | Dữ liệu cho Core: 31 màn cũ sang JSON object + golden trace từ `logic.js` | `002-level-data` (worktree riêng, chưa dùng) | Claude | Hoãn: gộp vào việc 005 của Codex (`docs/handoff/core-plan.md`) | — | — |
| 003 | Model và luật Core phần 1 + EditMode tests | `003-core-rules-1` | Codex | Xong (đã merge 22/11) | APPROVE (Claude 22/11) | 001 |
| 004 | Core luật phần 2: portal, trụ xoay, barie/chốt + EditMode tests | `004-core-rules-2` | Codex | Xong (đã merge 22/11) | APPROVE (Claude 22/11) | 003 |
| 005 | Dữ liệu chuẩn: 31 JSON object + golden trace và tool Node | `005-golden-data` | Codex | Xong (đã merge 22/11) | APPROVE (Claude 22/11) | 002, 004 |
| 006 | Bộ nạp JSON + phát lại golden trace kiểm luật Core | `006-loader-trace` | Codex | Xong (đã merge 22/11) | APPROVE (Claude 22/11) | 003–005 |
| 007 | Solver BFS, tìm thắng/gợi ý theo bước và đo màn 16 | `007-solver` | Codex | Xong (đã merge 22/11); cấp phát kiểm tiếp ở 008 | APPROVE có điều kiện (Claude 22/11) | 003–006 |
| 008 | Chơi được trên màn hình: phiên chơi, khối 3D, input/animation/nút debug | `008-playable` | Codex | Đã merge 23/11; phần chưa kiểm giữ trong phiếu | APPROVE có điều kiện (Claude 23/11) | 003–007 |
| 009 | Điều hướng, HUD/panel, âm thanh/rung và tool sửa màn/config ngoài Play | `009-audio-ui` | Codex | Đã vào main 24/11; EditMode352/0/1; còn V3 Android | APPROVE có điều kiện (Claude 24/11) | 008 |
| 009-01 | Dọn nợ thiết kế 009: Pause nền, setup/metadata/test màn, tách nút bàn xoay và âm/rung, gom schema Editor | `009-01-code-cleanup` | Codex, Claude | Đã vào main 24/11; phần kiểm chưa ghi giữ trong phiếu, G hoãn | APPROVE có điều kiện (Claude 24/11) | 009 |
| 010 | Xe Kenney: prefab bọc, colormap theo màu, CarCatalog và tích hợp hiển thị | `010-kenney-cars` | Codex, Claude | Đủ12 prefab, tải nối thùng2.82ô; chờ Run All mới/Play/ảnh20 trước merge | APPROVE có điều kiện (Claude 25/11) | 008, 009-01 |
| 011 | Bãi xe và cơ chế ra hình: MechanicCatalog, mặt bãi, cơ chế bậc A | `011-lot-mechanics` | Codex, Claude | P1: ảnh Claude đã nhận; portal trắng/chanh/cyan, Run All524/0/1; chờ Console Play sau đổi màu, người làm commit/merge; visual tiếp ở011-01 | APPROVE có điều kiện (Claude 25/11) | 010 |
| 011-01 | Làm đẹp nhanh bằng code/tool: camera/ánh sáng, HUD, tấm sơn trước cổng, bỏ chữ nổi, cảnh quanh bãi; học làm tay dời sau | `011-01-visual-hand-pass` (không mở) | Codex, Claude | Bỏ 25/11: phần V1–V7 gộp vào 013 khung nhìn; mục "Học sau" giữ trong phiếu | — | 011 |
| 012 | Cảm giác lõi: ngôn ngữ cơ thể xe, bánh quay, khoảnh khắc rửa, rung màn hình, ăn mừng thắng | `012-core-feel` | Codex, Claude | Xong theo quyết định người làm25/11; Run All552/0/1 theo phiếu; còn kiểm Android/Stats ở013 | APPROVE B/C (Codex25/11); Claude review phần trước, người làm chốt feeling | 011 |
| 013 | Theme + UI: skin HUD/hộp thoại, font tiếng Việt, camera và cảnh quanh bãi; APK đầu tiên | `013-theme-ui` | Codex, Claude | P1–S3 đã commit; Run All S3 561/560/0/1; S4 code/menu hoàn thiện, chưa áp Play; AssetLab36 mẫu đã tạo và người làm xác nhận đổi mẫu được; người làm tự kiểm lỗi sau, chưa chốt Run All/Console/Stats16; S5 hoãn | Claude: S1 APPROVE có điều kiện; S2 CHANGES→F1–F6/S3 theo người làm; nợ Codex review S3 giữ nguyên, S4 chờ kiểm + Claude review ảnh | 012 |
| 014 | VFX và juice: UI (popup, sao, nút, đồng hồ), gameplay (cổng, rửa, bùn, chọn xe/gợi ý, Hoàn tác), khoảnh khắc (xe thả vào, pháo giấy toàn màn); có thể lấy sprite VFX từ rar | `014-car-feel` (mở 26/11, phần xe chạy) | Claude, Codex | Đang làm phần **xe chạy** (bứt tốc, lắc khi đâm, vệt bánh, đèn) theo `docs/handoff/014-car-feel.md`; asset Codex ở phiếu 014-a; phần UI/cổng/pháo giấy chưa làm | — | 012, 013 |
| 015 | Hình đồ chơi: cổng rửa xuyên qua, camera 58°, chữ nét, shading xe, theme nền | `015-toy-look` (mở 26/11 từ `014-car-feel`) | Claude, Codex | 5 bước đã làm, Run All 583/582/0/1; chờ người làm chơi thử | 015-a APPROVE, 015-b APPROVE có sửa (Claude) | 013, 014 |
| 016 | Thế giới đồ chơi: phố quanh trạm rửa, xe chạy theo phố, cơ chế vẽ lại, mảng sơn xe, main menu, chọn màn | `016-toy-world` (mở 26/11 từ `015-toy-look`) | Claude, Codex | Đã chạy trong game, gồm khu phố hoạt hình; Run All 588/587/0/1; chờ người làm chơi thử | 016-a APPROVE có sửa; b, c, d APPROVE (Claude) | 015 |
| 017 | Dọn dự án trước khi build: xóa tool dùng một lần, HUD gỡ lỗi, Asset Lab; gộp code trùng | `017-cleanup` (mở 26/11 từ `016-toy-world`) | Claude | Chờ người làm chơi thử | — | 016 |
| 018 | Combo bằng hình, kỷ lục theo màn, hiệu ứng kỷ lục mới ở bảng kết quả | `018-combo` (mở 26/11 từ `017-cleanup`) | Claude, Codex | Chờ người làm chơi thử | APPROVE hình 018-a (Claude 26/11) | 017 |
| 019 | Hướng dẫn: bãi tập theo cơ chế, vùng sáng, bàn tay, Bỏ qua/Xem lại, gợi ý bằng tay | `019-tutorial` (mở 26/11 từ `018-combo`) | Claude | Chờ người làm chơi thử | — | 018 |
| 020 | Chữ khen khi xe sạch ra cổng vẽ trên HUD cho dễ đọc | `020-praise-text` (mở 26/11 từ `019-tutorial`) | Claude | Chờ người làm chơi thử | — | 012, 019 |
| 021 | Bố cục UI, luồng chuyển màn và thay asset theo góp ý anh lead | `021-ui-flow` (mở 27/11 từ `020-praise-text`) | Claude, Codex | Asset chờ review. Kế hoạch luồng UI chờ duyệt | — | 016, 019, 020 |
| 021-01 | Xếp lại HUD, Cài đặt, Tạm dừng, main menu; tranh menu mới; sửa hai lỗi bảng Thắng | `021-01-ui-layout` (mở 27/11 từ `main`) | Claude, Codex | Chờ người làm chơi thử | APPROVE tranh 021-b (Claude 27/11) | 021 |
| 022 | Bàn xoay giữ hướng xe, tiếng mới, pháo giấy, bùn dính sát thân | `022-feel-polish` (mở 27/11 từ `021-01-ui-layout`) | Claude, Codex | Chờ người làm chơi thử | APPROVE 022-a, 022-b (Claude 27/11) | 021 |
| 023 | Bảng nhận thưởng khi thắng, số xu; ô rửa thành mái trạm rửa mini | `023-reward-washroof` (mở 27/11 từ `022-feel-polish`) | Claude, Codex | Chờ người làm chơi thử | APPROVE 023-a (Claude sửa), 023-b (Claude 27/11) | 014, 021 |
| 024 | Hộp Kẹt xe (Hoàn tác −50% giờ / Chơi lại), hộp Thất bại, khung hộp thoại có bóng | `024-stuck-popup` (mở 27/11 từ `023-reward-washroof`) | Claude, Codex | Chờ người làm chơi thử | APPROVE 024-a (Claude 27/11) | 019, 023 |
| 025 | Xe có mắt trên kính ở main menu và hộp Kẹt xe; tim và xu 3D mờ; bảng thắng theo mẫu, dấu kỷ lục ở góc thẻ | `025-car-faces` (mở 27/11 từ `024-stuck-popup`) | Claude, Codex | Đã vào game, chờ người làm chơi thử | Người làm chọn menu B, khóc A; APPROVE 025-b (Claude 27/11) | 021, 024 |
| 026 | Con dấu kỷ lục đặt sẵn trong scene, menu dựng UI không ghi đè chỉnh tay, hết giờ dùng hộp Thất bại | `026-editable-ui` (mở 27/11 từ `025-car-faces`) | Claude | Chờ người làm chơi thử | — | 018, 024, 025 |
| 027 | Bộ nút đồng bộ, bảng Tạm dừng và công tắc mới; giới hạn hoàn tác 5 lần mỗi lượt | `027-buttons-pause-undo` (mở 27/11 từ `026-editable-ui`) | Claude, Codex | Đã vào game, chờ người làm chơi thử | Người làm duyệt hình, công tắc A; APPROVE 027-a (Claude 27/11) | 024, 026 |
| 029 | Booster mở dần, dạy ngay trên màn, 25 màn có Khó/Siêu khó, cần cẩu 3D | `029-boosters-levels` (mở 28/11 từ `028-phone-feedback`) | Claude, Codex | Đang làm | — | 019, 023, 027, 028 |
| 028 | Sửa tổng hợp 11 ghi chú sau khi chơi trên điện thoại (một nhánh) | `028-phone-feedback` (mở 27/11 từ `027-buttons-pause-undo`) | Claude, Codex | Đang làm: xong mục 1, 2, 3, 7 và phần bong bóng của mục 6 | — | 021, 027 |
| 030 | Cảm giác chạm xe, viền xe, bảng và trang chủ động, đế xoay và cổng mới, nút màn biến hình | `030-feel-ui` (mở 30/11 từ `029-boosters-levels`) | Claude, Codex | Đang làm; chưa thử trên điện thoại | — | 029 |
| 031 | Dọn code: bỏ tool Editor dùng một lần, gợi ý cũ và hàm không ai gọi (menu `Tools/Squeaky Lane/...UI, Toy, VFX` nêu trong tài liệu cũ đã xóa; còn Level Editor, Sync Levels, Car Outline, Car Eyes); bỏ khu phố cũ, phố biển, phố tấm hình (chỉ còn Phố 3D, hết nút đổi khung cảnh ở bảng DEV) và bãi tập `Resources/Tutorial`; tài liệu cũ nhắc các phần này là lịch sử | `031-don-code` (mở 30/11 từ `030-feel-ui`) | Claude | Chờ người làm chơi thử | — | 030 |
| 032 | Trang Cài đặt có nút X, công tắc Nhạc và nhạc nền; bỏ nút Xem lại hướng dẫn | `032-cai-dat` (mở 30/11 từ `031-don-code`) | Claude | Chờ người làm nghe và chơi thử | — | 029 |
| 033 | Tiếng ra cổng leo thang theo số xe, tiếng riêng cho xe cuối, nhạc hạ nhỏ | chung nhánh `032-cai-dat` `[CHỐT 30/11]` | Claude | Chờ người làm nghe | — | 032 |
| 034 | Trang Chọn màn thành con đường lên mây, nhớ màn đang đứng, sửa ô Khó hóa xanh khi vuốt (bản tạm, bản đồ có cảnh để sau) | chung nhánh `032-cai-dat` | Claude | Chờ người làm chơi thử | — | 029 |
| 035 | Sửa lỗi bảng DEV, "Mua & dùng" booster, tặng 2 lượt, dạy chụm hai ngón ở màn 2 | `035-dev-booster` (mở 01/12 từ `032-cai-dat`) | Claude | Chờ người làm chơi thử | — | 019, 029 |
| 036 | Xe đẹp hơn: viền 1,0, sơn bớt bóng, xe tải đồ chơi thùng hở có dải màu như xe con; viền phố 0,5; mép mắt liền; nền bãi gạch mờ; cảnh xa rõ lại và khay booster; header một hàng xu · giờ · màn; xe chậm một lần ở cổng, bỏ bứt tốc lúc thắng; rửa xe ở hầm có nước, bọt, sao | `036-xe-dep` (mở 01/12 từ `035-dev-booster`) | Claude | Chờ người làm chơi thử | — | 010, 029, 030 |
| 038 | Chuyển cảnh và mở/đóng bảng cho mượt | `038-chuyen-canh` (mở 03/12 từ `036-xe-dep`, vì `main` chưa có 036) | Claude | Chờ người làm chơi thử | — | 030, 036 |
| 040 | Chạm tự đi; xe về dáng gốc; pháo hoa tuyết Đóng băng | `040-sua-luat` (mở 03/12 từ `038-chuyen-canh`) | Claude, Antigravity | Đang làm; chờ chơi thử | — | 039, 036 |
| 041 | Chương 2: 25 màn thử mạch độ khó (2-1…2-25), đổi chương trong DEV | `041-chuong-2-level` (mở 04/12 từ `040-sua-luat`) | Claude | Đang làm | — | 029 |
| 042 | Đổi tên object trong `Play.unity` theo chuẩn (Anh, PascalCase, không số); thêm object phân vùng root. **Tên cũ trong các đoạn PROJECT.md ở trên (ví dụ `016 Hero`, `036 Header Fog`, `025 Record Stamp`, `013 Card`) nay đã đổi: tra bảng `docs/handoff/042-bang-doi-ten.md`** | `042-doi-ten-scene` (mở 07/12 từ đầu `041-chuong-2-level`) | Claude | Chờ người làm chơi thử | — | 041 |
| 043 | Thử nghiệm theo Sand Blocks / Car Match (11 mục bật tắt trong DEV) | `043-thu-nghiem-sandblock` (mở 08/12, xóa cùng ngày theo yêu cầu) | Claude | **Bỏ**; chỉ lấy phần nhạc sang 042 | — | 042 |

**Kế hoạch từ 008:** `docs/handoff/play-plan.md` thay `core-plan.md` §7–9; 008 gộp logic phiên chơi + hiển thị + điều khiển, có thể commit theo mốc A/B/C, Claude review một lần cuối. 008 chưa có Navigator/điều hướng; phần đó là 009-A. `[CHỐT 22/11]`

**007 — kiểm chứng còn nợ:** đã chạy EditMode 314 qua/0 đỏ trước lần sửa bộ đo cấp phát. Người làm cho hoãn chạy lại bộ đo; số cấp phát `0 byte` của lượt cũ không hợp lệ, bản đo Profiler mới chưa chạy lại. Thời gian BFS màn 16 trung vị 1587,401 ms trong Editor; không suy thành hiệu năng Android. `[CHỐT 22/11; chi tiết: docs/handoff/007-solver.md]`

(Một dòng mỗi **việc lớn**, `NNN` theo thứ tự mở việc; việc nhỏ không ghi. Không cần ghi hash commit. Cột `Liên quan` nối việc sửa với việc gốc, ví dụ `004`.)

---

## 14. Tài liệu liên quan (Project "CTY - Idea")

- `claude/tram-rua-xe-v10-cong-tuong-tru-xoay.md` — luật cổng tường, trụ xoay, nút Gợi ý, màn 20–31, công cụ.
- `claude/tram-rua-xe-v9-co-che-moi.md` — xe tải, barie liên động, lý do chọn cơ chế.
- `claude/tram-rua-xe-noi-dung-se-sua.md` — dáng xe theo màu, điều khiển chạm, ngôn ngữ cơ thể, theme, góp ý của lead.
- Prototype: `tram-rua-xe-v10.html`; nguồn ở `/home/claude/proto` (`src/logic.js`, `tools/`, `test/`).
- **Bản chép trong repo:** `docs/reference/prototype/` (`src/logic.js`, `tools/`, `test/`, `levels-export/` là 31 màn cũ kèm `minMoves`). Chỉ để đối chiếu, không nằm trong `Assets`. Lưu ý: màn 17–19 chưa có `minMoves` (vượt 300.000 trạng thái), màn 16 cần `maxStates` > 60.000; 25 màn mới theo bộ cơ chế mục 5.1 **chưa được sinh**.
- **Dữ liệu chuẩn dạng object:** `docs/golden/` gồm 31 JSON màn cũ + trace seed cố định, dành cho kiểm loader/luật/solver C#; không phải 25 màn cuối và không vào APK. Trace schemaVersion=2 giữ 8 chuỗi random/màn và thêm một chuỗi lời giải ngắn nhất cho mỗi màn đã biết minMoves. Định dạng/cách sinh và kiểm: `docs/golden/README.md`; lệnh kiểm `node docs/golden/tools/verify.js`. Màn 17–19 giữ `minMoves=-1`, `solveExhausted=false` (chưa kết luận tối ưu). `[FILE]`
