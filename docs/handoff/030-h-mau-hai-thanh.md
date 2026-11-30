# 030-h — Thanh trên và thanh tab của trang chủ     Cỡ: M     Trạng thái: Chờ người làm xem
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 030. Nhánh `030-feel-ui`.

## Yêu cầu (30/11)
Người làm: phần ảnh đại diện và hai ô trên cùng muốn đẹp, hợp theme; thanh tab xấu (màu, chọn không thấy nhô, không viền). Phân tích xong, người làm bảo dựng mẫu cả hai.

## Mẫu (`Logs/030-thanh/mau/`, git bỏ qua; script `ve.py`, hình tự vẽ bằng code)
| Tệp | Nội dung |
|---|---|
| `mau-tren.jpg` | Hiện tại · A trạm rửa · B bong bóng · C biển số · A với ô tổng sao thay ô tim |
| `mau-duoi-1.jpg`, `-gan.jpg` | 1 xanh biển: ba trang |
| `mau-duoi-2.jpg`, `-gan.jpg` | 2 mái trạm rửa: ba trang |
| `mau-chuyen-tab.webm` | Hiện tại · 1 · 2 khi đổi tab |
| `icon.jpg` | Ba icon mới: bản đồ, trạm rửa, bánh răng |

## Quyết định của người làm (30/11)
Chọn "A và 2", sau đó đổi: **thanh tab mẫu 1**, cất mẫu 2. Ô tim "Vô hạn" giữ nguyên (không duyệt đổi sang tổng sao). Mẫu 2 cất ở `Logs/030-thanh/cat-mau-2/` (script vẽ và sprite; git bỏ qua).

--- AI làm điền khi xong ---
## Đã làm
- `tools/make-menu-bars-art.py` vẽ ảnh đại diện, ô, thanh, hộp chọn ở 7 mức nhô, vạch ngăn, ba icon → `Art/UI/MenuBars030`.
- `TabBarView` (hộp theo vị trí trang, lún giữa đường, nảy khi tới, icon phóng to, chữ chỉ ở tab chọn), `TabPress` (giữ thì lún); `MenuPager` gọi `Show` mỗi lần vị trí đổi, có `TabBarView` thì thôi cách đổi dáng cũ.
- Menu `030 UI/Apply Menu Bars` (`MenuBarsTools`), thêm vào `030 Apply All`; material chữ `Art/UI/Fonts/TabCaption.mat` (màu viền phải đổi sang linear).
- Thay đổi scene: `021-scene-changes.md`, mục 030-h. Không đổi package, Project Settings, Core.

## Test và kết quả
EditMode 801: 800 qua, 0 lỗi, 1 bỏ qua (thêm `Tabs030Tests`, 5 bài; `Leave028Tests` đổi sang kiểm hộp chọn trượt tới tab). Play trong Editor, bộ nhớ tạm, 1284×2778: ba trang, ghi từng khung lúc bấm tab, giữ tab và vuốt (`Logs/030-thanh/trong-game-tab.webm`, `game-tab-nhip.jpg`; bước 1/30 s bằng code); một lượt đổi tab thời gian thật dừng đúng chỗ; xu bay vào ô xu mới (`game-xu.jpg`); Console 0 lỗi 0 cảnh báo; PlayerPrefs 83 khóa không đổi.

## Chưa kiểm · Còn lại
Điện thoại, tỉ lệ màn khác (màn không có vùng an toàn đáy), chạm và vuốt bằng tay thật. Danh sách màn không nới xuống. Scene không còn trỏ năm ảnh thanh tab của Sand Puzzle Clone, nhưng `bg_main_nav`, `bg_main_nav_bg`, `ic_main_home` trong `Sprites/Pack` vẫn bị atlas `UiSprites` đóng vào build; muốn bỏ phải xóa file (hỏi trước). `Art/UI/Profile/avatar_duck`, `avatar_frame` không còn hiện.

--- Trao đổi ---
## Trao đổi
2026-11-30 16:20 · Claude → Người làm · [HỎI]: chọn thanh trên (A/B/C, giữ tim hay tổng sao) và thanh tab (1/2).
2026-11-30 16:35 · Người làm → Claude · [TRẢ LỜI]: (trong chat) A và 2; rồi đổi sang 1, cất 2.
2026-11-30 16:35 · Claude → Người làm · [BÁO]: A và 1 đã vào game, chờ xem; chưa commit.
2026-11-30 16:40 · Người làm → Claude · [TRẢ LỜI]: (trong chat) commit các thay đổi; đã commit trên `030-feel-ui`, chưa push.
