using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Bottom-of-screen box: speaker name, typewriter text, and a column of choice buttons.
// Click, Space, Enter or E finishes the typing first, then moves to the next line.
public class DialogueBox : MonoBehaviour
{
    [SerializeField] GameObject root;
    [SerializeField] TMP_Text speakerText;
    [SerializeField] TMP_Text lineText;
    [SerializeField] RectTransform choiceContainer;
    [SerializeField] Button choiceButtonPrefab;
    [SerializeField] float charactersPerSecond = 40f;

    DialogueRunner runner;
    Coroutine typing;
    bool lineComplete;
    bool choicesVisible;

    void Start()
    {
        runner = DialogueRunner.instance;
        runner.LineShown += ShowLine;
        runner.ChoicesShown += ShowChoices;
        runner.Finished += Hide;
        Hide();
    }

    void OnDestroy()
    {
        if (runner == null)
            return;
        runner.LineShown -= ShowLine;
        runner.ChoicesShown -= ShowChoices;
        runner.Finished -= Hide;
    }

    void Update()
    {
        if (!runner.isRunning || choicesVisible || !PressedAdvance())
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
        return (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame
                                     || keyboard.enterKey.wasPressedThisFrame
                                     || keyboard.eKey.wasPressedThisFrame))
               || (mouse != null && mouse.leftButton.wasPressedThisFrame);
    }

    void ShowLine(string speaker, string text)
    {
        root.SetActive(true);
        ClearChoices();
        choicesVisible = false;
        speakerText.text = speaker;
        speakerText.gameObject.SetActive(speaker != "");
        lineText.text = text;
        lineText.maxVisibleCharacters = 0;
        lineComplete = false;

        if (typing != null)
            StopCoroutine(typing);
        typing = StartCoroutine(Type(text.Length));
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
        root.SetActive(true);
        ClearChoices();
        choicesVisible = true;
        for (int i = 0; i < choices.Count; i++)
        {
            int index = i;
            Button button = Instantiate(choiceButtonPrefab, choiceContainer);
            button.GetComponentInChildren<TMP_Text>().text = choices[i];
            button.onClick.AddListener(() => runner.Choose(index));
        }
    }

    void ClearChoices()
    {
        foreach (Transform child in choiceContainer)
            Destroy(child.gameObject);
    }

    void Hide()
    {
        ClearChoices();
        choicesVisible = false;
        root.SetActive(false);
    }
}
