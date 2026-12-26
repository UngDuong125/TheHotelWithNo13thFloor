using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Sổ ca trên màn hình: nút trên HUD (hoặc phím J) mở bảng liệt kê nhiệm vụ của ca hiện tại và các ghi chú.
// Người chơi tự chọn thứ tự làm, nên sổ chỉ liệt kê, không dẫn đường.
// Khi có nhiệm vụ vừa xong hoặc ghi chú mới lúc sổ đang đóng, nút hiện dấu báo mới.
public class ShiftLogUI : MonoBehaviour
{
    [SerializeField] TextAsset dataFile;

    [Header("Nút trên HUD")]
    [SerializeField] Button openButton;
    [Tooltip("Không bắt buộc. Dấu báo có nhiệm vụ vừa xong hoặc ghi chú mới.")]
    [SerializeField] GameObject newBadge;

    [Header("Bảng")]
    [SerializeField] GameObject window;
    [SerializeField] Button closeButton;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text questText;
    [SerializeField] TMP_Text noteText;

    [Header("Ký hiệu")]
    [Tooltip("Font phải có ký tự này, nếu không TMP hiện ô vuông.")]
    [SerializeField] string requiredMark = "★";
    [SerializeField] string doneMark = "✓";
    [SerializeField] string todoMark = "○";
    [SerializeField] string noNotesText = "Chưa có ghi chú.";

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
        data = ShiftLogData.FromJson(dataFile, this);
        openButton.onClick.AddListener(Toggle);
        closeButton.onClick.AddListener(Close);
        window.SetActive(false);
        if (newBadge != null)
            newBadge.SetActive(false);
        lastSignature = Signature();
        DialogueVariables.Changed += OnVariableChanged;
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
        if (DialogueRunner.instance != null && DialogueRunner.instance.isRunning)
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
        foreach (ShiftQuest quest in data.QuestsOf(night))
            sb.Append(quest.IsDone ? 'x' : quest.IsLocked ? 'k' : '-');
        return sb.Append('|').Append(data.NotesOf(night).Count).ToString();
    }

    void Refresh()
    {
        shownNight = CurrentNight;
        titleText.text = "Sổ ca · " + data.TitleOf(shownNight);

        doneQuests.Clear();
        var quests = new StringBuilder();
        foreach (ShiftQuest quest in data.QuestsOf(shownNight))
        {
            // Ký hiệu ○ và ✓ rộng khác nhau, nên dấu sao và tên đặt ở vị trí cố định cho thẳng cột.
            string star = "<pos=1.4em>" + (quest.required ? requiredMark : "") + "<indent=2.8em>";
            string label = quest.id + " " + quest.title;
            if (quest.IsDone)
            {
                doneQuests.Add(quest.id);
                quests.AppendLine(doneMark + star + "<s>" + label + "</s></indent>");
            }
            else if (quest.IsLocked)
            {
                quests.AppendLine("<color=#888888>" + todoMark + star + "<s>" + label + "</s>  " +
                                  quest.lockedText + "</indent></color>");
            }
            else
            {
                quests.AppendLine(todoMark + star + label + "</indent>");
            }
        }
        questText.text = quests.ToString();

        List<ShiftNote> notes = data.NotesOf(shownNight);
        shownNotes = notes.Count;
        var noteLines = new StringBuilder();
        foreach (ShiftNote note in notes)
            noteLines.AppendLine("- " + note.text);
        noteText.text = notes.Count > 0 ? noteLines.ToString() : noNotesText;
    }
}
