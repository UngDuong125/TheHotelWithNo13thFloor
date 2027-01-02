using UnityEngine;

// Tiếng bước chân của Bóng Cháy: lệch trái hay phải theo phía nó đang đứng, càng xa càng nhỏ.
[RequireComponent(typeof(AudioSource))]
public class BurnedShadowSteps : MonoBehaviour
{
    [SerializeField] AudioClip stepClip;
    [Tooltip("Số giây giữa hai bước.")]
    [SerializeField] float interval = 0.6f;
    [Tooltip("Độ to khi nó ở góc xa nhất, còn đứng ngay trước mặt là 1.")]
    [Range(0, 1)] [SerializeField] float farVolume = 0.2f;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] int stepCount;

    AudioSource audioSource;
    float nextStep;

    void Awake() => audioSource = GetComponent<AudioSource>();

    // Gọi mỗi khung hình khi nó đang bước. offset tính bằng số góc phòng từ giữa màn hình: âm là bên trái.
    public void Walk(float offset)
    {
        float side = offset - 0.5f;
        audioSource.panStereo = Mathf.Clamp(side, -1, 1);
        if (Time.time < nextStep)
            return;
        nextStep = Time.time + interval;
        stepCount++;
        audioSource.PlayOneShot(stepClip, Mathf.Lerp(1, farVolume, Mathf.Abs(side) / 2));
    }
}
