# 038 — Chuyển cảnh và mở/đóng bảng cho mượt     Cỡ: M     Trạng thái: Chờ người làm chơi thử
Đang cầm: Người làm        AI tham gia: Claude
Liên quan: 030, 036

## Mục tiêu (nhìn từ người chơi)
Mọi lần mở, đóng, đổi bảng đều có chuyển động; thua và kẹt có nhịp báo trước khi bảng hiện.

## Tham khảo (xem hình, không nghe tiếng)
- Sand Blocks `tb8SRSzvm6I` (thắng, vào màn, bảng ở trang chủ): bảng mờ + phóng ~200 ms, đóng ~170 ms.
- Royal Match `5gMKLIA6esU` (thua): băng báo giữ ~0,5 s rồi mới có bảng; đóng bảng giữ lớp tối.

## Đã làm
- `UiMotion` (mới): mờ vào 0,18 s; đóng 0,16 s (thẻ co 0,88); đổi bảng giữ lớp tối; nút bật so le (thắng, thua, kẹt, mua, mở khóa); chặn chạm 0,25 s đầu và lúc đang đóng.
- Dùng cho: Tạm dừng, Thắng, Thua, Kẹt, Thất bại, Xác nhận, Mở khóa, Mua booster, bảng giới thiệu và lớp chọn xe của booster. Thẻ phóng từ 0,72 (cũ 0,85).
- Hết giờ: đồng hồ phồng, xe giật, camera rung, bong bóng "Hết giờ!", 0,45 s sau mới mở bảng. Hoàn tác khóa trong nhịp này.
- Kẹt xe: xe giật + rung; chờ 0,7 → 0,45 s.
- Màn tải mờ vào 0,15 s; bong bóng thông báo mờ vào.
- Số mới: `UiTheme` mục "038", `FeelConfig` (`timeUpLeadSeconds` .45, `timeUpClockPeak` 1.3, `loseCameraShake` .6, `loadingFadeInSeconds` .15). Không sửa scene/prefab.

## Đợt 2 (03/12)
- Chơi lại: bỏ chớp đen. Bảng đóng 0,16 s, xe cũ co 0,15 s, nạp bãi, xe mới nảy vào so le (~0,4 s). Không diễn lại băng độ khó. `TransitionSeconds` không còn được dùng.
- Vào màn: HUD trượt từ trên và dưới (0,26 s), xe nảy vào sau khi màn tải tan (`BoardMotion`, `HudSlide`).
- Bảng thắng: số xu đếm lên sau khi chồng xu bật ra. Thua, kẹt, mua, mở khóa: tiêu đề và ô hình so le. Nút xác nhận booster nảy vào.
- Số mới: `FeelConfig` boardOut/In/Spread; `UiTheme` hudSlideSeconds/Distance, rewardCountSeconds. Không sửa scene/prefab.
- Màn tải giữa các màn: giữ nguyên (người làm).
- Tham khảo thêm (chỉ xem hình): Bounce Blast `jThIxoig38g`, Loop Sort `Vm1RQhx0CqE`, Color Bus Trip `nrlrhx6Gjck`; không thấy cảnh thua → chơi lại.

## Chưa làm / chưa đổi
- Công tắc cài đặt (đã có mờ chuyển của Toggle) và dấu kỷ lục (đã có hoạt hình đóng dấu): giữ nguyên.
- Nút Dev "Hết giờ" bỏ qua nhịp báo trước (ép thẳng qua Navigator).

## Test và kết quả
- EditMode 789: 788 qua, 0 lỗi, 1 bỏ qua (bài đo thủ công). Console không lỗi biên dịch; 1 cảnh báo WebSocket của MCP.
- Play qua MCP: Tạm dừng mờ vào đều (~0,14 s theo log), đóng xong trả về alpha 0; hết giờ có nhịp báo rồi mở Thất bại, thẻ và nút về cỡ thật, tấm chặn tắt; đóng về trang chủ được.
- **Chưa xem hình** (ảnh chụp qua MCP chỉ được một góc). **Chưa thử**: kẹt xe, thắng, mua/mở khóa booster, trên điện thoại.

- Đợt 2: EditMode 789: 788 qua, 0 lỗi, 1 bỏ qua. Play đo theo giá trị: chơi lại từ Tạm dừng ~0,82 s, không có lớp đen; vào màn HUD trượt và xe nảy; số xu đếm 0→20; tiêu đề/ô hình về cỡ thật. **Chưa xem hình**, chưa thử trên điện thoại, chưa chơi lại từ bảng Thua/Kẹt thật.

- Đợt 3: biểu tượng, ổ khóa, dấu +, huy hiệu trên ô booster nảy khi đổi (`BoosterSlot` appearSeconds .22, appearFrom .4); ô booster đang chọn phình dần. EditMode 788/789, 1 bỏ qua. Play: chơi lại từ bảng Thất bại thật (hết giờ) ~0,9 s, đúng thứ tự. Chưa thử trong Play: các nảy của ô booster, bảng Kẹt.

## Bạn cần hiểu
- Chặn chạm bằng một Image trong suốt, không dùng `interactable = false`, để nút không nháy sang màu khóa.
- Ngoài Play thì `UiMotion.Set` bật tắt ngay, nên test EditMode không đổi.
- Dùng `unscaledDeltaTime` và chặn bước 1/30 s.

## Trao đổi
2026-12-03 10:05 · Claude → Người làm · [BÀN GIAO]: đã làm xong đợt đầu trên `038-chuyen-canh`; cần chơi thử thắng, thua hết giờ, kẹt, tạm dừng, mua booster.
2026-12-03 · Claude → Người làm · [BÁO]: xong đợt 2 trên `038-chuyen-canh`; cần chơi thử chơi lại, vào màn, bảng thắng.
