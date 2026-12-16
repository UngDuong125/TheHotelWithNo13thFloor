using UnityEngine;

// docs/04 P10: a knock warns that the Burned Shadow is coming, and the player must hide.
// Each knock scorches one wardrobe at random, then after a few seconds the hunt begins.
public class KnockEvent : MonoBehaviour
{
    [SerializeField] Wardrobe[] wardrobes;
    [SerializeField] BurnedShadow shadow;
    [SerializeField] PlayerInteract chau;
    [SerializeField] AudioClip knockClip;
    [SerializeField] float minInterval = 30f;
    [SerializeField] float maxInterval = 45f;
    [Tooltip("Seconds between the knock and the hunt: the time Chau has to hide.")]
    [SerializeField] float warningTime = 4f;
    [SerializeField] float huntTime = 8f;

    AudioSource audioSource;
    float timer;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        timer = Random.Range(minInterval, maxInterval);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Knock();
            timer = Random.Range(minInterval, maxInterval) + warningTime + huntTime;
        }
    }

    public void Knock()
    {
        audioSource.PlayOneShot(knockClip);

        int scorched = Random.Range(0, wardrobes.Length);
        for (int i = 0; i < wardrobes.Length; i++)
            wardrobes[i].SetScorched(i == scorched);

        CancelInvoke(nameof(StartHunt));
        Invoke(nameof(StartHunt), warningTime);
    }

    void StartHunt()
    {
        foreach (Wardrobe wardrobe in wardrobes)
            wardrobe.ThrowOutIfScorched();
        shadow.Hunt(chau, huntTime);
    }
}
