# 029-g — Vật trang trí cho phố một lối ra     Cỡ: M     Trạng thái: Xong
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 029-f (bố cục và theme đã được người làm duyệt 29/11). Nhánh `029-boosters-levels`.

## Phản hồi của người làm (29/11)
Duyệt bố cục "một đường ra" (đường đi lên), vùng chơi to; "khi đã dựng thì dựng **nhiều vật thể** vào".

## Mục tiêu (người chơi)
Phố quanh bãi đông vui, nhiều nhà, cây và đồ nhỏ, cùng chất sơn bóng tươi như nhà trong `Logs/029-07-theme/B/mock.png` và `A/mock.png` (vòng 2); sân nền vẫn phẳng, dịu.

## Phạm vi — Làm
Vẽ bằng ImageGen tích hợp **mỗi vật một PNG nền trong suốt**, cắt sát, vào `Logs/029-08-town/props/`. Cùng góc nhìn **trực giao từ trên, nghiêng 58°** (thấy mái nhiều, mặt trước ít, không điểm tụ), cùng hướng sáng (trên, hơi lệch trái), nhựa sơn bóng, viền kem bo tròn, **không viền đen**, **không bóng đổ vẽ sẵn dưới chân** (game tự thêm), mép sạch không còn màu khóa nền.
Được tách lại các hình đã có trong `Logs/029-07-theme/tools/sources/{A,B,C}.png` (nhà, đài phun, bể vịt, hồ, cây, chậu) thành tệp riêng.

Danh sách (tên tệp = tên vật; số trong ngoặc là bề ngang trong game, 1 ô = một ô đỗ xe, để bạn giữ tỉ lệ chi tiết):

| Nhóm | Tệp |
|---|---|
| Nhà (2,0–2,4) | `house_wash` (trạm rửa vòm sọc), `house_yellow` (tiệm mái hiên), `house_blue` (nhà cam mái lam), `house_pink`, `house_bakery` (tiệm bánh, mái nâu mật), `house_flower` (tiệm hoa, mái lá), `house_icecream` (quầy kem mái tròn), `house_tower` (nhà hai tầng hẹp, mái tím) |
| Điểm nhấn (1,8–2,6) | `fountain`, `duck_pool`, `pond`, `gas_station` (cây xăng đồ chơi có mái, không chữ), `playground` (cầu trượt nhỏ) |
| Cây (0,6–1,0) | `tree_round`, `tree_pine`, `tree_blossom` (hoa hồng), `shrub_pot`, `flowerbed`, `hedge` (hàng rào cây ngang, 1,6) |
| Đồ nhỏ (0,35–0,9) | `lamp`, `bench`, `umbrella_table`, `balloons`, `bubble_machine`, `mailbox`, `hydrant`, `cone_cart` (xe đẩy kem), `rubber_duck`, `signpost` (cột chỉ mũi tên, không chữ) |

Mỗi PNG: nhà và điểm nhấn rộng khoảng 640–768 px; cây 256–384 px; đồ nhỏ 192–320 px. Ghi `Logs/029-08-town/props.json`: mảng `{ "name", "file", "group": "house|feature|tree|small", "width_cells" }`. Làm thêm `Logs/029-08-town/sheet.png` xếp mọi vật trên nền `#AA9DC2` có nhãn tên để duyệt.

## Không làm
Không lái Unity, không tạo/sửa file trong `Assets/`, không sửa code hay tài liệu khác ngoài phiếu này, không commit. Không chữ, logo, người, xe hơi.

## Tiêu chí xong
Đủ 29 tệp (thiếu thì ghi rõ), nền trong suốt thật, nhìn trên `sheet.png` cùng một bộ; tỉ lệ cửa/cửa sổ giữa các nhà tương xứng.

## Thứ có thể cắt (trước → sau)
Nhóm đồ nhỏ cuối danh sách; `playground`; `gas_station`.

--- AI làm điền khi xong ---
## Đã làm · Tệp đổi · Kiểm chứng

- Bàn giao đủ 29/29 vật: 8 nhà, 5 điểm nhấn, 6 cây/bồn và 10 đồ nhỏ. Tệp giao gồm `Logs/029-08-town/props/*.png` (6.99 MB), `Logs/029-08-town/props.json`, `Logs/029-08-town/sheet.png` và phiếu này.
- Tách 8 vật từ bộ Vòng 2: A cho `house_yellow`, `house_blue`, `fountain`, `shrub_pot`; B cho `house_wash`, `house_pink`, `duck_pool`, `tree_round`. Vẽ 21 vật còn lại bằng ImageGen tích hợp. Prompt chung yêu cầu một vật trên alpha thật, chính diện trực giao nhìn xuống 58°, nhựa sơn bóng, viền kem bo tròn, sáng trên trái, bỏ nền, chữ và bóng chân. Hai lượt chỉnh riêng của nhà bánh/hoa lấy nhóm nhà mẫu làm tham chiếu để cửa và cửa sổ cao hơn. Hồ riêng dùng lá súng để dễ đọc bên cạnh bể vịt.
- Đã kiểm tệp: 29 PNG RGBA có alpha 0–255, hàng/cột ngoài trong suốt, có điểm bán trong suốt cho khử răng cưa và mép cắt sát 1–5 px. Bề ngang theo nhóm là 704/704/320/256 px. Tên tệp, nhóm và đường dẫn tương đối đã khớp JSON.
- Đã xem `sheet.png` nền `#AA9DC2` và ảnh đối chiếu nền kem/tím đậm. Màu khóa nền quanh mép đã được làm sạch. Đã soát cửa/cửa sổ 8 nhà bằng mắt. Đã thử riêng bước đọc/đóng gói của script atlas của Claude trong bộ nhớ: 29 vật + bóng vừa 2048 × 2048 ở hệ số 1,00.
- Phần 2D sẵn sàng để review, tự tin khoảng 90%. Tài liệu `PROJECT.md` vẫn đúng với hiện trạng tích hợp. Phần việc này nằm trong `Logs/` và phiếu bàn giao.

## Giả định · Chưa kiểm

- `width_cells` là cỡ khởi điểm trong dải của phiếu. Góc 58° là hướng vẽ tham chiếu và được so bằng mắt trên ảnh 2D. Ảnh trích từ atlas cũ được nội suy lên cỡ xuất yêu cầu.
- Chưa kiểm nhập Unity, Game view, Play và thiết bị theo phạm vi chỉ vẽ 2D. Claude xem vị trí `house_tower` trong bố cục vì nhà cao có thể lấn lối ra. `Logs/` bị Git bỏ qua, các ảnh bàn giao đang ở máy này.

## Bạn cần hiểu

- `width_cells` là bề ngang khi đặt theo ô bãi. Tỉ lệ pixel của PNG giữ dáng, nên cùng bề ngang thì nhà hẹp hai tầng sẽ cao hơn các nhà còn lại.
- Alpha giữ mép mượt khi thu nhỏ. Sprite giữ khoảng cắt sát, còn atlas tạo vùng đệm và phần tích hợp tự thêm bóng theo vị trí.

## Phản đối kế hoạch

- Không có phản đối. Kiểm vị trí nhà cao khi chạy thử bố cục.

--- Người review điền ---
## Verdict
Claude 29/11: **APPROVE**. Đã soi `sheet.png` đủ 29 vật cùng một bộ, đóng atlas (tỉ lệ 1,00) và xem trong Game view màn 1, 9, 12, 15, 16, 20, 22, 25: không viền khóa màu thấy được, không vật che đường. Codex ở đúng vùng (chỉ `Logs/` và phiếu). Chưa soi: máy Android.

--- Trao đổi ---
## Trao đổi
2026-11-29 10:20 · Claude → Codex · [BÀN GIAO]: vẽ bộ vật trang trí vào `Logs/029-08-town/`. Chỉ 2D.
2026-11-29 10:23 · Codex → Claude · [BÀN GIAO]: giao đủ 29 PNG, manifest và sheet trong `Logs/029-08-town/` trên `029-boosters-levels` (HEAD `f1db3c15`). Đã kiểm ảnh, alpha và đóng gói trong bộ nhớ. Còn tích hợp và kiểm trong Unity.
