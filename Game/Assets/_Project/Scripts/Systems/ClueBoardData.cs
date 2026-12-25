using System;
using System.Collections.Generic;
using UnityEngine;

// Dữ liệu Bảng manh mối, đọc từ Data/ClueBoard/clue_board.json: 22 manh mối và luật xác nhận 5 sự thật.
// Có manh mối hay chưa đọc từ biến clue_C01..., đã xác nhận sự thật hay chưa đọc từ truth_T1...
[Serializable]
public class ClueBoardData
{
    public List<ClueEntry> clues = new List<ClueEntry>();
    public List<TruthEntry> truths = new List<TruthEntry>();

    public static ClueBoardData FromJson(TextAsset file, UnityEngine.Object context)
    {
        if (file == null)
        {
            Debug.LogWarning("Bảng manh mối chưa gán file dữ liệu.", context);
            return new ClueBoardData();
        }
        return JsonUtility.FromJson<ClueBoardData>(file.text);
    }

    public ClueEntry FindClue(string id) => clues.Find(c => c.id == id);

    public List<ClueEntry> FoundClues() => clues.FindAll(c => c.IsFound);

    // Sự thật đầu tiên chưa xác nhận mà nhóm manh mối người chơi vừa nối thỏa luật. Null nếu không có.
    public TruthEntry TruthLinkedBy(ICollection<string> selected)
    {
        foreach (TruthEntry truth in truths)
            if (!truth.IsConfirmed && truth.IsSatisfiedBy(selected))
                return truth;
        return null;
    }
}

[Serializable]
public class ClueEntry
{
    public string id;        // C02
    public string title;
    public string source;    // nơi tìm thấy, hiện ở phần chi tiết

    public string Variable => "clue_" + id;
    public bool IsFound => DialogueVariables.Get(Variable) != 0;
}

[Serializable]
public class TruthEntry
{
    public string id;        // T1
    public string title;
    public string summary;
    // Mỗi phần tử là một manh mối, hoặc một cặp viết "C12+C13" chỉ tính là một khi có đủ cả hai.
    public List<string> pool = new List<string>();
    public int min = 2;
    // Không rỗng thì nhóm nối phải có ít nhất một phần tử trong danh sách này (luật riêng của T2, T3, T5).
    public List<string> anyOf = new List<string>();

    public string Variable => "truth_" + id;
    public bool IsConfirmed => DialogueVariables.Get(Variable) != 0;

    // Đúng khi mọi manh mối được chọn đều thuộc nhóm này, đủ số lượng và thỏa luật anyOf.
    // Bắt mọi manh mối thuộc nhóm để người chơi không chọn hết cả bảng rồi bấm Nối.
    public bool IsSatisfiedBy(ICollection<string> selected)
    {
        foreach (string clue in selected)
            if (!InPool(clue))
                return false;

        int count = 0;
        foreach (string entry in pool)
            if (Covered(entry, selected))
                count++;
        if (count < min)
            return false;

        if (anyOf.Count == 0)
            return true;
        foreach (string entry in anyOf)
            if (Covered(entry, selected))
                return true;
        return false;
    }

    bool InPool(string clue)
    {
        foreach (string entry in pool)
            if (Array.IndexOf(entry.Split('+'), clue) >= 0)
                return true;
        return false;
    }

    static bool Covered(string entry, ICollection<string> selected)
    {
        foreach (string part in entry.Split('+'))
            if (!selected.Contains(part))
                return false;
        return true;
    }
}
