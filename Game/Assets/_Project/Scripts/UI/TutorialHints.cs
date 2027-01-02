using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Khung hướng dẫn: mỗi lúc chỉ hiện một dòng nhắc ngắn, ví dụ "Nhấn I để mở túi đồ".
// Các bước nằm trong Inspector, theo thứ tự. Hiện bước đầu tiên chưa xong mà điều kiện hiện đã đúng.
// Một bước xong khi điều kiện xong đúng, hoặc khi bảng của bước đó được mở, bằng phím hay bằng chuột đều tính.
// Bước đã xong ghi vào biến tut_<id> = 1, nên lưu game và vào lại không nhắc lại.
public class TutorialHints : MonoBehaviour
{
    public enum Window { None, Inventory, ShiftLog, ClueBoard }

    [Serializable]
    public class Step
    {
        [Tooltip("Tên ngắn, không dấu, dùng làm biến tut_<id>. Ví dụ open_bag.")]
        public string id;
        [TextArea] public string text;
        [Tooltip("Để trống là hiện ngay khi tới lượt.")]
        public List<DialogueCondition> showWhen = new List<DialogueCondition>();
        [Tooltip("Xong khi mọi điều kiện đúng. Để trống nếu bước xong bằng việc mở bảng.")]
        public List<DialogueCondition> doneWhen = new List<DialogueCondition>();
        [Tooltip("Mở bảng này thì bước xong, kể cả khi chưa tới lượt nhắc. None nếu không dùng.")]
        public Window doneWindow = Window.None;
        [Tooltip("Hiện đủ bấy nhiêu giây thì thôi, kể cả khi người chơi chưa làm theo. 0 là hiện tới khi xong.")]
        public float showSeconds;
        [Tooltip("Bước này dạy ngay trên bảng câu đố. Các bước khác ẩn đi khi bảng đang mở, kẻo đè lên nút của bảng.")]
        public bool onPuzzleBoard;
    }

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text text;
    [SerializeField] List<Step> steps = new List<Step>();

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] string currentStep;
    [SerializeField] float shownFor;

    // Static để sang phòng khác không đếm lại từ đầu.
    static string timedStep;
    static float timedSeconds;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        timedStep = null;
        timedSeconds = 0;
    }

    void Awake()
    {
        foreach (Step step in steps)
        {
            if (string.IsNullOrEmpty(step.id))
                Debug.LogWarning("Có bước hướng dẫn chưa đặt id, bước này sẽ không bao giờ được đánh dấu xong.", this);
            else if (step.doneWhen.Count == 0 && step.doneWindow == Window.None)
                Debug.LogWarning("Bước hướng dẫn " + step.id + " không có điều kiện xong lẫn bảng cần mở, sẽ hiện mãi.", this);
        }
        panel.SetActive(false);
    }

    void Update()
    {
        // Đang hội thoại thì nhường màn hình cho hộp thoại.
        bool talking = DialogueRunner.instance != null && DialogueRunner.instance.isRunning;
        // Các bước đều dạy việc ở khách sạn. Chỉ scene tầng 13 mới có thanh Tỉnh táo.
        bool onFloor13 = SanityBar.instance != null;
        Step step = talking || onFloor13 || GameSettings.HideTutorial ? null : Current();
        currentStep = step != null ? step.id : "";
        // Bảng đang mở chỉ phủ mờ màn hình, dòng nhắc lọt ra dưới bảng trông rối.
        panel.SetActive(step != null && !UIWindow.IsOpen && (!PuzzleFrame.IsOpen || step.onPuzzleBoard));
        if (step == null)
            return;

        text.text = step.text;
        if (panel.activeSelf)
            CountDown(step);
    }

    void CountDown(Step step)
    {
        if (timedStep != step.id)
        {
            timedStep = step.id;
            timedSeconds = 0;
        }
        timedSeconds += Time.deltaTime;
        shownFor = timedSeconds;
        if (step.showSeconds > 0 && timedSeconds >= step.showSeconds)
        {
            timedStep = null;
            DialogueVariables.Set(DoneVariable(step), 1);
        }
    }

    Step Current()
    {
        Step current = null;
        foreach (Step step in steps)
        {
            if (DialogueVariables.Get(DoneVariable(step)) != 0)
                continue;
            // Người chơi đã tự làm việc này trước khi tới lượt nhắc: đánh dấu xong, không hiện nữa.
            if (IsFinished(step))
            {
                DialogueVariables.Set(DoneVariable(step), 1);
                continue;
            }
            if (current == null && DialogueVariables.AllTrue(step.showWhen))
                current = step;
        }
        return current;
    }

    static bool IsFinished(Step step)
    {
        if (step.doneWhen.Count > 0 && DialogueVariables.AllTrue(step.doneWhen))
            return true;
        switch (step.doneWindow)
        {
            case Window.Inventory: return InventoryUI.instance != null && InventoryUI.instance.isOpen;
            case Window.ShiftLog: return ShiftLogUI.instance != null && ShiftLogUI.instance.isOpen;
            case Window.ClueBoard: return ClueBoardUI.instance != null && ClueBoardUI.instance.isOpen;
            default: return false;
        }
    }

    static string DoneVariable(Step step) => "tut_" + step.id;
}
