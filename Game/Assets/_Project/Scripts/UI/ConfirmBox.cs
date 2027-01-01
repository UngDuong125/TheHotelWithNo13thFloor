using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Bảng hỏi lại trước khi làm việc không quay lại được, ví dụ ghi đè bản lưu.
public class ConfirmBox : MonoBehaviour
{
    [SerializeField] GameObject window;
    [SerializeField] TMP_Text message;
    [SerializeField] Button yesButton;
    [SerializeField] TMP_Text yesLabel;
    [SerializeField] Button noButton;
    [SerializeField] TMP_Text noLabel;

    Action onYes;

    public bool isOpen => window.activeSelf;

    void Awake()
    {
        yesButton.onClick.AddListener(Accept);
        noButton.onClick.AddListener(Close);
        window.SetActive(false);
    }

    public void Show(string question, string yes, Action action, string no = "Quay lại")
    {
        message.text = question;
        yesLabel.text = yes;
        noLabel.text = no;
        onYes = action;
        window.SetActive(true);
    }

    public void Close()
    {
        window.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    void Accept()
    {
        Close();
        onYes();
    }
}
