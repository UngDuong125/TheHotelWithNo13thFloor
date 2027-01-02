using System;
using System.Collections.Generic;
using UnityEngine;

// Luật đẩy thùng của P04, không dính tới hình. Ô (0, 0) ở góc trên bên trái, y tăng xuống dưới.
public class CrateGrid
{
    [Serializable]
    public class Layout
    {
        public Vector2Int player;
        public List<Vector2Int> crates = new List<Vector2Int>();
        public List<Vector2Int> targets = new List<Vector2Int>();
    }

    readonly Vector2Int size;
    readonly Layout layout;
    readonly List<Vector2Int> crates;

    public Vector2Int Size => size;
    public Vector2Int Player { get; private set; }
    public IReadOnlyList<Vector2Int> Crates => crates;
    public IReadOnlyList<Vector2Int> Targets => layout.targets;
    public int Moves { get; private set; }

    public CrateGrid(Vector2Int size, Layout layout)
    {
        this.size = size;
        this.layout = layout;
        crates = new List<Vector2Int>(layout.crates);
        Player = layout.player;
    }

    public bool IsSolved => crates.TrueForAll(layout.targets.Contains);

    public bool IsOnTarget(int crate) => layout.targets.Contains(crates[crate]);

    // Trả về false khi bị chặn. pushed là số thứ tự thùng bị đẩy, -1 là chỉ bước đi.
    public bool TryMove(Vector2Int direction, out int pushed)
    {
        Vector2Int next = Player + direction;
        pushed = crates.IndexOf(next);
        if (!IsInside(next))
            return false;
        if (pushed >= 0)
        {
            Vector2Int behind = next + direction;
            if (!IsInside(behind) || crates.Contains(behind))
                return false;
            crates[pushed] = behind;
        }
        Player = next;
        Moves++;
        return true;
    }

    public bool IsInside(Vector2Int cell) => cell.x >= 0 && cell.y >= 0 && cell.x < size.x && cell.y < size.y;
}
