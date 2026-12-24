using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The fill sits inside a Mask; shrinking the mask's width reveals less of the fill.
public class SanityBar : MonoBehaviour
{
    public static SanityBar instance { get; private set; }

    [SerializeField] Image mask;
    [SerializeField] TMP_Text valueText;

    float originalSize;

    void Awake()
    {
        instance = this;
        originalSize = mask.rectTransform.rect.width;
    }

    public void SetValue(float current, float max)
    {
        mask.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, originalSize * current / max);
        // Rounded up so slow drain does not show 99 right away and a hit from full reads as 85.
        valueText.text = $"{Mathf.CeilToInt(current)}/{max}";
    }
}
