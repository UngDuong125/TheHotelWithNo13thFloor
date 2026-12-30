using System.Collections;
using UnityEngine;

// HT31: bị đẩy khỏi tầng 13 thì Châu tỉnh dậy ở sảnh và Hạnh đang đứng đó. Mỗi ca một lần.
public class WakeInLobby : MonoBehaviour
{
    // Giữ số của ca đã nói, nên sang ca mới không cần đặt lại.
    const string SpokenNight = "ht31_night";

    [Tooltip("Lần đầu bị đẩy ra. HT31_v1.")]
    [SerializeField] DialogueScene firstTime;
    [Tooltip("Những lần sau. HT31_lap_lai.")]
    [SerializeField] DialogueScene again;
    [Tooltip("Số giây chờ màn hình sáng hẳn.")]
    [SerializeField] float delay = 1;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(delay);
        int night = DialogueVariables.Get("night");
        int spoken = DialogueVariables.Get(SpokenNight);
        if (spoken == night || DialogueVariables.Get("thrown_out_" + night) == 0)
            yield break;
        while (Hotspot.IsBusy())
            yield return null;
        if (SceneFader.instance != null && SceneFader.instance.IsLeaving)
            yield break;
        DialogueVariables.Set(SpokenNight, night);
        DialogueRunner.instance.StartDialogue(spoken == 0 ? firstTime : again, "Hạnh");
    }
}
