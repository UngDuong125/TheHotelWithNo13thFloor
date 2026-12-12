using UnityEngine;
using UnityEngine.SceneManagement;

// Sanity on floor 13 (docs/01 section 4.6): 0 to 100, drains over time, events subtract more.
public class Sanity : MonoBehaviour
{
    [SerializeField] float maxSanity = 100f;
    [Tooltip("Points lost per second just for being on floor 13: 1 every 10 seconds.")]
    [SerializeField] float drainPerSecond = 0.1f;
    [SerializeField] float timeInvincible = 2f;
    [SerializeField] float blinkInterval = 0.1f;

    public float current { get; private set; }

    SpriteRenderer spriteRenderer;
    bool isInvincible;
    float invincibleTimer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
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
        }
        SetSanity(current + amount);
    }

    void SetSanity(float value)
    {
        current = Mathf.Clamp(value, 0, maxSanity);
        SanityBar.instance.SetValue(current, maxSanity);

        // Temporary until scene transitions exist: docs/03 sends the player back to the lobby instead.
        if (current <= 0)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
