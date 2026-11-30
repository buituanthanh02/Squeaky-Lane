# 030-f — Mẫu cổng ra, mắt xe quay ngang, chuyển động xe     Cỡ: M     Trạng thái: Chờ người làm chơi thử
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 030. Nhánh `029-boosters-levels`, chưa commit.

## Quyết định của người làm (30/11)
- Từ bảng đề xuất làm đẹp: **bỏ** ý 1 (bãi có khối) và ý 4 (cảnh đầu màn); **làm tiếp** ý 2 (cổng ra), 3 (xe chạy sống hơn), 5 (mắt xe quay ngang).
- Codex hết lượt Plus nên **Claude vẽ**. Dựng mẫu trước để người làm phân tích, chưa đưa vào game.

## Mẫu (git bỏ qua, ở `Logs/030-mau/`)
Dựng trong preview scene của Unity bằng BoardView, camera và đèn của game; hình khối mới sinh bằng code tạm. Không sửa asset, scene, code game.

| Tệp | Nội dung |
|---|---|
| `mau-cong.jpg` | Màn 9: hiện tại · A vòm phao ngả ra ngoài · B hai chổi rửa · C mái hiên sọc |
| `mau-cong-dang-ra.jpg` | Xe đang chui qua cổng |
| `mau-mat.jpg` | Hiện tại · A bật mắt kính chắn gió khi xe nằm ngang · B đôi mắt nổi bên hông |
| `mau-chuyen-dong.mp4` | Trái: xe chạy trơn · phải: khói đuôi, nghiêng khi cua, vòng nổ ở cổng |

## Giới hạn của mẫu
- Video "chạy trơn" không vẽ vệt bánh, đèn, bọt, sao đang có trong game.
- Cổng mẫu nặng tam giác (chỉ để xem). Bản thật cần lưới gọn, đề xuất ≤ 800 tam giác mỗi cổng.
- Cổng A và C: khi xe chui qua, viền xe đè một vệt tối lên cổng. Bản thật cần cho cổng bật lên hoặc xẹp xuống lúc xe qua.
- Cổng nước giữ hình cũ.
- Chuyển động trong video là quỹ đạo dựng riêng, chưa theo nhịp của `ActionAnimator`.

## Nếu duyệt, đưa vào game
Cổng: menu Editor sinh lưới và prefab `ColorGate_0–5`, số ở `MechanicCatalog`. Mắt: `CarEyes` (phương án A) hoặc lưới mới trong `CarCatalog` (B). Chuyển động: số mới ở `FeelConfig`, hạt dùng pool, không tạo vật mỗi khung.

## Vòng 2: cổng gọn (30/11)
Người làm chê A/B/C **cồng kềnh, hai cổng liền nhau dễ đè nhau** → loại A/B/C. Khung cho mẫu mới: ngang ≤ 0,86 ô (hở ≥ 0,14 ô giữa hai cổng liền nhau), thò ra ngoài bãi ≤ 0,43 ô, cao ≤ 0,35 ô. Mẫu trên màn 125 (ba cổng liền nhau ở cạnh dưới):

| Mẫu | Hình |
|---|---|
| D | Thảm mũi tên phẳng |
| E | Hai cọc đèn nhỏ |
| F | Con lăn chổi mini nằm hai bên |
| G | Viền chữ U nằm phẳng |

Ảnh: `mau-cong-gon.jpg`, `mau-cong-gon-lien-nhau.jpg`, `mau-cong-gon-qua.jpg`. Vào game phải bỏ ô màu dưới đất đang có (`LaneGround.GatePads`, màu ở `LaneTheme.gatePads`), nếu không sẽ chồng hai lớp; mẫu D–G đã bỏ trên bản sao theme trong bộ nhớ.

## Vòng 3: cổng cọc, xe "đẹp keng" (30/11)
Người làm: D–G sạch quá; **vẫn thích cọc**, cổng là trạm cuối xe đi qua cho bóng đẹp. Mẫu mới giữ thảm mũi tên hẹp giữa hai cọc (cọc ở ±0,375 ô, cao khoảng 0,5 ô); xe qua thì cọc ngả ra rồi bật lại, ra khỏi cổng xe lóe viền và có sao.

| Mẫu | Cọc | Lúc xe qua |
|---|---|---|
| H | Chổi | Chổi quay, bọt |
| I | Đầu phun sọc | Nước phun vòng cung |
| J | Đèn tròn | Tia sáng |

Tệp: `mau-cong-coc.jpg`, `mau-cong-coc-lien-nhau.jpg`, `mau-cong-coc.webm`. Còn thấy: ở cổng cạnh bên, cọc gần che một phần mũi tên. Độ lóe viền chỉnh qua property block của `Toy Lit`, không cần shader mới.

## Đã đưa vào game (30/11)
Người làm: mắt kiểu **A**, cọc kiểu **H**, thêm một cú **ting** (ảnh vòng và sao) đánh dấu xe đã qua. Khói đuôi và nghiêng khi cua **chưa làm** (không nằm trong yêu cầu này). Nước phun kiểu I và lóe viền thân xe cũng chưa làm.

- Mắt: `CarEyes` đọc `FeelConfig.eyeFacing` (−0,55; −0,15) thay số cứng (0,6; 0,92).
- Cổng: `ToyMechanicsTools.ColorGate` dựng cổng cọc chổi (bỏ cần chắn, huy hiệu và che mờ); menu `030 Art/Build Brush Gates`; `GateView` mới; `BoardView` đặt cổng ở mép bãi, +Z ra ngoài; `ActionAnimator` kích cổng ở sự kiện Exit và bơm thời gian (tạm dừng thì đứng, Hoàn tác thì tắt); `FeelEffects` thêm bọt từ hai cọc.
- Config: `LaneTheme.gatePads` 6 màu → rỗng; `FeelConfig` thêm nhóm "030 — Cổng cọc chổi và cú ting" và `eyeFacing` (asset dùng giá trị mặc định trong code).
- Sửa kèm: `SaveMesh` nạp lại lưới sau `CopySerialized` (Editor vẽ lưới cũ, đã gặp ở bàn xoay và lần dựng cổng đầu).
- Không đổi scene, prefab ngoài sáu `ColorGate_0–5`, package, Project Settings, Core.

## Test và kết quả
EditMode 789: 788 qua, 0 lỗi, 1 bỏ qua (thêm `Gate030Tests`, 9 bài; `Eyes029Tests` đổi mong đợi cho xe nằm ngang). Console không lỗi. Play trong Editor, tiến trình bộ nhớ tạm, 1284×2778: màn 25 cổng đúng chỗ ở bốn cạnh; màn 1 chụp được lúc cọc ngả và lúc ting (`Logs/030-mau/play-cong-*.png`). PlayerPrefs 75 khóa không đổi.

**Chưa kiểm:** xem động ở tốc độ thật, bọt từ cọc (ảnh chụp ở tốc độ chậm không thấy hạt), điện thoại, fps. Cổng màu cạnh hầm nước bị hầm che một cọc (có từ trước với cổng cũ).

## Sửa sau khi người làm xem (30/11)
- **Bỏ cú ting** ("nhịp độ nhanh quá làm mất phần đấy"): xóa phần vòng và sao khỏi `GateView`, `FeelConfig`, `ToyMechanicsTools`, `Gate030Tests`. Cọc ngả, chổi quay, bọt giữ nguyên. Ba asset `ColorGate_Ting_Ring`, `ColorGate_Ting_Star`, `M_GateTing` không còn ai tham chiếu, **đã xóa** (30/11, người làm đồng ý); chạy lại EditMode 791: 790 qua, 1 bỏ qua.
- **Nút màn đổi số không xem được:** lỗi do cú phồng chạy lúc màn đang tải còn che (khoảng 0,7 s, đổi số ở 0,6 s) và `RefreshLevels` ghi số mới đè lên nút ngay sau đó. Sửa: `PlayButtonPop` chờ `Release` rồi giữ `leadSeconds` 0,7; `RewardView` xu chờ cùng; `NavigationView.RevealHome` do `GameBootstrap` gọi khi chuyển cảnh xong; đang diễn thì `RefreshLevels` không ghi đè số.
- Kiểm: EditMode 791: 790 qua, 0 lỗi, 1 bỏ qua (thêm `HomeArrival030Tests`). Play trong Editor, bộ nhớ tạm, đi đường thật (bấm nút màn 13, tự giải, bấm Tiếp tục): màn che tan thì nút còn MÀN 13, đổi sang MÀN 14 sau 1,31 s (`Logs/030-mau/nut-doi-so.jpg`). Chưa thử điện thoại.

--- Trao đổi ---
## Trao đổi
2026-11-30 · Claude → Người làm · [HỎI]: chọn kiểu cổng (A/B/C), kiểu mắt (A/B) và hiệu ứng chuyển động nào giữ.
