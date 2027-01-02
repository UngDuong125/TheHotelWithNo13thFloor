using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Nút nhạc hộp cùng hàng với Sổ ca, Túi đồ (hoặc phím N): hồi 5 điểm, chờ 20 giây mới dùng lại được.
// Chỉ hiện khi Châu đang cầm nhạc hộp M01. Ở tầng 13 thật, đặt nó lên bàn thờ rồi thì không dùng để hồi được nữa.
public class MusicBoxButton : MonoBehaviour
{
    [SerializeField] CanvasGroup group;
    [SerializeField] Button button;
    [Tooltip("Biểu tượng sáng kiểu Filled nằm trên bản mờ, đầy dần tới khi dùng lại được.")]
    [SerializeField] Image readyFill;
    [SerializeField] AudioSource audioSource;
    [SerializeField] float gain = 5f;
    [SerializeField] float cooldown = 20f;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] float secondsLeft;

    void Awake()
    {
        button.onClick.AddListener(Play);
    }

    void Update()
    {
        secondsLeft = Mathf.Max(0, secondsLeft - Time.deltaTime);
        readyFill.fillAmount = 1 - secondsLeft / cooldown;

        bool talking = DialogueRunner.instance != null && DialogueRunner.instance.isRunning;
        bool visible = Inventory.Has("M01") && !AltarSlot.IsPlaced("M01") && !talking;
        group.alpha = visible ? 1 : 0;
        group.blocksRaycasts = visible;
        button.interactable = secondsLeft <= 0;

        Keyboard keyboard = Keyboard.current;
        if (visible && keyboard != null && keyboard.nKey.wasPressedThisFrame)
            Play();
    }

    void Play()
    {
        // Nút vừa bấm giữ focus, phím Space qua câu thoại sẽ bấm lại nó.
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
        if (secondsLeft > 0 || Floor13Pause.IsWindowOpen)
            return;
        secondsLeft = cooldown;
        audioSource.Play();
        Sanity.instance.ChangeSanity(gain);
    }
}
