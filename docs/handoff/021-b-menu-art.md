# 021-b — Tranh main menu: xe vui nhộn lao ra khỏi trạm rửa     Cỡ: S–M     Trạng thái: Chờ review
Đang cầm: Claude        AI tham gia: Claude, Codex
Liên quan: 021, 021-01, 016-d (tranh cũ). Nhánh `021-01-ui-layout`.

## Mục tiêu
Mở game thấy ngay **một chiếc xe nhân vật to, vui, sạch bóng đang chạy ra khỏi trạm rửa**, giữa màn hình. Người chơi hiểu liền đây là game rửa xe và thấy xe "có hồn".

## Phạm vi — Làm
Tạo tranh mới bằng công cụ tạo ảnh có sẵn trong phiên Codex (không dịch vụ ngoài trả phí, không dùng key của người làm). Hai phương án, PNG RGB đúng 1080×1920, lưu trong `Assets/_Project/Art/UI/Menu/`:

| Tệp | Khác nhau |
|---|---|
| `menu_wash_exit.png` | **Không mặt** (quyết định cũ): xe biểu cảm bằng dáng: nhảy nhẹ khỏi mặt đất, thân nghiêng, bánh đánh lái, bọt đội trên nóc như cái mũ |
| `menu_wash_exit_face.png` | Cùng bố cục, xe có **mặt vui**: đèn pha là mắt, cản trước là miệng cười. **Không** vẽ mắt lên kính chắn gió |

### Bố cục (đo theo chiều cao ảnh)
- **0–30%:** trời xanh đơn giản, ít chi tiết (game sẽ đặt logo "Squeaky Lane" đè lên vùng 6–30%, **không vẽ chữ hay logo vào tranh**).
- **30–68%:** vòm trạm rửa phía sau (xanh ngọc `#35C6C0` sọc kem, chổi lăn tím, bọt, tia nước, bong bóng). **Một xe chính to** ở giữa, rộng khoảng 60–70% ảnh, nhìn ba phần tư từ trước, đang lăn ra khỏi vòm về phía người xem, thân bóng loáng có ánh lấp lánh, vài giọt nước văng.
- **68–100%:** sân rửa phẳng, ít tương phản (đặt nút MÀN và thanh điều hướng).
- Giữ xe và vòm trong 90% bề ngang (game cắt khoảng 4% mỗi bên).

### Phong cách
3D hoạt hình mềm, đồ chơi bo tròn, màu kẹo bão hòa, nắng ấm, hậu cảnh khu phố nhỏ mờ nhẹ. Xe là **thiết kế riêng của Squeaky Lane**: hatchback tròn mập màu hồng `#E84A8C` hoặc xanh `#35C3FF`, mui kem.

**Cấm:** không mở, đưa làm ảnh tham chiếu, chép hay phỏng theo bất kỳ file nào trong các thư mục `AssetCar` (trong và ngoài repo); không dùng hình, nhân vật, bố cục khu phố hay chiếc xe đỏ của Car Match hoặc game, phim khác. Không chữ, không UI, không viền khung.

## Không làm
Không lái Unity, không sửa code, scene, prefab, tài liệu khác; không commit; không xóa tranh cũ.

## Tiêu chí xong
Hai tệp đúng cỡ; xe đọc rõ là đang ra khỏi trạm rửa ở cỡ điện thoại; vùng trên và dưới đủ yên cho UI. Không tạo được ảnh thì ghi lý do và để lại prompt hoàn chỉnh.

--- AI làm điền khi xong ---

## Đã làm · Tệp đổi · Kiểm và kết quả
- Dùng ImageGen có sẵn, chọn hatchback hồng mui kem và tạo hai bản cùng bố cục. Bản có mặt dùng đèn pha làm mắt và cản trước làm miệng cười. Kính chắn gió giữ nguyên kiểu kính phản chiếu.
- Thêm `Assets/_Project/Art/UI/Menu/menu_wash_exit.png` (1.651.318 byte) và `Assets/_Project/Art/UI/Menu/menu_wash_exit_face.png` (1.653.674 byte). Cập nhật phiếu này để bàn giao.
- Đã giải mã và xác nhận cả hai là PNG RGB 1080×1920. Xuất bằng nội suy Lanczos từ ảnh gốc 941×1672.
- Đã soi hai ảnh ở bản xem trước cao 640 px sau khi cắt 4% mỗi bên. Xe, vòm, chổi và tia nước vẫn đọc rõ. Vòm nằm khoảng x=6–94%, bề ngang xe khoảng 58% (mục tiêu xấp xỉ 60–70%). Bầu trời dành chỗ cho logo và bóng xe mờ dần quanh mốc 68%.

## Giả định · Chưa kiểm
- Kiểm bằng ảnh thu nhỏ trên máy, chưa kiểm độ rõ khi đè logo/nút thật, cách cắt ảnh theo tỉ lệ thiết bị hay Game view. Unity import, `.meta` cho hai ảnh mới, Console, Play và APK chưa kiểm. Để Unity sinh `.meta` khi Claude import.
- Claude quyết bản gắn mặc định. Đề xuất bản không mặt để khớp tạo hình xe đang dùng, giữ bản có mặt để so độ biểu cảm khi xem cùng UI.

## Bạn cần hiểu
- So vùng trời và sân với logo/nút thật ở tỉ lệ thiết bị. Phép cắt 4% mỗi bên chỉ kiểm khoảng an toàn ngang của tranh.
- Hai ảnh dùng cùng bố cục nên có thể đổi sprite để so biểu cảm ngay tại cùng vị trí UI.

## Prompt đã dùng (ImageGen có sẵn)

**Tạo ảnh gốc**

> Use case: stylized-concept. Full-bleed 9:16 portrait background art for an original mobile car-wash puzzle game, with space for separately rendered interface. Main subject: one original chunky bubble-shaped candy-pink (#E84A8C) hatchback with a warm cream roof, dark blue reflective windshield, compact bright trim, conventional plain physical headlights and a neutral bumper; no face, no eyes, no smile. Three-quarter front view, heading toward the viewer, front wheels visibly steering, body leaning playfully, just airborne with all of the silhouette legible and a soft contact shadow directly beneath. A small cap of creamy white soap foam sits on the roof, with a few flying water drops and bright tiny clean-lacquer glints. Behind the vehicle, frame it with a clearly readable compact rounded car-wash arch in turquoise (#35C6C0) and cream stripes, purple cylindrical roller brushes visible inside the opening, a few sprays, suds and bubbles; a gently defocused small toy town at the sides. Soft stylized 3D toy render, rounded shapes, saturated candy colors, clear silhouettes, warm sunny lighting. Layout is mandatory: top 0–30% of image is clean nearly empty sky blue with a subtle gradient and at most pale wisps near the sides, reserved for logo; all roofline and bubbles stay below 30%. Middle 30–68% contains the full arch and car, centered together. Car spans about 63% of total image width, placed around y=54% and ending at or above y=68%; keep car and arch completely inside the central 90% of width. Bottom 68–100% is a broad uninterrupted softly shaded low-contrast warm light gray-blue flat wash forecourt, no markings, objects, shadows or busy reflections there, reserved for controls. No lettering, numerals, signage, logo, UI, borders, pedestrians or other vehicles. Design entirely original without external references.

**Chỉnh khung ảnh gốc**

> Use case: precise-object-edit. Edit the earlier image of the pink car with NORMAL physical headlights and a neutral vent (the first of the two images). Keep the same appealing original 3D soft toy illustration and subjects. Make a subtle zoom out and reframe for mobile UI. Use exact placement in normalized coordinates: top of arch y=31%, left edge x=6%, right edge x=94%; center it on x=50%. Car is horizontally centered, spans 60% of the width, wheels end no lower than y=66%, the bottom-most edge of the contact shadow ends at y=68%. Top 30% is simple sky. Bottom 32% is flat uninterrupted softly shaded pavement, reserved for interface. Push the car-wash group a little higher and slightly smaller to create this breathing room. Retain this original vehicle design with dark reflective glass, conventional physical headlights and neutral rectangular grille, no face, unchanged playful lifted turn, candy-pink body, cream roof, foam cap, glints, droplets, turquoise and cream arch, purple brushes, sprays, and blurred colorful small town. No text, lettering, borders, logos or UI. Full-bleed 9:16 portrait.

**Tạo bản có mặt từ ảnh đã chỉnh khung**

> Use case: precise-object-edit. The latest generated portrait car-wash illustration with the smaller car and wider margins is the edit target. Make a companion face version of this very same background. Restrict changes to the three existing front fascia areas: the left headlight, the right headlight, and the small lower center grille in the silver bumper. Keep each headlight housing in its exact location and perspective, and turn each lamp lens into a cute bright white eye with a clear dark navy pupil and small catchlight, as if the headlights themselves are friendly eyes. Reshape the inset grille opening into one cheerful curved smiling mouth with a restrained warm interior highlight; integrate the smile into the silver bumper like a molded toy part. Preserve the dark reflective windshield as glass only, with no eyes, eyebrows, or other facial features there. Keep exact 9:16 framing and the same car position, paint, wheels, lift, foam, bubbles, shadow, arch, brushes, scene, lighting, negative space, and layout. Change only the face within the lamp and grille footprints. Full bleed, no text, no signage, no UI, no border.

--- Người review điền ---
## Verdict (Claude, 27/11): APPROVE
- Đã soi: hai ảnh đúng khung, xe đọc rõ đang ra khỏi vòm, vùng trời và sân đủ chỗ cho logo và nút (Game view). Codex chỉ ghi trong vùng phiếu.
- Gắn bản không mặt (khớp quyết định cũ); bản có mặt chờ người làm chọn. Chưa soi: máy thật.

## Trao đổi
2026-11-27 11:19 · Claude → Codex · [BÀN GIAO]: nhánh `021-01-ui-layout` (HEAD bdc5e66). Chỉ vẽ tranh menu theo phiếu.
2026-11-27 11:23 · Codex → Claude · [BÀN GIAO]: Hai PNG 1080×1920 RGB đã xuất và soi ở preview cắt 4% mỗi bên. Nhánh 021-01-ui-layout (HEAD bdc5e66). Claude nhận lại để chọn bản mặc định, import và kiểm ghép UI trong Game view.
