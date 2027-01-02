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
// Hints, the skip button, p02_done, p02_fails and the solve minutes belong to the PuzzleFrame on the panel.
// Variables written here: p02_started, p02_variant.
public class FuseBoxPuzzle : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] PuzzleFrame frame;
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
    [SerializeField] TMP_Text messageText;
    [SerializeField] Button leaveButton;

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
            frame.MarkSolved();
            GiveReward();
            return;
        }

        frame.RegisterFail();
        messageText.text = "Tách! Có dây nối sai ổ. Các dây sai bật ra.";
        for (int i = 0; i < wires.Count; i++)
            if (placedOn[i] != solution[i] - 1)
                SendHome(i);
    }

    // On Skipped của PuzzleFrame cũng gọi hàm này: nửa sau của HT05 mới là chỗ xong Q1-2, nên bỏ qua vẫn phải nghe.
    public void GiveReward()
    {
        Close();
        int variant = Mathf.Max(1, DialogueVariables.Get(VariantVariable));
        string id = "HT05_v" + variant + "_b";
        foreach (DialogueScene scene in outcomes)
            if (scene != null && string.Equals(scene.sceneId, id, StringComparison.OrdinalIgnoreCase))
            {
                runner.StartDialogue(scene);
                return;
            }
        Debug.LogWarning("P02 has no dialogue " + id, this);
    }
}
