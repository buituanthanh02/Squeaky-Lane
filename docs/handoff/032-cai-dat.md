# 032 — Trang Cài đặt mới và nhạc nền     Cỡ: M     Trạng thái: Chờ người làm xem
Đang cầm: Claude        AI tham gia: Claude
Liên quan: 029 (trang Cài đặt cũ). Nhánh `032-cai-dat` (mở 30/11 từ `031-don-code`).

## Mục tiêu
Trang Cài đặt giống bố cục ảnh người làm gửi: có nút đóng X, một ô ba công tắc Âm thanh, Nhạc, Rung. Game có nhạc nền tắt mở được.

## Phạm vi (người làm chọn mẫu B, `Logs/032-mau/so-sanh.png`)
- Làm: X đóng trang (về trang chủ); công tắc Nhạc; một đoạn nhạc nền lặp tự tổng hợp bằng script; bỏ nút "Xem lại hướng dẫn" khỏi Cài đặt (bảng DEV đã có "Hiện lại mọi bài hướng dẫn").
- Không làm: thông báo, đăng nhập, hỗ trợ, điều khoản, riêng tư; không đổi package, Project Settings; không xóa asset (`ic_guide.png` giữ lại, không còn ai dùng).

## Tiêu chí xong (V2, V3 chờ người làm)
Biên dịch sạch, Console không lỗi/cảnh báo mới, EditMode qua; Play: ba công tắc đổi đúng, X về trang chủ, nhạc phát và tắt được, mở lại game vẫn nhớ; PlayerPrefs thật không đổi.

## Điều dễ làm sai
- "Âm thanh" chỉ tắt tiếng hiệu ứng; "Nhạc" chỉ tắt nhạc.
- Nhạc lặp phải liền, không bụp ở chỗ nối.
- Nếu tắt DEV trước khi nộp thì người chơi không còn cách xem lại hướng dẫn.

## Có thể cắt nếu trễ
Nhạc nền (ẩn công tắc Nhạc).

--- AI làm điền khi xong ---
## Đã làm
- Cài đặt theo mẫu B: X về trang chủ, ba công tắc Âm thanh, Nhạc, Rung; bỏ khung Hướng dẫn. Chi tiết scene ở `021-scene-changes.md` mục 032.
- Đợt 2 (người làm duyệt thêm): bảng Tạm dừng cũng có công tắc Nhạc, ba ô thu còn 170 cho vừa khung; hai công tắc Nhạc đồng bộ nhau.
- Code: `MusicPlayer` (mới), `ProgressStore.MusicEnabled`, `FeelConfig.musicVolume`, nối trong `FeedbackRouter`, `NavigationView`, `GameBootstrap`; bỏ sự kiện xem lại hướng dẫn của `NavigationView`.
- Asset mới: `Audio/Music/music_loop.wav` (Vorbis 0,6, `tools/make-music.py`), `Art/UI/Buttons/toggle_music_on.png`, `ic_music_off.png` (`tools/make-button-art.py --game`).
- Test: sửa `Reward023Tests`, `Buttons027Tests`, `NavigationTests`.
- Lệch mẫu và đã sửa: ba công tắc cũ đang phóng 1,2 lần nên ô tràn khung; đưa về 1, thêm kiểm vào test.

## Test và kết quả
EditMode 793: 792 qua, 0 lỗi, 1 bỏ qua; Console sau biên dịch và sau Play: 0 lỗi 0 cảnh báo (sau khi chạy test còn cảnh báo khối dự phòng do chính các test đó sinh). Play trong Editor (bộ nhớ tạm, `Logs/032/`): chạm thật (raycast) trúng X và ba công tắc; tắt Nhạc thì nhạc dừng, Âm thanh và Rung không đổi; bật lại hát tiếp; X trượt về trang chủ; nhạc chạy tiếp khi vào màn 1. PlayerPrefs 85 khóa, 0 khác.
Đợt 2: EditMode 793: 792 qua, 0 lỗi, 1 bỏ qua. Play màn 1, mở Tạm dừng, chạm thật vào Nhạc: tắt thì nhạc dừng và công tắc ở Cài đặt tắt theo, bật lại hát tiếp (`Logs/032/5-tam-dung.png`); Console chỉ có một cảnh báo kết nối của package MCP; PlayerPrefs 85 khóa, 0 khác.

## Chưa kiểm · Còn lại
- **Chưa nghe nhạc** (AI không nghe được): giai điệu, âm lượng so với tiếng hiệu ứng, chỗ nối vòng.
- Chưa thử điện thoại, chưa build; chưa thử nhạc khi chuyển ứng dụng.
- `Art/UI/Buttons/ic_guide.png` không còn ai dùng (chưa xóa).

## Bạn cần hiểu
- Công tắc là `Toggle`; `NavigationView` chỉ phát sự kiện `MusicChanged`, `FeedbackRouter` ghi vào `ProgressStore` rồi bảo `MusicPlayer` bật/tắt.
- Nhạc dùng `AudioSource` riêng, `loop = true`; tắt là `Pause()` nên bật lại hát tiếp từ chỗ cũ.

--- Trao đổi ---
## Trao đổi
2026-11-30 · Người làm → Claude · [TRẢ LỜI]: (trong chat) chọn mẫu B; nút hướng dẫn: DEV đã có thì bỏ.
2026-11-30 17:56 · Claude → Người làm · [BÁO]: xong trong Editor, chờ nghe nhạc và chơi thử; chưa commit.
2026-11-30 18:38 · Người làm → Claude · [TRẢ LỜI]: (trong chat) thêm công tắc Nhạc vào Tạm dừng.
2026-11-30 18:38 · Claude → Người làm · [BÁO]: đã thêm và kiểm trong Editor; chưa commit.
2026-11-30 23:24 · Người làm → Claude · [TRẢ LỜI]: (trong chat) commit lên nhánh 032 (gồm cả phiếu 033).
