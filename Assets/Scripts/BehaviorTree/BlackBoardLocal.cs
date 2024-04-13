using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackBoardLocal
{
    public OccupancyMap occupancyMap;
    private AnimationCurve curve;

    public BlackBoardLocal(BlackBoardLocal board, AnimationCurve curve) : this(board.occupancyMap, curve) { }

    public BlackBoardLocal(OccupancyMap occupancyMap, AnimationCurve curve)
    {
        this.occupancyMap = occupancyMap;
        this.curve = curve;
    }

    // must be a DEEP copy of the occupancy map
    public BlackBoardLocal Clone() { return new BlackBoardLocal(occupancyMap.CloneOccupancyMap(), this.curve); }

    //Updates Occupancy Map for all the AI Enemies
    public void UpdateOccupancyForUnits()
    {
        occupancyMap.UpdateOccupancy();
    }

    public Vector2 selectDestination(GridUnit gridUnit)
    {
        var cellPos = gridUnit.GetCurrentCell().GetPos();

        int moveRange = gridUnit.GetMove();

        // Define the radius for flood fill (larger than movement range to find points of interest)
        int floodRadius = moveRange * 3;

        // Get a list of cells within the flood radius
        var cells = PathingUtils.FloodCellArea(IGrid.Instance, floodRadius, (int)cellPos.x, (int)cellPos.y);

        // Initialize variables for the destination cell and position
        ICell destCell = null;
        Vector2 destPos = Vector2.zero;
        //Note, allies are negative values on the occupancy map, so we want to look for the most negative value to go to

        float mostInteresting = float.MaxValue;

        var scale = occupancyMap.GetGridSize().x;

        float normalizationScale = occupancyMap.GetCellScale() * scale;

        normalizationScale = Mathf.Sqrt(Mathf.Pow(normalizationScale, 2) + Mathf.Pow(normalizationScale, 2));

        foreach (var cell in cells)
        {

            // Calculate interest level based on occupancy map value
            float normalizedDistance = Vector2.Distance(cellPos, cell.GetPos()) / normalizationScale;
            float interestWeight = occupancyMap.GetCellFromPos(cell.GetPos()).GetValue() +(1 - curve.Evaluate(normalizedDistance));

            // Check if the cell is more interesting
            if (interestWeight < mostInteresting)
            {
                mostInteresting = interestWeight;
                destCell = cell;
                destPos = cell.GetPos();
            }
        }

        // If the selected destination is outside the movement range, find the closest cell within range
        if (Vector2.Distance(destPos, cellPos) > moveRange)
        {
            destPos = FindClosestCellWithinRange(gridUnit, destPos, moveRange);
        }



        return destPos;
    }

    // Method to find the closest cell within the movement range
    private Vector2 FindClosestCellWithinRange(GridUnit gridUnit, Vector2 destination, int moveRange)
    {
        var cellPos = gridUnit.GetCurrentCell().GetPos();

        // Get a list of cells within the movement range
        var cellsInRange = PathingUtils.FloodCellArea(IGrid.Instance, moveRange, (int)cellPos.x, (int)cellPos.y);

        // Find the closest cell within range to the destination
        float minDistance = float.MaxValue;
        Vector2 closestPos = Vector2.zero;
        foreach (var cell in cellsInRange)
        {
            if (GridUtils.GetComponentAtCell<GridUnit>(cell) != null)
            {
                continue;
            }

            float distance = Vector2.Distance(cell.GetPos(), destination);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestPos = cell.GetPos();
            }
        }

        return closestPos;
    }
}
