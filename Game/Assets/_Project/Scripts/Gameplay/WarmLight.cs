using UnityEngine;

// Đứng trong ánh nến thì Tỉnh táo hồi dần. Object bật là đang có ánh nến: nó nằm trong góc có bàn nến,
// và CandlePuzzle chỉ bật khi cả năm cây đang cháy.
public class WarmLight : MonoBehaviour
{
    [Tooltip("Số điểm hồi mỗi giây.")]
    [SerializeField] float gainPerSecond = 0.5f;

    void Update()
    {
        if (!BallroomRoom.IsFrozen)
            Sanity.instance.ChangeSanity(gainPerSecond * Time.deltaTime);
    }
}
