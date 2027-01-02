# Quy tắc cho Claude trong repo TheHotelWithNo13thFloor

Áp dụng cho mọi phiên Claude làm việc trong repo, trên máy của bất kỳ thành viên nào.

## 1. Thứ tự ưu tiên

1. Đúng GDD và tài liệu thiết kế trong `docs/`. Luồng game chạy đúng, chắc, không kẹt.
2. Dễ đọc và dễ debug trong Unity.
3. Kỹ thuật đã học trong môn CSC13007.

Được dùng kỹ thuật chưa học khi cần cho mục 1. Khi dùng, ghi rõ trong mô tả PR: Dùng gì, vì sao, để nhóm giải thích được khi vấn đáp.

Nguồn thiết kế: `docs/01_GDD.md`, `03` bản đồ, `04` câu đố, `05` vật phẩm và manh mối, `06` lựa chọn và kết thúc, `07` thiết kế kỹ thuật, `08` art và UI, `12_Danh_Sach_Canh.md`. Lời thoại ở nhánh `docs/hoi-thoai`, thư mục `docs/Hoi_Thoai`. Tài liệu mâu thuẫn hoặc thiếu thì hỏi, không tự bịa.

## 2. Code Unity dễ debug

- Scene và prefab dựng bằng tay trong Editor, rồi commit lên. Không viết script sinh cả scene, vì sửa tay trong scene sẽ bị lần chạy script sau ghi đè. Script Editor chỉ dùng cho việc lặp lại trên asset, như cắt sprite hay dựng clip hoạt họa.
- Tham chiếu và số cần chỉnh để `[SerializeField]` trên Inspector, có `[Tooltip]` tiếng Việt khi tên chưa đủ rõ. Không tìm object bằng tên (`GameObject.Find`).
- Không nối logic bằng chữ hiển thị cho người chơi. Ví dụ không đổi phòng dựa vào câu thoại bắt đầu bằng "Lên tầng 5". Dùng tên sự kiện hoặc tên biến cố định.
- Mỗi script làm một việc. Script dài quá khoảng 200 dòng thì tách ra.
- Trạng thái quan trọng (ca, giờ, Tỉnh táo, đang nói chuyện hay không) phải xem được trên Inspector khi bấm Play.
- Dữ liệu sai hoặc thiếu thì `Debug.LogWarning(..., this)` để bấm vào log là nhảy tới object. Không nuốt lỗi bằng `try/catch` rỗng hay kiểm tra `null` rồi bỏ qua im lặng.
- Làm xong một việc, nói cho người dùng cách thử trong Unity: Mở scene nào, bấm gì, thấy gì là đúng.

## 3. Comment

- Viết tiếng Việt.
- Chỉ ghi điều code không tự nói được: Lý do, ràng buộc từ GDD hay từ Unity, điều kiện nằm ở file khác.
- Ghi thẳng nội dung, không trỏ số mục tài liệu (không ghi "xem docs/04").
- Không mô tả lại dòng code bên dưới. Không ghi lịch sử thay đổi.

## 4. Git

- Không tự commit, push hay mở PR. Đưa message đề xuất, chờ người dùng duyệt.
- Không thêm `Co-Authored-By` hay bất kỳ dòng ghi công AI nào vào commit và PR.
- Message commit theo `CONTRIBUTING.md`: Conventional Commits, mô tả tiếng Việt, mỗi commit một việc.
- Nhánh `dev` không dùng nữa. Phần chung làm trên nhánh `core/...`, mỗi ca một nhánh `ca/<số>-...`, tách từ `main` và gộp vào `main` qua PR. Cách review xem `CONTRIBUTING.md` mục 3.
- Mô tả PR luôn có mục "Cách chơi thử": Mở scene nào, làm theo các bước nào, thấy gì là đúng.
- Tài liệu nháp để trong `nhap/`, không commit.

## 5. Tên biến chung

Mọi trạng thái game nằm trong `DialogueVariables`, nên lưu game tự lưu được. Tên viết thường, nối bằng `_`.

| Nhóm | Tên | Giá trị |
|---|---|---|
| Tiến trình | `night` | Ca 1 đến 5 |
| | `shift_minutes` | 0 là 22:00, 480 là 06:00 |
| | `floor` | Tầng đang đứng, 1 đến 13. Tầng hầm là -1 |
| | `basement_by_hatch` | 1 khi xuống hầm bằng cửa sập kho lạnh, 0 khi đi thang máy |
| | `f13_enter_count` | Số lần đã vào tầng 13. Vào lại F13-A vì chưa lấy máy ảnh M04 thì không cộng |
| | `f13_entered_tonight` | 1 nếu ca này đã vào |
| | `f13_exit_minute` | Phút của ca khi rời tầng 13, tính lúc vừa vào |
| | `f13_called` | Số của ca gần nhất đã báo "00:13, có tiếng thang máy" |
| | `f13_refused_night` | Ca gần nhất mà Châu chọn không ấn nút 13, nút tắt tới hết ca đó |
| Tin tưởng | `trust_hanh`, `trust_bao`, `trust_tuan`, `trust_ngo` | 0 đến 10 |
| Vật phẩm, di vật | `item_I01` đến `item_I18`, `item_M01` đến `item_M12` | 1 khi có |
| Manh mối | `clue_C01` đến `clue_C22` | 1 khi có |
| Sự thật | `truth_T1` đến `truth_T5` | 1 khi đã xác nhận |
| Nhiệm vụ | `q<ca>_<số>_done`, ví dụ `q2_1_done` | 1 khi xong |
| | `carry_q<ca>_<số>`, ví dụ `carry_q1_2` | Ca gần nhất mà việc chưa xong này được dồn sang |
| | `log_shown_night` | Ca gần nhất mà Sổ ca đã tự mở lúc đầu ca |
| | `log_seen_q<ca>_<số>`, `log_seen_note_<thứ tự>` | Trạng thái của dòng đó lúc mở Sổ ca lần gần nhất: 0 chưa xem, 1 đã xem, 2 đã xem lúc xong, 3 đã xem lúc bị khóa |
| | `reported_<ca>`, ví dụ `reported_2` | 1 khi đã xong việc và bấm chuông báo Hạnh, từ ca 2 phải có mới ký sổ được |
| | `late_<ca>` | 1 nếu ca đó hết giờ mà còn việc có dấu sao |
| | `q2_1_tray`, `q2_3_file` | 1 khi đã cầm khay cháo, tập hồ sơ |
| | `q2_2_help` | 1 khi Tuấn đã nhờ kiểm hàng, 2 khi kiểm xong |
| | `q3_4_file` | 1 khi đã lấy tập hồ sơ ở văn phòng cho Hạnh |
| Câu đố | `p01_done` đến `p13_done` | 1 khi xong |
| | `p04_layout` | Bố cục thùng của P04, 1 đến 3, 0 là chưa mở câu đố |
| Lựa chọn | `ch01` đến `ch08` | Số thứ tự lựa chọn, 0 là chưa chọn |
| Chất vấn Hạnh | `lie_hl1` đến `lie_hl5` | 1 khi đã vạch ra lời nói dối đó |
| | `lies_refuted` | Số lời nói dối đã vạch ra |
| Cờ | `asked_hanh_early`, `bribed`, `give_evidence`, `ngo_helped`, `sanity_zero_d` | 1 khi đúng |
| | `thrown_out_<ca>` | 1 khi bị đẩy khỏi tầng 13 ở ca đó |
| | `flashlight_upgraded` | 1 khi ông Bảo đã đưa đèn pin tốt hơn |
| | `ev01_done` | 1 khi thang máy đã tự chạy ở sảnh trong ca 1 |
| | `ev03_night` | Ca gần nhất đã nghe trọn tiếng nhạc hộp văng vẳng |
| | `ev07_night` | Ca mà người chơi đã thấy đồng hồ sảnh nhích khỏi 00:13 |
| | `ev08_seen` | 1 khi Châu xuống sửa van một mình vì Tuấn vắng mặt |
| | `tut_<id>`, ví dụ `tut_observe` | 1 khi người chơi đã làm theo bước hướng dẫn đó |
| | `ht31_night` | Ca gần nhất đã nói đoạn tỉnh dậy ở sảnh |
| | `gave_M08_bao`, `gave_C06_bao` | 1 khi đã kể với ông Bảo về chiếc còi, cuốn nhật ký |
| | `altar_score` | Số di vật đặt đúng ở P13 |
| | `altar_<mã di vật>`, ví dụ `altar_M01` | 1 khi di vật đó đã nằm đúng ô trên bàn thờ. `item_M01` vẫn giữ là 1 |
| | `bao_follows` | 1 khi ông Bảo đi cùng Châu lên tầng 13 thật |
| Hotspot | `hs_<id>`, ví dụ `hs_L02_drawer` | 0 chưa thấy, 1 đã thấy, 2 đã dùng |
| Cửa | `open_<phòng>`, ví dụ `open_L08` | 1 khi đã kéo chìa vào mở khóa. `open_L06_hatch`: Cửa sập trong kho lạnh. `open_L13_cabinet`: Tủ hồ sơ trong văn phòng |

Thêm biến mới thì thêm vào bảng này trong cùng PR.
