using System.Collections;
using UnityEngine;

// Vào phòng thì nhân vật tự bắt chuyện, không cần bấm. Hội thoại nào và khi nào thì đặt ở Conversations của NonPlayerCharacter:
// không dòng nào đúng điều kiện thì không có gì xảy ra. Ví dụ Tuấn trong thang máy ở ca 1.
public class TalkOnEnter : MonoBehaviour
{
    [SerializeField] NonPlayerCharacter npc;
    [Tooltip("Số giây chờ màn hình sáng hẳn rồi mới nói.")]
    [SerializeField] float delay = 1;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(delay);
        // Đang rời phòng mà bắt đầu nói thì hội thoại bị cắt ngang, trong khi biến played_ đã ghi là đã nói.
        if (SceneFader.instance != null && SceneFader.instance.IsLeaving)
            yield break;
        npc.Talk();
    }
}
