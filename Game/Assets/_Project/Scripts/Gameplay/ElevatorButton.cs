using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One floor button. Its Button's On Click calls Press; the panel decides what happens.
// The number is TextMeshPro rather than part of the sprite, so it stays sharp at 50 px.
public class ElevatorButton : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] Sprite offSprite;
    [SerializeField] Sprite onSprite;
    [SerializeField] TMP_Text label;
    [SerializeField] Color offColor = new Color32(237, 230, 213, 255);
    [SerializeField] Color onColor = new Color32(255, 214, 110, 255);
    [Tooltip("Scene this floor leads to. Leave empty for a floor the lift never reaches.")]
    [SerializeField] string targetScene;
    [SerializeField] ElevatorPanel panel;

    public string TargetScene => targetScene;

    public void Press()
    {
        panel.Press(this);
    }

    public void SetLit(bool lit)
    {
        image.sprite = lit ? onSprite : offSprite;
        label.color = lit ? onColor : offColor;
    }
}
