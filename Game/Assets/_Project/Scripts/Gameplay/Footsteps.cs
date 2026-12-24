using UnityEngine;

// Plays a step sound at a steady pace while the body is really moving. Movement is read from
// the Rigidbody2D, not from input, so walking into a wall or hiding in a wardrobe makes no sound.
public class Footsteps : MonoBehaviour
{
    [Tooltip("Played in turn, one per step.")]
    [SerializeField] AudioClip[] steps;
    [Tooltip("Seconds between two steps.")]
    [SerializeField] float interval = 0.3f;

    Rigidbody2D body;
    AudioSource audioSource;
    Vector2 lastPosition;
    float timer;
    int stepCount;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        lastPosition = body.position;
    }

    void FixedUpdate()
    {
        bool moving = (body.position - lastPosition).sqrMagnitude > 0.00001f;
        lastPosition = body.position;

        if (!moving)
        {
            timer = 0; // the first step sounds as soon as walking starts
            return;
        }

        timer -= Time.fixedDeltaTime;
        if (timer <= 0)
        {
            audioSource.PlayOneShot(steps[stepCount % steps.Length]);
            stepCount++;
            timer = interval;
        }
    }
}
