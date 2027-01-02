using UnityEngine;

// Ô thứ mười ba, "Minh Châu, 6 tuổi". Chạm vào là tới lựa chọn cuối (biến ch08) và không quay lại được,
// nên còn di vật chưa đặt thì hỏi lại.
public class ThirteenthSlot : MonoBehaviour
{
    // Sự kiện trong dữ liệu hội thoại, nằm ở cả ba nhánh của lựa chọn cuối.
    const string DecidedEvent = "check_ending";
    const string QuestDone = "q5_3_done";

    [SerializeField] KeepsakeTray tray;
    [SerializeField] PuzzleFrame frame;
    [SerializeField] TrueFloorEnding ending;
    [SerializeField] DialogueScene scene;
    [Tooltip("Mặt dây chuyền của Châu. Kéo nó vào ô này thì giống như bấm vào ô.")]
    [SerializeField] string pendantId = "I02";

    [Header("Hỏi lại khi còn di vật")]
    [SerializeField] ShiftEndConfirm confirm;
    [TextArea] [SerializeField] string question = "Châu vẫn còn di vật chưa đặt.\nChạm vào ô này là không đặt thêm được nữa.";
    [SerializeField] string yes = "Chạm vào";
    [SerializeField] string no = "Đặt tiếp";

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool decided;

    DialogueRunner runner;

    void Start()
    {
        GetComponent<Hotspot>().TakesItem = TakePendant;
        runner = DialogueRunner.instance;
        runner.GameEvent += OnGameEvent;
        runner.Finished += OnDialogueFinished;
    }

    void OnDestroy()
    {
        if (runner == null)
            return;
        runner.GameEvent -= OnGameEvent;
        runner.Finished -= OnDialogueFinished;
    }

    // On Use của hotspot gọi.
    public void Touch()
    {
        if (ending.IsEnding)
            return;
        if (tray.IsEmpty)
            Talk();
        else
            confirm.Ask(question, Talk, yes, no);
    }

    bool TakePendant(string id)
    {
        if (id != pendantId)
            return false;
        Touch();
        return true;
    }

    void Talk() => runner.StartDialogue(scene);

    void OnGameEvent(string gameEvent)
    {
        if (gameEvent == DecidedEvent)
            decided = true;
    }

    // Sự kiện tới trước lời của nhánh vừa chọn, nên phải chờ nói xong mới rời đi.
    void OnDialogueFinished()
    {
        if (!decided || ending.IsEnding)
            return;
        DialogueVariables.Set(QuestDone, 1);
        frame.MarkSolved();
        ending.Leave();
    }
}
