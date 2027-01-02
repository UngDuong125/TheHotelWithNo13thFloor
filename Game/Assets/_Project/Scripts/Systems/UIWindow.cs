using System;
using UnityEngine;

// Bảng đang mở trên màn hình: sổ ca, bảng manh mối, túi đồ, ảnh manh mối, hộp hỏi ký sổ. Mỗi lúc chỉ một bảng.
// Mở bảng này thì bảng kia tự đóng. DialogueRunner cũng đóng bảng khi hội thoại bắt đầu.
// Việc dừng tầng 13 khi mở bảng do Floor13Pause lo, ở đây không đụng tới timeScale.
public static class UIWindow
{
    static MonoBehaviour owner;
    static Action closeOwner;

    public static bool IsOpen => owner != null;

    // Tắt domain reload thì biến static còn giữ giá trị của lần Play trước.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        owner = null;
        closeOwner = null;
    }

    // close là hàm tự đóng của bảng, và hàm đó phải gọi Closed.
    public static void Opened(MonoBehaviour window, Action close)
    {
        if (owner != window)
            CloseCurrent();
        // Kéo từ khay bàn thờ thì không có bảng nào để đóng, nên phải bỏ kéo ở đây.
        if (ItemDrag.instance != null && ItemDrag.instance.IsDragging)
            ItemDrag.instance.Cancel();
        owner = window;
        closeOwner = close;
    }

    // Bảng gọi cả trong OnDestroy, để đổi scene lúc bảng đang mở thì không còn giữ bảng đã bị gỡ.
    public static void Closed(MonoBehaviour window)
    {
        if (!ReferenceEquals(owner, window))
            return;
        owner = null;
        closeOwner = null;
    }

    public static void CloseCurrent()
    {
        if (IsOpen)
            closeOwner();
    }
}
