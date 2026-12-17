// Ca 1 — Nhận ca · Đêm 09/09/2024 · HT01–HT06
// Chuyển từ docs/Hoi_Thoai/Khach_san_khong_co_tang_13_HT01_HT06.md
//
// Quy ước:
//  - Gọi từng cảnh bằng tên knot: StartDialogue(inkFile, "ht01_v1"). Mỗi cảnh có hai phiên bản độc lập (_v1, _v2).
//  - Người nói lấy từ tag "# speaker: Tên". Dòng không có tag là lời dẫn / chỉ dẫn diễn xuất.
//  - Dòng bắt đầu bằng "// [GAME]" là điểm game phải xử lý (mở puzzle, ghi nhận sự kiện...). Ink bỏ qua chúng.
//  - Các VAR bên dưới do game đặt/đọc qua story.variablesState. DialogueRunner hiện chưa làm việc này.

VAR trust_hanh = 0
VAR trust_bao = 0
VAR trust_tuan = 0
VAR asked_hanh_early = false   // đặt ở HT06 (CH01), đọc ở HT08

VAR item_I01 = false   // Thẻ nhân viên
VAR item_I03 = false   // Đèn pin
VAR item_I04 = false   // Chìa kho đồ
VAR item_I08 = false   // Cầu chì dự phòng

-> ht01_v1

// ============================================================
// HT01 — Nhận ca. Quầy lễ tân (L02) · 22:00 · Q1-1. Không có lựa chọn.
// ============================================================

=== ht01_v1 ===
Châu đặt túi xuống cạnh chân quầy. Cô với tay định bấm chuông.
Tôi đây, tôi đây! # speaker: Hạnh
Hạnh đứng dậy từ sau quầy, tay ôm một chồng khăn.
Cô Châu phải không? # speaker: Hạnh
Dạ. Em tưởng chị đi đâu, em đứng đây một lúc rồi. # speaker: Châu
Thế thì cô phải bấm chứ. Cái chuông để làm gì? # speaker: Hạnh
Châu bật cười. Hạnh lấy một chiếc thẻ từ túi áo, đưa cho cô.
Thẻ của cô đây. Đeo bên trái nhé. # speaker: Hạnh
~ item_I01 = true
Dạ. Giờ em làm gì trước ạ? # speaker: Châu
Cô xem qua sổ khách đi. Phòng nào còn nợ tiền, tôi kẹp giấy vàng. # speaker: Hạnh
Còn mấy tờ màu hồng này? # speaker: Châu
Khách nhờ gọi dậy. Coi giờ cho kỹ, có người ra sân bay sớm đấy. # speaker: Hạnh
Châu lấy bút ghi giờ báo thức lên mu bàn tay.
Cô định để thế tới sáng à? # speaker: Hạnh
Dạ? # speaker: Châu
Hạnh kéo ngăn bên phải ra. Bên trong có cả xấp giấy ghi chú.
Viết ra giấy đi. Cô rửa tay một cái là ông ấy lỡ chuyến bay đấy. # speaker: Hạnh
// [GAME] Hoàn thành Q1-1
-> END

=== ht01_v2 ===
Hạnh đang nghe điện thoại. Bà chỉ vào chiếc ghế bên cạnh, ra hiệu cho Châu ngồi.
Dạ, năm giờ rưỡi. Bên em sẽ gọi lại cho anh. # speaker: Hạnh
Hạnh gác máy, lấy tay che dòng vừa ghi.
Cô nghe được mấy giờ không? # speaker: Hạnh
Dạ, năm rưỡi. Mà em chưa nghe số phòng. # speaker: Châu
Khá đấy. Người mới hay quên hỏi số phòng lắm. # speaker: Hạnh
Hạnh nhấc tay. Dòng chữ trong sổ ghi “504 — gọi dậy 05:30”.
Chị làm em tưởng vừa tới đã phải nghe máy. # speaker: Châu
Thì cuộc sau cô nghe. # speaker: Hạnh
Hạnh cười, đưa Châu chiếc thẻ nhân viên.
~ item_I01 = true
Đây, cô ký nhận ca vào dòng trống này. # speaker: Hạnh
Trong ca có chuyện gì em cũng ghi vào đây hả chị? # speaker: Châu
Ừ. Giờ nào, phòng nào, việc gì. Ba cái đó thôi. # speaker: Hạnh
Việc em làm xong rồi thì sao ạ? # speaker: Châu
Cũng ghi. Để người sau biết đường trả lời khách. # speaker: Hạnh
Điện thoại reo. Châu nhìn Hạnh. Bà đẩy máy về phía cô.
Dạ, lễ tân Liên Hoa xin nghe. # speaker: Châu
// [GAME] Hoàn thành Q1-1
-> END

// ============================================================
// HT02 — Phòng bảo vệ (L03) · Sau khi nhận ca
// Lựa chọn: hỏi nhẹ nhàng hoặc dừng lại. Không đặt cờ.
// ============================================================

=== ht02_v1 ===
Châu gõ nhẹ lên khung cửa. Bảo vặn nhỏ chiếc radio.
Chú Bảo ơi, chị Hạnh bảo cháu qua lấy đèn pin. # speaker: Châu
Ừ. Thử đi. # speaker: Bảo
Châu bật đèn. Vệt sáng quét qua trần nhà.
Sáng quá. Cháu cứ tưởng cái này hết pin rồi. # speaker: Châu
Mới thay chiều nay. # speaker: Bảo
Bảo gỡ cái quai đang cuốn quanh cán đèn.
Xỏ tay vào. Lỡ tuột còn cái quai giữ lại. # speaker: Bảo
~ item_I03 = true
Dạ, cháu cảm ơn chú. # speaker: Châu
Từ sảnh vọng vào một tiếng chuông thang máy.
Cháu này. # speaker: Bảo
Dạ? # speaker: Châu
Trong thang máy, có cái nút thỉnh thoảng chớp đỏ. # speaker: Bảo
Đừng ấn nút đó. # speaker: Bảo
* [Hỏi nhẹ nhàng]
    Chú chỉ giúp cháu nút nào được không ạ? Cháu sợ bấm nhầm. # speaker: Châu
    Bảo xoay núm radio một chút rồi dừng.
    Bình thường cháu có tìm cũng chẳng thấy. # speaker: Bảo
    Thế lỡ nó sáng thì sao chú? # speaker: Châu
    Ra ngoài. Đợi chuyến khác. # speaker: Bảo
    ~ trust_bao += 1
* [Chào chú Bảo]
    Dạ, cháu nhớ rồi. Cháu về quầy đây. # speaker: Châu
    Ừ. # speaker: Bảo
    Bảo vặn radio lớn trở lại.
- -> END

=== ht02_v2 ===
Bảo đưa đèn pin qua ô cửa. Châu bật thử. Đèn không sáng.
Chú ơi, hình như... # speaker: Châu
Ấn mạnh tay vào. # speaker: Bảo
Tách. Đèn bật sáng. Châu vội hạ tay.
Chết, cháu xin lỗi chú. # speaker: Châu
Bảo nheo mắt, kéo tờ báo xuống.
Còn thấy đường. Không sao. # speaker: Bảo
~ item_I03 = true
Châu định đi. Bảo nhìn màn hình camera trong thang máy.
Còn cái nút trong thang máy thì đừng có ấn. # speaker: Bảo
Nút nào ạ? # speaker: Châu
Bảo chỉ lên màn hình. Hình ảnh lấm tấm nhiễu.
Ở ngay trên cùng ấy. # speaker: Bảo
Nút lên tầng mười hai hả chú? # speaker: Châu
Không. # speaker: Bảo
* [Đợi chú nói tiếp]
    Châu cúi xuống ngang tầm màn hình, chừa chỗ cho Bảo nhìn cùng.
    Cháu nhìn chưa ra. Chú chỉ lại giúp cháu với. # speaker: Châu
    Bảo nhìn bảng nút một lúc rồi rút tay về.
    Giờ thì không có. # speaker: Bảo
    Dạ? # speaker: Châu
    Lúc nào thấy nó nháy đỏ, cháu cứ bước ra cho chú. # speaker: Bảo
    ~ trust_bao += 1
* [Thôi không hỏi nữa]
    Dạ, vậy để lúc nào đi cháu xem. # speaker: Châu
    Đừng có đứng trong đấy tìm. # speaker: Bảo
    Châu quay lại. Bảo đã giở sang trang báo khác.
- -> END

// ============================================================
// HT03 — Chìa khóa thất lạc · Quầy lễ tân (L02) · Q1-3 · P01
// Tương tác: đối chiếu ghi chú với chìa nhặt được. Chọn sai được thử lại. Không đặt cờ.
// Luồng: chạy ht03_vN -> game mở P01 -> gọi ht03_vN_sai (rồi cho thử lại) hoặc ht03_vN_dung.
// ============================================================

=== ht03_v1 ===
Một người khách dốc túi áo lên quầy. Vài đồng xu lăn ra. Châu chặn một đồng ở mép bàn.
Cảm ơn em. Nãy giờ có ai gửi lại chìa khóa phòng không? # speaker: Khách
Dạ có mấy cái. Anh cho em xin tên với số phòng ạ. # speaker: Châu
Khách đưa giấy tờ. Châu đối chiếu với sổ khách phòng 502.
Lúc xuống ăn anh còn cầm. Đứng dậy đi về thì mất. # speaker: Khách
Anh có nhớ chìa của mình trông thế nào không? # speaker: Châu
Có. Cái móc sắp tuột, vợ anh lấy chỉ buộc lại. # speaker: Khách
Châu lật tờ ghi chú kẹp trong sổ. Nét chữ ca trước ghi “Khách báo vòng móc hở. Buộc tạm bằng chỉ xanh”.
À, em thấy ghi ở đây rồi. Anh đợi em chút. # speaker: Châu
// [GAME] Mở P01 — Chọn chìa khớp với ghi chú. Sau đó gọi ht03_v1_sai hoặc ht03_v1_dung.
-> END

=== ht03_v1_sai ===
Hạnh liếc từ chiếc chìa trên tay Châu sang tờ ghi chú.
Khoan đã... để em xem lại màu chỉ. # speaker: Châu
Châu đặt chìa xuống, kéo khay lại gần.
// [GAME] Thử lại P01
-> END

=== ht03_v1_dung ===
Châu xoay vòng móc. Một đoạn chỉ xanh lộ ra dưới miếng đồng khắc số 502.
Đúng nó rồi. Em cắt hộ anh đoạn chỉ thừa được không? # speaker: Khách
Dạ, để em thay luôn cái vòng cho chắc. # speaker: Châu
Châu luồn chìa vào vòng mới rồi trả khách.
Cảm ơn em. À, lát cho anh xin thêm hai cái khăn tắm nhé. # speaker: Khách
Dạ, em mang lên phòng anh. # speaker: Châu
Khách đi khuất. Hạnh đặt chìa kho và một hộp cầu chì nhỏ lên quầy.
Khăn sạch trong kho đồ. Còn hộp này để ở quầy, phòng khi đèn hành lang lại tắt. # speaker: Hạnh
Dạ, em cất ở ngăn trên nhé chị. # speaker: Châu
~ item_I04 = true
~ item_I08 = true
// [GAME] Hoàn thành P01 / Q1-3
-> END

=== ht03_v2 ===
Một người khách bước đến, chìa tay xin cây bút Châu đang cầm.
Cho chị mượn tí. Chị vẽ cho em xem, nói khó hình dung lắm. # speaker: Khách
Dạ, chị cứ lấy ạ. # speaker: Châu
Khách vẽ một hình bầu dục lên mặt sau phiếu ăn sáng, khoét một nét chữ V ở mép.
Cái thẻ gắn chìa phòng chị bị mẻ thế này này. # speaker: Khách
Chị làm mất chìa ạ? # speaker: Châu
Ừ. Chị vừa hỏi dưới nhà hàng. Họ bảo mang hết lên đây rồi. # speaker: Khách
Châu kiểm tra giấy tờ của khách với sổ phòng 502 rồi lấy khay chìa thất lạc.
Chị cho em mượn hình này một chút nhé. # speaker: Châu
Khách ghi thêm hai chữ “gần lỗ” cạnh vết mẻ, đẩy tờ giấy sang.
// [GAME] Mở P01 — Đối chiếu hình vẽ và ghi chú của khách. Sau đó gọi ht03_v2_sai hoặc ht03_v2_dung.
-> END

=== ht03_v2_sai ===
Hạnh liếc nhìn. Châu đặt thẻ chìa lên hình vẽ, xoay cho hai lỗ móc trùng nhau.
À, vết mẻ bên này nằm tận dưới đuôi. # speaker: Châu
// [GAME] Thử lại P01
-> END

=== ht03_v2_dung ===
Đường khuyết trên thẻ trùng với nét chữ V. Châu lật mặt sau, kiểm tra số 502.
Chìa của chị đây ạ. # speaker: Châu
May quá. Chị còn chưa dám lên gõ cửa. # speaker: Khách
Dạ? # speaker: Châu
Con chị khó ngủ. Nó vừa ngủ được thì chị mới lẻn xuống ăn. # speaker: Khách
Khách cầm chìa, hạ giọng.
Lát em đem giúp chị hai cái khăn nhé. Gõ cửa khẽ thôi. # speaker: Khách
Dạ, em nhớ rồi. # speaker: Châu
Hạnh đợi khách đi rồi mở ngăn kéo cho Châu.
Chìa kho đồ đây. Khăn tắm ngăn trên, khăn mặt ngăn dưới. # speaker: Hạnh
Còn cái hộp này chị để chung với chìa kho luôn ạ? # speaker: Châu
Ừ, cầu chì dự phòng đấy. Lúc cần đỡ phải đi tìm. # speaker: Hạnh
~ item_I04 = true
~ item_I08 = true
// [GAME] Hoàn thành P01 / Q1-3
-> END

// ============================================================
// HT04 — Cạnh thang máy · Cửa thang máy tầng 2, gần bếp (L05/L04)
// Lựa chọn: hỏi nhẹ nhàng hoặc hỏi thẳng. Không đặt cờ. Ca này chưa mở C18.
// ============================================================

=== ht04_v1 ===
Cửa thang mở ở tầng hai. Châu lùi vào trong, nhường chỗ cho Tuấn đang bưng hai cốc nước.
Em lên mấy để chị bấm luôn? # speaker: Châu
Em lên ba. Cảm ơn chị. # speaker: Tuấn
Một tiếng rè ngắn. Phía trên nút 12, số 13 lóe đỏ.
Nó lại sáng rồi. (thì thầm) # speaker: Tuấn
Hai miệng cốc chạm nhau lách cách. Tuấn lùi ra ngoài.
Tuấn, nước đổ lên tay em kìa. # speaker: Châu
Dạ? À... nước nguội mà chị. # speaker: Tuấn
Châu giữ cửa. Nút 13 tắt rồi nháy thêm một lần.
* [Đỡ cốc cho Tuấn]
    Đưa chị cầm bớt một cái. # speaker: Châu
    Tuấn đưa cốc ra. Nước vẫn sóng sánh trong chiếc còn lại.
    Cái nút đó... em cũng thấy, phải không? # speaker: Châu
    Dạ. # speaker: Tuấn
    Nó hay sáng thế à? # speaker: Châu
    Em... Chị cho em xin lại cái cốc. # speaker: Tuấn
    Châu trả cốc. Tuấn dùng khuỷu tay đẩy cửa cầu thang bộ.
    Chị đi bộ với em không? # speaker: Tuấn
    Chị còn lên tận tầng năm. # speaker: Châu
    Em biết. # speaker: Tuấn
    ~ trust_tuan += 1
* [Hỏi thẳng]
    Em vừa nói “lại sáng”. Em thấy nó mấy lần rồi? # speaker: Châu
    Em có đếm đâu chị. # speaker: Tuấn
    Thế lần đầu là bao giờ? # speaker: Châu
    Em... nước này khách đang đợi. # speaker: Tuấn
    Tuấn đi nhanh về phía cầu thang bộ. Tiếng hai chiếc cốc vẫn chạm nhau sau cánh cửa.
- -> END

=== ht04_v2 ===
Châu ôm khăn bước vào thang máy. Từ cửa bếp, Tuấn chạy tới.
Chị ơi, giữ cửa em với! # speaker: Tuấn
Châu chặn cửa. Tuấn vừa kịp đặt một chân vào cabin thì khựng lại.
Sao đấy? # speaker: Châu
Một tiếng rè phát ra từ bảng nút. Số 13 nhấp nháy ngay phía trên ngón tay Châu.
Nó lại sáng rồi. (thì thầm) # speaker: Tuấn
Tuấn rụt chân. Cậu đưa tay giữ cửa từ bên ngoài.
Em có vào không? # speaker: Châu
Chị... chị ra đây chút đi. # speaker: Tuấn
* [Bước ra cùng Tuấn]
    Châu bước ra. Tuấn vẫn ghì tay vào mép cửa.
    Chị ra rồi. Em bỏ tay ra đi. # speaker: Châu
    Tuấn buông tay. Cửa khép lại.
    Hồi nãy em thấy số mấy? # speaker: Châu
    Chị thấy mấy? # speaker: Tuấn
    Mười ba. # speaker: Châu
    Tuấn gật rất khẽ.
    Chị tưởng mỗi chị thấy. # speaker: Châu
    Em cũng tưởng vậy. # speaker: Tuấn
    Chuông thang máy vang lên. Tuấn quay ngay về phía bếp.
    Em... em quên lấy đồ. # speaker: Tuấn
    ~ trust_tuan += 1
* [Hỏi ngay tại cửa]
    Cái nút số mười ba bị gì mà em sợ thế? # speaker: Châu
    Chị nói nhỏ thôi. # speaker: Tuấn
    Trong bếp có người à? # speaker: Châu
    Tuấn liếc qua vai. Cửa bếp vẫn đung đưa.
    Em... thôi, chị đi đi. # speaker: Tuấn
    Tuấn buông cửa. Châu nhìn xuống vệt mồ hôi trên mép inox.
- -> END

// ============================================================
// HT05 — Cuối hành lang tầng năm · Hành lang tầng 5, trước phòng 502 (L10) · Q1-2 · P02 · EV05
// Châu độc thoại. Người áo mưa không đáp. Không có lựa chọn.
// ============================================================

=== ht05_v1 ===
Châu gõ nhẹ hai tiếng. Cửa 502 hé ra. Một bàn tay nhận chồng khăn rồi khép cửa.
Đèn trên cửa phòng vụt tắt. Dãy đèn hành lang tắt theo.
May mà giao khăn trước rồi. # speaker: Châu
Châu rút đèn pin. Cái quai mắc vào cổ tay áo. Cô kéo nó xuống, xỏ tay qua.
Hộp cầu chì... đây rồi. # speaker: Châu
// [GAME] Dùng I03 và I08 · Giải P02
Đèn nháy sáng. Cuối hành lang có người mặc áo mưa, đứng quay mặt vào tường.
Anh ơi? (gọi khẽ) # speaker: Châu
Người đó không nhúc nhích.
Anh có cần em mở cửa phòng giúp không ạ? # speaker: Châu
Một tiếng tách. Hành lang tối đi rồi sáng hẳn. Cuối hành lang chỉ còn bức tường.
// [GAME] EV05 — Bóng người áo mưa
...Mình thức từ mấy giờ hôm qua nhỉ? # speaker: Châu
Châu tắt đèn pin. Cô đứng yên, lắng nghe.
Chắc mệt quá, nhìn nhầm thôi. # speaker: Châu
Châu đi về phía thang máy. Lần này cô không quay lưng hẳn về cuối hành lang.
// [GAME] Hoàn thành Q1-2 · Về quầy lễ tân, chuyển HT06
-> END

=== ht05_v2 ===
Cửa 502 khép lại sau khi khách nhận khăn. Châu nghe tiếng sột soạt sau lưng.
Cô quay lại. Dãy đèn ngoài hành lang tắt phụt.
Ủa... tắt hết cả dãy luôn à? # speaker: Châu
Châu bật đèn pin. Vệt sáng dừng ở hộp cầu chì cạnh cửa phòng.
Còn một cái dự phòng. # speaker: Châu
// [GAME] Dùng I03 và I08 · Giải P02
Đèn chớp hai lần. Cuối hành lang, một người mặc áo mưa đứng quay mặt vào tường.
Dạ, anh ơi? # speaker: Châu
Tiếng sột soạt lại vang lên. Châu hạ đèn pin xuống.
Anh ơi, anh có nghe em nói không ạ? # speaker: Châu
Châu nghiêng đầu, cố nhìn xem người đó đang làm gì.
Đèn chớp thêm một lần. Bức tường cuối hành lang sáng trắng. Người áo mưa đã biến mất.
// [GAME] EV05 — Bóng người áo mưa
Châu bước lùi. Tiếng sột soạt vang lên sát bên hông.
Cô cúi xuống. Vỏ nhựa đựng cầu chì thò ra khỏi túi áo. Châu bóp thử. Cùng một tiếng.
Trời ơi... cái này. # speaker: Châu
Châu vò gọn vỏ nhựa trong tay, ngước lên nhìn cuối hành lang.
Chắc mình mệt quá rồi. # speaker: Châu
// [GAME] Hoàn thành Q1-2 · Về quầy lễ tân, chuyển HT06
-> END

// ============================================================
// HT06 — Cuối ca trực đầu tiên · Quầy lễ tân (L02) · CH01 · Cuối ca 1, đêm 09/09/2024
// ============================================================

=== ht06_v1 ===
// Phiên bản 1 — Chắc em nhìn nhầm. Hạnh tạo cảm giác là một người quản lý khá dễ mến.
Châu trở lại quầy lễ tân. Hạnh đang kiểm tra sổ khách.
Phòng 502 nhận khăn rồi chứ? # speaker: Hạnh
Dạ rồi chị. Đèn ngoài hành lang em cũng sửa rồi. # speaker: Châu
Giỏi đấy. Tôi còn tưởng phải đợi bên kỹ thuật tới sáng. # speaker: Hạnh
Châu ngoái nhìn về phía thang máy.
Sao thế? Quên gì trên đó à? # speaker: Hạnh
Dạ không... Nãy có ai mặc áo mưa đi xuống đây không chị? # speaker: Châu
Không. Sao vậy? # speaker: Hạnh
Em thấy có người đứng cuối hành lang tầng năm. # speaker: Châu
Đèn sáng lại thì không thấy nữa. # speaker: Châu
Chắc khách về phòng rồi. # speaker: Hạnh
Dạ... chắc vậy. # speaker: Châu
Đêm đầu chưa quen giờ giấc, dễ hoa mắt lắm. # speaker: Hạnh
Hạnh gấp sổ lại. Bên kia sảnh vang lên tiếng chuông thang máy.
* [Chỉ trò chuyện]
    // CH01: Hạnh +2. Không đặt cờ. Nhận I05 vào ca 2.
    Bình thường ca đêm ở đây cũng ít khách vậy hả chị? # speaker: Châu
    Ừ. Cuối tuần mới đông. # speaker: Hạnh
    Vậy mà em cứ sợ ngày đầu làm không xuể. # speaker: Châu
    Cô làm được đấy. Chịu khó thế là tốt rồi. # speaker: Hạnh
    Mai tôi đưa cô chìa vạn năng. Đỡ phải chạy xuống lấy từng cái. # speaker: Hạnh
    Dạ, em cảm ơn chị. # speaker: Châu
    Thôi, về ngủ đi. Tối còn đi làm. # speaker: Hạnh
    Châu cười nhẹ, cúi đầu chào Hạnh.
    ~ trust_hanh += 2
    -> END
* [Hỏi về tầng 13]
    // CH01: đặt cờ askedHanhEarly.
    ~ asked_hanh_early = true
    À, chị Hạnh... em hỏi cái này chút được không? # speaker: Châu
    Ừ, cô hỏi đi. # speaker: Hạnh
    Khách sạn mình có tầng 13 không chị? # speaker: Châu
    Tay Hạnh khựng lại khi đang cài nắp bút.
    Sao cô hỏi thế? # speaker: Hạnh
    Lúc nãy em thấy nút số 13 trong thang máy sáng lên. # speaker: Châu
    Không có tầng 13 đâu. # speaker: Hạnh
    Hạnh cài nắp bút, đặt xuống bàn.
    Cô mệt rồi đấy. # speaker: Hạnh
    * * [Xin lỗi]
        // Hạnh +1. Không nhận I05 từ Hạnh, lấy tại L08.
        Dạ, em xin lỗi chị. Chắc em nhìn nhầm. # speaker: Châu
        Có gì đâu mà xin lỗi. # speaker: Hạnh
        Về ngủ một giấc đi. Đừng uống cà phê nữa. # speaker: Hạnh
        Dạ. Em chào chị. # speaker: Châu
        Châu quay đi. Hạnh nhìn về phía thang máy một lúc rồi mới tiếp tục kiểm sổ.
        ~ trust_hanh += 1
        -> END
    * * [Không xin lỗi]
        // Hạnh −1. Không nhận I05 từ Hạnh, lấy tại L08.
        Nhưng em đứng ngay trước bảng nút mà chị. # speaker: Châu
        ... # speaker: Hạnh
        Hay là thang máy bị lỗi ạ? # speaker: Châu
        Để tôi báo kỹ thuật. # speaker: Hạnh
        Châu vẫn đứng chờ.
        Còn việc gì nữa không? # speaker: Hạnh
        Dạ... hết rồi. # speaker: Châu
        Vậy cô về đi. # speaker: Hạnh
        Hạnh cúi xuống mở lại cuốn sổ vừa kiểm tra xong.
        ~ trust_hanh -= 1
        -> END

=== ht06_v2 ===
// Phiên bản 2 — Sổ bàn giao. Thiên về trinh thám: sự bất thường nằm trong cách Hạnh xử lý những gì Châu báo cáo.
Châu đặt đèn pin lên quầy. Hạnh đẩy cuốn sổ bàn giao về phía cô.
Ghi mấy việc trong ca vào đây giúp tôi. # speaker: Hạnh
Dạ. Ghi cả chuyện thay cầu chì luôn hả chị? # speaker: Châu
Ừ. Để mai bên kỹ thuật lên kiểm tra lại. # speaker: Hạnh
Châu viết được vài dòng rồi dừng bút.
Chị Hạnh này. # speaker: Châu
Ừ? # speaker: Hạnh
Tầng năm còn phòng nào có khách ngoài phòng 502 không chị? # speaker: Châu
Hạnh lật sổ khách.
Còn vài phòng. Có chuyện gì à? # speaker: Hạnh
Nãy em thấy một người mặc áo mưa đứng cuối hành lang. # speaker: Châu
Người ta có làm gì cô không? # speaker: Hạnh
Dạ không. Cứ đứng quay mặt vào tường thôi. # speaker: Châu
Hạnh ngẩng lên nhìn Châu.
Em gọi mấy lần mà người ta không trả lời. # speaker: Châu
Rồi sao? # speaker: Hạnh
Đèn chớp một cái. Em không thấy người đó nữa. # speaker: Châu
Chắc khách say. Ở đây thỉnh thoảng cũng có. # speaker: Hạnh
Hạnh chỉ vào cuốn sổ.
Còn gì cần bàn giao nữa không? # speaker: Hạnh
* [Chỉ trò chuyện]
    // CH01: Hạnh +2. Không đặt cờ. Nhận I05 vào ca 2.
    Dạ hết rồi. Chị xem em ghi vậy được chưa? # speaker: Châu
    Hạnh kéo cuốn sổ lại gần.
    Được rồi. Chữ dễ đọc đấy. # speaker: Hạnh
    Em sợ ghi thiếu, mai người ta lại phải gọi hỏi. # speaker: Châu
    Biết nghĩ cho người nhận ca là tốt. # speaker: Hạnh
    Hạnh ký tên vào cuối trang.
    Mai nhớ gặp tôi lấy chìa vạn năng nhé. # speaker: Hạnh
    Dạ. Em chào chị, em về. # speaker: Châu
    Ừ, đi đường cẩn thận. # speaker: Hạnh
    ~ trust_hanh += 2
    -> END
* [Hỏi về tầng 13]
    // CH01: đặt cờ askedHanhEarly.
    ~ asked_hanh_early = true
    Còn cái thang máy nữa chị. # speaker: Châu
    Nó bị kẹt à? # speaker: Hạnh
    Dạ không. Em thấy có một cái nút lúc sáng lúc tắt. # speaker: Châu
    Nút nào? # speaker: Hạnh
    Nút số 13. # speaker: Châu
    Ngòi bút của Hạnh dừng trên trang giấy. Một chấm mực nhỏ loang ra.
    Mình có tầng 13 hả chị? # speaker: Châu
    Không có. # speaker: Hạnh
    Vậy cái nút đó... # speaker: Châu
    Cô mệt rồi đấy, Châu. # speaker: Hạnh
    Hạnh lấy khăn giấy thấm vết mực.
    * * [Xin lỗi]
        // Hạnh +1. Không nhận I05 từ Hạnh, lấy tại L08.
        Dạ, em xin lỗi. Chắc tại em thức khuya quá. # speaker: Châu
        Tôi cũng từng trực đêm mà. Tôi hiểu. # speaker: Hạnh
        Vậy chuyện thang máy em có cần ghi lại không chị? # speaker: Châu
        Thôi, để tôi lo. # speaker: Hạnh
        Hạnh khép cuốn sổ.
        Về nghỉ đi em. # speaker: Hạnh
        ~ trust_hanh += 1
        -> END
    * * [Không xin lỗi]
        // Hạnh −1. Không nhận I05 từ Hạnh, lấy tại L08.
        Em nghĩ mình nên báo bên kỹ thuật kiểm tra thử. # speaker: Châu
        Ừ. # speaker: Hạnh
        Châu cúi xuống, định viết tiếp.
        Cô ghi gì đấy? # speaker: Hạnh
        Dạ, chuyện cái nút thang máy. # speaker: Châu
        Hạnh đặt tay lên trang giấy.
        Tôi nghe rồi mà. # speaker: Hạnh
        Em tưởng phải ghi lại để ca sau biết. # speaker: Châu
        Việc này tôi xử lý được. # speaker: Hạnh
        Hạnh kéo cuốn sổ về phía mình.
        Hết ca rồi. Cô về đi. # speaker: Hạnh
        Châu buông bút. Một tiếng chuông thang máy vang lên sau lưng cô.
        Hạnh vẫn nhìn Châu.
        ~ trust_hanh -= 1
        -> END
