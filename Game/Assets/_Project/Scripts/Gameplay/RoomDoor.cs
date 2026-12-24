using UnityEngine;

// A hotspot that walks Chau into another room (see RoomSwitcher), e.g. the security room door or the way
// back to the lobby. Optionally locked until a dialogue variable is set (item_I04 for the storeroom);
// the conversation on the same hotspot explains why it is locked.
public class RoomDoor : MonoBehaviour
{
    [SerializeField] RoomSwitcher switcher;
    [SerializeField] string room;
    [Tooltip("Leave empty for a door that is always open, or name a variable that must be set, e.g. item_I04.")]
    [SerializeField] string requiredVariable;

    // Button On Click.
    public void Go()
    {
        DialogueRunner dialogue = DialogueRunner.instance;
        if (dialogue != null && (dialogue.isRunning || dialogue.changedThisFrame))
            return;
        if (!string.IsNullOrEmpty(requiredVariable) && DialogueVariables.Get(requiredVariable) == 0)
            return;
        switcher.Show(room);
    }
}
