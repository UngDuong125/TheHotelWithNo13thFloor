using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Chuyển ca. Xong mọi nhiệm vụ có dấu sao thì người chơi ký sổ chấm công ở quầy để hết ca sớm (On Click gọi EndShift).
// Đồng hồ chạm 06:00 thì ca tự hết. Còn việc có dấu sao thì Hạnh trừ thiện cảm một lần (late_<ca>),
// việc đó dồn sang ca sau, không chặn ký sổ và không bị trừ thêm lần nữa.
// Khi hết ca: tăng night, đưa đồng hồ về 22:00, hiện màn tên ca mới rồi tải scene đầu ca.
// Ca 5 không chuyển tiếp ở đây: kết thúc game đi qua sự kiện check_ending của HT30.
public class ShiftManager : MonoBehaviour
{
    public const int LastNight = 5;

    [Tooltip("shift_log.json, để biết nhiệm vụ bắt buộc và tên từng ca.")]
    [SerializeField] TextAsset shiftLogFile;
    [Tooltip("Scene mở đầu mỗi ca, ví dụ sảnh L01.")]
    [SerializeField] string shiftStartScene = "L01";
    [Tooltip("Dùng khi scene đầu ca chưa có trong Build Settings, để không kẹt ở màn hình đen.")]
    [SerializeField] string fallbackScene = "L02";
    [SerializeField] int lateHanhPenalty = 1;

    [Header("Màn chuyển ca")]
    [SerializeField] GameObject card;
    [SerializeField] TMP_Text cardTitle;
    [SerializeField] Button continueButton;

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] int night;
    [SerializeField] string clock;
    [SerializeField] int requiredLeft;

    ShiftLogData shiftLog;
    bool timeUpShown;

    void Awake()
    {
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

    // Không cắt ngang lúc đang nói chuyện, đọc sổ, giải đố, đổi phòng hay còn ở tầng 13.
    static bool IsPlayerBusy()
    {
        DialogueRunner runner = DialogueRunner.instance;
        return (runner != null && (runner.isRunning || runner.changedThisFrame))
            || (SceneFader.instance != null && SceneFader.instance.IsLeaving)
            || Floor13Pause.IsWindowOpen
            || Sanity.instance != null
            || FindObjectOfType<PuzzleFrame>() != null;
    }

    int RequiredLeft()
    {
        int left = 0;
        foreach (ShiftQuest quest in shiftLog.QuestsOf(DialogueVariables.Get("night")))
            if (quest.required && !quest.IsDone)
                left++;
        return left;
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

        StartNight(current + 1);
    }

    void StartNight(int next)
    {
        shiftLog.CarryUnfinished(next - 1);
        DialogueVariables.Set("night", next);
        // Hết giờ có thể xảy ra ở bất kỳ tầng nào, còn ca mới luôn bắt đầu ở sảnh.
        DialogueVariables.Set(RoomTravel.FloorVariable, 1);
        DialogueVariables.Set(ShiftTime.Variable, 0);
        DialogueVariables.Set("f13_entered_tonight", 0);
        // Lưu tự động khi hết ca sẽ gọi ở đây khi có hệ thống lưu game.
        cardTitle.text = shiftLog.TitleOf(next);
        card.SetActive(true);
    }

    void StartNextShift()
    {
        if (SceneFader.instance == null)
        {
            Debug.LogWarning("Không có SceneFader trong scene, không tải được " + shiftStartScene + ".", this);
            return;
        }
        SceneFader.instance.FadeTo(Application.CanStreamedLevelBeLoaded(shiftStartScene) ? shiftStartScene : fallbackScene);
    }
}
