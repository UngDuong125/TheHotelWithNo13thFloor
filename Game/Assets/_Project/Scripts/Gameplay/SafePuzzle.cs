using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// P06: két sắt trong văn phòng quản lý. Bấm sáu số rồi xác nhận.
// Cứ ba lần sai thì chuông reo: Hạnh tới (HT18) và Châu bị đưa ra hành lang. Vào lại thử tiếp được.
public class SafePuzzle : MonoBehaviour
{
    const string Done = "p06_done";
    const string Fails = "p06_fails";
    const string LeaveEvent = "leave_office";
    const string OfficeCorridor = "Corridor";
    const int OfficeFloor = 12;

    [SerializeField] GameObject panel;
    [SerializeField] PuzzleFrame frame;
    [SerializeField] string solution = "130904";
    [Tooltip("Phím 0 đến 9, đúng thứ tự.")]
    [SerializeField] List<Button> digitKeys = new List<Button>();
    [SerializeField] Button backspaceKey;
    [SerializeField] Button confirmKey;
    [SerializeField] Button leaveButton;
    [Tooltip("Sáu ô số trên màn hình két, từ trái sang phải.")]
    [SerializeField] List<TMP_Text> display = new List<TMP_Text>();

    [Header("Khi sai")]
    [SerializeField] int failsPerAlarm = 3;
    [TextArea] [SerializeField] string wrongLine = "Sai mã rồi.";
    [Tooltip("Hiện ở lần sai ngay trước khi chuông reo.")]
    [TextArea] [SerializeField] string lastChanceLine = "Lại sai. Sai lần nữa chắc chuông sẽ reo.";
    [Tooltip("HT18_v1: Hạnh tới tắt chuông và đưa Châu ra.")]
    [SerializeField] DialogueScene caughtScene;
    [Tooltip("Số giây nghe chuông trước khi Hạnh tới.")]
    [SerializeField] float alarmTime = 1.5f;

    [Header("Khi mở được")]
    [SerializeField] List<string> rewards = new List<string> { "item_M02", "item_I16", "clue_C14", "clue_C15" };
    [Tooltip("Giấy tờ mở ra đọc ngay, đóng tờ này thì tới tờ sau.")]
    [SerializeField] List<string> picturesToShow = new List<string> { "clue_C14", "clue_C15" };
    [TextArea] [SerializeField] string openedLine;
    [SerializeField] float openDelay = 0.8f;

    [Header("Âm thanh")]
    [SerializeField] AudioClip keySound;
    [SerializeField] AudioClip wrongSound;
    [SerializeField] AudioClip alarmSound;
    [SerializeField] AudioClip openSound;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] string current = "";

    DialogueRunner runner;
    bool busy;
    bool mustLeave;

    void Awake()
    {
        if (digitKeys.Count != 10 || display.Count != solution.Length)
            Debug.LogWarning("P06 cần đủ 10 phím số và số ô bằng độ dài mã.", this);
        for (int i = 0; i < digitKeys.Count; i++)
        {
            string digit = i.ToString();
            digitKeys[i].onClick.AddListener(() => Type(digit));
        }
        backspaceKey.onClick.AddListener(Erase);
        confirmKey.onClick.AddListener(Confirm);
        leaveButton.onClick.AddListener(() => panel.SetActive(false));
        Refresh();
        panel.SetActive(false);
    }

    void Start()
    {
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

    // Hotspot két sắt gọi.
    public void OpenFromHotspot()
    {
        if (DialogueVariables.Get(Done) == 0)
            panel.SetActive(true);
    }

    void Type(string digit)
    {
        if (busy || current.Length >= solution.Length)
            return;
        current += digit;
        SoundPlayer.Play(keySound);
        Refresh();
    }

    void Erase()
    {
        if (busy || current.Length == 0)
            return;
        current = current.Substring(0, current.Length - 1);
        SoundPlayer.Play(keySound);
        Refresh();
    }

    void Refresh()
    {
        for (int i = 0; i < display.Count; i++)
            display[i].text = i < current.Length ? current[i].ToString() : "";
    }

    void Confirm()
    {
        // Bấm nhầm khi chưa đủ số thì không tính là một lần sai.
        if (busy || current.Length < solution.Length)
            return;
        bool right = current == solution;
        current = right ? current : "";
        Refresh();
        if (right)
        {
            StartCoroutine(OpenSafe());
            return;
        }
        frame.RegisterFail();
        int failsInRow = DialogueVariables.Get(Fails) % failsPerAlarm;
        if (failsInRow == 0)
        {
            StartCoroutine(SoundAlarm());
            return;
        }
        SoundPlayer.Play(wrongSound);
        NoticeUI.Show(failsInRow == failsPerAlarm - 1 ? lastChanceLine : wrongLine);
    }

    IEnumerator OpenSafe()
    {
        busy = true;
        SoundPlayer.Play(openSound);
        yield return new WaitForSeconds(openDelay);
        busy = false;
        frame.MarkSolved();
        GiveReward();
    }

    IEnumerator SoundAlarm()
    {
        busy = true;
        SoundPlayer.Play(alarmSound);
        yield return new WaitForSeconds(alarmTime);
        busy = false;
        panel.SetActive(false);
        runner.StartDialogue(caughtScene, "Hạnh");
    }

    // On Skipped của PuzzleFrame cũng gọi, để bỏ qua vẫn nhận đủ đồ.
    public void GiveReward()
    {
        StopAllCoroutines();
        busy = false;
        panel.SetActive(false);
        foreach (string reward in rewards)
            DialogueVariables.Set(reward, 1);
        NoticeUI.Show(openedLine);
        ShowPictures();
    }

    // Hotspot két đã mở cũng gọi, để đọc lại.
    public void ShowPictures()
    {
        if (ClueBoardUI.instance == null)
            return;
        foreach (string picture in picturesToShow)
            ClueBoardUI.instance.ShowPictureOf(picture);
    }

    void OnGameEvent(string gameEvent)
    {
        if (gameEvent == LeaveEvent)
            mustLeave = true;
    }

    void OnDialogueFinished()
    {
        if (!mustLeave)
            return;
        mustLeave = false;
        RoomTravel.Go(OfficeCorridor, OfficeFloor, ShiftTime.RoomChange);
    }
}
