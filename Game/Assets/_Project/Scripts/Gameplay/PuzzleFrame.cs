using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Phần chung của mọi câu đố: gợi ý 3 cấp và nút "Bỏ qua tạm". Đặt trên gốc bảng câu đố.
// Script riêng của câu đố chỉ cần gọi RegisterFail() khi người chơi làm sai và MarkSolved() khi đúng,
// rồi nối On Skipped tới hàm trao phần thưởng, để bỏ qua cũng nhận đủ đồ như khi giải được.
// Gợi ý: G1 nhắc nơi cần xem, G2 nhắc loại manh mối, G3 chỉ cách làm. Dùng G3 tốn 10 phút và được ghi lại.
// Không câu đố nào chặn hẳn: sai liên tiếp đủ số lần thì hiện nút Bỏ qua tạm, trừ P09-P11 và P13.
// Biến (với puzzleId P04): p04_done, p04_fails, p04_hints, p04_hint3_used, p04_skipped.
public class PuzzleFrame : MonoBehaviour
{
    [SerializeField] string puzzleId = "P01";
    [Tooltip("Data/Puzzles/puzzle_hints.json: gợi ý G1-G3, số phút và quyền bỏ qua của P01-P13, lấy theo Puzzle Id.")]
    [SerializeField] TextAsset hintsFile;
    [SerializeField] Button hintButton;
    [SerializeField] TMP_Text hintButtonLabel;
    [SerializeField] TMP_Text hintText;
    [Tooltip("Không bắt buộc. Nền tối sau dòng gợi ý, chỉ hiện khi đã có gợi ý.")]
    [SerializeField] GameObject hintBackground;
    [Tooltip("Số giây phải chờ trước khi xem gợi ý cấp tiếp theo.")]
    [SerializeField] float hintCooldown = 30f;

    [SerializeField] int failsBeforeSkip = 3;
    [SerializeField] Button skipButton;
    [Tooltip("Trao phần thưởng khi bỏ qua, thường là cùng hàm script câu đố gọi khi giải đúng.")]
    [SerializeField] UnityEvent onSkipped;

    [Header("Tiếng (không bắt buộc, câu đố có tiếng riêng thì để trống)")]
    [SerializeField] AudioClip failSound;
    [SerializeField] AudioClip solvedSound;

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] int fails;
    [SerializeField] int hintsShown;
    [SerializeField] bool done;
    [SerializeField] float cooldownLeft;
    [SerializeField] List<string> hints = new List<string>();
    [SerializeField] bool canSkip;
    [SerializeField] int solveMinutes;

    static PuzzleFrame open;

    // Có một bảng câu đố đang bật, không ai được bắt chuyện giữa chừng.
    public static bool IsOpen => open != null;

    public bool IsDone => DialogueVariables.Get(Var("done")) != 0;

    public bool IsLastHintUsed => DialogueVariables.Get(Var("hint3_used")) != 0;

    string Var(string suffix) => puzzleId.ToLowerInvariant() + "_" + suffix;

    [Serializable]
    class HintsData
    {
        public List<Entry> puzzles = new List<Entry>();
    }

    [Serializable]
    class Entry
    {
        public string id;
        public int solveMinutes;
        public bool canSkip;
        public List<string> hints = new List<string>();
    }

    void Awake()
    {
        LoadHints();
        if (hints.Count != 3 || hints.Exists(string.IsNullOrEmpty))
            Debug.LogWarning(puzzleId + " cần đủ 3 gợi ý G1, G2, G3.", this);
        hintButton.onClick.AddListener(ShowNextHint);
        skipButton.onClick.AddListener(Skip);
    }

    void LoadHints()
    {
        hints.Clear();
        if (hintsFile == null)
        {
            Debug.LogWarning(puzzleId + " chưa gán file gợi ý.", this);
            return;
        }
        Entry entry = JsonUtility.FromJson<HintsData>(hintsFile.text).puzzles.Find(
            p => string.Equals(p.id, puzzleId, StringComparison.OrdinalIgnoreCase));
        if (entry == null)
            return;
        hints.AddRange(entry.hints);
        canSkip = entry.canSkip;
        solveMinutes = entry.solveMinutes;
    }

    // Bảng câu đố được bật lên: hiện lại gợi ý đã xem lần trước để người chơi khỏi phải nhớ.
    void OnEnable()
    {
        open = this;
        int shown = Mathf.Min(DialogueVariables.Get(Var("hints")), hints.Count);
        hintText.text = shown > 0 ? "Gợi ý " + shown + ": " + hints[shown - 1] : "";
        Refresh();
    }

    void OnDisable()
    {
        if (open == this)
            open = null;
    }

    void Update()
    {
        if (cooldownLeft > 0)
        {
            cooldownLeft -= Time.unscaledDeltaTime;
            Refresh();
        }
    }

    public void RegisterFail()
    {
        if (IsDone)
            return;
        SoundPlayer.Play(failSound);
        DialogueVariables.Set(Var("fails"), DialogueVariables.Get(Var("fails")) + 1);
        Refresh();
    }

    public void MarkSolved()
    {
        if (IsDone)
            return;
        SoundPlayer.Play(solvedSound);
        DialogueVariables.Set(Var("done"), 1);
        ShiftTime.Advance(solveMinutes, puzzleId);
        Refresh();
    }

    void Skip()
    {
        if (!SkipAvailable())
            return;
        DialogueVariables.Set(Var("skipped"), 1);
        MarkSolved();
        onSkipped.Invoke();
    }

    void ShowNextHint()
    {
        // P09 để nút Gợi ý ngoài bảng câu đố, nên nút còn bấm được khi bảng đang tắt.
        if (!isActiveAndEnabled)
            return;
        int shown = DialogueVariables.Get(Var("hints"));
        if (cooldownLeft > 0 || shown >= hints.Count)
            return;
        shown++;
        DialogueVariables.Set(Var("hints"), shown);
        if (shown == hints.Count)
        {
            DialogueVariables.Set(Var("hint3_used"), 1);
            ShiftTime.Advance(ShiftTime.LastHint, "gợi ý cấp 3 của " + puzzleId);
        }
        hintText.text = "Gợi ý " + shown + ": " + hints[shown - 1];
        if (shown < hints.Count)
            cooldownLeft = hintCooldown;
        Refresh();
    }

    bool SkipAvailable() => canSkip && !IsDone && DialogueVariables.Get(Var("fails")) >= failsBeforeSkip;

    void Refresh()
    {
        fails = DialogueVariables.Get(Var("fails"));
        hintsShown = DialogueVariables.Get(Var("hints"));
        done = IsDone;

        if (hintBackground != null)
            hintBackground.SetActive(hintsShown > 0);
        skipButton.gameObject.SetActive(SkipAvailable());
        hintButton.interactable = !done && hintsShown < hints.Count && cooldownLeft <= 0;
        if (hintsShown >= hints.Count)
            hintButtonLabel.text = "Gợi ý (hết)";
        else if (cooldownLeft > 0)
            hintButtonLabel.text = "Gợi ý (" + Mathf.CeilToInt(cooldownLeft) + " giây)";
        else
        {
            int next = hintsShown + 1;
            string cost = next == hints.Count ? " (tốn " + ShiftTime.LastHint + " phút)" : "";
            hintButtonLabel.text = "Gợi ý " + next + "/" + hints.Count + cost;
        }
    }
}
