# asset_v05

Đợt asset vẽ và thu thêm cho ca 2 đến ca 5. Thư mục và tên file đặt sẵn như `asset_final`.

| Thư mục | Nội dung |
|---|---|
| Art, Audio | Bản gốc của đợt này. Nguồn và giấy phép từng file ghi trong `manifest.csv` |
| Chinh_trong_game | Bản đã chỉnh khi gắn vào game: Cắt nền, lọc tiếng ù, thu nhỏ, ghép chữ. Có cả vài món nhóm tự vẽ thêm và vài file của đợt trước đã sửa |

`tools/asset_build/build_asset_final.py` lấy bản trong `Chinh_trong_game` thay cho bản gốc cùng đường dẫn. Sửa thêm asset trong game thì chép bản mới vào `Chinh_trong_game` rồi chạy lại script.

Nguồn tiếng bước chân và nhạc ghi trong `Chinh_trong_game/Audio/Music/nguon_nhac.txt`.
