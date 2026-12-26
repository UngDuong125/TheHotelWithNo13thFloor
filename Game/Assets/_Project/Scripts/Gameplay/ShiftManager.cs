using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Chuyển ca. Người chơi tự kết thúc ca bằng hotspot sổ chấm công ở quầy (On Click gọi EndShift),
// chỉ khi đã xong mọi nhiệm vụ có dấu sao. Đồng hồ chạm 06:00 thì ca tự kết thúc, kể cả khi còn việc:
// lúc đó Hạnh nhắc và trừ thiện cảm một lần (late_<ca>).
// Khi hết ca: tăng night, đưa đồng hồ về 22:00, hiện màn tên ca mới rồi tải scene đầu ca.
// Ca 5 không chuyển tiếp ở đây: kết thúc game đi qua sự kiện check_ending của HT30.
public class ShiftManager : MonoBehaviour
{
    public const int LastNight = 5;

    [Tooltip("shift_log.json, để biết nhiệm vụ bắt buộc và tên từng ca.")]
    [SerializeField] TextAsset shiftLogFile;
    [Tooltip("Scene mở đầu mỗi ca, ví dụ sảnh L01.")]
    [SerializeField] string shiftStartScene = "L01";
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

        if (ShiftTime.IsOver && !IsBusy())
            TimeUp();
    }

    // Đang nói chuyện thì chờ nói xong. Đang rời scene thì để ShiftManager của scene sau xử lý,
    // nếu không màn chuyển ca sẽ mất theo scene này.
    bool IsBusy()
    {
        DialogueRunner runner = DialogueRunner.instance;
        bool talking = runner != null && (runner.isRunning || runner.changedThisFrame);
        bool leaving = SceneFader.instance != null && SceneFader.instance.leaving;
        return card.activeSelf || talking || leaving;
    }

    void TimeUp()
    {
        string reminder = "";
        string lateVariable = "late_" + night;
        if (requiredLeft > 0 && DialogueVariables.Get(lateVariable) == 0)
        {
            DialogueVariables.Set(lateVariable, 1);
            DialogueVariables.Set("trust_hanh", DialogueVariables.Get("trust_hanh") - lateHanhPenalty);
            reminder = "Đã 06:00. Hạnh nhắc: việc có dấu sao vẫn chưa xong.";
        }

        if (night < LastNight)
            ShowNextShift(reminder);
        else if (reminder != "")
            NoticeUI.Show(reminder);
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
        if (IsBusy())
            return;
        if (RequiredLeft() > 0)
        {
            NoticeUI.Show("Còn việc có dấu sao chưa xong. Xem Sổ ca (J).");
            return;
        }
        if (DialogueVariables.Get("night") >= LastNight)
        {
            Debug.LogWarning("Ca 5 kết thúc bằng việc xét kết thúc, không ký sổ hết ca.", this);
            return;
        }

        ShowNextShift("");
    }

    // reminder hiện trên màn chuyển ca, vì màn này che mất NoticeUI.
    void ShowNextShift(string reminder)
    {
        UIWindow.CloseCurrent();
        int next = DialogueVariables.Get("night") + 1;
        DialogueVariables.Set("night", next);
        DialogueVariables.Set(ShiftTime.Variable, 0);
        DialogueVariables.Set("f13_entered_tonight", 0);
        // Lưu tự động khi hết ca sẽ gọi ở đây khi có hệ thống lưu game.
        string title = shiftLog.TitleOf(next);
        cardTitle.text = reminder == "" ? title : "<size=50%>" + reminder + "</size>\n" + title;
        card.SetActive(true);
    }

    void StartNextShift()
    {
        if (SceneFader.instance == null)
        {
            Debug.LogWarning("Không có SceneFader trong scene, không tải được " + shiftStartScene + ".", this);
            return;
        }
        SceneFader.instance.FadeWithoutTime(shiftStartScene);
    }
}
