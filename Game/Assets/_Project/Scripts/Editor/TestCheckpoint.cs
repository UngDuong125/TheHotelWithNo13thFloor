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
