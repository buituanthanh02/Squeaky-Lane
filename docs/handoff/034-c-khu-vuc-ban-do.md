# 034-c — Bản đồ nhiều khu vực, xe có hoạt động (Antigravity)     Cỡ: M     Trạng thái: Đang làm
Đang cầm: Antigravity        AI tham gia: Claude, Antigravity (Gemini 4 Neon xhigh)
Liên quan: 034-b (hai tấm mẫu: người làm chê "xe chỉ nhìn nhau, không có hồn"). Nhánh `036-xe-dep`.

## Mục tiêu (nhìn từ người chơi)
Chọn màn là một chuyến đi qua **sáu khu vực khác nhau**, mỗi khu có **một công trình lớn nhớ được** và vài cảnh xe **đang làm việc gì đó** (lái xe, đua, rửa xe, ăn uống). Cuộn qua khu nào cũng thấy một câu chuyện nhỏ, không phải vài xe đứng cạnh nhau.

## Phân tích: vì sao bản mẫu 034-b "không có hồn" và các game saga làm gì
Game saga (Candy Crush, các game ghép ba…) giữ chân người cuộn bản đồ bằng:
1. **Chia khu (episode)**: mỗi khu một chủ đề màu sắc riêng, đổi rõ khi cuộn qua, đường nối khu bằng cổng, cầu hay dải sương.
2. **Một công trình "anh hùng" mỗi khu**, to và nhận ra ngay khi thu nhỏ (bánh kem khổng lồ, cúp trà… như ảnh tham khảo `ref-saga-phong-cach.png`); nó nằm sát đường, che hơi đè lên mép đường.
3. **Nhân vật đang làm việc**, tạo dáng nghiêng, mặt có cảm xúc rõ, kèm vệt chuyển động, hơi nước, bọt, vụn đồ ăn. Nhìn ra việc họ làm, không nhìn nhau hay nhìn khán giả.
4. **Nhiều lớp chiều sâu**: vật nhỏ đè lên đường, bóng đổ, tiền cảnh và hậu cảnh; màu bão hòa, bóng bẩy.
5. **Đường là sợi chỉ**: luôn rõ, rộng đều, mặt trống; mọi thứ khác bố trí quanh nó, dày ở khúc cua, thưa ở đoạn thẳng.
Bản 034-b chỉ có (1) và một phần (4). Thiếu (2), (3): hai xe đua đứng yên cạnh nhau, xe ngủ và xe câu cá không có phản ứng với cảnh.

## Cách làm
- **Dùng công cụ tạo ảnh tích hợp (subagent `image-generator`)**, không vẽ code. Không chạy được thì dừng và nói rõ.
- Mỗi khu tối đa **một lần vẽ lại**. Lưu lời nhắc từng khu vào `prompts-<tên-phiên>.txt` (tên do phiên giao).
- Tham chiếu cho công cụ ảnh: `Logs/034-agy/map-mau-1.png` và `map-mau-2.png` (chất vẽ, cùng họ xe, nét viền đất); `Logs/034-agy/ref-saga-phong-cach.png` (độ giàu, bóng bẩy, cỡ công trình; **không chép** nhân vật, vật thể, bố cục hay logo); `Assets/_Project/Art/UI/Menu030/menu_car.png` (xe hồng của dự án).
- Ba phiên chạy song song, mỗi phiên hai khu. **Không sửa phiếu này** (tránh ghi đè nhau); báo cáo nằm trong câu trả lời cuối.

## Đầu ra (chỉ trong `Logs/034-agy/`), tranh dọc 2:3, tên cố định
1. `khu-1-lang-rua-xe.png` — **Làng Rửa Xe** (màn 1–4, khu khởi đầu, cỏ xanh, ấm).
   Công trình lớn: cổng rửa xe khổng lồ hình vòm cầu vồng, bọt xà phòng tràn ra như thác.
   Cảnh: (a) một xe nhắm mắt cười sung sướng đang được bàn chải tròn khổng lồ cọ, bọt ngập mui; (b) xe nhỏ đuổi bắt bong bóng xà phòng, vòi phun tưới tạo cầu vồng, vệt bánh ướt dẫn ra đường.
2. `khu-2-pho-an-vat.png` — **Phố Ăn Vặt** (màn 5–9, nền kem hồng, ấm).
   Công trình lớn: quán bánh rán (donut) khổng lồ có kem ốc quế cao như tháp.
   Cảnh: (a) xe đứng ở cửa sổ drive-through, mặt thèm thuồng, mắt tròn long lanh, khay burger và nước ngọt đặt trên nắp capo; (b) trụ bơm xăng hình ly sinh tố có ống hút cắm vào nắp bình xăng, xe híp mắt hạnh phúc đang "uống", bụng hơi phồng; vài xe nhỏ xếp hàng chờ xe bán pizza.
3. `khu-3-duong-dua.png` — **Đường Đua Cầu Vồng** (màn 10–14, đá nâu cam và cỏ, nhiều cờ).
   Công trình lớn: cúp vàng khổng lồ dưới vòm cờ ca-rô.
   Cảnh: (a) xe drift vào khúc cua gắt, nghiêng người, khói lốp và tia lửa, mặt hào hứng; (b) xe bay lên khỏi dốc nhảy, bánh xoay, mặt hoảng vui; đội pit-stop: hai xe nhỏ thay bánh bằng cờ lê to, một xe phất cờ.
4. `khu-4-cong-vien.png` — **Công Viên Hồ** (màn 15–18, hoa anh đào, hồ xanh).
   Công trình lớn: vòng đu quay mà mỗi cabin là một chiếc xe nhỏ.
   Cảnh: (a) rạp phim ngoài trời: ba xe nhìn thẳng vào màn hình lớn (không nhìn nhau), xô bỏng ngô trên nóc, mắt phản chiếu ánh màn hình; (b) xe câu cá giật mạnh cần, cá to nhảy lên, xe giật mình mắt tròn xoe, nước bắn.
5. `khu-5-nui-tuyet.png` — **Núi Tuyết** (màn 19–22, trắng xanh, điểm nhấn lửa ấm).
   Công trình lớn: nhà nghỉ trên núi có cáp treo, mái phủ kem tuyết.
   Cảnh: (a) xe quàng khăn lao khỏi dốc trượt tuyết, đang bay giữa không trung, khăn tung bay, mặt phấn khích; (b) quán ca cao nóng: xe không có tay nên cốc ca cao đặt trên nóc, hơi nước bốc lên, xe run vì lạnh rồi cười ấm; có thêm một người tuyết hình xe nhỏ.
6. `khu-6-bien-may.png` — **Biển Mây** (màn 23–25, đích, hồng vàng ánh bình minh).
   Công trình lớn: cung điện rửa xe vàng lấp lánh trên mây, cầu vồng làm đường dốc lên.
   Cảnh: (a) xe lao xuống cầu trượt cầu vồng, mắt long lanh sao; (b) quầy kẹo bông gòn trên mây, xe nếm thử, râu đường dính nắp capo. Đỉnh ảnh tan vào mây trắng để nối "còn màn nữa".

## Quy tắc chung cho cả sáu tấm (đưa vào lời nhắc tiếng Anh cho công cụ ảnh)
- Giữ chất vẽ của hai tấm tham chiếu: hoạt hình tô tay, tô bóng mềm, khối đất có chiều sâu, ánh sáng một hướng, nhìn chéo từ trên. Giàu và bóng bẩy hơn một chút (như `ref-saga-phong-cach.png`).
- **Đường**: sáng màu, **rộng đều khoảng 22% bề ngang suốt từ đáy tới đỉnh (không thu hẹp về phía đỉnh)**, viền đá mảnh, uốn chữ S, tâm đi giữa 30% và 70%; **vào ở đáy và ra ở đỉnh đúng khoảng 48% bề ngang**. Mặt đường **trống hoàn toàn**. Khu lẻ (1, 3, 5) khúc đầu uốn sang **trái**, khu chẵn (2, 4, 6) khúc đầu uốn sang **phải**, để hai khu liền kề không lặp dáng.
- **Dải nối**: khoảng 8% trên cùng và 8% dưới cùng mỗi tấm để thoáng, ít chi tiết, màu dịu (sương, đồi thấp) để Claude hòa hai khu liền kề.
- **Hồn của nhân vật**: mọi xe đang **làm việc**, thân nghiêng hoặc co giãn, mặt (mắt vẽ trên kính chắn gió) thể hiện cảm xúc rõ (sung sướng, thèm, hào hứng, giật mình, run, buồn ngủ); **hướng nhìn vào việc đang làm**, không nhìn nhau hay nhìn khán giả; không quá một cặp xe đối mặt trong cả tấm. Có vệt chuyển động, hơi nước, bọt, vụn đồ ăn, tia sáng. Mỗi xe một màu một vẻ, cùng họ với `menu_car.png`.
- **Một công trình lớn** nhận ra được khi thu nhỏ, đặt sát đường ở khoảng trống ngoài khúc cua; **hai cảnh nhỏ**, mỗi cảnh một câu chuyện. Thêm ba đến năm chi tiết sống nhỏ (chim, bướm, bóng bay, dấu bánh xe dẫn từ đường tới cảnh).
- Cấm: chữ, số, biển có chữ, nút, khung giao diện, logo, chép nhân vật hay vật thể của game khác. Biển dùng hình tượng thay chữ.

## Vùng file và điều cấm
Chỉ ghi vào `Logs/034-agy/`. Không thêm gì vào `Assets/`, không sửa code, không `.meta`, không commit, không đụng file chưa theo dõi đang có (`CityMap.cs`, `finish_gate.png`, `tools/make-level-map-*.py`), không sửa phiếu này.

## Tiêu chí xong (V0, V3 khi người làm xem)
Sáu ảnh đúng tên, 2:3, không chữ; mỗi ảnh có công trình lớn và hai cảnh xe đang làm việc; đường rộng đều và trống, vào/ra khoảng 48%. Claude đo đường, xem hồn của cảnh, ghép thử cạnh nhau; người làm chọn khu nào giữ.

## Có thể cắt
Khu 5 và 6 (làm sau); cảnh (b) của mỗi khu.

--- Người review điền ---
## Verdict:

--- Trao đổi ---
## Trao đổi
2026-12-02 09:42 · Người làm → Claude · [HỎI]: (trong chat, kèm ảnh) phân tích cách các game làm saga map; muốn nhiều vùng, xe có hoạt động lái xe hoặc ăn uống, vẽ lại cho có hồn.
2026-12-02 09:42 · Claude → Antigravity · [BÀN GIAO]: vẽ sáu khu theo phiếu, ba phiên song song. Nhánh 036-xe-dep, có file chưa theo dõi của 034: đừng đụng.
