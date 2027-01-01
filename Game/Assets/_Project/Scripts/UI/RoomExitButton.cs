using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Nút rời phòng (hoặc phím F), đứng cạnh nút Quan sát. Dùng cho phòng mà ảnh nền không vẽ cửa ra hay thang máy.
// Phòng có vẽ cửa thì đặt Hotspot lên cửa, không cần nút này.
[RequireComponent(typeof(SceneDoor))]
public class RoomExitButton : MonoBehaviour
{
    public static RoomExitButton instance { get; private set; }

    [SerializeField] CanvasGroup group;
    [SerializeField] Button button;

    [Header("Chỉ dùng ở hầm")]
    [Tooltip("Lối thang lên kho lạnh. Xuống hầm bằng cửa sập thì nút này đi lối đó. Phòng khác để trống.")]
    [SerializeField] SceneDoor hatchDoor;
    [SerializeField] string hatchLabel = "Kho lạnh";

    SceneDoor door;

    void Awake()
    {
        instance = this;
        door = GetComponent<SceneDoor>();
        button.onClick.AddListener(Leave);
        var label = GetComponentInChildren<TMP_Text>(true);
        if (hatchDoor != null && DialogueVariables.Get(RoomTravel.ByHatch) != 0)
        {
            door = hatchDoor;
            label.text = hatchLabel;
        }
        label.text += " (F)";
    }

    void Update()
    {
        bool visible = DialogueRunner.instance == null || !DialogueRunner.instance.isRunning;
        group.alpha = visible ? 1 : 0;
        group.blocksRaycasts = visible;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.fKey.wasPressedThisFrame && visible && !ObserveButton.IsCovered(button))
            Leave();
    }

    void Leave()
    {
        // Nút vừa bấm giữ focus, phím Space qua câu thoại sẽ bấm lại nó.
        EventSystem.current.SetSelectedGameObject(null);
        if (!Hotspot.IsBusy())
            door.Go();
    }
}
