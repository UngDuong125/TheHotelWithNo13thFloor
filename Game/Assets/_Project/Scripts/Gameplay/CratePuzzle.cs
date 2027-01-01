using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// P04: đẩy ba thùng trong kho lạnh lên ba ô vạch trắng để lộ cửa sập xuống hầm. Luật nằm ở CrateGrid.
// Đi bằng phím mũi tên, WASD, vuốt trên sàn, hoặc bốn nút mũi tên cho điện thoại.
// Bố cục chọn ngẫu nhiên một lần rồi giữ ở biến p04_layout, để rời đi quay lại vẫn là bài cũ.
// "Làm lại" bấm bao nhiêu lần cũng được, nhưng mỗi lần tính là một lần sai để nút Bỏ qua tạm biết lúc hiện ra.
public class CratePuzzle : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    const string Done = "p04_done";
    const string LayoutVariable = "p04_layout";
    const string QuestDone = "q2_2_done";
    const string BasementKey = "I06";

    [SerializeField] GameObject panel;
    [SerializeField] PuzzleFrame frame;
    [SerializeField] CrateHintArrow hintArrow;
    [SerializeField] Vector2Int size = new Vector2Int(5, 4);
    [Tooltip("Lấy từ puzzle_P04_layouts.json. Bố cục nào cũng phải có lời giải.")]
    [SerializeField] List<CrateGrid.Layout> layouts = new List<CrateGrid.Layout>();

    [Header("Hình trên sàn")]
    [Tooltip("Sàn lưới. Thùng, ô đích và Châu là con của sàn, neo góc trên bên trái, pivot ở giữa.")]
    [SerializeField] RectTransform floor;
    [SerializeField] List<RectTransform> crates = new List<RectTransform>();
    [SerializeField] List<RectTransform> targets = new List<RectTransform>();
    [SerializeField] RectTransform player;
    [SerializeField] Image playerImage;
    [Tooltip("Hình Châu quay lên, xuống, trái, phải.")]
    [SerializeField] Sprite lookUp;
    [SerializeField] Sprite lookDown;
    [SerializeField] Sprite lookLeft;
    [SerializeField] Sprite lookRight;
    [SerializeField] Color crateOnTarget = new Color(1f, 0.85f, 0.55f);
    [SerializeField] float stepTime = 0.12f;
    [Tooltip("Vuốt dài hơn số điểm ảnh này mới tính là một bước.")]
    [SerializeField] float swipeDistance = 60f;

    [Header("Nút")]
    [SerializeField] Button upButton;
    [SerializeField] Button downButton;
    [SerializeField] Button leftButton;
    [SerializeField] Button rightButton;
    [SerializeField] Button resetButton;
    [SerializeField] Button leaveButton;

    [Header("Khi xong")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip pushSound;
    [SerializeField] AudioClip hatchSound;
    [SerializeField] float solvedDelay = 0.8f;
    [TextArea] [SerializeField] string solvedLine = "Dưới chỗ kê thùng có một cửa sập.";

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] int layoutNumber;
    [SerializeField] int moves;

    CrateGrid grid;
    bool busy;
    Vector2 dragStart;
    bool dragUsed;

    void Awake()
    {
        upButton.onClick.AddListener(() => Step(Vector2Int.down));
        downButton.onClick.AddListener(() => Step(Vector2Int.up));
        leftButton.onClick.AddListener(() => Step(Vector2Int.left));
        rightButton.onClick.AddListener(() => Step(Vector2Int.right));
        resetButton.onClick.AddListener(ResetByPlayer);
        leaveButton.onClick.AddListener(() => panel.SetActive(false));
        panel.SetActive(false);
    }

    // Hotspot chồng thùng gọi.
    public void OpenFromHotspot()
    {
        if (DialogueVariables.Get(Done) != 0)
            return;
        layoutNumber = DialogueVariables.Get(LayoutVariable);
        if (layoutNumber == 0)
        {
            layoutNumber = Random.Range(1, layouts.Count + 1);
            DialogueVariables.Set(LayoutVariable, layoutNumber);
        }
        if (grid == null)
            Restart();
        panel.SetActive(true);
    }

    void Update()
    {
        if (panel.activeSelf)
            hintArrow.Follow(grid, busy);

        Keyboard keyboard = Keyboard.current;
        // Đang mở sổ ca, túi đồ hay tạm dừng thì phím mũi tên không được đẩy thùng phía sau.
        if (!panel.activeSelf || keyboard == null || Floor13Pause.IsWindowOpen)
            return;
        if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame)
            Step(Vector2Int.down);
        else if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame)
            Step(Vector2Int.up);
        else if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame)
            Step(Vector2Int.left);
        else if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame)
            Step(Vector2Int.right);
    }

    public void OnBeginDrag(PointerEventData pointer)
    {
        dragStart = pointer.position;
        dragUsed = false;
    }

    // Mỗi lần vuốt là một bước, phải nhấc tay mới vuốt bước sau.
    public void OnDrag(PointerEventData pointer)
    {
        Vector2 delta = pointer.position - dragStart;
        if (dragUsed || delta.magnitude < swipeDistance)
            return;
        dragUsed = true;
        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            Step(delta.x > 0 ? Vector2Int.right : Vector2Int.left);
        else
            Step(delta.y > 0 ? Vector2Int.down : Vector2Int.up);
    }

    void ResetByPlayer()
    {
        // Nút vừa bấm giữ focus, phím mũi tên sẽ nhảy sang nút khác thay vì đi.
        EventSystem.current.SetSelectedGameObject(null);
        if (busy)
            return;
        if (grid.Moves > 0)
            frame.RegisterFail();
        Restart();
    }

    void Restart()
    {
        grid = new CrateGrid(size, layouts[layoutNumber - 1]);
        for (int i = 0; i < targets.Count; i++)
            targets[i].anchoredPosition = CellPosition(grid.Targets[i]);
        for (int i = 0; i < crates.Count; i++)
            crates[i].anchoredPosition = CellPosition(grid.Crates[i]);
        player.anchoredPosition = CellPosition(grid.Player);
        playerImage.sprite = lookDown;
        RefreshColors();
    }

    Vector2 CellPosition(Vector2Int cell)
    {
        float width = floor.rect.width / size.x;
        float height = floor.rect.height / size.y;
        return new Vector2((cell.x + 0.5f) * width, -(cell.y + 0.5f) * height);
    }

    // direction theo lưới: y dương là xuống dưới.
    void Step(Vector2Int direction)
    {
        if (busy || grid == null)
            return;
        EventSystem.current.SetSelectedGameObject(null);
        playerImage.sprite = direction == Vector2Int.down ? lookUp
            : direction == Vector2Int.up ? lookDown
            : direction == Vector2Int.left ? lookLeft : lookRight;
        if (grid.TryMove(direction, out int pushed))
            StartCoroutine(Slide(pushed));
    }

    IEnumerator Slide(int pushed)
    {
        busy = true;
        moves = grid.Moves;
        RectTransform crate = pushed >= 0 ? crates[pushed] : null;
        Vector2 playerFrom = player.anchoredPosition;
        Vector2 playerTo = CellPosition(grid.Player);
        Vector2 crateFrom = crate != null ? crate.anchoredPosition : Vector2.zero;
        Vector2 crateTo = crate != null ? CellPosition(grid.Crates[pushed]) : Vector2.zero;
        if (crate != null)
            audioSource.PlayOneShot(pushSound);
        for (float t = 0; t < stepTime; t += Time.deltaTime)
        {
            player.anchoredPosition = Vector2.Lerp(playerFrom, playerTo, t / stepTime);
            if (crate != null)
                crate.anchoredPosition = Vector2.Lerp(crateFrom, crateTo, t / stepTime);
            yield return null;
        }
        player.anchoredPosition = playerTo;
        if (crate != null)
            crate.anchoredPosition = crateTo;
        RefreshColors();

        if (grid.IsSolved)
        {
            audioSource.PlayOneShot(hatchSound);
            yield return new WaitForSeconds(solvedDelay);
            frame.MarkSolved();
            GiveReward();
        }
        busy = false;
    }

    void RefreshColors()
    {
        for (int i = 0; i < crates.Count; i++)
            crates[i].GetComponent<Image>().color = grid.IsOnTarget(i) ? crateOnTarget : Color.white;
    }

    // On Skipped của PuzzleFrame cũng gọi, để bỏ qua vẫn xuống được hầm.
    public void GiveReward()
    {
        panel.SetActive(false);
        NoticeUI.Show(solvedLine);
        // Tuấn chỉ đưa chìa khi Châu nhận đi cùng, nên đây là đường còn lại.
        if (!Inventory.Has(BasementKey))
            DialogueVariables.Set("item_" + BasementKey, 1);
        DialogueVariables.Set(QuestDone, 1);
    }
}
