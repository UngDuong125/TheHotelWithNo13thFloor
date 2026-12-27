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

    SceneDoor door;

    void Awake()
    {
        instance = this;
        door = GetComponent<SceneDoor>();
        button.onClick.AddListener(Leave);
        GetComponentInChildren<TMP_Text>(true).text += " (F)";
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
