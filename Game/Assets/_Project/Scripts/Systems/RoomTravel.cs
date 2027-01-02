using UnityEngine;
using UnityEngine.SceneManagement;

// Đi từ khu này sang khu khác của khách sạn: ghi tầng đang đứng, tính phút, mờ màn hình rồi tải scene.
// Tầng nằm ở biến floor để lưu game lưu được, và để scene hành lang dùng chung biết mình là tầng mấy.
public static class RoomTravel
{
    public const string FloorVariable = "floor";
    // Không dùng 0 cho tầng hầm vì biến chưa đặt cũng là 0.
    public const int Basement = -1;

    // 1 khi Châu xuống hầm bằng cửa sập trong kho lạnh: nút rời hầm đưa về đó thay vì ra thang máy.
    public const string ByHatch = "basement_by_hatch";

    const string LobbyScene = "L01";
    const string ColdRoomScene = "L06";
    const string BasementScene = "L15";
    const string ElevatorScene = "Elevator";
    const string ReceptionScene = "L02";
    public const int LobbyFloor = 1;

    // Nơi mở đầu mỗi ca và nơi Châu bị đưa về từ tầng 13. Sảnh chưa có trong Build Settings thì dùng tạm quầy lễ tân.
    public static string Lobby => Application.CanStreamedLevelBeLoaded(LobbyScene) ? LobbyScene : ReceptionScene;

    public static int Floor => DialogueVariables.Get(FloorVariable);

    // Trả về false khi không đi được, để thang máy mở lại các nút.
    public static bool Go(string scene, int floor, int minutes)
    {
        SceneFader fader = SceneFader.instance;
        if (fader == null)
        {
            Debug.LogWarning("Scene này chưa có SceneFader nên không sang được " + scene + ".");
            return false;
        }
        // Đang mờ màn hình mà bấm tiếp thì không tính phút thêm lần nữa.
        if (fader.IsLeaving)
            return false;
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogWarning("Chưa có scene " + scene + " trong Build Settings.");
            NoticeUI.Show("Khu này chưa mở.");
            return false;
        }
        string from = SceneManager.GetActiveScene().name;
        if (scene == BasementScene && (from == ColdRoomScene || from == ElevatorScene))
            DialogueVariables.Set(ByHatch, from == ColdRoomScene ? 1 : 0);
        DialogueVariables.Set(FloorVariable, floor);
        if (minutes > 0)
            ShiftTime.Advance(minutes, "sang " + scene);
        fader.FadeTo(scene);
        return true;
    }
}
