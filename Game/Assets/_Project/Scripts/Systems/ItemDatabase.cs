using System.Collections.Generic;
using UnityEngine;

// Every item in the game, looked up by ID. Built by Tools > Inventory > Build Item Database.
[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Inventory/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemData> items = new List<ItemData>();

    public ItemData Find(string id)
    {
        foreach (ItemData item in items)
            if (item != null && item.id == id)
                return item;
        return null;
    }
}
