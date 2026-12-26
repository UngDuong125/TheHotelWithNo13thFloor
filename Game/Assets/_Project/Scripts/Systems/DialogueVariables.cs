using System;
using System.Collections.Generic;
using UnityEngine;

// Trust points, items and flags that dialogue reads and writes. Booleans are 0 / 1.
// Static so it survives scene loads. Saving the game copies All and restores it with LoadAll.
// Changed lets the UI react (trust popup, inventory) without the dialogue knowing about it.
public static class DialogueVariables
{
    static readonly Dictionary<string, int> values = new Dictionary<string, int>();

    // name, old value, new value. Raised only when the value really changes.
    public static event Action<string, int, int> Changed;

    public static IReadOnlyDictionary<string, int> All => values;

    // Runs first when Play starts (also with domain reload off). Static listeners such as Inventory
    // subscribe later, at BeforeSceneLoad, so clearing Changed here does not drop them.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        values.Clear();
        Changed = null;
    }

    // New game: forget everything. Listeners stay subscribed; no Changed events are raised.
    public static void ResetAll() => values.Clear();

    // Tải bản lưu. Không phát Changed: nếu phát, mỗi nhiệm vụ đã xong lại cộng 10 phút và mỗi món đồ lại báo vừa nhận.
    public static void LoadAll(IReadOnlyList<string> names, IReadOnlyList<int> savedValues)
    {
        values.Clear();
        for (int i = 0; i < names.Count; i++)
            values[names[i]] = savedValues[i];
    }

    // A variable never set yet is 0, except trust, which starts at the NPC's start value.
    public static int Get(string name)
    {
        if (values.TryGetValue(name, out int value))
            return value;
        return Trust.IsTrust(name) ? Trust.StartValue(name) : 0;
    }

    public static void Set(string name, int value)
    {
        if (Trust.IsTrust(name))
            value = Mathf.Clamp(value, Trust.Min, Trust.Max);

        int old = Get(name);
        values[name] = value;
        if (old != value)
            Changed?.Invoke(name, old, value);
    }

    public static void Apply(DialogueEffect effect)
    {
        if (effect.op == "add")
            Set(effect.variable, Get(effect.variable) + effect.value);
        else
            Set(effect.variable, effect.value);
    }

    // Danh sách rỗng hoặc null là đúng: lựa chọn, nhiệm vụ, ghi chú không có điều kiện thì luôn hiện.
    public static bool AllTrue(List<DialogueCondition> conditions)
    {
        if (conditions == null)
            return true;
        foreach (DialogueCondition condition in conditions)
            if (!Compare(condition.variable, condition.op, condition.value))
                return false;
        return true;
    }

    public static bool Compare(string name, string op, int value)
    {
        int current = Get(name);
        switch (op)
        {
            case "==": return current == value;
            case "!=": return current != value;
            case ">": return current > value;
            case ">=": return current >= value;
            case "<": return current < value;
            case "<=": return current <= value;
            default:
                Debug.LogWarning("Unknown dialogue operator: " + op);
                return false;
        }
    }
}
