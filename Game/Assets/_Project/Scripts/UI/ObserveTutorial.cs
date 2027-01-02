using UnityEngine;

// Hướng dẫn nút Quan sát, hiện một lần: lần đầu bấm vào vật cần quan sát thì làm tối màn hình,
// chỉ chừa nút Quan sát trong vòng vàng. Bấm nút (hoặc phím Q) là xong.
// Lớp tối nằm ở canvas riêng, cao hơn HUD và thấp hơn hộp thoại.
public class ObserveTutorial : MonoBehaviour
{
    public const string Done = "tut_observe";

    static ObserveTutorial instance;

    [SerializeField] GameObject overlay;
    [SerializeField] RectTransform ring;
    [SerializeField] float pulseSize = 0.06f;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isWaiting;

    void Awake()
    {
        instance = this;
        overlay.SetActive(false);
    }

    // Trả về false khi không cần hướng dẫn nữa, để hotspot hiện câu nhắc như thường.
    public static bool TryShow()
    {
        if (instance == null || GameSettings.HideTutorial || DialogueVariables.Get(Done) != 0)
            return false;
        instance.isWaiting = true;
        return true;
    }

    void Update()
    {
        if (DialogueVariables.Get(Done) != 0 || GameSettings.HideTutorial)
            isWaiting = false;
        overlay.SetActive(isWaiting && !Floor13Pause.IsWindowOpen && !Hotspot.IsBusy());
        float pulse = GameSettings.ReduceFlicker ? 0 : Mathf.Sin(Time.unscaledTime * 4) * pulseSize;
        ring.localScale = Vector3.one * (1 + pulse);
    }
}
