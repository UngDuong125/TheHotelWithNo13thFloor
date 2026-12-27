using System;
using System.Collections.Generic;
using UnityEngine;

// The bag. Owning an item is the dialogue variable item_<ID> = 1, so a line of dialogue gives an item with
// the effect "item_I03 set 1", conditions can check "item_I03 >= 1", and items are saved with the other
// variables. This class keeps the order things were picked up and tells the UI when one arrives or leaves.
// Bag slots: 12. Keepsakes (relics M01-M12 and the locket I02) go in a separate box and take no slot.
public static class Inventory
{
    public const int Capacity = 12;
    const string Prefix = "item_";

    // Chau has her mother's locket from the start.
    static readonly string[] StartingItems = { "I02" };

    static readonly List<string> order = new List<string>();
    static bool resetting;

    public static event Action<string> Added;
    public static event Action<string> Removed;
    public static event Action WasReset;

    // Every item owned, in pickup order: bag items and keepsakes together.
    public static IReadOnlyList<string> Items => order;

    // After DialogueVariables.ResetOnPlay (SubsystemRegistration), so its Changed reset does not drop us.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        DialogueVariables.Changed -= OnVariableChanged;
        DialogueVariables.Changed += OnVariableChanged;
        ResetAll();
    }

    // New game: empty bag plus the starting items. Call after DialogueVariables.ResetAll.
    public static void ResetAll()
    {
        order.Clear();
        resetting = true; // starting items arrive quietly, with no "received" popup
        foreach (string id in StartingItems)
            DialogueVariables.Set(Prefix + id, 1);
        resetting = false;
        // Variables that were already 1 raise no Changed, so rebuild the order from them too.
        foreach (string id in StartingItems)
            if (!order.Contains(id))
                order.Add(id);
        WasReset?.Invoke();
    }

    // Tải bản lưu. Gọi sau DialogueVariables.LoadAll, vì món nào đang có là do biến quyết định, danh sách chỉ giữ thứ tự.
    public static void Restore(IReadOnlyList<string> savedOrder)
    {
        order.Clear();
        foreach (string id in savedOrder)
            if (Has(id) && !order.Contains(id))
                order.Add(id);
        foreach (KeyValuePair<string, int> entry in DialogueVariables.All)
        {
            if (entry.Value == 0 || !entry.Key.StartsWith(Prefix))
                continue;
            string id = entry.Key.Substring(Prefix.Length);
            if (!order.Contains(id))
                order.Add(id);
        }
        WasReset?.Invoke();
    }

    public static bool IsKeepsake(string id) => id.StartsWith("M") || id == "I02";

    public static bool Has(string id) => DialogueVariables.Get(Prefix + id) != 0;

    public static int BagCount
    {
        get
        {
            int count = 0;
            foreach (string id in order)
                if (!IsKeepsake(id))
                    count++;
            return count;
        }
    }

    public static bool IsFull => BagCount >= Capacity;

    // For pickups in the world. False when the bag is full (keepsakes always fit).
    // Dialogue gives story items through the variable directly, so those are never refused.
    public static bool Add(string id)
    {
        if (Has(id))
            return true;
        if (!IsKeepsake(id) && IsFull)
            return false;
        DialogueVariables.Set(Prefix + id, 1);
        return true;
    }

    public static void Remove(string id) => DialogueVariables.Set(Prefix + id, 0);

    static void OnVariableChanged(string variable, int from, int to)
    {
        if (!variable.StartsWith(Prefix))
            return;
        string id = variable.Substring(Prefix.Length);

        if (to != 0 && !order.Contains(id))
        {
            order.Add(id);
            if (!resetting)
                Added?.Invoke(id);
        }
        else if (to == 0 && order.Remove(id))
        {
            Removed?.Invoke(id);
        }
    }
}
