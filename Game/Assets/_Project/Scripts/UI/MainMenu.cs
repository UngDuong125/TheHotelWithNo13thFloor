using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Menu chính. On Click của mỗi nút gọi một hàm public bên dưới.
public class MainMenu : MonoBehaviour
{
    [SerializeField] Button continueButton;
    [SerializeField] SettingsPanel settings;
    [SerializeField] EndingsPanel endings;
    [SerializeField] ConfirmBox confirm;

    void Start()
    {
        continueButton.interactable = SaveSystem.HasSave;
        if (!GameSettings.WarningSeen)
            settings.ShowWarning();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
            return;
        if (confirm.isOpen)
            confirm.Close();
        else if (!settings.Back())
            endings.Back();
    }

    public void NewGame()
    {
        ReleaseFocus();
        if (SaveSystem.HasSave)
            confirm.Show("Đã có bản lưu. Chơi mới sẽ ghi đè lên bản lưu này.", "Chơi mới", SaveSystem.NewGame);
        else
            SaveSystem.NewGame();
    }

    public void Continue()
    {
        ReleaseFocus();
        SaveSystem.Load();
    }

    public void OpenEndings()
    {
        ReleaseFocus();
        endings.Open();
    }

    public void OpenSettings()
    {
        ReleaseFocus();
        settings.Open();
    }

    // Application.Quit không có tác dụng trong Editor, nên ở đó dừng Play để thử được nút này.
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Nút vừa bấm giữ focus, phím Space hay Enter sẽ bấm lại nó dù đang bị bảng khác che.
    static void ReleaseFocus() => EventSystem.current.SetSelectedGameObject(null);
}
