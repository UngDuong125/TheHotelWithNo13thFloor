using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Tạm dừng: nút ở hàng dưới của HUD, hoặc phím Esc (nút Back trên Android). Có Tiếp tục, Cài đặt, Về menu.
// Đồng hồ ca vốn chỉ chạy theo hành động nên không cần dừng. Tầng 13 chạy theo giây thật thì Floor13Pause lo.
public class PauseMenu : MonoBehaviour
{
    const string MenuScene = "MainMenu";

    static PauseMenu instance;

    [SerializeField] Button openButton;
    [SerializeField] GameObject window;
    [SerializeField] Button resumeButton;
    [SerializeField] Button settingsButton;
    [SerializeField] Button menuButton;
    [SerializeField] SettingsPanel settings;
    [SerializeField] ConfirmBox confirm;

    bool escWasTaken;

    public static bool IsOpen => instance != null && instance.window.activeSelf;

    void Awake()
    {
        instance = this;
        openButton.onClick.AddListener(Open);
        resumeButton.onClick.AddListener(Close);
        settingsButton.onClick.AddListener(settings.Open);
        menuButton.onClick.AddListener(AskToLeave);
        window.SetActive(false);
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
            return;
        if (!IsOpen)
        {
            if (!escWasTaken)
                Open();
        }
        else if (confirm.isOpen)
            confirm.Close();
        else if (!settings.Back())
            Close();
    }

    // Túi đồ, sổ ca, bảng manh mối cũng đóng bằng Esc và có thể chạy trước script này trong cùng khung hình.
    // Đang kéo một món đồ thì Esc là bỏ kéo.
    // Nhớ trạng thái của khung hình trước để một lần bấm Esc không vừa làm việc đó vừa mở tạm dừng.
    void LateUpdate() => escWasTaken = Floor13Pause.IsBookOpen || (ItemDrag.instance != null && ItemDrag.instance.IsDragging);

    void Open()
    {
        EventSystem.current.SetSelectedGameObject(null);
        bool leaving = SceneFader.instance != null && SceneFader.instance.IsLeaving;
        // Vừa gục ở tầng 13 thì màn hình sắp tối, mở ra là đè lên phần kết thúc.
        bool collapsed = Sanity.instance != null && Sanity.instance.current <= 0;
        if (!leaving && !collapsed && !ShiftManager.IsCardShown)
            window.SetActive(true);
    }

    void Close()
    {
        window.SetActive(false);
        // Nút vừa bấm giữ focus, phím Space qua câu thoại sẽ bấm lại nó.
        EventSystem.current.SetSelectedGameObject(null);
    }

    void AskToLeave()
    {
        if (Sanity.instance != null)
            confirm.Show("Ca trực đang dở. Đang ở tầng 13 nên không lưu được, bạn sẽ chơi lại từ lần lưu gần nhất.", "Về menu", Leave);
        else if (!AutoSave.CanSave)
            confirm.Show("Ca trực đang dở. Đang nói chuyện hoặc giải đố nên không lưu được, bạn sẽ chơi lại từ lần lưu gần nhất.", "Về menu", Leave);
        else
            confirm.Show("Ca trực đang dở. Game sẽ lưu lại rồi về menu.", "Về menu", SaveAndLeave);
    }

    void SaveAndLeave()
    {
        if (SaveSystem.Save())
            Leave();
        else
            confirm.Show("Không ghi được bản lưu. Vẫn về menu và chơi lại từ lần lưu gần nhất?", "Về menu", Leave);
    }

    // Để nguyên bảng trong lúc màn hình tối dần, nhờ vậy tầng 13 vẫn đứng yên cho tới khi rời scene.
    static void Leave() => SceneFader.instance.FadeTo(MenuScene);
}
