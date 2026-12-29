using UnityEngine;
using UnityEngine.EventSystems;

// Một sợi dây của P02. Đầu trái gắn cố định ở gốc, đầu tròn bên phải chạy theo con trỏ, nên dây dài ra và nghiêng theo.
// Image phải để kiểu Sliced và sprite phải có viền trái, phải: chỉ đoạn giữa giãn, đầu tròn không bị méo.
// Vị trí tính theo góc trên trái của bảng, cùng hệ với anchoredPosition của các ổ.
public class FuseWire : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Tooltip("Khoảng trong suốt từ mép trái ảnh tới đầu dây.")]
    [SerializeField] float startInset = 18;
    [Tooltip("Khoảng từ tâm đầu tròn tới mép phải ảnh.")]
    [SerializeField] float tipInset = 32;
    [Tooltip("Dây không ngắn hơn mức này, để kéo ngược về sau gốc thì dây không bị lật.")]
    [SerializeField] float minLength = 60;

    FuseBoxPuzzle puzzle;
    int index;
    RectTransform rect;
    Vector2 root;
    Vector2 homeTip;

    // Bảng gọi trong Awake của nó, vì ngay sau đó Panel bị tắt nên Awake của dây chưa chắc đã chạy.
    public void Setup(FuseBoxPuzzle owner, int wireIndex)
    {
        puzzle = owner;
        index = wireIndex;
        rect = (RectTransform)transform;
        root = rect.anchoredPosition + Vector2.right * startInset;
        homeTip = rect.anchoredPosition + Vector2.right * (rect.sizeDelta.x - tipInset);
    }

    public void SendHome() => StretchTo(homeTip);

    // Kéo dây từ gốc tới khi tâm đầu tròn nằm ở tip.
    public void StretchTo(Vector2 tip)
    {
        tip.x = Mathf.Max(tip.x, root.x + minLength);
        Vector2 along = tip - root;
        float length = along.magnitude;
        rect.sizeDelta = new Vector2(startInset + length + tipInset, rect.sizeDelta.y);
        rect.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg);
        // Pivot ở mép ảnh, lệch với đầu dây một đoạn trong suốt, nên phải bù để đầu dây đứng yên khi xoay.
        rect.anchoredPosition = root - along / length * startInset;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        puzzle.Unplug(index);
        rect.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData) => StretchTo(BoardPoint(eventData));

    public void OnEndDrag(PointerEventData eventData) => puzzle.Drop(index, BoardPoint(eventData));

    Vector2 BoardPoint(PointerEventData eventData)
    {
        var board = (RectTransform)rect.parent;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(board, eventData.position, eventData.pressEventCamera, out Vector2 local);
        return local - new Vector2(board.rect.xMin, board.rect.yMax);
    }
}
