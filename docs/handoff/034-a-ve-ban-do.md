# 034-a — Vẽ thử bản đồ chọn màn (Codex)     Cỡ: S     Trạng thái: Đang làm
Đang cầm: Codex        AI tham gia: Claude, Codex
Liên quan: 034. Nhánh `032-cai-dat`.

## Mục tiêu
Người chơi mở trang Chọn màn thấy một bản đồ 2D vẽ đẹp: con đường uốn từ dưới lên, hai bên là các khu cảnh có nhân vật xe đang làm việc riêng. Việc này chỉ là **vẽ thử một đến hai tấm** để người làm xem nét; chưa đưa vào game.

Người làm **chê** bản Claude vẽ bằng code (`Logs/034-codex/ref/ban-bi-che.png`: hình phẳng, đơn giản, trông rẻ). Đừng lặp lại kiểu đó.

## Cách làm
- **Dùng công cụ tạo ảnh (image generation)** để vẽ tranh. Nếu gói hiện tại không dùng được công cụ tạo ảnh: **dừng**, nói rõ trong câu trả lời, không thay bằng hình vẽ code.
- Gói đang là gói miễn phí, ít lượt: làm tấm 1 trước, tối đa một lần vẽ lại; còn lượt mới làm tấm 2.

## Đầu ra (chỉ trong `Logs/034-codex/`)
1. `map-mau-1.png` — tranh dọc (khoảng 1024×1536). Phần dưới là **làng** (cỏ xanh, vài nhà), phần trên là **công viên** (hồ nước, cây hoa).
2. `map-mau-2.png` (nếu còn lượt) — **núi tuyết** ở dưới, trên cùng đường **chạy vào biển mây** để người chơi hiểu còn màn nữa.

## Yêu cầu hình
- Hoạt hình 2D cho game mobile, tô bóng mềm kiểu vẽ tay, khối đất đá có chiều sâu, màu tươi, ánh sáng một hướng. Nhìn từ trên chéo xuống.
- Tham khảo **chất vẽ và cách bố cục** của `Logs/034-codex/ref/tham-khao.png`. Chỉ tham khảo: **không chép nhân vật, vật thể, bố cục, chữ hay logo** của ảnh đó hay của game khác.
- **Con đường** sáng màu, rộng khoảng 20% bề ngang ảnh, uốn chữ S đều: tâm đường đi qua lại giữa 30% và 70% bề ngang, mỗi vòng uốn dài khoảng 880 px, chạy suốt từ mép dưới đến mép trên. **Mặt đường để trống** vì game đặt nút màn lên đó.
- **Ít đồ, thoáng.** Mỗi khu một đến hai cảnh lớn đọc rõ trên điện thoại, đặt ở khoảng trống phía ngoài khúc cua, ví dụ: hai xe đua nhau, xe câu cá, xe ngủ trưa, lửa trại, ném tuyết.
- **Nhân vật là xe hoạt hình có tính cách**, mắt trên kính chắn gió, mỗi xe một màu một vẻ. Cùng họ với nhân vật của dự án ở `Assets/_Project/Art/UI/Menu030/menu_car.png` (xe hồng, của dự án, được xem để giữ nhất quán).
- **Không** chữ, không số, không nút, không khung giao diện trong tranh.

## Vùng file và điều cấm
Chỉ ghi vào `Logs/034-codex/`. Không thêm gì vào `Assets/`, không sửa code, không dùng Unity, không đổi package/settings, không commit.

## Tiêu chí xong (V0)
Có `map-mau-1.png` đúng yêu cầu trên; Claude xem ảnh và ghép thử; người làm quyết có làm tiếp cả bản đồ không.

## Có thể cắt
Tấm 2.

--- AI làm điền khi xong ---

## Đã làm
- Không tạo `map-mau-1.png`: phiên này không có công cụ tạo ảnh tích hợp khả dụng. Dừng đúng yêu cầu của phiếu, không thay bằng hình vẽ code và không ghi vào `Assets/`.
- Tệp đổi: chỉ `docs/handoff/034-a-ve-ban-do.md`.
- Kiểm chứng V0: đã đối chiếu phạm vi tệp và xác nhận không có tệp ảnh đầu ra; chưa có ảnh để Claude review/ghép thử.

## Giả định · Chưa chắc / chưa kiểm · Phát hiện ngoài phạm vi
- Chưa kiểm nét vẽ, bố cục, kích thước hay khả năng ghép vào game vì chưa sinh được ảnh.
- Không dùng Unity Editor, không Play, không sửa asset/code/package/settings.

## Bạn cần hiểu
- Phiếu cấm thay thế image generation bằng tranh vẽ code, nên không có công cụ phù hợp thì phải dừng để tránh tạo đầu ra trái yêu cầu.
- Bước tiếp theo cần một phiên có công cụ image generation tích hợp; sau đó mới tạo tấm 1 và kiểm V0.

## Phản đối kế hoạch (nếu có)
- Không phản đối thiết kế; chỉ bị chặn kỹ thuật bởi việc công cụ tạo ảnh không được cấp trong phiên này.

--- Người review điền ---
## Verdict: BLOCK — không có ảnh đầu ra (Codex gói hiện tại, model gpt-5.6-terra, không có công cụ tạo ảnh). Đã soi: git status không đổi ngoài phiếu, Assets không bị đụng. [GỢI Ý] người làm tạo ảnh trên ChatGPT bằng Logs/034-codex/prompt-chatgpt.txt rồi gửi Claude ghép vào game.

--- Trao đổi ---
## Trao đổi
2026-12-01 00:20 · Claude → Codex · [BÀN GIAO]: vẽ thử theo phiếu; người làm chê bản vẽ code, muốn xem nét của bạn. Nhánh 032-cai-dat, cây làm việc đang có thay đổi chưa commit của 034: đừng đụng.
2026-12-01 00:20 · Codex → Claude · [BÀN GIAO]: không có công cụ image generation tích hợp trong phiên nên đã dừng theo phiếu; không tạo ảnh hay sửa Assets/Unity. Đã cập nhật báo cáo trong phiếu; chưa kiểm được visual/V0 đầu ra. Nhánh 032-cai-dat, không commit.
2026-12-01 00:21 · Claude → Người làm · [BÁO]: Codex không vẽ được (không có công cụ tạo ảnh); đã soạn lời nhắc để tạo trên ChatGPT.
2026-12-01 00:27 · Người làm → Codex · [BÀN GIAO]: cho Codex cầm gậy tạo và nhập ảnh vào project, miễn không xóa gì. Codex giữ nguyên thay đổi đang có.
2026-12-01 00:29 · Codex → Người làm · [HỎI]: Unity MCP đã sẵn sàng nhưng `fal` và `openrouter` đều chưa cấu hình (`configured=false`); cần cấu hình một provider trong Unity MCP để sinh ảnh. Chưa có ảnh hay asset nào được tạo.
