using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Chạy lặp một dãy hình trên Image, dùng cho nhân vật đi lại trên ảnh phòng như Bóng Cháy.
[RequireComponent(typeof(Image))]
public class ImageFrames : MonoBehaviour
{
    [SerializeField] List<Sprite> frames = new List<Sprite>();
    [SerializeField] float framesPerSecond = 8;

    Image image;

    void Awake() => image = GetComponent<Image>();

    void Update() => image.sprite = frames[(int)(Time.time * framesPerSecond) % frames.Count];
}
