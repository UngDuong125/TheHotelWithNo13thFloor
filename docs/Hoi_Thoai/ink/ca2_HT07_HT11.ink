// Ca 2 — Con số bị xóa · Đêm 10/09/2024 · HT07–HT11
// Chuyển từ docs/Hoi_Thoai/Khach_san_khong_co_tang_13_HT07_HT11.md
//
// Quy ước giống ca1_HT01_HT06.ink:
//  - Gọi từng cảnh bằng tên knot: StartDialogue(inkFile, "ht08_v1"). Mỗi cảnh có hai phiên bản độc lập (_v1, _v2).
//  - Người nói lấy từ tag "# speaker: Tên". Dòng không có tag là lời dẫn / chỉ dẫn diễn xuất.
//  - Dòng bắt đầu bằng "// [GAME]" là điểm game phải xử lý. Ink bỏ qua chúng.
//  - Game phải đặt trust_*, asked_hanh_early... trước khi chạy cảnh, vì điều kiện rẽ nhánh đọc từ các biến này.
//    Nếu chạy hai file ink riêng thì phải chép giá trị biến sang story của file kia.

VAR trust_hanh = 0
VAR trust_bao = 0
VAR trust_tuan = 0
VAR asked_hanh_early = false   // đặt ở HT06 (CH01)

VAR item_I05 = false   // Chìa vạn năng
VAR item_I06 = false   // Chìa xuống hầm (từ Tuấn)
VAR item_I09 = false   // Máy cassette
VAR has_C18 = false    // Thang máy chạy lúc 00:13
VAR has_M08 = false    // Còi
VAR has_C06 = false    // Nhật ký Khoa
VAR ch03_pressed = false

-> ht07_v1

// ============================================================
// HT07 — Phòng 807 · Trước cửa phòng 807, tầng 8 (L11) · Q2-1
// Không có lựa chọn. Giữ nguyên điểm tin tưởng và các cờ hiện có.
// ============================================================

=== ht07_v1 ===
// Phiên bản 1 — Bà ký rồi ạ
Châu gõ cửa. Tiếng tivi trong phòng nhỏ dần.
Bà ơi, cháu mang cháo lên ạ. # speaker: Châu
Tiếng xích cửa trượt khỏi rãnh. Bà Ngô hé cửa.
Có bỏ hành không đấy? # speaker: Bà Ngô
Dạ không. Cháu có nhắc bếp rồi. # speaker: Châu
Ừ, hôm qua họ quên. # speaker: Bà Ngô
Bà Ngô ký vào phiếu. Châu cúi xuống đặt khay lên chiếc bàn cạnh cửa.
Mặt dây chuyền tuột khỏi cổ áo, khẽ chạm vào vành bát.
Cô... # speaker: Bà Ngô
Dạ? # speaker: Châu
Trên tivi, một đoạn quảng cáo kết thúc. Bà Ngô vẫn nhìn mặt dây chuyền.
Bà ơi? # speaker: Châu
Cái này cô đeo lâu chưa? # speaker: Bà Ngô
Dạ, từ hồi cháu còn bé. # speaker: Châu
Bà Ngô đưa mắt lên nhìn mặt Châu.
Bà từng thấy cái giống vậy rồi ạ? # speaker: Châu
Tôi không muốn nhắc đến chuyện ấy. # speaker: Bà Ngô
Dạ... cháu xin lỗi. # speaker: Châu
Bà Ngô cúi xuống, cầm bút.
Ký ở đâu hả cô? # speaker: Bà Ngô
Bà ký rồi ạ. # speaker: Châu
Bà Ngô nhìn chữ ký của mình. Bà đậy nắp bút, trả lại cho Châu.
Ừ. Cảm ơn cô. # speaker: Bà Ngô
Cửa khép lại. Tiếng tivi vẫn nhỏ như lúc Châu mới gõ cửa.
// [GAME] Hoàn thành Q2-1
-> END

=== ht07_v2 ===
// Phiên bản 2 — Cái thìa
Châu gõ cửa phòng 807. Bên trong có tiếng kéo ghế.
Cháu mang cháo lên cho bà đây ạ. # speaker: Châu
Cô để trên xe ngoài cửa giúp tôi. # speaker: Bà Ngô
Dạ. Bà lấy sớm cho nóng nhé. # speaker: Châu
Châu đặt khay xuống xe đẩy. Cửa phòng hé mở khi cô vừa quay đi.
Cô ơi, thiếu cái thìa. # speaker: Bà Ngô
Dạ? Để cháu xem. # speaker: Châu
Châu cúi xuống lật khăn ăn. Mặt dây chuyền trượt ra ngoài cổ áo.
Đây ạ. Họ gói trong khăn, cháu quên dặn bà. # speaker: Châu
Châu đưa thìa ra. Bà Ngô nhìn mặt dây chuyền, tay vẫn giữ nắm cửa.
Bà ơi, thìa của bà này. # speaker: Châu
Cô đứng yên một chút. # speaker: Bà Ngô
Mặt dây chuyền đung đưa rồi dừng hẳn. Bà Ngô vẫn nhìn.
Bà muốn xem cái này ạ? # speaker: Châu
Châu đưa tay ra sau gáy tìm móc khóa.
Thôi, cứ đeo đi. # speaker: Bà Ngô
Bà nhận ra nó à? # speaker: Châu
Bà Ngô buông nắm cửa, nhận lấy cái thìa.
Tôi không muốn nhắc đến chuyện đó nữa. # speaker: Bà Ngô
Dạ. Vậy cháu xin phép. # speaker: Châu
Châu đi được vài bước.
Cô ơi. # speaker: Bà Ngô
Dạ, bà thiếu gì nữa ạ? # speaker: Châu
Tối mai cũng cô mang lên à? # speaker: Bà Ngô
Dạ, nếu bà muốn thì mai cháu mang lên. # speaker: Châu
Ừ. Vẫn giờ này nhé. # speaker: Bà Ngô
// [GAME] Hoàn thành Q2-1
-> END

// ============================================================
// HT08 — Giao hồ sơ · Hành lang tầng 2, cạnh bếp · Q2-3 · Hạnh, Châu
// Đọc kết quả CH01 ở HT06 qua asked_hanh_early. Điểm ở HT08 không thay đổi việc giao I05.
// ============================================================

=== ht08_v1 ===
// Phiên bản 1 — Ký nhận
Hạnh đứng bên cửa sổ, kẹp điện thoại giữa vai và má. Châu ôm tập hồ sơ chờ bên cạnh.
Ừ, mai giao trước bảy giờ nhé. Bếp người ta còn phải nấu. # speaker: Hạnh
Hạnh cúp máy. Châu đưa hồ sơ bằng hai tay.
Hồ sơ chị cần đây ạ. Chị ký giúp em vào sổ giao nhận nhé. # speaker: Châu
{ asked_hanh_early:
    // Không nhận I05 từ Hạnh. Có thể lấy tại L08.
    Hạnh ký tên rồi trả sổ. Châu vẫn chìa tay giữ mép bìa.
    Chị ơi, hình như mình ký nhầm ô rồi ạ. # speaker: Châu
    Đâu? # speaker: Hạnh
    Ô bên cạnh ạ. Chị vừa ký vào bên giao. # speaker: Châu
    Hạnh gạch ngang chữ ký, ký lại vào ô bên cạnh.
    Xong chưa? # speaker: Hạnh
    Dạ rồi. # speaker: Châu
- else:
    // CH01 chỉ trò chuyện: nhận I05.
    Cô cầm cả sổ lên đấy à? # speaker: Hạnh
    Dạ. Chứ lần nào thiếu chữ ký em lại phải chạy đi tìm chị. # speaker: Châu
    Mới hai hôm mà cô đã biết tôi khó tìm rồi đấy. # speaker: Hạnh
    Hạnh ký tên. Bà đặt một chiếc chìa vào giữa hai trang rồi trả sổ cho Châu.
    Chị ơi, chìa của chị này. # speaker: Châu
    Của cô đấy. Chìa vạn năng tôi hứa hôm qua. # speaker: Hạnh
    À, em cảm ơn chị. # speaker: Châu
    ~ item_I05 = true
}
Hạnh lật tập hồ sơ đến trang cuối.
Phiếu giao hàng sáng nay đâu cô? # speaker: Hạnh
* [Tìm giúp Hạnh]
    Dạ, chị để em lấy. Tờ đó nhỏ, hay lọt vào trong bìa. # speaker: Châu
    Châu luồn tay vào nếp gấp, kéo ra một tờ phiếu màu hồng.
    Đây rồi. Cô kẹp nó lên đầu giúp tôi nhé. # speaker: Hạnh
    Dạ. # speaker: Châu
    ~ trust_hanh += 1
* [Nhắc Hạnh kiểm tra lại]
    Em có kẹp trong bìa. Chị xem kỹ lại giúp em, em còn phải xuống quầy. # speaker: Châu
    Hạnh nhấc mép bìa. Tờ phiếu trượt xuống tay bà.
    Thấy rồi. Lần sau kẹp ra chỗ nào người ta thấy được ấy. # speaker: Hạnh
    ~ trust_hanh -= 1
- // [GAME] Hoàn thành Q2-3
-> END

=== ht08_v2 ===
// Phiên bản 2 — Đã xử lý
Châu đưa tập hồ sơ cho Hạnh. Một góc phiếu màu xanh thò ra khỏi bìa.
Chị ơi, tờ báo sửa đèn tầng năm có hai liên. Em giữ lại liên nào ạ? # speaker: Châu
Liên xanh. Cô ghi “đã xử lý” rồi kẹp vào sổ trực. # speaker: Hạnh
Dạ, để em ghi luôn. # speaker: Châu
Châu tì tập hồ sơ lên bậu cửa. Hạnh nhìn dòng chữ cô vừa viết.
{ asked_hanh_early:
    // Không nhận I05 từ Hạnh. Có thể lấy tại L08.
    Tiện đây, chuyện thang máy hôm qua... bên kỹ thuật có xuống xem chưa chị? # speaker: Châu
    Cô có phiếu báo hỏng à? # speaker: Hạnh
    Dạ không. Hôm qua em có nói với chị rồi. # speaker: Châu
    Thế thì để tôi lo. # speaker: Hạnh
    Hạnh rút liên xanh, đặt lên trên cuốn sổ của Châu.
    Cô giữ tờ này thôi. # speaker: Hạnh
- else:
    // CH01 chỉ trò chuyện: nhận I05.
    Cô còn nhớ thay cầu chì lúc mấy giờ cơ à? # speaker: Hạnh
    Dạ, em có nhìn điện thoại. Đồng hồ dưới sảnh đứng rồi chị. # speaker: Châu
    Ừ, thay pin mấy lần rồi. Cứ được vài hôm. # speaker: Hạnh
    Hạnh tháo một chiếc chìa khỏi chùm chìa bên hông.
    Suýt nữa tôi quên. Chìa vạn năng của cô đây. # speaker: Hạnh
    Em ký nhận ở đâu chị? # speaker: Châu
    Đưa sổ đây, tôi chỉ cho. # speaker: Hạnh
    ~ item_I05 = true
}
Sáng mai cô ở lại đợi bên kỹ thuật một lát nhé. # speaker: Hạnh
Dạ, khoảng mấy giờ họ tới chị? # speaker: Châu
Chắc bảy giờ. Cũng có khi trễ hơn. # speaker: Hạnh
* [Thu xếp bàn giao]
    Dạ. Chị cho em số bên đó nhé, gần hết ca em gọi hỏi trước. # speaker: Châu
    Ừ. Có gì bảo họ gọi thẳng cho tôi. # speaker: Hạnh
    ~ trust_hanh += 1
* [Giữ đúng giờ tan ca]
    Sáu giờ em về rồi chị. Phần đó chị nhờ ca sáng giúp em. # speaker: Châu
    Hạnh vuốt phẳng góc tờ phiếu bị quăn.
    Ừ. Sáu giờ thì cô cứ về. # speaker: Hạnh
    ~ trust_hanh -= 1
- // [GAME] Hoàn thành Q2-3
-> END

// ============================================================
// HT09 — Tiếng động trong kho lạnh · Bếp và kho lạnh (L05–L06) · Q2-2 · CH02 · Tuấn, Châu
// Kiểm tra trust_tuan khi vào cảnh. Dưới 2: chỉ đoạn ở bếp rồi dừng. Từ 2: Tuấn dẫn Châu vào kho.
// Từ 4: thêm đoạn C18. Không lặp lại CH02 khi quay lại kho.
// ============================================================

=== ht09_v1 ===
// Phiên bản 1 — Nghe dưới chân
Tuấn đang quỳ cạnh tủ inox, áp một tai vào cánh tủ. Châu đẩy cửa bếp.
Rơi gì dưới đấy à? Chị có đèn pin này. # speaker: Châu
Suỵt. Chị đứng yên giùm em chút. # speaker: Tuấn
Một tiếng kéo lê, rồi hai tiếng cộc sát nhau. Thìa trong ống đũa rung khẽ.
Trong kho lạnh hả? # speaker: Châu
Em cũng tưởng thế. # speaker: Tuấn
{ trust_tuan < 2:
    Em mở cho chị vào xem thử được không? # speaker: Châu
    Kho này em đứng tên nhận ca. Để em kiểm lại đã. # speaker: Tuấn
    Tuấn đứng lên, kéo ống đũa ra xa mép tủ.
    // [GAME] Tạm dừng HT09. Chưa mở CH02. Có thể quay lại khi trust_tuan >= 2.
    -> END
}
Tuấn mở cửa kho lạnh. Cậu ngồi xổm xuống, đặt lòng bàn tay lên nền gạch.
Chị thử đi. # speaker: Tuấn
Châu làm theo. Hai tiếng cộc dội lên dưới bàn tay.
Ở dưới này là hầm à? # speaker: Châu
Dạ. Bữa trước em xuống lấy đồ, đứng dưới đấy nghe rõ lắm. # speaker: Tuấn
Nghe gì? # speaker: Châu
Tiếng thang máy chạy. Xong tới tiếng kéo này. # speaker: Tuấn
{ trust_tuan >= 4:
    // Mở C18 — Thang máy chạy lúc 00:13
    ~ has_C18 = true
    Em nhớ lúc đó mấy giờ không? # speaker: Châu
    Mười hai giờ mười ba đêm. Lần nào em nghe cũng đúng giờ đó. # speaker: Tuấn
    Sao em nhớ kỹ vậy? # speaker: Châu
    Mẹ em gọi. Em phải chờ thang chạy qua mới nghe được mẹ nói gì. # speaker: Tuấn
    Tuấn mở lịch sử cuộc gọi. Hai cuộc gọi cách nhau một ngày, cùng hiện 00:13.
}
Tuấn lau tay lên tạp dề. Cậu nhìn ra cửa bếp.
Chị xuống hầm với em một chuyến được không? # speaker: Tuấn
Sao em không nhờ người trong bếp? # speaker: Châu
Em nhờ rồi. Giờ cứ thấy em là mấy ổng gõ vào bàn. # speaker: Tuấn
Hai tiếng cộc lại vang lên. Tuấn không cười.
Chị đừng nói với chị Hạnh là em rủ nhé. # speaker: Tuấn
* [Đi cùng, giữ kín]
    // CH02-A: Tuấn +2. Nhận I06 từ Tuấn.
    Ừ. Chị đi với em. Chuyện này để hai đứa mình xem trước. # speaker: Châu
    Tuấn đặt chìa xuống hầm vào tay Châu.
    Chị cầm đi. Tay em lạnh quá, nãy giờ tra chìa không được. # speaker: Tuấn
    Để chị mở. Em cầm đèn cho chị nhé. # speaker: Châu
    ~ trust_tuan += 2
    ~ item_I06 = true
* [Báo Hạnh]
    // CH02-B: Tuấn −3, Hạnh +2. Không nhận I06 từ Tuấn, vẫn lấy được qua P04.
    Chị phải báo quản lý trước. Lỡ dưới đó có người bị kẹt thì sao? # speaker: Châu
    Chị báo có tiếng động thôi được không? # speaker: Tuấn
    Châu gọi điện. Tuấn đứng sát bên, hai tay nắm chặt mép tạp dề.
    Chị Hạnh ạ, Tuấn vừa rủ em xuống hầm kiểm tra tiếng động dưới kho lạnh. # speaker: Châu
    Tuấn buông tạp dề, quay ra bếp.
    Chị nhớ khép cửa kho giùm em. # speaker: Tuấn
    ~ trust_tuan -= 3
    ~ trust_hanh += 2
* [Từ chối]
    // CH02-C: không đổi điểm. Không nhận I06 từ Tuấn.
    Chị xin lỗi. Xuống dưới đó giờ này thì chị cũng sợ. # speaker: Châu
    Tuấn nhìn hai bàn tay đã đỏ ửng vì lạnh.
    Vậy chị đứng đây với em thêm chút được không? # speaker: Tuấn
    Ừ. Kéo cửa hé ra một chút cho đỡ lạnh. # speaker: Châu
- // [GAME] Kết thúc HT09. Xem ghi chú P04 ở cuối cảnh.
-> END

=== ht09_v2 ===
// Phiên bản 2 — Đoạn ghi âm
Tuấn đưa một bên tai nghe cho Châu. Từ điện thoại phát ra tiếng quạt, tiếng nước chảy, rồi một tiếng rít dài.
Tiếng gì giống kéo chân bàn vậy? # speaker: Châu
Chị cũng nghe ra tiếng kéo hả? # speaker: Tuấn
Ừ. Mở lại đoạn cuối cho chị nghe thử. # speaker: Châu
Tuấn cầm điện thoại lên. Tiếng rít lại vang lên.
Đấy. Ngay chỗ đấy. # speaker: Châu
Em đã bấm phát đâu. # speaker: Tuấn
Cả hai nhìn về phía cửa kho lạnh.
{ trust_tuan < 2:
    Cho chị mượn điện thoại mang vào kho nghe thử được không? # speaker: Châu
    Tuấn quấn dây tai nghe quanh điện thoại.
    Thôi chị. Em còn phải kiểm hàng. Để lát nữa nhé. # speaker: Tuấn
    // [GAME] Tạm dừng HT09. Chưa mở CH02. Có thể quay lại khi trust_tuan >= 2.
    -> END
}
Tuấn kéo cửa kho. Châu bước vào trước. Cậu chèn chân giữ cửa hé mở.
Em thu ở chỗ nào? # speaker: Châu
Ngay chỗ chị đứng. Em kê điện thoại trên thùng cá. # speaker: Tuấn
Châu cúi xuống, ghé tai sát mặt thùng.
Đầu kia có ai kéo hàng không? # speaker: Châu
Bên kia là tường ngoài rồi chị. # speaker: Tuấn
Vậy còn bên dưới? # speaker: Châu
Dưới hầm. Em đang định nhờ chị xuống cùng. # speaker: Tuấn
{ trust_tuan >= 4:
    // Mở C18 — Thang máy chạy lúc 00:13
    ~ has_C18 = true
    Chị nghe từ đầu đi. Để ý tiếng chuông ấy. # speaker: Tuấn
    Một tiếng chuông ngắn. Tiếng thang máy chạy át cả tiếng quạt.
    Em thu lúc mấy giờ? # speaker: Châu
    Mười hai giờ mười ba đêm. Đêm nào thang cũng chạy giờ đó. # speaker: Tuấn
    Em ngồi đây canh à? # speaker: Châu
    Dạ. Mấy hôm đầu em còn bấm giờ xem nó chạy bao lâu. # speaker: Tuấn
    Bao lâu? # speaker: Châu
    Em chịu. Lần nào em cũng chạy ra ngoài trước. # speaker: Tuấn
}
Tuấn đổi chân giữ cửa. Mũi giày cậu run nhẹ.
Muốn chị xuống cùng sao không nói từ đầu? # speaker: Châu
Em sợ chị cũng bảo tại cái quạt. # speaker: Tuấn
Ai bảo em thế? # speaker: Châu
Chị Hạnh. Chị đừng nói với chị ấy là em còn thu nữa nhé. # speaker: Tuấn
* [Đi cùng, giữ kín]
    // CH02-A: Tuấn +2. Nhận I06 từ Tuấn.
    Ừ. Cất điện thoại đi. Xuống tới nơi rồi mình thu tiếp. # speaker: Châu
    Tuấn đưa Châu chìa xuống hầm, kéo cửa rộng ra.
    Để em đi trước. # speaker: Tuấn
    Em chắc không? # speaker: Châu
    Đi sau em cứ phải ngoái lại, chị ạ. # speaker: Tuấn
    ~ trust_tuan += 2
    ~ item_I06 = true
* [Báo Hạnh]
    // CH02-B: Tuấn −3, Hạnh +2. Không nhận I06 từ Tuấn, vẫn lấy được qua P04.
    Để chị gọi chị Hạnh. Lần này có cả chị nghe thấy mà. # speaker: Châu
    Tuấn lắc đầu. Châu đã đưa điện thoại lên tai.
    Chị Hạnh, Tuấn có thu được tiếng động trong kho. Em nghe rồi, rõ lắm. # speaker: Châu
    Châu đưa tay xin điện thoại của Tuấn. Cậu rút tai nghe, cất máy vào túi.
    Chị tự kể đi. Chị nghe rồi mà. # speaker: Tuấn
    ~ trust_tuan -= 3
    ~ trust_hanh += 2
* [Từ chối]
    // CH02-C: không đổi điểm. Không nhận I06 từ Tuấn.
    Chị không xuống đâu. Một mình em cũng đừng xuống. # speaker: Châu
    Chị nghĩ là cái quạt hả? # speaker: Tuấn
    Không. Lúc cái quạt ngừng, chị vẫn nghe tiếng kéo. # speaker: Châu
    Tuấn nhìn lên cánh quạt đang đứng im.
    Ừ nhỉ. # speaker: Tuấn
- // [GAME] Kết thúc HT09. Xem ghi chú P04 ở cuối cảnh.
-> END

// Xử lý P04 cho cả hai phiên bản (ghi chú của tài liệu):
// Sau khi Tuấn đã mở kho, người chơi có thể tiếp tục xếp thùng dù chọn nhánh nào. Giải xong P04 sẽ lộ cửa ngầm,
// nhận M07 và nhận I06 nếu chưa có. Báo Hạnh chỉ chặn đường nhận I06 trực tiếp từ Tuấn.
// Nếu CH02-A vừa nâng Tin tưởng Tuấn lên 4, có thể phát đoạn C18 khi Châu hỏi lại Tuấn về tiếng thang máy.

// ============================================================
// HT10 — Người trực trước · Phòng bảo vệ (L03) · Ngay sau EV06 · Bảo, Châu
// Đọc trust_bao khi bắt đầu hội thoại. Phần tương tác tủ P03 (ht10_tu_p03) dùng chung cho hai phiên bản.
// ============================================================

=== ht10_v1 ===
// Phiên bản 1 — Cái ghế nhựa
Một ô camera đổi hình. Trên màn hình là hành lang tầng 13. Một chiếc ghế nhựa thấp được kê sát tường.
Chú Bảo, chú nhìn ô bên phải kìa. # speaker: Châu
Bảo đặt cốc trà xuống. Dòng chữ “Tầng 13” nhòe đi rồi biến mất.
Cháu có nhìn nhầm số không chú? # speaker: Châu
Bảo nhìn Châu rất lâu. Trà sóng ra đĩa lót, thấm dần vào tay áo ông.
Chú ơi... tay áo chú ướt rồi. # speaker: Châu
Bảo nhấc khuỷu tay lên.
Cháu có thấy cái ghế không? # speaker: Bảo
Dạ. Cái ghế đỏ, chân quấn băng keo ấy ạ? # speaker: Châu
Ừ. Của người cũ. # speaker: Bảo
{ trust_bao >= 3:
    // Cho mượn I09 — Máy cassette
    Thằng Khoa. Hồi ấy nó làm bảo vệ, trực đêm với chú. # speaker: Bảo
    Sao chú nhớ cái ghế của anh ấy hay vậy? # speaker: Châu
    Chú quấn cái chân ghế cho nó chứ ai. # speaker: Bảo
    Bảo kéo ngăn bàn. Một cuộn băng keo đen lăn ra, chạm vào chiếc máy cassette.
    Nó ngồi đâu cũng phải kê một chân lên. Bảo thế mới viết lâu được. # speaker: Bảo
    Anh ấy viết gì ạ? # speaker: Châu
    Chuyện trong ca. Có bữa hết cả mặt sau tờ lịch. # speaker: Bảo
    Châu nhìn chiếc máy cassette trong ngăn bàn.
    Máy này còn chạy không chú? # speaker: Châu
    Còn. Cháu cần thì cầm lấy. # speaker: Bảo
    Bảo bấm nút mở nắp, kiểm tra bên trong rồi mới đưa máy cho Châu.
    Nó hay nhai băng. Nghe chậm tiếng thì dừng ngay nhé. # speaker: Bảo
    ~ item_I09 = true
- else:
    // Không cho mượn I09
    Người trực trước chú ạ? # speaker: Châu
    Bảo lấy khăn chậm rãi lau nước trà.
    Đêm nay đi thang máy thì nhớ lời chú dặn. # speaker: Bảo
    Chú thấy cả cái ghế mà. Sao chú không nhìn số tầng? # speaker: Châu
    Chú nhìn rồi. # speaker: Bảo
    Bảo vắt khăn lên thành ghế.
}
// [GAME] Kết thúc phần thoại EV06
-> END

=== ht10_v2 ===
// Phiên bản 2 — Chỗ khuất
Ô camera thang máy lóe trắng. Hình ảnh trở lại, hiện một hành lang mang số tầng 13.
Camera trong thang máy sao lại quay được ngoài hành lang hả chú? # speaker: Châu
Bảo kéo ghế sát bàn. Trên màn hình, một bóng đèn cuối hành lang chớp tắt.
Góc dưới ấy. Nó ghi tầng mười ba. # speaker: Châu
Hình ảnh trở về cabin trống. Châu quay sang. Bảo đang nhìn cô.
Mặt cháu dính gì ạ? # speaker: Châu
Bảo vẫn nhìn. Châu lấy tay quệt má.
Người cũ ngồi đúng chỗ cháu. Cũng hỏi chú câu ấy. # speaker: Bảo
Câu nào ạ? # speaker: Châu
Sao máy trong thang lại quay ra hành lang. # speaker: Bảo
{ trust_bao >= 3:
    // Cho mượn I09 — Máy cassette
    Người đó cũng trực ở đây ạ? # speaker: Châu
    Ừ. Tên Khoa. Mới vào làm cứ gọi chú là anh. # speaker: Bảo
    Chắc hồi đó chú trẻ lắm. # speaker: Châu
    Trẻ gì. Nó muốn đổi ca thì nó gọi thế. # speaker: Bảo
    Bảo cười. Châu đợi ông cười xong mới hỏi.
    Rồi chú có đổi cho anh ấy không? # speaker: Châu
    Bảo gập tờ báo lại, miết đường gấp bằng móng tay.
    Cháu muốn xem lại đoạn vừa rồi à? # speaker: Bảo
    Dạ. Có ghi lại được không chú? # speaker: Châu
    Đoạn vừa rồi thì chịu. # speaker: Bảo
    Châu chỉ vào chiếc máy cassette cạnh màn hình.
    Còn cái này thu tiếng được không ạ? # speaker: Châu
    Được. Cầm về thử đi. # speaker: Bảo
    Bảo tháo sợi dây nguồn đang mắc dưới chân ghế, cuộn lại cho Châu.
    Nhớ lắp băng trắng. Đừng thu đè lên băng người ta. # speaker: Bảo
    ~ item_I09 = true
- else:
    // Không cho mượn I09
    Hồi đó chú trả lời sao ạ? # speaker: Châu
    Bảo nó về ngủ. # speaker: Bảo
    Rồi người ta có về không? # speaker: Châu
    Bảo đẩy chiếc ghế trống vào gầm bàn.
    Nó kéo ghế ngồi cạnh chú đến sáng. # speaker: Bảo
}
// [GAME] Kết thúc phần thoại EV06
-> END

// Tương tác tùy chọn — Tủ khóa P03.
// Chỉ gọi khi người chơi tương tác với tủ. Nếu đã mở tủ trước EV06 thì bỏ qua. Không cộng/trừ điểm lần hai.
=== ht10_tu_p03 ===
* [Mở tủ]
    { trust_bao < 3:
        // Bảo −1
        Ổ khóa bật mở. Châu vừa hé cánh tủ thì nghe tiếng ghế kéo phía sau.
        Cháu mở tủ của chú làm gì? # speaker: Bảo
        Cháu... thấy cái còi kẹt ở mép cửa. # speaker: Châu
        Thấy thì gọi chú. Chú ngồi cách có hai bước. # speaker: Bảo
        ~ trust_bao -= 1
    - else:
        // Bảo +0
        Cháu mở tủ xem một chút được không chú? # speaker: Châu
        Ừ. Đỡ bên dưới nhé, cánh nó hơi xệ. # speaker: Bảo
        Châu đỡ cánh tủ. Một chiếc còi tuột khỏi mép kệ, rơi gọn vào lòng bàn tay.
    }
    // [GAME] Mở thành công P03 · Nhận M08 — Còi và C06 — Nhật ký Khoa
    ~ has_M08 = true
    ~ has_C06 = true
* [Bỏ qua tủ]
    // Bảo +0, Hạnh +0. Không nhận vật phẩm từ P03.
    Châu rời khỏi tủ khóa.
- // [GAME] Kết thúc HT10
-> END

// ============================================================
// HT11 — Nút 13 · Trong thang máy (L04) · 00:13–01:13 · CH03 · Châu độc thoại
// Chỉ phát khi nút 13 xuất hiện trong ca 2. Người chơi tự chọn ấn hoặc không ấn. Không có lựa chọn tự động khi chờ.
// ============================================================

=== ht11_v1 ===
// Phiên bản 1 — Kiễng chân
Thang máy dừng ở sảnh. Châu bước vào. Tiếng rè nhỏ dần khi cửa khép lại.
Phía trên nút 12, một vòng đỏ sáng lên. Lần này số 13 vẫn sáng khi Châu đưa tay lại gần.
Hôm qua mới chớp một cái đã tắt mà. # speaker: Châu
Châu nhón gót. Đầu ngón tay cô vượt quá hàng nút trên cùng.
Ủa? # speaker: Châu
Cô hạ gót xuống. Nút 13 chỉ cao ngang vai.
Sao trong mơ... mình phải kiễng chân mới tới? # speaker: Châu
Châu nhìn bàn tay mình trong gương. Một tiếng chuông vọng qua vách cabin.
* [Ấn nút 13]
    // CH03-A: Hạnh +0. Vào F13-A trong ca 2.
    Châu ấn nút. Một tiếng tách rất nhẹ dưới đầu ngón tay.
    À... ra là tiếng này. # speaker: Châu
    Thang bắt đầu đi lên. Châu nắm chặt tay vịn.
    Lần nào nghe tới đây mình cũng tỉnh. # speaker: Châu
    Chuông reo. Cửa mở ra một hành lang giống tầng mười hai. Cuối hành lang có người mặc áo mưa.
    ~ ch03_pressed = true
    // [GAME] Chuyển sang F13-A — Hành lang vô tận · P09
    -> END
* [Không ấn]
    // CH03-B: Hạnh +0, Tỉnh táo +0. Dời F13-A sang ca 3.
    Châu rút tay lại, ấn nút mở cửa.
    Thôi. Nghe chú Bảo một lần đi. # speaker: Châu
    Châu bước ra sảnh. Cô nhìn xuống chân mình trước khi cửa khép lại.
    Không biết từ lúc nào, cô lại đứng nhón chân.
    // [GAME] Kết thúc HT11. Tiếp tục ca 2.
    -> END

=== ht11_v2 ===
// Phiên bản 2 — Vết móng tay
Châu bước vào thang máy ở sảnh. Nút 13 sáng đỏ. Cô lập tức úp bàn tay phải vào lòng bàn tay trái.
Đừng có bấm. # speaker: Châu
Châu nhìn xuống. Móng tay phải đang bấu vào lòng bàn tay trái.
Cô duỗi từng ngón. Bốn vệt hằn cong cong hiện ra.
Sáng nay ngủ dậy cũng có mấy vết này. # speaker: Châu
Trong gương mờ, đốm sáng đỏ nằm ngay cạnh vai cô.
Đêm qua mình lại mơ thấy nó. # speaker: Châu
Châu nhìn thẳng vào bảng nút.
Mình đã bấm chưa nhỉ? # speaker: Châu
* [Ấn nút 13]
    // CH03-A: Hạnh +0. Vào F13-A trong ca 2.
    Châu đưa tay trái lên ấn. Tiếng rè im bặt. Cabin rung nhẹ rồi đi lên.
    Được rồi. Nhớ cho kỹ. # speaker: Châu
    Lần này là tay trái. # speaker: Châu
    Cửa mở. Dưới đèn hành lang, bóng người áo mưa quay lưng về phía Châu.
    ~ ch03_pressed = true
    // [GAME] Chuyển sang F13-A — Hành lang vô tận · P09
    -> END
* [Không ấn]
    // CH03-B: Hạnh +0, Tỉnh táo +0. Dời F13-A sang ca 3.
    Châu ấn nút mở cửa bằng khuỷu tay. Cô ra khỏi cabin, lấy điện thoại mở phần ghi chú.
    Ghi lại. Mai khỏi phải đoán. # speaker: Châu
    Châu gõ “Đêm nay mình thấy nút 13. Mình không bấm.”
    Cô đọc lại một lần, thêm ngày giờ rồi lưu.
    // [GAME] Kết thúc HT11. Tiếp tục ca 2.
    -> END
