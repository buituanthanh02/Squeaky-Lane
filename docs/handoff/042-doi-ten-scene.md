# 042 — Đổi tên object trong Play.unity theo chuẩn     Cỡ: M     Trạng thái: Chờ người làm chơi thử
Đang cầm: Claude        AI tham gia: Claude
Liên quan: —  (nhánh mở từ đầu `041-chuong-2-level`, không từ `main`, vì scene ở 041 khác `main` và cây làm việc đang có sửa dở của người làm)

## Mục tiêu
Cây Hierarchy gọn như dự án công ty: một ngôn ngữ (tiếng Anh PascalCase, không dấu, không khoảng trắng), tên nói vai trò, không số ticket, có object phân vùng ở root. Game chạy y như cũ.

## Phạm vi — Làm / Không làm
- Làm: đổi tên 399/504 GameObject trong `Play.unity` qua Editor (MCP); đổi tên 5 con của prefab `LevelButton`; sửa mọi chuỗi tên trong code và test cùng đợt; 3 object phân vùng ở root; bỏ số ticket khỏi tên object/mesh tạo lúc chạy.
- Không làm: đổi tên file asset/prefab, field serialize, giao diện tham chiếu (mọi tham chiếu scene là fileID nên không đổi); không đụng `GameRoot.prefab` và các prefab VFX/xe (tên con ở đó không có số); không đụng `CityMap.cs` (file chưa theo dõi của người làm, còn chuỗi `"034 Bản đồ màn"`, đó là tên Mesh asset, không phải object).

## Quy ước tên
- Bỏ tiền tố 3 số; bỏ khoảng trắng (`Record Stamp` → `RecordStamp`); Việt → Anh theo vai trò (bảng dưới).
- Anh em cần phân biệt dùng **chữ**, không số: `Sao 0..7` → `StarA..StarH`, `Trail 0..6` → `TrailA..TrailG`, `Saga 1..4` → `SagaA..SagaD`.
- Theo ngữ cảnh cha: `013 Body` trong `ButtonVisual` → `Body`, trong `Card` → `Content`; `030 Body/Floor/Glow` trong `Card` → `CardBody/CardFloor/CardGlow`; `013 Skin` → `Background` (trong `Header` → `Ribbon`).
- **`013 Header` (Thắng/Thua/Tạm dừng) → `TitleBar`, không phải `Header`**: `UiMotion` chỉ làm tiêu đề nảy khi thẻ có con tên đúng `Header`; đổi thành `Header` sẽ âm thầm thêm hiệu ứng nảy vào ba hộp đó. Muốn thống nhất thì làm riêng.
- `Main Camera`, `Directional Light`, `EventSystem`, `Canvas`, `GameRoot` giữ nguyên (tag/quy ước Unity).

## Object phân vùng ở root (GameObject rỗng, chỉ Transform)
Thứ tự: `=========== ENVIRONMENT/CAMERA & LIGHT ===========` · Main Camera · Directional Light · `=========== UI ===========` · EventSystem · Canvas · `=========== GAMEPLAY ===========` · GameRoot (· `WashShow` do code tạo lúc chạy, xếp cuối). **Thứ tự tương đối của 5 object thật giữ nguyên** (không reparent) nên thứ tự `Awake` không đổi. `WashShow` (trước là `036 Wash Show`) chỉ có lúc chạy, không lưu trong scene.

## Code/test đổi (chuỗi tên)
- Tìm theo tên trong scene: `BoosterHud` (`ButtonVisual/Icon`), `CornerPill` (`Plus`, `Ghost`, `Delta`), `MenuPager` (`Icon`, `Caption`), `NavigationView` (`Plus`, `CoinPill`, `Hearts`, `Coins`, `CoinIcon`, `Amount`).
- Tên con tạo lúc chạy, nay không số và duy nhất theo vai trò: `CarEyes`, `CarOutline`, `CarShine`, `PlanarShadow`, `MudSkin`, `MudBlob`, `TireTrail`, `ContactShadow`, `CraneRig`, `WashShow`, `FreezeBackdrop`, `FreezeLoad`, `Bit`, `TrayShadow`, `InputBlocker`, `UndoCost`, `UndoGhost`, `Wand`, `WinShow`, tên mesh phố/bóng/cỏ. (Chọn tên có chữ riêng, không `Shadow`/`Eyes` trần, để khỏi trùng tên con trong model xe.)
- 14 file test sửa đường dẫn theo tên mới (`Buttons027`, `Reward023`, `Hud036`, `WinShow021`, …). Không đổi logic test, không tắt test nào.
- Không còn chuỗi `"NNN ..."` làm tên object trong `Scripts/` (trừ `CityMap.cs`, tên test tự đặt như `"010 test"`, nhãn nút `120 FPS`, `Debug.Log`).

## Tiêu chí xong + bậc kiểm
- V2. Scene không còn tên có số/dấu/khoảng trắng dưới Canvas (đã đếm: 0). Không có hai anh em trùng tên (đã kiểm trên bảng đổi tên).
- So YAML `HEAD` với bản mới: 2016 → 2022 document; chỉ khác `m_Name`, 3 cặp GameObject+Transform phân vùng, và danh sách `SceneRoots`. Không đổi giá trị nào khác (đã kiểm bằng script).
- EditMode: **877 qua / 0 đỏ / 1 bỏ qua** (bài đo Profiler `Explicit`, vốn bỏ qua).
- Play trong Editor: vào Play, Console **0 lỗi/0 cảnh báo**; bấm Chơi → hộp Vào màn → Chơi → màn chơi → Tạm dừng chạy đúng, `InputBlocker` sinh ra; chạy `CornerPill.Create` với tên mới cho ô tim và ô xu (có `Plus`) không lỗi; 37 đường dẫn tìm-theo-tên trong scene đều thấy.

## Giả định · Chưa kiểm
- **Chưa thấy ảnh Game view đúng**: ảnh chụp qua MCP lần này cho khung xanh nhạt/lệch (view nhỏ 322×640, Editor không focus) nên **không dùng làm bằng chứng**. Cần người làm chơi thử: menu (Chọn màn/Home/Cài đặt, ô xu, ô tim, nút Chơi), màn chơi (HUD, booster), hộp Tạm dừng/Thắng/Thua/Kẹt/Rời màn/Vào màn/Mua booster, xe có mắt/viền/bóng, bóng xe và khi thắng (WinShow).
- Chưa kiểm trên máy thật; chưa kiểm hộp Thắng/Thất bại bằng tay (chỉ kiểm qua test và đường dẫn).
- `PROJECT.md` còn nhắc nhiều tên cũ (ví dụ `036 Header Fog`, `025 Record Stamp`): đã thêm một dòng "tên cũ → tên mới" trỏ tới phiếu này thay vì sửa từng chỗ.

## Phát hiện ngoài phạm vi (ghi, không sửa)
- `CoreFeel.prefab` còn tên con tiếng Việt (`Pháo giấy`, `Bọt`, `Nước`, `Hơi và bụi`, `Sao`); prefab VFX, không nằm trong scene lưu sẵn.
- `CityMap.cs` (chưa theo dõi) còn `"034 Bản đồ màn"` — sửa khi người làm commit file đó.
- Tooltip/`[Header]` trong config và comment còn nhắc số ticket (không phải tên object).

## Bạn cần hiểu
- Code tìm con bằng `Find("tên")`: đổi tên trong scene mà không đổi chuỗi trong code thì **không báo lỗi**, chỉ trả null rồi tính năng im lặng hỏng. Vì vậy đổi cả hai trong một đợt và kiểm bằng đường dẫn.
- Tham chiếu `[SerializeField]` lưu theo fileID nên **đổi tên object không làm hỏng chúng**; chỉ chuỗi tên mới hỏng.
- Hai object cùng tên anh em là hợp lệ trong Unity nhưng `Find` chỉ lấy cái đầu, nên mỗi tên mà code dùng phải duy nhất.

## Verdict: chưa review (người làm chơi thử trước khi merge)

## Trao đổi
2026-12-07 06:25 · Claude → Người làm · [BÁO]: xong đổi tên; đã lưu scene và prefab LevelButton, chưa chơi thử trên máy; bảng chi tiết ở `042-bang-doi-ten.md`.
2026-12-07 · Claude → Người làm · [BÁO]: đổi nốt tên object sinh lúc chạy và con trong prefab (lần trước còn sót): `TurntableButtons/TurntableTapArea/RotateBadge`, `BoardRuntime`, `Car_N`, `LevelButton_N`, `SfxVoice_N`, `MudOverlay`, `RollerL`, `PostL`, `BeamL`… Đổi chuỗi tìm theo tên (`WashStationView`, `BoardView` FaceA/FaceB) và test cùng đợt. EditMode 877 qua / 0 đỏ / 1 bỏ qua; nạp cả 27 màn trong Play: không còn tên có dấu/khoảng trắng (trừ `Main Camera`, `Directional Light`, object TMP tự sinh), Console 0 lỗi. Chưa chơi tay, chưa thử máy thật. Mục "prefab VFX còn tên tiếng Việt" ở trên đã xong; còn `CityMap.cs` (chưa theo dõi).
2026-12-07 22:57 · Claude → Người làm · [BÁO]: người làm giao thêm trên nhánh này: bài dạy "gặp lần đầu" cho bộ 27 màn, giải thích lúc kẹt xe / hết giờ / sau Hoàn tác, nút DEV xóa hết dữ liệu (PROJECT §6.5). Đã kiểm: EditMode 875 đạt, 1 bỏ qua; Play trong Editor đủ 10 bài, 4 lời giải thích, nút xóa; Console sạch. Chưa kiểm: thao tác ngón tay thật trên máy.
2026-12-07 23:27 · Claude → Người làm · [BÁO]: sửa Xe cẩu bị khựng, lời kẹt xe chỉ ở màn gặp đầu tiên, DEV ghim FPS lên đầu trang, tự giải xong sang màn kế. Đã kiểm: EditMode 876 đạt, 1 bỏ qua; Play trong Editor; Console sạch. Chưa kiểm: trên điện thoại.
2026-12-08 00:46 · Claude → Người làm · [BÁO]: slide báo cáo ở docs/slides/Squeaky_Lane_Bao_Cao.pptx (11 trang, trang 11 là video demo 42 giây, bản cắt ở docs/slides/Squeaky_Lane_Demo_Ngan.mp4, chưa commit). Còn chờ làm: giữ và vuốt để di chuyển camera khi phóng to; máy nóng khi chơi ở 60 fps (chưa đo, chưa sửa).
2026-12-08 08:45 · Claude → Người làm · [BÁO]: thêm giữ và vuốt để xem quanh khi phóng to; đỡ nóng máy (vẽ 810 px, tắt HDR, bớt lượt vẽ viền bánh xe và cổng). Đã kiểm: EditMode 885 đạt, 1 bỏ qua; Play trong Editor ở màn 5; Console sạch. Chưa kiểm: trên điện thoại (độ nét, độ nóng, cảm giác kéo).
2026-12-08 08:56 · Claude → Người làm · [BÁO]: theo yêu cầu "đẹp trước", đã gỡ hạ độ phân giải, tắt HDR, bớt viền bánh xe; giữ nguyên giữ-và-vuốt và GPU instancing (hình không đổi). EditMode 882 đạt, 1 bỏ qua. Nóng máy còn mở.
2026-12-08 09:38 · Claude → Người làm · [BÁO]: chạm tự đổi hướng nay chạy lại đường giải đang giữ trước khi dò (mới: Core/Solver/PathReplay.cs, StuckDetector.KnownPath, TapAssist nhận đường đã biết). Đã kiểm: EditMode 886 đạt, 1 bỏ qua; Play màn 10: thế đầu đổi được 5 lượt (cách cũ 0), Console sạch. Chưa kiểm: chạm tay thật, điện thoại.
2026-12-08 10:09 · Claude → Người làm · [BÁO]: gắn icon app (mẫu 2D) vào Default Icon và Android Adaptive/Round/Legacy qua Editor; ảnh ở Assets/_Project/Art/AppIcon/. Đã kiểm: mỗi loại đủ 6/6 ô, Console sạch, diff ProjectSettings chỉ có phần icon. Chưa kiểm: build APK và xem trên điện thoại.
2026-12-08 11:35 · Claude → Người làm · [BÁO]: thêm cảnh báo sắp hết giờ (đồng hồ phồng, viền đỏ 10 s cuối, rung 3 s cuối) và rung khi xu về ô. Đã kiểm: EditMode 888 đạt, 1 bỏ qua; Play màn 9, chụp ảnh viền đỏ; Console sạch. Chưa kiểm: rung và nhịp phồng trên điện thoại.
2026-12-08 11:39 · Claude → Người làm · [BÁO]: xu về ô rung từng đồng và tiếng cao dần; 3 giây cuối tiếng đếm cao lên. Trang nghe thử chọn tiếng: Logs/sfx/nghe-thu.html (chờ người làm chọn, chưa đổi file tiếng nào). Đã kiểm: EditMode 888 đạt, 1 bỏ qua. Chưa kiểm: nghe và rung trên điện thoại.
2026-12-08 14:40 · Claude → Người làm · [BÁO]: bỏ nhánh thử 043 (đầu nhánh 9189bc72), chỉ lấy phần nhạc: nhạc menu, nhạc trong màn, nhanh dần 10 s cuối. Scene: Play.unity · GameRoot · MusicPlayer · menuTrack music_loop -> music_menu, gameTrack trống -> music_game. Đã kiểm: EditMode 889 đạt, 1 bỏ qua; Play menu -> màn 12 -> còn 9 s -> tạm dừng -> về menu, bài và tốc độ đúng, Console không lỗi. Chưa kiểm: nghe bằng tai, điện thoại.
