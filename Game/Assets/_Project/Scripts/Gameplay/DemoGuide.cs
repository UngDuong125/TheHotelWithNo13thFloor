using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Demo helper: a line telling the player what to do next (the first step whose conditions hold),
// and R to start over and try another answer at CH01. Trust is not listed here: the dialogue box shows
// the trust of the NPC being talked to, only while talking.
public class DemoGuide : MonoBehaviour
{
    [Serializable]
    public class Step
    {
        public List<NonPlayerCharacter.Condition> conditions = new List<NonPlayerCharacter.Condition>();
        [TextArea] public string text;
    }

    [SerializeField] TMP_Text objectiveText;
    [SerializeField] List<Step> steps = new List<Step>();

    void Update()
    {
        bool talking = DialogueRunner.instance != null && DialogueRunner.instance.isRunning;
        // Dialogue effects apply when a node starts, so hold the objective until the conversation ends.
        if (!talking)
            objectiveText.text = CurrentStep();

        if (!talking && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            Restart();
    }

    string CurrentStep()
    {
        foreach (Step step in steps)
            if (NonPlayerCharacter.AllHold(step.conditions))
                return step.text;
        return "";
    }

    // Everything the demo shows comes from the variables, so clearing them is a full restart;
    // no scene reload, which would need the scene in Build Settings.
    public static void Restart()
    {
        DialogueVariables.ResetAll();
        Inventory.ResetAll();
        if (InventoryUI.instance != null)
            InventoryUI.instance.Close();
        RoomSwitcher rooms = FindObjectOfType<RoomSwitcher>();
        if (rooms != null)
            rooms.Show("Sảnh");
    }
}
