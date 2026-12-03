# tools/

Gần như mọi script ở đây **chỉ chạy một lần** để dựng ảnh, âm thanh hoặc dữ liệu đã nằm sẵn trong `Assets/`. Game không gọi chúng lúc chạy. Giữ lại để biết tài nguyên được làm ra thế nào và dựng lại khi cần.

- `make-*.py`, `stitch-saga-map.py`, `seam-saga-map.py`: dựng ảnh, nhạc, tiếng.
- `levelgen/`: sinh và kiểm màn chơi.
- `agy-*.sh`, `codex-run.sh`: giao việc cho Antigravity / Codex (dùng lại được).

Công cụ Editor chạy một lần (dựng xe tải đồ chơi, dán mắt, viền xe) ở `Assets/_Project/Scripts/Editor/OneOff/`.
