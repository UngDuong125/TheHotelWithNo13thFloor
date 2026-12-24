using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// While Chau talks with an NPC, a band at the foot of that NPC's portrait shows where she stands with them:
// "Thiện cảm · Hạnh   5/10" over a bar. A choice that changes it slides the bar and flashes +2 / -1 there.
// Only the NPC in the conversation is shown, so however many NPCs there are, the screen shows one meter,
// and only while talking. The partner comes from DialogueRunner.partner, or else the first NPC who speaks.
// The bar is the health bar of Ruby's Adventure: a fill inside a Mask, mask width = originalSize * value.
public class DialogueTrustMeter : MonoBehaviour
{
    public static DialogueTrustMeter instance { get; private set; }

    [SerializeField] GameObject root;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text valueText;
    [SerializeField] TMP_Text deltaText;
    [SerializeField] Image mask;
    [SerializeField] Image fill;
    [SerializeField] Color barColor = new Color32(232, 196, 122, 255);
    [SerializeField] Color gainColor = new Color32(126, 211, 135, 255);
    [SerializeField] Color lossColor = new Color32(232, 104, 92, 255);
    [SerializeField] float slideTime = 0.6f;
    [SerializeField] float flashTime = 1.6f;

    // The trust variable on show (trust_hanh), or null when no NPC trust is shown.
    public string shownVariable { get; private set; }

    DialogueRunner runner;
    float originalSize;
    Coroutine animating;

    void Awake()
    {
        instance = this;
        originalSize = mask.rectTransform.rect.width;
        DialogueVariables.Changed += OnVariableChanged;
        Hide();
    }

    void Start()
    {
        runner = DialogueRunner.instance;
        runner.Started += OnStarted;
        runner.LineShown += OnLineShown;
        runner.Finished += Hide;
    }

    void OnDestroy()
    {
        DialogueVariables.Changed -= OnVariableChanged;
        if (runner == null)
            return;
        runner.Started -= OnStarted;
        runner.LineShown -= OnLineShown;
        runner.Finished -= Hide;
    }

    void OnStarted()
    {
        Hide();
        TryShow(runner.partner);
    }

    void OnLineShown(string speaker, string text)
    {
        if (shownVariable == null)
            TryShow(speaker);
    }

    void TryShow(string speaker)
    {
        string variable = Trust.VariableOf(speaker);
        if (variable == null)
            return;
        shownVariable = variable;
        titleText.text = Trust.Title(variable);
        fill.color = barColor;
        deltaText.text = "";
        SetValue(DialogueVariables.Get(variable));
        root.SetActive(true);
    }

    void Hide()
    {
        if (animating != null)
            StopCoroutine(animating);
        animating = null;
        shownVariable = null;
        root.SetActive(false);
    }

    void OnVariableChanged(string variable, int from, int to)
    {
        if (variable != shownVariable || !root.activeSelf)
            return;
        if (animating != null)
            StopCoroutine(animating);
        animating = StartCoroutine(Animate(from, to));
    }

    IEnumerator Animate(int from, int to)
    {
        int delta = to - from;
        Color color = delta > 0 ? gainColor : lossColor;
        deltaText.text = (delta > 0 ? "+" : "") + delta;
        deltaText.color = color;
        fill.color = color;

        // Unscaled time, like the rest of the dialogue box.
        for (float t = 0; t < slideTime; t += Time.unscaledDeltaTime)
        {
            SetValue(Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, t / slideTime)));
            yield return null;
        }
        SetValue(to);

        yield return new WaitForSecondsRealtime(flashTime);
        deltaText.text = "";
        fill.color = barColor;
        animating = null;
    }

    void SetValue(float value)
    {
        mask.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, originalSize * value / Trust.Max);
        valueText.text = Mathf.RoundToInt(value) + "/" + Trust.Max;
    }

    // For tests: what the meter shows right now.
    public string shownText => root.activeSelf ? titleText.text + " " + valueText.text : "";
}
