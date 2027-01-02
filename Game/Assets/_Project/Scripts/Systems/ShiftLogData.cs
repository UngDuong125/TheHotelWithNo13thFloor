using System;
using System.Collections.Generic;
using UnityEngine;

// Dữ liệu Sổ ca: nhiệm vụ và ghi chú của từng ca, đọc từ Data/ShiftLog/shift_log.json.
// Không lưu trạng thái riêng: xong hay chưa đều đọc từ DialogueVariables (q<ca>_<số>_done...),
// nên lưu game và chơi lại từ đầu không cần làm gì thêm cho Sổ ca.
[Serializable]
public class ShiftLogData
{
    public List<ShiftNight> nights = new List<ShiftNight>();
    public List<ShiftQuest> quests = new List<ShiftQuest>();
    public List<ShiftNote> notes = new List<ShiftNote>();

    public static ShiftLogData FromJson(TextAsset file, UnityEngine.Object context)
    {
        if (file == null)
        {
            Debug.LogWarning("Sổ ca chưa gán file dữ liệu.", context);
            return new ShiftLogData();
        }
        ShiftLogData data = JsonUtility.FromJson<ShiftLogData>(file.text);
        foreach (ShiftQuest quest in data.quests)
            if (quest.doneWhen == null || quest.doneWhen.Count == 0)
                Debug.LogWarning("Nhiệm vụ " + quest.id + " không có điều kiện xong, sẽ không bao giờ được tích.", context);
        return data;
    }

    public ShiftNight NightOf(int night)
    {
        ShiftNight entry = nights.Find(n => n.night == night);
        if (entry != null)
            return entry;
        Debug.LogWarning("Dữ liệu Sổ ca thiếu tên của ca " + night + ".");
        return new ShiftNight { night = night, name = "", date = "" };
    }

    public List<ShiftQuest> QuestsOf(int night) => quests.FindAll(q => q.night == night);

    // Việc có dấu sao của các ca trước, lúc bắt đầu ca này vẫn chưa xong.
    public List<ShiftQuest> CarriedTo(int night) =>
        quests.FindAll(q => q.night < night && DialogueVariables.Get(q.CarryVariable) == night);

    public void CarryUnfinished(int fromNight)
    {
        foreach (ShiftQuest quest in quests)
            if (quest.required && quest.night <= fromNight && !quest.IsDone && !quest.IsLocked)
                DialogueVariables.Set(quest.CarryVariable, fromNight + 1);
    }

    // Ghi chú có night = 0 hiện ở mọi ca.
    public List<ShiftNote> NotesOf(int night) =>
        notes.FindAll(n => (n.night == 0 || n.night == night) && DialogueVariables.AllTrue(n.showWhen));
}

[Serializable]
public class ShiftNight
{
    public int night;
    public string name;         // Con số bị xóa
    public string date;         // Đêm 10/09/2024
}

[Serializable]
public class ShiftQuest
{
    public string id;           // Q2-1
    public int night;
    public bool required;       // nhiệm vụ bắt buộc, hiện dấu sao
    public string title;
    public List<DialogueCondition> doneWhen = new List<DialogueCondition>();
    // Nhiệm vụ không còn làm được, ví dụ Q3-4 sau khi nhận đề nghị đổi ca của Hạnh.
    public List<DialogueCondition> lockedWhen = new List<DialogueCondition>();
    public string lockedText;

    // Q1-2 -> carry_q1_2, giá trị là ca gần nhất mà việc này được dồn sang.
    public string CarryVariable => "carry_" + id.ToLowerInvariant().Replace('-', '_');
    public bool IsDone => doneWhen.Count > 0 && DialogueVariables.AllTrue(doneWhen);
    public bool IsLocked => lockedWhen.Count > 0 && DialogueVariables.AllTrue(lockedWhen);
}

[Serializable]
public class ShiftNote
{
    public int night;
    [TextArea] public string text;
    public List<DialogueCondition> showWhen = new List<DialogueCondition>();
}
