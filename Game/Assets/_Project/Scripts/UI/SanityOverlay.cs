using UnityEngine;
using UnityEngine.UI;

// Viền tối và nhiễu hình khi Tỉnh táo thấp. Hình do shader Hotel/SanityOverlay vẽ, script chỉ đưa độ mạnh vào.
[RequireComponent(typeof(RawImage))]
public class SanityOverlay : MonoBehaviour
{
    static readonly int StrengthId = Shader.PropertyToID("_Strength");
    static readonly int NoiseAmountId = Shader.PropertyToID("_NoiseAmount");

    [Tooltip("Tỉnh táo dưới mức này (0 đến 1) thì bắt đầu thấy hiệu ứng.")]
    [Range(0, 1)] [SerializeField] float startBelow = 0.6f;
    [Tooltip("Số giây để hiệu ứng đuổi kịp mức mới, tránh giật hình khi bị đánh trúng.")]
    [SerializeField] float smoothTime = 0.4f;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] float strength;

    RawImage image;
    Material material;
    float velocity;
    float noiseAmount;

    void Awake()
    {
        image = GetComponent<RawImage>();
        // Bản sao riêng, để chơi thử không sửa vào file material trong project.
        material = new Material(image.material);
        image.material = material;
        material.SetFloat(StrengthId, 0);
        noiseAmount = material.GetFloat(NoiseAmountId);
    }

    void OnDestroy() => Destroy(material);

    void Update()
    {
        float target = Mathf.InverseLerp(startBelow, 0, Sanity.instance.Ratio);
        strength = Mathf.SmoothDamp(strength, target, ref velocity, smoothTime);
        material.SetFloat(StrengthId, strength);
        // Giảm nhấp nháy thì bỏ nhiễu, chỉ còn viền tối.
        material.SetFloat(NoiseAmountId, GameSettings.ReduceFlicker ? 0 : noiseAmount);
        image.enabled = strength > 0.001f;
    }
}
