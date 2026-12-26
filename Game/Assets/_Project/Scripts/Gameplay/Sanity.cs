using UnityEngine;

// Sanity on floor 13: 0 to 100, drains slowly over time, and scares such as the Burned Shadow subtract more.
public class Sanity : MonoBehaviour
{
    [SerializeField] float maxSanity = 100f;
    [Tooltip("Points lost per second just for being on floor 13: 1 every 10 seconds.")]
    [SerializeField] float drainPerSecond = 0.1f;
    [SerializeField] float timeInvincible = 2f;
    [SerializeField] float blinkInterval = 0.1f;
    // Meant to be the lobby L01, but the demo has no L01 scene yet, so the reception L02 stands in.
    [Tooltip("Scene Chau is sent to when sanity runs out.")]
    [SerializeField] string sceneOnCollapse = "L02";
    [SerializeField] AudioClip lossSound;

    public float current { get; private set; }

    SpriteRenderer spriteRenderer;
    AudioSource audioSource;
    bool isInvincible;
    float invincibleTimer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        current = maxSanity;
    }

    void Update()
    {
        SetSanity(current - drainPerSecond * Time.deltaTime);

        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;
            if (invincibleTimer < 0)
                isInvincible = false;
        }

        Color color = spriteRenderer.color;
        color.a = isInvincible && (int)(invincibleTimer / blinkInterval) % 2 == 0 ? 0.3f : 1f;
        spriteRenderer.color = color;
    }

    public void ChangeSanity(float amount)
    {
        if (amount < 0)
        {
            if (isInvincible)
                return;
            isInvincible = true;
            invincibleTimer = timeInvincible;
            audioSource.PlayOneShot(lossSound);
        }
        SetSanity(current + amount);
    }

    void SetSanity(float value)
    {
        current = Mathf.Clamp(value, 0, maxSanity);
        SanityBar.instance.SetValue(current, maxSanity);

        // Runs every frame once sanity is 0; SceneFader ignores calls after the first.
        if (current <= 0)
            SceneFader.instance.FadeWithoutTime(sceneOnCollapse);
    }
}
