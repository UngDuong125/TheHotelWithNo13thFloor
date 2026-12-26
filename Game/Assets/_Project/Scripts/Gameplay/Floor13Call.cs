using UnityEngine;

// Báo một lần mỗi ca khi tới khung giờ lên tầng 13. Không báo ở ca 1 vì chưa lên được.
// Biến f13_called giữ số của ca đã báo, nên sang ca mới không cần đặt lại.
public class Floor13Call : MonoBehaviour
{
    const string Called = "f13_called";

    [TextArea] [SerializeField] string line = "00:13. Có tiếng thang máy chạy.";
    [TextArea] [SerializeField] string lastNightLine = "Đồng hồ đứng lại ở 00:13. Chỉ còn thang máy đang chờ.";

    void Update()
    {
        // Đồng hồ thường nhảy lúc đang rời phòng: chờ sang phòng mới, kẻo thông báo mất theo scene cũ.
        if (SceneFader.instance != null && SceneFader.instance.IsLeaving)
            return;
        int night = DialogueVariables.Get("night");
        bool canGo = Floor13.IsInWindow && Floor13.State == Floor13.ButtonState.Ready;
        if (!canGo || DialogueVariables.Get(Called) == night)
            return;
        DialogueVariables.Set(Called, night);
        NoticeUI.Show(Floor13.IsOnlyWay ? lastNightLine : line);
    }
}
