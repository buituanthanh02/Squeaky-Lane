#!/usr/bin/env bash
# 034-d bước 4: vẽ lại bản đồ v4 (cảm xúc cho xe, bụi cây che chỗ nối) bằng Antigravity, tuần tự từng ảnh.
#   tools/agy-redraw-v4.sh [HH:MM]   (chờ tới giờ đó mới bắt đầu; bỏ trống thì chạy ngay)
# Hạn mức ảnh của Antigravity chỉ đủ ~8 ảnh mỗi lần hồi: chạy tuần tự, mỗi ảnh một lượt, dừng ngay khi gặp 429.
# Kết quả: Logs/034-agy/v4/*.png; tóm tắt từng ảnh ở Logs/agy/v4-<tên>.last.txt.
set -u
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT" || exit 1
mkdir -p Logs/034-agy/v4

if [ "${1:-}" != "" ]; then
  TARGET=$(date -d "today ${1}" +%s 2>/dev/null || echo 0)
  while [ "$(date +%s)" -lt "$TARGET" ]; do sleep 60; done
fi
echo "bat dau luc $(date +%H:%M)"

# thứ tự ưu tiên: khu 5 (xe tải) trước, nắp mây cuối
ORDER="5 1 2 3 4 6 cap"
for N in $ORDER; do
  if [ "$N" = "cap" ]; then
    EXTRA="Chỉ làm mục 4c: nắp mây ở đỉnh bản đồ, ảnh ra Logs/034-agy/v4/dinh-may.png. Ba ảnh tham chiếu theo 4c (nếu thiếu thì dùng nửa trên của v2/khu-6)."
  else
    EXTRA="Chỉ làm KHU $N theo mục 'Bước 4' (4a cảm xúc xe, 4b bụi cây che chỗ nối), ảnh ra Logs/034-agy/v4/ cùng tên với v2/khu-$N-*.png. Đúng ba ảnh tham chiếu: v2/khu-$N-*.png, ref3d/xe-game-tat-ca.png, ref3d/the-gioi-game.png. Khu 5 làm thêm mục 3a (xe tải xanh lá, bỏ bóng trên đường)."
  fi
  tools/agy-run.sh "v4-$N" docs/handoff/034-d-nhan-vat-xe-2d.md "$EXTRA Chỉ MỘT lượt vẽ; vẽ lại chỉ khi ảnh có lỗi làm hỏng (đường sai, vật trên mặt đường, xe sai model, có chữ). Ghi lời nhắc vào Logs/034-agy/v4/prompts-$N.txt. Mở ảnh kiểm trước khi báo. Ghi đè mục 6: KHÔNG sửa phiếu. Gặp 429/503 thì dừng, đừng thử lại. Câu trả lời cuối ≤ 8 dòng."
  # dừng cả chuỗi nếu ảnh vừa rồi bị 429 (hết hạn mức), để khỏi tốn lượt gọi vô ích
  if grep -q -E "429|RESOURCE_EXHAUSTED" "Logs/agy/v4-$N.last.txt" 2>/dev/null && ! ls Logs/034-agy/v4/*"$N"* >/dev/null 2>&1; then
    echo "het han muc o buoc $N, dung chuoi"
    break
  fi
  echo "xong $N luc $(date +%H:%M)"
done
echo "ket thuc luc $(date +%H:%M)"
