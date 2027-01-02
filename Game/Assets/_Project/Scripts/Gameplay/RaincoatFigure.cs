using System.Collections;
using UnityEngine;

// EV05: bóng người áo mưa ở cuối hành lang. Hội thoại gửi sự kiện "EV05..." thì đèn nháy và bóng hiện ra,
// tới câu vanishAtLine thì hành lang tối đi rồi sáng lại, bóng không còn. Ngoài tầng 13 chỉ là hình, không trừ Tỉnh táo.
public class RaincoatFigure : MonoBehaviour
{
    const string EventName = "EV05";

    [SerializeField] CanvasGroup figure;
    [Tooltip("Lớp đen phủ lên ảnh phòng, dùng cho đèn nháy và lúc tối đi.")]
    [SerializeField] CanvasGroup darkness;
    [Tooltip("Câu thứ mấy của đoạn thoại gửi EV05 thì bóng biến mất. HT05_v1_b là câu 5.")]
    [SerializeField] int vanishAtLine = 5;
    [Range(0, 1)] [SerializeField] float darkAlpha = 0.9f;
    [SerializeField] int flickers = 3;
    [SerializeField] float flickerTime = 0.12f;
    [Tooltip("Hành lang tối bao lâu trước khi sáng lại.")]
    [SerializeField] float darkTime = 0.6f;
    [SerializeField] AudioClip flickerSound;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isShown;
    [SerializeField] int line;

    DialogueRunner runner;

    void Awake()
    {
        figure.alpha = 0;
        darkness.alpha = 0;
    }

    void Start()
    {
        runner = DialogueRunner.instance;
        if (runner == null)
        {
            Debug.LogWarning("Phòng chưa có DialogueRunner nên EV05 không chạy được.", this);
            return;
        }
        runner.GameEvent += OnGameEvent;
        runner.LineShown += OnLineShown;
        runner.Finished += OnFinished;
    }

    void OnDestroy()
    {
        if (runner == null)
            return;
        runner.GameEvent -= OnGameEvent;
        runner.LineShown -= OnLineShown;
        runner.Finished -= OnFinished;
    }

    void OnGameEvent(string gameEvent)
    {
        if (!gameEvent.StartsWith(EventName))
            return;
        isShown = true;
        line = 0;
        StopAllCoroutines();
        StartCoroutine(Appear());
    }

    // Sự kiện gửi lúc vào đoạn thoại, trước câu đầu tiên, nên câu đầu là câu 1.
    void OnLineShown(string speaker, string text)
    {
        if (!isShown)
            return;
        line++;
        if (line >= vanishAtLine)
            Vanish();
    }

    // Đoạn thoại ngắn hơn vanishAtLine thì bóng vẫn phải biến mất.
    void OnFinished()
    {
        if (isShown)
            Vanish();
    }

    void Vanish()
    {
        isShown = false;
        StopAllCoroutines();
        StartCoroutine(Blackout());
    }

    IEnumerator Appear()
    {
        // Bật giảm nhấp nháy thì chỉ tối một lần rồi sáng, không chớp liên tiếp.
        SoundPlayer.Play(flickerSound);
        int times = GameSettings.ReduceFlicker ? 1 : flickers;
        for (int i = 0; i < times; i++)
        {
            yield return Fade(darkAlpha, flickerTime);
            figure.alpha = 1;
            yield return Fade(0, flickerTime);
        }
    }

    IEnumerator Blackout()
    {
        yield return Fade(darkAlpha, flickerTime);
        figure.alpha = 0;
        yield return new WaitForSeconds(darkTime);
        yield return Fade(0, flickerTime * 3);
    }

    IEnumerator Fade(float to, float time)
    {
        float from = darkness.alpha;
        for (float t = 0; t < time; t += Time.deltaTime)
        {
            darkness.alpha = Mathf.Lerp(from, to, t / time);
            yield return null;
        }
        darkness.alpha = to;
    }
}
