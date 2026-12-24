using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Test scene helper: press T to play a dialogue scene, so the dialogue box can be tried without L02.
// "presetVariables" are applied first, to try the Trust and flag branches
// (e.g. trust_tuan set 4, asked_hanh_early set 1).
public class DialogueTester : MonoBehaviour
{
    [SerializeField] DialogueScene scene;
    [SerializeField] List<DialogueEffect> presetVariables = new List<DialogueEffect>();

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.tKey.wasPressedThisFrame || DialogueRunner.instance.isRunning)
            return;

        foreach (DialogueEffect preset in presetVariables)
            DialogueVariables.Apply(preset);
        DialogueRunner.instance.StartDialogue(scene);
    }
}
