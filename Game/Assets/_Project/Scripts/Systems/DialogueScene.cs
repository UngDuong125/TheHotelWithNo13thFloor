using System;
using System.Collections.Generic;
using UnityEngine;

// One conversation as data: a graph of nodes. nodes[0] is where it starts.
// A node plays its lines, then shows its choices, or follows the first true branch, or goes to "next".
// An empty id means the dialogue ends.
[CreateAssetMenu(fileName = "NewDialogueScene", menuName = "Dialogue/Scene")]
public class DialogueScene : ScriptableObject
{
    public string sceneId;
    public List<DialogueNode> nodes = new List<DialogueNode>();

    public DialogueNode Find(string id)
    {
        foreach (DialogueNode node in nodes)
            if (node.id == id)
                return node;
        return null;
    }
}

[Serializable]
public class DialogueNode
{
    public string id;
    public List<DialogueEffect> effects = new List<DialogueEffect>();   // applied when the node is entered
    public List<string> events = new List<string>();                    // raised to the game when the node is entered
    public List<DialogueLine> lines = new List<DialogueLine>();
    public List<DialogueChoice> choices = new List<DialogueChoice>();
    public List<DialogueBranch> branches = new List<DialogueBranch>();  // checked in order when there are no choices
    public string next;
}

[Serializable]
public class DialogueLine
{
    public string speaker;   // empty = narration
    [TextArea] public string text;
}

[Serializable]
public class DialogueChoice
{
    public string text;
    public string next;
}

[Serializable]
public class DialogueBranch
{
    public string variable;
    public string op;      // ==  !=  >  >=  <  <=
    public int value;
    public string next;
}

[Serializable]
public class DialogueEffect
{
    public string variable;
    public string op;      // set | add
    public int value;
}
