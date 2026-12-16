using UnityEngine;

// Walks a loop of waypoints, pausing at each one. Touching Chau costs sanity.
// After a knock (KnockEvent) it hunts Chau for a while, then goes back to its loop.
public class BurnedShadow : MonoBehaviour
{
    [SerializeField] Transform[] waypoints;
    [SerializeField] float speed = 1.6f;
    [SerializeField] float pauseTime = 1.5f;
    [Tooltip("docs/01 section 4.6: meeting the Burned Shadow costs 15 sanity.")]
    [SerializeField] float sanityDamage = 15f;
    [Tooltip("Slower than Chau (3) so she can still reach a wardrobe.")]
    [SerializeField] float huntSpeed = 2.4f;

    Rigidbody2D body;
    Animator animator;
    int next;
    float pauseTimer;
    float huntTimer;
    PlayerInteract prey;
    float currentSpeed;
    Vector2 look = Vector2.right;
    float faceX = 1;

    bool isHunting => huntTimer > 0;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    public void Hunt(PlayerInteract target, float duration)
    {
        prey = target;
        huntTimer = duration;
        pauseTimer = 0;
    }

    void Update()
    {
        if (pauseTimer > 0)
            pauseTimer -= Time.deltaTime;
        if (huntTimer > 0)
            huntTimer -= Time.deltaTime;

        animator.SetFloat("LookX", look.x);
        animator.SetFloat("LookY", look.y);
        // Idle is drawn from the side only, so it uses the last horizontal facing.
        animator.SetFloat("FaceX", faceX);
        animator.SetFloat("Speed", currentSpeed);
    }

    void FixedUpdate()
    {
        if (isHunting)
        {
            // Chau in a wardrobe cannot be seen: wait where it is until the hunt runs out.
            if (prey.isHidden)
                currentSpeed = 0;
            else
                MoveTo(prey.transform.position, huntSpeed);
            return;
        }

        if (pauseTimer > 0)
        {
            currentSpeed = 0;
            return;
        }

        Vector2 target = waypoints[next].position;
        if (MoveTo(target, speed))
        {
            next = (next + 1) % waypoints.Length;
            pauseTimer = pauseTime;
        }
    }

    // Moves straight at the target, passing through furniture (the body is kinematic).
    // Returns true on arrival.
    bool MoveTo(Vector2 target, float moveSpeed)
    {
        Vector2 toTarget = target - body.position;
        if (Mathf.Abs(toTarget.x) >= Mathf.Abs(toTarget.y))
            look = new Vector2(Mathf.Sign(toTarget.x), 0);
        else
            look = new Vector2(0, Mathf.Sign(toTarget.y));
        if (look.x != 0)
            faceX = look.x;

        Vector2 position = Vector2.MoveTowards(body.position, target, moveSpeed * Time.fixedDeltaTime);
        body.MovePosition(position);
        currentSpeed = moveSpeed;
        return position == target;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        Sanity sanity = other.GetComponent<Sanity>();
        if (sanity == null)
            return;
        sanity.ChangeSanity(-sanityDamage);
        huntTimer = 0;
    }
}
