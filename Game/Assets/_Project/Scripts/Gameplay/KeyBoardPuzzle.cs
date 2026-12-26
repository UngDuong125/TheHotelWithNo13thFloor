using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// P01, the reception key board (Q1-3). The puzzle is a panel over the scene, driven by the dialogue events:
//   HT03 "Mở P01 ..."            -> after the guest's talk, open the board
//   a key is picked              -> play HT03_vN_dung (502) or HT03_vN_sai (any other key)
//   HT03_vN_sai "Thử lại P01"    -> after Hanh's glance, open the board again
//   HT03_vN_dung "Hoàn thành P01" -> done; the dialogue itself gives I04 and I08
// The board can also be opened from its hotspot while P01 has started and is not done (Open()).
// Variables written: p01_started, p01_done, p01_fails, p01_hints (0-3), p01_hint3_used; a wrong key costs shift minutes.
public class KeyBoardPuzzle : MonoBehaviour
{
    [Serializable]
    public class KeyButton
    {
        public string number;
        public Button button;
    }

    [SerializeField] GameObject panel;
    [SerializeField] List<KeyButton> keys = new List<KeyButton>();
    [SerializeField] string solution = "502";
    [Tooltip("HT03_v1_dung, HT03_v1_sai, HT03_v2_dung, HT03_v2_sai...")]
    [SerializeField] List<DialogueScene> outcomes = new List<DialogueScene>();
    [SerializeField] Button hintButton;
    [SerializeField] TMP_Text hintLabel;
    [SerializeField] TMP_Text hintText;
    [SerializeField] Button leaveButton;
    [SerializeField] int wrongPenaltyMinutes = 2;
    [Tooltip("Số phút của ca khi giải xong.")]
    [SerializeField] int solveMinutes = 10;
    [SerializeField] List<string> hints = new List<string>
    {
        "Đọc kỹ ghi chú của khách.",
        "Hình đầu chìa quan trọng.",
        "Móc thứ 5 từ trái.",
    };

    public const string Started = "p01_started";
    public const string Done = "p01_done";
    const string VariantVariable = "p01_variant";

    DialogueRunner runner;
    bool openAfterDialogue;

    public bool isOpen => panel != null && panel.activeSelf;

    // The board can be reopened while P01 is under way and not finished.
    public static bool CanReopen => DialogueVariables.Get(Started) != 0 && DialogueVariables.Get(Done) == 0;

    void Awake()
    {
        foreach (KeyButton key in keys)
        {
            string number = key.number;
            key.button.onClick.AddListener(() => Pick(number));
        }
        hintButton.onClick.AddListener(ShowNextHint);
        leaveButton.onClick.AddListener(Close);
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
        if (gameEvent.StartsWith("Mở P01"))
        {
            // The event text names the variant ("... ht03_v2_sai hoặc ht03_v2_dung"), so remember which one is running.
            Match match = Regex.Match(gameEvent, @"ht03_v(\d+)", RegexOptions.IgnoreCase);
            DialogueVariables.Set(VariantVariable, match.Success ? int.Parse(match.Groups[1].Value) : 1);
            DialogueVariables.Set(Started, 1);
            openAfterDialogue = true;
        }
        else if (gameEvent.StartsWith("Thử lại P01"))
        {
            openAfterDialogue = true;
        }
        else if (gameEvent.StartsWith("Hoàn thành P01"))
        {
            MarkSolved();
        }
    }

    void OnDialogueFinished()
    {
        if (!openAfterDialogue)
            return;
        openAfterDialogue = false;
        Open();
    }

    public void Open()
    {
        if (isOpen || DialogueVariables.Get(Done) != 0)
            return;
        if (runner != null && runner.isRunning)
            return;
        hintText.text = "";
        RefreshHintLabel();
        panel.SetActive(true);
    }

    // Hotspot On Click: the wall board opens only while P01 is under way.
    public void OpenFromHotspot()
    {
        if (CanReopen)
            Open();
    }

    // Leaving keeps P01 open: nothing is lost, the board opens again from its hotspot.
    public void Close() => panel.SetActive(false);

    void Pick(string number)
    {
        if (runner == null || runner.isRunning)
            return;

        bool right = number == solution;
        if (!right)
        {
            DialogueVariables.Apply(new DialogueEffect { variable = "p01_fails", op = "add", value = 1 });
            ShiftTime.Advance(wrongPenaltyMinutes, "chọn sai chìa ở P01");
        }

        Close();
        int variant = Mathf.Max(1, DialogueVariables.Get(VariantVariable));
        DialogueScene outcome = FindOutcome(variant, right ? "dung" : "sai");
        if (outcome == null)
        {
            Debug.LogWarning("P01 has no dialogue HT03_v" + variant + "_" + (right ? "dung" : "sai"));
            if (right)
                MarkSolved();
            return;
        }
        runner.StartDialogue(outcome, "Hạnh");
    }

    void MarkSolved()
    {
        if (DialogueVariables.Get(Done) != 0)
            return;
        DialogueVariables.Set(Done, 1);
        ShiftTime.Advance(solveMinutes, "P01");
    }

    DialogueScene FindOutcome(int variant, string result)
    {
        string id = "HT03_v" + variant + "_" + result;
        foreach (DialogueScene scene in outcomes)
            if (scene != null && string.Equals(scene.sceneId, id, StringComparison.OrdinalIgnoreCase))
                return scene;
        return null;
    }

    // Three levels: where to look, what kind of clue, how to do it. Level 3 is flagged for the statistics.
    void ShowNextHint()
    {
        int shown = DialogueVariables.Get("p01_hints");
        if (shown < hints.Count)
        {
            DialogueVariables.Set("p01_hints", ++shown);
            // Chỉ tính lần đầu: bấm lại khi đã hết gợi ý chỉ để đọc lại.
            if (shown == hints.Count)
            {
                DialogueVariables.Set("p01_hint3_used", 1);
                ShiftTime.Advance(ShiftTime.LastHint, "gợi ý cấp 3 của P01");
            }
        }
        hintText.text = "Gợi ý " + shown + ": " + hints[shown - 1];
        RefreshHintLabel();
    }

    void RefreshHintLabel()
    {
        int shown = Mathf.Min(DialogueVariables.Get("p01_hints"), hints.Count);
        hintLabel.text = shown >= hints.Count ? "Gợi ý (hết)" : "Gợi ý (" + shown + "/" + hints.Count + ")";
    }
}
