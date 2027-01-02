using System.Collections.Generic;
using TMPro;
using UnityEngine;

// EV06: một ô camera trong phòng bảo vệ hiện hành lang tầng 13. Hình hiện khi HT10 bắt đầu,
// tới câu tả dòng chữ nhòe đi thì tắt.
public class CctvEvent : MonoBehaviour
{
    [Tooltip("HT10_v1, HT10_v2.")]
    [SerializeField] List<DialogueScene> scenes = new List<DialogueScene>();
    [Tooltip("Hình trên ô camera, gồm ảnh hành lang và chữ số tầng.")]
    [SerializeField] CanvasGroup picture;
    [SerializeField] TMP_Text floorText;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip staticSound;
    [Tooltip("Câu thứ mấy thì hình tắt. HT10_v1 là câu 3, dòng chữ Tầng 13 nhòe đi.")]
    [SerializeField] int vanishAtLine = 3;
    [SerializeField] float flickerSpeed = 9;
    [SerializeField] float fadeTime = 1.2f;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] bool isShown;
    [SerializeField] int line;

    DialogueRunner runner;

    void Start()
    {
        picture.alpha = 0;
        runner = DialogueRunner.instance;
        runner.Started += OnStarted;
        runner.LineShown += OnLineShown;
        runner.Finished += Hide;
    }

    void OnDestroy()
    {
        if (runner == null)
            return;
        runner.Started -= OnStarted;
        runner.LineShown -= OnLineShown;
        runner.Finished -= Hide;
    }

    void Update()
    {
        if (!isShown)
        {
            picture.alpha = Mathf.MoveTowards(picture.alpha, 0, Time.deltaTime / fadeTime);
            return;
        }
        // Giảm nhấp nháy thì hình đứng yên.
        picture.alpha = GameSettings.ReduceFlicker ? 1 : Mathf.Lerp(0.75f, 1, Mathf.PerlinNoise(Time.time * flickerSpeed, 0));
    }

    void OnStarted()
    {
        if (!scenes.Contains(runner.current))
            return;
        isShown = true;
        line = 0;
        floorText.enabled = true;
        audioSource.PlayOneShot(staticSound);
    }

    void OnLineShown(string speaker, string text)
    {
        if (isShown && ++line >= vanishAtLine)
            Hide();
    }

    void Hide()
    {
        isShown = false;
        floorText.enabled = false;
    }
}
