using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Hỏi lại khi ký sổ mà ca này còn dịp lên tầng 13. Hộp đứng yên chờ người chơi chọn, không tự tắt.
// Tính là một bảng như sổ ca: Esc là ở lại, đang hỏi thì ca không tự hết.
public class ShiftEndConfirm : MonoBehaviour
{
    [SerializeField] ConfirmBox box;
    [SerializeField] string leaveLabel = "Về luôn";
    [SerializeField] string stayLabel = "Ở lại";

    public void Ask(string question, Action leave)
    {
        UIWindow.Opened(this, box.Close);
        box.Show(question, leaveLabel, leave, stayLabel);
    }

    void Update()
    {
        if (!box.isOpen)
        {
            UIWindow.Closed(this);
            return;
        }
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            box.Close();
    }

    void OnDestroy() => UIWindow.Closed(this);
}
