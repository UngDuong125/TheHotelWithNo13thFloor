using System.Collections;
using UnityEngine;

public class ElevatorPanel : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip pressSound;
    [SerializeField] AudioClip chimeSound;
    [SerializeField] float travelTime = 2f;
    [SerializeField] float chimeToFade = 1f;
    [SerializeField] float shakeTime = 0.3f;
    [SerializeField] float shakeDistance = 4f;
    [SerializeField] GameObject floor13Button;
    [SerializeField] bool showFloor13 = true;
    bool travelling;
    bool shaking;

    void Awake()
    {
        floor13Button.SetActive(showFloor13);
    }

    public void Press(ElevatorButton button)
    {
        if (travelling) return; // the lift is already on its way; later presses change nothing
        audioSource.PlayOneShot(pressSound);
        if (button.IsLocked)
        {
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
        yield return new WaitForSeconds(travelTime);
        audioSource.PlayOneShot(chimeSound);
        yield return new WaitForSeconds(chimeToFade);
        // Bấm đúng tầng đang đứng thì chỉ là bước ra lại, không tốn phút.
        int minutes = button.Floor == RoomTravel.Floor ? 0 : ShiftTime.RoomChange;
        if (RoomTravel.Go(button.TargetScene, button.Floor, minutes))
            yield break;
        button.SetLit(false);
        travelling = false;
    }
}
