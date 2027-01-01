using System.Collections.Generic;
using UnityEngine;

// Tìm bước đi kế tiếp của đường giải ngắn nhất cho P04, tính từ thế đang đứng.
// Duyệt theo chiều rộng mọi thế (vị trí Châu và ba thùng). Lưới 5x4 chỉ có dưới 20 nghìn thế nên chạy ngay được.
public static class CrateSolver
{
    static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    struct State
    {
        public int player;
        public int crates;
        public Vector2Int firstStep;
    }

    // Trả về false khi thế này không còn giải được, ví dụ có thùng kẹt ở góc.
    public static bool TryFindNextStep(CrateGrid grid, out Vector2Int step)
    {
        step = Vector2Int.zero;
        Vector2Int size = grid.Size;
        int goal = Mask(grid.Targets, size);
        int startPlayer = Index(grid.Player, size);
        int startCrates = Mask(grid.Crates, size);

        var seen = new HashSet<int> { Key(startPlayer, startCrates, size) };
        var queue = new Queue<State>();
        queue.Enqueue(new State { player = startPlayer, crates = startCrates });
        while (queue.Count > 0)
        {
            State state = queue.Dequeue();
            if (state.crates == goal)
            {
                step = state.firstStep;
                return true;
            }
            var player = new Vector2Int(state.player % size.x, state.player / size.x);
            foreach (Vector2Int direction in Directions)
            {
                Vector2Int next = player + direction;
                if (!grid.IsInside(next))
                    continue;
                int crates = state.crates;
                int nextBit = 1 << Index(next, size);
                if ((crates & nextBit) != 0)
                {
                    Vector2Int behind = next + direction;
                    if (!grid.IsInside(behind) || (crates & (1 << Index(behind, size))) != 0)
                        continue;
                    crates = crates & ~nextBit | 1 << Index(behind, size);
                }
                int nextPlayer = Index(next, size);
                if (!seen.Add(Key(nextPlayer, crates, size)))
                    continue;
                queue.Enqueue(new State
                {
                    player = nextPlayer,
                    crates = crates,
                    firstStep = state.firstStep == Vector2Int.zero ? direction : state.firstStep,
                });
            }
        }
        return false;
    }

    static int Index(Vector2Int cell, Vector2Int size) => cell.y * size.x + cell.x;

    // Ba thùng giống nhau nên chỉ cần nhớ ô nào có thùng, mỗi ô một bit.
    static int Mask(IEnumerable<Vector2Int> cells, Vector2Int size)
    {
        int mask = 0;
        foreach (Vector2Int cell in cells)
            mask |= 1 << Index(cell, size);
        return mask;
    }

    static int Key(int player, int crates, Vector2Int size) => crates * (size.x * size.y) + player;
}
