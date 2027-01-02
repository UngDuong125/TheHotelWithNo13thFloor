using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Khung hướng dẫn: mỗi lúc chỉ hiện một dòng nhắc ngắn, ví dụ "Nhấn I để mở túi đồ".
// Các bước nằm trong Inspector, theo thứ tự. Hiện bước đầu tiên chưa xong mà điều kiện hiện đã đúng.
// Một bước xong khi điều kiện xong đúng, hoặc khi người chơi bấm đúng phím của bước đó.
// Bước đã xong ghi vào biến tut_<id> = 1, nên lưu game và vào lại không nhắc lại.
public class TutorialHints : MonoBehaviour
{
    [Serializable]
    public class Step
    {
        [Tooltip("Tên ngắn, không dấu, dùng làm biến tut_<id>. Ví dụ open_bag.")]
        public string id;
        [TextArea] public string text;
        [Tooltip("Để trống là hiện ngay khi tới lượt.")]
        public List<DialogueCondition> showWhen = new List<DialogueCondition>();
        [Tooltip("Xong khi mọi điều kiện đúng. Để trống nếu bước xong bằng phím.")]
        public List<DialogueCondition> doneWhen = new List<DialogueCondition>();
        [Tooltip("Bấm phím này lúc bước đang hiện thì bước xong. None nếu không dùng.")]
        public Key doneKey = Key.None;
    }

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text text;
    [SerializeField] List<Step> steps = new List<Step>();

    [Header("Đang hiện (chỉ để xem khi Play)")]
    [SerializeField] string currentStep;

    void Awake()
    {
        foreach (Step step in steps)
        {
            if (string.IsNullOrEmpty(step.id))
                Debug.LogWarning("Có bước hướng dẫn chưa đặt id, bước này sẽ không bao giờ được đánh dấu xong.", this);
            else if (step.doneWhen.Count == 0 && step.doneKey == Key.None)
                Debug.LogWarning("Bước hướng dẫn " + step.id + " không có điều kiện xong lẫn phím, sẽ hiện mãi.", this);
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
        panel.SetActive(step != null);
        if (step == null)
            return;

        text.text = step.text;
        if (IsFinished(step))
            DialogueVariables.Set(DoneVariable(step), 1);
    }

    Step Current()
    {
        foreach (Step step in steps)
        {
            if (DialogueVariables.Get(DoneVariable(step)) != 0)
                continue;
            // Người chơi đã tự làm việc này trước khi tới lượt nhắc: đánh dấu xong, không hiện nữa.
            if (step.doneWhen.Count > 0 && DialogueVariables.AllTrue(step.doneWhen))
            {
                DialogueVariables.Set(DoneVariable(step), 1);
                continue;
            }
            if (DialogueVariables.AllTrue(step.showWhen))
                return step;
        }
        return null;
    }

    static bool IsFinished(Step step)
    {
        if (step.doneWhen.Count > 0 && DialogueVariables.AllTrue(step.doneWhen))
            return true;
        Keyboard keyboard = Keyboard.current;
        return step.doneKey != Key.None && keyboard != null && keyboard[step.doneKey].wasPressedThisFrame;
    }

    static string DoneVariable(Step step) => "tut_" + step.id;
}
