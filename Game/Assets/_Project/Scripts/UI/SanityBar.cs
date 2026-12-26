using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Ô trạng thái của Châu trên tầng 13: chân dung, thanh Tỉnh táo và con số còn lại.
// Phần màu nằm trong một Mask, thu hẹp Mask thì thanh vơi đi.
public class SanityBar : MonoBehaviour
{
    public static SanityBar instance { get; private set; }

    [SerializeField] Image mask;
    [SerializeField] TMP_Text valueText;
    [SerializeField] Image portrait;
    [Tooltip("Màu nhân vào chân dung khi Tỉnh táo gần 0.")]
    [SerializeField] Color lowPortraitColor = new Color(0.25f, 0.27f, 0.32f);
    [Tooltip("Tỉnh táo dưới mức này (0 đến 1) thì chân dung bắt đầu tối.")]
    [Range(0, 1)] [SerializeField] float dimBelow = 0.6f;

    float originalSize;

    void Awake()
    {
        instance = this;
        originalSize = mask.rectTransform.rect.width;
    }

    public void SetValue(float current, float max)
    {
        float ratio = current / max;
        mask.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, originalSize * ratio);
        // Làm tròn lên để vừa vào không hiện 99 ngay, và bị chạm từ mức đầy thì ra đúng 85.
        valueText.text = $"{Mathf.CeilToInt(current)}/{max}";
        portrait.color = Color.Lerp(lowPortraitColor, Color.white, ratio / dimBelow);
    }
}
