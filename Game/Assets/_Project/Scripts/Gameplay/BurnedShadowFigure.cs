using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Hình của Bóng Cháy trên ảnh phòng: đi ngang phía sau bàn, bóng đổ báo trước, lao tới khi chạm, tan đi khi P10 xong.
// Lúc nào hiện và hiện ở đâu do BurnedShadow quyết.
public class BurnedShadowFigure : MonoBehaviour
{
    [Tooltip("Hình vẽ nhìn sang phải, đi sang trái thì lật lại.")]
    [SerializeField] Image body;
    [Tooltip("Mảng tối tràn vào từ mép trái màn hình, từ bên phải thì lật lại.")]
    [SerializeField] Image castShadow;
    [Range(0, 1)] [SerializeField] float castShadowAlpha = 0.9f;
    [Tooltip("Vị trí ngang lúc ở ngoài mép trái và mép phải, tính theo bề ngang ảnh phòng.")]
    [SerializeField] Vector2 edges = new Vector2(-0.15f, 1.15f);

    [Header("Khi chạm")]
    [SerializeField] float lungeTime = 0.45f;
    [SerializeField] float lungeScale = 2.4f;

    [Header("Khi tan")]
    [SerializeField] float dissolveTime = 2;
    [Tooltip("Chỗ đứng lúc tan, tính theo bề ngang ảnh phòng.")]
    [SerializeField] float dissolveX = 0.72f;

    bool isPlaying;
    float comingAmount;

    public void Hide() => Show(false, 0, 1);

    public void Show(bool visible, float x, int direction)
    {
        if (isPlaying)
            return;
        body.gameObject.SetActive(visible);
        Place(Mathf.Lerp(edges.x, edges.y, x), direction);
        // Bóng đổ nhạt dần sau khi nó đã hiện ra.
        SetCastShadow(visible ? Mathf.MoveTowards(comingAmount, 0, Time.deltaTime) : 0, direction);
    }

    public void ShowComing(float amount, int direction)
    {
        if (isPlaying)
            return;
        body.gameObject.SetActive(false);
        SetCastShadow(amount, direction);
    }

    public void Lunge() => StartCoroutine(Play(lungeTime, lungeScale));

    public void Dissolve()
    {
        StopAllCoroutines();
        isPlaying = false;
        Show(true, Mathf.InverseLerp(edges.x, edges.y, dissolveX), -1);
        StartCoroutine(Play(dissolveTime, 1.15f));
    }

    // To dần và mờ dần rồi biến mất.
    IEnumerator Play(float seconds, float endScale)
    {
        isPlaying = true;
        SetCastShadow(0, 1);
        Vector3 start = body.rectTransform.localScale;
        Color color = body.color;
        for (float t = 0; t < seconds; t += Time.deltaTime)
        {
            float progress = t / seconds;
            body.rectTransform.localScale = start * Mathf.Lerp(1, endScale, progress);
            body.color = new Color(color.r, color.g, color.b, color.a * (1 - progress * progress));
            yield return null;
        }
        body.rectTransform.localScale = start;
        body.color = color;
        isPlaying = false;
        Hide();
    }

    void Place(float anchorX, int direction)
    {
        RectTransform rect = body.rectTransform;
        rect.anchorMin = new Vector2(anchorX, rect.anchorMin.y);
        rect.anchorMax = new Vector2(anchorX, rect.anchorMax.y);
        rect.localScale = new Vector3(direction, 1, 1);
    }

    void SetCastShadow(float amount, int direction)
    {
        comingAmount = amount;
        castShadow.enabled = amount > 0;
        castShadow.color = new Color(0, 0, 0, amount * castShadowAlpha);
        castShadow.rectTransform.localScale = new Vector3(direction, 1, 1);
    }
}
