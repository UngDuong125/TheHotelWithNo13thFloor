using System;
using System.Collections.Generic;
using UnityEngine;

// Plays a DialogueScene asset. Keeps the same events and methods as the old ink runner,
// so DialogueBox and the prefab need no changes.
public class DialogueRunner : MonoBehaviour
{
    public static DialogueRunner instance { get; private set; }

    public bool isRunning => scene != null;
    public DialogueScene current => scene;

    // Frame numbers of the last start and end. The key that opens or closes a dialogue must not
    // also advance it or open it again in the same frame (scripts run in no fixed order).
    public int startedFrame { get; private set; } = -1;
    public int finishedFrame { get; private set; } = -1;
    public bool changedThisFrame => startedFrame == Time.frameCount || finishedFrame == Time.frameCount;

    public event Action<string, string> LineShown;      // speaker, text
    public event Action<IReadOnlyList<string>> ChoicesShown;
    public event Action Started;
    public event Action Finished;
    public event Action<string> GameEvent;              // markers like "Mở P01", raised when a node is entered

    DialogueScene scene;
    DialogueNode node;
    int lineIndex;
    List<DialogueChoice> shownChoices;

    void Awake() => instance = this;

    // Who Chau is talking to ("Hạnh"), so the box can show their portrait and trust from the first line.
    // Null when unknown: the box then takes the first NPC who speaks.
    public string partner { get; private set; }

    public void StartDialogue(DialogueScene dialogueScene, string partnerName = null)
    {
        if (isRunning || dialogueScene == null || dialogueScene.nodes.Count == 0)
            return;
        UIWindow.CloseCurrent();
        scene = dialogueScene;
        // Người không nói câu nào trong đoạn này thì không hiện ảnh và thanh Thiện cảm.
        partner = HasLineBy(dialogueScene, partnerName) ? partnerName : null;
        startedFrame = Time.frameCount;
        Started?.Invoke();
        EnterNode(scene.nodes[0]);
        Advance();
    }

    // Shows the next line, or the choices, or follows the node to the next one, or ends the dialogue.
    public void Advance()
    {
        while (scene != null && shownChoices == null)
        {
            if (lineIndex < node.lines.Count)
            {
                DialogueLine line = node.lines[lineIndex++];
                LineShown?.Invoke(line.speaker, line.text);
                return;
            }

            if (node.choices.Count > 0)
            {
                shownChoices = VisibleChoices(node);
                if (shownChoices.Count == 0)
                {
                    // Dữ liệu thiếu một lựa chọn luôn hiện: không dừng ở hộp trống, đi tiếp như node không có lựa chọn.
                    Debug.LogWarning("Dialogue '" + scene.sceneId + "', node '" + node.id + "': no choice is visible.", this);
                    shownChoices = null;
                    GoTo(NextOf(node));
                    continue;
                }
                var texts = new List<string>();
                foreach (DialogueChoice choice in shownChoices)
                    texts.Add(choice.text);
                ChoicesShown?.Invoke(texts);
                return;
            }

            GoTo(NextOf(node));
        }
    }

    public void Choose(int index)
    {
        if (shownChoices == null || index < 0 || index >= shownChoices.Count)
            return;
        string next = shownChoices[index].next;
        shownChoices = null;
        GoTo(next);
        Advance();
    }

    static bool HasLineBy(DialogueScene dialogueScene, string speaker)
    {
        foreach (DialogueNode each in dialogueScene.nodes)
            foreach (DialogueLine line in each.lines)
                if (line.speaker == speaker)
                    return true;
        return false;
    }

    static List<DialogueChoice> VisibleChoices(DialogueNode current)
    {
        var visible = new List<DialogueChoice>();
        foreach (DialogueChoice choice in current.choices)
            if (DialogueVariables.AllTrue(choice.conditions))
                visible.Add(choice);
        return visible;
    }

    string NextOf(DialogueNode current)
    {
        foreach (DialogueBranch branch in current.branches)
            if (DialogueVariables.Compare(branch.variable, branch.op, branch.value))
                return branch.next;
        return current.next;
    }

    void GoTo(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            Finish();
            return;
        }

        DialogueNode target = scene.Find(id);
        if (target == null)
        {
            Debug.LogWarning("Dialogue '" + scene.sceneId + "' has no node '" + id + "'.");
            Finish();
            return;
        }
        EnterNode(target);
    }

    void EnterNode(DialogueNode entered)
    {
        node = entered;
        lineIndex = 0;
        foreach (DialogueEffect effect in node.effects)
            DialogueVariables.Apply(effect);
        foreach (string gameEvent in node.events)
            GameEvent?.Invoke(gameEvent);
    }

    void Finish()
    {
        scene = null;
        node = null;
        shownChoices = null;
        finishedFrame = Time.frameCount;
        Finished?.Invoke();
    }
}
