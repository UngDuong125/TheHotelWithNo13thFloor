using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// P13: đặt di vật vào đúng ô mang tên chủ của nó. Số món đặt đúng nằm ở altar_score, từ 0 đến 12.
// Đặt sai thì di vật trở về khay và mất Tỉnh táo, để không dò lần lượt từng ô được.
// Thiếu di vật vẫn đi tiếp được: ô thứ mười ba (ThirteenthSlot) không chờ đủ 12 món.
public class Altar : MonoBehaviour
{
    [Serializable]
    public class PlacedLine
    {
        [Tooltip("Mã di vật, ví dụ M10.")]
        public string itemId;
        public DialogueScene scene;
    }

    const string Score = "altar_score";

    [SerializeField] List<AltarSlot> slots = new List<AltarSlot>();
    [SerializeField] KeepsakeTray tray;
    [SerializeField] PuzzleFrame frame;
    [Tooltip("Nút Gợi ý cạnh nút Quan sát, cũng là Hint Button của Puzzle Frame.")]
    [SerializeField] GameObject hintIcon;
    [Tooltip("Nút Gợi ý và dòng gợi ý. Hết di vật thì ẩn, vì gợi ý nào cũng nói về việc đặt di vật.")]
    [SerializeField] List<HideGroupWhileTalking> hintGroups = new List<HideGroupWhileTalking>();
    [SerializeField] TrueFloorEnding ending;
    [Tooltip("Hội thoại lúc vừa vào phòng. Nói xong mới bật phần gợi ý.")]
    [SerializeField] DialogueScene opening;
    [Tooltip("Lời riêng khi đặt đúng. Di vật không có trong danh sách thì chỉ có tiếng và ánh sáng.")]
    [SerializeField] List<PlacedLine> lines = new List<PlacedLine>();
    [Tooltip("Sáng lên ở ô thứ mười ba khi không còn gì để đặt, chỉ cho người chơi chỗ tiếp theo.")]
    [SerializeField] GameObject thirteenthGlow;

    [Header("Khi bấm ô mà chưa chọn di vật")]
    [TextArea] [SerializeField] string nothingSelectedLine = "Chọn một di vật ở khay dưới trước.";

    [Header("Khi sai")]
    [SerializeField] float sanityPenalty = 10;
    [TextArea] [SerializeField] string wrongLine = "Không phải của người này. Có gì đó lạnh buốt lướt qua tay Châu.";

    [Header("Âm thanh")]
    [SerializeField] AudioClip placeSound;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] int placed;

    void Awake()
    {
        foreach (AltarSlot slot in slots)
        {
            slot.Pressed += PlaceSelected;
            slot.Dropped = Place;
        }
    }

    // Bảng câu đố đang bật thì game không tự lưu, nên chờ lần lưu lúc vừa vào tầng xong mới bật.
    IEnumerator Start()
    {
        placed = CountPlaced();
        ShowNextStep();
        frame.gameObject.SetActive(false);
        hintIcon.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        while (DialogueVariables.Get(NonPlayerCharacter.PlayedVariable(opening)) == 0 || DialogueRunner.instance.isRunning)
            yield return null;
        frame.gameObject.SetActive(true);
        hintIcon.SetActive(true);
    }

    void PlaceSelected(AltarSlot slot)
    {
        if (tray.IsEmpty || ending.IsEnding)
            return;
        if (tray.SelectedId == null)
            NoticeUI.Show(nothingSelectedLine);
        else
            Place(slot, tray.SelectedId);
    }

    bool Place(AltarSlot slot, string id)
    {
        if (!tray.Holds(id))
            return false;
        if (ending.IsEnding || slot.IsFilled)
            return true;
        if (slot.KeepsakeId != id)
        {
            frame.RegisterFail();
            NoticeUI.Show(wrongLine);
            Sanity.instance.Penalize(sanityPenalty);
            return true;
        }
        slot.Fill();
        placed = CountPlaced();
        DialogueVariables.Set(Score, placed);
        SoundPlayer.Play(placeSound);
        ShowNextStep();
        PlacedLine line = lines.Find(l => l.itemId == id);
        if (line != null)
            DialogueRunner.instance.StartDialogue(line.scene);
        return true;
    }

    int CountPlaced()
    {
        int count = 0;
        foreach (AltarSlot slot in slots)
            if (slot.IsFilled)
                count++;
        return count;
    }

    void ShowNextStep()
    {
        thirteenthGlow.SetActive(tray.IsEmpty);
        foreach (HideGroupWhileTalking group in hintGroups)
            group.KeepHidden = tray.IsEmpty;
    }
}
