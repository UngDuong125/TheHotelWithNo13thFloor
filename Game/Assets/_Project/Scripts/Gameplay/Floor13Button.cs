using UnityEngine;

// Hiện, ẩn và nhấp nháy nút 13 theo luật trong Floor13. Ca 5 tới giờ thì ẩn mọi nút khác.
// Ẩn bằng CanvasGroup chứ không tắt object: bảng xếp nút bằng Grid Layout, tắt một nút là các nút sau dồn chỗ.
public class Floor13Button : MonoBehaviour
{
    [SerializeField] ElevatorButton button;
    [SerializeField] CanvasGroup buttonGroup;
    [Tooltip("Mọi nút tầng khác, biến mất ở ca 5 khi chỉ còn đường lên tầng 13.")]
    [SerializeField] CanvasGroup[] otherButtons;
    [Tooltip("Độ rõ thấp nhất và cao nhất khi nhấp nháy ở ca 1.")]
    [SerializeField] Vector2 flickerAlpha = new Vector2(0.05f, 0.45f);
    [SerializeField] float flickerSpeed = 6;
    [Tooltip("Nút 13 nháy suốt hội thoại này dù chưa tới 00:13. HT04: Tuấn và Châu cùng thấy số 13 sáng lên.")]
    [SerializeField] DialogueScene flickerDuring;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] Floor13.ButtonState state;
    [SerializeField] string nextScene;

    // Chạy ngay từ đầu để nút không lóe lên một khung hình khi mở scene.
    void Awake() => Apply();

    void Update()
    {
        // Vừa vào tầng 13 thì luật đổi thành "đã vào", nhưng nút phải còn sáng tới khi màn hình tối hẳn.
        if (SceneFader.instance != null && SceneFader.instance.IsLeaving)
            return;
        Apply();
    }

    void Apply()
    {
        state = IsPlayingFlickerScene() ? Floor13.ButtonState.Flicker : Floor13.State;
        nextScene = Floor13.Scene;

        foreach (CanvasGroup other in otherButtons)
            Show(other, Floor13.IsOnlyWay ? 0 : 1);

        if (state == Floor13.ButtonState.Hidden)
        {
            Show(buttonGroup, 0);
            return;
        }

        bool ready = state == Floor13.ButtonState.Ready;
        // Không có scene đích thì bảng coi là khóa: bấm chỉ rung.
        button.SetTarget(ready ? nextScene : "");
        button.SetLit(true);
        Show(buttonGroup, ready
            ? 1
            : FlickerAlpha());
    }

    bool IsPlayingFlickerScene()
    {
        DialogueRunner runner = DialogueRunner.instance;
        return flickerDuring != null && runner != null && runner.current == flickerDuring;
    }

    // Giảm nhấp nháy thì để mờ đều, vẫn khác với nút bấm được.
    float FlickerAlpha() => Mathf.Lerp(flickerAlpha.x, flickerAlpha.y,
        GameSettings.ReduceFlicker ? 0.5f : Mathf.PerlinNoise(Time.time * flickerSpeed, 0));

    static void Show(CanvasGroup group, float alpha)
    {
        group.alpha = alpha;
        group.blocksRaycasts = alpha > 0;
        group.interactable = alpha > 0;
    }
}
