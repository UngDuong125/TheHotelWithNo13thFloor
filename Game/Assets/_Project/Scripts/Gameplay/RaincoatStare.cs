using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Người áo mưa đứng cuối hành lang F13-A. Để con trỏ (hoặc ngón tay) lên bóng là đang nhìn thẳng: mất Tỉnh táo mỗi giây.
// Rời ra thì thôi. Mỗi vòng bóng đứng gần thêm một chút nên càng khó tránh.
public class RaincoatStare : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Tooltip("Tỉnh táo mất mỗi giây khi nhìn thẳng, cộng thêm vào mức giảm thường.")]
    [SerializeField] float drainPerSecond = 5;
    [Tooltip("Lướt chuột ngang qua chưa tính, phải dừng lại lâu hơn số giây này.")]
    [SerializeField] float graceTime = 0.4f;
    [Tooltip("Bóng to gấp mấy lần lúc đầu, theo từng vòng.")]
    [SerializeField] List<float> scales = new List<float> { 1, 1.35f, 1.8f, 2.4f };
    [SerializeField] AudioSource staticNoise;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isLooking;
    [SerializeField] float lookTime;

    public void SetStep(int step) => transform.localScale = Vector3.one * scales[Mathf.Min(step, scales.Count - 1)];

    public void OnPointerEnter(PointerEventData pointer) => isLooking = true;

    public void OnPointerExit(PointerEventData pointer) => StopLooking();

    public void StopLooking()
    {
        isLooking = false;
        lookTime = 0;
        Apply(false);
    }

    void OnDisable() => StopLooking();

    void Update()
    {
        if (!isLooking)
            return;
        lookTime += Time.deltaTime;
        bool paused = Floor13Pause.IsWindowOpen || (DialogueRunner.instance != null && DialogueRunner.instance.isRunning);
        Apply(lookTime > graceTime && !paused);
    }

    void Apply(bool draining)
    {
        if (Sanity.instance != null)
            Sanity.instance.ExtraDrain = draining ? drainPerSecond : 0;
        if (draining && !staticNoise.isPlaying)
            staticNoise.Play();
        else if (!draining && staticNoise.isPlaying)
            staticNoise.Stop();
    }
}
