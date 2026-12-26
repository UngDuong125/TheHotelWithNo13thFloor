using UnityEngine;

// Tỉnh táo càng thấp thì mọi âm thanh càng đục và méo. Đặt cùng object với AudioListener để lọc cả những gì nghe được.
// Object đó không được có AudioSource, vì bộ lọc sẽ dính cả vào nguồn âm ấy.
[RequireComponent(typeof(AudioLowPassFilter), typeof(AudioDistortionFilter))]
public class SanitySound : MonoBehaviour
{
    const float FullRange = 22000;

    [Range(0, 1)] [SerializeField] float startBelow = 0.6f;
    [Tooltip("Tần số cắt khi Tỉnh táo gần 0. Càng nhỏ càng đục.")]
    [SerializeField] float lowestCutoff = 900;
    [Range(0, 1)] [SerializeField] float highestDistortion = 0.35f;
    [SerializeField] float smoothTime = 0.4f;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] float strength;

    AudioLowPassFilter lowPass;
    AudioDistortionFilter distortion;
    float velocity;

    void Awake()
    {
        lowPass = GetComponent<AudioLowPassFilter>();
        distortion = GetComponent<AudioDistortionFilter>();
    }

    void Update()
    {
        float target = Mathf.InverseLerp(startBelow, 0, Sanity.instance.Ratio);
        strength = Mathf.SmoothDamp(strength, target, ref velocity, smoothTime);

        bool audible = strength > 0.001f;
        lowPass.enabled = audible;
        distortion.enabled = audible;
        // Tai nghe cao độ theo tỉ lệ, nên giảm theo lũy thừa thì mới thấy đục dần đều.
        lowPass.cutoffFrequency = FullRange * Mathf.Pow(lowestCutoff / FullRange, strength);
        distortion.distortionLevel = highestDistortion * strength;
    }
}
