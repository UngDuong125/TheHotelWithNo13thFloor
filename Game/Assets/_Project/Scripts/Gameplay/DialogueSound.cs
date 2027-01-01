using System;
using System.Collections.Generic;
using UnityEngine;

// Phát tiếng đúng lúc một câu thoại hiện ra, ví dụ tiếng kéo lê dưới hầm trong lúc Tuấn nói chuyện ở bếp.
// Đếm theo thứ tự câu từ đầu hội thoại. Thêm hay bớt câu ở phía trước thì phải sửa lại số này.
public class DialogueSound : MonoBehaviour
{
    [Serializable]
    class Cue
    {
        public DialogueScene scene;
        [Tooltip("Câu thứ mấy tính từ đầu hội thoại, câu đầu là 1.")]
        public int line = 1;
        public AudioClip sound;
    }

    [SerializeField] List<Cue> cues = new List<Cue>();

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] int line;

    DialogueRunner runner;

    void Start()
    {
        runner = DialogueRunner.instance;
        if (runner == null)
        {
            Debug.LogWarning("Phòng chưa có DialogueRunner nên không phát được tiếng theo câu thoại.", this);
            return;
        }
        runner.Started += OnStarted;
        runner.LineShown += OnLineShown;
    }

    void OnDestroy()
    {
        if (runner == null)
            return;
        runner.Started -= OnStarted;
        runner.LineShown -= OnLineShown;
    }

    void OnStarted() => line = 0;

    void OnLineShown(string speaker, string text)
    {
        line++;
        foreach (Cue cue in cues)
            if (cue.scene == runner.current && cue.line == line)
                SoundPlayer.Play(cue.sound);
    }
}
