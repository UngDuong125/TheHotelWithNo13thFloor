using System.Collections;
using UnityEngine;

public class ElevatorPanel : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip pressSound;
    [SerializeField] AudioClip chimeSound;
    [Tooltip("Tiếng lúc thang bắt đầu đi, không dài quá Travel Time.")]
    [SerializeField] AudioClip moveSound;
    [SerializeField] AudioClip doorSound;
    [Tooltip("Bấm nút chưa đi được.")]
    [SerializeField] AudioClip lockedSound;
    [SerializeField] float travelTime = 2f;
    [Tooltip("Từ tiếng chuông tới lúc cửa bắt đầu mở.")]
    [SerializeField] float chimeToDoor = 0.4f;
    [Tooltip("Từ lúc cửa bắt đầu mở tới lúc mờ màn hình.")]
    [SerializeField] float doorToFade = 0.6f;
    [SerializeField] float shakeTime = 0.3f;
    [SerializeField] float shakeDistance = 4f;
    bool travelling;

    public bool IsTravelling => travelling;

    bool shaking;

    public void Press(ElevatorButton button)
    {
        if (travelling) return; // the lift is already on its way; later presses change nothing
        audioSource.PlayOneShot(pressSound);
        if (button.IsLocked)
        {
            SoundPlayer.Play(lockedSound);
            if (!shaking)
                StartCoroutine(Shake(button.transform));
            if (!string.IsNullOrEmpty(button.LockedLine) && !NoticeUI.IsShowing)
                NoticeUI.Show(button.LockedLine);
        }
        else
            StartCoroutine(Travel(button));
    }

    IEnumerator Shake(Transform button)
    {
        shaking = true;
        Vector3 home = button.localPosition;
        for (float t = 0; t < shakeTime; t += Time.deltaTime)
        {
            button.localPosition = home + Vector3.right * (Mathf.Sin(t * 60) * shakeDistance * (1 - t / shakeTime));
            yield return null;
        }
        button.localPosition = home;
        shaking = false;
    }

    IEnumerator Travel(ElevatorButton button)
    {
        travelling = true;
        button.SetLit(true);
        SoundPlayer.Play(moveSound);
        yield return new WaitForSeconds(travelTime);
        audioSource.PlayOneShot(chimeSound);
        yield return new WaitForSeconds(chimeToDoor);
        SoundPlayer.Play(doorSound);
        yield return new WaitForSeconds(doorToFade);
        // Tuấn có thể bắt chuyện khi thang đang chạy: nghe xong mới mở cửa, kẻo đổi scene cắt ngang hội thoại.
        while (DialogueRunner.instance != null && DialogueRunner.instance.isRunning)
            yield return null;
        Arrive(button);
    }

    // Mở cửa ở tầng của nút này. HT11 gọi thẳng, vì lời thoại đã kể xong đoạn thang đi lên.
    public void Arrive(ElevatorButton button)
    {
        travelling = true;
        // Bấm đúng tầng đang đứng thì chỉ là bước ra lại, không tốn phút.
        int minutes = button.Floor == RoomTravel.Floor ? 0 : ShiftTime.RoomChange;
        if (RoomTravel.Go(button.TargetScene, button.Floor, minutes))
        {
            if (button.Floor == Floor13.Number)
                Floor13.MarkEntered();
            return;
        }
        button.SetLit(false);
        travelling = false;
    }
}
