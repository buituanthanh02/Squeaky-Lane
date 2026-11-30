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

## Nếu duyệt, đưa vào game
`PlayButtonPop` theo bảng mốc; một `Graphic` vẽ mọi hạt bằng một lưới (như `WinBurst`); sprite mây/bọt/sao/viền ở `Art/UI/Menu030`; `RewardView` cho xu xuất phát từ nút; menu Editor gắn scene; sửa `HomeArrival030Tests`.

## Chưa làm / chưa kiểm
Chưa sửa code, asset, scene. Chưa thử trên điện thoại. Mắt xe nhìn xuống nút (mẫu có) chưa đưa vào mẫu. Số ở ô xu trong video đứng yên.

--- Trao đổi ---
## Trao đổi
2026-11-30 15:20 · Claude → Người làm · [HỎI]: chọn A hay B; cho xu bay từ nút (kết thúc muộn hơn khoảng 0,8 s) không.
