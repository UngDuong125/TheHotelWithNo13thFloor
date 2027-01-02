using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// P10 ở F13-B, giải ngay trên bàn trong phòng: thắp năm cây nến bằng hộp diêm, nghe giai điệu nhạc hộp rồi bấm nến theo đúng thứ tự.
// Nến sáng lên theo từng nốt nên tắt tiếng vẫn giải được. Bấm sai: nến tắt, mất Tỉnh táo, bấm lại từ đầu.
// Bóng Cháy vẫn đi tuần: bước sang góc khác hoặc bị chạm thì phải nghe và bấm lại, nhưng nến đã thắp còn nguyên.
public class CandlePuzzle : MonoBehaviour
{
    const string MatchItem = "I18";

    [SerializeField] BallroomRoom room;
    [Tooltip("Số thứ tự góc có bàn nến, tính từ 0.")]
    [SerializeField] int tableCorner = 1;
    [SerializeField] PuzzleFrame frame;
    [Tooltip("Nút Gợi ý cạnh nút Quan sát, cũng là Hint Button của Puzzle Frame.")]
    [SerializeField] GameObject hintIcon;
    [SerializeField] CandleRow row;
    [SerializeField] List<int> solution = new List<int> { 3, 1, 4, 2, 5 };
    [SerializeField] Button replayButton;
    [Tooltip("Ánh nến hồi Tỉnh táo.")]
    [SerializeField] GameObject warmLight;

    [Header("Khi chưa có diêm")]
    [TextArea] [SerializeField] string noMatchLine = "Nến nguội ngắt. Phải có diêm mới thắp được.";

    [Header("Khi sai")]
    [SerializeField] float sanityPenalty = 10;
    [Tooltip("Số giây nến tắt trước khi tự cháy lại.")]
    [SerializeField] float darkTime = 1.2f;

    [Header("Khi đúng")]
    [Tooltip("Bật khi giải xong: tủ thấp mở ra.")]
    [SerializeField] GameObject openCabinet;
    [SerializeField] BurnedShadow shadow;
    [SerializeField] KnockEvent knocks;
    [Tooltip("F13B_nhac_hop: trao M01 và C08.")]
    [SerializeField] DialogueScene rewardScene;
    [Tooltip("Lá thư mở ra đọc ngay khi nói xong.")]
    [SerializeField] string pictureToShow = "clue_C08";

    [Header("Âm thanh")]
    [SerializeField] AudioClip matchSound;
    [SerializeField] AudioClip candlesOutSound;
    [SerializeField] AudioClip cabinetSound;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] List<bool> lit = new List<bool>();
    [SerializeField] int step;
    [SerializeField] bool isBusy;

    DialogueRunner runner;
    bool showPicture;

    bool AllLit => !lit.Contains(false);
    bool IsHere => room.Current == tableCorner;

    void Awake()
    {
        if (row.Count != solution.Count)
            Debug.LogWarning("P10 cần số nến bằng độ dài lời giải.", this);
        for (int i = 0; i < row.Count; i++)
            lit.Add(false);
        row.Pressed += Press;
        replayButton.onClick.AddListener(Replay);
    }

    void OnEnable()
    {
        room.Turned += StartOver;
        Sanity.WasHit += StartOver;
    }

    void OnDisable()
    {
        room.Turned -= StartOver;
        Sanity.WasHit -= StartOver;
    }

    void Start()
    {
        runner = DialogueRunner.instance;
        runner.Finished += OnDialogueFinished;
        // Tải lại lúc đã giải xong thì không còn gì đi tuần nữa.
        if (frame.IsDone)
        {
            shadow.gameObject.SetActive(false);
            knocks.StopForGood();
        }
        Refresh();
    }

    void OnDestroy()
    {
        if (runner != null)
            runner.Finished -= OnDialogueFinished;
    }

    void StartOver()
    {
        StopAllCoroutines();
        isBusy = false;
        step = 0;
        Refresh();
        Replay();
    }

    void Press(int index)
    {
        // Nút vừa bấm giữ focus, phím Space qua câu thoại sẽ bấm lại nó.
        EventSystem.current.SetSelectedGameObject(null);
        if (isBusy || frame.IsDone || BallroomRoom.IsFrozen)
            return;
        if (!lit[index])
        {
            Light(index);
            return;
        }
        if (!AllLit)
            return;
        StartCoroutine(row.Ring(index));
        if (solution[step] != index + 1)
        {
            StartCoroutine(Fail());
            return;
        }
        step++;
        if (step == solution.Count)
            Solve();
    }

    void Light(int index)
    {
        if (!Inventory.Has(MatchItem))
        {
            NoticeUI.Show(noMatchLine);
            return;
        }
        SoundPlayer.Play(matchSound);
        lit[index] = true;
        Refresh();
        Replay();
    }

    void Replay()
    {
        EventSystem.current.SetSelectedGameObject(null);
        if (!isBusy && AllLit && IsHere && !frame.IsDone)
            StartCoroutine(PlayMelody());
    }

    IEnumerator PlayMelody()
    {
        isBusy = true;
        step = 0;
        yield return row.PlayMelody(this, solution);
        isBusy = false;
    }

    IEnumerator Fail()
    {
        isBusy = true;
        yield return new WaitForSeconds(row.NoteGap);
        SoundPlayer.Play(candlesOutSound);
        row.ShowAll(false);
        warmLight.SetActive(false);
        frame.RegisterFail();
        Sanity.instance.Penalize(sanityPenalty);
        yield return new WaitForSeconds(darkTime);
        StartOver();
    }

    void Solve()
    {
        frame.MarkSolved();
        SoundPlayer.Play(cabinetSound);
        shadow.Vanish();
        knocks.StopForGood();
        Refresh();
    }

    void Refresh()
    {
        bool solved = frame.IsDone;
        row.Show(lit, solved);
        warmLight.SetActive(AllLit || solved);
        replayButton.gameObject.SetActive(AllLit && !solved);
        openCabinet.SetActive(solved);
        frame.gameObject.SetActive(IsHere && !solved);
        hintIcon.SetActive(IsHere && !solved);
    }

    // Hotspot chiếc nhạc hộp trong tủ gọi.
    public void GiveReward()
    {
        Inventory.Remove(MatchItem);
        showPicture = true;
        runner.StartDialogue(rewardScene);
    }

    void OnDialogueFinished()
    {
        if (!showPicture)
            return;
        showPicture = false;
        ClueBoardUI.instance.ShowPictureOf(pictureToShow);
    }
}
