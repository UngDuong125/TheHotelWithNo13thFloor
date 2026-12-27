using System.Text.RegularExpressions;
using UnityEngine;

// Tự lưu khi giải xong câu đố, khi vào và ra tầng 13, khi bắt đầu chơi mới, và khi ứng dụng bị đưa ra nền.
// Lưu lúc kết ca nằm ở ShiftManager, vì khi đó phòng cần lưu là phòng đầu ca chứ không phải phòng đang đứng.
// Đang nói chuyện hay giải đố thì chờ xong mới lưu: hội thoại đặt biến dần từng đoạn, lưu giữa chừng chỉ được một nửa.
public class AutoSave : MonoBehaviour
{
    static readonly Regex PuzzleDone = new Regex(@"^p\d+_done$");

    // Static để yêu cầu lưu còn nguyên khi sang phòng khác trước lúc kịp lưu.
    static bool pending;
    static bool wasOnFloor13;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isWaiting;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        pending = false;
        wasOnFloor13 = false;
    }

    static bool IsOnFloor13 => Sanity.instance != null;

    public static bool CanSave =>
        !ShiftManager.IsMidAction
        && !ShiftManager.IsCardShown
        && !(IsOnFloor13 && Sanity.instance.current <= 0);

    public static void Request() => pending = true;

    void OnEnable() => DialogueVariables.Changed += OnVariableChanged;

    void OnDisable() => DialogueVariables.Changed -= OnVariableChanged;

    void Start()
    {
        if (IsOnFloor13 != wasOnFloor13)
            Request();
        wasOnFloor13 = IsOnFloor13;
    }

    static void OnVariableChanged(string variable, int from, int to)
    {
        if (to != 0 && PuzzleDone.IsMatch(variable))
            Request();
    }

    void Update()
    {
        if (pending && CanSave)
        {
            pending = false;
            SaveSystem.Save();
        }
        isWaiting = pending;
    }

    // Trên tầng 13 thì không, để không thoát ra vào lại mà né được Bóng Cháy.
    void OnApplicationPause(bool paused)
    {
        if (paused && !IsOnFloor13 && CanSave)
            SaveSystem.Save();
    }
}
