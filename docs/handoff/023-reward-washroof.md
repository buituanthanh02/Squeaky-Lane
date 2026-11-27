# 023 — Bảng nhận thưởng và ô rửa có mái     Cỡ: M     Trạng thái: Chờ review
Đang cầm: Người làm        AI tham gia: Claude, Codex
Liên quan: 014, 021-01. Phiếu con: 023-a (mái trạm rửa), 023-b (hình thưởng).

## Mục tiêu (nhìn từ người chơi)
Thắng màn là thấy mình **nhận được thưởng**, một nút để đi tiếp. Ô rửa là **nhà rửa xe mini**: xe chui vào bị che, bong bóng bay lên, chạy ra thì sạch.

## Phạm vi — Làm
Bảng Thắng kiểu nhận thưởng, số xu cộng dồn và ô xu ở main menu, xu bay; thay hình ô vòi xịt.
## Không làm
Shop hay chỗ tiêu xu; đổi luật Core; đổi dữ liệu màn.

## Tiêu chí xong · V2 + V3
EditMode xanh, Console sạch, ảnh Game view, người làm chơi thử một lượt thắng thật.

--- AI làm điền khi xong ---

## Đã làm
- `GameConfig.coinsPerWin` (mới, mặc định 20, scene chưa ghi đè); `ProgressStore.Coins/AddCoins` (khóa `squeaky-lane.coins`); `RewardView` mới; `NavigationView`, `GameBootstrap`, `ComboSummary.recordOnly`; `UiTheme` nhóm 023; `SoundCue.Coin` và `sfx_coin.wav`.
- Ô rửa: `WashRoof_0`, `MechanicCatalog` WashStation/0 trỏ sang prefab mới; `WashStationView`, `BoardView.UpdateWashRoofs`, `ActionAnimator`.
- Scene: menu `023 UI/Build Reward`, danh sách thay đổi ở `021-scene-changes.md`. Diff `Play.unity` còn kèm phần Unity tự ghi lại layout và material đồng hồ từ trước.

## Test và kết quả
Xem dòng [BÁO] cuối phiếu.

## Chưa kiểm
- **Chưa thắng thật trong Play** (tự giải màn để thắng sẽ ghi vào tiến trình thật của người làm, công cụ từ chối): ảnh bảng thưởng, ô xu và xu bay là gọi riêng phần hiển thị. Chuỗi thắng → bảng → Tiếp tục → main menu → xu bay mới được phủ bằng test từng phần.
- Máy Android thật, tiếng xu.

## Bạn cần hiểu
- Xu được cộng **lúc phát hiện thắng** (`GameBootstrap`), không phải lúc bấm Tiếp tục: thoát giữa chừng không mất thưởng. Chơi lại màn đã thắng vẫn được cộng; khi có chỗ tiêu xu thì cần quyết lại.
- Có **hai kiểu che**: mờ-theo-camera (vật cao che xe) và mái ô rửa (che xe đang chạy qua là chủ ý, chỉ mờ khi xe đứng lại dưới mái).
- Số trong tool Editor chỉ có tác dụng sau khi chạy lại menu.

--- Người review điền ---

## Trao đổi
2026-11-27 · Claude → người làm · [BÁO]: nhánh `023-reward-washroof`. Run All EditMode 611: 610 qua, 0 lỗi, 1 bỏ qua (bài đo thủ công). Còn: chơi thử một lượt thắng thật, máy Android.
2026-11-27 · Người làm → Claude · [BÁO]: thiếu ảnh đại diện và ô mạng ở menu; bảng thắng cần gọn lại, huy hiệu nhỏ cạnh combo, sao và combo nhỏ hơn.
2026-11-27 · Claude → người làm · [BÁO]: đã làm (phiếu 023-c; `ComboSummary` bản gọn khi `recordOnly`, số ở `UiTheme` nhóm 023; thẻ 780×950, sao chữ 50). Sửa kèm lỗi ô xu vẽ đè trang Cài đặt (thêm test thứ tự). Run All 613: 612 qua, 0 lỗi, 1 bỏ qua. Ảnh bảng thắng là gọi riêng phần hiển thị; ảnh menu là Play thật. Còn: chơi thử, máy Android.
2026-11-27 · Người làm → Claude · [BÁO]: Cài đặt ở menu thu nhỏ vì ít nút, không cần full màn.
2026-11-27 · Claude → người làm · [BÁO]: đã đổi thành hộp 780×640, đóng bằng X hoặc chạm ngoài (đã thử trong Play). Run All 614: 613 qua, 0 lỗi, 1 bỏ qua.
