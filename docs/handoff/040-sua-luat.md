# 040 — Sửa nhỏ: chạm tự đi, xe dáng gốc, pháo hoa tuyết     Cỡ: M     Trạng thái: Đang làm
Đang cầm: Claude        AI tham gia: Claude, Antigravity (040-a)
Liên quan: 039, 036 (nhánh `040-sua-luat`, mở từ `038-chuyen-canh` vì phần tim chưa vào `main`)

## Chốt với người làm (03/12)
1. Chạm tự đi, bộ giải tự biết như dò kẹt, dễ hơn một chút cũng được; vuốt vẫn đúng hướng.
2. Xe về dáng gốc (hết bị kéo dài ~27%), **luật vẫn 2 ô**; khi đâm thì chồm tới chạm đầu thật rồi về giữa.
3. Pháo hoa: Antigravity vẽ, xem đoạn đóng băng của video "Twisted Rope"; chỉ chớp quanh đồng hồ (phiếu 040-a).

## Đã làm
- `TapAssist` (Game) + `GameConfig.tapAssist`; `GameBootstrap.ApplyFromInput` (chỉ lệnh chạm, không đổi lúc đang dạy). Test `TapAssist040Tests` (5 ca).
- Bộ giải chạy một mạch lúc chạm, giới hạn `searchMaxStates`; **chưa đo thời gian** trên 25 màn.
- `BoosterBeam` + `FeelConfig` nhóm 040: quả cầu, chớp, hạt bung; chưa gán ảnh nên game vẫn chạy tia cũ.

## Kiểm
- EditMode 801: 800 qua, 1 bỏ qua. Console không lỗi, không cảnh báo.
- Đo `TapAssist` trên 25 màn (dọc đường giải, mọi xe, hai nửa): 912 lần, 1 lần quá 16 ms (40 ms, `level_110` lúc đầu), đo trên PC. Chưa đo trên điện thoại.
- Play màn 9: chạm nửa "sai" của một xe thì xe đi hướng kia và ra cổng (gọi qua `InputController`, không phải ngón tay thật). Xu 820, tim 5 giữ nguyên.
- Pháo hoa: Antigravity chưa tạo được ảnh (503), game vẫn chạy tia cũ.

## Còn lại
Người làm chơi thử việc 1; gắn ảnh pháo hoa, chụp; dựng mẫu xe dáng gốc cho người làm xem.

## Trao đổi
