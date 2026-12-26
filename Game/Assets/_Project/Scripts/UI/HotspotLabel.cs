using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Nhãn của hotspot ("Mở", "Thang máy"). Mỗi lúc chỉ một nhãn.
// Chuột: dòng chữ đi theo con trỏ, không có khung để người chơi không tưởng là nút rồi rê tới bấm.
// Cảm ứng: là nút thật nằm trên vật. Chạm nhãn thì hotspot làm, chạm chỗ khác thì nhãn tắt.
public class HotspotLabel : MonoBehaviour
{
    static HotspotLabel instance;

    [SerializeField] RectTransform panel;
    [SerializeField] Button button;
    [SerializeField] TMP_Text text;

    [Header("Kích thước, tính theo canvas 1920 x 1080")]
    [SerializeField] Vector2 touchPadding = new Vector2(80, 36);
    [SerializeField] Vector2 mousePadding = new Vector2(28, 10);
    [Tooltip("Khoảng cách từ đầu con trỏ lên nhãn.")]
    [SerializeField] float mouseGap = 16;
    [Tooltip("Khoảng cách tối thiểu tới mép màn hình.")]
    [SerializeField] float screenMargin = 20;
    [SerializeField] Color mouseBackground = new Color(0, 0, 0, 0.6f);

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] Hotspot target;
    [SerializeField] bool byTouch;
    [SerializeField] float extraGap;

    readonly List<RaycastResult> hits = new List<RaycastResult>();
    Canvas canvas;
    Image background;
    Sprite buttonSprite;

    void Awake()
    {
        instance = this;
        canvas = GetComponentInParent<Canvas>();
        background = (Image)button.targetGraphic;
        buttonSprite = background.sprite;
        button.onClick.AddListener(OnTap);
        panel.gameObject.SetActive(false);
    }

    public static bool IsShowing(Hotspot hotspot) => instance != null && instance.target == hotspot;

    // Trả về false khi scene chưa đặt HotspotUI, để hotspot vẫn bấm được.
    // extraGap: đẩy nhãn lên thêm, dùng khi đang kéo một món đồ ở đầu con trỏ.
    public static bool Show(Hotspot hotspot, bool touch, float extraGap = 0)
    {
        if (instance == null)
        {
            Debug.LogWarning("Scene chưa có prefab HotspotUI nên không hiện được nhãn.", hotspot);
            return false;
        }
        instance.extraGap = extraGap;
        instance.ShowOn(hotspot, touch);
        return true;
    }

    public static void HideFor(Hotspot hotspot)
    {
        if (IsShowing(hotspot))
            instance.Hide();
    }

    void ShowOn(Hotspot hotspot, bool touch)
    {
        target = hotspot;
        byTouch = touch;
        text.text = hotspot.Label;
        panel.sizeDelta = text.GetPreferredValues(hotspot.Label) + (touch ? touchPadding : mousePadding);
        background.sprite = touch ? buttonSprite : null;
        background.color = touch ? Color.white : mouseBackground;
        // Với chuột, nhãn không được chắn con trỏ: chắn thì vật mất rê chuột, nhãn tắt rồi hiện lại liên tục.
        background.raycastTarget = touch;
        Refresh();
    }

    void Hide()
    {
        target = null;
        panel.gameObject.SetActive(false);
    }

    void Update()
    {
        if (target == null)
            return;
        Pointer pointer = Pointer.current;
        bool pressedElsewhere = byTouch && pointer != null && pointer.press.wasPressedThisFrame
                                && !HitsLabelOrTarget(pointer.position.ReadValue());
        if (pressedElsewhere)
            Hide();
        else
            Refresh();
    }

    // Thông báo và hộp thoại được ưu tiên: nhãn tạm ẩn, hết thì hiện lại nếu con trỏ vẫn ở trên vật.
    void Refresh()
    {
        bool talking = DialogueRunner.instance != null && DialogueRunner.instance.isRunning;
        bool visible = !talking && !NoticeUI.IsShowing;
        panel.gameObject.SetActive(visible);
        if (visible)
            Place(byTouch ? TopOf((RectTransform)target.transform)
                          : Pointer.current.position.ReadValue() + new Vector2(0, (mouseGap + extraGap) * canvas.scaleFactor));
    }

    // point là chỗ đặt giữa cạnh dưới của nhãn. Đẩy vào trong nếu sát mép màn hình.
    void Place(Vector2 point)
    {
        Vector2 size = panel.rect.size * canvas.scaleFactor;
        float margin = screenMargin * canvas.scaleFactor;
        point.x = Mathf.Clamp(point.x, margin + size.x / 2, Screen.width - margin - size.x / 2);
        point.y = Mathf.Clamp(point.y, margin, Screen.height - margin - size.y);
        panel.position = point;
    }

    static Vector2 TopOf(RectTransform hotspot)
    {
        Canvas source = hotspot.GetComponentInParent<Canvas>().rootCanvas;
        Camera view = source.renderMode == RenderMode.ScreenSpaceOverlay ? null : source.worldCamera;
        Vector2 top = new Vector2(hotspot.rect.center.x, hotspot.rect.yMax);
        return RectTransformUtility.WorldToScreenPoint(view, hotspot.TransformPoint(top));
    }

    bool HitsLabelOrTarget(Vector2 position)
    {
        hits.Clear();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = position }, hits);
        if (hits.Count == 0)
            return false;
        Transform top = hits[0].gameObject.transform;
        return top.IsChildOf(panel) || top.IsChildOf(target.transform);
    }

    void OnTap()
    {
        // Nút vừa bấm giữ focus, phím Space qua câu thoại sẽ bấm lại nó.
        EventSystem.current.SetSelectedGameObject(null);
        if (target == null)
            return;
        Hotspot tapped = target;
        Hide();
        tapped.Act();
    }
}
