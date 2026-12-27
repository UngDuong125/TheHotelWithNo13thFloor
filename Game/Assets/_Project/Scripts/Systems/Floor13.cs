using UnityEngine;

// Luật nút 13: từ ca 2, nút hiện từ 00:13 đến 01:13, hoặc bất kỳ giờ nào nếu Châu giữ đồng hồ bỏ túi M02
// (kim dừng ở 00:13). Mỗi ca chỉ vào một lần. Ca 1 nút chỉ nhấp nháy mờ trong khung giờ, không lên được.
// Chọn biến thể theo số lần đã vào chứ không theo ca, nên bỏ qua một ca không mất nội dung. Ca 5 luôn là F13_D.
// Ca 5 bắt buộc lên tầng 13: đồng hồ đứng ở 00:13 (ShiftTime), sổ ca nhòe đi và thang máy chỉ còn nút 13.
public static class Floor13
{
    public enum ButtonState { Hidden, Flicker, Ready }

    public const int Number = 13;
    public const int WindowStart = 133; // 00:13
    public const int WindowEnd = 193;   // 01:13

    const string EnterCount = "f13_enter_count";
    const string EnteredTonight = "f13_entered_tonight";
    const string ExitMinute = "f13_exit_minute";
    const int TripMinutes = 60;

    static readonly string[] Variants = { "F13_A", "F13_B", "F13_C" };
    const string LastNightVariant = "F13_D";

    public static bool IsLastNight => DialogueVariables.Get("night") >= ShiftManager.LastNight;

    public static bool IsInWindow => ShiftTime.Minutes >= WindowStart && ShiftTime.Minutes <= WindowEnd;

    // Ca 5 đã tới 00:13: không còn việc gì khác ngoài lên tầng 13.
    public static bool IsOnlyWay => IsLastNight && ShiftTime.Minutes >= WindowStart;

    public static ButtonState State
    {
        get
        {
            if (DialogueVariables.Get("night") < 2)
                return IsInWindow ? ButtonState.Flicker : ButtonState.Hidden;
            // Đứng trước điều kiện "đã vào": ca 5 mà nút tắt thì thang máy không còn nút nào.
            if (IsOnlyWay)
                return ButtonState.Ready;
            if (DialogueVariables.Get(EnteredTonight) != 0)
                return ButtonState.Hidden;
            return IsInWindow || Inventory.Has("M02") ? ButtonState.Ready : ButtonState.Hidden;
        }
    }

    public static string Scene =>
        IsLastNight
            ? LastNightVariant
            : Variants[Mathf.Clamp(DialogueVariables.Get(EnterCount), 0, Variants.Length - 1)];

    public static void MarkEntered()
    {
        DialogueVariables.Set(EnterCount, DialogueVariables.Get(EnterCount) + 1);
        DialogueVariables.Set(EnteredTonight, 1);

        // Lên trong khung giờ thì lúc ra là 01:13, khi tầng 13 đóng lại. Lên ngoài khung giờ nhờ M02 thì mất 60 phút.
        // Chuyến thang máy vừa cộng 2 phút, nên bấm đúng 01:13 thì lúc này đã là 01:15.
        int now = ShiftTime.Minutes;
        bool cameInWindow = now >= WindowStart && now <= WindowEnd + ShiftTime.RoomChange;
        DialogueVariables.Set(ExitMinute, cameInWindow ? WindowEnd : now + TripMinutes);
    }

    // Số phút cần cộng khi rời tầng 13. Lối ra sau khi giải xong và lúc bị đẩy ra đều phải dùng số này.
    public static int MinutesToExit => Mathf.Max(0, DialogueVariables.Get(ExitMinute) - ShiftTime.Minutes);
}
