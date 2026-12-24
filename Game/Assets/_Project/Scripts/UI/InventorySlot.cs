using UnityEngine;
using UnityEngine.UI;

// One square in the bag: a frame that lights up when selected and the item's icon (hidden when empty).
public class InventorySlot : MonoBehaviour
{
    [SerializeField] Image frame;
    [SerializeField] Image icon;
    [SerializeField] Sprite normalSprite;
    [SerializeField] Sprite selectedSprite;
    [SerializeField] Button button;

    public ItemData item { get; private set; }
    public Button Button => button;

    public void Set(ItemData newItem)
    {
        item = newItem;
        icon.sprite = newItem != null ? newItem.icon : null;
        icon.enabled = newItem != null && newItem.icon != null;
        button.interactable = newItem != null;
    }

    public void SetSelected(bool selected)
    {
        frame.sprite = selected ? selectedSprite : normalSprite;
    }
}
