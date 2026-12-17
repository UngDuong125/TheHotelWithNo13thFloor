# 13 — Danh sách cảnh hội thoại

> Liệt kê các cảnh có lời thoại trong game, kèm bối cảnh và nội dung chính của từng cảnh. Dùng làm đề bài khi viết thoại chi tiết. Tổng hợp từ tài liệu 02 (cốt truyện), 03 (khu vực), 04 (giải đố), 05 (vật phẩm, manh mối) và 06 (lựa chọn, ngưỡng Tin tưởng, lời nói dối của Hạnh). ID `HTxx` do tài liệu này đặt; ID khác (CH, H-L, C, T, P, Q, EV) giữ theo `00_README.md`. Nếu mâu thuẫn thì tài liệu gốc là chuẩn.
>
> **Nguyên tắc chung khi viết:** lời thoại ngắn, ẩn ý, đời thường; dùng chi tiết cụ thể (mùi khói, tiếng chuông, tiếng thang máy) thay vì từ ghê rợn. Hạnh luôn nói dối hoặc né; Bảo che giấu cho đến khi tin tưởng; Tuấn nói thật nhưng thiếu thông tin; bà Ngô che giấu và thử Châu. Không NPC nào được nói thẳng T1–T5 trước ngưỡng mở của nó.

## Ca 1 — Nhận ca (9/9)

| ID | Bối cảnh | Nhân vật | Nội dung chính | Lựa chọn / hệ quả |
|----|----------|----------|----------------|-------------------|
| HT01 | Quầy lễ tân (L02), đầu ca | Hạnh, Châu | Hạnh đón Châu, giao thẻ nhân viên (I01), dặn việc thường ngày. Bà thân thiện, **không nhắc tầng 13** | Không có lựa chọn |
| HT02 | Phòng bảo vệ (L03) | Bảo, Châu | Bảo đưa đèn pin (I03), nói ít, cảnh báo mơ hồ ("Đừng ấn nút đó") | Hỏi nhẹ nhàng +1 Tin tưởng |
| HT03 | Quầy lễ tân (L02), Q1-3 | Khách ngẫu nhiên, Châu, Hạnh liếc nhìn | Khách làm mất chìa 502, Châu đối chiếu ghi chú của khách để tìm đúng chìa (P01). Sai thì Hạnh liếc nhìn | Mở I04 khi xong P01 |
| HT04 | Bếp (L05) hoặc cạnh thang máy | Tuấn, Châu | Tuấn nhìn nút 13 nhấp nháy và thì thầm "Nó lại sáng rồi". Châu hỏi thì cậu né, run, nói ngắt quãng | Tin tưởng Tuấn +1 nếu hỏi nhẹ nhàng |
| HT05 | Hành lang tầng 5 (L10), Q1-2 | Châu (độc thoại) | Mang khăn lên 502, đèn hỏng, sửa cầu chì. Khi điện nháy, Châu thấy người áo mưa ở cuối hành lang (EV05) và tự nhủ do mệt | Độc thoại ngắn, không lựa chọn |
| HT06 | Sảnh / quầy lễ tân, cuối ca | Hạnh, Châu | Châu vừa thấy bóng áo mưa, quay lại sảnh gặp Hạnh. **CH01:** chỉ trò chuyện, hay hỏi về tầng 13. Nếu hỏi, Hạnh gạt đi "Không có tầng 13, cô mệt rồi đấy" và thoáng cứng lại | Chỉ trò chuyện: Hạnh +2, nhận I05 ca 2. Hỏi rồi xin lỗi: Hạnh +1. Hỏi, không xin lỗi: Hạnh −1. Hai nhánh hỏi đều đặt `askedHanhEarly`, không nhận I05, lấy ở L08 |

## Ca 2 — Con số bị xóa (10/9)

| ID | Bối cảnh | Nhân vật | Nội dung chính | Lựa chọn / hệ quả |
|----|----------|----------|----------------|-------------------|
| HT07 | Phòng 807 (L11), Q2-1 | Bà Ngô, Châu | Châu mang đồ ăn lên. Bà từ chối nói chuyện, nói "Tôi không muốn nhắc đến" nhưng nhìn mặt dây chuyền của Châu rất lâu | Trust bà ≥ 2 mới cho lấy I13 |
| HT08 | Hành lang tầng 2 / bếp | Hạnh, Châu | Q2-3: Châu giao hồ sơ cho Hạnh. Nếu CH01 = chỉ trò chuyện thì Hạnh đưa chìa vạn năng (I05). Nếu `askedHanhEarly` thì bà lạnh và trả lời cộc lốc | Hạnh +/−1 tùy cách nói chuyện |
| HT09 | Bếp, rồi kho lạnh (L05, L06), Q2-2 | Tuấn, Châu | Tuấn kể thang máy chạy lúc 00:13 (C18, cần Trust ≥ 4). Tuấn sợ nhưng muốn đưa Châu xuống hầm | **CH02:** đi cùng bí mật (Tuấn +2, nhận I06) / báo Hạnh (Tuấn −3, Hạnh +2, đóng đường I06) / từ chối |
| HT10 | Phòng bảo vệ (L03), sau EV06 | Bảo, Châu | CCTV hiện một hành lang không tồn tại. Bảo nhìn Châu rất lâu rồi nói về chuyện "người cũ", chưa tiết lộ gì | Trust ≥ 3: cho mượn I09, kể về Khoa. Mở tủ khóa khi Trust < 3 thì −1 |
| HT11 | Thang máy (L04), 00:13–01:13 | Châu (độc thoại) | Nút 13 sáng đỏ. Châu do dự, nhớ lại giấc mơ về nút này | **CH03:** ấn hay không ấn nút. Không ấn thì F13-A dời sang ca sau |

## Ca 3 — Những lời nói dối (11/9)

| ID | Bối cảnh | Nhân vật | Nội dung chính | Lựa chọn / hệ quả |
|----|----------|----------|----------------|-------------------|
| HT12 | Quầy lễ tân hoặc văn phòng | Hạnh, Châu | Hạnh bất ngờ ưu ái Châu: chuyển ca ngày, tăng lương, khuyên "đừng tò mò quá" | **CH05:** nhận (cờ `bribed`, Hạnh +3, Q3-4 bị khóa, nghiêng về E2) / từ chối (Hạnh −2) |
| HT13 | Phòng 807, sau khi có M04 | Bà Ngô, Châu | Bà xin lại máy ảnh và cuộn phim của con trai Tùng. Bà thử xem Châu có đáng tin không | **CH04:** đưa (bà +3, mở C17/C19, điều kiện cần cho E4/E5) / giữ lại (bà −2, mất C17/C19, E4/E5 không mở) |
| HT14 | Quầy lễ tân / kho đồ (Q3-1) | Khách ngẫu nhiên, Châu | Khách mất đồ, Châu đi tìm theo gợi ý và lần ra các mảnh ảnh bị xé (P05) | Khớp mảnh ảnh, thấy Thu Hà bế bé gái đeo mặt dây chuyền |
| HT15 | Phòng 505, Q3-2 | Châu (độc thoại) | Nước tràn từ phòng tắm, ván sàn hở. Châu nhặt nhẫn cưới (M11) và nghe một đoạn hồi ức | Nghe hồi ức di vật (1–2 câu) |
| HT16 | Phòng nồi hơi hoặc hầm (Q3-3) | Tuấn, Châu | Sửa van nồi hơi (P07). Nếu Tuấn Trust ≥ 6, cậu kể thấy Hạnh đốt hồ sơ trong lò sau ca (bổ sung T3). Nếu làm Q3-3 trước Q3-1, Tuấn biến mất (EV08) | Trust ≥ 6 mở lời kể |
| HT17 | Sảnh, văn phòng (Hạnh lộ sơ hở) | Hạnh, Châu | **Chất vấn H-L1** ("không có tầng 13") bằng C02 hoặc C21: Hạnh đổi chủ đề, tăng áp lực công việc. **Chất vấn H-L2** ("chỉ cháy nhỏ") bằng C03 + C05: Hạnh thừa nhận "có người mất tích nhưng đã bỏ đi" | Chất vấn đúng: Hạnh −2, lộ thông tin. Sai manh mối: Trust −1 |
| HT18 | Văn phòng (L13) | Hạnh, Châu | Châu thử sai két 3 lần, chuông báo reo, Hạnh xuất hiện và đuổi ra | Hạnh −2, không game over |

## Ca 4 — Quá khứ (12/9)

| ID | Bối cảnh | Nhân vật | Nội dung chính | Lựa chọn / hệ quả |
|----|----------|----------|----------------|-------------------|
| HT19 | Sân thượng (L14), Q4-1 | Bảo, Châu | Bảo đưa chìa I07 (Trust ≥ 4), lên sân thượng cùng Châu, kể về cầu thang hầm bị hàn | Nhận M10 trên sân thượng |
| HT20 | Phòng 1104 (L12), Q4-2 | Châu (độc thoại) | Phòng bỏ trống phát nhạc. Châu nhận ra giai điệu giống nhạc hộp, thấy bật lửa vàng M06 | Hồi ức di vật |
| HT21 | Phòng bảo vệ (L03), Q4-3 | Bảo, Châu | Phát băng cassette (P08). Radio nhiễu rồi có giọng Thu Hà (EV09). Châu nghe giọng mẹ lần đầu | **CH06:** nhẹ nhàng (Bảo +1) / gây áp lực bằng bằng chứng (Bảo −1, lộ C06 sớm) |
| HT22 | Phòng bảo vệ, sau băng | Bảo, Châu | Nếu Bảo Trust ≥ 7, ông thú nhận đã cứu Châu năm 2004 (**C20**), vì ông mặc cảm không cứu được người khác | Mở T5 và T3 |
| HT23 | Văn phòng hoặc sảnh | Hạnh, Châu | **Chất vấn H-L3** ("Thu Hà bỏ trốn cùng tiền") bằng C08 + C14: Hạnh cứng người, buột "Cô là con bé đó sao?" (xác nhận gián tiếp T5). **H-L4** ("tôi không có mặt đêm đó") bằng C09: Hạnh im lặng | H-L4 bác xong: Hạnh −2, flag `hanh_confronted_1`, mở thoại đối đầu ca 5 |
| HT24 | Phòng 807, đầu ca 4 | Bà Ngô, Châu | Bà rửa xong phim (C19), kể về con trai Tùng và cuộc điều tra (C17), trả lại máy ảnh cho Châu | Bà Ngô Trust tăng |
| HT25 | F13-C, các bóng người | Châu (quan sát, bóng người) | Không đối thoại hai chiều. Châu nghe lời thoại như vọng lại: Hưng ra lệnh, Hạnh đáp, Hà gọi. Châu thấy bóng mình lúc 6 tuổi | Chỉ quan sát (C16, C21, M12) |

## Ca 5 — Đêm 13 (13/9)

| ID | Bối cảnh | Nhân vật | Nội dung chính | Lựa chọn / hệ quả |
|----|----------|----------|----------------|-------------------|
| HT26 | Sảnh, đầu ca | Hạnh, Châu | Hạnh đuổi mọi người về sớm, chỉ giữ Châu trực một mình. Giọng bà ngọt hơn, nhưng mỗi câu là một lời đe dọa nhẹ | Nếu `bribed`: Hạnh thân thiện giả, các cửa văn phòng bị khóa |
| HT27 | Văn phòng, sau khi có bằng chứng | Hạnh, Châu | Đối đầu chính. Hạnh thăm dò rồi đe dọa. Nếu Châu bác ≥ 3 lời nói dối (kể cả **H-L5**, "cửa thoát hiểm vẫn mở") bằng C15, C16, Hạnh thừa nhận một phần và giao M02 nếu Châu chưa có | **CH07:** giao sổ sách và băng cho Hạnh (E2) / giữ (tiếp tục) |
| HT28 | Thang máy | Bảo, Châu | Nếu Trust ≥ 7, Bảo chờ ở thang máy, đưa đèn pin tốt hơn, nói lời cuối trước khi Châu lên tầng 13 | Giảm mất Tỉnh táo |
| HT29 | Cửa phòng 807 | Bà Ngô, Châu | Nếu Trust ≥ 6, bà đứng ở cửa 807 canh chừng. Sau P12 bà thấy tín hiệu SOS và gọi cảnh sát | Điều kiện của E4/E5 |
| HT30 | F13-D, bàn thờ 13 ô | Châu, Bảo (nếu Trust ≥ 9), thực thể (Thu Hà qua nhạc hộp) | Châu đứng trước ô thứ 13 mang tên "Minh Châu, 6 tuổi". Bảo (nếu có) đưa cô đến bàn thờ. Tiếng nhạc hộp và ánh sáng ấm của Thu Hà | **CH08:** bước vào (E1) / từ chối (E3 hoặc E4) / gọi tên mình (mở E5 nếu đủ điều kiện) |

## Hội thoại phụ thuộc điều kiện (có thể xuất hiện ở nhiều ca)

| ID | Điều kiện | Nhân vật | Nội dung chính |
|----|-----------|----------|----------------|
| HT31 | Tỉnh táo về 0 (`thrown_out_N`) | Hạnh, Châu | Khi Châu bị đẩy về sảnh, Hạnh nhận xét "Cô trông tệ lắm" và đề nghị nghỉ |
| HT32 | Nhặt di vật M01–M12 | Châu (hồi ức) | Mỗi di vật cho 1–2 câu hồi ức của chủ nhân (12 đoạn) |
| HT33 | `bribed` | Tuấn, Bảo, Châu | Tuấn và Bảo thấy Châu "đổi phe": Trust giảm, lời lẽ lạnh hơn |
| HT34 | `askedHanhEarly` | Hạnh, Châu | Hạnh nói chuyện lạnh và dè chừng hơn ở các ca sau, hay hỏi lại Châu về việc bà đi những đâu |
| HT35 | Tin tưởng đủ ngưỡng | Bảo, Tuấn, bà Ngô | Các mốc mở thông tin theo bảng Trust ở tài liệu 06 mục 2 |

## Cảnh không lời thoại (chỉ ghi chú)

- **F13-A đến F13-D:** NPC05 (người áo mưa) không nói, chỉ đứng yên rồi di chuyển.
- **NPC06 (Thu Hà):** chỉ thể hiện bằng nhạc hộp, ánh sáng ấm và giọng thì thầm.
- **Hồi tưởng 2004 (CS08) và các cảnh kết thúc (CS03–CS07):** là cutscene, lời dẫn hoặc thoại ngắn viết riêng.

## Bảng tóm tắt theo nhân vật

| Nhân vật | Các cảnh |
|----------|----------|
| Hạnh | HT01, HT06, HT08, HT12, HT17, HT18, HT23, HT26, HT27, HT31, HT34 |
| Bảo | HT02, HT10, HT19, HT21, HT22, HT28, HT30 |
| Tuấn | HT04, HT09, HT16 |
| Bà Ngô | HT07, HT13, HT24, HT29 |
| Châu (độc thoại) | HT05, HT11, HT15, HT20, HT25, HT32 |
| Khách ngẫu nhiên | HT03, HT14 |
