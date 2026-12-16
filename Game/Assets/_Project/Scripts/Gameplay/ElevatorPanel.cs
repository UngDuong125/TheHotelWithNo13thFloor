using System.Collections;
using UnityEngine;

public class ElevatorPanel : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip pressSound;
    [SerializeField] AudioClip chimeSound;
    [SerializeField] float travelTime = 2f;
    [SerializeField] float chimeToFade = 1f;
    [SerializeField] float blinkTime = 0.6f;
    [SerializeField] GameObject floor13Button;
    [SerializeField] bool showFloor13 = true;
    bool travelling;

    void Awake()
    {
        floor13Button.SetActive(showFloor13);
    }

    public void Press(ElevatorButton button)
    {
        if (travelling) return; // the lift is already on its way; later presses change nothing
        audioSource.PlayOneShot(pressSound);
        if (string.IsNullOrEmpty(button.TargetScene))
            StartCoroutine(Blink(button));
        else
            StartCoroutine(Travel(button));
    }

    IEnumerator Blink(ElevatorButton button)
    {
        button.SetLit(true);
        yield return new WaitForSeconds(blinkTime);
        button.SetLit(false);
    }

    IEnumerator Travel(ElevatorButton button)
    {
        travelling = true;
        button.SetLit(true);
        yield return new WaitForSeconds(travelTime);
        audioSource.PlayOneShot(chimeSound);
        yield return new WaitForSeconds(chimeToFade);
        SceneFader.instance.FadeTo(button.TargetScene);
    }
}
