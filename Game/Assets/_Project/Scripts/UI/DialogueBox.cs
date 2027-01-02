using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Bottom-of-screen box: typewriter text, speaker name, and a column of choice buttons.
// Portraits stand on top of the box: the NPC on the left, Chau on the right. The one speaking is lit,
// the other dimmed; narration dims both. The NPC side shows the conversation partner from the start.
// Click, tap, Space, Enter or E finishes the typing first, then moves to the next line.
// Choices can be clicked or picked with the number keys 1-9.
// While a dialogue runs, a clear full-screen blocker stops clicks from reaching the scene's hotspots.
public class DialogueBox : MonoBehaviour
{
    [Serializable]
    public class SpeakerPortrait
    {
        public string speaker;
        public Sprite portrait;
    }

    [SerializeField] GameObject root;
    [SerializeField] TMP_Text speakerText;
    [SerializeField] TMP_Text lineText;
    [SerializeField] RectTransform choiceContainer;
    [SerializeField] Button choiceButtonPrefab;
    [SerializeField] float charactersPerSecond = 40f;
    [Tooltip("Optional. NPC portraits stand here, on the left of the box.")]
    [SerializeField] Image leftPortrait;
    [Tooltip("Optional. Chau's portrait stands here, on the right of the box.")]
    [SerializeField] Image rightPortrait;
    [SerializeField] List<SpeakerPortrait> portraits = new List<SpeakerPortrait>();
    [Tooltip("Speakers shown on the right; everyone else goes on the left.")]
    [SerializeField] List<string> rightSideSpeakers = new List<string> { "Châu" };
    [SerializeField] Color dimmedColor = new Color(0.45f, 0.45f, 0.45f, 1f);

    DialogueRunner runner;
    Coroutine typing;
    bool lineComplete;
    readonly List<Button> choiceButtons = new List<Button>();
    GameObject blocker;
    int choiceFrame = -1;
    float nameInsetLeft, nameInsetRight;

    bool choicesVisible => choiceButtons.Count > 0;

    void Awake()
    {
        blocker = CreateBlocker();
        nameInsetLeft = speakerText.rectTransform.offsetMin.x;
        nameInsetRight = -speakerText.rectTransform.offsetMax.x;
    }

    void Start()
    {
        runner = DialogueRunner.instance;
        runner.Started += ResetPortraits;
        runner.LineShown += ShowLine;
        runner.ChoicesShown += ShowChoices;
        runner.Finished += Hide;
        Hide();
    }

    void OnDestroy()
    {
        if (runner == null)
            return;
        runner.Started -= ResetPortraits;
        runner.LineShown -= ShowLine;
        runner.ChoicesShown -= ShowChoices;
        runner.Finished -= Hide;
    }

    void Update()
    {
        // The press that opened the dialogue, or the click on a choice, must not also skip the next line.
        if (!runner.isRunning || runner.changedThisFrame || choiceFrame == Time.frameCount || PauseMenu.IsOpen)
            return;

        if (choicesVisible)
        {
            int picked = PressedNumber();
            if (picked >= 0 && picked < choiceButtons.Count)
                choiceButtons[picked].onClick.Invoke();
            return;
        }

        if (!PressedAdvance())
            return;

        if (lineComplete)
            runner.Advance();
        else
            FinishTyping();
    }

    static bool PressedAdvance()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        // Trên điện thoại không có Mouse, chạm chỉ tới qua Touchscreen.
        Touchscreen touch = Touchscreen.current;
        return (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame
                                     || keyboard.enterKey.wasPressedThisFrame
                                     || keyboard.eKey.wasPressedThisFrame))
               || (mouse != null && mouse.leftButton.wasPressedThisFrame)
               || (touch != null && touch.primaryTouch.press.wasPressedThisFrame);
    }

    // 0 for key 1, 1 for key 2... -1 when no number key was pressed.
    static int PressedNumber()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return -1;
        for (int i = 0; i < 9; i++)
        {
            if (keyboard[Key.Digit1 + i].wasPressedThisFrame || keyboard[Key.Numpad1 + i].wasPressedThisFrame)
                return i;
        }
        return -1;
    }

    void ShowLine(string speaker, string text)
    {
        Show();
        ClearChoices();
        speakerText.text = speaker;
        speakerText.gameObject.SetActive(speaker != "");
        // The name sits on the same side as the speaker's portrait, at the same inset from that edge.
        bool right = IsRightSide(speaker);
        speakerText.alignment = right ? TextAlignmentOptions.TopRight : TextAlignmentOptions.TopLeft;
        RectTransform nameRect = speakerText.rectTransform;
        nameRect.offsetMin = new Vector2(right ? nameInsetRight : nameInsetLeft, nameRect.offsetMin.y);
        nameRect.offsetMax = new Vector2(-(right ? nameInsetLeft : nameInsetRight), nameRect.offsetMax.y);
        ShowPortrait(speaker);
        lineText.text = text;
        lineText.maxVisibleCharacters = 0;
        lineComplete = false;

        if (typing != null)
            StopCoroutine(typing);
        typing = StartCoroutine(Type(text.Length));
    }

    bool IsRightSide(string speaker) => rightSideSpeakers.Contains(speaker);

    Sprite PortraitOf(string speaker)
    {
        foreach (SpeakerPortrait entry in portraits)
            if (entry.speaker == speaker)
                return entry.portrait;
        return null;
    }

    // New conversation: only the partner stands on the left, dimmed until they speak.
    void ResetPortraits()
    {
        Place(leftPortrait, PortraitOf(runner.partner));
        Place(rightPortrait, null);
        Light(leftPortrait, false);
    }

    // The speaker steps onto their side and is lit; the other side keeps whoever stood there, dimmed.
    // Narration, or a speaker with no portrait, dims both.
    void ShowPortrait(string speaker)
    {
        Sprite sprite = PortraitOf(speaker);
        Image speakerSide = sprite == null ? null : IsRightSide(speaker) ? rightPortrait : leftPortrait;
        if (speakerSide != null)
            Place(speakerSide, sprite);
        Light(leftPortrait, speakerSide != null && speakerSide == leftPortrait);
        Light(rightPortrait, speakerSide != null && speakerSide == rightPortrait);
    }

    static void Place(Image side, Sprite sprite)
    {
        if (side == null)
            return;
        side.sprite = sprite;
        side.gameObject.SetActive(sprite != null);
    }

    void Light(Image side, bool lit)
    {
        if (side != null)
            side.color = lit ? Color.white : dimmedColor;
    }

    IEnumerator Type(int length)
    {
        float shown = 0;
        while (shown < length)
        {
            shown += charactersPerSecond * Time.unscaledDeltaTime;
            lineText.maxVisibleCharacters = Mathf.Min(length, Mathf.FloorToInt(shown));
            yield return null;
        }
        FinishTyping();
    }

    void FinishTyping()
    {
        if (typing != null)
            StopCoroutine(typing);
        typing = null;
        lineText.maxVisibleCharacters = int.MaxValue;
        lineComplete = true;
    }

    void ShowChoices(IReadOnlyList<string> choices)
    {
        Show();
        ClearChoices();
        // Chau is the one answering.
        if (rightSideSpeakers.Count > 0)
            ShowPortrait(rightSideSpeakers[0]);
        for (int i = 0; i < choices.Count; i++)
        {
            int index = i;
            Button button = Instantiate(choiceButtonPrefab, choiceContainer);
            button.GetComponentInChildren<TMP_Text>().text = (i + 1) + ". " + choices[i];
            button.onClick.AddListener(() =>
            {
                choiceFrame = Time.frameCount;
                runner.Choose(index);
            });
            choiceButtons.Add(button);
        }
    }

    void ClearChoices()
    {
        choiceButtons.Clear();
        foreach (Transform child in choiceContainer)
            Destroy(child.gameObject);
    }

    void Show()
    {
        root.SetActive(true);
        blocker.SetActive(true);
    }

    void Hide()
    {
        ClearChoices();
        root.SetActive(false);
        blocker.SetActive(false);
    }

    // First child of the canvas, so it sits behind the box but in front of everything on lower canvases.
    GameObject CreateBlocker()
    {
        var go = new GameObject("ClickBlocker", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);
        go.transform.SetAsFirstSibling();
        var rect = (RectTransform)go.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = Color.clear;
        return go;
    }
}
