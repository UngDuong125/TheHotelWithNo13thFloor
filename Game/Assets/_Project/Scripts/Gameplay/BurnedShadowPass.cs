using System.Collections;
using UnityEngine;

// Lúc vừa vào F13-B, câu dẫn tả Bóng Cháy đi ngang cuối phòng: cho nó đi ngang thật, đúng lúc câu đó hiện.
// Chỉ là hình. BurnedShadow đứng yên khi đang nói chuyện và chờ vài giây mới đi tuần, nên hai bên không giành nhau.
public class BurnedShadowPass : MonoBehaviour
{
    // Ghi ở mục events của thoại F13B_vao.
    const string PassEvent = "f13b_shadow_pass";

    [SerializeField] BurnedShadowFigure figure;
    [Tooltip("Số giây đi hết bề ngang phòng. Phải ngắn hơn First Delay của Burned Shadow.")]
    [SerializeField] float crossTime = 5;

    DialogueRunner runner;

    void Start()
    {
        runner = DialogueRunner.instance;
        runner.GameEvent += OnGameEvent;
    }

    void OnDestroy()
    {
        if (runner != null)
            runner.GameEvent -= OnGameEvent;
    }

    void OnGameEvent(string gameEvent)
    {
        if (gameEvent == PassEvent)
            StartCoroutine(Cross());
    }

    IEnumerator Cross()
    {
        for (float t = 0; t < crossTime; t += Time.deltaTime)
        {
            figure.Show(true, t / crossTime, 1);
            yield return null;
        }
        figure.Hide();
    }
}
