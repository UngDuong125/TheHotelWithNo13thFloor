using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu Tools > Demo > Build Dialogue + Inventory Demo Scene.
// Builds Scenes/Demo_HoiThoai_TuiDo.unity, the shift-1 demo at the reception (L02 background):
// click the counter to take the shift with Hanh (HT01), the security room door to get the flashlight from
// Bao (HT02: the icon flies into the bag), then the counter again for CH01 (HT06), whose answer changes
// Hanh's trust. The scene is built here rather than in L02, which belongs to the scene/lift work.
public static class DemoSceneBuilder
{
    public const string ScenePath = "Assets/_Project/Scenes/Demo_HoiThoai_TuiDo.unity";
    const string BackgroundPath = "Assets/_Project/Art/Backgrounds/bg_L02_reception.png";
    const string DialogueFolder = "Assets/_Project/Data/Dialogue/Scenes/";
    const string DialogueBoxPath = "Assets/_Project/Prefabs/DialogueBox.prefab";

    static readonly Color PanelColor = new Color32(20, 19, 17, 215);

    // A conversation for NonPlayerCharacter: a dialogue asset or a single line, and its conditions.
    struct Talk
    {
        public string scene;
        public string line;
        public bool once;
        public (string variable, string op, int value)[] conditions;
    }

    [MenuItem("Tools/Demo/Build Dialogue + Inventory Demo Scene")]
    public static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(DialogueBoxPath) == null)
            DialogueUIBuilder.Build();
        InventoryUIBuilder.BuildDatabase();
        GameObject inventoryPrefab = InventoryUIBuilder.BuildPrefab();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        cameraObject.transform.position = new Vector3(0, 0, -10);

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        // The room: background that covers the screen, hotspots placed on the picture itself.
        var canvasObject = new GameObject("Lobby", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var background = new GameObject("Background", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
        background.transform.SetParent(canvasObject.transform, false);
        var backgroundImage = background.GetComponent<Image>();
        backgroundImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundPath);
        backgroundImage.raycastTarget = false;
        var fitter = background.GetComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = backgroundImage.sprite.rect.width / backgroundImage.sprite.rect.height;
        var backgroundRect = (RectTransform)background.transform;
        backgroundRect.anchorMin = backgroundRect.anchorMax = new Vector2(0.5f, 0.5f);

        // Pixel boxes (x0, y0, x1, y1) on the 1672x941 picture, y going down.
        Vector2 picture = new Vector2(1672, 941);
        NonPlayerCharacter hanh = Hotspot("Hanh", background.transform, picture, new Rect(480, 490, 1070, 270),
            "Chị Hạnh — Quầy lễ tân");
        NonPlayerCharacter bao = Hotspot("Bao", background.transform, picture, new Rect(468, 195, 117, 275),
            "Chú Bảo — Phòng bảo vệ");

        SetConversations(hanh, "Hạnh", new[]
        {
            new Talk { scene = "HT01_v1", once = true, conditions = new (string, string, int)[0] },
            new Talk
            {
                line = "Cô qua phòng bảo vệ lấy cái đèn pin chỗ chú Bảo đi. Đêm nay thế nào cũng có chỗ mất điện.",
                conditions = new[] { ("item_I03", "==", 0) },
            },
            new Talk { scene = "HT06_v1", once = true, conditions = new[] { ("item_I03", ">=", 1) } },
            new Talk { line = "Về nghỉ đi. Tối mai còn ca nữa.", conditions = new (string, string, int)[0] },
        });
        SetConversations(bao, "Bảo", new[]
        {
            new Talk { line = "Nhận ca chưa? Ra quầy gặp chị Hạnh trước đã.", conditions = new[] { ("played_HT01_v1", "==", 0) } },
            new Talk { scene = "HT02_v1", once = true, conditions = new (string, string, int)[0] },
            new Talk { line = "Đèn pin nhớ giữ cẩn thận.", conditions = new (string, string, int)[0] },
        });

        BuildGuide(canvasObject.transform);

        PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DialogueBoxPath));
        PrefabUtility.InstantiatePrefab(inventoryPrefab);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Built " + ScenePath);
    }

    // A clear button over part of the picture, with a name that shows on hover (as the lift door in L02).
    static NonPlayerCharacter Hotspot(string name, Transform background, Vector2 picture, Rect box, string label)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(EventTrigger));
        go.transform.SetParent(background, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(box.xMin / picture.x, 1 - box.yMax / picture.y);
        rect.anchorMax = new Vector2(box.xMax / picture.x, 1 - box.yMin / picture.y);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = Color.white;

        var button = go.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(1, 1, 1, 0);
        colors.highlightedColor = new Color(1, 1, 1, 0.12f);
        colors.pressedColor = new Color(1, 1, 1, 0.22f);
        colors.selectedColor = new Color(1, 1, 1, 0);
        button.colors = colors;

        // Name tag above the hotspot, shown while the pointer is over it.
        var tag = new GameObject("Label", typeof(RectTransform), typeof(Image));
        tag.transform.SetParent(go.transform, false);
        tag.GetComponent<Image>().color = PanelColor;
        tag.GetComponent<Image>().raycastTarget = false;
        var tagRect = (RectTransform)tag.transform;
        tagRect.anchorMin = tagRect.anchorMax = new Vector2(0.5f, 1);
        tagRect.pivot = new Vector2(0.5f, 0);
        tagRect.anchoredPosition = new Vector2(0, 12);
        tagRect.sizeDelta = new Vector2(440, 56);
        TMP_Text text = NewText("Text", tag.transform, 30, label);
        text.alignment = TextAlignmentOptions.Center;
        Stretch(text.rectTransform);
        tag.SetActive(false);

        var trigger = go.GetComponent<EventTrigger>();
        trigger.triggers.Add(HoverEntry(EventTriggerType.PointerEnter, tag, true));
        trigger.triggers.Add(HoverEntry(EventTriggerType.PointerExit, tag, false));

        var npc = go.AddComponent<NonPlayerCharacter>();
        UnityEventTools.AddPersistentListener(button.onClick, npc.Talk);
        return npc;
    }

    static EventTrigger.Entry HoverEntry(EventTriggerType type, GameObject tag, bool show)
    {
        var entry = new EventTrigger.Entry { eventID = type };
        UnityEventTools.AddBoolPersistentListener(entry.callback, tag.SetActive, show);
        return entry;
    }

    static void SetConversations(NonPlayerCharacter npc, string npcName, Talk[] talks)
    {
        var so = new SerializedObject(npc);
        so.FindProperty("npcName").stringValue = npcName;
        SerializedProperty list = so.FindProperty("conversations");
        list.arraySize = talks.Length;
        for (int i = 0; i < talks.Length; i++)
        {
            Talk talk = talks[i];
            SerializedProperty entry = list.GetArrayElementAtIndex(i);
            DialogueScene scene = null;
            if (talk.scene != null)
            {
                scene = AssetDatabase.LoadAssetAtPath<DialogueScene>(DialogueFolder + talk.scene + ".asset");
                if (scene == null)
                    Debug.LogError("Missing dialogue " + DialogueFolder + talk.scene + ".asset");
            }
            entry.FindPropertyRelative("scene").objectReferenceValue = scene;
            entry.FindPropertyRelative("line").stringValue = talk.line ?? "";
            entry.FindPropertyRelative("once").boolValue = talk.once;
            SerializedProperty conditions = entry.FindPropertyRelative("conditions");
            conditions.arraySize = talk.conditions.Length;
            for (int c = 0; c < talk.conditions.Length; c++)
            {
                SerializedProperty condition = conditions.GetArrayElementAtIndex(c);
                condition.FindPropertyRelative("variable").stringValue = talk.conditions[c].variable;
                condition.FindPropertyRelative("op").stringValue = talk.conditions[c].op;
                condition.FindPropertyRelative("value").intValue = talk.conditions[c].value;
            }
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Top-left panel: what to do next, trust values, and the keys.
    static void BuildGuide(Transform canvas)
    {
        var panel = new GameObject("DemoGuide", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas, false);
        panel.GetComponent<Image>().color = PanelColor;
        panel.GetComponent<Image>().raycastTarget = false;
        var rect = (RectTransform)panel.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(30, -30);
        rect.sizeDelta = new Vector2(900, 170);

        TMP_Text objective = NewText("Objective", panel.transform, 30, "");
        objective.color = new Color32(232, 196, 122, 255);
        Place(objective.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -96), new Vector2(-24, -14));
        TMP_Text status = NewText("Status", panel.transform, 24, "");
        Place(status.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(24, 46), new Vector2(-24, 80));
        TMP_Text keys = NewText("Keys", panel.transform, 20,
            "Bấm vào nhân vật để nói chuyện · Space/Chuột: tiếp · 1-2: chọn · I: túi đồ · R: chơi lại");
        keys.color = new Color(1, 1, 1, 0.6f);
        Place(keys.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(24, 10), new Vector2(-24, 40));

        var guide = panel.AddComponent<DemoGuide>();
        var so = new SerializedObject(guide);
        so.FindProperty("objectiveText").objectReferenceValue = objective;
        so.FindProperty("statusText").objectReferenceValue = status;
        var steps = new (string text, (string variable, string op, int value)[] conditions)[]
        {
            ("Nhận ca: bấm vào quầy lễ tân để gặp chị Hạnh.", new[] { ("played_HT01_v1", "==", 0) }),
            ("Qua phòng bảo vệ (cửa bên trái quầy) lấy đèn pin chỗ chú Bảo.", new[] { ("item_I03", "==", 0) }),
            ("Cuối ca: quay lại quầy nói chuyện với chị Hạnh (lựa chọn CH01).", new[] { ("played_HT06_v1", "==", 0) }),
            ("Hết ca 1. Mở túi đồ để xem đèn pin, hoặc nhấn R để chọn khác ở CH01.", new (string, string, int)[0]),
        };
        SerializedProperty list = so.FindProperty("steps");
        list.arraySize = steps.Length;
        for (int i = 0; i < steps.Length; i++)
        {
            SerializedProperty step = list.GetArrayElementAtIndex(i);
            step.FindPropertyRelative("text").stringValue = steps[i].text;
            SerializedProperty conditions = step.FindPropertyRelative("conditions");
            conditions.arraySize = steps[i].conditions.Length;
            for (int c = 0; c < steps[i].conditions.Length; c++)
            {
                SerializedProperty condition = conditions.GetArrayElementAtIndex(c);
                condition.FindPropertyRelative("variable").stringValue = steps[i].conditions[c].variable;
                condition.FindPropertyRelative("op").stringValue = steps[i].conditions[c].op;
                condition.FindPropertyRelative("value").intValue = steps[i].conditions[c].value;
            }
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static TMP_Text NewText(string name, Transform parent, float size, string content)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.color = Color.white;
        text.text = content;
        text.raycastTarget = false;
        return text;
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
