using System;
using System.Collections.Generic;
using UnityEngine;

// Built up from NonPlayerCharacter in Ruby's Adventure Part 3. There the frog had one dialog box and a timer;
// here an NPC has several conversations and Talk() plays the first one whose conditions all hold.
// Conditions read the same variables as the dialogue (trust_hanh, item_I03, played_HT01_v1...).
// A conversation marked "once" sets played_<sceneId> when it starts and is skipped afterwards,
// so the list reads like a timeline: HT01 first, HT06 once Chau has the flashlight, then a fallback line.
// Talk() is called by PlayerInteract (key press next to the NPC) or by a hotspot Button's On Click.
public class NonPlayerCharacter : MonoBehaviour
{
    [Serializable]
    public class Condition
    {
        public string variable;
        public string op = ">=";   // ==  !=  >  >=  <  <=
        public int value = 1;
    }

    [Serializable]
    public class Conversation
    {
        [Tooltip("Dialogue to play. Leave empty to say the one line below instead.")]
        public DialogueScene scene;
        [TextArea] public string line;
        public List<Condition> conditions = new List<Condition>();
        [Tooltip("Played only once; afterwards the next matching conversation is used.")]
        public bool once = true;
        [Tooltip("The NPC is not here for this one: no portrait or trust bar, and the one line is narration.")]
        public bool npcAbsent;
    }

    [Tooltip("Speaker name for one-line conversations, as written in the dialogue data (Hạnh, Bảo...).")]
    [SerializeField] string npcName;
    [SerializeField] List<Conversation> conversations = new List<Conversation>();

    public static string PlayedVariable(DialogueScene scene) => "played_" + scene.sceneId;

    public void Talk()
    {
        DialogueRunner runner = DialogueRunner.instance;
        // changedThisFrame: the press that ended a dialogue must not start it again.
        if (runner == null || runner.isRunning || runner.changedThisFrame)
            return;

        Conversation conversation = Pick();
        if (conversation == null)
            return;

        DialogueScene scene = conversation.scene != null ? conversation.scene : OneLine(conversation.line, conversation.npcAbsent ? "" : npcName);
        if (conversation.once && conversation.scene != null)
            DialogueVariables.Set(PlayedVariable(conversation.scene), 1);
        runner.StartDialogue(scene, conversation.npcAbsent ? null : npcName);
    }

    Conversation Pick()
    {
        foreach (Conversation conversation in conversations)
        {
            if (conversation.scene == null && string.IsNullOrEmpty(conversation.line))
                continue;
            if (conversation.once && conversation.scene != null
                && DialogueVariables.Get(PlayedVariable(conversation.scene)) != 0)
                continue;
            if (AllHold(conversation.conditions))
                return conversation;
        }
        return null;
    }

    public static bool AllHold(List<Condition> conditions)
    {
        foreach (Condition condition in conditions)
            if (!DialogueVariables.Compare(condition.variable, condition.op, condition.value))
                return false;
        return true;
    }

    DialogueScene oneLine;

    // A throwaway one-node scene, so a short line goes through the same dialogue box.
    DialogueScene OneLine(string text, string speaker)
    {
        if (oneLine == null)
        {
            oneLine = ScriptableObject.CreateInstance<DialogueScene>();
            oneLine.sceneId = name + "_line";
            oneLine.nodes.Add(new DialogueNode { id = "n0" });
        }
        oneLine.nodes[0].lines.Clear();
        oneLine.nodes[0].lines.Add(new DialogueLine { speaker = speaker, text = text });
        return oneLine;
    }

    void OnDestroy()
    {
        if (oneLine != null)
            Destroy(oneLine);
    }
}
