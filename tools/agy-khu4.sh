#!/usr/bin/env bash
# 034-d: vẽ khu 4 (hẹn giờ chạy một lần, không cần Claude mở). Kết quả: Logs/034-agy/v4/khu-4-cong-vien.png.
# agy chạy trong sandbox nên KHÔNG chép được ảnh từ thư mục riêng ~/.gemini ra dự án (đã thử 03/12):
# agy chỉ tạo ảnh, script này chép ảnh mới nhất về. Thử tối đa 3 lần khi máy chủ quá tải; hết hạn mức thì dừng.
set -u
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT" || exit 1
mkdir -p Logs/034-agy/v4
LOG="Logs/034-agy/v4/khu4-hen-gio.log"
BRAIN="${USERPROFILE:-$HOME}/.gemini/antigravity-cli/brain"
OUT="Logs/034-agy/v4/khu-4-cong-vien.png"
say() { echo "$(date '+%d/%m %H:%M') $*" >> "$LOG"; }

EXTRA="Chỉ làm KHU 4 theo mục 'Bước 4' của phiếu (4a cảm xúc xe, 4b bụi cây che chỗ nối). Đúng ba ảnh tham chiếu: Logs/034-agy/v2/khu-4-cong-vien.png, Logs/034-agy/ref3d/xe-game-tat-ca.png, Logs/034-agy/ref3d/the-gioi-game.png. Dùng lời nhắc đã soạn ở Logs/034-agy/v4/prompts-4.txt. Mọi xe và vật nằm ngoài mặt đường (xe vàng không chạm vỉa đường). Gọi image-generator MỘT lần, đặt tên ảnh là khu_4_v4. KHÔNG cần chép ảnh vào dự án (sandbox chặn, script của Claude sẽ chép). KHÔNG sửa phiếu, không sửa file nào. Gặp 429/503 thì dừng. Câu trả lời cuối: đường dẫn ảnh đã tạo hoặc lỗi."

# Đối số 1 (tùy chọn): lời nhắn thay thế, dùng khi vẽ sửa lại. Nhớ đổi tên ảnh cũ trước để không nhầm kết quả.
EXTRA="${1:-$EXTRA}"

say "bat dau"
for TRY in 1 2 3; do
  START=$(date +%s)
  AGY_MODEL=gemini-4-neon-xhigh tools/agy-run.sh v4d-4 docs/handoff/034-d-nhan-vat-xe-2d.md "$EXTRA" >> "$LOG" 2>&1
  # ảnh mới sinh trong lượt này; ưu tiên file có "khu_4" trong tên
  NEW=$(find "$BRAIN" -type f \( -iname '*khu_4*.jpg' -o -iname '*khu_4*.png' \) -newermt "@$START" 2>/dev/null | sort | tail -1)
  if [ -n "$NEW" ]; then
    python -I -c "import sys; from PIL import Image; Image.open(sys.argv[1]).convert('RGBA').save(sys.argv[2])" "$NEW" "$OUT" >> "$LOG" 2>&1
    if [ -f "$OUT" ]; then say "co anh (lan $TRY): $OUT"; break; fi
  fi
  if grep -q -E "429|RESOURCE_EXHAUSTED" Logs/agy/v4d-4.last.txt 2>/dev/null; then say "het han muc, dung"; break; fi
  say "chua co anh (lan $TRY)"
  [ "$TRY" -lt 3 ] && sleep 420
done
say "ket thuc"
