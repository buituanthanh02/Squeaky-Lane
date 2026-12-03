034-e (03/12): ảnh nền bản đồ Chọn màn do AI tạo (Antigravity / Gemini, công cụ image-generator): sáu khu + đỉnh mây,
sáu mối nối vẽ liền và một dải mây trên nền xanh lá. Script chỉ cắt, tách nền, dán (không tự vẽ).
Nguồn: Logs/034-agy/v4 (khu, dinh-may) và Logs/034-agy/v4/seams (seam-1..6-out.png, cloud-band.png) → saga_1..4.png (từ ĐÁY lên),
saga_path.json (tâm đường dò theo từng hàng ảnh). Ảnh AI, dùng cho bài thực tập nội bộ; xe vẽ theo model xe của game.
Dựng lại: python tools/seam-saga-map.py export <thư mục ra> rồi chép saga_*.png, saga_path.json vào đây.
Vẽ lại một mối: python tools/seam-saga-map.py cut; tools/agy-seam.sh <số mối>.
