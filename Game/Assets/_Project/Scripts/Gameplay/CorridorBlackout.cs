using UnityEngine;

// Mất điện ở tầng 5: tối từ câu đèn hành lang tắt của HT05 tới khi nối xong cầu chì.
// Dựa vào biến của P02, nên rời phòng rồi quay lại thì hành lang vẫn tối.
public class CorridorBlackout : MonoBehaviour
{
    [SerializeField] CanvasGroup darkness;
    [Tooltip("Đoạn thoại kể lúc đèn tắt: HT05_v1.")]
    [SerializeField] DialogueScene outageScene;
    [Tooltip("Câu thứ mấy của đoạn đó thì đèn tắt.")]
    [SerializeField] int darkFromLine = 2;
    [Range(0, 1)] [SerializeField] float darkAlpha = 0.75f;
    [Min(0.01f)] [SerializeField] float fadeTime = 0.3f;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isDark;
    [SerializeField] int line;

    DialogueRunner runner;

    void Start()
    {
        runner = DialogueRunner.instance;
        if (runner == null)
        {
            Debug.LogWarning("Phòng chưa có DialogueRunner nên hành lang không tối được.", this);
            enabled = false;
            return;
        }
        runner.Started += ResetLine;
        runner.LineShown += CountLine;
    }

    void OnDestroy()
    {
        if (runner == null)
            return;
        runner.Started -= ResetLine;
        runner.LineShown -= CountLine;
    }

    void ResetLine() => line = 0;

    void CountLine(string speaker, string text) => line++;

    void Update()
    {
        // p02_started bật ngay đầu đoạn thoại, sớm hơn câu kể đèn tắt.
        bool beforeOutage = runner.current == outageScene && line < darkFromLine;
        isDark = FuseBoxPuzzle.CanReopen && !beforeOutage;
        darkness.alpha = Mathf.MoveTowards(darkness.alpha, isDark ? darkAlpha : 0, Time.deltaTime / fadeTime);
    }
}
