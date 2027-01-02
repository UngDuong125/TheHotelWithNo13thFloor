using System.Collections.Generic;
using UnityEngine;

// Nhân vật tự bắt chuyện ngay khi tới lượt, kể cả khi Châu đang đứng sẵn trong phòng: nói xong với Hạnh thì khách tới quầy.
// TalkOnEnter chỉ xét một lần lúc vào phòng. Hội thoại nào và khi nào thì đặt ở Conversations của từng người,
// và mọi dòng ở đó phải là Once, nếu không thì cứ nói xong lại nói tiếp.
public class TalkWhenReady : MonoBehaviour
{
    [Tooltip("Xét từ trên xuống, ai có chuyện để nói thì người đó nói.")]
    [SerializeField] List<NonPlayerCharacter> speakers = new List<NonPlayerCharacter>();
    [Tooltip("Số giây rảnh tay trước khi có người bắt chuyện.")]
    [SerializeField] float delay = 1;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] float idleTime;

    void Update()
    {
        if (IsPlayerBusy())
        {
            idleTime = 0;
            return;
        }
        idleTime += Time.deltaTime;
        if (idleTime < delay)
            return;
        idleTime = 0;
        foreach (NonPlayerCharacter speaker in speakers)
        {
            speaker.Talk();
            if (DialogueRunner.instance.isRunning)
                return;
        }
    }

    static bool IsPlayerBusy() => Hotspot.IsBusy() || Floor13Pause.IsWindowOpen || PuzzleFrame.IsOpen || ShiftManager.IsCardShown
        || (SceneFader.instance != null && SceneFader.instance.IsLeaving);
}
