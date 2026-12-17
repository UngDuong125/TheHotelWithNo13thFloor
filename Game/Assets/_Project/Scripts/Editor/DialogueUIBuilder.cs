using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Menu Tools > Dialogue > Build DialogueBox Prefab. Creates Prefabs/DialogueBox.prefab (Canvas, runner, box)
// and Prefabs/DialogueChoiceButton.prefab. Drag DialogueBox into the UI scene afterwards.
public static class DialogueUIBuilder
{
    const string PrefabRoot = "Assets/_Project/Prefabs/";
    const string FramePath = "Assets/_Project/Art/UI/ui_dialogue_frame.png";
    const string ButtonPath = "Assets/_Project/Art/UI/ui_button_normal.png";

    [MenuItem("Tools/Dialogue/Build DialogueBox Prefab")]
    static void Build()
    {
        Button buttonPrefab = BuildChoiceButton();

        var canvasObject = new GameObject("DialogueBox", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(DialogueRunner));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject root = NewImage("Root", canvasObject.transform, FramePath);
        var rootRect = (RectTransform)root.transform;
        rootRect.anchorMin = new Vector2(0.1f, 0f);
        rootRect.anchorMax = new Vector2(0.9f, 0f);
        rootRect.pivot = new Vector2(0.5f, 0f);
        rootRect.anchoredPosition = new Vector2(0, 30);
        rootRect.sizeDelta = new Vector2(0, 280);

        TMP_Text speaker = NewText("Speaker", root.transform, 40, FontStyles.Bold);
        Place(speaker.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(40, -75), new Vector2(-40, -20));

        TMP_Text line = NewText("Line", root.transform, 34, FontStyles.Normal);
        Place(line.rectTransform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(40, 25), new Vector2(-40, -85));

        // Choices sit above the box so they never cover the text.
        var choices = new GameObject("Choices", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        choices.transform.SetParent(root.transform, false);
        var choicesRect = (RectTransform)choices.transform;
        Place(choicesRect, new Vector2(0.1f, 1), new Vector2(0.9f, 1), Vector2.zero, Vector2.zero);
        choicesRect.pivot = new Vector2(0.5f, 0f);
        var layout = choices.GetComponent<VerticalLayoutGroup>();
        layout.spacing = 10;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        choices.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var box = canvasObject.AddComponent<DialogueBox>();
        var so = new SerializedObject(box);
        so.FindProperty("root").objectReferenceValue = root;
        so.FindProperty("speakerText").objectReferenceValue = speaker;
        so.FindProperty("lineText").objectReferenceValue = line;
        so.FindProperty("choiceContainer").objectReferenceValue = choicesRect;
        so.FindProperty("choiceButtonPrefab").objectReferenceValue = buttonPrefab;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(canvasObject, PrefabRoot + "DialogueBox.prefab");
        Object.DestroyImmediate(canvasObject);
        AssetDatabase.SaveAssets();
        Debug.Log("Built Prefabs/DialogueBox.prefab. Drag it into the UI scene, plus an EventSystem if the scene has none.");
    }

    static Button BuildChoiceButton()
    {
        GameObject go = NewImage("DialogueChoiceButton", null, ButtonPath);
        go.AddComponent<Button>();
        go.AddComponent<LayoutElement>().minHeight = 70;
        TMP_Text label = NewText("Label", go.transform, 30, FontStyles.Normal);
        label.alignment = TextAlignmentOptions.Center;
        Place(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(20, 5), new Vector2(-20, -5));
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabRoot + "DialogueChoiceButton.prefab");
        Object.DestroyImmediate(go);
        return prefab.GetComponent<Button>();
    }

    static GameObject NewImage(string name, Transform parent, string spritePath)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        image.type = Image.Type.Sliced;
        return go;
    }

    static TMP_Text NewText(string name, Transform parent, float size, FontStyles style)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.fontStyle = style;
        text.color = Color.white;
        return text;
    }

    static void Place(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }
}
