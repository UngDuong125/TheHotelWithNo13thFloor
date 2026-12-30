using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// P03: tủ khóa phòng bảo vệ. Bấm bánh số nào thì bánh đó tăng một, kéo chốt thì so với mã.
// Mở được khóa rồi mới tới đoạn Bảo nhìn thấy (HT10_tu_p03): Châu có thể đóng tủ lại mà không lấy gì,
// nên còi M08 chưa có thì bấm vào tủ sẽ hỏi lại, không phải giải lần nữa.
public class LockerPuzzle : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] PuzzleFrame frame;
    [SerializeField] string solution = "1309";
    [Tooltip("Bốn bánh số, từ trái sang phải.")]
    [SerializeField] List<Button> wheels = new List<Button>();
    [Tooltip("Mặt số 0 đến 9, đúng thứ tự.")]
    [SerializeField] List<Sprite> faces = new List<Sprite>();
    [SerializeField] Button openButton;
    [SerializeField] Button leaveButton;
    [Tooltip("HT10_tu_p03: mở tủ hay bỏ qua, trao M08 và C06.")]
    [SerializeField] DialogueScene openedScene;

    [Header("Âm thanh")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip turnSound;
    [SerializeField] AudioClip wrongSound;
    [SerializeField] AudioClip openSound;
    [Tooltip("Số giây nghe tiếng chốt bật rồi mới đóng bảng.")]
    [SerializeField] float openDelay = 0.6f;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] string current;

    const string Done = "p03_done";

    int[] digits;
    bool opening;

    void Awake()
    {
        if (faces.Count != 10 || wheels.Count != solution.Length)
            Debug.LogWarning("P03 cần đủ 10 mặt số và số bánh bằng độ dài mã.", this);
        digits = new int[wheels.Count];
        for (int i = 0; i < wheels.Count; i++)
        {
            int index = i;
            wheels[i].onClick.AddListener(() => Turn(index));
        }
        openButton.onClick.AddListener(TryOpen);
        leaveButton.onClick.AddListener(() => panel.SetActive(false));
        Refresh();
        panel.SetActive(false);
    }

    // Hotspot tủ khóa gọi.
    public void OpenFromHotspot()
    {
        if (DialogueVariables.Get(Done) != 0)
            GiveReward();
        else
            panel.SetActive(true);
    }

    void Turn(int index)
    {
        if (opening)
            return;
        digits[index] = (digits[index] + 1) % 10;
        audioSource.PlayOneShot(turnSound);
        Refresh();
    }

    void Refresh()
    {
        current = string.Concat(digits);
        for (int i = 0; i < wheels.Count; i++)
            wheels[i].image.sprite = faces[digits[i]];
    }

    void TryOpen()
    {
        if (opening)
            return;
        if (current != solution)
        {
            audioSource.PlayOneShot(wrongSound);
            frame.RegisterFail();
            return;
        }
        StartCoroutine(OpenLocker());
    }

    IEnumerator OpenLocker()
    {
        opening = true;
        audioSource.PlayOneShot(openSound);
        yield return new WaitForSeconds(openDelay);
        opening = false;
        frame.MarkSolved();
        GiveReward();
    }

    // On Skipped của PuzzleFrame cũng gọi, để bỏ qua vẫn mở được tủ.
    public void GiveReward()
    {
        panel.SetActive(false);
        DialogueRunner.instance.StartDialogue(openedScene, "Bảo");
    }
}
