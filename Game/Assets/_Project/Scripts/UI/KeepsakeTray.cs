using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Khay di vật dưới bàn thờ: những món Châu đang có mà chưa đặt. Kéo thẳng vào ô, hoặc bấm chọn rồi bấm ô.
public class KeepsakeTray : MonoBehaviour
{
    [SerializeField] ItemDatabase database;
    [Tooltip("Đủ 12 ô, theo thứ tự M01 đến M12.")]
    [SerializeField] List<KeepsakeTrayItem> items = new List<KeepsakeTrayItem>();
    [SerializeField] TMP_Text text;
    [TextArea] [SerializeField] string howToLine = "Kéo di vật vào ô, hoặc bấm di vật rồi bấm ô.";
    [TextArea] [SerializeField] string emptyLine = "Không còn di vật nào để đặt. Chỉ còn ô ở giữa.";

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] string selectedId;
    [SerializeField] int left;

    public string SelectedId => string.IsNullOrEmpty(selectedId) ? null : selectedId;
    public bool IsEmpty => left == 0;

    void Awake()
    {
        foreach (KeepsakeTrayItem item in items)
            item.Clicked += Select;
    }

    void OnEnable()
    {
        DialogueVariables.Changed += OnVariableChanged;
        Refresh();
    }

    void OnDisable() => DialogueVariables.Changed -= OnVariableChanged;

    void OnVariableChanged(string variable, int from, int to) => Refresh();

    public bool Holds(string id) => items.Exists(i => i.Id == id) && Inventory.Has(id) && !AltarSlot.IsPlaced(id);

    void Select(string id)
    {
        selectedId = selectedId == id ? null : id;
        Refresh();
    }

    void Refresh()
    {
        if (SelectedId != null && !Holds(selectedId))
            selectedId = null;
        left = 0;
        foreach (KeepsakeTrayItem item in items)
        {
            bool held = Holds(item.Id);
            if (held)
                left++;
            item.Show(held ? database.Find(item.Id) : null, held && item.Id == selectedId);
        }
        ItemData selected = SelectedId != null ? database.Find(selectedId) : null;
        text.text = selected != null ? "<b>" + selected.displayName + "</b>\n" + selected.description
            : IsEmpty ? emptyLine : howToLine;
    }
}
