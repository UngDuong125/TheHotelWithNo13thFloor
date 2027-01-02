using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// P05: kéo ba mảnh ảnh xé vào khung. Ghép xong thì Châu so mặt dây chuyền với ảnh (HT14_v1_p05, trao C12 và C13),
// và ba mảnh rời ra khỏi túi vì đã thành một tấm ảnh.
public class TornPhotoPuzzle : MonoBehaviour
{
    const string Done = "p05_done";

    [SerializeField] GameObject panel;
    [SerializeField] PuzzleFrame frame;
    [SerializeField] List<PhotoPiece> pieces = new List<PhotoPiece>();
    [SerializeField] List<string> pieceItems = new List<string> { "I13", "I14", "I15" };
    [SerializeField] Button leaveButton;
    [SerializeField] DialogueScene solvedScene;
    [SerializeField] AudioClip snapSound;
    [SerializeField] AudioClip wrongSound;
    [Tooltip("Số giây ngắm tấm ảnh đã ghép trước khi Châu nói.")]
    [SerializeField] float solvedDelay = 1;

    void Awake()
    {
        foreach (PhotoPiece piece in pieces)
            piece.Dropped += OnDropped;
        leaveButton.onClick.AddListener(() => panel.SetActive(false));
        panel.SetActive(false);
    }

    // Hotspot trên quầy gọi.
    public void OpenFromHotspot()
    {
        if (DialogueVariables.Get(Done) == 0)
            panel.SetActive(true);
    }

    void OnDropped(bool placed)
    {
        SoundPlayer.Play(placed ? snapSound : wrongSound);
        if (!placed)
            frame.RegisterFail();
        else if (pieces.TrueForAll(p => p.IsPlaced))
            StartCoroutine(Finish());
    }

    IEnumerator Finish()
    {
        yield return new WaitForSeconds(solvedDelay);
        if (DialogueVariables.Get(Done) != 0)
            yield break;
        frame.MarkSolved();
        GiveReward();
    }

    // On Skipped của PuzzleFrame cũng gọi.
    public void GiveReward()
    {
        panel.SetActive(false);
        foreach (string item in pieceItems)
            Inventory.Remove(item);
        DialogueRunner.instance.StartDialogue(solvedScene);
    }
}
