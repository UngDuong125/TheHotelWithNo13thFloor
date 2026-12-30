using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// CH03: Châu đứng trước nút 13 (HT11). Chọn ấn thì thang đi luôn lên tầng 13, chọn không ấn thì Châu bước ra sảnh
// và nút tắt tới hết ca. Bấm thẳng nút 13 trên bảng cũng tính là đã chọn ấn, phần đó ở Floor13.MarkEntered.
public class Floor13Choice : MonoBehaviour
{
    const string GoEvent = "goto_F13_A";

    [Tooltip("HT11_v1, HT11_v2.")]
    [SerializeField] List<DialogueScene> choiceScenes = new List<DialogueScene>();
    [Tooltip("Tự bắt đầu HT11 khi vào cabin, điều kiện nằm ở Conversations của object này.")]
    [SerializeField] NonPlayerCharacter npc;
    [Tooltip("Số giây chờ màn hình sáng hẳn rồi mới nói.")]
    [SerializeField] float delay = 1;
    [SerializeField] ElevatorPanel panel;
    [SerializeField] ElevatorButton floor13Button;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isChoosing;
    [SerializeField] bool accepted;

    DialogueRunner runner;

    void Start()
    {
        runner = DialogueRunner.instance;
        runner.Started += OnStarted;
        runner.GameEvent += OnGameEvent;
        runner.Finished += OnFinished;
        StartCoroutine(AskOnEnter());
    }

    // Không dùng TalkOnEnter: người chơi đã bấm một tầng rồi thì hỏi thêm chỉ làm thang đứng lại giữa đường.
    IEnumerator AskOnEnter()
    {
        yield return new WaitForSeconds(delay);
        if (!panel.IsTravelling && !SceneFader.instance.IsLeaving)
            npc.Talk();
    }

    void OnDestroy()
    {
        if (runner == null)
            return;
        runner.Started -= OnStarted;
        runner.GameEvent -= OnGameEvent;
        runner.Finished -= OnFinished;
    }

    void OnStarted()
    {
        isChoosing = choiceScenes.Contains(runner.current);
        accepted = false;
    }

    void OnGameEvent(string gameEvent)
    {
        if (isChoosing && gameEvent == GoEvent)
            accepted = true;
    }

    void OnFinished()
    {
        if (!isChoosing)
            return;
        isChoosing = false;
        if (accepted)
        {
            panel.Arrive(floor13Button);
            return;
        }
        Floor13.RefuseTonight();
        RoomTravel.Go(RoomTravel.Lobby, RoomTravel.LobbyFloor, 0);
    }
}
