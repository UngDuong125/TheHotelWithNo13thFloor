using UnityEngine;

// Bóng Cháy ở F13-B, đi tuần qua ba góc phòng theo thời gian thật, kể cả khi Châu đang giải đố.
// Sắp tới góc nào thì nghe bước chân và thấy bóng đổ trước vài giây. Đứng trước mặt nó quá lâu thì bị chạm.
// Tránh bằng cách bước sang góc khác hoặc trốn vào tủ. Sau tiếng gõ (KnockEvent) nó đuổi theo Châu, chỉ còn cách trốn.
public class BurnedShadow : MonoBehaviour
{
    enum State { Away, Coming, Crossing, Hunting, Gone }

    [SerializeField] BallroomRoom room;
    [SerializeField] Hiding hiding;
    [SerializeField] BurnedShadowFigure figure;
    [SerializeField] BurnedShadowSteps steps;
    [Tooltip("Tỉnh táo mất mỗi lần bị chạm.")]
    [SerializeField] float damage = 15;

    [Header("Đi tuần")]
    [Tooltip("Thứ tự các góc, tính từ 0, đi hết thì quay lại từ đầu.")]
    [SerializeField] int[] route = { 0, 1, 2, 1 };
    [SerializeField] float firstDelay = 10;
    [SerializeField] float awayTime = 2.5f;
    [Tooltip("Số giây có bước chân và bóng đổ báo trước khi nó hiện ra.")]
    [SerializeField] float comingTime = 2;
    [SerializeField] float crossTime = 6;
    [Tooltip("Ở cùng góc với nó lâu hơn số giây này thì bị chạm.")]
    [SerializeField] float graceTime = 2.5f;

    [Header("Đuổi theo")]
    [Tooltip("Châu sang góc khác thì sau bấy nhiêu giây nó theo tới.")]
    [SerializeField] float followTime = 1.2f;
    [SerializeField] float huntGraceTime = 1.3f;
    [Tooltip("Phần bề ngang màn hình đi được mỗi giây.")]
    [SerializeField] float huntSpeed = 0.35f;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] State state;
    [SerializeField] int corner;
    [SerializeField] float timer;
    [SerializeField] float seenFor;

    int routeIndex = -1;
    int direction = 1;
    float x;
    float followTimer;

    bool IsHere => corner == room.Current;

    void Start()
    {
        timer = firstDelay;
        figure.Hide();
    }

    void Update()
    {
        if (state == State.Gone || BallroomRoom.IsFrozen)
            return;
        timer -= Time.deltaTime;
        switch (state)
        {
            case State.Away:
                if (timer <= 0)
                    Come();
                break;
            case State.Coming:
                figure.ShowComing(IsHere ? 1 - timer / comingTime : 0, direction);
                steps.Walk(corner + x - room.Current);
                if (timer <= 0)
                    Cross();
                break;
            case State.Crossing:
                float progress = 1 - timer / crossTime;
                x = direction > 0 ? progress : 1 - progress;
                Draw();
                Watch(graceTime);
                if (state == State.Crossing && timer <= 0)
                    Withdraw(awayTime);
                break;
            case State.Hunting:
                Chase();
                break;
        }
    }

    void Come()
    {
        routeIndex = (routeIndex + 1) % route.Length;
        corner = route[routeIndex];
        int next = route[(routeIndex + 1) % route.Length];
        direction = next > corner ? 1 : -1;
        x = direction > 0 ? 0 : 1;
        state = State.Coming;
        timer = comingTime;
        string side = IsHere ? "ngay gần đây" : corner < room.Current ? "bên trái" : "bên phải";
        SoundCaption.Show("[Tiếng bước chân, " + side + "]", comingTime);
    }

    void Cross()
    {
        state = State.Crossing;
        timer = crossTime;
        seenFor = 0;
    }

    void Draw()
    {
        figure.Show(IsHere, x, direction);
        steps.Walk(corner + x - room.Current);
    }

    void Watch(float limit)
    {
        bool isSeen = IsHere && !hiding.IsHidden && !room.IsTurning;
        seenFor = isSeen ? seenFor + Time.deltaTime : 0;
        if (seenFor < limit)
            return;
        Sanity.instance.ChangeSanity(-damage);
        figure.Lunge();
        Withdraw(awayTime);
    }

    // Biến đi, ít nhất bấy nhiêu giây sau mới đi tuần tiếp.
    public void Withdraw(float seconds)
    {
        state = State.Away;
        timer = seconds;
        seenFor = 0;
        figure.Hide();
    }

    public void Hunt(float seconds)
    {
        state = State.Hunting;
        timer = seconds;
        followTimer = 0;
        StepInto(room.Current);
    }

    void StepInto(int newCorner)
    {
        direction = newCorner >= corner ? 1 : -1;
        corner = newCorner;
        x = direction > 0 ? 0 : 1;
        seenFor = 0;
    }

    void Chase()
    {
        if (IsHere)
            followTimer = 0;
        else if ((followTimer += Time.deltaTime) >= followTime)
            StepInto(room.Current);

        // Không thấy Châu thì nó đi qua đi lại trước cửa tủ, còn thấy thì đi thẳng tới giữa màn hình.
        if (hiding.IsHidden && ((direction > 0 && x >= 0.8f) || (direction < 0 && x <= 0.2f)))
            direction = -direction;
        float target = hiding.IsHidden ? (direction > 0 ? 0.8f : 0.2f) : 0.5f;
        if (!hiding.IsHidden && Mathf.Abs(target - x) > 0.01f)
            direction = target > x ? 1 : -1;
        x = Mathf.MoveTowards(x, target, huntSpeed * Time.deltaTime);

        Draw();
        Watch(huntGraceTime);
        if (state == State.Hunting && timer <= 0)
            Withdraw(awayTime);
    }

    // P10 giải xong: tan thành tro, không quay lại nữa.
    public void Vanish()
    {
        state = State.Gone;
        figure.Dissolve();
    }
}
