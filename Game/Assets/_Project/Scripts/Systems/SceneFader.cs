using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Every scene has its own fader (no DontDestroyOnLoad): it fades in from black when the
// scene starts and fades out to black before loading the next one.
public class SceneFader : MonoBehaviour
{
    public static SceneFader instance { get; private set; }

    [SerializeField] Image cover;
    [SerializeField] float fadeTime = 0.5f;

    public bool leaving { get; private set; }

    // The prefab keeps the cover clear so the Game and Scene views are not black while editing;
    // Awake runs before the first frame is drawn, so the scene still opens on black.
    void Awake()
    {
        instance = this;
        SetAlpha(1);
    }

    void Start()
    {
        StartCoroutine(Fade(1, 0));
    }

    // Cửa và thang máy dùng hàm này: sang phòng khác tốn 2 phút của ca.
    public void FadeTo(string sceneName)
    {
        if (leaving)
            return;
        ShiftTime.Advance(ShiftTime.RoomChange, "sang " + sceneName);
        FadeWithoutTime(sceneName);
    }

    // Cho những lần đổi scene không phải Châu tự đi: vào ca mới, bị đẩy khỏi tầng 13.
    public void FadeWithoutTime(string sceneName)
    {
        if (leaving)
            return;
        leaving = true;
        StopAllCoroutines();
        StartCoroutine(FadeAndLoad(sceneName));
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        yield return Fade(cover.color.a, 1);
        SceneManager.LoadScene(sceneName);
    }

    // Unscaled time, so the fade still runs when the game is paused with Time.timeScale = 0.
    IEnumerator Fade(float from, float to)
    {
        cover.raycastTarget = true; // no clicks go through while the screen is changing
        for (float t = 0; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            SetAlpha(Mathf.Lerp(from, to, t / fadeTime));
            yield return null;
        }
        SetAlpha(to);
        cover.raycastTarget = to > 0;
    }

    // Sound fades with the picture, so music dies away instead of cutting off when the next scene loads.
    void SetAlpha(float alpha)
    {
        Color color = cover.color;
        color.a = alpha;
        cover.color = color;
        AudioListener.volume = 1 - alpha;
    }
}
