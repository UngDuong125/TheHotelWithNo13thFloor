using System.Collections.Generic;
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
    [Tooltip("Tầng ghi vào biến floor khi tới nơi. Tầng hầm là -1.")]
    [SerializeField] int floor;
    [Tooltip("Chưa đúng thì nút chỉ rung và hiện câu báo khóa.")]
    [SerializeField] List<DialogueCondition> openWhen = new List<DialogueCondition>();
    [SerializeField] string lockedLine;
    [SerializeField] ElevatorPanel panel;

    public string TargetScene => targetScene;
    public int Floor => floor;
    public string LockedLine => lockedLine;
    public bool IsLocked => string.IsNullOrEmpty(targetScene) || !DialogueVariables.AllTrue(openWhen);

    public void Press()
    {
        panel.Press(this);
    }

    // Nút 13: mỗi lần lên là một biến thể khác nhau.
    public void SetTarget(string scene) => targetScene = scene;

    public void SetLit(bool lit)
    {
        image.sprite = lit ? onSprite : offSprite;
        label.color = lit ? onColor : offColor;
    }
}
