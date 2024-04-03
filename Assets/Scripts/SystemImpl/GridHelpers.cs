using UnityEngine;

public class GridHelpers : MonoBehaviour
{
    public static GridUnit GetGridUnitAtCell(ICell cell)
    {
        var grid = IGrid.Instance;

        var colliders = Physics.OverlapSphere(cell.GetWorldPos() + grid.GetCellOffset(), grid.GetCellScale() * 0.5f);

        foreach (Collider c in colliders)
        {
            if (c.gameObject.TryGetComponent<GridUnit>(out var component))
            {
                return component;
            }
        }

        return null;
    }
}
