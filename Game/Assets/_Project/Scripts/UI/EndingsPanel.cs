using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Mục Kết thúc đã mở ở menu chính. Kết thúc chưa mở chỉ hiện "???", không lộ tên hay điều kiện.
public class EndingsPanel : MonoBehaviour
{
    [Serializable]
    public class Card
    {
        [Tooltip("E1 đến E5.")]
        public string id;
        public string title;
        public Sprite picture;
        public Image image;
        public TMP_Text label;
    }

    [SerializeField] GameObject window;
    [SerializeField] TMP_Text countText;
    [SerializeField] Button closeButton;
    [SerializeField] List<Card> cards = new List<Card>();
    [SerializeField] Color lockedColor = new Color(0.08f, 0.07f, 0.06f);

    void Awake()
    {
        closeButton.onClick.AddListener(Close);
        window.SetActive(false);
    }

    public void Open()
    {
        int unlocked = 0;
        foreach (Card card in cards)
        {
            bool open = EndingRecord.IsUnlocked(card.id);
            if (open)
                unlocked++;
            card.image.sprite = open ? card.picture : null;
            card.image.color = open ? Color.white : lockedColor;
            card.label.text = open ? card.title : "???";
        }
        countText.text = "Đã mở " + unlocked + "/" + cards.Count;
        window.SetActive(true);
    }

    void Close()
    {
        window.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    // Phím Esc. Trả về false khi bảng đang đóng.
    public bool Back()
    {
        if (!window.activeSelf)
            return false;
        Close();
        return true;
    }
}
