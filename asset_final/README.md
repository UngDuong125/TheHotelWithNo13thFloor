# asset_final

Bộ asset dùng cho Unity, gom từ asset_v01 đến asset_v05 với tên file thống nhất. Khi một đợt sau giao lại file đã có ở đợt trước (cùng đường dẫn), bản mới thay bản cũ, và script in ra danh sách các file bị thay. Folder này do script sinh ra. Đừng sửa tay trong đây, vì lần chạy sau sẽ ghi đè.

Tạo lại (chạy ở gốc repo, cần Python có Pillow, Node 18 trở lên và Chrome):

```
python tools/asset_build/build_asset_final.py
```

Khi có đợt asset mới (v06), thêm bảng đổi tên vào script rồi chạy lại. Script dừng nếu còn file nguồn chưa được đổi tên hoặc loại trừ, nếu hai file trùng tên đích, hoặc nếu một bước kiểm tra không qua.

`manifest.csv` ghi từng file: Đường dẫn mới, file nguồn, cách xử lý, kích thước.

## Cấu trúc

| Folder | Nội dung |
|---|---|
| Art/Backgrounds | Nền tranh cho cảnh bấm chọn và nền hội thoại, phần lớn 1672 x 941 |
| Art/Maps | Nền map đi 4 hướng v02 |
| Art/Characters/Portraits | Chân dung hội thoại v01 |
| Art/Characters/Sprites | Khung hoạt họa: Chau, BurnedShadow, Ghosts2004. Hình đứng, ngồi của Hạnh, Bảo, bà Ngô |
| Art/Props | Đồ vật đặt trong map, có bản hai trạng thái |
| Art/Items/Icons | Icon túi đồ 128 x 128, I01 đến I18 và M01 đến M12 |
| Art/Items/Large | Ảnh lớn để xem cận cảnh: I02, M01 đến M12 |
| Art/Clues | Manh mối: C01 đến C08, C12 đến C22, giấy Morse của M08 |
| Art/Puzzles/Pxx_Ten | Hình và `puzzle_Pxx_layout.json` của từng câu đố |
| Art/Endings | E1 đến E5: Ảnh kết thúc 1920 x 1080, đánh số theo thứ tự chiếu. `cs_intro_*`, `cs_flashback_2004_*`: Ảnh mở đầu và hồi tưởng |
| Art/UI | Nút, khung thoại, nút thang máy, icon, ô túi đồ, logo |
| Art/HUD | Nút điều khiển cảm ứng, thanh Tỉnh táo |
| Art/FX | Texture cho Particle System, 8 khung lửa |
| Art/Signs | Biển số cửa phòng |
| Audio/Music | Nhạc nền OGG và MU03 WAV, kèm `nguon_nhac.txt` |
| Audio/SFX | Hiệu ứng âm thanh WAV |
| Audio/Ambience | Tiếng nền chạy lặp |
| Audio/Voice | Ba đoạn băng ghi âm cho P08 (C09, C10, C11) |
| Data | Dữ liệu đi kèm asset: Tần số 5 nốt nhạc hộp, phụ đề 3 đoạn băng P08 |

## Quy tắc tên

- Chữ thường, nối bằng dấu gạch dưới. Giữ nguyên mã thiết kế viết hoa: L01, F13B, NPC01, I04, M01, C12, P06, E3, MU07.
- Tiền tố theo loại: `bg_`, `map_`, `portrait_`, `prop_`, `item_`, `icon_`, `clue_`, `puzzle_`, `ending_`, `ui_`, `hud_`, `fx_`, `sign_`, `mu_`, `sfx_`, `am_`, `vo_`.
- Khung hoạt họa: `<nhân vật>_<hành động>_<hướng>_<số khung>`, ví dụ `chau_walk_left_02`.
- Mỗi tên file là duy nhất trong cả bộ, để tìm bằng tên trong Unity không nhầm.

## Những gì đã xử lý so với bản gốc

- 48 UI và 4 tài liệu SVG của v01 được xuất ra PNG, vì Unity không đọc SVG nếu chưa cài gói Vector Graphics. Nút và icon nhỏ hơn 400 px được xuất gấp đôi. Logo thay Georgia bằng Cambria, vì Georgia trên Windows ghép sai chữ "Ầ".
- Bóng Cháy được dời xuống để chân cách đáy 16 px như Châu (bộ đứng yên dời 20 px, bộ tuần tra dời 31 px). Phần bị đẩy khỏi khung chỉ là khói mờ, độ đục tối đa 13/255 (khoảng 5%). Giờ cả ba bộ nhân vật dùng chung pivot.
- Icon M01 đến M12 được thu nhỏ từ ảnh lớn v01, cắt viền trong suốt, chừa lề 8 px.
- C13 được ghép từ C12 (vùng mặt dây chuyền của bé Châu) và I02. Chữ chú thích chèn trong game.
- File hình câu đố được thêm tiền tố `puzzle_Pxx_`, và layout.json đã sửa theo tên mới. Phím két P06 đặt tên theo đúng ký tự trên phím: `key_0` đến `key_9`, `key_backspace`, `key_confirm`. Bản v03 đặt `key_0.png` cho phím số 1.
- File của v05 đã chỉnh khi gắn vào game (cắt nền, lọc tiếng ù, thu nhỏ) lấy từ `asset_v05/Chinh_trong_game`.

## Ghi chú khi nhập vào Unity

Nhân vật:

- Import Sprite (2D and UI), Sprite Mode Single. Pivot (0.5, 0.0625) cho mọi khung trong Art/Characters/Sprites. Dùng chung Pixels Per Unit.
- Châu có 4 hướng, mỗi hướng 4 khung đi và 4 khung đẩy. Bóng Cháy có 6 khung đứng yên và 6 khung tuần tra. Ba bóng khách 2004 mỗi người 4 khung.
- Bóng Cháy và bóng khách chỉ vẽ một hướng ngang. Lật sprite (flipX) cho hướng còn lại.
- Chạy 6 đến 8 khung mỗi giây, rồi so bước chân với tốc độ Rigidbody2D.

Map và đồ vật:

- Map v02 có độ phân giải thấp (539 đến 627 px), lên 1080p hơi mềm. Nên upscale trước bản nộp.
- Đặt collider, điểm chuyển phòng, ma, manh mối trên các lớp riêng.
- Đồ vật hai trạng thái (tủ, cửa sập, cổng, hộp cầu chì, nến) đặt cùng điểm neo.
- Tủ có dấu cháy là tủ không được trốn ở F13-B.
- Lớp nước `fx_water_puddle` đặt dưới cửa 505.

Câu đố:

- Tọa độ trong layout.json tính bằng pixel trên khung 1920 x 1080, gốc ở góc trên trái, lấy góc trên trái của ảnh PNG.
- `initial` cho biết lớp nào hiện lúc đầu. `solution` để phía code đọc.
- P03: Dùng `face_0` đến `face_9` cho cả bốn bánh số.
- P06: Màn LED hiện sáu chữ số bằng chữ động.
- P08: Đặt các vùng thả băng theo `slot_xy`.
- P12: Đo thời gian giữ nút.
- P05: Đặt mảnh ở `xy`, khi đúng thì khóa vào `snap_xy`. Ghép đủ ba mảnh ra đúng ảnh C12.
- P04: Ô sàn 128 px, `puzzle_P04_layouts.json` có ba màn, tọa độ (cột, hàng). Lời giải ngắn nhất của cả ba màn là 14 bước. Ba thùng dùng chung một kích thước collider.
- P07: Nền vẽ sẵn đường ống, người chơi lần theo mũi tên từ BÌNH qua các van tới ỐNG CHÍNH. `route_segments` trong layout.json là tọa độ từng đoạn ống theo thứ tự mở van, dùng để vẽ dòng nước chạy khi mở đúng. Chữ có hai cách hiện: Đặt lớp `puzzle_P07_labels_vi.png` phủ lên nền, hoặc dùng `text_overlays` để TextMeshPro vẽ chữ. Chọn một trong hai.
- P08: Phát `vo_tape_C09` đến `vo_tape_C11`. Phụ đề và mốc giây nằm trong `Data/puzzle_P08_tape_transcript.json`.
- P11: Dùng `prop_wall_clock` với hai kim, pivot ở giữa.
- P13: Có 13 ô tên rời và một bảng ghép sẵn. Thứ tự theo C05.

Âm thanh:

- SFX là WAV mono 44.1 kHz. Nhạc OGG stereo 44.1 kHz. Phát nhạc qua nhóm Music của AudioMixer và bật Loop.
- Hai tiếng bước chân `sfx_step_tile_a` và `sfx_step_tile_b` phát xen kẽ.
- `sfx_wardrobe_knock` là tín hiệu báo phải trốn vào tủ.

## Không đưa vào

- README, manifest, prompts.json, index.html của từng đợt giao.
- Ảnh `preview.jpg` và `preview.png` của câu đố, chỉ dùng để tham khảo.
- Bản v03 của P07 và E3_02, đã được v04 thay.
- Các ảnh gốc đã cắt hoặc ghép thành ảnh khác, danh sách và lý do nằm trong `EXCLUDED` của script.
