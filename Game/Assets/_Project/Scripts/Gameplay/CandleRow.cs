using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Hình và tiếng của dãy nến P10: cháy hay tắt, nốt nhạc kèm quầng sáng. Luật giải nằm ở CandlePuzzle.
public class CandleRow : MonoBehaviour
{
    [Tooltip("Nến 1 đến 5, từ trái sang phải.")]
    [SerializeField] List<Button> candles = new List<Button>();
    [Tooltip("Quầng sáng của từng nến, bật khi nốt đó vang lên.")]
    [SerializeField] List<GameObject> glows = new List<GameObject>();
    [Tooltip("Nốt 1 đến 5.")]
    [SerializeField] List<AudioClip> notes = new List<AudioClip>();
    [SerializeField] Sprite litSprite;
    [SerializeField] Sprite unlitSprite;
    [SerializeField] float noteGap = 0.7f;
    [SerializeField] float glowTime = 0.5f;

    public int Count => candles.Count;
    public float NoteGap => noteGap;

    // Số thứ tự nến bắt đầu từ 0.
    public event Action<int> Pressed;

    void Awake()
    {
        if (glows.Count != candles.Count || notes.Count != candles.Count)
            Debug.LogWarning("Mỗi cây nến P10 cần một quầng sáng và một nốt.", this);
        for (int i = 0; i < candles.Count; i++)
        {
            int index = i;
            candles[i].onClick.AddListener(() => Pressed?.Invoke(index));
        }
    }

    public void Show(List<bool> lit, bool all)
    {
        for (int i = 0; i < candles.Count; i++)
        {
            candles[i].image.sprite = all || lit[i] ? litSprite : unlitSprite;
            glows[i].SetActive(false);
        }
    }

    public void ShowAll(bool burning)
    {
        foreach (Button candle in candles)
            candle.image.sprite = burning ? litSprite : unlitSprite;
    }

    public IEnumerator Ring(int index)
    {
        SoundPlayer.Play(notes[index]);
        glows[index].SetActive(true);
        yield return new WaitForSeconds(glowTime);
        glows[index].SetActive(false);
    }

    // Chạy trên CandlePuzzle, để nó ngắt được giai điệu khi Châu bước đi chỗ khác.
    public IEnumerator PlayMelody(MonoBehaviour runner, List<int> order)
    {
        yield return new WaitForSeconds(noteGap);
        foreach (int number in order)
        {
            runner.StartCoroutine(Ring(number - 1));
            yield return new WaitForSeconds(noteGap);
        }
    }
}
