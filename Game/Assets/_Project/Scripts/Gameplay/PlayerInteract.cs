using UnityEngine;

// Like talking to an NPC in Ruby's Adventure: on the key press, look for something on the
// Interactable layer around Chau's feet. Hiding switches off everything that lets Chau be seen or touched.
public class PlayerInteract : MonoBehaviour
{
    [SerializeField] float reach = 0.6f;
    [Tooltip("Wardrobe door, played on hiding and on coming out.")]
    [SerializeField] AudioClip doorSound;

    public bool isHidden => hidingIn != null;

    GameControls controls;
    Rigidbody2D body;
    PlayerMovement movement;
    SpriteRenderer spriteRenderer;
    AudioSource audioSource;
    Collider2D feet;
    Wardrobe hidingIn;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        feet = GetComponent<Collider2D>();
        controls = new GameControls();
    }

    void OnEnable() => controls.Player.Interact.Enable();

    void OnDisable() => controls.Player.Interact.Disable();

    void Update()
    {
        if (!controls.Player.Interact.WasPressedThisFrame() || UIWindow.IsOpen || PauseMenu.IsOpen)
            return;

        // The same key advances the dialogue; while one runs, or on the frame it ended, leave it alone.
        DialogueRunner dialogue = DialogueRunner.instance;
        if (dialogue != null && (dialogue.isRunning || dialogue.changedThisFrame))
            return;

        if (isHidden)
        {
            hidingIn.Leave();
            return;
        }

        Collider2D hit = Physics2D.OverlapCircle(body.position, reach, LayerMask.GetMask("Interactable"));
        if (hit != null)
        {
            Wardrobe wardrobe = hit.GetComponent<Wardrobe>();
            if (wardrobe != null)
                wardrobe.Enter(this);

            // As in Ruby's Adventure: found an NPC in reach, so talk to it.
            NonPlayerCharacter npc = hit.GetComponent<NonPlayerCharacter>();
            if (npc != null)
                npc.Talk();
        }
    }

    public void HideIn(Wardrobe wardrobe)
    {
        hidingIn = wardrobe;
        body.velocity = Vector2.zero;
        SetVisible(false);
    }

    public void ComeOut()
    {
        hidingIn = null;
        SetVisible(true);
    }

    void SetVisible(bool visible)
    {
        audioSource.PlayOneShot(doorSound);
        movement.enabled = visible;
        spriteRenderer.enabled = visible;
        feet.enabled = visible;
    }
}
