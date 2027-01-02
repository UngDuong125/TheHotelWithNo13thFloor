using System.Text.RegularExpressions;
using UnityEngine;

// Đồng hồ ca chạy theo hành động, không theo giây thật: chuyển phòng +2 phút, quan sát hoặc tìm kiếm +5,
// xong một nhiệm vụ +10, giải đố +10 đến +20, xem gợi ý cấp 3 +10. Vì vậy khi đang hội thoại, mở túi đồ hay menu,
// đồng hồ tự đứng yên mà không cần kiểm tra gì thêm.
// Giá trị nằm ở biến shift_minutes (0 là 22:00, 480 là 06:00), nên lưu game tự lưu được.
public static class ShiftTime
{
    public const string Variable = "shift_minutes";
    public const int ShiftLength = 480;

    public const int RoomChange = 2;
    public const int Observe = 5;
    public const int QuestStep = 10;
    public const int LastHint = 10;

    static readonly Regex QuestDone = new Regex(@"^q\d+_\d+_done$");

    public static int Minutes => Mathf.Clamp(DialogueVariables.Get(Variable), 0, ShiftLength);

    public static bool IsOver => Minutes >= ShiftLength;

    // Ca 5 đồng hồ đứng ở 00:13 cho tới hết game, vì lúc đó chỉ còn việc lên tầng 13.
    static int LastMinute => Floor13.IsLastNight ? Floor13.WindowStart : ShiftLength;

    // reason chỉ để ghi log, giúp dò vì sao đồng hồ nhảy.
    public static void Advance(int minutes, string reason)
    {
        if (minutes <= 0)
        {
            Debug.LogWarning("Đồng hồ ca chỉ cộng số phút dương, nhận " + minutes + " (" + reason + ").");
            return;
        }
        if (Minutes >= LastMinute)
            return;
        DialogueVariables.Set(Variable, Mathf.Min(Minutes + minutes, LastMinute));
        Debug.Log("Đồng hồ ca +" + minutes + " phút (" + reason + "), giờ là " + Format(Minutes) + ".");
    }

    // 0 -> "22:00", 133 -> "00:13", 480 -> "06:00".
    public static string Format(int minutes)
    {
        int total = (22 * 60 + Mathf.Clamp(minutes, 0, ShiftLength)) % (24 * 60);
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }

    // Đăng ký sau khi DialogueVariables xóa người nghe lúc bấm Play (SubsystemRegistration chạy trước).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Listen() => DialogueVariables.Changed += OnVariableChanged;

    // Mỗi nhiệm vụ vừa xong (q2_1_done từ 0 lên 1) tốn 10 phút, dù hội thoại hay script nào đặt biến.
    static void OnVariableChanged(string variable, int from, int to)
    {
        if (from == 0 && to != 0 && QuestDone.IsMatch(variable))
            Advance(QuestStep, variable);
    }
}
