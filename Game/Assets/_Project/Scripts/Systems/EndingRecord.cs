using UnityEngine;

// Các kết thúc đã từng xem, mã E1 đến E5. Để riêng khỏi bản lưu, vì chơi mới xóa bản lưu mà vẫn phải nhớ các kết thúc này.
public static class EndingRecord
{
    // Gọi khi màn kết thúc hiện ra.
    public static void Unlock(string id)
    {
        PlayerPrefs.SetInt(Key(id), 1);
        PlayerPrefs.Save();
    }

    public static bool IsUnlocked(string id) => PlayerPrefs.GetInt(Key(id), 0) != 0;

    static string Key(string id) => "ending_" + id;
}
