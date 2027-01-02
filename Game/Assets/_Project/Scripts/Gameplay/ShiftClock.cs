using TMPro;
using UnityEngine;

// Đồng hồ ca trên HUD, chỉ hiển thị. Giờ đổi theo hành động trong ShiftTime.
public class ShiftClock : MonoBehaviour
{
    [SerializeField] TMP_Text clockText;

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] int shownMinutes = -1;

    void Update()
    {
        // Hội thoại cộng phút ngay khi vào đoạn, nên chờ nói xong mới đổi số.
        bool talking = DialogueRunner.instance != null && DialogueRunner.instance.isRunning;
        if (talking && shownMinutes >= 0)
            return;
        int minutes = ShiftTime.Minutes;
        if (minutes == shownMinutes)
            return;
        shownMinutes = minutes;
        clockText.text = ShiftTime.Format(minutes);
    }
}
