using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Một món trong khay di vật. Kéo thì dùng chung ItemDrag với túi đồ, nên nhãn và cách thả giống nhau.
public class KeepsakeTrayItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] string id;
    [SerializeField] Button button;
    [SerializeField] Image icon;
    [SerializeField] GameObject selectedFrame;

    ItemData item;

    public string Id => id;

    public event Action<string> Clicked;

    void Awake() => button.onClick.AddListener(OnClick);

    void OnClick()
    {
        // Nút vừa bấm giữ focus, phím Space qua câu thoại sẽ bấm lại nó.
        EventSystem.current.SetSelectedGameObject(null);
        Clicked?.Invoke(id);
    }

    // null là không có món này hoặc đã đặt: ô để trống.
    public void Show(ItemData shown, bool selected)
    {
        item = shown;
        icon.enabled = shown != null;
        icon.sprite = shown != null ? shown.icon : null;
        button.interactable = shown != null;
        selectedFrame.SetActive(selected);
    }

    public void OnBeginDrag(PointerEventData pointer) => ItemDrag.instance.Begin(item, pointer);

    public void OnDrag(PointerEventData pointer) => ItemDrag.instance.Move(pointer);

    public void OnEndDrag(PointerEventData pointer) => ItemDrag.instance.Drop(pointer);
}
