using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Ảnh lớn của một manh mối, để người chơi tự đọc tờ giấy. Mở khi bấm vật trong phòng hoặc từ Bảng manh mối.
// Mở trong phòng thì tính là một bảng riêng. Mở từ Bảng manh mối thì nằm đè lên, đóng ảnh vẫn còn bảng.
// Một lần mở nhiều tờ giấy (két sắt, tủ hồ sơ) thì hiện lần lượt: Đóng tờ này mới tới tờ sau.
// Phím Esc do ClueBoardUI xử lý, để một lần bấm không đóng cả ảnh lẫn bảng.
public class ClueImageUI : MonoBehaviour
{
    [Serializable]
    class Picture
    {
        [Tooltip("Mã manh mối, ví dụ C05.")]
        public string clueId;
        public Sprite sprite;
    }

    static ClueImageUI instance;

    [Tooltip("Manh mối không có ở đây thì chỉ hiện chữ như thường.")]
    [SerializeField] List<Picture> pictures = new List<Picture>();
    [SerializeField] GameObject window;
    [SerializeField] Image image;
    [SerializeField] TMP_Text title;
    [SerializeField] Button closeButton;

    readonly Queue<ClueEntry> waiting = new Queue<ClueEntry>();

    public static bool IsShowing => instance != null && instance.isOpen;

    public bool isOpen => window.activeSelf;

    void Awake()
    {
        instance = this;
        closeButton.onClick.AddListener(Close);
        window.SetActive(false);
    }

    void OnDestroy() => UIWindow.Closed(this);

    public Sprite Find(string clueId)
    {
        Picture picture = pictures.Find(p => p.clueId == clueId);
        return picture != null ? picture.sprite : null;
    }

    public void Show(ClueEntry clue, bool overBoard)
    {
        if (isOpen)
        {
            waiting.Enqueue(clue);
            return;
        }
        if (!overBoard)
            UIWindow.Opened(this, CloseAll);
        image.sprite = Find(clue.id);
        title.text = clue.title;
        window.SetActive(true);
    }

    public void Close()
    {
        window.SetActive(false);
        UIWindow.Closed(this);
        if (waiting.Count > 0)
            Show(waiting.Dequeue(), false);
    }

    // Bảng khác mở ra hoặc hội thoại bắt đầu: bỏ luôn các tờ còn chờ, không thì chúng hiện đè lên.
    void CloseAll()
    {
        waiting.Clear();
        Close();
    }
}
