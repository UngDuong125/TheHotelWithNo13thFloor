using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Dòng thông báo ngắn trên màn hình: manh mối mới, đã xác nhận sự thật, trễ giờ, chưa thể hết ca...
// Gọi NoticeUI.Show("...") từ bất kỳ đâu. Nhiều thông báo liền nhau thì hiện lần lượt.
// Người chơi đọc xong sớm thì bấm nút X hoặc phím X để tắt.
// Scene chưa đặt NoticeUI thì chữ vẫn ra Console, để không mất thông tin khi thử.
public class NoticeUI : MonoBehaviour
{
    public static NoticeUI instance { get; private set; }

    // Tính cả thông báo đang chờ, vì giữa hai thông báo liền nhau có một khung hình không hiện gì.
    public static bool IsShowing => instance != null && (instance.group.alpha > 0 || instance.queue.Count > 0);

    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text text;
    [SerializeField] Button closeButton;
    [SerializeField] float showTime = 2.5f;
    [Tooltip("Khoảng trống giữa chữ và khung, cộng cả hai bên.")]
    [SerializeField] Vector2 padding = new Vector2(160, 40);

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] string current;
    [SerializeField] int waiting;

    readonly Queue<string> queue = new Queue<string>();
    float timer;
    RectTransform box;
    Vector2 minSize;

    void Awake()
    {
        instance = this;
        box = (RectTransform)group.transform;
        minSize = box.sizeDelta;
        closeButton.onClick.AddListener(Close);
        SetVisible(false);
    }

    public static void Show(string message)
    {
        if (instance == null)
        {
            Debug.Log("Thông báo (chưa có NoticeUI trong scene): " + message);
            return;
        }
        // Làm sai liền tay thì cùng một câu không xếp hàng chờ nhau, chỉ hiện lâu thêm.
        if (instance.timer > 0 && instance.current == message)
            instance.timer = instance.showTime;
        else if (!instance.queue.Contains(message))
            instance.queue.Enqueue(message);
    }

    void Update()
    {
        // Bảng tạm dừng và ảnh manh mối che mất thông báo, nên giữ lại chờ đóng.
        if (PauseMenu.IsOpen || ClueImageUI.IsShowing)
            return;
        // Hộp thoại đang chạy thì giữ thông báo lại, tránh che lời thoại.
        bool talking = DialogueRunner.instance != null && DialogueRunner.instance.isRunning;
        if (timer > 0)
        {
            timer -= Time.unscaledDeltaTime;
            Keyboard keyboard = Keyboard.current;
            if (timer <= 0 || (keyboard != null && keyboard.xKey.wasPressedThisFrame))
                Close();
        }
        else if (queue.Count > 0 && !talking)
        {
            current = queue.Dequeue();
            text.text = Regex.Replace(current, @"(?<=[.!?]) +", "\n");
            FitBox();
            SetVisible(true);
            timer = showTime;
        }
        waiting = queue.Count;
    }

    // Mỗi câu một dòng: khung rộng ra theo câu dài nhất, chỉ xuống dòng giữa câu khi đã gần hết bề ngang màn hình.
    void FitBox()
    {
        float maxWidth = ((RectTransform)box.parent).rect.width - padding.x;
        Vector2 oneLine = text.GetPreferredValues(text.text, Mathf.Infinity, Mathf.Infinity);
        float width = Mathf.Clamp(Mathf.Ceil(oneLine.x) + padding.x, minSize.x, maxWidth);
        float height = text.GetPreferredValues(text.text, width - padding.x, Mathf.Infinity).y + padding.y;
        box.sizeDelta = new Vector2(width, Mathf.Max(minSize.y, height));
    }

    void Close()
    {
        // Nút vừa bấm giữ focus, phím Space qua câu thoại sẽ bấm lại nó.
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == closeButton.gameObject)
            EventSystem.current.SetSelectedGameObject(null);
        timer = 0;
        current = null;
        SetVisible(false);
    }

    void SetVisible(bool visible)
    {
        group.alpha = visible ? 1 : 0;
        group.interactable = visible;
        group.blocksRaycasts = visible;
    }
}
