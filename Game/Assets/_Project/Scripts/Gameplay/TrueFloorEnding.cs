using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Rời tầng 13 thật để sang phần kết thúc, sau lựa chọn cuối hoặc khi Tỉnh táo về 0.
// Scene kết thúc đọc ch08, altar_score và sanity_zero_d để biết là kết thúc nào.
// Scene đó chưa có trong Build Settings thì hiện bảng tạm ghi ba biến này, để vẫn chơi thử được tới cuối.
public class TrueFloorEnding : MonoBehaviour
{
    const string Choice = "ch08";
    const string Score = "altar_score";
    const string Collapsed = "sanity_zero_d";

    [SerializeField] string endingScene = "Ending";

    [Header("Khi Tỉnh táo về 0")]
    [SerializeField] AudioClip collapseSound;
    [Tooltip("Số giây từ lúc gục tới lúc màn hình bắt đầu tối.")]
    [SerializeField] float collapseTime = 1.2f;

    [Header("Bảng tạm khi chưa có scene kết thúc")]
    [SerializeField] GameObject placeholder;
    [SerializeField] TMP_Text placeholderText;
    [SerializeField] Button menuButton;
    [SerializeField] string menuScene = "MainMenu";

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isEnding;

    public bool IsEnding => isEnding;

    void Awake()
    {
        placeholder.SetActive(false);
        menuButton.onClick.AddListener(() => SceneFader.instance.FadeTo(menuScene));
    }

    void OnEnable() => Sanity.CollapsedForGood += OnCollapsed;

    void OnDisable() => Sanity.CollapsedForGood -= OnCollapsed;

    // Tải bản lưu lúc đã chọn xong thì không được chọn lại.
    void Start()
    {
        if (DialogueVariables.Get(Choice) != 0 || DialogueVariables.Get(Collapsed) != 0)
            Leave();
    }

    void OnCollapsed()
    {
        if (isEnding)
            return;
        isEnding = true;
        StartCoroutine(Collapse());
    }

    IEnumerator Collapse()
    {
        SoundPlayer.Play(collapseSound);
        // Đóng lại ở mọi khung hình, để không mở được túi hay sổ ca trong lúc chờ màn hình tối.
        for (float t = 0; t < collapseTime; t += Time.unscaledDeltaTime)
        {
            UIWindow.CloseCurrent();
            yield return null;
        }
        Leave();
    }

    public void Leave()
    {
        isEnding = true;
        // Đã chọn xong mà Tỉnh táo còn giảm về 0 thì lại thành một kết thúc khác.
        Sanity.instance.enabled = false;
        if (Application.CanStreamedLevelBeLoaded(endingScene))
        {
            SceneFader.instance.FadeTo(endingScene);
            return;
        }
        Debug.LogWarning("Chưa có scene " + endingScene + " trong Build Settings, hiện bảng tạm.", this);
        placeholderText.text = "Phần kết thúc chưa có.\n\n"
            + Choice + " = " + DialogueVariables.Get(Choice) + "\n"
            + Score + " = " + DialogueVariables.Get(Score) + "\n"
            + Collapsed + " = " + DialogueVariables.Get(Collapsed);
        placeholder.SetActive(true);
    }
}
