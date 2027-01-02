using System.Collections.Generic;
using UnityEngine;

// Các chỗ rẽ hay phải thử lại, cho Bảng gỡ lỗi nhảy thẳng tới mà không cần chơi từ đầu.
// Mỗi chỗ xóa hết trạng thái đang chơi rồi đặt lại từ danh sách biến, nên lần nào nhảy tới cũng giống nhau.
public class TestCheckpoint
{
    const string Night1Done = "q1_1_done q1_2_done q1_3_done p01_done p02_done ch01 item_I01 item_I02 item_I03 item_I04 "
        + "played_HT01_v1 played_HT02_v1 played_HT03_v1 tut_talk tut_open_bag tut_shift_log tut_clue_board tut_hint tut_rest tut_end_shift "
        + "night=2 log_shown_night=2 trust_hanh=3 trust_tuan=2 trust_bao=2 ";
    const string Night2Done = Night1Done + "q2_1_tray q2_1_done q2_2_done q2_3_file q2_3_done p04_done ch02 clue_C18 "
        + "item_I05 item_I06 open_L06_hatch tut_observe ";
    // Đã lấy máy ảnh ở F13-A, báo Hạnh và ký sổ ca 2.
    const string Night3Start = Night2Done + "played_HT07_v1 played_HT08_v1 played_HT09_v1 played_HT10_v1 reported_2 ch03 "
        + "f13_enter_count p09_done hs_F13A_niche=2 item_M04 item_I18 open_L08 clue_C01 clue_C02 clue_C05 "
        + "trust_ngo=2 night=3 log_shown_night=3 ";
    const string Night3Refused = Night3Start + "played_HT12_v1 ch05=2 ";
    const string Night3Done = Night3Refused + "played_HT14_v1 q3_1_done q3_2_done q3_3_done q3_4_file q3_4_done "
        + "played_L02_hanh_nho_ho_so played_L02_giao_ho_so item_M09 item_M11 item_I17 ev07_night=3 ";
    const string AllKeepsakes = "item_M01 item_M02 item_M03 item_M04 item_M05 item_M06 item_M07 item_M08 item_M09 item_M10 item_M11 item_M12 ";
    const string Night5 = Night3Done + "night=5 log_shown_night=5 item_M04=0 clue_C07 p10_done f13_enter_count=3 ";
    const string OnTrueFloor13 = Night5 + "f13_enter_count=4 f13_entered_tonight f13_exit_minute=193 f13_called=5 ";

    public static readonly TestCheckpoint[] All =
    {
        new TestCheckpoint("Đầu ca 2, sổ ca tự mở", "L01", 1, 0, Night1Done + "log_shown_night=0"),
        new TestCheckpoint("Trước bếp, Tuấn nhờ đi cùng", "Corridor", 2, 20, Night1Done),
        new TestCheckpoint("Trước bếp, Tuấn chưa tin", "Corridor", 2, 20, Night1Done + "trust_tuan=0"),
        new TestCheckpoint("Trước chồng thùng", "L06", 2, 40, Night1Done + "ch02 clue_C18 item_I06 tut_observe"),
        new TestCheckpoint("Dưới hầm", "L15", -1, 50, Night2Done),
        new TestCheckpoint("Xong việc, chưa tới 00:13", "L02", 1, 100, Night2Done + "reported_2"),
        new TestCheckpoint("Nút 13 đang sáng", "Elevator", 1, 140, Night2Done),
        new TestCheckpoint("Vừa vào tầng 13", "F13_A", 13, 142,
            Night2Done + "ch03 f13_enter_count f13_entered_tonight f13_exit_minute=193"),

        new TestCheckpoint("Đầu ca 3, sổ ca tự mở", "L01", 1, 0, Night3Start + "log_shown_night=2"),
        new TestCheckpoint("Đã nhận lời Hạnh", "L02", 1, 10, Night3Start + "played_HT12_v1 ch05 bribed"),
        new TestCheckpoint("Đã từ chối Hạnh", "L02", 1, 10, Night3Refused),
        new TestCheckpoint("Phòng 807, còn máy ảnh", "P807", 8, 40, Night3Refused),
        new TestCheckpoint("Đủ ba mảnh ảnh", "L02", 1, 60,
            Night3Refused + "played_HT14_v1 q3_1_done item_I13 item_I14 item_I15"),
        new TestCheckpoint("Dãy van, có Tuấn", "L15", -1, 60, Night3Refused + "played_HT14_v1 q3_1_done"),
        new TestCheckpoint("Dãy van, Tuấn vắng", "L15", -1, 60, Night3Refused),
        new TestCheckpoint("Trước két sắt", "L13", 12, 80, Night3Refused),
        new TestCheckpoint("Nút 13 đang sáng, ca 3", "Elevator", 1, 140, Night3Done),
        new TestCheckpoint("Vừa vào F13-B, có diêm", "F13_B", 13, 142,
            Night3Done + "f13_enter_count=2 f13_entered_tonight f13_exit_minute=193"),
        new TestCheckpoint("Vừa vào F13-B, không diêm", "F13_B", 13, 142,
            Night3Done + "item_I18=0 f13_enter_count=2 f13_entered_tonight f13_exit_minute=193"),
        new TestCheckpoint("Hỏi chuyện Hạnh cuối ca 3", "L02", 1, 200,
            Night3Done + "clue_C03 clue_C08 p10_done item_M01 item_I10 f13_enter_count=2 f13_entered_tonight"),

        new TestCheckpoint("Ca 5, thang máy chỉ còn nút 13", "Elevator", 1, 133, Night5 + AllKeepsakes),
        new TestCheckpoint("Vừa vào F13-D, đủ 12 di vật, biết T5, có ông Bảo", "F13_D", 13, 133,
            OnTrueFloor13 + AllKeepsakes + "truth_T5 clue_C19 clue_C20 bao_follows"),
        new TestCheckpoint("Vừa vào F13-D, thiếu di vật, chưa biết T5", "F13_D", 13, 133, OnTrueFloor13),
        new TestCheckpoint("F13-D, còn một di vật", "F13_D", 13, 133,
            OnTrueFloor13 + AllKeepsakes + "truth_T5 played_HT30_v1 altar_M01 altar_M02 altar_M03 altar_M04 altar_M05 altar_M06 "
            + "altar_M07 altar_M08 altar_M09 altar_M10 altar_M11 altar_score=11"),
    };

    public readonly string name;
    readonly string scene;
    readonly int floor;
    readonly int minutes;
    readonly string variables;

    // variables là các biến cách nhau bằng dấu cách. Không ghi giá trị thì là 1. Biến ghi sau đè biến ghi trước.
    TestCheckpoint(string name, string scene, int floor, int minutes, string variables)
    {
        this.name = name;
        this.scene = scene;
        this.floor = floor;
        this.minutes = minutes;
        this.variables = variables;
    }

    public void Go()
    {
        SceneFader fader = SceneFader.instance;
        if (fader == null || fader.IsLeaving)
        {
            Debug.LogWarning("Chưa nhảy được: Scene không có SceneFader hoặc đang chuyển phòng.");
            return;
        }
        var values = new Dictionary<string, int> { [RoomTravel.FloorVariable] = floor, [ShiftTime.Variable] = minutes };
        foreach (string entry in variables.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
        {
            string[] parts = entry.Split('=');
            values[parts[0]] = parts.Length > 1 ? int.Parse(parts[1]) : 1;
        }
        // LoadAll không phát Changed, nên không hiện một loạt thông báo nhận đồ và manh mối.
        DialogueVariables.LoadAll(new List<string>(values.Keys), new List<int>(values.Values));
        Inventory.Restore(new List<string>());
        fader.FadeTo(scene);
    }
}
