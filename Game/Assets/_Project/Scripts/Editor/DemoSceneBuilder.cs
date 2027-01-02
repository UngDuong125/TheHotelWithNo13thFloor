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
// Hanh's trust. Between them sits Q1-3: Hanh's guest lost a key (HT03) and the key board on the wall opens
// the P01 puzzle (KeyBoardPuzzle); solving it gives the storeroom key I04. The scene is built here rather than in L02, which belongs to the scene/lift work.
public static class DemoSceneBuilder
{
    public const string ScenePath = "Assets/_Project/Scenes/Demo_HoiThoai_TuiDo.unity";
    const string BackgroundPath = "Assets/_Project/Art/Backgrounds/bg_L02_reception.png";
    const string SecurityPath = "Assets/_Project/Art/Backgrounds/bg_L03_security_room.png";
    const string StoragePath = "Assets/_Project/Art/Backgrounds/bg_L08_storage_room.png";
    const string ElevatorPath = "Assets/_Project/Art/Backgrounds/bg_L04_elevator_cabin.png";
    const string Floor5Path = "Assets/_Project/Art/Maps/map_L10_floor5_corridor.png";
    const string FuseBoxPropPath = "Assets/_Project/Art/Props/prop_fuse_box_closed.png";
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
        GameObject puzzlePrefab = KeyBoardPuzzleBuilder.Build();
        GameObject fuseBoxPrefab = FuseBoxPuzzleBuilder.Build();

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

        GameObject background = NewBackground("Background", canvasObject.transform, BackgroundPath);
        GameObject floor5 = NewBackground("BackgroundFloor5", canvasObject.transform, Floor5Path);
        GameObject security = NewBackground("BackgroundSecurity", canvasObject.transform, SecurityPath);
        GameObject storage = NewBackground("BackgroundStorage", canvasObject.transform, StoragePath);
        GameObject elevator = NewBackground("BackgroundElevator", canvasObject.transform, ElevatorPath);
        var switcher = canvasObject.AddComponent<RoomSwitcher>();

        // Pixel boxes (x0, y0, x1, y1) on the 1672x941 picture, y going down.
        Vector2 picture = new Vector2(1672, 941);
        NonPlayerCharacter hanh = AddTalk(Hotspot("Hanh", background.transform, picture, new Rect(480, 490, 1070, 270),
            "Chị Hạnh — Quầy lễ tân"));
        // The security room door beside the counter, and the storeroom door at the right edge (locked until I04).
        Button securityDoor = Hotspot("SecurityDoor", background.transform, picture, new Rect(468, 195, 117, 275),
            "Phòng bảo vệ", labelInside: true);
        AddDoor(securityDoor, switcher, "Phòng bảo vệ", null);
        Button storageDoor = Hotspot("StorageDoor", background.transform, picture, new Rect(1585, 120, 87, 380),
            "Kho đồ — tầng 3");
        AddDoor(storageDoor, switcher, "Kho đồ", "item_I04");
        NonPlayerCharacter storageLock = AddTalk(storageDoor);
        SetConversations(storageLock, "", new[]
        {
            new Talk { line = "Cửa kho đồ thất lạc khóa chặt. Cần chìa kho đồ.", conditions = new[] { ("item_I04", "==", 0) } },
            new Talk { scene = "L08_vao", once = true, conditions = new (string, string, int)[0] },
        });

        // Security room: Bao at the desk, the monitors and locker for flavour, the way back on the left edge.
        NonPlayerCharacter bao = AddTalk(Hotspot("Bao", security.transform, picture, new Rect(290, 460, 760, 360),
            "Chú Bảo — Bàn trực"));
        NonPlayerCharacter monitors = AddTalk(Hotspot("Monitors", security.transform, picture, new Rect(670, 270, 300, 230),
            "Màn hình CCTV"));
        NonPlayerCharacter locker = AddTalk(Hotspot("Locker", security.transform, picture, new Rect(1345, 40, 300, 780),
            "Tủ khóa"));
        AddDoor(Hotspot("ExitSecurity", security.transform, picture, new Rect(0, 0, 150, 941), "Ra sảnh"), switcher, "Sảnh", null);
        SetConversations(monitors, "", new[]
        {
            new Talk { line = "Bốn màn hình xám nhấp nháy: sảnh, bếp, thang máy, hành lang. Không có gì bất thường.", conditions = new (string, string, int)[0] },
        });
        SetConversations(locker, "", new[]
        {
            new Talk { line = "Tủ sắt có ổ khóa số. Châu thử kéo, cánh tủ không nhúc nhích.", conditions = new (string, string, int)[0] },
        });

        // Storeroom: the dresser holds a spare master key, the rest is for looking at; the door leads back.
        NonPlayerCharacter dresser = AddTalk(Hotspot("Dresser", storage.transform, picture, new Rect(1435, 510, 237, 420),
            "Tủ ngăn kéo"));
        NonPlayerCharacter shelves = AddTalk(Hotspot("Shelves", storage.transform, picture, new Rect(0, 0, 700, 941),
            "Kệ đồ thất lạc"));
        NonPlayerCharacter umbrellas = AddTalk(Hotspot("Umbrellas", storage.transform, picture, new Rect(1105, 470, 110, 260),
            "Ô dù"));
        AddDoor(Hotspot("ExitStorage", storage.transform, picture, new Rect(820, 175, 200, 520), "Ra sảnh"), switcher, "Sảnh", null);
        SetConversations(dresser, "", new[]
        {
            new Talk
            {
                scene = "L08_tu_chia", once = true,
                conditions = new[] { ("asked_hanh_early", "==", 1), ("item_I05", "==", 0) },
            },
            new Talk { line = "Ngăn kéo đầy giấy tờ cũ và những chiếc chìa lẻ, chẳng có gì dùng được lúc này.", conditions = new (string, string, int)[0] },
        });
        SetConversations(shelves, "", new[]
        {
            new Talk { line = "Vali, hộp giấy, khăn gấp. Mỗi món buộc một thẻ ghi ngày, mực đã nhòe.", conditions = new (string, string, int)[0] },
        });
        SetConversations(umbrellas, "", new[]
        {
            new Talk { line = "Chiếc ô nào cũng còn thẻ tên, nhưng chẳng đọc ra chữ nào.", conditions = new (string, string, int)[0] },
        });
        // The pigeonhole board behind the counter: the P01 puzzle, once the guest has asked for the key.
        Button keyBoard = Hotspot("KeyBoard", background.transform, picture, new Rect(1065, 195, 355, 215),
            "Bảng chìa khóa");

        // The lift on the left of the lobby takes Chau up with the towels (Q1-2).
        // Clicking it walks into the lift (once the guest's key is found); HT04 then plays inside the cabin.
        Button liftDoor = Hotspot("Lift", background.transform, picture, new Rect(115, 190, 160, 385),
            "Thang máy", labelInside: true);
        AddDoor(liftDoor, switcher, "Thang máy", "p01_done");
        NonPlayerCharacter lift = AddTalk(liftDoor);
        AddDoor(Hotspot("ExitElevator", elevator.transform, picture, new Rect(610, 130, 450, 630), "Ra sảnh"),
            switcher, "Sảnh", null);

        // Fifth-floor corridor, 539x358 picture: door 502 in the middle, the fuse box on the wall by the first door.
        Vector2 corridor = new Vector2(539, 358);
        NonPlayerCharacter door502 = AddTalk(Hotspot("Door502", floor5.transform, corridor, new Rect(232, 30, 58, 150),
            "Phòng 502"));
        GameObject fuseBoxHotspot = Hotspot("FuseBox", floor5.transform, corridor, new Rect(112, 82, 44, 48),
            "Hộp cầu chì").gameObject;
        var fuseBoxProp = new GameObject("Prop", typeof(RectTransform), typeof(Image));
        fuseBoxProp.transform.SetParent(fuseBoxHotspot.transform, false);
        fuseBoxProp.GetComponent<Image>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>(FuseBoxPropPath);
        fuseBoxProp.GetComponent<Image>().preserveAspect = true;
        fuseBoxProp.GetComponent<Image>().raycastTarget = false;
        Stretch((RectTransform)fuseBoxProp.transform);
        fuseBoxProp.transform.SetAsFirstSibling();
        Button fuseBox = fuseBoxHotspot.GetComponent<Button>();

        SetConversations(door502, "", new[]
        {
            new Talk
            {
                scene = "HT05_v2", once = true,
                conditions = new[] { ("item_I03", ">=", 1), ("item_I08", ">=", 1) },
            },
            new Talk { line = "Khách phòng 502 đã nhận khăn. Cửa khép lại.", conditions = new (string, string, int)[0] },
        });
        SetConversations(lift, "", new[]
        {
            new Talk { line = "Khách ở quầy vẫn đang đợi chìa.", conditions = new[] { ("p01_done", "==", 0) } },
            new Talk { scene = "HT04_v2", once = true, conditions = new (string, string, int)[0] },
            new Talk { line = "Khăn đã giao xong, không cần lên nữa.", conditions = new (string, string, int)[0] },
        });

        SetConversations(hanh, "Hạnh", new[]
        {
            new Talk { scene = "HT01_v1", once = true, conditions = new (string, string, int)[0] },
            new Talk
            {
                line = "Cô qua phòng bảo vệ lấy cái đèn pin chỗ chú Bảo đi. Đêm nay thế nào cũng có chỗ mất điện.",
                conditions = new[] { ("item_I03", "==", 0) },
            },
            new Talk { scene = "HT03_v2", once = true, conditions = new[] { ("item_I03", ">=", 1) } },
            new Talk
            {
                line = "Khách còn đợi đấy. Chìa nằm trên bảng sau lưng chị, cô xem lại ghi chú của khách đi.",
                conditions = new[] { ("p01_done", "==", 0) },
            },
            new Talk
            {
                line = "Khăn tắm đem lên 502 chưa? Cô đi thang máy bên trái ấy.",
                conditions = new[] { ("q1_2_done", "==", 0) },
            },
            new Talk { scene = "HT06_v1", once = true, conditions = new (string, string, int)[0] },
            new Talk { line = "Về nghỉ đi. Tối mai còn ca nữa.", conditions = new (string, string, int)[0] },
        });
        SetConversations(bao, "Bảo", new[]
        {
            new Talk { line = "Nhận ca chưa? Ra quầy gặp chị Hạnh trước đã.", conditions = new[] { ("played_HT01_v1", "==", 0) } },
            new Talk { scene = "HT02_v1", once = true, conditions = new (string, string, int)[0] },
            new Talk { line = "Đèn pin nhớ giữ cẩn thận.", conditions = new (string, string, int)[0] },
        });

        BuildGuide(canvasObject.transform);
        BuildClock(canvasObject.transform);

        var puzzle = ((GameObject)PrefabUtility.InstantiatePrefab(puzzlePrefab)).GetComponent<KeyBoardPuzzle>();
        UnityEventTools.AddPersistentListener(keyBoard.onClick, puzzle.OpenFromHotspot);
        var fuse = ((GameObject)PrefabUtility.InstantiatePrefab(fuseBoxPrefab)).GetComponent<FuseBoxPuzzle>();
        UnityEventTools.AddPersistentListener(fuseBox.onClick, fuse.OpenFromHotspot);

        // Which room is shown: the lobby, the fifth floor while the towels go up, the lobby again after Q1-2.
        var switcherSo = new SerializedObject(switcher);
        SerializedProperty roomList = switcherSo.FindProperty("rooms");
        roomList.arraySize = 5;
        SetRoom(roomList.GetArrayElementAtIndex(0), "Sảnh", background);
        SetRoom(roomList.GetArrayElementAtIndex(1), "Tầng 5", floor5);
        SetRoom(roomList.GetArrayElementAtIndex(2), "Phòng bảo vệ", security);
        SetRoom(roomList.GetArrayElementAtIndex(3), "Kho đồ", storage);
        SetRoom(roomList.GetArrayElementAtIndex(4), "Thang máy", elevator);
        SerializedProperty routeList = switcherSo.FindProperty("routes");
        routeList.arraySize = 2;
        SetRoute(routeList.GetArrayElementAtIndex(0), "Lên tầng 5", "Tầng 5");
        SetRoute(routeList.GetArrayElementAtIndex(1), "Hoàn thành Q1-2", "Sảnh");
        switcherSo.FindProperty("startRoom").stringValue = "Sảnh";
        switcherSo.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DialogueBoxPath));
        PrefabUtility.InstantiatePrefab(inventoryPrefab);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Built " + ScenePath);
    }

    static GameObject NewBackground(string name, Transform canvas, string spritePath)
    {
        var background = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
        background.transform.SetParent(canvas, false);
        var image = background.GetComponent<Image>();
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        image.raycastTarget = false;
        var fitter = background.GetComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = image.sprite.rect.width / image.sprite.rect.height;
        var rect = (RectTransform)background.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        return background;
    }

    // Makes a hotspot a door: a click shows another room, if the variable (when given) is set.
    static void AddDoor(Button hotspot, RoomSwitcher switcher, string room, string requiredVariable)
    {
        var door = hotspot.gameObject.AddComponent<RoomDoor>();
        var so = new SerializedObject(door);
        so.FindProperty("switcher").objectReferenceValue = switcher;
        so.FindProperty("room").stringValue = room;
        so.FindProperty("requiredVariable").stringValue = requiredVariable ?? "";
        so.ApplyModifiedPropertiesWithoutUndo();
        UnityEventTools.AddPersistentListener(hotspot.onClick, door.Go);
    }

    static void SetRoom(SerializedProperty entry, string name, GameObject root)
    {
        entry.FindPropertyRelative("name").stringValue = name;
        entry.FindPropertyRelative("root").objectReferenceValue = root;
    }

    static void SetRoute(SerializedProperty entry, string eventPrefix, string room)
    {
        entry.FindPropertyRelative("eventPrefix").stringValue = eventPrefix;
        entry.FindPropertyRelative("room").stringValue = room;
    }

    // A clear button over part of the picture, with a name that shows on hover (as the lift door in L02).
    // labelInside puts the name tag in the middle of the hotspot instead of above it, for hotspots near the top
    // of the screen where the tag would sit under the HUD.
    static Button Hotspot(string name, Transform background, Vector2 picture, Rect box, string label, bool labelInside = false)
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
        colors.highlightedColor = new Color(1, 1, 1, 0);
        colors.pressedColor = new Color(1, 1, 1, 0);
        colors.selectedColor = new Color(1, 1, 1, 0);
        button.colors = colors;
        // Without this a click selects the button, and a selected button shows its (clear) selected colour even
        // under the pointer, so the white highlight vanished after the first click.
        button.navigation = new Navigation { mode = Navigation.Mode.None };

        // Name tag above the hotspot, shown while the pointer is over it.
        var tag = new GameObject("Label", typeof(RectTransform), typeof(Image));
        tag.transform.SetParent(go.transform, false);
        tag.GetComponent<Image>().color = PanelColor;
        tag.GetComponent<Image>().raycastTarget = false;
        var tagRect = (RectTransform)tag.transform;
        tagRect.anchorMin = tagRect.anchorMax = new Vector2(0.5f, labelInside ? 0.5f : 1);
        tagRect.pivot = new Vector2(0.5f, labelInside ? 0.5f : 0);
        tagRect.anchoredPosition = new Vector2(0, labelInside ? 0 : 12);
        tagRect.sizeDelta = new Vector2(440, 56);
        TMP_Text text = NewText("Text", tag.transform, 30, label);
        text.alignment = TextAlignmentOptions.Center;
        Stretch(text.rectTransform);
        tag.SetActive(false);

        var trigger = go.GetComponent<EventTrigger>();
        trigger.triggers.Add(HoverEntry(EventTriggerType.PointerEnter, tag, true));
        trigger.triggers.Add(HoverEntry(EventTriggerType.PointerExit, tag, false));

        return button;
    }

    // Makes a hotspot a person to talk to.
    static NonPlayerCharacter AddTalk(Button hotspot)
    {
        var npc = hotspot.gameObject.AddComponent<NonPlayerCharacter>();
        UnityEventTools.AddPersistentListener(hotspot.onClick, npc.Talk);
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

    // Top-left panel: what to do next and the keys.
    static void BuildGuide(Transform canvas)
    {
        var panel = new GameObject("DemoGuide", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas, false);
        panel.GetComponent<Image>().color = PanelColor;
        panel.GetComponent<Image>().raycastTarget = false;
        var rect = (RectTransform)panel.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(30, -30);
        rect.sizeDelta = new Vector2(900, 136);

        TMP_Text objective = NewText("Objective", panel.transform, 30, "");
        objective.color = new Color32(232, 196, 122, 255);
        Place(objective.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -96), new Vector2(-24, -14));
        TMP_Text keys = NewText("Keys", panel.transform, 20,
            "Bấm vào nhân vật để nói chuyện · Space/Chuột: tiếp · 1-2: chọn · I: túi đồ · R: chơi lại");
        keys.color = new Color(1, 1, 1, 0.6f);
        Place(keys.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(24, 10), new Vector2(-24, 40));

        var guide = panel.AddComponent<DemoGuide>();
        var so = new SerializedObject(guide);
        so.FindProperty("objectiveText").objectReferenceValue = objective;
        var steps = new (string text, (string variable, string op, int value)[] conditions)[]
        {
            ("Nhận ca: bấm vào quầy lễ tân để gặp chị Hạnh.", new[] { ("played_HT01_v1", "==", 0) }),
            ("Vào phòng bảo vệ (cửa bên trái quầy), bấm vào chú Bảo để lấy đèn pin.", new[] { ("item_I03", "==", 0) }),
            ("Quay lại quầy nói chuyện với chị Hạnh: có khách đang cần giúp.", new[] { ("played_HT03_v2", "==", 0) }),
            ("Tìm chìa phòng 502: bấm vào bảng chìa khóa sau quầy, chọn chìa theo ghi chú của khách.", new[] { ("p01_done", "==", 0) }),
            ("Mang khăn lên 502: bấm vào thang máy bên trái. (Chìa kho đồ mở được kho ở mép phải sảnh.)", new[] { ("played_HT04_v2", "==", 0) }),
            ("Tầng 5: bấm vào cửa phòng 502 để giao khăn.", new[] { ("played_HT05_v2", "==", 0) }),
            ("Đèn hành lang tắt: bấm vào hộp cầu chì trên tường, nối 3 dây theo sơ đồ.", new[] { ("p02_done", "==", 0) }),
            ("Cuối ca: quay lại quầy nói chuyện với chị Hạnh (lựa chọn CH01).", new[] { ("played_HT06_v1", "==", 0) }),
            ("Hết ca 1. Nếu đã hỏi Hạnh về tầng 13, ghé kho đồ lấy chìa vạn năng. Nhấn R để chơi lại.", new (string, string, int)[0]),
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

    // Top centre: the shift clock, 22:00 to 06:00.
    static void BuildClock(Transform canvas)
    {
        var panel = new GameObject("ShiftClock", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas, false);
        var clockCanvas = panel.AddComponent<Canvas>();
        clockCanvas.overrideSorting = true;
        clockCanvas.sortingOrder = 35;

        panel.GetComponent<Image>().color = PanelColor;
        panel.GetComponent<Image>().raycastTarget = false;
        var rect = (RectTransform)panel.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 1);
        rect.anchoredPosition = new Vector2(0, -30);
        rect.sizeDelta = new Vector2(220, 70);

        TMP_Text text = NewText("Time", panel.transform, 44, "22:00");
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color32(232, 196, 122, 255);
        Stretch(text.rectTransform);

        var clock = panel.AddComponent<ShiftClock>();
        var so = new SerializedObject(clock);
        so.FindProperty("clockText").objectReferenceValue = text;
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
