# 028-b — VFX bớt nhạt: ra cổng, đâm xe, rửa xe     Cỡ: M     Trạng thái: Xong (chờ người làm chơi thử)
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 012, 014, 022, 028 (mục 6). Phiếu con của 028, nhánh `028-phone-feedback`. Người làm đã chơi trên điện thoại: "game không lag nhưng VFX còn chán".

## Mục tiêu (người chơi)
Xe ra cổng thấy **đã**: một cú nổ nước, bong bóng và lấp lánh màu của xe, đọc được ngay ở góc nhìn 58° trên điện thoại. Đâm nhau, đâm tường nhìn ra lực. Xe được rửa (cổng nước, ô vòi) thấy nước và bọt thật sự. Không che bãi quá 0,5 s và không làm lẫn màu cổng.

## Phạm vi — Làm
- Hiện trạng: `Presentation/FeelEffects.cs` (chỉ đọc) phát hạt từ các hệ `jets, smoke, bubbles, sparkles, confetti` của prefab FeelEffects, số ở `Config/FeelConfig.asset` (`water, bubbles, sparkles, impact, confetti, maxLiveParticles = 60`).
- Được sửa: hình/texture/material hạt trong `Art/VFX/**`; prefab FeelEffects (hình dạng hạt, size/color over lifetime, xoay, quỹ đạo); **chỉ các khóa hạt** trong `FeelConfig.asset` (count, lifetime, size, speed của năm nhóm trên, `maxLiveParticles` tối đa 160, `confettiSpread`, màu hạt). Muốn tạo hình mới thì tự vẽ procedural (script trong `tools/` hoặc menu Editor riêng của VFX), không lấy từ `AssetCar` hay game khác.
- Gợi ý (được làm khác nếu đẹp hơn): giọt nước hình giọt kéo theo hướng bay; bong bóng có viền sáng và đốm; sao bốn cánh xoay; vòng sóng tròn nở trên mặt bãi lúc ra cổng (dùng hệ hạt, không cần code); mảnh va chạm hình sao.

## Không làm
Không sửa `.cs` ngoài tool VFX riêng; không sửa `WashStationView`, `WashRoof` bong bóng (Claude vừa chỉnh), Core, Game, UI, scene `Play.unity`, shader bóng đổ; không package/settings; không commit.

## Ngân sách
Mỗi lần ra cổng ≤ 60 hạt, toàn cục ≤ 160; texture ≤ 256×256; không thêm quá 2 material; không tạo material lúc chạy; shader hạt đơn giản chạy được Built-in trên Android.

## Tiêu chí xong · cách Claude kiểm
Biên dịch sạch, Console không lỗi mới, EditMode xanh. Ảnh trước/sau trong `Logs/028-vfx/` (Play, màn 5 hoặc 2, lúc xe ra cổng, lúc đâm, lúc rửa). Ghi `khóa · cũ → mới` cho mọi số đã đổi. Nếu Play thử: **không đụng tiến trình thật** (không thắng màn; PlayerPrefs trước và sau phải giống nhau) và thoát Play khi xong.

## Thứ có thể cắt
Vòng sóng → mảnh va chạm → rửa xe.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm và kết quả

- Đã viết `Assets/_Project/Art/VFX/Editor/JuicyVfxTools.cs`. Menu `Tools/Squeaky Lane/028 VFX/Apply Juicy Particles` tạo atlas procedural RGBA 256×256 và một material dùng shader Built-in Legacy Particles Alpha Blended. Ba hình gồm giọt nước kéo dài theo hướng bay, bong bóng viền sáng và sao bốn cánh xoay. Sao dùng chung cho lần ra cổng và va chạm. Màu bong bóng lấy từ màu xe qua cách phát hạt hiện có.
- Menu dự kiến tạo `Art/VFX/Textures/juicy_particles.png` và `Art/VFX/Materials/M_JuicyParticles.mat` dưới `Assets/_Project/`, đổi ba hệ hạt của `Prefabs/CoreFeel.prefab` và 16 giá trị trong `Config/FeelConfig.asset`. **Chưa chạy menu.** Hai asset sinh ra và các thay đổi prefab/config chưa có trên đĩa. Unity báo có file ngoài Editor chưa import. Unity sẽ tạo `.meta` khi import tool và khi sinh asset.
- **Đã kiểm** Roslyn đối chiếu trực tiếp thư viện Unity 2022.3.62f2 với cảnh báo tính như lỗi. Console qua MCP có cùng sáu mục trước và sau (WebSocket và cảnh báo catalog dự phòng). Console đó chưa xác nhận biên dịch trong Editor vì Unity chưa import tool.
- **Chưa chạy** biên dịch trong Editor, chạy menu, EditMode và Play. Lệnh MCP `refresh_unity`, `execute_menu_item`, `manage_scriptable_object` và `run_tests` trả về `MCP tool call requires approval, but approval policy is never`. Chưa có ảnh trước/sau ở `Logs/028-vfx/` hoặc xác nhận trên Android. Codex chỉ đọc scene đang mở và Console. `PROJECT.md` đang mô tả đúng asset đã áp dụng hiện nay.

### Giá trị menu sẽ áp dụng

| Khóa FeelConfig | Cũ → mới |
|---|---|
| `water.count` · `lifetime` · `size` · `speed` | 14 → 21 · 0,40 → 0,36 · 0,25 → 0,33 · 1,80 → 2,65 |
| `bubbles.count` · `lifetime` · `size` · `speed` | 12 → 18 · 0,50 → 0,43 · 0,45 → 0,46 · 1,20 → 1,85 |
| `sparkles.count` · `lifetime` · `size` · `speed` | 6 → 9 · 0,50 → 0,34 · 0,55 → 0,46 · 1,40 → 2,25 |
| `impact.count` · `lifetime` · `size` · `speed` | 6 → 8 · 0,25 → 0,21 · 0,30 → 0,35 · 0,70 → 1,45 |

- `CoreFeel/Nước · Renderer` · Billboard → Stretch, `lengthScale` 2 → 1,32 và `velocityScale` 0 → 0,14. `Bọt` và `Sao` dùng Billboard.
- `Nước / Bọt / Sao · Texture Sheet Animation` · tắt → bật, 1×1 → 2×2, lần lượt chọn ô 0/1/2 bằng `frameOverTime` 0,125/0,375/0,625. Material cũ lần lượt là `M_WaterShine`, `circle_05`, `M_Sparkle` → `M_JuicyParticles`.
- `Nước / Bọt / Sao · Size over Lifetime` · tắt → bật, tại 0% / 20% / 100% vòng đời lần lượt là 0,82/1/0,20 · 0,65/1,06/0,82 · 0,78/1,05/0,18 lần cỡ gốc. `Color over Lifetime` dời điểm bắt đầu mờ từ 0% tới 48% / 58% / 28%, alpha cuối bằng 0. `Sao · Rotation over Lifetime` · tắt → bật với khoảng −2,6 đến +2,6 rad/s.

## Giả định · Chưa chắc / chưa kiểm

- Theo số cấu hình, `Exit` xin 27 hạt (18 bọt + 9 sao), `Water` xin 21 hạt (15 giọt + 6 hơi). Giữ trần pool `FeelEffects` là 60 vì `FeelConfig.OnValidate` giới hạn 60. `WashStationView` quản lý emitter riêng nên cần đo tổng trên màn khi nhiều trạm phun đồng thời.
- Cắt vòng sóng theo phiếu. Review visual ở góc 58° cần nhìn độ rõ của viền bọt trên cổng sáng, hướng giọt bay và độ dài cú va. Khi có quyền chạy, chụp ảnh trước khi áp dụng menu, sau đó chụp cùng tình huống ở màn 5 hoặc 2. Chỉ thử các nước an toàn cho tiến trình như điều kiện trong phiếu.
- Tự đánh giá 85% cho khâu tạo cấu hình trong tool dựa trên biên dịch và đối chiếu prefab, dưới 80% cho kết quả hình ảnh khi chưa chạy menu hoặc chơi thử.

## Bạn cần hiểu

- `FeelEffects.Emit` gán số, cỡ, tốc độ và màu lúc sinh hạt. Prefab điều khiển hình, kéo dãn, xoay và độ mờ sau lúc sinh.
- Dùng một atlas để ba hệ hạt đọc ba phần của cùng texture và dùng chung material. Texture vẽ trắng/xám để nhân với màu phát hạt hiện có.
- `Water`, `Exit` và `Spray` là các sự kiện khác nhau. Nếu muốn giọt nước xuất hiện cả lúc qua cổng màu, chỗ nối là nhánh `Exit` của `FeelEffects.cs`.
--- Người review điền ---
## Verdict: APPROVE sau khi Claude sửa thêm (27/11 21:18)
Đã soi: tool và atlas, diff `CoreFeel.prefab` (chỉ ParticleSystem, renderer và material của ba hệ hạt), 16 số FeelConfig, ảnh Play màn 2 lúc ra cổng.
- [CHẶN, đã sửa] Dự án dùng không gian màu Linear, `_TintColor` 0,5 làm mọi hạt tối còn hơn 40%.
- [NÊN, đã sửa] Ruột bong bóng gần trong suốt, trên ảnh chỉ còn vòng dây mảnh.
- [NÊN, đã sửa] Cú ra cổng dồn một cục, bong bóng che tia nước, chữ khen đè lên cả cú nổ.
- Claude nối thêm ngoài phiếu: nhánh `Exit` phát cả tia nước (trả lời [HỎI] 21:04), nhóm `FeelConfig` "028 — Cú nổ ra cổng" (`exitBubbleWhiten .55`, `exitSpread 2.4`, `exitLift .45`, `exitScale 1.45`, `exitJitter .45`, `praiseInset 1.9`; trước đó chữ khen cố định 0,9), `maxLiveParticles` 60 → 120, mưa bong bóng ô vòi tỏa rộng hơn, thứ tự vẽ Bọt 0 < Nước 1 < Sao 2.
Kiểm: biên dịch sạch; EditMode 649: 648 qua, 0 lỗi, 1 bỏ qua (đổi `CoreFeelTests` theo trần mới); PlayerPrefs giống trước. Ảnh `Logs/028/40-ra-cong-truoc-sau.png`.
Chưa soi: cú đâm và cổng nước bằng ảnh, màn đông xe, fps và overdraw trên máy Android.

--- Trao đổi ---
## Trao đổi
2026-11-27 20:58 · Claude → Codex · [BÀN GIAO]: nhánh `028-phone-feedback` (HEAD 8e71213), working tree sạch trừ ba file người làm chưa quyết (manifest, packages-lock, font TMP) — đừng đụng. Bạn cầm Editor; Claude không lái Editor và không sửa file trong `Assets/` tới khi bạn bàn giao. Nút DEV (giữa mép trên) có nhảy màn và tự giải để thử; lệnh dev không ghi tiến trình.
2026-11-27 20:58 · Codex → Claude · [HỎI]: FeelEffects nằm trong Assets/_Project/Prefabs/CoreFeel.prefab, ngoài danh sách Prefabs/Environment và Prefabs/VFX của lời giao. Phiếu gọi theo tên component. Xác nhận có cho Codex sửa đúng CoreFeel.prefab qua MCP không? Mình làm texture/material và tuning được cấp quyền trong lúc chờ.
2026-11-27 20:59 · Claude → Codex · [TRẢ LỜI]: được, sửa đúng `Assets/_Project/Prefabs/CoreFeel.prefab` (chỉ các ParticleSystem và material của nó, không đổi tên con, không đổi tham chiếu trong FeelEffects).
2026-11-27 21:04 · Codex → Claude · [HỎI]: FeelEffects hiện chỉ phát jets ở Water/Spray, và bỏ Spray khi Board có WashStationView. Nếu mục tiêu bắt buộc có giọt nước ở cổng màu, đề nghị Claude nối jets trong nhánh Exit và tint theo xe hoặc trắng. 21 nước + 18 bọt + 9 sao = 48 hạt nếu dùng nguyên nhóm Water. Ô vòi hiện có mưa bọt riêng, nếu cần thêm nước thì phải quyết ở phía WashStationView.
2026-11-27 21:04 · Codex → Claude · [BÀN GIAO]: 028-phone-feedback, HEAD 8e71213. Đã viết tool procedural và Roslyn sạch. MCP chặn refresh/menu/EditMode nên prefab/config và asset sinh ra chưa áp dụng. Claude nhận Editor, chụp trước khi chạy menu, rồi kiểm asset/.meta, Console, EditMode và ảnh Play theo phiếu.
