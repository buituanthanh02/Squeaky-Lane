#!/usr/bin/env bash
# Claude giao việc cho Antigravity (agy, Google) rồi nhận kết quả, giống codex-run.sh.
#   tools/agy-run.sh <tên-việc> <file-phiếu.md> [lời nhắn thêm]
# Ví dụ: tools/agy-run.sh truck-crate docs/handoff/037-truck-crate.md "Chỉ làm bước 1."
# Kết quả: Logs/agy/<tên-việc>.json (toàn bộ, gồm số token), Logs/agy/<tên-việc>.last.txt (câu trả lời cuối), .log (stderr).
# Chạy nền (Claude dùng run_in_background): việc nhỏ cũng mất ~2 phút.
# Khác Codex: agy làm ra FILE (png, glb, script tools/make-*.py) trong vùng phiếu. Từ 02/12 agy được nối Unity MCP (agy mcp add) nhưng
# chỉ cho ĐỌC: mặc định cho phép read_console và find_gameobjects; thêm công cụ khác bằng AGY_MCP_ALLOW (cú pháp mcp(unityMCP/<công cụ>), cách nhau dấu phẩy).
# Claude là người refresh Unity, kiểm import, review và commit. agy không commit.
# Biến môi trường: AGY_BIN (đường dẫn agy.exe), AGY_MODEL (xem `agy models`), AGY_TIMEOUT (vd 1500s), AGY_MCP_ALLOW.
set -u
NAME="${1:?thiếu <tên-việc>}"
TICKET="${2:?thiếu <file-phiếu.md>}"
EXTRA="${3:-}"
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
OUT="$ROOT/Logs/agy"
# agy chưa nằm trong PATH sau khi cài (02/12), nên mặc định gọi bằng đường dẫn đầy đủ.
AGY="${AGY_BIN:-${LOCALAPPDATA:-$HOME/AppData/Local}/agy/bin/agy.exe}"
TRIED="$AGY"
# Chạy theo lịch Windows (03/12) từng không thấy agy dù file có thật: thử thêm đường dẫn theo HOME.
if [ ! -x "$AGY" ]; then
  AGY="$HOME/AppData/Local/agy/bin/agy.exe"
fi
if [ ! -x "$AGY" ]; then
  AGY="$(command -v agy || true)"
fi
if [ -z "$AGY" ] || [ ! -x "$AGY" ]; then
  echo "không tìm thấy agy.exe (đã thử '$TRIED', LOCALAPPDATA='${LOCALAPPDATA:-}', HOME='$HOME'); đặt AGY_BIN hoặc cài lại" >&2
  exit 127
fi
# Model mặc định gemini-4-neon-high `[CHỐT 02/12: người làm hạ từ xhigh xuống high để đỡ tốn hạn mức]`. Neon và Carbon đều đã chạy được trên gói của người làm (02/12).
# Việc thật khó thì nâng: AGY_MODEL=gemini-4-neon-xhigh. Việc nhỏ, rẻ: gemini-4-carbon-high, gemini-4-hydrogen-medium.
# Lưu ý: hạn mức TẠO ẢNH (model ảnh riêng) không đổi theo mức suy luận này.
MODEL="${AGY_MODEL:-gemini-4-neon-high}"
TIMEOUT="${AGY_TIMEOUT:-1500s}"
# Chỉ ĐỌC Unity: chế độ không giao diện không hỏi được quyền nên mỗi công cụ MCP phải có luật cho phép riêng. KHÔNG cho execute_code, manage_*, Play.
ALLOW="${AGY_MCP_ALLOW:-mcp(unityMCP/read_console),mcp(unityMCP/find_gameobjects)}"
# [CHỐT 03/12, người làm] dùng công cụ thoải mái nhưng không được đụng dữ liệu ngoài dự án: lệnh trong sandbox tự chạy,
# lệnh đòi ra ngoài sandbox phải hỏi (chạy không giao diện nên coi như bị từ chối), không cho ghi file ngoài workspace.
SETTINGS="{\"toolPermission\":\"proceed-in-sandbox\",\"enableTerminalSandbox\":true,\"allowNonWorkspaceAccess\":false,\"permissions\":{\"allow\":[\"${ALLOW//,/\",\"}\"]}}"
mkdir -p "$OUT"
PROMPT="$OUT/$NAME.prompt.md"

cat > "$PROMPT" <<EOF
Bạn là Antigravity, subagent do Claude (chủ trì code) gọi ra cho dự án Squeaky Lane (game Unity 2022.3 xếp xe rửa trên Android). Người làm không ngồi cạnh: mọi thứ bạn làm Claude sẽ đọc và review.
1. Đọc theo thứ tự: PROJECT.md (chỉ các mục liên quan), AGENTS.md, rồi phiếu \`$TICKET\` (cả mục Trao đổi).
2. Làm đúng phạm vi phiếu. Chỉ sửa trong "vùng file được sửa" ghi ở phiếu (thường là một thư mục dưới Assets/_Project/Art/ và một script tools/make-<tên>.py). Cấm đụng: Assets/_Project/Scripts (Core, Game, Presentation, UI), Play.unity, Art/Cars/AssetCar, Packages/, ProjectSettings/, file .meta, .gitignore. Cần chạm ngoài vùng thì ghi [HỎI] vào phiếu, không tự sửa.
3. Bạn KHÔNG lái Unity Editor (Claude lái). Bạn chỉ có unityMCP để ĐỌC: read_console (lỗi, cảnh báo) và find_gameobjects; đừng gọi công cụ khác, đừng bấm Play, đừng lưu scene. Đừng tạo .meta, đừng sửa scene/prefab. Chỉ tạo file nguồn: png, glb/obj, và script Python tạo chúng (đặt ở tools/, theo kiểu tools/make-wash-art.py). Python có Pillow, numpy, scipy, cv2; KHÔNG có Blender, trimesh, pygltflib (tự ghi glb bằng struct nếu cần).
   Tranh minh họa: bạn có công cụ tạo ảnh tích hợp (subagent image-generator). Khi phiếu đòi tranh vẽ đẹp thì DÙNG công cụ đó, không thay bằng hình vẽ bằng code (người làm đã chê hình vẽ code là phẳng, trông rẻ). Nếu công cụ tạo ảnh không chạy được thì dừng và nói rõ, đừng đổi sang vẽ code.
4. Ngân sách: texture <= 1024 px, hình hiệu ứng gom thành atlas như tools/make-wash-art.py, xe con ~1.400 đỉnh, xe tải ~9.400 đỉnh, cả phố < 60.000 tam giác, bản build < 250 MB. Phong cách đồ chơi hoạt hình, camera trực giao ~65°. Không chép hình, nhân vật, logo của ai.
5. KHÔNG commit, không push, không cài thư viện, không tải file từ internet về, không đổi package/Project Settings.
6. Xong: điền phần "AI làm điền" của phiếu (đã làm, tệp đổi, kiểm gì và kết quả, chưa kiểm gì), đổi \`Đang cầm: Claude\`, thêm một dòng [BÀN GIAO] ở mục Trao đổi (giờ lấy từ đồng hồ máy). Ghi rõ ảnh/mô hình do AI tạo (Antigravity).
7. Câu trả lời cuối: tối đa 10 dòng tiếng Việt: kết luận trước, danh sách tệp đổi (đường dẫn, kích thước, số đỉnh/tam giác nếu là 3D), thứ chưa kiểm, và mọi điều bạn phản đối hoặc muốn Claude quyết.
$EXTRA
EOF

# Lời nhắc dài và có tiếng Việt nên không truyền qua đối số: chỉ bảo agy đọc file lời nhắc (tránh lỗi mã hóa của Windows).
# --mode accept-edits + --sandbox: tự duyệt sửa file TRONG workspace, lệnh chạy trong sandbox. Không dùng --mode auto (nó tự quyết
# lệnh nào "an toàn" để chạy ngoài sandbox) và KHÔNG dùng --dangerously-skip-permissions.
cd "$ROOT" || exit 1
"$AGY" -p "Hãy đọc file Logs/agy/$NAME.prompt.md và làm đúng theo nó." --model "$MODEL" --mode accept-edits --sandbox \
  --output-format json --print-timeout "$TIMEOUT" --settings "$SETTINGS" > "$OUT/$NAME.json" 2> "$OUT/$NAME.log"
CODE=$?

# Tách câu trả lời cuối ra file chữ cho dễ đọc (python -I: không nạp module từ thư mục hiện tại).
python -I - "$OUT/$NAME.json" "$OUT/$NAME.last.txt" <<'PY' 2>>"$OUT/$NAME.log"
import json, sys
try:
    with open(sys.argv[1], encoding="utf-8") as f:
        d = json.load(f)
    text = d.get("response") or d.get("error") or ""
    u = d.get("usage", {})
    text += "\n[status=%s · %.0fs · tokens=%s]\n" % (d.get("status"), d.get("duration_seconds", 0), u.get("total_tokens"))
except Exception as e:
    text = "không đọc được JSON của agy: %s\n" % e
with open(sys.argv[2], "w", encoding="utf-8") as f:
    f.write(text)
PY

echo "agy model=$MODEL exit=$CODE · log: Logs/agy/$NAME.log · trả lời cuối: Logs/agy/$NAME.last.txt"
exit $CODE
