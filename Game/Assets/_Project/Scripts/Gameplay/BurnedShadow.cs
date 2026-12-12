using UnityEngine;

// Walks a loop of waypoints, pausing at each one. Touching Chau costs sanity.
public class BurnedShadow : MonoBehaviour
{
    [SerializeField] Transform[] waypoints;
    [SerializeField] float speed = 1.6f;
    [SerializeField] float pauseTime = 1.5f;
    [Tooltip("docs/01 section 4.6: meeting the Burned Shadow costs 15 sanity.")]
    [SerializeField] float sanityDamage = 15f;

    Rigidbody2D body;
    Animator animator;
    int next;
    float pauseTimer;
    Vector2 look = Vector2.right;
    float faceX = 1;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (pauseTimer > 0)
            pauseTimer -= Time.deltaTime;

        animator.SetFloat("LookX", look.x);
        animator.SetFloat("LookY", look.y);
        // Idle is drawn from the side only, so it uses the last horizontal facing.
        animator.SetFloat("FaceX", faceX);
        animator.SetFloat("Speed", pauseTimer > 0 ? 0 : speed);
    }

    void FixedUpdate()
    {
        if (pauseTimer > 0)
            return;

        Vector2 target = waypoints[next].position;
        Vector2 toTarget = target - body.position;
        if (Mathf.Abs(toTarget.x) >= Mathf.Abs(toTarget.y))
            look = new Vector2(Mathf.Sign(toTarget.x), 0);
        else
            look = new Vector2(0, Mathf.Sign(toTarget.y));
        if (look.x != 0)
            faceX = look.x;

        Vector2 position = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        body.MovePosition(position);

        if (position == target)
        {
            next = (next + 1) % waypoints.Length;
            pauseTimer = pauseTime;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        Sanity sanity = other.GetComponent<Sanity>();
        if (sanity != null)
            sanity.ChangeSanity(-sanityDamage);
    }
}
