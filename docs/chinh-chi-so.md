# Chỉnh chỉ số ở đâu

Mọi file dưới đây nằm trong `Assets/_Project/`. Bấm vào file `.asset` trong cửa sổ Project, sửa ở Inspector, rồi `Ctrl+S`. Rê chuột lên tên ô để đọc giải thích. **Sửa lúc đang Play vẫn bị lưu lại**, nên chỉnh xong nhớ kiểm lại.

Sửa số mặc định trong file `.cs` **không có tác dụng** với ô đã lưu trong `.asset`.

## Có những file config nào

| File | Quản lý |
|---|---|
| `Config/GameConfig.asset` | Luật chơi và kinh tế: giờ, sao, tim, xu, booster, cảm ứng |
| `Config/FeelConfig.asset` | Cảm giác: thời lượng, độ nảy, hiệu ứng, âm lượng, rung |
| `Config/UiTheme.asset` | Giao diện: font, sprite, cỡ và vị trí HUD, hướng dẫn, bảng, phố |
| `Config/CameraConfig.asset` | Góc nghiêng và lề camera |
| `Config/CarCatalog.asset` | Màu xe → prefab, vùng kính |
| `Config/VisualPalette.asset` | Bảng màu |
| `Config/LaneTheme.asset` | Đường một lối ra: bề rộng, bo góc, màu |
| `Config/MechanicCatalog.asset` | Cơ chế → prefab, icon, hướng dẫn |
| `Config/SfxCatalog.asset` | Âm thanh nào cho việc nào |
| `Art/Cars/Outline/CarOutlineStyle.asset` | Viền xe |
| `Resources/Levels/level_NNN.json` | Từng màn: cổng, xe, vật cản |
| `Resources/Levels/level_order.json` | Thứ tự màn |

## GameConfig

| Muốn đổi | Ô |
|---|---|
| Giờ một màn | `baseSeconds`, `secondsPerMove` |
| Mốc sao | `star3Ratio`, `star2Ratio` |
| Hoàn tác: phạt giây, số lượt | `undoPenalty`, `undosPerAttempt` |
| Cảnh báo sắp hết giờ | `lowTimeRatio` |
| Xu khi thắng | `coinsPerWin`, `coinsPerHardWin`, `coinsPerSuperWin` |
| Tim: tối đa, giây hồi, giá | `maxHearts`, `heartRegenSeconds` (900 = 15 phút), `heartPrice` |
| Booster: màn mở khóa | `freezeUnlockLevel`, `craneUnlockLevel`, `solveUnlockLevel` |
| Booster: tặng lúc mở, giá | `boosterGrant`, `freezePrice`, `cranePrice`, `solvePrice` |
| Đóng băng bao lâu, Giải hộ mấy nước | `freezeSeconds`, `solveSteps` |
| Giữ chạm bao lâu thì xe chạy (0 = đợi nhả) | `tapHoldSeconds` (0,2) |
| Chạm tự đi: bật/tắt, thời gian tìm | `tapAssist`, `tapAssistMilliseconds` |
| Độ nhạy vuốt, vùng chạm | `swipeShortSideRatio`, `nearCarCells`, `tableTouchMillimeters` |
| Khung hình | `targetFps` |
| **Mở hết màn (đang bật, tắt trước khi nộp)** | `unlockAll` |

## FeelConfig

| Muốn đổi | Ô |
|---|---|
| Tốc độ xe | `stepSeconds`, `accelCells` |
| Va chạm | `bumpSeconds`, `bumpDistance` |
| Viền khi chạm | `touchOutlineWidth`, `touchOutlineColor`, `touchOutlineHoldSeconds` |
| Chờ trước bảng Thắng / Kẹt xe | `winDialogDelaySeconds`, `stuckDialogDelaySeconds` |
| Âm lượng | `sfxVolume`, `musicVolume` |
| Cảnh báo sau Hoàn tác | `undoWarnColor`, `undoWarnWidth`, `undoWarnSeconds`, `undoWarnBlinkSeconds`, `undoWarnTextSeconds`, `undoWarnTextScale` |
| Đóng băng: cầu tuyết bay | `beamSeconds`, `beamArc`, `fireworkBallSize` |
| Đóng băng: cú nổ | `fireworkFlashSize`, `beamFlashSeconds`, `fireworkBitCount`, `fireworkBitSize`, `fireworkSpread`, `fireworkFall`, `fireworkSeconds` |
| Đóng băng: viền băng quanh màn | `frostFadeSeconds`, `frostGrowSeconds`, `frostFlakeCount` |
| Gậy phép: nhịp | `wandFlySeconds`, `wandLoopSeconds`, `wandStrikeSeconds`, `wandPopSeconds` |
| Gậy phép: cỡ | `wandSize`, `wandLoopRadius`, `wandPopSize` |
| Dải cầu vồng | `wandTrailWidth`, `wandTrailSeconds` |
| Giải hộ: viền trước mỗi nước, nghỉ giữa nước | `solveFocusSeconds`, `solveStepPauseSeconds` |
| Ô tim, ô xu trên bảng | nhóm "039" ở đầu Inspector |

Các nhóm còn lại (rung, bùn, trạm rửa, ra cổng, mắt xe, màn thắng) có tiêu đề riêng trong Inspector, đặt theo số việc.

## Chỗ khác

| Muốn đổi | Ở đâu |
|---|---|
| Camera nghiêng, lề | `CameraConfig`: `tiltDegrees`, `padding`, `playingBottomInset` |
| Bóng dưới xe dài hơn hình xe | `UiTheme`: `carShadowOverhang` |
| Bóng tròn dưới xe: to, lệch, độ đậm | `UiTheme`: `carShadowScale`, `carShadowOffset`; độ đậm ở `Art/UI/City/Materials/CarShadow.mat` |
| Bật lại bóng xe đổ theo dáng thân | `UiTheme`: `carCastShadow` |
| Dáng, cỡ từng xe | prefab `Prefabs/Cars/Car_<màu>`, con của `Visual` |
| Màu đường, vỉa | `LaneTheme` |

## Số còn nằm trong code (chưa có config)

- Tâm xoay và vị trí ngôi sao trên ảnh gậy: `Grip`, `Star` trong `WandShow.cs`. Chỉ đổi khi thay ảnh gậy.
- Độ cong đường bay và đường gõ của gậy: `Path` trong `WandShow.cs`.
