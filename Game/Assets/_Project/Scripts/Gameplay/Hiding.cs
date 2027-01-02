using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Châu trốn vào tủ ở F13-B: bấm vào tủ, bấm nút Trốn hoặc phím E. Trong tủ chỉ nhìn được qua khe cửa.
// Đang trốn mà tủ hóa cháy xém thì khe cửa đỏ lên, phải ra ngay trước khi Bóng Cháy tới.
public class Hiding : MonoBehaviour
{
    [SerializeField] BallroomRoom room;
    [SerializeField] List<HidingPlace> places = new List<HidingPlace>();
    [Tooltip("Tỉnh táo mất khi bị bắt trong tủ cháy xém.")]
    [SerializeField] float caughtDamage = 15;

    [Header("Nút")]
    [SerializeField] Button button;
    [SerializeField] Image buttonImage;
    [SerializeField] Sprite hideSprite;
    [SerializeField] Sprite leaveSprite;

    [Header("Trong tủ")]
    [Tooltip("Cánh cửa tủ nhìn từ trong ra, che hết trừ khe giữa.")]
    [SerializeField] GameObject insideView;
    [Tooltip("Ánh than hồng khi chiếc tủ đang trốn hóa cháy xém.")]
    [SerializeField] GameObject emberView;
    [SerializeField] AudioClip doorSound;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] HidingPlace inside;

    GameControls controls;
    bool isOver;

    public bool IsHidden => inside != null;

    HidingPlace PlaceHere => places.Find(p => p.Corner == room.Current);

    void Awake()
    {
        controls = new GameControls();
        button.onClick.AddListener(Press);
        ShowInside();
    }

    void OnEnable() => controls.Player.Interact.Enable();

    void OnDisable() => controls.Player.Interact.Disable();

    void Update()
    {
        bool canPress = CanPress();
        button.gameObject.SetActive(canPress);
        emberView.SetActive(IsHidden && inside.IsScorched);
        if (canPress && controls.Player.Interact.WasPressedThisFrame())
            Press();
    }

    bool CanPress() => !isOver && !BallroomRoom.IsFrozen && !room.IsTurning && (IsHidden || PlaceHere != null);

    // Hotspot trên chiếc tủ cũng gọi hàm này.
    public void Press()
    {
        EventSystem.current.SetSelectedGameObject(null);
        if (!CanPress())
            return;
        SoundPlayer.Play(doorSound);
        if (IsHidden)
            inside = null;
        else if (PlaceHere.IsScorched)
            Catch();
        else
            inside = PlaceHere;
        ShowInside();
    }

    // Cuộc săn bắt đầu: còn ở trong tủ cháy xém thì bị lôi ra. Trả về true khi vừa bị bắt.
    public bool ThrowOutIfScorched()
    {
        if (!IsHidden || !inside.IsScorched)
            return false;
        inside = null;
        ShowInside();
        SoundPlayer.Play(doorSound);
        Catch();
        return true;
    }

    // Không còn gì để trốn nữa.
    public void StopForGood()
    {
        isOver = true;
        ClearScorch();
    }

    public void ClearScorch()
    {
        foreach (HidingPlace place in places)
            place.SetScorched(false);
    }

    // Trả về chiếc tủ vừa hóa cháy xém.
    public HidingPlace ScorchOne()
    {
        ClearScorch();
        HidingPlace place = places[Random.Range(0, places.Count)];
        place.SetScorched(true);
        return place;
    }

    void Catch() => Sanity.instance.ChangeSanity(-caughtDamage);

    void ShowInside()
    {
        insideView.SetActive(IsHidden);
        buttonImage.sprite = IsHidden ? leaveSprite : hideSprite;
    }
}
