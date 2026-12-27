using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// One square in the bag: a frame that lights up when selected and the item's icon (hidden when empty).
// Kéo ô có đồ thì ItemDrag lo phần còn lại.
public class InventorySlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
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

    public void OnBeginDrag(PointerEventData pointer) => ItemDrag.instance.Begin(item, pointer);

    public void OnDrag(PointerEventData pointer) => ItemDrag.instance.Move(pointer);

    public void OnEndDrag(PointerEventData pointer) => ItemDrag.instance.Drop(pointer);
}
