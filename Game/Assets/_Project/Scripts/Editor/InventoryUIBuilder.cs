using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Menu Tools > Inventory:
// - Build Item Database: one ItemData asset per item in Data/Items (names from the item list in the design
//   docs, icons from Art/Items/Icons) and Data/Items/ItemDatabase.asset. Existing assets are updated in place.
// - Build Inventory HUD Prefab: Prefabs/InventoryHUD.prefab (bag button, window, received popup).
public static class InventoryUIBuilder
{
    const string ItemFolder = "Assets/_Project/Data/Items";
    const string DatabasePath = ItemFolder + "/ItemDatabase.asset";
    const string IconFolder = "Assets/_Project/Art/Items/Icons";
    public const string PrefabPath = "Assets/_Project/Prefabs/InventoryHUD.prefab";

    const string BagIconPath = "Assets/_Project/Art/UI/ui_icon_inventory.png";
    const string SlotPath = "Assets/_Project/Art/UI/ui_inventory_slot_empty.png";
    const string SlotSelectedPath = "Assets/_Project/Art/UI/ui_inventory_slot_selected.png";
    const string ButtonPath = "Assets/_Project/Art/UI/ui_button_normal.png";
    const string FramePath = "Assets/_Project/Art/UI/ui_dialogue_frame.png";

    static readonly Color Gold = new Color32(232, 196, 122, 255);
    static readonly Color PanelColor = new Color32(33, 31, 28, 248);

    static readonly (string id, string name, string description)[] Items =
    {
        ("I01", "Thẻ nhân viên ca đêm", "Thẻ chị Hạnh đưa lúc nhận ca. Dùng để mở cửa khu nhân viên và gọi thang máy."),
        ("I02", "Mặt dây chuyền cũ", "Mặt dây chuyền Châu mang theo từ nhỏ."),
        ("I03", "Đèn pin", "Chú Bảo đưa, pin mới thay chiều nay. Có quai xỏ tay. Soi được những chỗ tối."),
        ("I04", "Chìa khóa kho đồ", "Chìa khóa cửa kho đồ."),
        ("I05", "Chìa vạn năng", "Mở được các phòng khách và văn phòng."),
        ("I06", "Chìa khóa tầng hầm", "Chìa khóa cửa xuống tầng hầm."),
        ("I07", "Chìa khóa sân thượng", "Chìa khóa cửa lên sân thượng."),
        ("I08", "Cầu chì dự phòng", "Cầu chì để thay khi chập điện."),
        ("I09", "Máy cassette", "Máy cassette cũ của phòng bảo vệ."),
        ("I10", "Băng cassette — đoạn 1", "Một đoạn băng ghi âm. Phải đủ các đoạn mới nghe trọn."),
        ("I11", "Băng cassette — đoạn 2", "Một đoạn băng ghi âm. Phải đủ các đoạn mới nghe trọn."),
        ("I12", "Băng cassette — đoạn 3", "Một đoạn băng ghi âm. Phải đủ các đoạn mới nghe trọn."),
        ("I13", "Mảnh ảnh xé A", "Một mảnh của tấm ảnh bị xé."),
        ("I14", "Mảnh ảnh xé B", "Một mảnh của tấm ảnh bị xé."),
        ("I15", "Mảnh ảnh xé C", "Một mảnh của tấm ảnh bị xé."),
        ("I16", "Chìa tủ hồ sơ", "Chìa khóa tủ hồ sơ trong văn phòng."),
        ("I17", "Xà beng", "Đủ chắc để cạy một cánh cửa."),
        ("I18", "Hộp diêm", "Hộp diêm còn vài que."),
        ("M01", "Nhạc hộp", "Di vật của Lê Thu Hà."),
        ("M02", "Đồng hồ bỏ túi", "Di vật của Trần Quốc Hưng. Kim dừng ở 00:13."),
        ("M03", "Sổ sách thu chi", "Di vật của Phạm Văn Đức."),
        ("M04", "Máy ảnh", "Di vật của Ngô Thanh Tùng. Trong máy còn cuộn phim."),
        ("M05", "Đĩa than", "Di vật của Lý Mỹ Dung."),
        ("M06", "Bật lửa vàng", "Di vật của Đặng Hữu Tài."),
        ("M07", "Nơ bướm", "Di vật của Hoàng Thị Lan."),
        ("M08", "Còi bảo vệ", "Di vật của Vũ Minh Khoa."),
        ("M09", "Khăn len", "Di vật của Bùi Thị Sen."),
        ("M10", "Kèn harmonica", "Di vật của Nguyễn Quốc Bình."),
        ("M11", "Nhẫn cưới", "Di vật của Trương Gia Huy."),
        ("M12", "Ảnh gia đình", "Di vật của Đỗ Thị Mai."),
    };

    [MenuItem("Tools/Inventory/Build Item Database")]
    public static ItemDatabase BuildDatabase()
    {
        if (!AssetDatabase.IsValidFolder(ItemFolder))
            AssetDatabase.CreateFolder("Assets/_Project/Data", "Items");

        var database = AssetDatabase.LoadAssetAtPath<ItemDatabase>(DatabasePath);
        if (database == null)
        {
            database = ScriptableObject.CreateInstance<ItemDatabase>();
            AssetDatabase.CreateAsset(database, DatabasePath);
        }
        database.items.Clear();

        foreach (var (id, displayName, description) in Items)
        {
            string path = ItemFolder + "/" + id + ".asset";
            var item = AssetDatabase.LoadAssetAtPath<ItemData>(path);
            if (item == null)
            {
                item = ScriptableObject.CreateInstance<ItemData>();
                AssetDatabase.CreateAsset(item, path);
            }
            item.id = id;
            item.displayName = displayName;
            item.description = description;
            item.icon = FindIcon(id);
            if (item.icon == null)
                Debug.LogWarning("No icon for " + id + " in " + IconFolder);
            EditorUtility.SetDirty(item);
            database.items.Add(item);
        }

        EditorUtility.SetDirty(database);
        AssetDatabase.SaveAssets();
        Debug.Log("Built " + database.items.Count + " items into " + DatabasePath);
        return database;
    }

    // Icons are named icon_<ID>_<english name>.png.
    static Sprite FindIcon(string id)
    {
        foreach (string guid in AssetDatabase.FindAssets("icon_" + id + "_ t:Sprite", new[] { IconFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileName(path).StartsWith("icon_" + id + "_"))
                return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        return null;
    }

    [MenuItem("Tools/Inventory/Build Inventory HUD Prefab")]
    public static GameObject BuildPrefab()
    {
        ItemDatabase database = AssetDatabase.LoadAssetAtPath<ItemDatabase>(DatabasePath);
        if (database == null)
            database = BuildDatabase();

        var canvasObject = new GameObject("InventoryHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40; // under the dialogue box (50), so a conversation covers the bag
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        Transform root = canvasObject.transform;

        // Bag button, bottom-right, with a "Mới" badge and its key.
        GameObject bag = NewImage("BagButton", root, BagIconPath);
        bag.GetComponent<Image>().preserveAspect = true;
        var bagButton = bag.AddComponent<Button>();
        Anchor((RectTransform)bag.transform, new Vector2(1, 0), new Vector2(-40, 50), new Vector2(140, 140));
        GameObject badge = NewImage("NewBadge", bag.transform, null);
        badge.GetComponent<Image>().color = new Color32(196, 72, 58, 255);
        Anchor((RectTransform)badge.transform, new Vector2(1, 1), new Vector2(10, 10), new Vector2(70, 34));
        TMP_Text badgeText = NewText("Text", badge.transform, 22, FontStyles.Bold, "Mới");
        badgeText.alignment = TextAlignmentOptions.Center;
        Stretch(badgeText.rectTransform);
        TMP_Text bagKey = NewText("Key", bag.transform, 22, FontStyles.Normal, "Túi đồ (I)");
        bagKey.alignment = TextAlignmentOptions.Center;
        Anchor(bagKey.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 0), new Vector2(180, 30));
        bagKey.rectTransform.pivot = new Vector2(0.5f, 1);

        // "Nhận được: ..." popup, above the middle of the screen.
        // Framed like the dialogue box; no Outline, whose copies would show through while it fades.
        GameObject toastObject = NewImage("ReceivedPopup", root, FramePath);
        var toast = toastObject.AddComponent<CanvasGroup>();
        toast.blocksRaycasts = false;
        var toastRect = (RectTransform)toastObject.transform;
        toastRect.anchorMin = toastRect.anchorMax = new Vector2(0.5f, 0.5f);
        toastRect.sizeDelta = new Vector2(720, 150);
        toastRect.anchoredPosition = new Vector2(0, 170);
        GameObject toastIconObject = NewImage("Icon", toastObject.transform, null);
        var toastIcon = toastIconObject.GetComponent<Image>();
        toastIcon.preserveAspect = true;
        Anchor((RectTransform)toastIconObject.transform, new Vector2(0, 0.5f), new Vector2(30, 0), new Vector2(110, 110));
        ((RectTransform)toastIconObject.transform).pivot = new Vector2(0, 0.5f);
        TMP_Text toastText = NewText("Text", toastObject.transform, 36, FontStyles.Normal, "Nhận được: ...");
        toastText.alignment = TextAlignmentOptions.MidlineLeft;
        Place(toastText.rectTransform, Vector2.zero, Vector2.one, new Vector2(170, 10), new Vector2(-30, -10));

        // Window: a dim layer that blocks the scene, and the panel on it.
        GameObject window = NewImage("Window", root, null);
        window.GetComponent<Image>().color = new Color(0, 0, 0, 0.65f);
        Stretch((RectTransform)window.transform);
        GameObject panel = NewImage("Panel", window.transform, null);
        panel.GetComponent<Image>().color = PanelColor;
        var outline = panel.AddComponent<Outline>();
        outline.effectColor = Gold;
        outline.effectDistance = new Vector2(3, -3);
        var panelRect = (RectTransform)panel.transform;
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(1360, 860);
        Transform p = panel.transform;

        TopLeft(NewText("Title", p, 50, FontStyles.Bold, "Túi đồ").rectTransform, 40, 28, 600, 64).GetComponent<TMP_Text>().color = Gold;

        TopLeft(NewText("BagLabel", p, 30, FontStyles.Bold, "Vật phẩm").rectTransform, 40, 112, 300, 40);
        TMP_Text bagCount = NewText("BagCount", p, 30, FontStyles.Normal, "0/12");
        bagCount.alignment = TextAlignmentOptions.Right;
        TopLeft(bagCount.rectTransform, 402, 112, 200, 40);
        List<InventorySlot> bagSlots = SlotGrid("BagGrid", p, 40, 160, Inventory.Capacity, 4, 130, 14);

        TopLeft(NewText("KeepsakeLabel", p, 30, FontStyles.Bold, "Hộp di vật").rectTransform, 40, 620, 400, 40);
        List<InventorySlot> keepsakeSlots = SlotGrid("KeepsakeGrid", p, 40, 668, 12, 6, 70, 10);

        // Divider, then the selected item's details on the right.
        GameObject divider = NewImage("Divider", p, null);
        divider.GetComponent<Image>().color = new Color(Gold.r, Gold.g, Gold.b, 0.35f);
        TopLeft((RectTransform)divider.transform, 650, 112, 2, 700);

        GameObject detailIconObject = NewImage("DetailIcon", p, null);
        var detailIcon = detailIconObject.GetComponent<Image>();
        detailIcon.preserveAspect = true;
        TopLeft((RectTransform)detailIconObject.transform, 850, 112, 300, 300);
        TMP_Text detailName = NewText("DetailName", p, 44, FontStyles.Bold, "");
        detailName.alignment = TextAlignmentOptions.Center;
        detailName.color = Gold;
        TopLeft(detailName.rectTransform, 690, 440, 620, 60);
        TMP_Text detailDescription = NewText("DetailDescription", p, 32, FontStyles.Normal, "");
        detailDescription.alignment = TextAlignmentOptions.Top;
        TopLeft(detailDescription.rectTransform, 700, 520, 600, 200);

        GameObject close = NewImage("CloseButton", p, ButtonPath);
        var closeButton = close.AddComponent<Button>();
        TopLeft((RectTransform)close.transform, 1080, 770, 240, 64);
        TMP_Text closeText = NewText("Label", close.transform, 28, FontStyles.Normal, "Đóng (Esc)");
        closeText.alignment = TextAlignmentOptions.Center;
        Stretch(closeText.rectTransform);

        // The icon that flies into the bag sits on top of everything.
        GameObject flyingObject = NewImage("FlyingIcon", root, null);
        var flyingIcon = flyingObject.GetComponent<Image>();
        flyingIcon.preserveAspect = true;
        ((RectTransform)flyingObject.transform).sizeDelta = new Vector2(110, 110);

        var ui = canvasObject.AddComponent<InventoryUI>();
        var so = new SerializedObject(ui);
        so.FindProperty("database").objectReferenceValue = database;
        so.FindProperty("bagButton").objectReferenceValue = bagButton;
        so.FindProperty("newBadge").objectReferenceValue = badge;
        so.FindProperty("window").objectReferenceValue = window;
        so.FindProperty("closeButton").objectReferenceValue = closeButton;
        SetList(so.FindProperty("bagSlots"), bagSlots);
        SetList(so.FindProperty("keepsakeSlots"), keepsakeSlots);
        so.FindProperty("bagCountText").objectReferenceValue = bagCount;
        so.FindProperty("detailIcon").objectReferenceValue = detailIcon;
        so.FindProperty("detailName").objectReferenceValue = detailName;
        so.FindProperty("detailDescription").objectReferenceValue = detailDescription;
        so.FindProperty("toast").objectReferenceValue = toast;
        so.FindProperty("toastIcon").objectReferenceValue = toastIcon;
        so.FindProperty("toastText").objectReferenceValue = toastText;
        so.FindProperty("flyingIcon").objectReferenceValue = flyingIcon;
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(canvasObject, PrefabPath);
        Object.DestroyImmediate(canvasObject);
        AssetDatabase.SaveAssets();
        Debug.Log("Built " + PrefabPath + ". Drag it into a scene, plus an EventSystem if the scene has none.");
        return prefab;
    }

    // count slots in rows of "columns", top-left corner at (x, y) inside parent.
    static List<InventorySlot> SlotGrid(string name, Transform parent, float x, float y, int count, int columns, float cell, float spacing)
    {
        var grid = new GameObject(name, typeof(RectTransform), typeof(GridLayoutGroup));
        grid.transform.SetParent(parent, false);
        int rows = Mathf.CeilToInt(count / (float)columns);
        TopLeft((RectTransform)grid.transform, x, y, columns * cell + (columns - 1) * spacing, rows * cell + (rows - 1) * spacing);
        var layout = grid.GetComponent<GridLayoutGroup>();
        layout.cellSize = new Vector2(cell, cell);
        layout.spacing = new Vector2(spacing, spacing);
        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = columns;

        Sprite normal = AssetDatabase.LoadAssetAtPath<Sprite>(SlotPath);
        Sprite selected = AssetDatabase.LoadAssetAtPath<Sprite>(SlotSelectedPath);
        var slots = new List<InventorySlot>();
        for (int i = 0; i < count; i++)
        {
            GameObject slotObject = NewImage("Slot" + (i + 1), grid.transform, SlotPath);
            var frame = slotObject.GetComponent<Image>();
            frame.type = Image.Type.Simple;
            var button = slotObject.AddComponent<Button>();
            GameObject iconObject = NewImage("Icon", slotObject.transform, null);
            var icon = iconObject.GetComponent<Image>();
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            Place((RectTransform)iconObject.transform, Vector2.zero, Vector2.one, Vector2.one * cell * 0.14f, -Vector2.one * cell * 0.14f);

            var slot = slotObject.AddComponent<InventorySlot>();
            var so = new SerializedObject(slot);
            so.FindProperty("frame").objectReferenceValue = frame;
            so.FindProperty("icon").objectReferenceValue = icon;
            so.FindProperty("normalSprite").objectReferenceValue = normal;
            so.FindProperty("selectedSprite").objectReferenceValue = selected;
            so.FindProperty("button").objectReferenceValue = button;
            so.ApplyModifiedPropertiesWithoutUndo();
            slots.Add(slot);
        }
        return slots;
    }

    static void SetList(SerializedProperty list, List<InventorySlot> slots)
    {
        list.arraySize = slots.Count;
        for (int i = 0; i < slots.Count; i++)
            list.GetArrayElementAtIndex(i).objectReferenceValue = slots[i];
    }

    static GameObject NewImage(string name, Transform parent, string spritePath)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        if (spritePath != null)
            go.GetComponent<Image>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        return go;
    }

    static TMP_Text NewText(string name, Transform parent, float size, FontStyles style, string content)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.fontStyle = style;
        text.color = Color.white;
        text.text = content;
        text.raycastTarget = false;
        return text;
    }

    // Anchored to one point of the parent (and pivoted there), offset by position.
    static void Anchor(RectTransform rect, Vector2 point, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = point;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    // Top-left corner at (x, y) from the parent's top-left, y going down.
    static RectTransform TopLeft(RectTransform rect, float x, float y, float width, float height)
    {
        Anchor(rect, new Vector2(0, 1), new Vector2(x, -y), new Vector2(width, height));
        return rect;
    }

    static void Stretch(RectTransform rect) => Place(rect, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

    static void Place(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }
}
