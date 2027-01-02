using UnityEngine;

// Cửa hoặc lối đi sang khu khác cùng tầng. Đặt chung object với Hotspot, nối On Use của Hotspot vào Go.
// Phòng không vẽ cửa ra thì dùng prefab RoomExit, nút đó tự gọi Go.
// Khóa cửa thì dùng Use When của Hotspot, không đặt ở đây.
public class SceneDoor : MonoBehaviour
{
    [Tooltip("Tên scene nơi đến, ví dụ L08. Scene phải có trong Build Settings.")]
    [SerializeField] string scene;
    [Tooltip("Tắt với cửa vào thang máy: thang máy tự tính phút khi tới tầng.")]
    [SerializeField] bool takesTime = true;

    [Tooltip("Không bắt buộc. Tiếng mở cửa. Lối đi không có cửa thì để trống.")]
    [SerializeField] AudioClip sound;

    public void Go()
    {
        if (RoomTravel.Go(scene, RoomTravel.Floor, takesTime ? ShiftTime.RoomChange : 0))
            SoundPlayer.Play(sound);
    }
}
