using System;
using UnityEngine;

// Bảng đang mở trên màn hình: sổ ca, bảng manh mối hoặc túi đồ. Mỗi lúc chỉ một bảng.
// Mở bảng này thì bảng kia tự đóng. DialogueRunner cũng đóng bảng khi hội thoại bắt đầu.
// Đang mở bảng thì game dừng, để ở tầng 13 Châu, Bóng Cháy và thanh Tỉnh táo đều đứng yên.
public static class UIWindow
{
    static MonoBehaviour owner;
    static Action closeOwner;

    public static bool IsOpen => owner != null;

    // Tắt domain reload thì biến static và timeScale còn giữ giá trị của lần Play trước.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        owner = null;
        closeOwner = null;
        Time.timeScale = 1;
    }

    // close là hàm tự đóng của bảng, và hàm đó phải gọi Closed.
    public static void Opened(MonoBehaviour window, Action close)
    {
        if (owner != window)
            CloseCurrent();
        owner = window;
        closeOwner = close;
        Time.timeScale = 0;
    }

    // Bảng gọi cả trong OnDestroy: đổi scene lúc bảng đang mở thì scene sau không bị đứng.
    public static void Closed(MonoBehaviour window)
    {
        if (!ReferenceEquals(owner, window))
            return;
        owner = null;
        closeOwner = null;
        Time.timeScale = 1;
    }

    public static void CloseCurrent()
    {
        if (IsOpen)
            closeOwner();
    }
}
