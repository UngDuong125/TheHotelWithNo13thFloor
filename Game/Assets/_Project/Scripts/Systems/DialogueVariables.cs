using System.Collections.Generic;
using UnityEngine;

// Trust points, items and flags that dialogue reads and writes. Booleans are 0 / 1.
// Static so it survives scene loads. Saving the game can copy All and restore it with Set.
public static class DialogueVariables
{
    static readonly Dictionary<string, int> values = new Dictionary<string, int>();

    public static IReadOnlyDictionary<string, int> All => values;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() => values.Clear();

    public static int Get(string name) => values.TryGetValue(name, out int value) ? value : 0;

    public static void Set(string name, int value) => values[name] = value;

    public static void Apply(DialogueEffect effect)
    {
        if (effect.op == "add")
            Set(effect.variable, Get(effect.variable) + effect.value);
        else
            Set(effect.variable, effect.value);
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
