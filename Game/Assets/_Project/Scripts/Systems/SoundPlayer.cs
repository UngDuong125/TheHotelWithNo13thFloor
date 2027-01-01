using UnityEngine;

// Phát các tiếng ngắn dùng chung: cửa, nhặt đồ, quan sát, báo manh mối... Nằm trong prefab RoomUI nên phòng nào cũng có.
// Âm lượng chung chỉnh ở AudioSource đi kèm, không phải chỉnh từng nơi gọi.
[RequireComponent(typeof(AudioSource))]
public class SoundPlayer : MonoBehaviour
{
    static SoundPlayer instance;

    [Header("Vừa phát (chỉ để xem khi Play)")]
    [SerializeField] string lastPlayed;

    AudioSource source;

    void Awake()
    {
        instance = this;
        source = GetComponent<AudioSource>();
    }

    // Tiếng nào cũng là tùy chọn trên Inspector, nên ô để trống thì im lặng chứ không báo lỗi.
    public static void Play(AudioClip clip)
    {
        if (clip == null)
            return;
        if (instance == null)
        {
            Debug.LogWarning("Scene chưa có SoundPlayer (trong prefab RoomUI) nên không phát được " + clip.name + ".");
            return;
        }
        instance.lastPlayed = clip.name;
        instance.source.PlayOneShot(clip);
    }
}
