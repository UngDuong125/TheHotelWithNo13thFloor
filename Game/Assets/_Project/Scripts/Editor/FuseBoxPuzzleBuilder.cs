using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Menu Tools > Puzzles > Build P02 Fuse Box Prefab. Creates Prefabs/FuseBoxPuzzle.prefab from the art in
// Art/Puzzles/P02_FuseBox: the box background (it carries the lid diagram), 3 draggable wires and 3 sockets at the
// positions of puzzle_P02_layout.json, a hint button and a leave button. Canvas order 30, under the bag and the dialogue box.
public static class FuseBoxPuzzleBuilder
{
    const string ArtFolder = "Assets/_Project/Art/Puzzles/P02_FuseBox/";
    const string PrefabPath = "Assets/_Project/Prefabs/FuseBoxPuzzle.prefab";
    const string ButtonPath = "Assets/_Project/Art/UI/ui_button_normal.png";
    const string DialogueFolder = "Assets/_Project/Data/Dialogue/Scenes/";

    // Top-left corner and size of each layer on the 1920x1080 board, from the layout file.
    static readonly Vector2[] WirePositions = { new Vector2(402, 390), new Vector2(402, 562), new Vector2(402, 734) };
    static readonly Vector2 WireSize = new Vector2(290, 68);
    static readonly Vector2[] SocketPositions = { new Vector2(1350, 382), new Vector2(1350, 554), new Vector2(1350, 726) };
    static readonly Vector2 SocketSize = new Vector2(115, 86);
    static readonly string[] OutcomeScenes = { "HT05_v1_b", "HT05_v2_b" };

    [MenuItem("Tools/Puzzles/Build P02 Fuse Box Prefab")]
    public static GameObject Build()
    {
        var canvasObject = new GameObject("FuseBoxPuzzle", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasObject.transform, false);
        panel.GetComponent<Image>().color = new Color(0.04f, 0.04f, 0.04f, 0.92f);
        Stretch((RectTransform)panel.transform);

        var board = new GameObject("Board", typeof(RectTransform), typeof(Image));
        board.transform.SetParent(panel.transform, false);
        var boardRect = (RectTransform)board.transform;
        boardRect.anchorMin = boardRect.anchorMax = boardRect.pivot = new Vector2(0.5f, 0.5f);
        boardRect.sizeDelta = new Vector2(1920, 1080);
        // Chừa mép trên cho đồng hồ và nút Tạm dừng của HUD.
        boardRect.localScale = Vector3.one * 0.8f;
        boardRect.anchoredPosition = new Vector2(0, -54);
        board.GetComponent<Image>().sprite = Load(ArtFolder + "puzzle_P02_background.png");

        // Sockets first, so a wire dropped on one is drawn over it.
        var sockets = new RectTransform[3];
        for (int i = 0; i < 3; i++)
        {
            sockets[i] = NewLayer("Socket_" + (i + 1), board.transform, ArtFolder + "puzzle_P02_socket_" + (i + 1) + ".png", SocketPositions[i], SocketSize);
            sockets[i].GetComponent<Image>().raycastTarget = false;
        }
        // The wire art has left and right sprite borders, so a sliced image stretches only the middle.
        // The pivot is the middle of the left edge: the wire turns around its fixed end.
        var wires = new FuseWire[3];
        for (int i = 0; i < 3; i++)
        {
            RectTransform wire = NewLayer("Wire_" + (i + 1), board.transform, ArtFolder + "puzzle_P02_wire_" + (i + 1) + ".png", WirePositions[i], WireSize);
            wire.pivot = new Vector2(0, 0.5f);
            wire.anchoredPosition += Vector2.down * WireSize.y / 2;
            wire.GetComponent<Image>().type = Image.Type.Sliced;
            wires[i] = wire.gameObject.AddComponent<FuseWire>();
        }

        TMP_Text message = NewText("Message", board.transform, 34, TextAlignmentOptions.Center);
        message.color = new Color32(232, 196, 122, 255);
        PlaceTopLeft(message.rectTransform, new Vector2(160, 830), new Vector2(1600, 60));

        TMP_Text hintText = NewText("HintText", board.transform, 34, TextAlignmentOptions.Center);
        hintText.color = new Color32(232, 196, 122, 255);
        PlaceTopLeft(hintText.rectTransform, new Vector2(160, 305), new Vector2(1600, 60));

        // Ba nút dồn về bên trái: góc dưới phải là chỗ của Sổ Ca, Manh mối, Túi đồ, HUD nằm trên bảng nên sẽ che nút.
        Button hintButton = NewButton("HintButton", board.transform, "Gợi ý 1/3", new Vector2(140, 895), new Vector2(380, 70), out TMP_Text hintLabel);
        Button leaveButton = NewButton("LeaveButton", board.transform, "Rời đi", new Vector2(560, 895), new Vector2(380, 70), out _);
        Button skipButton = NewButton("SkipButton", board.transform, "Bỏ qua tạm", new Vector2(980, 895), new Vector2(380, 70), out _);

        var puzzle = canvasObject.AddComponent<FuseBoxPuzzle>();
        PuzzleFrame frame = PuzzleFrameBuilder.Add(panel, "P02", hintButton, hintLabel, hintText, skipButton, puzzle.GiveReward);
        var so = new SerializedObject(puzzle);
        so.FindProperty("panel").objectReferenceValue = panel;
        so.FindProperty("frame").objectReferenceValue = frame;
        so.FindProperty("messageText").objectReferenceValue = message;
        so.FindProperty("leaveButton").objectReferenceValue = leaveButton;
        SetList(so.FindProperty("wires"), wires);
        SetList(so.FindProperty("sockets"), sockets);
        SerializedProperty outcomeList = so.FindProperty("outcomes");
        outcomeList.arraySize = OutcomeScenes.Length;
        for (int i = 0; i < OutcomeScenes.Length; i++)
        {
            var scene = AssetDatabase.LoadAssetAtPath<DialogueScene>(DialogueFolder + OutcomeScenes[i] + ".asset");
            if (scene == null)
                Debug.LogError("Missing dialogue " + DialogueFolder + OutcomeScenes[i] + ".asset");
            outcomeList.GetArrayElementAtIndex(i).objectReferenceValue = scene;
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(canvasObject, PrefabPath);
        Object.DestroyImmediate(canvasObject);
        AssetDatabase.SaveAssets();
        Debug.Log("Built " + PrefabPath);
        return prefab;
    }

    static void SetList(SerializedProperty list, Component[] items)
    {
        list.arraySize = items.Length;
        for (int i = 0; i < items.Length; i++)
            list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
    }

    static RectTransform NewLayer(string name, Transform parent, string spritePath, Vector2 topLeft, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().sprite = Load(spritePath);
        var rect = (RectTransform)go.transform;
        PlaceTopLeft(rect, topLeft, size);
        return rect;
    }

    static Button NewButton(string name, Transform parent, string label, Vector2 topLeft, Vector2 size, out TMP_Text labelText)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.sprite = Load(ButtonPath);
        image.type = Image.Type.Sliced;
        PlaceTopLeft((RectTransform)go.transform, topLeft, size);
        labelText = NewText("Label", go.transform, 30, TextAlignmentOptions.Center);
        labelText.text = label;
        Stretch(labelText.rectTransform);
        return go.GetComponent<Button>();
    }

    static TMP_Text NewText(string name, Transform parent, float size, TextAlignmentOptions alignment)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    // Position from the board's top-left corner, y going down.
    static void PlaceTopLeft(RectTransform rect, Vector2 topLeft, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.sizeDelta = size;
        rect.anchoredPosition = new Vector2(topLeft.x, -topLeft.y);
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    static Sprite Load(string path)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
            Debug.LogError("Missing sprite " + path);
        return sprite;
    }
}
