# 030-g — Nút màn biến sang nút mới (theo video mẫu 2)     Cỡ: M     Trạng thái: Chờ người làm chọn mẫu
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 030. Nhánh `029-boosters-levels`, chưa commit.

## Mục tiêu (người chơi)
Thắng xong về trang chủ, nút màn "biến hình" sang nút mới đẹp như video mẫu `2026-11-30 09-36-27.mkv`. Chỉ học chuyển động; hạt và mây sinh bằng code, không chép hình.

## Đo từ mẫu (giây tính từ lúc nút bắt đầu co)
| Mốc | Nút |
|---|---|
| 0–0,17 | co 0,935 |
| 0,17–0,32 | phồng 1,25, viền vàng sáng |
| 0,40–0,62 | thu dần về 1,0 |
| 0,62–0,67 | trắng hóa, mây trắng phủ; đổi nút dưới mây ở 0,675 |
| 0,74–1,03 | trắng tan khỏi mặt nút; mây vỡ thành hạt sao |
| đến khoảng 1,8 | hạt nở thành vòng bầu dục rồi tắt |
| 0,8–2,7 | xu trồi từ nút, tụ chùm, lần lượt bay lên ô xu |

## Mẫu (`Logs/030-nut/`, git bỏ qua)
`mau-nut.webm` (video mẫu · đang có · A · B; đoạn đầu Khó → Thường, đoạn sau Thường → Khó), `mau-nut-cham.webm` (chậm 4×), `mau-nut-nhip.jpg`, script `mau.py`. Nền và nút chụp từ Game view 1284×2778; ghép ngoài Unity.
- **A** mây trắng, hạt sao (sát mẫu).
- **B** cụm bọt xà phòng, tan thành bong bóng và sao.
- Khác mẫu ở cả A, B: quầng tối mềm sau nút (đường trong tranh nhạt, hạt trắng bị chìm); bỏ tia sáng đang có.

## Quyết định của người làm (30/11)
**Làm mẫu B**, gồm xu trồi từ nút. Tạo nhánh `030-feel-ui`, commit cả đợt 030 vào đó.

--- AI làm điền khi xong ---
## Đã làm (30/11)
- `PlayButtonPop` viết lại: nhịp lấy từ `FeelConfig.playPop` (`PlayPopFeel`), hình theo độ khó cũ và mới.
- `PlayBurstGraphic`: bọt quanh mép nút (thêm cung bọt ở huy hiệu màn Khó) và 120 sao, một lưới, một bảng hạt; rải một lần mỗi cú, không cấp phát mỗi khung.
- `RewardView.Fly` nhận thêm điểm xuất phát: xu trồi từ nút, tụ chùm, lật, bay cong lên ô xu. Không có nút đổi thì bay như cũ.
- `NavigationView` bỏ ba field cũ. `MenuMotionTools` thôi gắn hiệu ứng; `PlayPopTools` mới; `030 Apply All` gọi thêm nó.
- Hình: `tools/make-pop-art.py` (cần ảnh nút chụp ở `Logs/030-nut`).
- Scene: xem `021-scene-changes.md`, mục 030-g. Không đổi package, Project Settings, Core.
- Menu ghi lại `MechanicCatalog.tableDiameter` 2 → 1,9 (giá trị cũ còn trong bộ nhớ Editor, ngược ý người làm ở 030-e); Claude đã trả về 2 và nạp lại.

## Còn lại
Ba ảnh `menu_pop_flash_*`, `menu_pop_glow`, `menu_pop_rays` không còn được dùng (chưa xóa; xóa phải hỏi). Mắt xe nhìn xuống nút (video mẫu có) chưa làm. Cú biến hình chưa có tiếng riêng.

## Test và kết quả (30/11)
EditMode 796: 795 qua, 0 lỗi, 1 bỏ qua (thêm `PlayPop030Tests`, 5 bài; sửa `HomeArrival030Tests`). Play trong Editor, bộ nhớ tạm, 1284×2778, đi đường thật (tự giải màn 9 và 10, bấm Tiếp tục): ghi từng khung cả hai chiều Thường → Khó và Khó → Thường (`Logs/030-nut/trong-game.webm`, `game-a.jpg`, `game-b.jpg`; thời gian trong video bước 1/30 s bằng code). Một lượt chạy thời gian thật: kết thúc sạch, không còn lớp hiệu ứng, xu cộng đủ, Console 0 lỗi 0 cảnh báo. PlayerPrefs 83 khóa không đổi.
**Chưa kiểm:** điện thoại, fps (khoảng 200 miếng hạt trong một lưới, Canvas dựng lại mỗi khung trong khoảng 2 s), tỉ lệ màn khác, màn Siêu khó trong Play, người làm xem ở tốc độ thật.

--- Trao đổi ---
## Trao đổi
2026-11-30 15:20 · Claude → Người làm · [HỎI]: chọn A hay B; cho xu bay từ nút (kết thúc muộn hơn khoảng 0,8 s) không.
2026-11-30 15:25 · Người làm → Claude · [TRẢ LỜI]: làm mẫu B; tạo nhánh 030 và commit toàn bộ vào đó, không commit vào 029.
2026-11-30 15:40 · Claude → Người làm · [BÁO]: nhánh `030-feel-ui`: commit đợt 030 (`78b7bfe3`) rồi commit mẫu B; chờ người làm bấm Play xem.
