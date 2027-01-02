using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Bảng manh mối: nút trên HUD (hoặc phím M) mở bảng gồm các manh mối đã có và 5 ô sự thật.
// Người chơi bấm chọn từ hai manh mối trở lên rồi bấm Nối. Nếu cả nhóm cùng chứng minh một sự thật
// thì sự thật đó được xác nhận (truth_Tn = 1). Nối sai không bị trừ gì.
// Manh mối mới hoặc sự thật mới (kể cả do hội thoại đặt) đều hiện một dòng NoticeUI.
public class ClueBoardUI : MonoBehaviour
{
    public static ClueBoardUI instance { get; private set; }

    [SerializeField] TextAsset dataFile;

    [Header("Nút trên HUD")]
    [SerializeField] Button openButton;
    [Tooltip("Không bắt buộc. Dấu báo có manh mối mới.")]
    [SerializeField] GameObject newBadge;

    [Header("Bảng")]
    [SerializeField] GameObject window;
    [SerializeField] Button closeButton;
    [Tooltip("Nơi chứa nút manh mối, nên có Vertical hoặc Grid Layout Group.")]
    [SerializeField] RectTransform clueContainer;
    [Tooltip("Một Button có TMP_Text con. Mỗi manh mối đã có sinh một bản.")]
    [SerializeField] Button clueButtonPrefab;
    [SerializeField] TMP_Text detailText;
    [Tooltip("Ảnh nhỏ của manh mối vừa chọn, bấm vào để xem ảnh lớn. Ẩn khi manh mối không có ảnh.")]
    [SerializeField] Button pictureButton;
    [SerializeField] Image pictureThumbnail;
    [SerializeField] ClueImageUI clueImage;
    [Tooltip("Năm dòng theo thứ tự T1 đến T5.")]
    [SerializeField] List<TMP_Text> truthTexts = new List<TMP_Text>();
    [SerializeField] Button linkButton;
    [SerializeField] TMP_Text linkResultText;
    [SerializeField] Color normalColor = Color.white;
    [SerializeField] Color selectedColor = new Color32(255, 214, 110, 255);

    [Header("Âm thanh")]
    [SerializeField] AudioClip clueSound;
    [SerializeField] AudioClip truthSound;

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] List<string> selectedClues = new List<string>();
    [SerializeField] int foundCount;

    ClueBoardData data;
    ClueEntry shownClue;
    readonly Dictionary<string, Button> buttons = new Dictionary<string, Button>();

    public bool isOpen => window.activeSelf;

    void Awake()
    {
        instance = this;
        data = ClueBoardData.FromJson(dataFile, this);
        if (truthTexts.Count != data.truths.Count)
            Debug.LogWarning("Bảng manh mối có " + truthTexts.Count + " dòng sự thật, dữ liệu có " + data.truths.Count + ".", this);
        openButton.onClick.AddListener(Toggle);
        closeButton.onClick.AddListener(Close);
        linkButton.onClick.AddListener(Link);
        pictureButton.onClick.AddListener(() => clueImage.Show(shownClue, true));
        pictureButton.gameObject.SetActive(false);
        window.SetActive(false);
        if (newBadge != null)
            newBadge.SetActive(false);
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
        if (keyboard.mKey.wasPressedThisFrame)
            Toggle();
        else if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (clueImage.isOpen)
                clueImage.Close();
            else
                Close();
        }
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
        if (PauseMenu.IsOpen || (DialogueRunner.instance != null && DialogueRunner.instance.isRunning))
            return;
        UIWindow.Opened(this, Close);
        window.SetActive(true);
        if (newBadge != null)
            newBadge.SetActive(false);
        linkResultText.text = "";
        Refresh();
    }

    public void Close()
    {
        if (isOpen)
            clueImage.Close();
        window.SetActive(false);
        UIWindow.Closed(this);
    }

    // Hotspot gọi với biến vừa đặt. Không phải biến manh mối hoặc manh mối chưa có ảnh thì thôi.
    public void ShowPictureOf(string variable)
    {
        ClueEntry clue = data.clues.Find(c => c.Variable == variable);
        if (clue != null && clueImage.Find(clue.id) != null)
            clueImage.Show(clue, false);
    }

    void OnVariableChanged(string variable, int from, int to)
    {
        if (from != 0 || to == 0)
            return;
        if (variable.StartsWith("clue_"))
        {
            ClueEntry clue = data.FindClue(variable.Substring("clue_".Length));
            if (clue == null)
            {
                Debug.LogWarning("Biến " + variable + " không có trong dữ liệu Bảng manh mối.", this);
                return;
            }
            SoundPlayer.Play(clueSound);
            NoticeUI.Show("Manh mối mới: " + clue.title);
            if (newBadge != null && !isOpen)
                newBadge.SetActive(true);
        }
        else if (variable.StartsWith("truth_"))
        {
            TruthEntry truth = data.truths.Find(t => t.Variable == variable);
            SoundPlayer.Play(truthSound);
            NoticeUI.Show("Đã xác nhận sự thật: " + (truth != null ? truth.title : variable));
        }
        else
        {
            return;
        }
        if (isOpen)
            Refresh();
    }

    void Refresh()
    {
        foreach (Transform child in clueContainer)
            Destroy(child.gameObject);
        buttons.Clear();

        List<ClueEntry> found = data.FoundClues();
        foundCount = found.Count;
        selectedClues.RemoveAll(id => found.Find(c => c.id == id) == null);
        foreach (ClueEntry clue in found)
        {
            Button button = Instantiate(clueButtonPrefab, clueContainer);
            button.GetComponentInChildren<TMP_Text>().text = clue.title;
            ClueEntry target = clue;
            button.onClick.AddListener(() => ToggleClue(target));
            buttons[clue.id] = button;
            Paint(clue.id);
        }
        if (found.Count == 0)
            detailText.text = "Chưa có manh mối nào.";
        else if (shownClue == null)
            detailText.text = "Bấm vào một manh mối để xem nó tìm thấy ở đâu.";

        for (int i = 0; i < truthTexts.Count && i < data.truths.Count; i++)
        {
            TruthEntry truth = data.truths[i];
            // Chưa xác nhận thì không hiện tên sự thật, tránh lộ cốt truyện.
            truthTexts[i].text = truth.IsConfirmed
                ? "✓ " + truth.id + " · " + truth.title + "\n<size=80%>" + truth.summary + "</size>"
                : truth.id + " · Chưa xác nhận";
        }
    }

    void ToggleClue(ClueEntry clue)
    {
        if (!selectedClues.Remove(clue.id))
            selectedClues.Add(clue.id);
        Paint(clue.id);
        shownClue = clue;
        Sprite picture = clueImage.Find(clue.id);
        pictureButton.gameObject.SetActive(picture != null);
        pictureThumbnail.sprite = picture;
        detailText.text = clue.title + "\n<size=35%> \n</size><size=80%>Tìm thấy ở: " + clue.source + "</size>";
        linkResultText.text = "";
    }

    void Paint(string id)
    {
        if (buttons.TryGetValue(id, out Button button))
            button.image.color = selectedClues.Contains(id) ? selectedColor : normalColor;
    }

    void Link()
    {
        if (selectedClues.Count < 2)
        {
            linkResultText.text = "Chọn ít nhất hai manh mối để nối.";
            return;
        }
        TruthEntry truth = data.TruthLinkedBy(selectedClues);
        if (truth == null)
        {
            linkResultText.text = "Những manh mối này chưa nói lên điều gì chung.";
            return;
        }
        selectedClues.Clear();
        DialogueVariables.Set(truth.Variable, 1);
        linkResultText.text = "✓ " + truth.title;
    }
}
