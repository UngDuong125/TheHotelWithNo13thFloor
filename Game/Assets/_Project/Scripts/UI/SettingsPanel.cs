using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Bảng Cài đặt, dùng chung cho menu chính và bảng tạm dừng. Chỉnh là có tác dụng ngay, không có nút Lưu.
// Kèm bảng cảnh báo nội dung, vì bảng này mở từ Cài đặt và tự hiện ở lần chơi đầu.
public class SettingsPanel : MonoBehaviour
{
    const float SilentDecibels = -80;

    [SerializeField] AudioMixer mixer;
    [SerializeField] GameObject window;
    [SerializeField] Button closeButton;

    [Header("Âm lượng, thanh trượt từ 0 đến 1")]
    [SerializeField] Slider musicSlider;
    [SerializeField] TMP_Text musicValue;
    [SerializeField] Slider sfxSlider;
    [SerializeField] TMP_Text sfxValue;
    [SerializeField] Slider voiceSlider;
    [SerializeField] TMP_Text voiceValue;

    [Header("Hiển thị")]
    [SerializeField] Toggle reduceFlicker;
    [SerializeField] Toggle hideTutorial;

    [Header("Cảnh báo nội dung")]
    [SerializeField] Button warningButton;
    [SerializeField] GameObject warningWindow;
    [SerializeField] Button warningCloseButton;

    public bool isOpen => window.activeSelf;

    void Awake()
    {
        musicSlider.onValueChanged.AddListener(v => { GameSettings.MusicVolume = v; ApplyVolumes(); });
        sfxSlider.onValueChanged.AddListener(v => { GameSettings.SfxVolume = v; ApplyVolumes(); });
        voiceSlider.onValueChanged.AddListener(v => { GameSettings.VoiceVolume = v; ApplyVolumes(); });
        reduceFlicker.onValueChanged.AddListener(on => GameSettings.ReduceFlicker = on);
        hideTutorial.onValueChanged.AddListener(on => GameSettings.HideTutorial = on);
        closeButton.onClick.AddListener(Close);
        warningButton.onClick.AddListener(ShowWarning);
        warningCloseButton.onClick.AddListener(CloseWarning);
        window.SetActive(false);
        warningWindow.SetActive(false);
    }

    // Không đặt ở Awake: AudioMixer.SetFloat gọi trong Awake bị Unity bỏ qua.
    void Start() => ApplyVolumes();

    public void Open()
    {
        musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
        voiceSlider.SetValueWithoutNotify(GameSettings.VoiceVolume);
        reduceFlicker.SetIsOnWithoutNotify(GameSettings.ReduceFlicker);
        hideTutorial.SetIsOnWithoutNotify(GameSettings.HideTutorial);
        ApplyVolumes();
        window.SetActive(true);
    }

    public void Close()
    {
        window.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
        // Ghi xuống máy ngay, vì điện thoại có thể tắt hẳn game mà không báo.
        PlayerPrefs.Save();
    }

    public void ShowWarning() => warningWindow.SetActive(true);

    void CloseWarning()
    {
        warningWindow.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
        GameSettings.WarningSeen = true;
        PlayerPrefs.Save();
    }

    // Phím Esc: đóng lớp trên cùng. Trả về false khi không có gì để đóng.
    public bool Back()
    {
        if (warningWindow.activeSelf)
            CloseWarning();
        else if (isOpen)
            Close();
        else
            return false;
        return true;
    }

    void ApplyVolumes()
    {
        Apply("MusicVolume", GameSettings.MusicVolume, musicValue);
        Apply("SfxVolume", GameSettings.SfxVolume, sfxValue);
        Apply("VoiceVolume", GameSettings.VoiceVolume, voiceValue);
    }

    // Mixer tính bằng decibel, tai nghe theo tỉ lệ, nên đổi qua log để kéo nửa thanh nghe ra khoảng một nửa.
    void Apply(string parameter, float volume, TMP_Text label)
    {
        label.text = Mathf.RoundToInt(volume * 100) + "%";
        float decibels = volume > 0.0001f ? Mathf.Log10(volume) * 20 : SilentDecibels;
        if (!mixer.SetFloat(parameter, decibels))
            Debug.LogWarning("Audio Mixer chưa mở tham số " + parameter + ".", this);
    }
}
