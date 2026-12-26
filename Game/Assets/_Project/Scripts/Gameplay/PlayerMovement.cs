using UnityEngine;

// Character art only has four facing directions, so diagonal input is reduced to one axis:
// the axis pressed most recently wins.
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 3f;

    const float StickDeadzone = 0.3f;

    GameControls controls;
    Rigidbody2D body;
    Animator animator;
    Vector2 heldLastFrame;
    bool preferHorizontal;
    Vector2 direction;
    Vector2 look = Vector2.down;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        controls = new GameControls();
    }

    void OnEnable() => controls.Player.Enable();

    void OnDisable() => controls.Player.Disable();

    void Update()
    {
        Vector2 raw = controls.Player.Move.ReadValue<Vector2>();
        // Chau stands still while talking, and does not turn on the spot behind an open window.
        if (UIWindow.IsOpen || (DialogueRunner.instance != null && DialogueRunner.instance.isRunning))
            raw = Vector2.zero;
        var held = new Vector2(Digital(raw.x), Digital(raw.y));

        if (held.x != 0 && heldLastFrame.x == 0) preferHorizontal = true;
        if (held.y != 0 && heldLastFrame.y == 0) preferHorizontal = false;
        heldLastFrame = held;

        bool horizontal = held.x != 0 && (held.y == 0 || preferHorizontal);
        direction = horizontal ? new Vector2(held.x, 0) : new Vector2(0, held.y);
        if (direction != Vector2.zero)
            look = direction;

        animator.SetFloat("LookX", look.x);
        animator.SetFloat("LookY", look.y);
        animator.SetFloat("Speed", direction == Vector2.zero ? 0 : speed);
    }

    void FixedUpdate()
    {
        body.MovePosition(body.position + direction * speed * Time.fixedDeltaTime);
    }

    static float Digital(float value) => Mathf.Abs(value) < StickDeadzone ? 0 : Mathf.Sign(value);
}
