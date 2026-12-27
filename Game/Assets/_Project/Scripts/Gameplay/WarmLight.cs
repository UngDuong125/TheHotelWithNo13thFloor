using UnityEngine;

// Điểm an toàn: đứng trong vùng sáng ấm thì Tỉnh táo hồi dần. Collider 2D của object phải là trigger.
public class WarmLight : MonoBehaviour
{
    [Tooltip("Số điểm hồi mỗi giây.")]
    [SerializeField] float gainPerSecond = 2f;

    // Chạy theo nhịp FixedUpdate. Rigidbody2D của Châu phải để Never Sleep, nếu không đứng yên sẽ ngừng hồi.
    void OnTriggerStay2D(Collider2D other)
    {
        Sanity sanity = other.GetComponent<Sanity>();
        if (sanity != null)
            sanity.ChangeSanity(gainPerSecond * Time.fixedDeltaTime);
    }
}
