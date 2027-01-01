using UnityEngine;

// Gợi ý cấp 3 của P04: mũi tên trên sàn chỉ bước kế tiếp, tính lại sau mỗi bước.
// Đẩy tới thế không giải được nữa thì thay bằng dòng bảo làm lại.
// Đặt trên object luôn bật, mũi tên và dòng chữ là con của sàn.
public class CrateHintArrow : MonoBehaviour
{
    [SerializeField] PuzzleFrame frame;
    [Tooltip("Hình mũi tên chỉ lên, pivot ở giữa, neo góc trên bên trái của sàn.")]
    [SerializeField] RectTransform arrow;
    [SerializeField] GameObject stuckNotice;

    [Header("Đang có (chỉ để xem khi Play)")]
    [SerializeField] Vector2Int nextStep;

    CrateGrid shownGrid;
    int shownMoves;

    // CratePuzzle gọi mỗi khung hình khi bảng đang mở.
    public void Follow(CrateGrid grid, bool isMoving)
    {
        if (isMoving || grid.IsSolved || !frame.IsLastHintUsed)
        {
            shownGrid = null;
            arrow.gameObject.SetActive(false);
            stuckNotice.SetActive(false);
            return;
        }
        if (shownGrid == grid && shownMoves == grid.Moves)
            return;
        shownGrid = grid;
        shownMoves = grid.Moves;

        bool solvable = CrateSolver.TryFindNextStep(grid, out nextStep);
        arrow.gameObject.SetActive(solvable);
        stuckNotice.SetActive(!solvable);
        if (!solvable)
            return;
        Rect floor = ((RectTransform)arrow.parent).rect;
        Vector2Int cell = grid.Player + nextStep;
        arrow.anchoredPosition = new Vector2((cell.x + 0.5f) * floor.width / grid.Size.x,
                                             -(cell.y + 0.5f) * floor.height / grid.Size.y);
        // Lưới có y tăng xuống dưới, còn màn hình có y tăng lên trên.
        arrow.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(-nextStep.y, nextStep.x) * Mathf.Rad2Deg - 90);
    }
}
