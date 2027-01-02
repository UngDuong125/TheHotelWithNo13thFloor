using UnityEngine;

// Một chi tiết trên tường hành lang F13-A: biển số phòng, bảng lối thoát hiểm, tranh.
// Có hai hình chồng lên nhau, mỗi lúc chỉ hiện một.
public class CorridorDetail : MonoBehaviour
{
    [SerializeField] GameObject normal;
    [Tooltip("Hình khi hành lang đã đổi chi tiết này.")]
    [SerializeField] GameObject changed;
    [Tooltip("Viền sáng của gợi ý cấp 3.")]
    [SerializeField] GameObject glow;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isChanged;

    public bool IsChanged => isChanged;

    public void Show(bool change)
    {
        isChanged = change;
        if (normal != null)
            normal.SetActive(!change);
        if (changed != null)
            changed.SetActive(change);
        SetGlow(false);
    }

    public void SetGlow(bool lit) => glow.SetActive(lit);
}
