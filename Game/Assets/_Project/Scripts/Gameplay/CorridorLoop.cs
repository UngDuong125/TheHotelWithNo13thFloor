using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// P09, hành lang vô tận F13-A. Lượt đầu là hành lang nguyên vẹn để người chơi nhớ mặt.
// Mỗi vòng sau đổi thêm đúng một chi tiết so với vòng trước, thứ đã đổi thì giữ nguyên,
// nên bấm lại thứ đã đổi từ trước vẫn là sai. Đúng ba vòng liên tiếp thì hành lang dừng lặp.
// Sai thì mất Tỉnh táo và quay về hành lang nguyên vẹn.
public class CorridorLoop : MonoBehaviour
{
    [Serializable]
    public class Round
    {
        [Tooltip("Vòng này đổi một trong các chi tiết đây, chọn ngẫu nhiên.")]
        public List<CorridorDetail> candidates = new List<CorridorDetail>();
    }

    [SerializeField] List<CorridorDetail> details = new List<CorridorDetail>();
    [SerializeField] List<Round> rounds = new List<Round>();
    [Tooltip("Mỗi lần chọn sai mất bấy nhiêu Tỉnh táo.")]
    [SerializeField] float wrongPenalty = 10;

    [Header("Câu đố")]
    [Tooltip("Chỉ bật khi đang tìm: lúc nó bật thì game coi là đang giải đố và không tự lưu.")]
    [SerializeField] GameObject hintPanel;
    [SerializeField] PuzzleFrame frame;
    [Tooltip("Biểu tượng Gợi ý cạnh nút Quan sát, cũng là Hint Button của Puzzle Frame. Hiện suốt lúc hành lang còn lặp.")]
    [SerializeField] Button hintIcon;
    [SerializeField] TMP_Text hintIconLabel;
    [SerializeField] RaincoatStare figure;
    [Tooltip("Những điểm bấm được khi hành lang còn lặp.")]
    [SerializeField] GameObject loopHotspots;
    [Tooltip("Những điểm bấm được khi hành lang đã dừng: tấm ảnh, hốc tường, thang máy, và tiếng đàn.")]
    [SerializeField] GameObject endHotspots;
    [Tooltip("Hình cuối hành lang có thang máy, chỉ hiện khi hành lang đã dừng. Phải nằm dưới các chi tiết, kẻo che bảng chỉ dẫn.")]
    [SerializeField] GameObject endView;
    [Tooltip("Chi tiết còn giữ hình đã đổi khi hành lang dừng: tấm ảnh che hốc tường.")]
    [SerializeField] CorridorDetail lastPhoto;
    [Tooltip("Hốc tường sau tấm ảnh.")]
    [SerializeField] GameObject niche;
    [Tooltip("Gỡ tấm ảnh xuống thì hotspot của nó mang giá trị 2.")]
    [SerializeField] string photoTakenVariable = "hs_F13A_photo";

    [Header("Bước đi")]
    [SerializeField] RectTransform view;
    [SerializeField] CanvasGroup darkness;
    [SerializeField] float walkTime = 1.1f;
    [Tooltip("Ảnh phóng to bao nhiêu khi bước tới, trước khi tối hẳn.")]
    [SerializeField] float walkZoom = 1.25f;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] steps;

    [Header("Lời")]
    [TextArea] [SerializeField] string sameLine = "Giống hệt tầng mười hai.";
    [Tooltip("Bấm Gợi ý ở lượt đầu, lúc chưa có gì thay đổi.")]
    [TextArea] [SerializeField] string nothingYetLine = "Chưa có gì khác. Nhớ kỹ hành lang này rồi đi tiếp.";
    [TextArea] [SerializeField] string lookLine = "Hình như có gì đó vừa đổi.";
    [TextArea] [SerializeField] string wrongLine = "Không phải. Hành lang lại dài ra từ đầu.";
    [TextArea] [SerializeField] string solvedLine = "Bóng áo mưa không còn ở đó. Có tiếng đàn vọng ra từ sau bức tường.";

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] int round;
    [SerializeField] CorridorDetail answer;
    [SerializeField] bool isWalking;

    void Start()
    {
        darkness.alpha = 0;
        hintIcon.onClick.AddListener(OnHintIcon);
        if (frame.IsDone)
            ShowEnd();
        else
            ShowIntact();
    }

    void Update()
    {
        if (answer != null && DialogueVariables.Get("p09_hint3_used") != 0)
            answer.SetGlow(true);
        // Gỡ ảnh ra rồi thì để lộ hốc tường, kể cả khi vừa tải bản lưu.
        if (endHotspots.activeSelf && !niche.activeSelf && DialogueVariables.Get(photoTakenVariable) == 2)
        {
            lastPhoto.Show(false);
            niche.SetActive(true);
        }
    }

    void ShowIntact()
    {
        round = 0;
        answer = null;
        foreach (CorridorDetail detail in details)
            detail.Show(false);
        loopHotspots.SetActive(true);
        endHotspots.SetActive(false);
        endView.SetActive(false);
        niche.SetActive(false);
        hintPanel.SetActive(false);
        // Bảng gợi ý đang tắt nên nút có thể còn kẹt ở số giây chờ cũ.
        hintIcon.gameObject.SetActive(true);
        hintIcon.interactable = true;
        hintIconLabel.text = "Gợi ý";
        figure.SetStep(0);
    }

    // Các vòng sau thì Puzzle Frame tự nghe nút này và đưa gợi ý.
    void OnHintIcon()
    {
        if (round == 0 && !isWalking)
            NoticeUI.Show(nothingYetLine);
    }

    void ShowNextRound()
    {
        round++;
        List<CorridorDetail> candidates = rounds[round - 1].candidates;
        if (answer != null)
            answer.SetGlow(false);
        answer = candidates[UnityEngine.Random.Range(0, candidates.Count)];
        answer.Show(true);
        hintPanel.SetActive(true);
        figure.SetStep(round);
    }

    void ShowEnd()
    {
        answer = null;
        foreach (CorridorDetail detail in details)
            detail.Show(detail == lastPhoto);
        loopHotspots.SetActive(false);
        endHotspots.SetActive(true);
        endView.SetActive(true);
        hintPanel.SetActive(false);
        hintIcon.gameObject.SetActive(false);
        figure.gameObject.SetActive(false);
    }

    // Hotspot tấm thảm: đi tiếp chỉ có nghĩa ở lượt đầu, các vòng sau phải chỉ ra chi tiết đã đổi.
    public void WalkOn()
    {
        if (isWalking)
            return;
        if (round == 0)
            StartCoroutine(Walk(ShowNextRound));
        else
            NoticeUI.Show(lookLine);
    }

    // Hotspot của từng chi tiết gọi, kéo chính CorridorDetail đó vào tham số.
    public void Choose(CorridorDetail detail)
    {
        if (isWalking)
            return;
        if (round == 0)
        {
            NoticeUI.Show(sameLine);
            return;
        }
        if (detail != answer)
        {
            frame.RegisterFail();
            Sanity.instance.Penalize(wrongPenalty);
            NoticeUI.Show(wrongLine);
            StartCoroutine(Walk(ShowIntact));
            return;
        }
        StartCoroutine(Walk(round < rounds.Count ? ShowNextRound : (Action)Solve));
    }

    void Solve()
    {
        frame.MarkSolved();
        ShowEnd();
        NoticeUI.Show(solvedLine);
    }

    // Đổi hình lúc màn hình tối hẳn, để không ai thấy chi tiết biến đổi ngay trước mắt.
    IEnumerator Walk(Action arrive)
    {
        isWalking = true;
        figure.StopLooking();
        for (float t = 0; t < walkTime; t += Time.deltaTime)
        {
            float progress = t / walkTime;
            if (steps.Length > 0 && Mathf.FloorToInt(progress * 3) != Mathf.FloorToInt((t - Time.deltaTime) / walkTime * 3))
                audioSource.PlayOneShot(steps[UnityEngine.Random.Range(0, steps.Length)]);
            view.localScale = Vector3.one * Mathf.Lerp(1, walkZoom, progress);
            darkness.alpha = Mathf.SmoothStep(0, 1, progress);
            yield return null;
        }
        view.localScale = Vector3.one;
        darkness.alpha = 1;
        arrive();
        for (float t = 0; t < walkTime / 2; t += Time.deltaTime)
        {
            darkness.alpha = 1 - t / (walkTime / 2);
            yield return null;
        }
        darkness.alpha = 0;
        isWalking = false;
    }
}
