using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Một mảnh ảnh xé của P05. Kéo được tới khi vào đúng chỗ thì khóa lại.
[RequireComponent(typeof(Image))]
public class PhotoPiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Tooltip("Vị trí đúng, góc trên trái tính theo bảng 1920 x 1080.")]
    [SerializeField] Vector2 home;
    [SerializeField] float snapDistance = 70;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isPlaced;

    public bool IsPlaced => isPlaced;

    // true là khớp, false là thả sai chỗ.
    public event Action<bool> Dropped;

    RectTransform rect;
    Canvas canvas;

    void Awake()
    {
        rect = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>();
        // Mảnh ảnh chồng mép lên nhau: chỉ phần có hình mới bắt được chuột.
        GetComponent<Image>().alphaHitTestMinimumThreshold = 0.5f;
    }

    public void OnBeginDrag(PointerEventData pointer) => transform.SetAsLastSibling();

    public void OnDrag(PointerEventData pointer)
    {
        if (isPlaced)
            return;
        rect.anchoredPosition += pointer.delta / (canvas.scaleFactor * rect.parent.localScale.x);
    }

    public void OnEndDrag(PointerEventData pointer)
    {
        if (isPlaced)
            return;
        isPlaced = Vector2.Distance(rect.anchoredPosition, home) <= snapDistance;
        if (isPlaced)
        {
            rect.anchoredPosition = home;
            transform.SetAsFirstSibling();
        }
        Dropped?.Invoke(isPlaced);
    }
}
