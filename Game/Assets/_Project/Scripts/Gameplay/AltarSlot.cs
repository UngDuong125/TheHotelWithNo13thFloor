using System;
using UnityEngine;
using UnityEngine.UI;

// Một ô trên bàn thờ tầng 13 thật. Chỉ nhận đúng di vật của người có tên khắc trên biển.
// Đặt đúng thì nhớ ở biến altar_<mã di vật>, còn item_<mã di vật> giữ nguyên:
// phần xét kết thúc còn đọc sổ sách M03, và lấy lại vào túi thì được cộng Tỉnh táo thêm lần nữa.
[RequireComponent(typeof(Hotspot))]
public class AltarSlot : MonoBehaviour
{
    [Tooltip("Mã di vật của người có tên trên ô này, ví dụ M01.")]
    [SerializeField] string keepsakeId;
    [Tooltip("Hình di vật nằm trong ô và quầng sáng, bật khi đã đặt đúng.")]
    [SerializeField] GameObject placedView;

    public string KeepsakeId => keepsakeId;
    public bool IsFilled => IsPlaced(keepsakeId);

    public event Action<AltarSlot> Pressed;
    // Thả một món từ khay hoặc từ túi vào ô. Trả về false khi món đó không phải di vật.
    public Func<AltarSlot, string, bool> Dropped;

    public static string VariableOf(string id) => "altar_" + id;

    public static bool IsPlaced(string id) => DialogueVariables.Get(VariableOf(id)) != 0;

    void Awake()
    {
        GetComponent<Hotspot>().TakesItem = id => Dropped != null && Dropped(this, id);
        Refresh();
    }

    // On Use của hotspot gọi.
    public void Press() => Pressed?.Invoke(this);

    public void Fill()
    {
        DialogueVariables.Set(VariableOf(keepsakeId), 1);
        Refresh();
    }

    void Refresh() => placedView.SetActive(IsFilled);
}
