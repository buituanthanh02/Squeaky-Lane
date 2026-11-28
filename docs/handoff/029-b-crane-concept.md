# 029-b — Bản vẽ 2D xe cẩu: thiết kế và khung hoạt cảnh gắp xe     Cỡ: S     Trạng thái: Đang làm
Đang cầm: Codex        AI tham gia: Claude, Codex
Liên quan: 029. Nhánh `029-boosters-levels`.

## Mục tiêu (người chơi thấy gì)
Dùng booster "Xe cẩu": một cần cẩu đồ chơi thò vào bãi, gắp đúng chiếc xe đã chọn, nhấc lên và kéo ra ngoài. Bạn vẽ **khung 2D**, Claude dựng lại bằng 3D trong Unity.

## Tham chiếu
Ảnh đang chơi `Logs/028/27-zoom-man19.png`: camera trực giao nghiêng ~58° nhìn từ trên xuống, xe low-poly bóng đồ chơi viền sẫm, khu phố hoạt hình. Cấm mở `Art/UI/AssetCar`, không lấy hình game khác.

## Phạm vi — Làm (ImageGen có sẵn; Pillow chỉ ghép/đổi cỡ), đầu ra `Logs/029-art/crane/`
1. `crane_design.png` (khoảng 1536×1024): bản thiết kế cần cẩu **dựng được bằng khối đơn giản** (hộp, trụ, vòng xuyến): xe cẩu hoặc cần cẩu gắn mép trên bãi, cần vươn, ròng rọc, dây cáp, **đầu gắp** (càng 4 ngón bọc đệm cao su hoặc nam châm đĩa — chọn một, nói lý do đọc rõ trên điện thoại). Vẽ góc nhìn của game (~58° từ trên) và một góc nhìn ngang. Màu vàng cam công trường + kem + xanh ngọc của trạm rửa; ghi mã màu.
2. `crane_storyboard.png` (khoảng 1536×1536): 6 khung đúng góc nhìn game, trên bãi ô vuông có vài xe: (1) cần cẩu vào khung hình từ mép trên, (2) đầu gắp hạ xuống trên xe chọn, (3) càng khép lại, xe nhún, (4) nhấc lên, bóng dưới đất thu nhỏ, (5) xe đung đưa khi cần xoay ra ngoài bãi, (6) cẩu rút đi, ô trống lấp lánh. Mỗi khung đánh số 1–6, không chữ khác.
3. Trong phiếu ghi bảng: từng bộ phận (hình khối, tỉ lệ theo **ô bãi = 1 đơn vị**, màu hex) và nhịp thời gian đề xuất từng bước (tổng 1,6–2,2 giây).

## Không làm
Không lái Unity, không tạo/sửa file trong `Assets/`, không sửa code/tài liệu khác, không commit.

## Tiêu chí xong
Hai ảnh + bảng bộ phận và nhịp; đầu gắp và chiếc xe được chọn đọc rõ khi ảnh thu về ngang 360 px.

--- AI làm điền khi xong ---

--- Người review điền ---
## Verdict

--- Trao đổi ---
## Trao đổi
2026-11-28 18:10 · Claude → Codex · [BÀN GIAO]: chỉ vẽ bản nháp vào `Logs/029-art/crane/`. Claude đang sửa code và cầm Editor.
