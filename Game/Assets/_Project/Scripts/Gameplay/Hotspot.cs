using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Một điểm chạm được trong phòng: đồ vật, cửa hoặc nhân vật. Đặt trên ảnh trong suốt che lên vật trong ảnh nền.
// Chuột: rê vào hiện nhãn, bấm một lần là làm.
// Cảm ứng: không rê được nên chạm lần đầu hiện nhãn, chạm nhãn hoặc chạm lại vật thì làm.
// Điểm bất thường (needsObserve) phải bấm nút Quan sát mới lộ ra, trước đó rê hay bấm đều không có gì,
// để người chơi không thể rê chuột khắp phòng tìm hết mà không tốn phút nào.
// Vật vẽ rõ trong ảnh thì đặt thêm Unseen Line: bấm được, nhưng chỉ nhắc phải Quan sát.
// Trạng thái lưu ở biến hs_<id>: 0 chưa thấy, 1 đã thấy, 2 đã dùng.
[RequireComponent(typeof(Image))]
public class Hotspot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    const int Seen = 1;
    const int Used = 2;

    [Tooltip("Tên riêng trong cả game, không dấu, có mã phòng. Ví dụ L02_drawer. Để trống với cửa và nhân vật: không lưu trạng thái, dùng lại mãi.")]
    [SerializeField] string id;
    [Tooltip("Chữ hiện khi rê chuột vào, nên ngắn. Ví dụ Mở, Bấm chuông, Thang máy.")]
    [SerializeField] string label;

    [Header("Điều kiện")]
    [Tooltip("Điểm bất thường: phải bấm Quan sát mới thấy và mới bấm được. Cần có id.")]
    [SerializeField] bool needsObserve;
    [Tooltip("Không bắt buộc, chỉ dùng cùng Needs Observe. Đặt cho vật vẽ rõ trong ảnh: chưa Quan sát mà bấm thì hiện câu này, để người chơi không tưởng là bấm hỏng.")]
    [TextArea] [SerializeField] string unseenLine;
    [Tooltip("Chưa đúng thì hotspot coi như không có trong phòng.")]
    [SerializeField] List<DialogueCondition> showWhen = new List<DialogueCondition>();
    [Tooltip("Chưa đúng thì chỉ hiện câu báo khóa.")]
    [SerializeField] List<DialogueCondition> useWhen = new List<DialogueCondition>();
    [TextArea] [SerializeField] string lockedLine;

    [Header("Kéo vật từ túi vào")]
    [Tooltip("Để trống: vật nào kéo vào cũng báo không dùng được. Cửa khóa: vật là chìa, Effects đặt open_<phòng> thành 1, Use When của cửa đọc biến đó.")]
    [SerializeField] List<HotspotItemUse> itemUses = new List<HotspotItemUse>();

    [Header("Khi làm")]
    [Tooltip("Không bắt buộc. Mã vật nhận được, ví dụ I04. Túi đầy thì vật vẫn nằm lại.")]
    [SerializeField] string itemId;
    [Tooltip("Không bắt buộc. Câu ngắn hiện lên khi làm.")]
    [TextArea] [SerializeField] string line;
    [SerializeField] List<DialogueEffect> effects = new List<DialogueEffect>();
    [Tooltip("Ví dụ NonPlayerCharacter.Talk, SceneFader.FadeTo, bật bảng câu đố.")]
    [SerializeField] UnityEvent onUse;

    [Header("Tiếng (không bắt buộc)")]
    [Tooltip("Phát khi làm được. Cửa sang phòng khác thì đặt tiếng ở Scene Door.")]
    [SerializeField] AudioClip useSound;
    [Tooltip("Phát cùng câu báo khóa, ví dụ tiếng lắc tay nắm.")]
    [SerializeField] AudioClip lockedSound;

    [Header("Đã dùng")]
    [Tooltip("Để trống: làm một lần là xong. Có điều kiện: chỉ xong khi điều kiện đúng, ví dụ p01_done.")]
    [SerializeField] List<DialogueCondition> doneWhen = new List<DialogueCondition>();
    [Tooltip("Đã dùng rồi vẫn bấm lại được, ví dụ đọc lại tờ giấy.")]
    [SerializeField] bool canRepeat;

    [Header("Hình")]
    [SerializeField] Image glow;
    [SerializeField] GameObject doneMark;
    [Tooltip("Không bắt buộc. Ảnh rời của vật, tắt đi khi đã lấy hoặc khi hotspot chưa hiện.")]
    [SerializeField] GameObject itemVisual;
    [Tooltip("Độ sáng cao nhất của viền ngay sau khi bấm Quan sát.")]
    [Range(0, 1)] [SerializeField] float brightAlpha = 0.45f;
    [Tooltip("Độ sáng của viền sau khi lắng xuống.")]
    [Range(0, 1)] [SerializeField] float faintAlpha = 0.12f;
    [SerializeField] float brightTime = 5;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] int state;
    [SerializeField] bool shown;

    // Các hotspot của phòng đang bật, để nút Quan sát duyệt qua.
    public static readonly List<Hotspot> InRoom = new List<Hotspot>();

    public string Label => label;
    public bool CanReveal => shown && needsObserve && state == 0;

    // Nơi nhận nhiều món và tự xét đúng sai, như ô bàn thờ. Có thì không dùng danh sách Item Uses. Trả về false là không dùng được.
    public Func<string, bool> TakesItem { get; set; }

    bool HasState => !string.IsNullOrEmpty(id);
    string Variable => "hs_" + id;

    Image area;
    float brightUntil;

    void Awake()
    {
        area = GetComponent<Image>();
        if (string.IsNullOrEmpty(label))
            Debug.LogWarning("Hotspot " + name + " chưa đặt nhãn.", this);
        if (!HasState && (needsObserve || !string.IsNullOrEmpty(itemId) || doneWhen.Count > 0))
            Debug.LogWarning("Hotspot " + name + " cần id để nhớ đã thấy hay đã dùng.", this);
        if (useWhen.Count > 0 && string.IsNullOrEmpty(lockedLine))
            Debug.LogWarning("Hotspot " + name + " có thể bị khóa nhưng chưa có câu báo khóa.", this);
        foreach (HotspotItemUse use in itemUses)
            if (string.IsNullOrEmpty(use.itemId) || (use.when.Count > 0 && string.IsNullOrEmpty(use.notYetLine)))
                Debug.LogWarning("Hotspot " + name + " có vật dùng được bị thiếu mã vật hoặc câu báo chưa tới lúc.", this);
    }

    void OnEnable()
    {
        foreach (Hotspot other in InRoom)
            if (HasState && other.id == id)
                Debug.LogWarning("Hai hotspot trong phòng cùng id " + id + ".", this);
        InRoom.Add(this);
        DialogueVariables.Changed += OnVariableChanged;
        Refresh();
    }

    void OnDisable()
    {
        InRoom.Remove(this);
        DialogueVariables.Changed -= OnVariableChanged;
        HotspotLabel.HideFor(this);
    }

    // Vừa lộ ra thì nhấp nháy vài giây cho dễ tìm, sau đó lắng xuống viền rất mờ để không rối phòng.
    void Update()
    {
        if (!glow.enabled)
            return;
        float left = state == Seen ? brightUntil - Time.time : 0;
        float pulse = GameSettings.ReduceFlicker
            ? brightAlpha
            : Mathf.Lerp(faintAlpha, brightAlpha, (Mathf.Sin(Time.time * 2.5f) + 1) / 2);
        Color color = glow.color;
        color.a = Mathf.Lerp(faintAlpha, pulse, left);
        glow.color = color;
    }

    void OnVariableChanged(string variable, int from, int to) => Refresh();

    void Refresh()
    {
        shown = DialogueVariables.AllTrue(showWhen);
        if (HasState && doneWhen.Count > 0 && DialogueVariables.AllTrue(doneWhen))
            SetState(Used);
        state = HasState ? DialogueVariables.Get(Variable) : 0;

        bool used = state == Used;
        area.raycastTarget = shown && (!CanReveal || !string.IsNullOrEmpty(unseenLine)) && (!used || canRepeat);
        glow.enabled = shown && needsObserve && state >= Seen;
        doneMark.SetActive(shown && used);
        if (itemVisual != null)
            itemVisual.SetActive(shown && !(used && !string.IsNullOrEmpty(itemId)));
        if (!area.raycastTarget)
            HotspotLabel.HideFor(this);
    }

    // Không hạ trạng thái: đã dùng rồi thì không quay về đã thấy.
    void SetState(int value)
    {
        if (HasState && DialogueVariables.Get(Variable) < value)
            DialogueVariables.Set(Variable, value);
    }

    public void Reveal()
    {
        brightUntil = Time.time + brightTime;
        SetState(Seen);
    }

    public void OnPointerEnter(PointerEventData pointer)
    {
        if (!IsTouch(pointer))
            HotspotLabel.Show(this, false);
    }

    public void OnPointerExit(PointerEventData pointer)
    {
        if (!IsTouch(pointer))
            HotspotLabel.HideFor(this);
    }

    public void OnPointerClick(PointerEventData pointer)
    {
        if (pointer.button != PointerEventData.InputButton.Left || IsBusy())
            return;
        if (IsTouch(pointer) && !HotspotLabel.IsShowing(this) && HotspotLabel.Show(this, true))
            return;
        if (IsTouch(pointer))
            HotspotLabel.HideFor(this);
        Act();
    }

    // HotspotLabel cũng gọi khi người chơi chạm nhãn trên màn hình cảm ứng.
    public void Act()
    {
        if (IsBusy())
            return;
        if (CanReveal)
        {
            if (!ObserveTutorial.TryShow())
                NoticeUI.Show(unseenLine);
            return;
        }
        if (!DialogueVariables.AllTrue(useWhen))
        {
            SoundPlayer.Play(lockedSound);
            NoticeUI.Show(LockedLine());
            return;
        }
        if (!string.IsNullOrEmpty(itemId) && !Inventory.Add(itemId))
        {
            NoticeUI.Show("Túi đồ đã đầy.");
            return;
        }

        SoundPlayer.Play(useSound);
        if (doneWhen.Count == 0)
            SetState(Used);
        Apply(effects);
        if (!string.IsNullOrEmpty(line))
            NoticeUI.Show(line);
        onUse.Invoke();
    }

    // HotspotItemUse cũng gọi. Vật đã có manh mối mà bấm lại thì vẫn mở ảnh, để đọc kỹ thêm.
    public static void Apply(List<DialogueEffect> effects)
    {
        foreach (DialogueEffect effect in effects)
        {
            DialogueVariables.Apply(effect);
            if (ClueBoardUI.instance != null)
                ClueBoardUI.instance.ShowPictureOf(effect.variable);
        }
    }

    // Người chơi kéo một món từ túi thả vào đây. Trả về false khi món đó không dùng được ở chỗ này.
    public bool UseItem(string item)
    {
        if (TakesItem != null)
            return TakesItem(item);
        foreach (HotspotItemUse use in itemUses)
        {
            if (use.itemId != item)
                continue;
            if (use.IsReady)
                use.Use();
            else
                NoticeUI.Show(use.notYetLine);
            return true;
        }
        return false;
    }

    // Đã có đúng vật trong túi thì nhắc kéo vào, để người chơi không tưởng là còn thiếu đồ.
    string LockedLine()
    {
        foreach (HotspotItemUse use in itemUses)
        {
            if (!Inventory.Has(use.itemId))
                continue;
            string hint = use.IsReady ? use.hintLine : use.notYetLine;
            if (!string.IsNullOrEmpty(hint))
                return hint;
        }
        return lockedLine;
    }

    static bool IsTouch(PointerEventData pointer) =>
        pointer is ExtendedPointerEventData extended && extended.pointerType == UIPointerType.Touch;

    // Thông báo hiện lần lượt, nên bấm tiếp lúc này thì thông báo sau sẽ hiện trễ.
    public static bool IsBusy()
    {
        DialogueRunner runner = DialogueRunner.instance;
        bool talking = runner != null && (runner.isRunning || runner.changedThisFrame);
        return talking || NoticeUI.IsShowing;
    }
}
