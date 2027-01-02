using UnityEngine;

// Ẩn cả một cụm nút hay khay khi hộp thoại mở, vì hộp thoại trong suốt một phần nên cụm nằm dưới vẫn lộ ra.
// Dùng CanvasGroup chứ không tắt object, để script trên cụm đó vẫn chạy. Ẩn một hình nhân vật thì dùng HideWhileTalking.
[RequireComponent(typeof(CanvasGroup))]
public class HideGroupWhileTalking : MonoBehaviour
{
    CanvasGroup group;

    // Nơi khác muốn ẩn hẳn cụm này, kể cả khi không nói chuyện.
    public bool KeepHidden { get; set; }

    void Awake() => group = GetComponent<CanvasGroup>();

    void Update()
    {
        bool talking = DialogueRunner.instance != null && DialogueRunner.instance.isRunning;
        bool visible = !talking && !KeepHidden;
        group.alpha = visible ? 1 : 0;
        group.blocksRaycasts = visible;
    }
}
