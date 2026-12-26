using UnityEngine;

// Cài đặt của người chơi, giữ trong PlayerPrefs nên không mất khi chơi mới hay xóa bản lưu.
public static class GameSettings
{
    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat("music_volume", 1);
        set => PlayerPrefs.SetFloat("music_volume", value);
    }

    public static float SfxVolume
    {
        get => PlayerPrefs.GetFloat("sfx_volume", 1);
        set => PlayerPrefs.SetFloat("sfx_volume", value);
    }

    public static float VoiceVolume
    {
        get => PlayerPrefs.GetFloat("voice_volume", 1);
        set => PlayerPrefs.SetFloat("voice_volume", value);
    }

    public static bool ReduceFlicker
    {
        get => PlayerPrefs.GetInt("reduce_flicker", 0) != 0;
        set => PlayerPrefs.SetInt("reduce_flicker", value ? 1 : 0);
    }

    public static bool HideTutorial
    {
        get => PlayerPrefs.GetInt("hide_tutorial", 0) != 0;
        set => PlayerPrefs.SetInt("hide_tutorial", value ? 1 : 0);
    }

    public static bool WarningSeen
    {
        get => PlayerPrefs.GetInt("warning_seen", 0) != 0;
        set => PlayerPrefs.SetInt("warning_seen", value ? 1 : 0);
    }
}
