using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// P02, the fuse box on the fifth floor (Q1-2). Drag the end of each of the three wires onto a socket
// (FuseWire stretches the wire from its fixed left end).
// The lid diagram says Đỏ -> 1, Xanh -> 3, Vàng -> 2. When all three sockets are filled, a wrong
// layout sends the wrong wires back (the box sparks); the right layout lights the corridor and plays
// the second half of HT05, which holds EV05 (the raincoat figure) and finishes Q1-2.
// Driven by dialogue events like KeyBoardPuzzle: "Mở P02 ... ht05_vN_b" opens the box after HT05's first half.
// Variables written: p02_started, p02_done, p02_fails, p02_hints (0-3), p02_hint3_used.
public class FuseBoxPuzzle : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] List<FuseWire> wires = new List<FuseWire>();
    [SerializeField] List<RectTransform> sockets = new List<RectTransform>();
    [Tooltip("Thả đầu dây cách tâm ổ trong khoảng này thì dây cắm vào ổ.")]
    [SerializeField] float socketReach = 90;
    [Tooltip("Đầu tròn cắm cách mép trái ổ bao nhiêu, để không che số của ổ.")]
    [SerializeField] float plugInset = 8;
    [Tooltip("Socket number (1-3) each wire belongs to, in wire order.")]
    [SerializeField] List<int> solution = new List<int> { 1, 3, 2 };
    [Tooltip("HT05_v1_b, HT05_v2_b...")]
    [SerializeField] List<DialogueScene> outcomes = new List<DialogueScene>();
    [SerializeField] Button hintButton;
    [SerializeField] TMP_Text hintLabel;
    [SerializeField] TMP_Text messageText;
    [SerializeField] Button leaveButton;
    [Tooltip("Số phút của ca khi giải xong.")]
    [SerializeField] int solveMinutes = 10;
    [SerializeField] List<string> hints = new List<string>
    {
        "Xem mặt trong nắp hộp.",
        "Mỗi dây có một màu, mỗi ổ có một số. Đối chiếu màu với số trên sơ đồ.",
        "Kéo dây Đỏ vào ổ 1, dây Xanh vào ổ 3, dây Vàng vào ổ 2.",
    };

    public const string Started = "p02_started";
    public const string Done = "p02_done";
    const string VariantVariable = "p02_variant";

    DialogueRunner runner;
    bool openAfterDialogue;
    int[] placedOn;   // socket index per wire, -1 = at home

    public bool isOpen => panel != null && panel.activeSelf;

    public static bool CanReopen => DialogueVariables.Get(Started) != 0 && DialogueVariables.Get(Done) == 0;

    void Awake()
    {
        placedOn = new int[wires.Count];
        for (int i = 0; i < wires.Count; i++)
        {
            placedOn[i] = -1;
            wires[i].Setup(this, i);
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
        if (!gameEvent.StartsWith("Mở P02"))
            return;
        Match match = Regex.Match(gameEvent, @"ht05_v(\d+)", RegexOptions.IgnoreCase);
        DialogueVariables.Set(VariantVariable, match.Success ? int.Parse(match.Groups[1].Value) : 1);
        DialogueVariables.Set(Started, 1);
        openAfterDialogue = true;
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
        ResetWires();
        messageText.text = "";
        RefreshHintLabel();
        panel.SetActive(true);
    }

    public void OpenFromHotspot()
    {
        if (CanReopen)
            Open();
    }

    public void Close() => panel.SetActive(false);

    void ResetWires()
    {
        for (int i = 0; i < wires.Count; i++)
            SendHome(i);
    }

    void SendHome(int wire)
    {
        placedOn[wire] = -1;
        wires[wire].SendHome();
    }

    // FuseWire gọi khi bắt đầu kéo: dây đang cắm thì rời ổ.
    public void Unplug(int wire) => placedOn[wire] = -1;

    // FuseWire gọi khi thả, tip là chỗ thả tính theo góc trên trái của bảng.
    public void Drop(int wire, Vector2 tip)
    {
        int socket = SocketAt(tip);
        if (socket < 0)
        {
            SendHome(wire);
            return;
        }

        // A wire already on that socket goes back where it came from.
        for (int other = 0; other < wires.Count; other++)
            if (other != wire && placedOn[other] == socket)
                SendHome(other);

        placedOn[wire] = socket;
        wires[wire].StretchTo(sockets[socket].anchoredPosition + new Vector2(plugInset, -sockets[socket].sizeDelta.y / 2));
        messageText.text = "";

        CheckAll();
    }

    int SocketAt(Vector2 tip)
    {
        int best = -1;
        float bestDistance = socketReach;
        for (int i = 0; i < sockets.Count; i++)
        {
            Vector2 center = sockets[i].anchoredPosition + new Vector2(sockets[i].sizeDelta.x, -sockets[i].sizeDelta.y) / 2;
            float distance = Vector2.Distance(tip, center);
            if (distance <= bestDistance)
            {
                best = i;
                bestDistance = distance;
            }
        }
        return best;
    }

    void CheckAll()
    {
        foreach (int socket in placedOn)
            if (socket < 0)
                return;

        bool allRight = true;
        for (int i = 0; i < wires.Count; i++)
            if (placedOn[i] != solution[i] - 1)
                allRight = false;

        if (allRight)
        {
            Solved();
            return;
        }

        DialogueVariables.Apply(new DialogueEffect { variable = "p02_fails", op = "add", value = 1 });
        messageText.text = "Tách! Có dây nối sai ổ. Các dây sai bật ra.";
        for (int i = 0; i < wires.Count; i++)
            if (placedOn[i] != solution[i] - 1)
                SendHome(i);
    }

    void Solved()
    {
        DialogueVariables.Set(Done, 1);
        ShiftTime.Advance(solveMinutes, "P02");
        Close();
        int variant = Mathf.Max(1, DialogueVariables.Get(VariantVariable));
        string id = "HT05_v" + variant + "_b";
        foreach (DialogueScene scene in outcomes)
            if (scene != null && string.Equals(scene.sceneId, id, StringComparison.OrdinalIgnoreCase))
            {
                runner.StartDialogue(scene);
                return;
            }
        Debug.LogWarning("P02 has no dialogue " + id);
    }

    // Three levels: where to look, what kind of clue, how to do it. Level 3 is flagged for the statistics.
    void ShowNextHint()
    {
        int shown = DialogueVariables.Get("p02_hints");
        if (shown < hints.Count)
        {
            DialogueVariables.Set("p02_hints", ++shown);
            // Chỉ tính lần đầu: bấm lại khi đã hết gợi ý chỉ để đọc lại.
            if (shown == hints.Count)
            {
                DialogueVariables.Set("p02_hint3_used", 1);
                ShiftTime.Advance(ShiftTime.LastHint, "gợi ý cấp 3 của P02");
            }
        }
        messageText.text = "Gợi ý " + shown + ": " + hints[shown - 1];
        RefreshHintLabel();
    }

    void RefreshHintLabel()
    {
        int shown = Mathf.Min(DialogueVariables.Get("p02_hints"), hints.Count);
        hintLabel.text = shown >= hints.Count ? "Gợi ý (hết)" : "Gợi ý (" + shown + "/" + hints.Count + ")";
    }
}
