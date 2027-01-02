using UnityEngine;

// Chỗ nghỉ ở quầy lễ tân: hỏi lại rồi mới cho đồng hồ nhảy tới lúc nút 13 sáng, vì giờ đã qua không lấy lại được.
// Hotspot Rest gọi Ask. Hotspot đó tự ẩn từ 00:13.
public class RestSpot : MonoBehaviour
{
    [SerializeField] ShiftEndConfirm confirm;
    [Tooltip("{0} là giờ hiện tại, {1} là giờ thức dậy.")]
    [TextArea] [SerializeField] string question = "Bây giờ là {0}.\nNghỉ thì tới {1} mới dậy.";
    [SerializeField] string restLabel = "Nghỉ";
    [SerializeField] string stayLabel = "Chưa nghỉ";
    [TextArea] [SerializeField] string restedLine = "Châu ngồi xuống sau quầy, chợp mắt một lúc.";

    public void Ask()
    {
        string text = string.Format(question, ShiftTime.Format(ShiftTime.Minutes), ShiftTime.Format(Floor13.WindowStart));
        confirm.Ask(text, Rest, restLabel, stayLabel);
    }

    void Rest()
    {
        DialogueVariables.Set(ShiftTime.Variable, Floor13.WindowStart);
        NoticeUI.Show(restedLine);
    }
}
