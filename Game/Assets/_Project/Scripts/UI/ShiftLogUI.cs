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
// Nhiệm vụ vừa xong, ghi chú mới mà chưa mở sổ xem thì nút hiện dấu báo mới, mở sổ ra những dòng đó nổi màu.
// Dòng nào đã xem ở trạng thái nào thì nhớ bằng biến log_seen_*, nên sang phòng khác hay tải bản lưu vẫn đúng.
// Từ ca 2, đầu mỗi ca sổ tự mở một lần để báo việc mới. Ca 1 thì Hạnh giao việc nên không tự mở.
// Ca 5 tới 00:13 thì chữ nhiệm vụ nhòe đi, chỉ còn ghi chú trỏ về thang máy.
public class ShiftLogUI : MonoBehaviour
{
    const string ShownNight = "log_shown_night";
    const int FirstAutoNight = 2;
    const string SeenPrefix = "log_seen_";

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

    [Header("Dòng vừa thay đổi")]
    [SerializeField] Color newColor = new Color32(179, 54, 31, 255);
    [Tooltip("Nhấp nháy bấy nhiêu giây rồi về màu thường. Bật Giảm nhấp nháy thì giữ màu nổi tới khi đóng sổ.")]
    [SerializeField] float highlightTime = 4f;
    [SerializeField] float pulsesPerSecond = 1.2f;

    [Header("Ca 5, khi chỉ còn đường lên tầng 13")]
    [SerializeField] string onlyWayNote = "Chữ trong sổ nhòe hết, không đọc được nữa. Chỉ còn tiếng thang máy đang chờ.";
    [Tooltip("Thay câu trên khi Châu đã lên tới tầng 13.")]
    [SerializeField] string trueFloorNote = "Chữ trong sổ nhòe hết, không đọc được nữa. Chỉ còn mười ba cái ô trước mặt.";
    [Range(0, 1)] [SerializeField] float blurSoftness = 1f;
    [Range(0, 1)] [SerializeField] float blurAlpha = 0.45f;

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] int shownNight;
    [SerializeField] List<string> doneQuests = new List<string>();
    [SerializeField] int shownNotes;
    [SerializeField] List<string> newLines = new List<string>();

    ShiftLogData data;
    string lastSignature;
    float openedAt;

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
            newBadge.SetActive(HasUnseen());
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

        if (isOpen && newLines.Count > 0)
        {
            if (!GameSettings.ReduceFlicker && Time.unscaledTime - openedAt > highlightTime)
                newLines.Clear();
            Refresh();
        }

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
        openedAt = Time.unscaledTime;
        newLines.Clear();
        MarkSeen();
        Refresh();
    }

    public void Close()
    {
        newLines.Clear();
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
        {
            openedAt = Time.unscaledTime;
            MarkSeen();
            Refresh();
        }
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

    static string SeenKey(ShiftQuest quest) => SeenPrefix + quest.id.ToLowerInvariant().Replace('-', '_');

    string SeenKey(ShiftNote note) => SeenPrefix + "note_" + data.notes.IndexOf(note);

    // 0 là chưa xem, nên trạng thái bắt đầu từ 1.
    static int StateOf(ShiftQuest quest) => quest.IsDone ? 2 : quest.IsLocked ? 3 : 1;

    // Ca này chưa mở sổ lần nào thì mọi dòng đều mới, làm nổi hết cũng như không.
    bool IsFirstLook(int night) => data.QuestsOf(night).TrueForAll(q => DialogueVariables.Get(SeenKey(q)) == 0);

    bool HasUnseen()
    {
        int night = CurrentNight;
        if (IsFirstLook(night))
            return false;
        return ShownQuests(night).Exists(q => DialogueVariables.Get(SeenKey(q)) != StateOf(q))
            || data.NotesOf(night).Exists(n => DialogueVariables.Get(SeenKey(n)) == 0);
    }

    void MarkSeen()
    {
        int night = CurrentNight;
        bool firstLook = IsFirstLook(night);
        foreach (ShiftQuest quest in ShownQuests(night))
            MarkSeen(SeenKey(quest), StateOf(quest), firstLook);
        foreach (ShiftNote note in data.NotesOf(night))
            MarkSeen(SeenKey(note), 1, firstLook);
    }

    void MarkSeen(string key, int state, bool firstLook)
    {
        if (DialogueVariables.Get(key) == state)
            return;
        DialogueVariables.Set(key, state);
        if (!firstLook && !newLines.Contains(key))
            newLines.Add(key);
    }

    string Highlight(string key, string line, Color normal)
    {
        if (!newLines.Contains(key))
            return line;
        float wave = GameSettings.ReduceFlicker
            ? 1 : 0.5f + 0.5f * Mathf.Cos((Time.unscaledTime - openedAt) * pulsesPerSecond * 2 * Mathf.PI);
        string color = ColorUtility.ToHtmlStringRGB(Color.Lerp(normal, newColor, wave));
        return "<color=#" + color + ">" + line + "</color>";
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
                quests.AppendLine(Highlight(SeenKey(quest), doneMark + star + "<s>" + quest.title + "</s></indent>", questText.color));
            }
            else if (quest.IsLocked)
            {
                quests.AppendLine("<color=#7A6A58>" + Highlight(SeenKey(quest), todoMark + star + "<s>" + quest.title + "</s>  " +
                                  quest.lockedText + "</indent>", questText.color) + "</color>");
            }
            else
            {
                quests.AppendLine(Highlight(SeenKey(quest), todoMark + star + quest.title + "</indent>", questText.color));
            }
        }
        bool onlyWay = Floor13.IsOnlyWay;
        questText.text = onlyWay ? SmudgedQuests() : quests.ToString().TrimEnd();
        BlurQuests(onlyWay);

        List<ShiftNote> notes = data.NotesOf(shownNight);
        shownNotes = notes.Count;
        var noteLines = new StringBuilder();
        foreach (ShiftNote note in notes)
            noteLines.AppendLine(Highlight(SeenKey(note), "- " + note.text, noteText.color));
        noteText.text = notes.Count > 0 ? noteLines.ToString().TrimEnd() : noNotesText;
        if (onlyWay)
            noteText.text = DialogueVariables.Get("floor") == 13 ? trueFloorNote : onlyWayNote;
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
