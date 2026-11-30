# 033 — Tiếng ra cổng leo thang tới xe cuối     Cỡ: M     Trạng thái: Chờ người làm nghe
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 032 (nhạc nền). Làm **chung nhánh `032-cai-dat`**, không tách nhánh `[CHỐT 30/11, người làm yêu cầu]`.

## Mục tiêu
Mỗi xe ra cổng nghe như một phần thưởng, càng nhiều xe càng sướng, xe cuối của màn bung hết.

## Phạm vi (người làm chọn mẫu E "bong bóng", `Logs/033-tieng/bac-thang/E-bong-bong.wav`)
- Làm: bốn bậc theo số xe đã ra trong màn và một tiếng riêng cho xe cuối; lớp bong bóng khi ra dồn dập; nhạc nền hạ nhỏ lúc xe cuối.
- Không làm: đổi tiếng khác; dãy giọt nước trên màn hình; xóa asset (`sfx_exit.wav` cũ giữ lại, không còn ai dùng).

## Tiêu chí xong (V2; V3 người làm nghe)
Biên dịch sạch, EditMode qua; Play: thứ tự clip đúng số xe, xe cuối đúng clip, không đè tiếng thắng; PlayerPrefs không đổi.

## Điều dễ làm sai
- Đếm theo trạng thái bãi (Hoàn tác, cẩu xe phải đúng), không theo đồng hồ.
- Nhiều xe chạy song song: đếm lúc hình ra cổng, không phải lúc ra lệnh.
- Cooldown của tiếng cũ không được nuốt bậc kế.

--- AI làm điền khi xong ---
## Đã làm
- `tools/make-sfx.py`: thêm `exit_step`, `exit_last` (ra năm file `sfx_exit_1..4`, `sfx_exit_last`, giống từng mẫu của file người làm đã nghe); lớp combo đổi thành chùm bong bóng nhỏ; bỏ tiếng còi ra cổng cũ.
- `ActionAnimator.ExitNumber` / `ExitWasLast`; `SfxPlayer.PlayExit(số xe, xe cuối, combo)`; `MusicPlayer.Duck`; `FeedbackRouter` nối ba phần.
- Config: `SfxCatalog` dòng Exit 1 → 5 clip, âm lượng 0,6 → 0,8, cao độ 0,95–1,05 → 1. `FeelConfig`: thêm `musicDuckLevel` 0,3, `musicDuckSeconds` 1,4, `musicDuckRelease` 0,5; bỏ `comboSemitones`, `comboMaxSteps`, `comboVolumeStep` (không còn nâng cao độ và âm lượng theo chuỗi).
- **Đổi luật kiểm cũ:** `Audio016Tests` bắt tiếng ra cổng ngắn hơn 0,45 s; tiếng đã chọn dài 0,72–0,76 s (xe cuối 1,47 s) nên giới hạn riêng của Exit đổi thành bậc < 0,8 s, xe cuối ≤ 1,6 s. Lý do luật cũ (tiếng chồng thành rè) vẫn được giữ vì mỗi lúc chỉ một bản kêu.

## Test và kết quả
EditMode 794: 793 qua, 0 lỗi, 1 bỏ qua. Play màn 7 (6 xe, tự giải, bộ nhớ tạm, `Logs/033/thoi-diem.txt`): `exit_1 → 2 → 3 → 4 → 4 → last`; lớp bong bóng chỉ khi ra cách nhau ≤ 3 s; nhạc hạ còn 0,105 (0,35 × 0,3); tiếng thắng phát sau tiếng xe cuối 1,89 s nên không đè. PlayerPrefs không đổi.

## Chưa kiểm · Còn lại
- **Chưa nghe trong game** (AI không nghe được); chưa thử điện thoại, chưa build.
- Hoàn tác và cẩu xe: bậc tiếng kiểm bằng test trạng thái, chưa bấm tay trong Play.

## Bạn cần hiểu
- Bậc tiếng suy ra từ số xe không còn trên bãi, nên Hoàn tác tự tụt bậc mà không cần nhớ riêng.
- `SfxPlayer` chọn clip theo vị trí trong danh sách của catalog: đổi tiếng chỉ cần thay clip trong `SfxCatalog`.

--- Trao đổi ---
## Trao đổi
2026-11-30 · Người làm → Claude · [TRẢ LỜI]: (trong chat) chọn mẫu E bong bóng.
2026-11-30 · Claude → Người làm · [BÁO]: đã đưa vào game, chờ nghe; chưa commit.
2026-11-30 · Người làm → Claude · [TRẢ LỜI]: (trong chat) để chung trên 032, không tách nhánh.
