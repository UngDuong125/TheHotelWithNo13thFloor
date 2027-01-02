using System.Linq;
using UnityEditor;
using UnityEngine;

// Bảng gỡ lỗi khi đang Play: nhảy ca, chỉnh giờ, đưa vật phẩm, đặt biến bất kỳ, lưu, tải, mở kết thúc,
// nhảy tới các chỗ rẽ của ca 2, ca 3 và lưu vào ô thử riêng. Mở ở menu Khách sạn > Bảng gỡ lỗi.
public class GameVariablesWindow : EditorWindow
{
    static readonly (string name, int minutes)[] Times =
    {
        ("22:00", 0), ("23:00", 60), ("00:13", 133), ("02:00", 240), ("05:00", 420), ("06:00", 480),
    };

    static readonly (string name, string variable, int value)[] Shortcuts =
    {
        ("Chìa kho đồ", "item_I04", 1), ("Chìa vạn năng", "item_I05", 1),
        ("Chìa tầng hầm", "item_I06", 1), ("Chìa sân thượng", "item_I07", 1),
        ("Tuấn tin 2", "trust_tuan", 2), ("Bảo tin 4", "trust_bao", 4),
        ("Đồng hồ bỏ túi", "item_M02", 1), ("Đã lên tầng 13 một lần (cần cả máy ảnh)", "f13_enter_count", 1),
        ("Nhạc hộp", "item_M01", 1), ("Đèn pin", "item_I03", 1),
        ("Đèn pin tốt hơn", "flashlight_upgraded", 1), ("Máy ảnh (di vật)", "item_M04", 1),
        ("Hộp diêm", "item_I18", 1), ("Bà Ngô tin 2", "trust_ngo", 2),
    };

    const int TestSlots = 4;

    string variable = "item_I04";
    int value = 1;
    string filter = "";
    Vector2 scroll;

    [MenuItem("Khách sạn/Bảng gỡ lỗi")]
    static void Open() => GetWindow<GameVariablesWindow>("Bảng gỡ lỗi");

    void OnInspectorUpdate() => Repaint();

    // Ghi thẳng vào ô đang xem trên Inspector, để Sanity không phải mở thêm hàm chỉ dùng khi thử.
    static void SetSanity(float amount)
    {
        var sanity = new SerializedObject(Sanity.instance);
        sanity.FindProperty("currentSanity").floatValue = amount;
        sanity.ApplyModifiedPropertiesWithoutUndo();
    }

    // Nằm cạnh bản lưu của người chơi nhưng là file khác, nên lưu thử không đè mất bản lưu thật.
    static string SlotPath(int slot) =>
        System.IO.Path.Combine(Application.persistentDataPath, "save_test_" + slot + ".dat");

    static void DrawTestSlots()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Ô lưu thử, không đụng bản lưu thật");
        for (int slot = 1; slot <= TestSlots; slot++)
            using (new EditorGUILayout.HorizontalScope())
            {
                string path = SlotPath(slot);
                bool used = System.IO.File.Exists(path);
                EditorGUILayout.LabelField("Ô " + slot + ": " + (used
                    ? "Lưu lúc " + System.IO.File.GetLastWriteTime(path).ToString("dd/MM HH:mm") : "trống"));
                if (GUILayout.Button("Lưu vào", GUILayout.Width(70)))
                    SaveSystem.SaveTo(path, null);
                using (new EditorGUI.DisabledScope(!used))
                    if (GUILayout.Button("Tải", GUILayout.Width(50)))
                        SaveSystem.LoadFrom(path);
            }
    }

    static void DrawCheckpoints()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Nhảy tới (bỏ hết trạng thái đang chơi)");
        for (int i = 0; i < TestCheckpoint.All.Length; i += 2)
            using (new EditorGUILayout.HorizontalScope())
                foreach (TestCheckpoint point in TestCheckpoint.All.Skip(i).Take(2))
                    if (GUILayout.Button(point.name))
                        point.Go();
    }

    void OnGUI()
    {
        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Bấm Play rồi mới chỉnh được. Mọi thay đổi mất khi dừng Play.", MessageType.Info);
            return;
        }

        EditorGUILayout.LabelField("Ca " + DialogueVariables.Get("night") + ", " + ShiftTime.Format(ShiftTime.Minutes)
                                   + ", tầng " + RoomTravel.Floor);
        using (new EditorGUILayout.HorizontalScope())
            for (int night = 1; night <= ShiftManager.LastNight; night++)
                if (GUILayout.Button("Ca " + night))
                    DialogueVariables.Set("night", night);
        using (new EditorGUILayout.HorizontalScope())
            foreach ((string name, int minutes) in Times)
                if (GUILayout.Button(name))
                    DialogueVariables.Set(ShiftTime.Variable, minutes);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Lưu"))
                SaveSystem.Save();
            if (GUILayout.Button("Tải bản lưu"))
                SaveSystem.Load();
            if (GUILayout.Button("Xóa bản lưu"))
                System.IO.File.Delete(SaveSystem.FilePath);
            if (GUILayout.Button("Xóa cài đặt, kết thúc"))
                PlayerPrefs.DeleteAll();
        }
        using (new EditorGUILayout.HorizontalScope())
            foreach (string ending in new[] { "E1", "E2", "E3", "E4", "E5" })
                if (GUILayout.Button("Mở " + ending))
                    EndingRecord.Unlock(ending);

        DrawCheckpoints();
        DrawTestSlots();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Đưa nhanh");
        for (int i = 0; i < Shortcuts.Length; i += 2)
            using (new EditorGUILayout.HorizontalScope())
                foreach (var item in Shortcuts.Skip(i).Take(2))
                    if (GUILayout.Button(item.name))
                        DialogueVariables.Set(item.variable, item.value);

        if (Sanity.instance != null)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Tỉnh táo (đang ở tầng 13): " + Sanity.instance.current.ToString("0.0"));
            using (new EditorGUILayout.HorizontalScope())
                foreach (int amount in new[] { 100, 60, 40, 20, 5, 1 })
                    if (GUILayout.Button(amount.ToString()))
                        SetSanity(amount);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Đặt biến bất kỳ");
        variable = EditorGUILayout.TextField("Tên biến", variable);
        value = EditorGUILayout.IntField("Giá trị", value);
        using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(variable)))
            if (GUILayout.Button("Đặt"))
                DialogueVariables.Set(variable.Trim(), value);

        EditorGUILayout.Space();
        filter = EditorGUILayout.TextField("Lọc", filter);
        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (var pair in DialogueVariables.All.Where(p => p.Key.Contains(filter)).OrderBy(p => p.Key))
            EditorGUILayout.LabelField(pair.Key, pair.Value.ToString());
        EditorGUILayout.EndScrollView();
    }
}
