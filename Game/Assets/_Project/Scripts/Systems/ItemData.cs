using UnityEngine;

// One item: the ID used by dialogue and puzzles (I03, M08...), what the bag shows, and where it goes.
// Keepsakes (the victims' relics M01-M12 and story items such as the locket I02) go in their own box
// and never take one of the 12 bag slots.
[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string id;
    public string displayName;
    [TextArea(2, 4)] public string description;
    public Sprite icon;

    public bool keepsake => Inventory.IsKeepsake(id);
}
