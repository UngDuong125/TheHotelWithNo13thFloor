using UnityEngine;

// Mở túi đồ, sổ ca, bảng manh mối hay tạm dừng thì cả tầng 13 đứng yên: Bóng Cháy, tiếng gõ, Tỉnh táo, thời gian chờ.
// Nhờ vậy người chơi đọc không bị đánh oan, và cũng không thể mở túi để né đòn.
public class Floor13Pause : MonoBehaviour
{
    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isPaused;

    public static bool IsWindowOpen => IsBookOpen || PauseMenu.IsOpen;

    public static bool IsBookOpen =>
        (InventoryUI.instance != null && InventoryUI.instance.isOpen)
        || (ShiftLogUI.instance != null && ShiftLogUI.instance.isOpen)
        || (ClueBoardUI.instance != null && ClueBoardUI.instance.isOpen);

    void Update()
    {
        if (IsWindowOpen != isPaused)
            SetPaused(!isPaused);
    }

    // timeScale là của cả game: rời tầng 13 mà không trả lại thì scene sau cũng đứng yên.
    void OnDisable() => SetPaused(false);

    void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = paused ? 0 : 1;
    }
}
