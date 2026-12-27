using UnityEngine;
using UnityEngine.UI;

// Ảnh nền phòng. Màn hình dài hơn ảnh (điện thoại) thì phủ kín, cắt bớt trên dưới.
// Màn hình vuông hơn (máy tính bảng 4:3) thì thu vừa bề ngang, vì nhiều cửa nằm sát mép trái phải, cắt đi là không bấm được.
[ExecuteAlways]
[RequireComponent(typeof(AspectRatioFitter))]
public class RoomBackground : MonoBehaviour
{
    AspectRatioFitter fitter;

    void Update()
    {
        if (fitter == null)
            fitter = GetComponent<AspectRatioFitter>();
        Rect screen = ((RectTransform)transform.parent).rect;
        if (screen.height <= 0)
            return;
        AspectRatioFitter.AspectMode mode = screen.width / screen.height >= fitter.aspectRatio
            ? AspectRatioFitter.AspectMode.EnvelopeParent
            : AspectRatioFitter.AspectMode.FitInParent;
        if (fitter.aspectMode != mode)
            fitter.aspectMode = mode;
    }
}
