# Khách sạn không có tầng 13 · Asset bổ sung v03

Music gồm ba bản menu, sảnh, tầng 13 và năm biến thể kết thúc. Đọc Nguon_nhac.txt để ghi nguồn. Import OGG bằng AudioClip, phát qua kênh Music. V01 cung cấp năm nốt riêng cho câu đố nhạc hộp.

Items có 18 icon 128 × 128. I02 dùng hình v01, I17 dùng hình v02. I13–I15 thu nhỏ từ ba mảnh P05. Clues chứa ảnh C12 nguyên vẹn.

Endings có 12 khung theo thứ tự trong từng thư mục E1–E5. Kích thước xuất 1920 × 1080. Hình minh họa được tạo bằng AI và căn khung cho màn ngang.

Puzzle có tám thư mục. Mỗi thư mục gồm background.png, sprite tương tác, preview.jpg và layout.json. Canvas 1920 × 1080, tọa độ tính theo pixel từ góc trên trái. initial thể hiện lớp hiển thị ban đầu. Đọc solution từ phía logic. Với P03 dùng face_0 đến face_9 cho cả bốn bánh. P06 dùng chữ động cho sáu chữ số trên màn LED. P08 đặt các vùng thả theo slot_xy. P12 đo thời gian giữ nút. Với P05, đặt từng mảnh ở xy, khi đúng thì khóa vào snap_xy. Các tọa độ này dùng góc trên trái của ảnh PNG đã cắt. Ảnh ghép khôi phục đúng C12.

Các tệp là đầu vào cho Unity. Gắn xử lý kéo thả, nhập số, phát âm thanh và chuyển trạng thái trong scene của nhóm.
