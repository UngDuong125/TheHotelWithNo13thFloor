using UnityEngine;

// Tiếng gõ ở F13-B: một chiếc tủ hóa cháy xém, vài giây sau Bóng Cháy đuổi theo Châu cho tới khi bỏ cuộc.
// Tiếng gõ phát ra từ chính chiếc tủ cháy, nên nghe bên nào thì phải trốn vào tủ bên kia.
[RequireComponent(typeof(AudioSource))]
public class KnockEvent : MonoBehaviour
{
    enum State { Quiet, Warning, Hunting }

    [SerializeField] BallroomRoom room;
    [SerializeField] Hiding hiding;
    [SerializeField] BurnedShadow shadow;
    [SerializeField] AudioClip knockClip;
    [Tooltip("Lần gõ đầu tới sớm, để ai giải đố nhanh vẫn gặp.")]
    [SerializeField] float firstKnock = 20;
    [SerializeField] float minInterval = 30;
    [SerializeField] float maxInterval = 45;
    [Tooltip("Số giây từ tiếng gõ tới lúc bị đuổi, đủ để đi từ góc xa nhất tới tủ còn lại.")]
    [SerializeField] float warningTime = 6.5f;
    [SerializeField] float huntTime = 7;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] State state;
    [SerializeField] float timer;

    AudioSource audioSource;
    HidingPlace scorched;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        timer = firstKnock;
    }

    void OnEnable() => room.Turned += ShowCaption;

    void OnDisable() => room.Turned -= ShowCaption;

    void Update()
    {
        if (BallroomRoom.IsFrozen)
            return;
        timer -= Time.deltaTime;
        if (timer > 0)
            return;
        switch (state)
        {
            case State.Quiet: Knock(); break;
            case State.Warning: StartHunt(); break;
            case State.Hunting: Rest(); break;
        }
    }

    void Knock()
    {
        state = State.Warning;
        timer = warningTime;
        scorched = hiding.ScorchOne();
        audioSource.panStereo = Mathf.Clamp(SideOfScorched, -1, 1);
        audioSource.PlayOneShot(knockClip);
        ShowCaption();
        // Nhường đường cho Châu chạy tới tủ.
        shadow.Withdraw(warningTime + huntTime);
    }

    int SideOfScorched => scorched.Corner - room.Current;

    // Bước sang góc khác thì phải nói lại, không thì chữ "tủ này" trỏ nhầm sang chiếc tủ an toàn.
    void ShowCaption()
    {
        if (state != State.Warning)
            return;
        int side = SideOfScorched;
        string where = side == 0 ? "ngay trong tủ này" : side < 0 ? "trong tủ bên trái" : "trong tủ bên phải";
        SoundCaption.Show("[Tiếng gõ " + where + "]\nMau trốn vào chiếc tủ còn lại.", timer);
    }

    void StartHunt()
    {
        state = State.Hunting;
        timer = huntTime;
        // Bị lôi ra khỏi tủ là đã mất Tỉnh táo rồi, không đuổi đánh thêm lần nữa.
        if (!hiding.ThrowOutIfScorched())
            shadow.Hunt(huntTime);
    }

    void Rest()
    {
        state = State.Quiet;
        timer = Random.Range(minInterval, maxInterval);
        hiding.ClearScorch();
    }

    // P10 đã giải xong, từ giờ không còn tiếng gõ.
    public void StopForGood()
    {
        hiding.ClearScorch();
        if (state == State.Warning)
            SoundCaption.Show("", 0);
        gameObject.SetActive(false);
    }
}
