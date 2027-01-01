using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Chuyển ca. Xong mọi nhiệm vụ có dấu sao thì bấm chuông báo Hạnh (ReportToHanh), rồi ký sổ chấm công ở quầy
// để hết ca sớm (EndShift). Ca 1 phải nói xong HT06 mới ký được, điều kiện đó nằm ở hotspot Timesheet_Ca1.
// Đồng hồ chạm 06:00 thì ca tự hết. Còn việc có dấu sao thì Hạnh trừ thiện cảm một lần (late_<ca>),
// việc đó dồn sang ca sau, không chặn ký sổ và không bị trừ thêm lần nữa.
// Khi hết ca: tăng night, đưa đồng hồ về 22:00, hiện màn tên ca mới rồi tải scene đầu ca.
// Ca 5 không chuyển tiếp ở đây: kết thúc game đi qua sự kiện check_ending của HT30.
public class ShiftManager : MonoBehaviour
{
    public const int LastNight = 5;

    static ShiftManager instance;

    [Tooltip("shift_log.json, để biết nhiệm vụ bắt buộc và tên từng ca.")]
    [SerializeField] TextAsset shiftLogFile;
    [SerializeField] int lateHanhPenalty = 1;

    [TextArea] [SerializeField] string notReportedLine = "Làm xong việc thì báo chị Hạnh trước khi ký sổ.";

    [Header("Ký sổ khi còn dịp lên tầng 13: hỏi lại trước khi hết ca")]
    [SerializeField] ShiftEndConfirm endConfirm;
    [TextArea] [SerializeField] string tooEarlyLine = "Châu vẫn nghĩ tới nút 13 trong thang máy.\nVề bây giờ là bỏ lỡ đêm nay.";
    [TextArea] [SerializeField] string liftRunningLine = "Nút 13 trong thang máy đang sáng.\nVề bây giờ là bỏ lỡ đêm nay.";

    [Header("Màn chuyển ca")]
    [SerializeField] GameObject card;
    [SerializeField] TMP_Text cardNight;
    [SerializeField] TMP_Text cardTitle;
    [SerializeField] TMP_Text cardDate;
    [SerializeField] Button continueButton;

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] int night;
    [SerializeField] string clock;
    [SerializeField] int requiredLeft;

    ShiftLogData shiftLog;
    bool timeUpShown;

    void Awake()
    {
        instance = this;
        shiftLog = ShiftLogData.FromJson(shiftLogFile, this);
        continueButton.onClick.AddListener(StartNextShift);
        card.SetActive(false);
        // Chơi mới chưa đặt ca: coi là ca 1 và ghi hẳn vào biến để mọi hệ thống đọc cùng một số.
        if (DialogueVariables.Get("night") == 0)
            DialogueVariables.Set("night", 1);
    }

    void Update()
    {
        night = DialogueVariables.Get("night");
        clock = ShiftTime.Format(ShiftTime.Minutes);
        requiredLeft = RequiredLeft();

        if (ShiftTime.IsOver && night < LastNight && !card.activeSelf && !IsPlayerBusy())
            TimeUp();
    }

    // Báo hết giờ trước, thông báo tắt rồi mới hiện màn chuyển ca.
    void TimeUp()
    {
        if (timeUpShown)
        {
            if (!NoticeUI.IsShowing)
                StartNight(night + 1);
            return;
        }
        timeUpShown = true;
        if (requiredLeft == 0)
        {
            NoticeUI.Show("Đã 06:00, hết ca.");
            return;
        }
        string lateVariable = "late_" + night;
        if (DialogueVariables.Get(lateVariable) == 0)
        {
            DialogueVariables.Set(lateVariable, 1);
            DialogueVariables.Set("trust_hanh", DialogueVariables.Get("trust_hanh") - lateHanhPenalty);
        }
        NoticeUI.Show("Đã 06:00, hết ca. Hạnh nhắc: Việc chưa xong phải làm nốt ở ca sau.");
    }

    // Đang ở giữa một việc chưa xong: nói chuyện, đổi phòng, giải đố. Tự lưu cũng phải chờ qua lúc này.
    public static bool IsMidAction
    {
        get
        {
            DialogueRunner runner = DialogueRunner.instance;
            return (runner != null && (runner.isRunning || runner.changedThisFrame))
                || (SceneFader.instance != null && SceneFader.instance.IsLeaving)
                || FindObjectOfType<PuzzleFrame>() != null;
        }
    }

    public static bool IsCardShown => instance != null && instance.card.activeSelf;

    // Không cắt ngang cả lúc đang đọc sổ, tạm dừng hay còn ở tầng 13.
    static bool IsPlayerBusy() => IsMidAction || Floor13Pause.IsWindowOpen || Sanity.instance != null;

    int RequiredLeft()
    {
        int left = 0;
        foreach (ShiftQuest quest in shiftLog.QuestsOf(DialogueVariables.Get("night")))
            if (quest.required && !quest.IsDone)
                left++;
        return left;
    }

    static string ReportedVariable(int night) => "reported_" + night;

    // Hotspot chuông gọi trước khi Hạnh nói, để câu thoại của Hạnh đọc được biến này.
    public void ReportToHanh()
    {
        if (RequiredLeft() == 0)
            DialogueVariables.Set(ReportedVariable(DialogueVariables.Get("night")), 1);
    }

    // Hotspot sổ chấm công.
    public void EndShift()
    {
        DialogueRunner runner = DialogueRunner.instance;
        if (card.activeSelf || (runner != null && (runner.isRunning || runner.changedThisFrame)))
            return;
        if (RequiredLeft() > 0)
        {
            NoticeUI.Show("Còn việc có dấu sao chưa xong. Xem Sổ ca (J).");
            return;
        }
        int current = DialogueVariables.Get("night");
        if (current >= LastNight)
        {
            Debug.LogWarning("Ca 5 kết thúc bằng việc xét kết thúc, không ký sổ hết ca.", this);
            return;
        }
        if (current > 1 && DialogueVariables.Get(ReportedVariable(current)) == 0)
        {
            NoticeUI.Show(notReportedLine);
            return;
        }
        if (Floor13.IsStillAhead)
        {
            endConfirm.Ask(Floor13.State == Floor13.ButtonState.Ready ? liftRunningLine : tooEarlyLine,
                           () => StartNight(current + 1));
            return;
        }

        StartNight(current + 1);
    }

    void StartNight(int next)
    {
        shiftLog.CarryUnfinished(next - 1);
        DialogueVariables.Set("night", next);
        // Hết giờ có thể xảy ra ở bất kỳ tầng nào, còn ca mới luôn bắt đầu ở sảnh.
        DialogueVariables.Set(RoomTravel.FloorVariable, RoomTravel.LobbyFloor);
        DialogueVariables.Set(ShiftTime.Variable, 0);
        DialogueVariables.Set("f13_entered_tonight", 0);
        // Biến đã là của đầu ca mới, nên một lần lưu này tính cho cả kết ca lẫn đầu ca sau.
        SaveSystem.Save(RoomTravel.Lobby);
        ShiftNight entry = shiftLog.NightOf(next);
        cardNight.text = "Ca " + next;
        cardTitle.text = entry.name;
        cardDate.text = entry.date;
        card.SetActive(true);
    }

    void StartNextShift()
    {
        if (SceneFader.instance == null)
        {
            Debug.LogWarning("Không có SceneFader trong scene, không tải được " + RoomTravel.Lobby + ".", this);
            return;
        }
        SceneFader.instance.FadeTo(RoomTravel.Lobby);
    }
}
