using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Sổ ca trên màn hình: nút trên HUD (hoặc phím J) mở bảng liệt kê nhiệm vụ của ca hiện tại và các ghi chú.
// Người chơi tự chọn thứ tự làm, nên sổ chỉ liệt kê, không dẫn đường.
// Khi có nhiệm vụ vừa xong hoặc ghi chú mới lúc sổ đang đóng, nút hiện dấu báo mới.
// Từ ca 2, đầu mỗi ca sổ tự mở một lần để báo việc mới. Ca 1 thì Hạnh giao việc nên không tự mở.
// Ca 5 tới 00:13 thì chữ nhiệm vụ nhòe đi, chỉ còn ghi chú trỏ về thang máy.
public class ShiftLogUI : MonoBehaviour
{
    const string ShownNight = "log_shown_night";
    const int FirstAutoNight = 2;

    public static ShiftLogUI instance { get; private set; }

    [SerializeField] TextAsset dataFile;

    [Header("Nút trên HUD")]
    [SerializeField] Button openButton;
    [Tooltip("Không bắt buộc. Dấu báo có nhiệm vụ vừa xong hoặc ghi chú mới.")]
    [SerializeField] GameObject newBadge;

    [Header("Bảng")]
    [SerializeField] GameObject window;
    [SerializeField] Button closeButton;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text dateText;
    [SerializeField] TMP_Text questText;
    [SerializeField] TMP_Text noteText;

    [Header("Ký hiệu")]
    [Tooltip("Ký tự có trong font, hoặc hình trong Sprite Asset của dòng chữ.")]
    [SerializeField] string requiredMark = "★";
    [SerializeField] string doneMark = "✓";
    [SerializeField] string todoMark = "○";
    [SerializeField] string noNotesText = "Chưa có ghi chú.";
    [SerializeField] string carriedTitle = "Việc còn lại từ ca trước";

    [Header("Ca 5, khi chỉ còn đường lên tầng 13")]
    [SerializeField] string onlyWayNote = "Chữ trong sổ nhòe hết, không đọc được nữa. Chỉ còn tiếng thang máy đang chờ.";
    [Range(0, 1)] [SerializeField] float blurSoftness = 1f;
    [Range(0, 1)] [SerializeField] float blurAlpha = 0.45f;

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] int shownNight;
    [SerializeField] List<string> doneQuests = new List<string>();
    [SerializeField] int shownNotes;

    ShiftLogData data;
    string lastSignature;

    public bool isOpen => window.activeSelf;

    // Biến night chưa đặt (bằng 0) thì coi là ca 1, để sổ vẫn dùng được trong scene thử.
    static int CurrentNight => Mathf.Clamp(DialogueVariables.Get("night"), 1, 5);

    void Awake()
    {
        instance = this;
        data = ShiftLogData.FromJson(dataFile, this);
        openButton.onClick.AddListener(Toggle);
        closeButton.onClick.AddListener(Close);
        window.SetActive(false);
        if (newBadge != null)
            newBadge.SetActive(false);
        lastSignature = Signature();
        DialogueVariables.Changed += OnVariableChanged;
    }

    IEnumerator Start()
    {
        int night = DialogueVariables.Get("night");
        // Ca mới luôn bắt đầu ở sảnh lúc 22:00.
        if (SceneManager.GetActiveScene().name != RoomTravel.Lobby || ShiftTime.Minutes > 0)
            yield break;
        if (night < FirstAutoNight || DialogueVariables.Get(ShownNight) == night)
            yield break;
        // Chờ qua khung hình đầu để SceneFader kịp phủ màn đen, rồi chờ màn hình sáng hẳn.
        yield return null;
        while ((SceneFader.instance != null && SceneFader.instance.IsCovering) || PauseMenu.IsOpen || Hotspot.IsBusy())
            yield return null;
        DialogueVariables.Set(ShownNight, night);
        Open();
    }

    void OnDestroy()
    {
        DialogueVariables.Changed -= OnVariableChanged;
        UIWindow.Closed(this);
    }

    void Update()
    {
        // Hộp thoại nằm đè lên nút, nên đang nói thì ẩn nút.
        openButton.gameObject.SetActive(DialogueRunner.instance == null || !DialogueRunner.instance.isRunning);

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;
        if (keyboard.jKey.wasPressedThisFrame)
            Toggle();
        else if (keyboard.escapeKey.wasPressedThisFrame)
            Close();
    }

    public void Toggle()
    {
        if (isOpen)
            Close();
        else
            Open();
    }

    public void Open()
    {
        // Đang nói chuyện thì hộp thoại giữ màn hình, giống túi đồ.
        if (PauseMenu.IsOpen || (DialogueRunner.instance != null && DialogueRunner.instance.isRunning))
            return;
        UIWindow.Opened(this, Close);
        window.SetActive(true);
        if (newBadge != null)
            newBadge.SetActive(false);
        Refresh();
    }

    public void Close()
    {
        window.SetActive(false);
        UIWindow.Closed(this);
    }

    void OnVariableChanged(string variable, int from, int to)
    {
        string signature = Signature();
        if (signature == lastSignature)
            return;
        lastSignature = signature;
        if (isOpen)
            Refresh();
        else if (newBadge != null)
            newBadge.SetActive(true);
    }

    // Tóm tắt những gì sổ đang hiện: đổi ca, xong hay khóa nhiệm vụ, thêm ghi chú đều làm chuỗi này đổi.
    string Signature()
    {
        int night = CurrentNight;
        var sb = new StringBuilder().Append(night).Append('|');
        foreach (ShiftQuest quest in ShownQuests(night))
            sb.Append(quest.IsDone ? 'x' : quest.IsLocked ? 'k' : '-');
        return sb.Append('|').Append(data.NotesOf(night).Count).Append(Floor13.IsOnlyWay ? "!" : "").ToString();
    }

    List<ShiftQuest> ShownQuests(int night)
    {
        List<ShiftQuest> shown = data.QuestsOf(night);
        shown.AddRange(data.CarriedTo(night));
        return shown;
    }

    void Refresh()
    {
        shownNight = CurrentNight;
        ShiftNight entry = data.NightOf(shownNight);
        titleText.text = "Ca " + shownNight + ": " + entry.name;
        dateText.text = entry.date;

        doneQuests.Clear();
        var quests = new StringBuilder();
        bool carriedTitleShown = false;
        foreach (ShiftQuest quest in ShownQuests(shownNight))
        {
            bool carried = quest.night < shownNight;
            if (carried && !carriedTitleShown)
            {
                carriedTitleShown = true;
                quests.AppendLine().AppendLine("<indent=3.4em>" + carriedTitle + "</indent>");
            }
            // Việc dồn từ ca trước không chặn ký sổ nên không còn dấu sao.
            // Ký hiệu ○ và ✓ rộng khác nhau, nên dấu sao và tên đặt ở vị trí cố định cho thẳng cột.
            string star = "<pos=1.5em>" + (quest.required && !carried ? requiredMark : "") + "<indent=3.4em>";
            if (quest.IsDone)
            {
                doneQuests.Add(quest.id);
                quests.AppendLine(doneMark + star + "<s>" + quest.title + "</s></indent>");
            }
            else if (quest.IsLocked)
            {
                quests.AppendLine("<color=#7A6A58>" + todoMark + star + "<s>" + quest.title + "</s>  " +
                                  quest.lockedText + "</indent></color>");
            }
            else
            {
                quests.AppendLine(todoMark + star + quest.title + "</indent>");
            }
        }
        bool onlyWay = Floor13.IsOnlyWay;
        questText.text = onlyWay ? SmudgedQuests() : quests.ToString().TrimEnd();
        BlurQuests(onlyWay);

        List<ShiftNote> notes = data.NotesOf(shownNight);
        shownNotes = notes.Count;
        var noteLines = new StringBuilder();
        foreach (ShiftNote note in notes)
            noteLines.AppendLine("- " + note.text);
        noteText.text = notes.Count > 0 ? noteLines.ToString().TrimEnd() : noNotesText;
        if (onlyWay)
            noteText.text = onlyWayNote;
    }

    // Shader chữ chỉ làm mờ được chút ít, vẫn đọc ra. Nên đảo lộn chữ cái trước rồi mới làm mờ.
    string SmudgedQuests()
    {
        var smudged = new StringBuilder();
        foreach (ShiftQuest quest in ShownQuests(shownNight))
        {
            string letters = quest.title.Replace(" ", "");
            for (int i = 0; i < quest.title.Length; i++)
                smudged.Append(quest.title[i] == ' ' ? ' ' : letters[(i * 7 + 3) % letters.Length]);
            smudged.AppendLine();
        }
        return smudged.ToString();
    }

    // fontMaterial là bản sao riêng của dòng chữ này, nên chữ ở chỗ khác không bị nhòe theo.
    void BlurQuests(bool blurred)
    {
        questText.fontMaterial.SetFloat(ShaderUtilities.ID_OutlineSoftness, blurred ? blurSoftness : 0);
        questText.alpha = blurred ? blurAlpha : 1;
    }
}
