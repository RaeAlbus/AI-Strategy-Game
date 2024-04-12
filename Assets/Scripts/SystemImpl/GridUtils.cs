using UnityEngine;

public class GridUtils
{
    public static T GetComponentAtCell<T>(ICell cell, int mask = -1)
    {
        int lmask = mask == -1 ? LayerMask.GetMask("Units") : mask;

        var grid = IGrid.Instance;

        var colliders = Physics.OverlapSphere(cell.GetWorldPos() + grid.GetCellOffset(), grid.GetCellScale() * 0.5f, lmask);

        foreach (Collider c in colliders)
        {
            if (c.gameObject.TryGetComponent<T>(out var component))
            {
                return component;
            }
        }

        return default;
    }
    
}
