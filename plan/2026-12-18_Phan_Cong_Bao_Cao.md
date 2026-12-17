# Phân công tới buổi báo cáo 18/12

Demo cần có ngày 18/12:

1. Sảnh L02: Nhận ca với Hạnh (không có lựa chọn). Bảo đưa đèn pin, icon hiện trong túi đồ. Cuối ca quay lại nói chuyện với Hạnh, chọn CH01 (chỉ trò chuyện, hoặc hỏi về tầng 13 rồi xin lỗi/không xin lỗi).
2. Thang máy: Bấm nút 13.
3. Tầng 13-B: Châu đi 4 hướng, Bóng Cháy đi tuần, chạm thì mất Tỉnh táo, trốn tủ, Tỉnh táo về 0 thì về sảnh.

## Ai làm gì

| | Dương | Ngọc |
|---|---|---|
| Tới 18/12 | Thoại mẫu Hạnh và Bảo (ink); hộp thoại có lựa chọn, đổi tin tưởng; túi đồ | Project Unity và khung chung; Châu đi lại; chuyển cảnh; thang máy; Bóng Cháy, Tỉnh táo, trốn tủ |
| Nếu kịp | P01, đồng hồ ca | P10, âm thanh, lưu game |
| Cả dự án | Thoại, hội thoại, túi đồ, manh mối, nhiệm vụ, đồng hồ ca, kết thúc; P01, P02, P03, P05, P06, P08, P12 | Khung chung, cảnh, di chuyển, thang máy, tầng 13, Tỉnh táo, lưu game, âm thanh; P04, P07, P09, P10, P11, P13 |

## Lịch

| Ngày | Dương | Ngọc |
|---|---|---|
| Thứ Bảy 12/12 | Review, merge PR #1; viết thoại mẫu | Dựng project Unity, push lên `dev` |
| Chủ nhật 13/12 | Cùng chốt tên event, cờ, cách ink gọi ra game (30 phút); làm hộp thoại | Cùng chốt (30 phút); Châu đi lại trên map F13-B |
| Thứ Hai 14/12 | Hộp thoại chạy được thoại mẫu | Bóng Cháy, Tỉnh táo |
| Thứ Ba 15/12 | Lựa chọn, tin tưởng, túi đồ | Trốn tủ, chuyển cảnh, thang máy |
| Thứ Tư 16/12 | Ghép vào L02 | Ghép L02, thang máy, F13-B |
| Thứ Năm 17/12 | Chơi thử, sửa lỗi, merge hết PR vào `dev`; review và merge PR `dev` → `main` | Chơi thử, sửa lỗi, quay video dự phòng; mở PR `dev` → `main` để `main` là bản demo |
| Thứ Sáu 18/12 | Báo cáo: Show code, git, demo phần mình | Báo cáo: Show code, git, demo phần mình |

Buổi báo cáo xem code và git, không cần slide. Vì vậy mỗi người commit trên nhánh `feature/...` của mình và gộp vào `dev` qua PR, để lịch sử git thấy rõ ai làm phần nào.

## Chỗ phụ thuộc nhau

- Ngọc chờ Dương merge PR #1 (asset) mới dựng project được. Đây là chỗ chặn duy nhất, cần xong hôm nay.
- Dương chờ project Unity của Ngọc. Trong lúc chờ thì viết thoại, chạy thử ink ở project riêng.
- Từ 13/12 tới 15/12 hai bên không chờ nhau: Ngọc gọi hộp thoại qua bản giả, Dương mở thoại bằng nút trong scene thử của mình. Tới 16/12 mới ghép thật.
- Mỗi scene chỉ một người sửa: Ngọc giữ L02, thang máy, F13-B. Dương giữ scene UI (hộp thoại, túi đồ).
