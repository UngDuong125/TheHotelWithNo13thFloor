using UnityEngine;

// Ghi tầng của phòng này khi vào scene. Cần cho những lần tới đây không qua thang máy:
// đầu ca mới, bị đẩy khỏi tầng 13, hoặc bấm Play thẳng scene để thử.
public class RoomFloor : MonoBehaviour
{
    [Tooltip("1 đến 12. Tầng hầm là -1.")]
    [SerializeField] int floor = 1;

    void Awake() => DialogueVariables.Set(RoomTravel.FloorVariable, floor);
}
