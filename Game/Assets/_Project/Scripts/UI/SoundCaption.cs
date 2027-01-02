using TMPro;
using UnityEngine;

// Phụ đề cho tiếng động quan trọng, để tắt tiếng vẫn biết đường tránh. Không dùng NoticeUI,
// vì đang có thông báo thì không bấm được vật trong phòng, mà lúc này người chơi cần chạy.
public class SoundCaption : MonoBehaviour
{
    static SoundCaption instance;

    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text text;
    [SerializeField] float fadeTime = 0.4f;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] float secondsLeft;

    void Awake()
    {
        instance = this;
        group.alpha = 0;
    }

    public static void Show(string message, float seconds)
    {
        instance.text.text = message;
        instance.secondsLeft = seconds;
    }

    void Update()
    {
        bool talking = DialogueRunner.instance != null && DialogueRunner.instance.isRunning;
        secondsLeft = Mathf.Max(0, secondsLeft - Time.deltaTime);
        group.alpha = talking ? 0 : Mathf.Clamp01(secondsLeft / fadeTime);
    }
}
