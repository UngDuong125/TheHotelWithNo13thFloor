using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// P02, the fuse box on the fifth floor (Q1-2). Drag each of the three wires onto a socket.
// The lid diagram says Đỏ -> 1, Xanh -> 3, Vàng -> 2. When all three sockets are filled, a wrong
// layout sends the wrong wires back (the box sparks); the right layout lights the corridor and plays
// the second half of HT05, which holds EV05 (the raincoat figure) and finishes Q1-2.
// Driven by dialogue events like KeyBoardPuzzle: "Mở P02 ... ht05_vN_b" opens the box after HT05's first half.
// Variables written: p02_started, p02_done, p02_fails, p02_hints (0-3), p02_hint3_used.
public class FuseBoxPuzzle : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] List<RectTransform> wires = new List<RectTransform>();
    [SerializeField] List<RectTransform> sockets = new List<RectTransform>();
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
    Vector2[] homes;
    int[] placedOn;   // socket index per wire, -1 = at home

    public bool isOpen => panel != null && panel.activeSelf;

    public static bool CanReopen => DialogueVariables.Get(Started) != 0 && DialogueVariables.Get(Done) == 0;

    void Awake()
    {
        homes = new Vector2[wires.Count];
        placedOn = new int[wires.Count];
        for (int i = 0; i < wires.Count; i++)
        {
            homes[i] = wires[i].anchoredPosition;
            placedOn[i] = -1;
            int index = i;
            WireDrag drag = wires[i].gameObject.AddComponent<WireDrag>();
            drag.Setup(this, index);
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
        wires[wire].anchoredPosition = homes[wire];
    }

    // Called by WireDrag when a wire is let go at a screen position.
    public void Drop(int wire, Vector2 screenPoint)
    {
        int socket = SocketAt(wire, screenPoint);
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
        // The wire's round end sits inside the socket.
        RectTransform target = sockets[socket];
        wires[wire].anchoredPosition = new Vector2(
            target.anchoredPosition.x + 40 - wires[wire].sizeDelta.x,
            target.anchoredPosition.y - (target.sizeDelta.y - wires[wire].sizeDelta.y) / 2);
        messageText.text = "";

        CheckAll();
    }

    // The socket the wire's round end is over, or else the one under the pointer. Judging by the pointer alone
    // fails when the wire is grabbed by its middle and its end is dragged to the socket.
    int SocketAt(int wire, Vector2 screenPoint)
    {
        RectTransform rect = wires[wire];
        Vector3 end = rect.TransformPoint(new Vector3(rect.sizeDelta.x - 30, -rect.sizeDelta.y / 2, 0));
        Vector2 endScreen = RectTransformUtility.WorldToScreenPoint(null, end);

        int best = -1;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < sockets.Count; i++)
        {
            Vector2 center = RectTransformUtility.WorldToScreenPoint(null, sockets[i].TransformPoint(sockets[i].rect.center));
            float reach = 90f * rect.lossyScale.x;   // a bit more than a socket's half height, in screen pixels
            float distance = Vector2.Distance(endScreen, center);
            if (distance <= reach && distance < bestDistance)
            {
                best = i;
                bestDistance = distance;
            }
        }
        if (best >= 0)
            return best;

        for (int i = 0; i < sockets.Count; i++)
            if (RectTransformUtility.RectangleContainsScreenPoint(sockets[i], screenPoint, null))
                return i;
        return -1;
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

    // Moves one wire with the pointer; the puzzle decides where it lands.
    class WireDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        FuseBoxPuzzle puzzle;
        int index;
        RectTransform rect;
        Canvas canvas;

        public void Setup(FuseBoxPuzzle owner, int wireIndex)
        {
            puzzle = owner;
            index = wireIndex;
            rect = (RectTransform)transform;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            canvas = GetComponentInParent<Canvas>();
            puzzle.placedOn[index] = -1;
            rect.SetAsLastSibling();
        }

        public void OnDrag(PointerEventData eventData) => rect.anchoredPosition += eventData.delta / canvas.scaleFactor;

        public void OnEndDrag(PointerEventData eventData) => puzzle.Drop(index, eventData.position);
    }
}
