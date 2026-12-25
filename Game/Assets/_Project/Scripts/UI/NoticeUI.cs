using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Dòng thông báo ngắn trên màn hình: manh mối mới, đã xác nhận sự thật, trễ giờ, chưa thể hết ca...
// Gọi NoticeUI.Show("...") từ bất kỳ đâu. Nhiều thông báo liền nhau thì hiện lần lượt.
// Scene chưa đặt NoticeUI thì chữ vẫn ra Console, để không mất thông tin khi thử.
public class NoticeUI : MonoBehaviour
{
    public static NoticeUI instance { get; private set; }

    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text text;
    [SerializeField] float showTime = 2.5f;

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] string current;
    [SerializeField] int waiting;

    readonly Queue<string> queue = new Queue<string>();
    float timer;

    void Awake()
    {
        instance = this;
        group.alpha = 0;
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
            if (timer <= 0)
            {
                group.alpha = 0;
                current = null;
            }
        }
        else if (queue.Count > 0 && !talking)
        {
            current = queue.Dequeue();
            text.text = current;
            group.alpha = 1;
            timer = showTime;
        }
        waiting = queue.Count;
    }
}
