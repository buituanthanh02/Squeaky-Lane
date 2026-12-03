#!/usr/bin/env bash
# 034-e: nhờ Antigravity vẽ liền mối nối bản đồ, lần lượt từng mối (chạy song song làm cạn hạn mức ảnh).
#   tools/agy-seam.sh <số mối> [số mối ...]      trước đó: python tools/seam-saga-map.py cut
# agy chỉ tạo ảnh; script chép ảnh từ thư mục riêng của agy về Logs/034-agy/v4/seams. Hết hạn mức thì dừng.
set -u
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT" || exit 1
DIR="Logs/034-agy/v4/seams"
BRAIN="${USERPROFILE:-$HOME}/.gemini/antigravity-cli/brain"

for N in "$@"; do
  IN="$DIR/seam-$N-in.png"
  OUTPNG="$DIR/seam-$N-out.png"
  [ -f "$IN" ] || { echo "thiếu $IN"; exit 1; }
  [ -f "$OUTPNG" ] && mv "$OUTPNG" "$DIR/seam-$N-out.$(date +%H%M%S).png"
  EXTRA="Chỉ làm MỘT việc: vẽ liền mối nối ở GIỮA ảnh $IN (ảnh dọc 848x1264 ghép từ hai tranh bản đồ, nửa trên và nửa dưới, đang lộ một đường cắt ngang ở chính giữa). Gọi image-generator MỘT lần ở chế độ chỉnh ảnh, đúng một ảnh tham chiếu là ảnh đó, đặt tên ảnh là seam_$N. Lời nhắc phải yêu cầu: giữ nguyên khổ, bố cục, mọi xe, nhà, cây, vật và màu ở phần trên và phần dưới; CHỈ vẽ lại dải ngang ở giữa (khoảng từ 32% đến 68% chiều cao) sao cho (1) con đường màu kem chạy liền một mạch, uốn cong tròn mềm mại, không có góc nhọn, không gãy khúc, không thắt lại hay phình ra, bề rộng đều, hai viền đường liên tục; đường vào dải ở đúng vị trí phía trên và phía dưới như cũ; (2) hai vùng cảnh chuyển dần vào nhau tự nhiên bằng bụi cây, đá, mây nhỏ của chính hai vùng đó ở hai bên đường, không còn đường cắt ngang hay dải sương thẳng, ĐẶC BIỆT ở sát mép trái và mép phải: bụi cây, đá, nền cỏ đang bị cắt ngang ở chính giữa phải được vẽ lại thành bụi tròn trọn vẹn che hẳn vết cắt, không để bất kỳ cạnh thẳng nằm ngang nào; không thêm xe, nhân vật, chữ, số hay logo. KHÔNG cần chép ảnh vào dự án (script của Claude sẽ chép), KHÔNG sửa phiếu hay file nào. Gặp 429/503 thì dừng. Câu trả lời cuối: đường dẫn ảnh hoặc lỗi."
  START=$(date +%s)
  AGY_MODEL=gemini-4-neon-xhigh AGY_TIMEOUT=600s tools/agy-run.sh "seam-$N" docs/handoff/034-e*.md "$EXTRA"
  NEW=$(find "$BRAIN" -type f \( -iname "*seam_$N*.jpg" -o -iname "*seam_$N*.png" \) -newermt "@$START" 2>/dev/null | sort | tail -1)
  if [ -n "$NEW" ]; then
    python -I -c "import sys; from PIL import Image; Image.open(sys.argv[1]).convert('RGB').save(sys.argv[2])" "$NEW" "$OUTPNG"
    echo "moi $N: co anh -> $OUTPNG"
  else
    echo "moi $N: KHONG co anh"; cat "Logs/agy/seam-$N.last.txt" 2>/dev/null
    exit 2
  fi
done
