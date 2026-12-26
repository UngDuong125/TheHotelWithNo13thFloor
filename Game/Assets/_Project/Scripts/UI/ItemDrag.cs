using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Kéo một món từ túi đồ thả lên hotspot để dùng. InventorySlot báo bắt đầu kéo, đang kéo, thả.
// Lúc kéo, bảng túi chỉ trong suốt chứ không tắt: tắt thì ô đang kéo mất theo và Unity ngừng gửi sự kiện,
// còn tầng 13 thì chạy lại vì tưởng túi đã đóng.
public class ItemDrag : MonoBehaviour
{
    const string WrongPlace = "Không dùng được ở đây.";

    public static ItemDrag instance { get; private set; }

    [SerializeField] InventoryUI inventory;
    [SerializeField] CanvasGroup window;
    [SerializeField] Image icon;
    [Tooltip("Đẩy nhãn của hotspot lên thêm chừng này, để hình món đồ không che mất.")]
    [SerializeField] float labelGap = 60;

    [Header("Đang kéo (chỉ để xem khi Play)")]
    [SerializeField] ItemData item;
    [SerializeField] Hotspot target;

    public bool IsDragging => item != null;

    void Awake()
    {
        instance = this;
        icon.enabled = false;
    }

    public void Begin(ItemData dragged, PointerEventData pointer)
    {
        if (dragged == null || pointer.button != PointerEventData.InputButton.Left)
            return;
        item = dragged;
        icon.sprite = dragged.icon;
        icon.enabled = true;
        ShowWindow(false);
        Move(pointer);
    }

    public void Move(PointerEventData pointer)
    {
        if (!IsDragging)
            return;
        icon.rectTransform.position = pointer.position;
        Hotspot under = HotspotUnder(pointer);
        if (under == target)
            return;
        if (target != null)
            HotspotLabel.HideFor(target);
        target = under;
        if (target != null)
            HotspotLabel.Show(target, false, labelGap);
    }

    public void Drop(PointerEventData pointer)
    {
        if (!IsDragging)
            return;
        Move(pointer);
        Hotspot hotspot = target;
        string id = item.id;
        Stop();
        // Thả vào chỗ trống là đổi ý, nên túi hiện lại.
        if (hotspot == null)
            return;
        inventory.Close();
        if (!hotspot.UseItem(id))
            NoticeUI.Show(WrongPlace);
    }

    // InventoryUI gọi khi bấm Esc. Chỉ một script nghe phím Esc, vì hai script cùng nghe thì một lần bấm vừa bỏ kéo vừa đóng túi.
    public void Cancel() => Stop();

    void Stop()
    {
        if (target != null)
            HotspotLabel.HideFor(target);
        target = null;
        item = null;
        icon.enabled = false;
        ShowWindow(true);
    }

    void ShowWindow(bool visible)
    {
        window.alpha = visible ? 1 : 0;
        window.blocksRaycasts = visible;
    }

    static Hotspot HotspotUnder(PointerEventData pointer)
    {
        GameObject hit = pointer.pointerCurrentRaycast.gameObject;
        return hit != null ? hit.GetComponentInParent<Hotspot>() : null;
    }
}
