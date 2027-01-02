using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

// Nội dung một bản lưu. Ca, giờ, tầng, manh mối, tin tưởng, lựa chọn, câu đố đều là biến hội thoại nên nằm hết trong names và values.
[Serializable]
public class SaveData
{
    public int version;
    public string scene;
    // JsonUtility không ghi được Dictionary, nên tách thành hai danh sách cùng độ dài.
    public List<string> names = new List<string>();
    public List<int> values = new List<int>();
    // Thứ tự nhặt đồ. Biến item_ chỉ nói có hay không.
    public List<string> items = new List<string>();
    // 0 là lúc lưu không ở tầng 13.
    public float sanity;
}

// Người chơi chỉ có một bản lưu, ghi ở Application.persistentDataPath. Nội dung là JSON mã hóa Base64:
// chỉ để không đọc hay sửa được bằng mắt, không phải bảo mật.
// SaveTo và LoadFrom dành cho các ô lưu thử của Bảng gỡ lỗi.
public static class SaveSystem
{
    const int Version = 1;

    // Tỉnh táo của bản lưu vừa tải, chờ scene tầng 13 mở ra lấy.
    static float loadedSanity;

    public static string FilePath => Path.Combine(Application.persistentDataPath, "save.dat");

    public static bool HasSave => TryRead(FilePath, out _);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() => loadedSanity = 0;

    // scene là phòng sẽ mở khi tải lại. Để trống là phòng đang đứng.
    public static bool Save(string scene = null) => SaveTo(FilePath, scene);

    public static bool SaveTo(string path, string scene)
    {
        var data = new SaveData
        {
            version = Version,
            scene = string.IsNullOrEmpty(scene) ? SceneManager.GetActiveScene().name : scene,
            sanity = Sanity.instance != null ? Sanity.instance.current : 0,
        };
        foreach (KeyValuePair<string, int> entry in DialogueVariables.All)
        {
            data.names.Add(entry.Key);
            data.values.Add(entry.Value);
        }
        data.items.AddRange(Inventory.Items);

        string text = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonUtility.ToJson(data)));
        string temp = path + ".tmp";
        try
        {
            // Ghi xong file tạm mới thay file chính, để tắt máy giữa chừng không làm hỏng bản lưu cũ.
            File.WriteAllText(temp, text);
            if (File.Exists(path))
                File.Replace(temp, path, null);
            else
                File.Move(temp, path);
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            Debug.LogWarning("Không ghi được bản lưu: " + e.Message);
            return false;
        }
        Debug.Log("Đã lưu ở " + data.scene + ", ca " + DialogueVariables.Get("night") + ", "
                  + ShiftTime.Format(ShiftTime.Minutes) + ".");
        return true;
    }

    // Tải bản lưu rồi mở phòng đã lưu. Trả về false thì trạng thái đang chơi giữ nguyên.
    public static bool Load() => LoadFrom(FilePath);

    public static bool LoadFrom(string path)
    {
        SceneFader fader = SceneFader.instance;
        if (fader == null || fader.IsLeaving)
        {
            Debug.LogWarning("Chưa tải được: Scene không có SceneFader hoặc đang chuyển phòng.");
            return false;
        }
        if (!TryRead(path, out SaveData data))
            return false;

        DialogueVariables.LoadAll(data.names, data.values);
        Inventory.Restore(data.items);
        loadedSanity = data.sanity;
        fader.FadeTo(data.scene);
        return true;
    }

    // Bản lưu cũ chỉ bị ghi đè khi đã vào tới phòng đầu tiên.
    public static void NewGame()
    {
        SceneFader fader = SceneFader.instance;
        if (fader == null || fader.IsLeaving)
        {
            Debug.LogWarning("Chưa chơi mới được: Scene không có SceneFader hoặc đang chuyển phòng.");
            return;
        }
        DialogueVariables.ResetAll();
        Inventory.ResetAll();
        DialogueVariables.Set("night", 1);
        DialogueVariables.Set(RoomTravel.FloorVariable, RoomTravel.LobbyFloor);
        loadedSanity = 0;
        AutoSave.Request();
        fader.FadeTo(RoomTravel.Lobby);
    }

    // Tầng 13 gọi một lần lúc mở. Trả về 0 khi không phải vừa tải bản lưu.
    public static float TakeLoadedSanity()
    {
        float value = loadedSanity;
        loadedSanity = 0;
        return value;
    }

    static bool TryRead(string path, out SaveData data)
    {
        data = null;
        if (!File.Exists(path))
            return false;
        try
        {
            string json = Encoding.UTF8.GetString(Convert.FromBase64String(File.ReadAllText(path)));
            data = JsonUtility.FromJson<SaveData>(json);
        }
        // FormatException là Base64 sai, ArgumentException là JSON sai.
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException
                                  || e is FormatException || e is ArgumentException)
        {
            Debug.LogWarning("Không đọc được bản lưu: " + e.Message);
            return false;
        }
        if (data == null || data.version != Version || string.IsNullOrEmpty(data.scene)
            || data.names.Count != data.values.Count)
        {
            Debug.LogWarning("Bản lưu thiếu dữ liệu hoặc khác phiên bản, bỏ qua.");
            data = null;
            return false;
        }
        if (!Application.CanStreamedLevelBeLoaded(data.scene))
        {
            Debug.LogWarning("Bản lưu ở scene " + data.scene + ", scene này chưa có trong Build Settings.");
            data = null;
            return false;
        }
        return true;
    }
}
