using TMPro;
using UnityEngine;

// The shift clock: a shift runs 22:00 to 06:00 (480 game minutes). Time passes while nothing is being said.
// The only state is the variable shift_seconds, so a new game (ResetAll) and saving need nothing extra.
// Penalties such as a wrong key in P01 add to minutes_lost, which is added on top.
public class ShiftClock : MonoBehaviour
{
    public const int ShiftMinutes = 480;
    // One game minute per real second: a shift lasts 8 minutes. The game design asks for 20-25 once
    // there is more to do in a shift; raise this number to slow the clock down.
    const int SecondsPerMinute = 1;

    [SerializeField] TMP_Text clockText;

    float timer;

    // Minutes since 22:00, 0-480.
    public static int Minutes()
    {
        int minutes = DialogueVariables.Get("shift_seconds") / SecondsPerMinute + DialogueVariables.Get("minutes_lost");
        return Mathf.Clamp(minutes, 0, ShiftMinutes);
    }

    void Update()
    {
        DialogueRunner runner = DialogueRunner.instance;
        bool talking = runner != null && runner.isRunning;
        
        timer += Time.deltaTime;
            if (timer >= 1f)
            {
                timer -= 1f;
                DialogueVariables.Apply(new DialogueEffect { variable = "shift_seconds", op = "add", value = 1 });
            }

        int total = (22 * 60 + Minutes()) % (24 * 60);
        clockText.text = (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }
}
