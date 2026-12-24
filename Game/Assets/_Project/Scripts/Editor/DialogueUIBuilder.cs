using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Menu Tools > Dialogue > Build DialogueBox Prefab. Creates Prefabs/DialogueBox.prefab (Canvas, runner, box,
// portraits on both sides, trust meter of the NPC being talked to, trust popup) and Prefabs/DialogueChoiceButton.prefab. Drag DialogueBox into a scene
// afterwards, plus an EventSystem if the scene has none.
public static class DialogueUIBuilder
{
    const string PrefabRoot = "Assets/_Project/Prefabs/";
    const string FramePath = "Assets/_Project/Art/UI/ui_dialogue_frame.png";
    const string ButtonPath = "Assets/_Project/Art/UI/ui_button_normal.png";
    const string PortraitRoot = "Assets/_Project/Art/Characters/Portraits/";

    // Speaker name as written in the dialogue data -> portrait file.
    static readonly (string speaker, string file)[] Portraits =
    {
        ("Châu", "portrait_NPC00_chau_neutral.png"),
        ("Hạnh", "portrait_NPC01_hanh_neutral.png"),
        ("Bảo", "portrait_NPC02_bao_neutral.png"),
        ("Tuấn", "portrait_NPC03_tuan_neutral.png"),
        ("Bà Ngô", "portrait_NPC04_ngo_neutral.png"),
    };

    [MenuItem("Tools/Dialogue/Build DialogueBox Prefab")]
    public static void Build()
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

        // Portraits stand on the top edge of the box, 2:3 like the art: NPCs on the left, Chau on the right.
        Image leftPortrait = NewPortrait("PortraitLeft", root.transform, left: true);
        Image rightPortrait = NewPortrait("PortraitRight", root.transform, left: false);

        TMP_Text speaker = NewText("Speaker", root.transform, 40, FontStyles.Bold);
        speaker.color = new Color32(232, 196, 122, 255);
        Place(speaker.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(160, -55), new Vector2(-100, 0));

        TMP_Text line = NewText("Line", root.transform, 34, FontStyles.Normal);
        Place(line.rectTransform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(160, 55), new Vector2(-100, -55));

        // Choices sit above the box so they never cover the text.
        var choices = new GameObject("Choices", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        choices.transform.SetParent(root.transform, false);
        var choicesRect = (RectTransform)choices.transform;
        // Between the two portraits (each about 23% of the box wide).
        Place(choicesRect, new Vector2(0.25f, 1), new Vector2(0.75f, 1), new Vector2(0, 12), new Vector2(0, 12));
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
        so.FindProperty("leftPortrait").objectReferenceValue = leftPortrait;
        so.FindProperty("rightPortrait").objectReferenceValue = rightPortrait;
        SerializedProperty list = so.FindProperty("portraits");
        list.arraySize = Portraits.Length;
        for (int i = 0; i < Portraits.Length; i++)
        {
            SerializedProperty entry = list.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("speaker").stringValue = Portraits[i].speaker;
            entry.FindPropertyRelative("portrait").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Sprite>(PortraitRoot + Portraits[i].file);
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        BuildTrustMeter(canvasObject, root.transform);
        BuildTrustPopup(canvasObject.transform);

        PrefabUtility.SaveAsPrefabAsset(canvasObject, PrefabRoot + "DialogueBox.prefab");
        Object.DestroyImmediate(canvasObject);
        AssetDatabase.SaveAssets();
        Debug.Log("Built Prefabs/DialogueBox.prefab. Drag it into the UI scene, plus an EventSystem if the scene has none.");
    }

    static Image NewPortrait(string name, Transform box, bool left)
    {
        GameObject portrait = NewImage(name, box, null);
        var image = portrait.GetComponent<Image>();
        image.preserveAspect = true;
        image.raycastTarget = false;
        var rect = (RectTransform)portrait.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(left ? 0 : 1, 1);
        rect.pivot = new Vector2(left ? 0 : 1, 0);
        rect.anchoredPosition = new Vector2(left ? 27 : -27, 0);
        rect.sizeDelta = new Vector2(320, 480);
        portrait.transform.SetAsFirstSibling(); // behind the box frame's text
        portrait.SetActive(false);
        return image;
    }

    // Band across the foot of the left (NPC) portrait: "Thiện cảm · Hạnh  5/10", a bar, and +2 / -1.
    static void BuildTrustMeter(GameObject canvasObject, Transform box)
    {
        const float width = 320, height = 74, pad = 14;
        GameObject band = NewImage("TrustMeter", box, null);
        band.GetComponent<Image>().color = new Color32(20, 19, 17, 220);
        band.GetComponent<Image>().raycastTarget = false;
        var rect = (RectTransform)band.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 0);
        rect.anchoredPosition = new Vector2(27, 0);
        rect.sizeDelta = new Vector2(width, height);

        TMP_Text title = NewText("Title", band.transform, 22, FontStyles.Bold);
        title.color = new Color32(232, 196, 122, 255);
        Place(title.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(pad, -40), new Vector2(-80, -8));
        TMP_Text value = NewText("Value", band.transform, 22, FontStyles.Normal);
        value.alignment = TextAlignmentOptions.TopRight;
        Place(value.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-80, -40), new Vector2(-pad, -8));

        const float barWidth = width - 2 * pad, barHeight = 12;
        GameObject back = NewImage("BarBack", band.transform, null);
        back.GetComponent<Image>().color = new Color(1, 1, 1, 0.12f);
        Place((RectTransform)back.transform, Vector2.zero, Vector2.zero, new Vector2(pad, pad), new Vector2(pad + barWidth, pad + barHeight));
        GameObject mask = NewImage("Mask", back.transform, null);
        mask.AddComponent<Mask>().showMaskGraphic = false;
        // Pivot on the left before placing, so the bar shrinks toward its left end.
        ((RectTransform)mask.transform).pivot = new Vector2(0, 0.5f);
        Place((RectTransform)mask.transform, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(barWidth, 0));
        GameObject fill = NewImage("Fill", mask.transform, null);
        Place((RectTransform)fill.transform, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(barWidth, 0));

        // The change floats just above the band.
        TMP_Text delta = NewText("Delta", band.transform, 40, FontStyles.Bold);
        delta.alignment = TextAlignmentOptions.BottomRight;
        Place(delta.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-120, 0), new Vector2(-pad, 52));

        band.SetActive(false);

        // The component lives on the always-active canvas so its coroutines run while the band is hidden.
        var meter = canvasObject.AddComponent<DialogueTrustMeter>();
        var so = new SerializedObject(meter);
        so.FindProperty("root").objectReferenceValue = band;
        so.FindProperty("titleText").objectReferenceValue = title;
        so.FindProperty("valueText").objectReferenceValue = value;
        so.FindProperty("deltaText").objectReferenceValue = delta;
        so.FindProperty("mask").objectReferenceValue = mask.GetComponent<Image>();
        so.FindProperty("fill").objectReferenceValue = fill.GetComponent<Image>();
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Top-right panel (the clock goes top-left): title, +/- delta, and a 0-10 bar whose mask width follows the value.
    static void BuildTrustPopup(Transform canvas)
    {
        GameObject panel = NewImage("TrustPopup", canvas, FramePath);
        panel.GetComponent<Image>().raycastTarget = false;
        var group = panel.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;
        var rect = (RectTransform)panel.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-40, -40);
        rect.sizeDelta = new Vector2(620, 140);

        TMP_Text title = NewText("Title", panel.transform, 32, FontStyles.Bold);
        Place(title.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(36, -70), new Vector2(-130, -20));

        TMP_Text delta = NewText("Delta", panel.transform, 44, FontStyles.Bold);
        delta.alignment = TextAlignmentOptions.Right;
        Place(delta.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-130, -78), new Vector2(-36, -16));

        // Bar background, then the mask (the part that shrinks) with a full-width fill inside it.
        const float barWidth = 440, barHeight = 24;
        GameObject back = NewImage("BarBack", panel.transform, null);
        back.GetComponent<Image>().color = new Color(1, 1, 1, 0.12f);
        Place((RectTransform)back.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(36, 30), new Vector2(36 + barWidth, 30 + barHeight));

        GameObject mask = NewImage("Mask", back.transform, null);
        mask.AddComponent<Mask>().showMaskGraphic = false;
        var maskRect = (RectTransform)mask.transform;
        maskRect.anchorMin = new Vector2(0, 0);
        maskRect.anchorMax = new Vector2(0, 1);
        maskRect.pivot = new Vector2(0, 0.5f);
        maskRect.offsetMin = Vector2.zero;
        maskRect.offsetMax = new Vector2(barWidth, 0);

        GameObject fill = NewImage("Fill", mask.transform, null);
        var fillRect = (RectTransform)fill.transform;
        fillRect.anchorMin = new Vector2(0, 0);
        fillRect.anchorMax = new Vector2(0, 1);
        fillRect.pivot = new Vector2(0, 0.5f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = new Vector2(barWidth, 0);

        TMP_Text value = NewText("Value", panel.transform, 28, FontStyles.Normal);
        value.alignment = TextAlignmentOptions.Right;
        Place(value.rectTransform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-130, 20), new Vector2(-36, 64));

        var popup = panel.AddComponent<TrustPopup>();
        var so = new SerializedObject(popup);
        so.FindProperty("group").objectReferenceValue = group;
        so.FindProperty("titleText").objectReferenceValue = title;
        so.FindProperty("deltaText").objectReferenceValue = delta;
        so.FindProperty("valueText").objectReferenceValue = value;
        so.FindProperty("mask").objectReferenceValue = mask.GetComponent<Image>();
        so.FindProperty("fill").objectReferenceValue = fill.GetComponent<Image>();
        so.ApplyModifiedPropertiesWithoutUndo();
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
        if (spritePath != null)
        {
            image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            image.type = Image.Type.Sliced;
        }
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
        text.raycastTarget = false;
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
