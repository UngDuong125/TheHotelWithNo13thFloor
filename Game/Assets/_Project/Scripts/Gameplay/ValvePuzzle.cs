using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// P07: mở năm van theo đường nước chảy từ bình ra ống chính. HT16 kết thúc bằng sự kiện puzzle_P07 thì bảng mở ra.
// Mở đúng van nào thì nước chảy tới van kế tiếp. Mở sai thì hơi xì ra, mọi van đóng lại.
public class ValvePuzzle : MonoBehaviour
{
    const string OpenEvent = "puzzle_P07";
    const string Done = "p07_done";
    const string QuestDone = "q3_3_done";
    // EV08: Châu xuống hầm một mình, nên không hiện chân dung Tuấn.
    const string TuanVanished = "ev08_seen";

    [SerializeField] GameObject panel;
    [SerializeField] PuzzleFrame frame;
    [Tooltip("Van 1 đến 5, từ trái sang phải.")]
    [SerializeField] List<Button> valves = new List<Button>();
    [SerializeField] List<int> solution = new List<int> { 2, 4, 1, 5, 3 };
    [Tooltip("Sáu đoạn nước: từ bình tới van đầu, giữa các van, rồi ra ống chính.")]
    [SerializeField] List<GameObject> flows = new List<GameObject>();
    [SerializeField] Button leaveButton;

    [Header("Thoại")]
    [Tooltip("Nói HT16_v1 lần đầu, sau đó bấm vào van thì mở thẳng bảng.")]
    [SerializeField] NonPlayerCharacter intro;
    [SerializeField] DialogueScene introScene;
    [Tooltip("HT16_v1_sau: trao xà beng I17, khăn len M09 và xong Q3-3.")]
    [SerializeField] DialogueScene solvedScene;

    [Header("Hình và tiếng")]
    [SerializeField] Color openColor = new Color(0.65f, 0.85f, 1f);
    [SerializeField] float turnTime = 0.35f;
    [SerializeField] float solvedDelay = 0.8f;
    [SerializeField] AudioClip turnSound;
    [SerializeField] AudioClip steamSound;
    [SerializeField] AudioClip flowSound;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] int opened;

    DialogueRunner runner;
    bool busy;
    bool openAfterDialogue;

    void Awake()
    {
        if (valves.Count != solution.Count || flows.Count != solution.Count + 1)
            Debug.LogWarning("P07 cần số van bằng lời giải, và nhiều hơn một đoạn nước.", this);
        for (int i = 0; i < valves.Count; i++)
        {
            int number = i + 1;
            valves[i].onClick.AddListener(() => Turn(number));
        }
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

    void OnGameEvent(string gameEvent)
    {
        if (gameEvent == OpenEvent)
            openAfterDialogue = true;
    }

    void OnDialogueFinished()
    {
        if (!openAfterDialogue)
            return;
        openAfterDialogue = false;
        panel.SetActive(true);
    }

    // Hotspot dãy van gọi.
    public void OpenFromHotspot()
    {
        if (DialogueVariables.Get(Done) != 0)
            GiveReward();
        else if (DialogueVariables.Get(NonPlayerCharacter.PlayedVariable(introScene)) == 0)
            intro.Talk();
        else
            panel.SetActive(true);
    }

    void Turn(int number)
    {
        if (busy || solution.IndexOf(number) < opened)
            return;
        StartCoroutine(TurnValve(number));
    }

    IEnumerator TurnValve(int number)
    {
        busy = true;
        bool right = solution[opened] == number;
        SoundPlayer.Play(turnSound);
        Transform wheel = valves[number - 1].transform;
        for (float t = 0; t < turnTime; t += Time.deltaTime)
        {
            wheel.localScale = Vector3.one * (1 + 0.08f * Mathf.Sin(Mathf.PI * t / turnTime));
            yield return null;
        }
        wheel.localScale = Vector3.one;

        if (right)
        {
            opened++;
            Refresh();
            if (opened == solution.Count)
            {
                SoundPlayer.Play(flowSound);
                yield return new WaitForSeconds(solvedDelay);
                busy = false;
                frame.MarkSolved();
                GiveReward();
                yield break;
            }
        }
        else
        {
            SoundPlayer.Play(steamSound);
            frame.RegisterFail();
            opened = 0;
            Refresh();
        }
        busy = false;
    }

    void Refresh()
    {
        for (int i = 0; i < flows.Count; i++)
            flows[i].SetActive(i <= opened);
        for (int i = 0; i < valves.Count; i++)
            valves[i].image.color = solution.IndexOf(i + 1) < opened ? openColor : Color.white;
    }

    // On Skipped của PuzzleFrame cũng gọi, để bỏ qua vẫn xong Q3-3.
    public void GiveReward()
    {
        panel.SetActive(false);
        if (DialogueVariables.Get(QuestDone) == 0)
            DialogueRunner.instance.StartDialogue(solvedScene, DialogueVariables.Get(TuanVanished) == 0 ? "Tuấn" : null);
    }
}
