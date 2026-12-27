using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Sổ ca trên màn hình: nút trên HUD (hoặc phím J) mở bảng liệt kê nhiệm vụ của ca hiện tại và các ghi chú.
// Người chơi tự chọn thứ tự làm, nên sổ chỉ liệt kê, không dẫn đường.
// Khi có nhiệm vụ vừa xong hoặc ghi chú mới lúc sổ đang đóng, nút hiện dấu báo mới.
// Ca 5 tới 00:13 thì chữ nhiệm vụ nhòe đi, chỉ còn ghi chú trỏ về thang máy.
public class ShiftLogUI : MonoBehaviour
{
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
    [SerializeField] TMP_Text questText;
    [SerializeField] TMP_Text noteText;

    [Header("Ký hiệu")]
    [Tooltip("Font phải có ký tự này, nếu không TMP hiện ô vuông.")]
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
        titleText.text = "Sổ ca · " + data.TitleOf(shownNight);

        doneQuests.Clear();
        var quests = new StringBuilder();
        bool carriedTitleShown = false;
        foreach (ShiftQuest quest in ShownQuests(shownNight))
        {
            bool carried = quest.night < shownNight;
            if (carried && !carriedTitleShown)
            {
                carriedTitleShown = true;
                quests.AppendLine().AppendLine(carriedTitle);
            }
            // Việc dồn từ ca trước không chặn ký sổ nên không còn dấu sao.
            // Ký hiệu ○ và ✓ rộng khác nhau, nên dấu sao và tên đặt ở vị trí cố định cho thẳng cột.
            string star = "<pos=1.4em>" + (quest.required && !carried ? requiredMark : "") + "<indent=2.8em>";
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
        bool onlyWay = Floor13.IsOnlyWay;
        questText.text = onlyWay ? SmudgedQuests() : quests.ToString();
        BlurQuests(onlyWay);

        List<ShiftNote> notes = data.NotesOf(shownNight);
        shownNotes = notes.Count;
        var noteLines = new StringBuilder();
        foreach (ShiftNote note in notes)
            noteLines.AppendLine("- " + note.text);
        noteText.text = notes.Count > 0 ? noteLines.ToString() : noNotesText;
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
