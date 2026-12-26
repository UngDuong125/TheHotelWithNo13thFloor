using System.Collections.Generic;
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

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] string current;
    [SerializeField] int waiting;

    readonly Queue<string> queue = new Queue<string>();
    float timer;

    void Awake()
    {
        instance = this;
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
        instance.queue.Enqueue(message);
    }

    void Update()
    {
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
            text.text = current;
            SetVisible(true);
            timer = showTime;
        }
        waiting = queue.Count;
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
