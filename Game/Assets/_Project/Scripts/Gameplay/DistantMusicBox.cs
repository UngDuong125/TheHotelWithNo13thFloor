using System.Collections;
using UnityEngine;

// EV03: từ ca 2, gần 00:13 có tiếng nhạc hộp văng vẳng. Đây là chỗ người chơi nghe giai điệu của P10 trước khi phải bấm lại,
// nên phải nghe trọn một lần mới tính là xong; đổi phòng giữa chừng thì phòng sau phát lại.
public class DistantMusicBox : MonoBehaviour
{
    // Giữ số của ca đã phát, nên sang ca mới không cần đặt lại.
    const string PlayedNight = "ev03_night";
    const int FirstNight = 2;

    [Tooltip("Bắt đầu từ phút này của ca. 123 là 00:03.")]
    [SerializeField] int fromMinute = 123;
    [SerializeField] AudioSource audioSource;
    [TextArea] [SerializeField] string line = "Có tiếng nhạc hộp văng vẳng đâu đây.";
    [Tooltip("Số giây chờ sau khi vào phòng.")]
    [SerializeField] float delay = 2;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isPlaying;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(delay);
        while (!CanPlay())
            yield return null;
        isPlaying = true;
        NoticeUI.Show(line);
        audioSource.Play();
        yield return new WaitForSeconds(audioSource.clip.length);
        isPlaying = false;
        DialogueVariables.Set(PlayedNight, DialogueVariables.Get("night"));
    }

    bool CanPlay()
    {
        int night = DialogueVariables.Get("night");
        // Trên tầng 13 đã có tiếng đàn riêng.
        return night >= FirstNight && DialogueVariables.Get(PlayedNight) != night
            && ShiftTime.Minutes >= fromMinute && ShiftTime.Minutes <= Floor13.WindowEnd
            && Sanity.instance == null
            && !Hotspot.IsBusy()
            && !(SceneFader.instance != null && SceneFader.instance.IsLeaving);
    }
}
