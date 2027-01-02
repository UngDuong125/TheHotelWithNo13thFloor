using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Menu Tools > Puzzles > Build P01 Key Board Prefab. Creates Prefabs/KeyBoardPuzzle.prefab from the art in
// Art/Puzzles/P01_KeyBoard: the board background (it already carries the guest's note), 12 key buttons at the
// positions of puzzle_P01_layout.json, a hint button and a leave button.
// The canvas sits under the bag (40) and the dialogue box (50), so a conversation covers the board.
public static class KeyBoardPuzzleBuilder
{
    const string ArtFolder = "Assets/_Project/Art/Puzzles/P01_KeyBoard/";
    const string PrefabPath = "Assets/_Project/Prefabs/KeyBoardPuzzle.prefab";
    const string ButtonPath = "Assets/_Project/Art/UI/ui_button_normal.png";
    const string DialogueFolder = "Assets/_Project/Data/Dialogue/Scenes/";

    // Key numbers in board order (left to right, top row then bottom row), from the layout file.
    static readonly string[] KeyNumbers = { "201", "305", "407", "501", "502", "604", "706", "807", "903", "1004", "1102", "1201" };
    static readonly Vector2 KeySize = new Vector2(164, 174);
    static readonly string[] OutcomeScenes =
    {
        "HT03_v1_dung", "HT03_v1_sai", "HT03_v2_dung", "HT03_v2_sai",
    };

    [MenuItem("Tools/Puzzles/Build P01 Key Board Prefab")]
    public static GameObject Build()
    {
        var canvasObject = new GameObject("KeyBoardPuzzle", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Panel: a dark veil over the scene, with the 1920x1080 board centred on it.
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
        var boardImage = board.GetComponent<Image>();
        boardImage.sprite = Load(ArtFolder + "puzzle_P01_background.png");

        // Keys. The layout file's top-left origin and the UI's centre origin differ, so convert once.
        float[] columns = { 235, 495, 755, 1015, 1275, 1535 };
        float[] rows = { 359, 622 };
        var keys = new List<KeyBoardPuzzle.KeyButton>();
        for (int i = 0; i < KeyNumbers.Length; i++)
        {
            string number = KeyNumbers[i];
            var go = new GameObject("Key_" + number, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(board.transform, false);
            var image = go.GetComponent<Image>();
            image.sprite = Load(ArtFolder + "puzzle_P01_key_" + number + ".png");
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = KeySize;
            rect.anchoredPosition = new Vector2(columns[i % 6], -rows[i / 6]);

            var button = go.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1.25f, 1.2f, 1.05f, 1);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1);
            colors.selectedColor = Color.white;
            button.colors = colors;
            keys.Add(new KeyBoardPuzzle.KeyButton { number = number, button = button });
        }

        // Bottom strip inside the frame: hint text, hint button, leave button.
        TMP_Text hintText = NewText("HintText", board.transform, 34, TextAlignmentOptions.Center);
        hintText.color = new Color32(232, 196, 122, 255);
        PlaceTopLeft(hintText.rectTransform, new Vector2(160, 815), new Vector2(1600, 60));

        // Ba nút dồn về bên trái: góc dưới phải là chỗ của Sổ Ca, Manh mối, Túi đồ, HUD nằm trên bảng nên sẽ che nút.
        Button hintButton = NewButton("HintButton", board.transform, "Gợi ý 1/3", new Vector2(140, 885), new Vector2(380, 70), out TMP_Text hintLabel);
        Button leaveButton = NewButton("LeaveButton", board.transform, "Rời đi", new Vector2(560, 885), new Vector2(380, 70), out _);
        Button skipButton = NewButton("SkipButton", board.transform, "Bỏ qua tạm", new Vector2(980, 885), new Vector2(380, 70), out _);

        var puzzle = canvasObject.AddComponent<KeyBoardPuzzle>();
        PuzzleFrame frame = PuzzleFrameBuilder.Add(panel, "P01", hintButton, hintLabel, hintText, skipButton, puzzle.GiveReward);
        var so = new SerializedObject(puzzle);
        so.FindProperty("panel").objectReferenceValue = panel;
        so.FindProperty("frame").objectReferenceValue = frame;
        so.FindProperty("leaveButton").objectReferenceValue = leaveButton;
        SerializedProperty keyList = so.FindProperty("keys");
        keyList.arraySize = keys.Count;
        for (int i = 0; i < keys.Count; i++)
        {
            SerializedProperty entry = keyList.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("number").stringValue = keys[i].number;
            entry.FindPropertyRelative("button").objectReferenceValue = keys[i].button;
        }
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
