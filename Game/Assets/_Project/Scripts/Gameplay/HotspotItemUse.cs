using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// Một món đồ dùng được lên một hotspot bằng cách kéo từ túi vào. Điền trên Inspector của Hotspot.
[Serializable]
public class HotspotItemUse
{
    [Tooltip("Mã vật, ví dụ I04.")]
    public string itemId;
    [Tooltip("Không bắt buộc. Chưa đúng thì có vật cũng chưa dùng được. Vật cộng tin tưởng thì đặt điều kiện ở đây, để không kéo đi kéo lại mà cộng mãi.")]
    public List<DialogueCondition> when = new List<DialogueCondition>();
    [Tooltip("Câu hiện khi có vật nhưng chưa tới lúc dùng.")]
    [TextArea] public string notYetLine;
    [Tooltip("Câu nhắc khi người chơi bấm vào hotspot đang khóa mà trong túi đã có vật này.")]
    [TextArea] public string hintLine;

    [Header("Khi dùng đúng")]
    [Tooltip("Dùng xong thì mất vật.")]
    public bool consume;
    [TextArea] public string line;
    [Tooltip("Không bắt buộc. Ví dụ tiếng tra chìa.")]
    public AudioClip sound;
    [Tooltip("Ví dụ open_L08 set 1 để mở khóa cửa.")]
    public List<DialogueEffect> effects = new List<DialogueEffect>();
    public UnityEvent onUse = new UnityEvent();

    public bool IsReady => DialogueVariables.AllTrue(when);

    public void Use()
    {
        SoundPlayer.Play(sound);
        if (consume)
            Inventory.Remove(itemId);
        foreach (DialogueEffect effect in effects)
            DialogueVariables.Apply(effect);
        if (!string.IsNullOrEmpty(line))
            NoticeUI.Show(line);
        onUse.Invoke();
    }
}
