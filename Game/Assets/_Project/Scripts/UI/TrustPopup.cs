using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// For trust changes that the dialogue box does not show (outside a conversation, or an NPC who is not in it,
// e.g. telling Hanh about Tuan): a small panel in the top-right corner reads
// "Thiện cảm · Hạnh  +2" and its 0-10 bar slides from the old value to the new one, then fades out.
// The bar works like the health bar in Ruby's Adventure: the fill sits inside a Mask and the mask's width
// is set to originalSize * value. Changes that come in a row are shown one after another.
public class TrustPopup : MonoBehaviour
{
    public static TrustPopup instance { get; private set; }

    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text deltaText;
    [SerializeField] TMP_Text valueText;
    [SerializeField] Image mask;
    [SerializeField] Image fill;
    [SerializeField] Color gainColor = new Color32(126, 211, 135, 255);
    [SerializeField] Color lossColor = new Color32(232, 104, 92, 255);
    [SerializeField] float slideTime = 0.6f;
    [SerializeField] float holdTime = 1.8f;
    [SerializeField] float fadeTime = 0.35f;

    struct Change
    {
        public string variable;
        public int from;
        public int to;
    }

    readonly Queue<Change> pending = new Queue<Change>();
    float originalSize;
    Coroutine showing;

    // Text of the last change shown, for tests and for a change log later.
    public string lastShown { get; private set; }

    void Awake()
    {
        instance = this;
        originalSize = mask.rectTransform.rect.width;
        group.alpha = 0;
        DialogueVariables.Changed += OnVariableChanged;
    }

    void OnDestroy()
    {
        DialogueVariables.Changed -= OnVariableChanged;
    }

    void OnVariableChanged(string variable, int from, int to)
    {
        if (!Trust.IsTrust(variable))
            return;
        // The NPC in the conversation shows the change under their portrait already.
        if (DialogueTrustMeter.instance != null && DialogueTrustMeter.instance.shownVariable == variable)
            return;
        pending.Enqueue(new Change { variable = variable, from = from, to = to });
        if (showing == null)
            showing = StartCoroutine(ShowPending());
    }

    IEnumerator ShowPending()
    {
        while (pending.Count > 0)
        {
            Change change = pending.Dequeue();
            int delta = change.to - change.from;
            Color color = delta > 0 ? gainColor : lossColor;

            titleText.text = Trust.Title(change.variable);
            deltaText.text = (delta > 0 ? "+" : "") + delta;
            deltaText.color = color;
            fill.color = color;
            lastShown = titleText.text + " " + deltaText.text;
            SetValue(change.from);
            group.alpha = 1;

            // Unscaled time: the popup still plays if a menu pauses the game.
            for (float t = 0; t < slideTime; t += Time.unscaledDeltaTime)
            {
                SetValue(Mathf.Lerp(change.from, change.to, Mathf.SmoothStep(0, 1, t / slideTime)));
                yield return null;
            }
            SetValue(change.to);

            yield return new WaitForSecondsRealtime(holdTime);

            for (float t = 0; t < fadeTime; t += Time.unscaledDeltaTime)
            {
                group.alpha = 1 - t / fadeTime;
                yield return null;
            }
            group.alpha = 0;
        }
        showing = null;
    }

    void SetValue(float value)
    {
        mask.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, originalSize * value / Trust.Max);
        valueText.text = Mathf.RoundToInt(value) + "/" + Trust.Max;
    }
}
