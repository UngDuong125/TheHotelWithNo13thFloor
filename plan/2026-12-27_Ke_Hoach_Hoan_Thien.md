# Kế hoạch làm đủ game tới 27/12

Mục tiêu: Ngày 27/12 chơi được từ menu tới cả 5 kết thúc, đúng GDD. Sau đó chỉ còn chạy thử và làm đẹp.

Bản demo trên `dev` bỏ cách chạy luồng và cách dựng map, dựng lại theo GDD. Giữ các hệ thống: Hội thoại, túi đồ, Châu đi lại, Bóng Cháy, trốn tủ, chuyển cảnh, âm thanh. Thoại HT01 đến HT35 đã viết xong ở nhánh `docs/hoi-thoai`, dùng lại.

Không dùng `dev` nữa (giữ nhánh để xem lịch sử, đóng PR #11). Mọi PR vào thẳng `main` sau khi người kia chơi thử và duyệt. Quy tắc code, comment, git và tên biến chung nằm trong `CLAUDE.md` ở gốc repo.

## 1. Phần chung (19 đến 21/12)

Ngày 19/12, Ngọc mở PR `core/nen` vào `main`: Project Unity, asset và các hệ thống giữ lại, chép từ `dev`. Dương review và merge trong ngày. Sau đó mỗi người làm phần của mình trên nhánh `core/...`, merge xong trước tối 21/12.

| Dương | Ngọc |
|---|---|
| Chuyển thoại HT12 đến HT35 sang JSON, đổi tên biến theo `CLAUDE.md` | Dựng khách sạn mới: Phòng, hotspot, nút Quan sát |
| Sổ ca: Nhiệm vụ và ghi chú | Thang máy: Luật nút 13, chọn tầng 13 theo số lần vào |
| Bảng manh mối, sự thật T1 đến T5, Chất vấn | Tỉnh táo đủ luật GDD |
| Khung câu đố có gợi ý và Bỏ qua tạm | Lưu và tải, menu, cài đặt |
| Đồng hồ theo hành động, chuyển ca, khung hướng dẫn | Gửi yêu cầu ảnh còn thiếu |

## 2. Theo ca (22 đến 26/12)

Mỗi người làm trọn ca của mình trên nhánh `ca/<số>-...`: Phòng, gắn thoại, nhiệm vụ, câu đố, tầng 13 của ca đó.

| Ca | Người làm | Ngày | Nội dung |
|---|---|---|---|
| Ca 1 | Dương | 22 | Làm lại theo GDD, có hướng dẫn. P01, P02 |
| Ca 2 | Ngọc | 22, 23 | P03, P04. F13-A, P09 |
| Ca 3 | Ngọc | 24, 25 | P05, P06, P07. F13-B, P10 |
| Ca 4 | Dương | 23, 24 | P08. F13-C, P11 |
| Ca 5 | Dương | 25, 26 | Khách sạn, P12, xét kết thúc, màn E1 đến E5 |
| Ca 5 | Ngọc | 26 | F13-D, P13 |

Tầng 13: Vật phẩm không đặt sẵn nhìn là thấy. Phải qua ít nhất hai bước mới lấy được (tìm ra, rồi mở bằng câu đố hoặc vật phẩm), và phải dùng vào việc sau. Đầu mỗi ca, người làm gửi chuỗi bước cho người kia xem trước.

Ca sau dùng đồ của ca trước (ví dụ F13-B cần hộp diêm I18 và giai điệu từ ca 2). Chỉ cần dùng đúng tên biến trong `CLAUDE.md`, hai người không phải chờ nhau.

## 3. Ngày 27/12

Hai người chơi đủ 5 đường kết thúc theo docs/06, sửa lỗi chặn.

## 4. Review

Mỗi phần xong, người làm mở PR và gắn người kia review. Ví dụ ca 1:

Dương mở PR ca 1 → Ngọc chơi thử, góp ý trên PR → Dương sửa → Ngọc chơi lại → ổn thì merge vào `main`.

Chi tiết các bước ở `CONTRIBUTING.md` mục 3. Người review chơi thử trong vòng nửa ngày sau khi PR mở, để vòng sửa không lấn sang ca sau. Vì vậy mở PR ca ngay khi chơi được, không dồn tới cuối.

Lịch không có ngày dự phòng. Tối 24/12 mà ca 2 chưa chơi được thì cả nhóm xem lại lịch.
