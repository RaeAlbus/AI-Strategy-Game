using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathingUtils
{
    private static (int x, int y)[] OFFSETS =
    {
        (-1, 0),
        (1, 0),
        (0, 1),
        (0, -1)
    };

    public static List<ICell> GetNeighbors(IGrid grid, ICell cell, bool only_passable)
    {
        var bounds = grid.GetGridSize();
        var neighbors = new List<ICell>();

        var pos = cell.GetPos();
        int x = (int)pos.x;
        int y = (int)pos.y;

        foreach (var offset in OFFSETS) 
        {
            int ix = offset.x;
            int iy = offset.y;

            if ((ix + x >= 0 && ix + x < bounds.x) && (iy + y >= 0 && iy + y < bounds.y))
            {
                Vector2 position = new(ix + x, iy + y);

                if (only_passable && grid.GetCellFromPos(position).GetState() == ICell.State.Obstacle) continue;

                neighbors.Add(grid.GetCellFromPos(position));
            }
        }

        return neighbors;
    }

    public static List<ICell> FloodCellArea(IGrid grid, int up_to, int sx, int sy)
    {
        var origin = grid.GetCellFromPos(new(sx, sy));
        var area = new List<ICell>();

        var todo = new Stack<ICell>();
        todo.Push(origin);

        var table = new Dictionary<ICell, int>
        {
            { origin, 0 }
        };

        while (todo.Count > 0)
        {
            var cell = todo.Pop();

            // if they aren't already in the area, add it
            if (!area.Contains(cell))
                area.Add(cell);

            // if this cell has an entry that proves it is too costly to reach, stop
            if (table.TryGetValue(cell, out var dist) && dist >= up_to) continue;

            // otherwise, for every neighbor of the cell in the table...
            foreach (ICell ncell in GetNeighbors(grid, cell, true))
            {
                bool has_entry = table.TryGetValue(ncell, out var ndist);

                // if the neighbor exists in the table and that dist is worse than this one, update it
                // and add it to a queue to be looked at again. Additionally, do the same if the neighbor
                // doesn't have an entry.
                if ((has_entry && ndist > dist + 1) || !has_entry)
                {
                    table[ncell] = dist + 1;
                    todo.Push(ncell);
                }
            }
        }

        return area;
    }

    public static int ManhattanDistance(ICell left, ICell right)
    {
        var lpos = left.GetPos();
        var rpos = right.GetPos();

        return (int)(Mathf.Abs(lpos.x - rpos.x) + Mathf.Abs(lpos.y - rpos.y));
    }
}
