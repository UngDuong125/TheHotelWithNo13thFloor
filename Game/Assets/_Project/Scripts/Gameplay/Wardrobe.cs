using UnityEngine;

// A wardrobe Chau can hide in. One with burn marks is a trap: hiding in it costs sanity
// and Chau is thrown out.
public class Wardrobe : MonoBehaviour
{
    [SerializeField] Sprite cleanSprite;
    [SerializeField] Sprite scorchedSprite;
    [SerializeField] float caughtDamage = 15f;
    [Tooltip("Rises from the wardrobe while it is scorched.")]
    [SerializeField] ParticleSystem smoke;

    public bool isScorched { get; private set; }

    SpriteRenderer spriteRenderer;
    PlayerInteract occupant;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetScorched(bool scorched)
    {
        isScorched = scorched;
        spriteRenderer.sprite = scorched ? scorchedSprite : cleanSprite;

        // Stop() only ends emission, so smoke already in the air fades out instead of vanishing.
        if (scorched)
            smoke.Play();
        else
            smoke.Stop();
    }

    public void Enter(PlayerInteract chau)
    {
        if (isScorched)
        {
            Catch(chau);
            return;
        }
        occupant = chau;
        chau.HideIn(this);
    }

    public void Leave()
    {
        if (occupant == null)
            return;
        occupant.ComeOut();
        occupant = null;
    }

    // Called when the hunt starts: staying in a wardrobe that turned scorched gets Chau caught.
    public void ThrowOutIfScorched()
    {
        if (!isScorched || occupant == null)
            return;
        PlayerInteract chau = occupant;
        Leave();
        Catch(chau);
    }

    void Catch(PlayerInteract chau)
    {
        Sanity sanity = chau.GetComponent<Sanity>();
        if (sanity != null)
            sanity.ChangeSanity(-caughtDamage);
    }
}
