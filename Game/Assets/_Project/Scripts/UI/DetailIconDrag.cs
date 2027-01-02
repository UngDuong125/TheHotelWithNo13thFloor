using UnityEngine;
using UnityEngine.EventSystems;

// Kéo được cả hình lớn bên phải túi, giống kéo từ ô nhỏ.
public class DetailIconDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] InventoryUI inventory;

    public void OnBeginDrag(PointerEventData pointer) => ItemDrag.instance.Begin(inventory.SelectedItem, pointer);

    public void OnDrag(PointerEventData pointer) => ItemDrag.instance.Move(pointer);

    public void OnEndDrag(PointerEventData pointer) => ItemDrag.instance.Drop(pointer);
}
