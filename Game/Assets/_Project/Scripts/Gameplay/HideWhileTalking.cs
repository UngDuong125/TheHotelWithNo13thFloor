using UnityEngine;
using UnityEngine.UI;

// Ẩn hình nhân vật đứng trong phòng khi hộp thoại mở, vì hộp thoại đã có chân dung của người đó.
// Tắt Image chứ không tắt object, để Hotspot vẫn bật tắt object theo điều kiện của nó.
[RequireComponent(typeof(Image))]
public class HideWhileTalking : MonoBehaviour
{
    Image image;

    void Awake() => image = GetComponent<Image>();

    void Update() => image.enabled = DialogueRunner.instance == null || !DialogueRunner.instance.isRunning;
}
