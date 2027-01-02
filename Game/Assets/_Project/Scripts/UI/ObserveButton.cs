using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Nút Quan sát (hoặc phím Q): làm lộ các điểm bất thường chưa thấy trong phòng, tốn 5 phút của ca và phải chờ hồi.
// Phòng không còn gì để lộ thì không tốn phút, để người chơi không bị phạt vì phòng đã tìm hết.
// Scene không có hotspot lẫn nút rời phòng (tầng 13 đi lại tự do) thì nút tự ẩn. Đang hội thoại cũng ẩn.
public class ObserveButton : MonoBehaviour
{
    [SerializeField] CanvasGroup group;
    [SerializeField] Button button;
    [SerializeField] TMP_Text label;
    [SerializeField] float cooldown = 20;
    [SerializeField] AudioClip sound;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] float secondsLeft;

    // Static để sang phòng ở scene khác vẫn phải chờ hết giờ hồi.
    static float readyAt;

    static readonly List<RaycastResult> hits = new List<RaycastResult>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() => readyAt = 0;

    void Awake()
    {
        button.onClick.AddListener(Observe);
    }

    void Update()
    {
        bool talking = DialogueRunner.instance != null && DialogueRunner.instance.isRunning;
        bool inRoom = Hotspot.InRoom.Count > 0 || RoomExitButton.instance != null;
        bool visible = inRoom && !talking;
        group.alpha = visible ? 1 : 0;
        group.blocksRaycasts = visible;

        secondsLeft = Mathf.Max(0, readyAt - Time.time);
        button.interactable = secondsLeft <= 0;
        label.text = secondsLeft > 0 ? "Quan sát (" + Mathf.CeilToInt(secondsLeft) + ")" : "Quan sát (Q)";

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.qKey.wasPressedThisFrame && visible && button.interactable && !IsCovered(button))
            Observe();
    }

    // Sổ ca, túi đồ hay màn chuyển ca che nút thì chuột không bấm được, phím cũng phải vậy.
    public static bool IsCovered(Button button)
    {
        Vector2 center = button.transform.TransformPoint(((RectTransform)button.transform).rect.center);
        hits.Clear();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = center }, hits);
        return hits.Count == 0 || !hits[0].gameObject.transform.IsChildOf(button.transform);
    }

    void Observe()
    {
        EventSystem.current.SetSelectedGameObject(null);
        if (NoticeUI.IsShowing)
            return;
        int found = 0;
        foreach (Hotspot hotspot in Hotspot.InRoom)
        {
            if (!hotspot.CanReveal)
                continue;
            hotspot.Reveal();
            found++;
        }
        if (found == 0)
        {
            NoticeUI.Show("Không thấy gì lạ.");
            return;
        }
        SoundPlayer.Play(sound);
        readyAt = Time.time + cooldown;
        DialogueVariables.Set(ObserveTutorial.Done, 1);
        ShiftTime.Advance(ShiftTime.Observe, "quan sát");
    }
}
