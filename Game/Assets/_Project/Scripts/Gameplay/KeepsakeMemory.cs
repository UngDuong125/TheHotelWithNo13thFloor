using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// HT32: nhặt được di vật thì Châu nghe một đoạn hồi ức ngắn của chủ nhân. Mỗi di vật có hai bản, chọn ngẫu nhiên một.
// Di vật nhận giữa hội thoại thì chờ nói xong, và chờ thông báo nhận đồ tắt rồi mới phát.
public class KeepsakeMemory : MonoBehaviour
{
    [Serializable]
    public class Entry
    {
        [Tooltip("Mã di vật, ví dụ M04.")]
        public string itemId;
        [Tooltip("Không bắt buộc. Nhạc hộp M01 chỉ phát khi lấy ở tầng 13 (p10_done), vì lời ông Bảo lúc trả nó đã có đoạn hồi ức.")]
        public List<DialogueCondition> when = new List<DialogueCondition>();
        public List<DialogueScene> scenes = new List<DialogueScene>();
    }

    [SerializeField] List<Entry> entries = new List<Entry>();
    [Tooltip("Số giây chờ thông báo nhận đồ.")]
    [SerializeField] float delay = 2;

    void OnEnable() => Inventory.Added += OnItemAdded;

    void OnDisable() => Inventory.Added -= OnItemAdded;

    void OnItemAdded(string id)
    {
        Entry entry = entries.Find(e => e.itemId == id && DialogueVariables.AllTrue(e.when));
        if (entry != null && entry.scenes.Count > 0)
            StartCoroutine(Play(entry.scenes[UnityEngine.Random.Range(0, entry.scenes.Count)]));
    }

    IEnumerator Play(DialogueScene scene)
    {
        while (Hotspot.IsBusy())
            yield return null;
        yield return new WaitForSeconds(delay);
        // Người chơi có thể đã mở bảng hay bắt đầu nói chuyện khác trong lúc chờ.
        while (Hotspot.IsBusy() || UIWindow.IsOpen || (SceneFader.instance != null && SceneFader.instance.IsLeaving))
            yield return null;
        DialogueRunner.instance.StartDialogue(scene);
    }
}
