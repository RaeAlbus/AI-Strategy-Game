using Priority_Queue;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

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

    public static List<ICell> FloodCellArea(IGrid grid, int up_to, int sx, int sy, bool only_passable = true, bool use_traversability = false)
    {
        var origin = grid.GetCellFromPos(new(sx, sy));
        var area = new List<ICell>();

        var todo = new Stack<ICell>();
        todo.Push(origin);

        var table = new Dictionary<ICell, float>
        {
            { origin, 0f }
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
            foreach (ICell ncell in GetNeighbors(grid, cell, only_passable))
            {
                bool has_entry = table.TryGetValue(ncell, out var ndist);

                float dist_mod = use_traversability ? ncell.GetTraversability() : 1f;

                // if the neighbor exists in the table and that dist is worse than this one, update it
                // and add it to a queue to be looked at again. Additionally, do the same if the neighbor
                // doesn't have an entry.
                if ((has_entry && ndist > dist + dist_mod) || !has_entry)
                {
                    table[ncell] = dist + dist_mod;
                    todo.Push(ncell);
                }
            }
        }

        return area;
    }

    /// <summary>
    /// AStar through the grid between the start and end points. DOES NOT INCLUDE THE START POSITION. Todo: doesn't account for varying
    /// weights of terrain; only looks at fully-passable tiles.
    /// </summary>
    /// <param name="grid"></param>
    /// <param name="sx"></param>
    /// <param name="sy"></param>
    /// <param name="dx"></param>
    /// <param name="dy"></param>
    /// <returns></returns>
    public static ICell[] AStar(IGrid grid, int sx, int sy, int dx, int dy, List<ICell> bound_area = null)
    {
        var frontier = new SimplePriorityQueue<ICell, float>();

        var came_from = new Dictionary<ICell, ICell>();
        var cost_so_far = new Dictionary<ICell, float>();

        var start_cell = grid.GetCellFromPos(new(sx, sy));
        var dest_cell = grid.GetCellFromPos(new(dx, dy));

        frontier.Enqueue(start_cell, 0f);
        came_from[start_cell] = start_cell;
        cost_so_far[start_cell] = 0f;

        while (frontier.Count > 0)
        {
            ICell current = frontier.Dequeue();

            if (current == dest_cell) break;

            // if we have a restriction what cells we can pick and this cell is not in it, skip.
            if (bound_area != null && !bound_area.Contains(current)) continue;

            foreach (ICell ncell in PathingUtils.GetNeighbors(grid, current, true))
            {
                float new_cost = cost_so_far[current] + current.GetTraversability();

                if (!cost_so_far.ContainsKey(ncell) || new_cost < cost_so_far[ncell])
                {
                    cost_so_far[ncell] = new_cost;
                    float priority = new_cost + ManhattanDistance(ncell, dest_cell);
                    frontier.Enqueue(ncell, priority);
                    came_from[ncell] = current;
                }
            }
        }

        // path rebuilding
        var path = new Stack<ICell>();
        var step_cell = dest_cell;

        while (came_from.ContainsKey(step_cell))
        {
            if (step_cell == start_cell) break;

            path.Push(step_cell);

            step_cell = came_from[step_cell];
        }

        return path.ToArray();
    }

    public static int ManhattanDistance(ICell left, ICell right)
    {
        var lpos = left.GetPos();
        var rpos = right.GetPos();

        return (int)(Mathf.Abs(lpos.x - rpos.x) + Mathf.Abs(lpos.y - rpos.y));
    }
}
