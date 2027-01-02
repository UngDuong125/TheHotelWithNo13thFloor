using UnityEngine;

// Tỉnh táo trên tầng 13, từ 0 đến 100, mỗi lần lên bắt đầu lại từ 100, trừ khi tải bản lưu. Giảm dần theo thời gian thật,
// nhưng đứng yên khi đang hội thoại, hoặc khi mở túi đồ, sổ ca, bảng manh mối (Floor13Pause dừng cả tầng).
// Giải câu đố thì vẫn giảm.
// Về 0: bị đẩy về sảnh, mất thêm 60 phút so với tự ra, đồ đã nhặt vẫn giữ. Riêng tầng 13 thật ở ca 5 thì dẫn tới kết thúc E1.
public class Sanity : MonoBehaviour
{
    public static Sanity instance { get; private set; }

    const int CollapseMinutes = 60;

    [SerializeField] float maxSanity = 100f;

    [Header("Giảm")]
    [Tooltip("Số điểm mất mỗi giây chỉ vì đứng trên tầng 13. 0,1 là 1 điểm mỗi 10 giây.")]
    [SerializeField] float drainPerSecond = 0.1f;
    [Tooltip("Chỉ bật ở F13_D: giảm nhanh gấp 1,5 và về 0 thì ra kết thúc E1.")]
    [SerializeField] bool isTrueFloor13;
    [Tooltip("Cả phòng là chỗ tối, đèn pin mới có tác dụng.")]
    [SerializeField] bool isDark = true;
    [Tooltip("Có đèn pin I03 ở chỗ tối: tốc độ giảm nhân với số này.")]
    [SerializeField] float flashlightFactor = 0.7f;
    [Tooltip("Có đèn pin tốt hơn ông Bảo đưa ở ca 5.")]
    [SerializeField] float upgradedFlashlightFactor = 0.6f;

    [Header("Hồi")]
    [SerializeField] float keepsakeGain = 10f;

    [Header("Bị đánh trúng")]
    [SerializeField] float timeInvincible = 2f;
    [SerializeField] float blinkInterval = 0.1f;
    [SerializeField] AudioClip lossSound;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] float currentSanity;
    [SerializeField] float drainNow;
    [SerializeField] bool isPaused;

    public float current => currentSanity;
    public float Ratio => currentSanity / maxSanity;

    // Mức giảm cộng thêm mỗi giây khi đang bị thứ gì đó bào mòn, ví dụ nhìn thẳng người áo mưa. Đèn pin không giúp được.
    public float ExtraDrain { get; set; }

    SpriteRenderer spriteRenderer;
    AudioSource audioSource;
    bool isInvincible;
    float invincibleTimer;
    bool collapsed;

    void Awake()
    {
        instance = this;
        float loaded = SaveSystem.TakeLoadedSanity();
        currentSanity = loaded > 0 ? loaded : maxSanity;
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable() => Inventory.Added += OnItemAdded;

    void OnDisable() => Inventory.Added -= OnItemAdded;

    void Update()
    {
        isPaused = IsTalking();
        drainNow = isPaused ? 0 : DrainRate();
        SetSanity(currentSanity - drainNow * Time.deltaTime);

        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;
            if (invincibleTimer < 0)
                isInvincible = false;
        }

        // Hành lang F13-A nhìn bằng mắt Châu, không có hình Châu để nhấp nháy.
        if (spriteRenderer != null)
            Blink();
    }

    void Blink()
    {
        Color color = spriteRenderer.color;
        if (!isInvincible)
            color.a = 1f;
        else if (GameSettings.ReduceFlicker)
            color.a = 0.6f;
        else
            color.a = (int)(invincibleTimer / blinkInterval) % 2 == 0 ? 0.3f : 1f;
        spriteRenderer.color = color;
    }

    float DrainRate()
    {
        float rate = drainPerSecond;
        if (isTrueFloor13)
            rate *= 1.5f;
        if (isDark && DialogueVariables.Get("flashlight_upgraded") != 0)
            rate *= upgradedFlashlightFactor;
        else if (isDark && Inventory.Has("I03"))
            rate *= flashlightFactor;
        return rate + ExtraDrain;
    }

    static bool IsTalking() => DialogueRunner.instance != null && DialogueRunner.instance.isRunning;

    // Số âm là bị đánh trúng: có tiếng, nhấp nháy, rồi vài giây không mất thêm.
    public void ChangeSanity(float amount)
    {
        if (amount < 0)
        {
            if (isInvincible || IsTalking())
                return;
            isInvincible = true;
            invincibleTimer = timeInvincible;
            audioSource.PlayOneShot(lossSound);
        }
        SetSanity(currentSanity + amount);
    }

    // Chọn sai trong câu đố: có tiếng nhưng không được vài giây miễn mất như khi bị đánh trúng,
    // để không ai bấm sai liền tay mà chỉ mất một lần.
    public void Penalize(float amount)
    {
        audioSource.PlayOneShot(lossSound);
        SetSanity(currentSanity - amount);
    }

    // Mặt dây chuyền I02 cũng nằm trong hộp di vật nhưng là đồ của Châu, không phải di vật nạn nhân.
    void OnItemAdded(string id)
    {
        if (id.StartsWith("M"))
            ChangeSanity(keepsakeGain);
    }

    void SetSanity(float value)
    {
        // Đã gục thì đèn ấm hay nhạc hộp không kéo lại được trong lúc màn hình đang tối.
        if (collapsed)
            return;
        currentSanity = Mathf.Clamp(value, 0, maxSanity);
        SanityBar.instance.SetValue(currentSanity, maxSanity);
        if (currentSanity <= 0)
            Collapse();
    }

    void Collapse()
    {
        // Đang rời tầng 13 rồi thì coi như thoát kịp.
        if (SceneFader.instance.IsLeaving)
            return;
        collapsed = true;
        if (isTrueFloor13)
        {
            // Phần xét kết thúc đọc biến này để ra E1.
            DialogueVariables.Set("sanity_zero_d", 1);
            return;
        }

        // Chạy thẳng scene tầng 13 để thử thì night còn là 0.
        int night = Mathf.Max(1, DialogueVariables.Get("night"));
        DialogueVariables.Set("thrown_out_" + night, 1);
        RoomTravel.Go(RoomTravel.Lobby, RoomTravel.LobbyFloor, Floor13.MinutesToExit + CollapseMinutes);
    }
}
