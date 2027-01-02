using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The bag on screen. A button in the bottom-right corner (or the I key) opens a window with 12 slots,
// the keepsake box and the selected item's details; Esc or the close button shuts it.
// When an item arrives, a "Nhận được: ..." popup shows its icon, which then flies into the bag button.
// Items given during a conversation are announced once it ends, so the popup does not cover the dialogue.
// One per scene, reached through instance (the singleton pattern of UIHealthBar in Ruby's Adventure).
public class InventoryUI : MonoBehaviour
{
    public static InventoryUI instance { get; private set; }

    [SerializeField] ItemDatabase database;
    [SerializeField] ItemDrag itemDrag;

    [Header("Bag button")]
    [SerializeField] Button bagButton;
    [SerializeField] GameObject newBadge;

    [Header("Window")]
    [SerializeField] GameObject window;
    [SerializeField] Button closeButton;
    [SerializeField] List<InventorySlot> bagSlots = new List<InventorySlot>();
    [SerializeField] List<InventorySlot> keepsakeSlots = new List<InventorySlot>();
    [SerializeField] TMP_Text bagCountText;
    [SerializeField] Image detailIcon;
    [SerializeField] TMP_Text detailName;
    [SerializeField] TMP_Text detailDescription;

    [Header("Received popup")]
    [SerializeField] CanvasGroup toast;
    [SerializeField] Image toastIcon;
    [SerializeField] TMP_Text toastText;
    [SerializeField] Image flyingIcon;
    [SerializeField] float toastTime = 1.4f;
    [SerializeField] float flyTime = 0.5f;
    [SerializeField] AudioClip pickupSound;

    const string EmptyHint = "Chọn một món để xem.";

    readonly Queue<ItemData> arrivals = new Queue<ItemData>();
    Coroutine showingArrivals;
    InventorySlot selected;

    public bool isOpen => window.activeSelf;
    public ItemData SelectedItem => selected != null ? selected.item : null;

    void Awake()
    {
        instance = this;
        bagButton.onClick.AddListener(Toggle);
        closeButton.onClick.AddListener(Close);
        foreach (InventorySlot slot in AllSlots())
        {
            InventorySlot target = slot;
            slot.Button.onClick.AddListener(() => Select(target));
        }

        window.SetActive(false);
        newBadge.SetActive(false);
        toast.alpha = 0;
        flyingIcon.enabled = false;

        Inventory.Added += OnAdded;
        Inventory.Removed += OnRemoved;
        Inventory.WasReset += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        Inventory.Added -= OnAdded;
        Inventory.Removed -= OnRemoved;
        Inventory.WasReset -= Refresh;
        UIWindow.Closed(this);
    }

    void Update()
    {
        // Hộp thoại nằm đè lên nút, nên đang nói thì ẩn nút.
        bagButton.gameObject.SetActive(DialogueRunner.instance == null || !DialogueRunner.instance.isRunning);

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;
        // Đang kéo một món thì Esc chỉ bỏ kéo, chưa đóng túi.
        if (itemDrag.IsDragging)
        {
            if (keyboard.escapeKey.wasPressedThisFrame)
                itemDrag.Cancel();
            return;
        }
        if (keyboard.iKey.wasPressedThisFrame)
            Toggle();
        else if (keyboard.escapeKey.wasPressedThisFrame)
            Close();
    }

    public void Toggle()
    {
        if (isOpen)
            Close();
        else
            Open();
    }

    public void Open()
    {
        // Not in the middle of a conversation: the dialogue owns the screen then.
        if (PauseMenu.IsOpen || (DialogueRunner.instance != null && DialogueRunner.instance.isRunning))
            return;
        UIWindow.Opened(this, Close);
        window.SetActive(true);
        newBadge.SetActive(false);
        Refresh();
        if (selected == null || selected.item == null)
            Select(FirstFilled());
    }

    public void Close()
    {
        // Mở sổ ca hay bảng manh mối lúc đang kéo thì túi bị đóng giữa chừng, ô đang kéo không còn nhận được lúc thả.
        if (itemDrag.IsDragging)
            itemDrag.Cancel();
        window.SetActive(false);
        UIWindow.Closed(this);
    }

    // Lays the owned items out in pickup order: bag items in the grid, keepsakes in their box.
    void Refresh()
    {
        ItemData selectedItem = selected != null ? selected.item : null;
        int bag = 0, box = 0;
        foreach (string id in Inventory.Items)
        {
            // Đã nằm trên bàn thờ tầng 13 thì không còn trong hộp, dù biến item_ vẫn là 1.
            if (AltarSlot.IsPlaced(id))
                continue;
            ItemData item = database.Find(id);
            if (item == null)
            {
                Debug.LogWarning("Item " + id + " is not in the item database.");
                continue;
            }
            if (item.keepsake && box < keepsakeSlots.Count)
                keepsakeSlots[box++].Set(item);
            else if (!item.keepsake && bag < bagSlots.Count)
                bagSlots[bag++].Set(item);
        }
        for (int i = bag; i < bagSlots.Count; i++)
            bagSlots[i].Set(null);
        for (int i = box; i < keepsakeSlots.Count; i++)
            keepsakeSlots[i].Set(null);
        bagCountText.text = bag + "/" + Inventory.Capacity;

        // Keep the same item selected if it is still there.
        InventorySlot keep = null;
        foreach (InventorySlot slot in AllSlots())
            if (selectedItem != null && slot.item == selectedItem)
                keep = slot;
        Select(keep);
    }

    void Select(InventorySlot slot)
    {
        if (selected != null)
            selected.SetSelected(false);
        selected = slot != null && slot.item != null ? slot : null;
        if (selected != null)
            selected.SetSelected(true);

        ItemData item = selected != null ? selected.item : null;
        detailIcon.sprite = item != null ? item.icon : null;
        detailIcon.enabled = item != null && item.icon != null;
        detailName.text = item != null ? item.displayName : "";
        detailDescription.text = item != null ? item.description : EmptyHint;
    }

    InventorySlot FirstFilled()
    {
        foreach (InventorySlot slot in AllSlots())
            if (slot.item != null)
                return slot;
        return null;
    }

    IEnumerable<InventorySlot> AllSlots()
    {
        foreach (InventorySlot slot in bagSlots)
            yield return slot;
        foreach (InventorySlot slot in keepsakeSlots)
            yield return slot;
    }

    void OnAdded(string id)
    {
        Refresh();
        ItemData item = database.Find(id);
        if (item == null)
            return;
        SoundPlayer.Play(pickupSound);
        arrivals.Enqueue(item);
        if (showingArrivals == null)
            showingArrivals = StartCoroutine(ShowArrivals());
    }

    void OnRemoved(string id) => Refresh();

    IEnumerator ShowArrivals()
    {
        while (arrivals.Count > 0)
        {
            while (DialogueRunner.instance != null && DialogueRunner.instance.isRunning)
                yield return null;

            ItemData item = arrivals.Dequeue();
            toastIcon.sprite = item.icon;
            toastText.text = "Nhận được: <b>" + item.displayName + "</b>";
            lastAnnounced = item.id;

            yield return FadeToast(0, 1, 0.2f);
            yield return new WaitForSecondsRealtime(toastTime);
            yield return FlyIntoBag(item.icon);
            newBadge.SetActive(!isOpen);
            yield return Pulse(bagButton.transform, 0.3f);
        }
        showingArrivals = null;
    }

    // The ID of the last item announced, for tests.
    public string lastAnnounced { get; private set; }

    IEnumerator FadeToast(float from, float to, float time)
    {
        for (float t = 0; t < time; t += Time.unscaledDeltaTime)
        {
            toast.alpha = Mathf.Lerp(from, to, t / time);
            yield return null;
        }
        toast.alpha = to;
    }

    // A copy of the icon moves from the popup to the bag button and shrinks, while the popup fades.
    IEnumerator FlyIntoBag(Sprite icon)
    {
        RectTransform fly = flyingIcon.rectTransform;
        Vector3 start = toastIcon.rectTransform.position;
        Vector3 end = bagButton.transform.position;
        flyingIcon.sprite = icon;
        flyingIcon.enabled = true;
        for (float t = 0; t < flyTime; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0, 1, t / flyTime);
            fly.position = Vector3.Lerp(start, end, k);
            fly.localScale = Vector3.one * Mathf.Lerp(1f, 0.5f, k);
            toast.alpha = 1 - k;
            yield return null;
        }
        flyingIcon.enabled = false;
        toast.alpha = 0;
    }

    static IEnumerator Pulse(Transform target, float time)
    {
        for (float t = 0; t < time; t += Time.unscaledDeltaTime)
        {
            target.localScale = Vector3.one * (1 + 0.25f * Mathf.Sin(Mathf.PI * t / time));
            yield return null;
        }
        target.localScale = Vector3.one;
    }

    // For tests and the demo: which item sits in a slot.
    public string BagSlotItem(int index) => bagSlots[index].item != null ? bagSlots[index].item.id : null;
    public string KeepsakeSlotItem(int index) => keepsakeSlots[index].item != null ? keepsakeSlots[index].item.id : null;
    public Sprite BagSlotIcon(int index) => bagSlots[index].item != null ? bagSlots[index].item.icon : null;
}
