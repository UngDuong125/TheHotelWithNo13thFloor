using System.Collections;
using UnityEngine;

// EV07: đồng hồ sảnh chết ở 00:13 suốt hai ca đầu, từ ca 3 thì nhích thêm một phút.
// Lần đầu thấy trong ca thì kim nhích ngay trước mắt, các lần sau đã nằm sẵn ở chỗ mới.
public class LobbyClock : MonoBehaviour
{
    const string SeenNight = "ev07_night";
    const int FirstNight = 3;
    const float DegreesPerMinute = 6;

    [SerializeField] RectTransform hourHand;
    [SerializeField] RectTransform minuteHand;
    [SerializeField] int stoppedMinute = 13;
    [SerializeField] int movedMinute = 14;
    [Tooltip("Số giây rảnh tay trước khi kim nhích.")]
    [SerializeField] float delay = 2;
    [SerializeField] float turnTime = 0.25f;
    [SerializeField] AudioClip tickSound;
    [TextArea] [SerializeField] string line = "Kim đồng hồ sảnh vừa nhích khỏi 00:13.";

    IEnumerator Start()
    {
        int night = DialogueVariables.Get("night");
        bool seen = DialogueVariables.Get(SeenNight) >= FirstNight;
        ShowTime(night >= FirstNight && seen ? movedMinute : stoppedMinute);
        if (night < FirstNight || seen)
            yield break;

        for (float idle = 0; idle < delay; idle += Time.deltaTime)
        {
            if (Hotspot.IsBusy() || Floor13Pause.IsWindowOpen || ShiftManager.IsCardShown)
                idle = 0;
            yield return null;
        }
        if (SceneFader.instance != null && SceneFader.instance.IsLeaving)
            yield break;
        DialogueVariables.Set(SeenNight, night);
        SoundPlayer.Play(tickSound);
        for (float t = 0; t < turnTime; t += Time.deltaTime)
        {
            ShowTime(Mathf.Lerp(stoppedMinute, movedMinute, t / turnTime));
            yield return null;
        }
        ShowTime(movedMinute);
        NoticeUI.Show(line);
    }

    void ShowTime(float minute)
    {
        minuteHand.localEulerAngles = new Vector3(0, 0, -minute * DegreesPerMinute);
        hourHand.localEulerAngles = new Vector3(0, 0, -minute * 0.5f);
    }
}
