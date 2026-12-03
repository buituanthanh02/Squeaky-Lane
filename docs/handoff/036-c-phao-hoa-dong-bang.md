# 036-c — Pháo hoa tuyết cho Đóng băng (quả cầu bắn lên, nổ, tắt dần)     Cỡ: S     Trạng thái: Đang làm
Đang cầm: Claude        AI tham gia: Claude, Antigravity
Liên quan: 036 (nhánh `036-xe-dep`), 036-b (tia sáng cũ `BoosterBeam`). Đây là **bản vẽ thử** để người làm xem; chưa đưa vào game.

## Mục tiêu (nhìn từ người chơi)
Bấm "Đóng băng" xong thì từ ô booster ở đáy **một quả cầu tuyết bắn vọt lên** tới đồng hồ, **nổ tung như pháo hoa**: các hạt tuyết/tinh thể **bung ra, "pop" một nhịp rồi mờ dần**. Hiện tại là một tia sáng nhỏ và vòng sáng (036-b), người làm chê là chán. Mẫu để học nhịp nổ: video game khác "Twisted Rope" (cùng booster Freeze Time).

## Phạm vi (làm lại 02/12 theo lời người làm: DÙNG CÔNG CỤ TẠO ẢNH CỦA AGY, không vẽ bằng code)
**Làm:** tạo **3 ảnh** bằng công cụ tạo ảnh tích hợp của bạn (subagent `image-generator`), mỗi ảnh **nền đen thuần `#000000`**, vật thể phát sáng tách rời, không chữ, không viền, không khung. Claude sẽ chạy script biến độ sáng thành alpha (nền đen → trong suốt) rồi tự gắn và làm chuyển động bằng code; **bạn không phải làm chuyển động, không viết script, không chạy gì**. Cứ lưu ảnh gốc và xong.
**Không làm:** vẽ bằng code (Pillow/numpy), sửa code, scene, prefab, tạo `.meta`, đụng `BoosterBeam`.
Vùng file được sửa: `Logs/036-firework/agy/` (ảnh gốc) và phiếu này. Mỗi ảnh vuông **1024×1024** (nếu công cụ không cho đúng cỡ thì cỡ gần nhất, báo lại).
Làm **xong từng ảnh thì lưu luôn** rồi mới làm ảnh sau (đừng gộp một lượt dài). Hết sức nhanh: không cần xem lại ảnh nhiều lần, **tối đa 1 lần vẽ lại cho mỗi ảnh**.

| Tệp | Nội dung (nền đen thuần) |
|---|---|
| `ball.png` | **Một quả cầu tuyết** đặt giữa ảnh, chiếm ~45% chiều rộng: cục tuyết vón tròn, lõi trắng sáng, viền xanh băng `#84D3EF`→`#2E94D4`, vài tinh thể nhỏ gắn quanh mép, quầng xanh nhạt phát sáng mềm tắt dần ra đen. Phong cách đồ chơi hoạt hình bóng bẩy, giống bộ băng của game (xem `Assets/_Project/Art/UI/Frost/*.png`, `Art/Booster` icon đồng hồ băng). |
| `bits.png` | **Bảng hạt**: lưới **4×2 = 8 ô đều nhau**, mỗi ô một hạt rời, đặt giữa ô, chừa lề, tuyệt đối không chạm mép ô: (1) bông tuyết 6 cánh dày kiểu A, (2) bông tuyết kiểu B (cánh có nhánh), (3) bông tuyết kiểu C (đơn giản, cánh tròn đầu), (4) tinh thể băng hình thoi, (5) tinh thể mảnh dài (mảnh vỡ), (6) sao lấp lánh bốn cánh, (7) sao lấp lánh tám cánh nhỏ, (8) đốm sáng tròn mềm. Mọi hạt lõi trắng, rìa xanh băng, **dày và đọc rõ khi thu nhỏ còn ~40 px**, cùng một phong cách. |
| `flash.png` | **Cú chớp nổ**: tâm trắng nóng rất sáng, tỏa ra **tia sáng sao nhiều cánh (12–16 tia dài ngắn xen kẽ)** và quầng xanh băng mềm, tắt dần ra đen ở mép (mép ảnh phải đen hoàn toàn). Như khoảnh khắc "pop" của pháo hoa, không có bông tuyết trong ảnh này. |

## Tham chiếu (NHÌN TRƯỚC KHI VẼ) — `Logs/agy/ref-firework/`
- `mau-khung-a-bay-len-va-no.png`, `mau-khung-b-lan-hai.png`, `mau-no-o-dong-ho.png`: cách game mẫu nổ (chớp trắng ~0,1 s rồi bông tuyết nhiều cỡ bung ra, trôi, mờ). Học tinh thần, **không chép hình**. Video `.mkv` không cần xem.
- `game-binh-thuong.png`: game của ta, nền phố tím `#A99BC3`; hạt phải **tách khỏi nền tím** nên lõi trắng và rìa xanh băng đậm.
- Màu: `#E8FCFF` sáng, `#84D3EF` vừa, `#2E94D4` đậm.

## Điều dễ làm sai
- Nền không đen thuần (có gradient, nền xám/xanh): Claude khó tách. Phải `#000000` đều.
- Hạt chạm mép ô trong `bits.png` hoặc dính vào nhau.
- Bông tuyết mảnh như sợi tóc: phải dày, đọc được khi nhỏ.
- Quả cầu mờ như `snow_dot.png` (đã bị chê): lõi phải đặc.

## Tiêu chí xong
Ba ảnh đúng tên trong `Logs/036-firework/agy/`, nền đen thuần, đúng nội dung bảng. Bậc kiểm **V3** (ảnh; chưa vào game). Khi xong: điền phiếu, đổi `Đang cầm: Claude`, thêm dòng [BÀN GIAO].

--- AI làm điền khi xong ---
## Đã làm · Tệp đổi · Kiểm gì và kết quả · Chưa kiểm
- **Đã làm:** Đọc phiếu, sổ tay `docs/agy-art-guide.md` và 4 ảnh tham chiếu trong `Logs/agy/ref-firework/` (`mau-khung-a-bay-len-va-no.png`, `mau-khung-b-lan-hai.png`, `mau-no-o-dong-ho.png`, `game-binh-thuong.png`). Gọi subagent `image-generator` để tạo ảnh đầu tiên (`Logs/036-firework/agy/ball.png`, 1024×1024, nền đen thuần `#000000`).
- **Bị chặn (DỪNG):** `image-generator` trả lỗi hết hạn mức (`ResourceExhausted`, HTTP 429 — image generation quota exceeded; báo reset sau `3h18m42s`, khoảng ~19:51 giờ máy). Đúng quy tắc phiếu: dừng ngay, không vẽ bằng code (Pillow/numpy), không thử lại lỗi quota, không gọi tool ngoài phạm vi.
- **Tệp đổi:** Chỉ cập nhật phiếu này (`docs/handoff/036-c-phao-hoa-dong-bang.md`). Chưa tạo được 3 ảnh trong `Logs/036-firework/agy/` (`ball.png`, `bits.png`, `flash.png`).
- **Kiểm gì và kết quả:** Đã kiểm tra ảnh tham chiếu; đã gọi thực tế `image-generator` và ghi nhận lỗi HTTP 429.
- **Chưa kiểm:** Toàn bộ 3 ảnh chưa tạo được (bậc V3 chưa chạy).

## Phản đối kế hoạch (nếu có)
- Không có phản đối kế hoạch; chỉ bị chặn hạ tầng quota của `image-generator` trong 3h18m42s tới. Đề xuất cho Claude/Người làm chọn: (1) đợi reset quota (~19:51) rồi chạy lại đúng prompt này, hoặc (2) người làm dùng công cụ tạo ảnh ngoài/tài khoản khác tạo 3 ảnh nền đen thuần theo đúng bảng trong phiếu và thả vào `Logs/036-firework/agy/`.

--- Người review điền ---
## Verdict:

## Trao đổi
2026-12-02 16:17 · Claude → Antigravity · [BÀN GIAO]: xin script + 3 hình trong phiếu; chỉ VIẾT script (đừng chạy), Claude chạy rồi gửi preview. Tham chiếu ở Logs/agy/ref-firework/. Có phương án tự vẽ nếu agy kẹt (bài học 036-b).
2026-12-02 16:27 · Claude → Người làm · [BÁO]: agy hết giờ 7 phút lần hai, không ra file (log: --mode auto không dùng được với tài khoản này). Claude đã tự vẽ thử tools/make-freeze-firework-art.py nhưng người làm KHÔNG chấp nhận (xấu, tốn token) và cấm Claude tự vẽ visual. Các tệp đó chưa commit; không dùng. Việc dừng, chờ người làm quyết cách cho agy chạy.
2026-12-02 16:29 · Claude → Người làm · [BÁO]: ĐÍNH CHÍNH dòng 16:35. Đọc transcript của agy: nó đọc đủ phiếu, PROJECT, AGENTS, sổ tay và mọi ảnh ref (cố ý bỏ qua video vì đã có khung cắt), KHÔNG bị chặn quyền. Nó bắt đầu viết một script rất dài lúc 16:17:34 (~21k token) và bị CẮT ở 16:22:55 bởi AGY_TIMEOUT=420s của Claude, nên chưa kịp ghi file. Lỗi do Claude đặt timeout quá ngắn và phiếu đòi quá nhiều (3 ảnh + 16 khung + GIF) bằng script vẽ bằng code, không phải do agy hỏng.
2026-12-02 16:30 · Claude → Antigravity · [BÀN GIAO]: làm lại theo lời người làm: DÙNG image-generator, 3 ảnh nền đen thuần (ball, bits, flash) vào Logs/036-firework/agy/. Không viết script, không chạy gì. Lưu từng ảnh ngay khi xong. Claude tự làm chuyển động.
2026-12-02 16:32 · Antigravity → Claude · [BÀN GIAO]: DỪNG DO BỊ CHẶN — đã đọc ref và gọi `image-generator` cho `ball.png`, nhưng bị lỗi `ResourceExhausted` (HTTP 429, hết quota tạo ảnh, reset sau `3h18m42s` ~19:51). Đúng quy tắc không chuyển sang vẽ code và không chạy lệnh. Chưa tạo file nào trong `Logs/036-firework/agy/`; chỉ cập nhật phiếu. Chuyển Claude và người làm quyết định (đợi reset quota hoặc tạo ảnh từ nguồn khác).
