using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// EV01: Châu đứng ở sảnh sau 23:00 của ca 1 thì thang máy tự chạy lên 12 rồi về B1, để người chơi để ý tới bảng số tầng.
// Chỉ xảy ra một lần. Bỏ đi giữa chừng thì chưa tính, lần sau về sảnh sẽ chạy lại.
public class ElevatorSelfRun : MonoBehaviour
{
    const string Done = "ev01_done";
    const int TopFloor = 12;

    [Tooltip("Số tầng trên cửa thang máy.")]
    [SerializeField] TMP_Text floorText;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip chimeSound;
    [Tooltip("23:00 là shift_minutes = 60.")]
    [SerializeField] List<DialogueCondition> when = new List<DialogueCondition>();
    [TextArea] [SerializeField] string line = "[Tiếng thang máy] Thang máy tự chạy.";
    [Tooltip("Số giây chờ màn hình sáng hẳn.")]
    [SerializeField] float delay = 1.5f;
    [SerializeField] float secondsPerFloor = 0.35f;
    [Tooltip("Số giây dừng ở tầng 12.")]
    [SerializeField] float topPause = 1;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isRunning;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(delay);
        while (!CanRun())
            yield return null;

        isRunning = true;
        NoticeUI.Show(line);
        for (int floor = 1; floor <= TopFloor; floor++)
            yield return Pass(floor.ToString());
        audioSource.PlayOneShot(chimeSound);
        yield return new WaitForSeconds(topPause);
        for (int floor = TopFloor - 1; floor >= 1; floor--)
            yield return Pass(floor.ToString());
        yield return Pass("B1");
        audioSource.PlayOneShot(chimeSound);
        isRunning = false;
        DialogueVariables.Set(Done, 1);
    }

    bool CanRun() =>
        DialogueVariables.Get(Done) == 0
        && DialogueVariables.AllTrue(when)
        && !Hotspot.IsBusy()
        && !(SceneFader.instance != null && SceneFader.instance.IsLeaving);

    IEnumerator Pass(string floor)
    {
        floorText.text = floor;
        yield return new WaitForSeconds(secondsPerFloor);
    }
}
