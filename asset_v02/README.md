# Asset v02 • Khách sạn không có tầng 13

Bộ hình và âm thanh bổ sung cho cách chơi bốn hướng ở L10, L06, L15 và F13-A/B/C/D. Dùng cùng v01. Bản này dành cho dựng cảnh và thử nghiệm trên thiết bị.

## Nhập vào Unity

- Import PNG dạng Sprite (2D and UI), Sprite Mode Single. Mỗi khung nhân vật đã xuất riêng trên canvas 256 × 256. Với Châu và các bóng khách, đặt pivot tại (0.5, 0.0625), tương ứng đường chân cách đáy 16 px. Dùng chung PPU cho mọi hướng. Tinh chỉnh điểm chân của Bóng Cháy khi thử.
- Actors có 4 khung/hướng cho đi và đẩy của Châu. Bóng Cháy có hai chuỗi 6 khung, ba khách năm 2004 mỗi người có 4 khung. Bắt đầu ở 6–8 fps, so chân với tốc độ Rigidbody2D. Các Bóng Cháy/khách tuần tra được vẽ theo trục ngang.
- Maps là nền để lắp cảnh. Bản F13-C có sảnh, bếp và hành lang cửa thoát hiểm. Đặt đồng hồ, ma, manh mối, collider và điểm chuyển phòng trên các lớp riêng. Nền dựng thử có độ phân giải thấp hơn chuẩn 1920 × 1080 của danh mục mỹ thuật.
- Trong Props, closet_closed_scorched và closet_open_scorched chỉ tủ có dấu cháy tại F13-B. Các vật có hai trạng thái nên đặt ngay cùng điểm neo và căn lại khung bao khi đổi trạng thái.
- Trong Puzzle, P04_floor_5x4 dùng ô 128 px. P04_layouts.json chứa ba màn, tọa độ (cột, hàng) từ góc trên trái. Mỗi bước chỉ đi hoặc đẩy một ô. Ba lời giải tối thiểu đã kiểm tra là 14 bước. Dùng cùng một kích thước collider cho cả ba thùng. Khi chơi có thể dịch vùng sàn này để vừa phần trống của nền.
- P11 dùng cùng mặt đồng hồ trong Props và hai kim pivot giữa. P13 có 13 ô tách rời và một bảng ghép sẵn. Tên và thứ tự lấy từ C05 của v01.
- HUD có các nút điều khiển, ẩn, ra ngoài, tương tác, đặt lại cùng thanh Tỉnh táo. FX có texture cho Particle System và 8 khung lửa. Dùng lớp nước dưới cửa 505. Adjust alpha theo màu nền và thử trên màn hình điện thoại.
- Audio là WAV mono 44.1 kHz. Gán hai bước chân xen kẽ. Dùng tiếng gõ làm tín hiệu tìm tủ trốn. Nhạc hộp, 5 nốt, âm thang máy, người áo mưa, di vật và bảng C05 có sẵn ở v01.

## Kiểm tra khi dựng cảnh

Kiểm tra vị trí chân và tay Châu khi đẩy, đường tuần tra và khoảng trốn của Bóng Cháy, khả năng đọc dấu cháy trên tủ, độ rõ của chữ và âm lượng trên Android. Collider, prefab, Animator Controller và scene cần được gắn trong project Unity.
