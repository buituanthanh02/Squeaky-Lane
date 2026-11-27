# 024 — Hộp Kẹt xe, hộp Thất bại, khung hộp thoại có bóng     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Người làm        AI tham gia: Claude, Codex
Liên quan: 016 (viền đỏ), 019 (bãi tập), 023. Phiếu con: 024-a (hình). Nhánh `024-stuck-popup`.

## Mục tiêu (nhìn từ người chơi)
Hết đường thắng thì **không bỏ qua được**: một chiếc xe khóc hỏi muốn Hoàn tác hay Chơi lại, và cho biết cái giá.

## Phạm vi — Làm
Hộp Kẹt xe, hộp Thất bại, luật Hoàn tác trong hộp (−50% giờ đang còn), khung hộp thoại mới có bóng.
## Không làm
Luật mạng/tim thật; đổi Core, dữ liệu màn; đổi hộp Hết giờ (vẫn như cũ).

## Tiêu chí xong · V2 + V3
EditMode xanh, Console sạch, thử trong Play cả hai nhánh, ảnh Game view, người làm chơi thử.

--- AI làm điền khi xong ---

## Đã làm
- `Navigator`: màn `Stuck`, `Failed`; lệnh `Stuck`, `Rescue`, `GiveUp`; nút Back không đóng hộp Kẹt xe.
- `StuckDetector.RescueDepth`, `GameSession.RewindTo`, `LevelTimer.ChargeFraction`.
- Config mới: `GameConfig.stuckUndoTimeFraction` = 0,5; `FeelConfig.stuckDialogDelaySeconds` = 0,7.
- `GameBootstrap`: kẹt thì khóa bãi, dừng giờ, khóa Hoàn tác/Gợi ý ở HUD, đợi xe dừng rồi mở hộp; Chơi lại từ hộp kẹt chốt kỷ lục combo và phát tiếng thua.
- `NavigationView`: hai hộp, bốn nút; X ở hộp Thất bại về main menu.
- Menu `024 UI/Build Stuck Dialogs` (thay đổi scene ghi ở `021-scene-changes.md`).
- Bài tập bùn lây: câu "Viền đỏ: …" đổi thành "Kẹt xe: hết đường thắng. Hoàn tác!".

## Test và kết quả
EditMode 619: 618 qua, 0 lỗi, 1 bỏ qua (bài đo thủ công); thêm `Stuck024Tests` (5 bài). Play qua MCP, màn 5: kẹt sau 1 nước → hộp mở, đồng hồ dừng; Hoàn tác 34,5 → 17,3 s, về 0 nước; Chơi lại → Thất bại → Chơi lại nạp lại màn; X → main menu. Xu giữ 60, màn 5 không bị ghi sao hay combo.

## Giả định (người làm đổi được)
- Tim −1 chỉ để hiển thị.
- Hoàn tác trong hộp lùi tới chỗ còn giải được, không chắc đúng một nước: đi nhanh hơn bộ dò thì có thể lùi nhiều nước.
- Mặt xe ở đèn pha và lưới tản nhiệt.

## Chưa kiểm
Máy Android; màn lớn mà bộ dò chạm trần trạng thái (khi đó không báo kẹt, như trước); bảng Hết giờ sau khi đổi khung chưa chụp.

## Bạn cần hiểu
- Mọi trạng thái đứng trước một trạng thái còn giải được cũng còn giải được, nên chỉ cần nhớ **một con số** (độ sâu an toàn) là biết lùi tới đâu.
- Đồng hồ dừng ngay khi biết kẹt (không đợi hộp mở), nếu không người chơi bị trừ giờ trong lúc không thao tác được.

--- Người review điền ---

## Trao đổi
2026-11-27 · Người làm → Claude · [BÁO]: viền đỏ dễ bị bỏ qua; đổi thành màn hình xe khóc, mất tim, Hoàn tác (-50% giờ) hoặc Chơi lại; khung cần có bóng.
2026-11-27 · Claude → người làm · [BÁO]: đã làm, chờ chơi thử.
