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
        int minutes = ShiftTime.Minutes;
        if (minutes == shownMinutes)
            return;
        shownMinutes = minutes;
        clockText.text = ShiftTime.Format(minutes);
    }
}
